using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Wardrobe.Application.Interfaces;
using Wardrobe.Infrastructure.Security;

namespace Wardrobe.API.Security;

public sealed class JwtAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "Bearer";

    private readonly JwtSettings _jwtSettings;
    private readonly ITokenRevocationService _tokenRevocationService;

    public JwtAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IOptions<JwtSettings> jwtSettings,
        ITokenRevocationService tokenRevocationService)
        : base(options, logger, encoder)
    {
        _jwtSettings = jwtSettings.Value;
        _tokenRevocationService = tokenRevocationService;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("Authorization", out var authHeader))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var headerValue = authHeader.ToString();
        if (!headerValue.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var token = headerValue["Bearer ".Length..].Trim();
        if (string.IsNullOrWhiteSpace(token))
        {
            return Task.FromResult(AuthenticateResult.Fail("Token vacío."));
        }

        var parts = token.Split('.');
        if (parts.Length != 3)
        {
            return Task.FromResult(AuthenticateResult.Fail("Formato de token inválido."));
        }

        var signingInput = $"{parts[0]}.{parts[1]}";
        var expectedSignature = HMACSHA256.HashData(
            Encoding.UTF8.GetBytes(_jwtSettings.SecretKey),
            Encoding.UTF8.GetBytes(signingInput));

        byte[] actualSignature;
        JsonDocument payloadDoc;
        try
        {
            actualSignature = JwtTokenService.Base64UrlDecode(parts[2]);
            var payloadBytes = JwtTokenService.Base64UrlDecode(parts[1]);
            payloadDoc = JsonDocument.Parse(payloadBytes);
        }
        catch
        {
            return Task.FromResult(AuthenticateResult.Fail("Token malformado."));
        }

        if (!CryptographicOperations.FixedTimeEquals(actualSignature, expectedSignature))
        {
            payloadDoc.Dispose();
            return Task.FromResult(AuthenticateResult.Fail("Firma de token inválida."));
        }

        using (payloadDoc)
        {
            var root = payloadDoc.RootElement;
            var nowUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            if (!root.TryGetProperty("exp", out var expEl) || expEl.GetInt64() < nowUnix)
            {
                return Task.FromResult(AuthenticateResult.Fail("El token ha expirado."));
            }

            if (root.TryGetProperty("jti", out var jtiCheckEl) &&
                jtiCheckEl.GetString() is { } jtiCheck &&
                _tokenRevocationService.IsRevoked(jtiCheck))
            {
                return Task.FromResult(AuthenticateResult.Fail("La sesión ha sido cerrada."));
            }

            if (!root.TryGetProperty("iss", out var issEl) || issEl.GetString() != _jwtSettings.Issuer)
            {
                return Task.FromResult(AuthenticateResult.Fail("Emisor inválido."));
            }

            if (!root.TryGetProperty("aud", out var audEl) || audEl.GetString() != _jwtSettings.Audience)
            {
                return Task.FromResult(AuthenticateResult.Fail("Audiencia inválida."));
            }

            var claims = new List<Claim>
            {
                new("exp", expEl.GetInt64().ToString())
            };

            if (root.TryGetProperty("jti", out var jtiEl) && jtiEl.GetString() is { } jti)
            {
                claims.Add(new Claim("jti", jti));
            }

            if (root.TryGetProperty("sub", out var subEl) && subEl.GetString() is { } sub)
            {
                claims.Add(new Claim(ClaimTypes.NameIdentifier, sub));
            }

            if (root.TryGetProperty("unique_name", out var unameEl) && unameEl.GetString() is { } uname)
            {
                claims.Add(new Claim(ClaimTypes.Name, uname));
            }

            if (root.TryGetProperty("email", out var emailEl) && emailEl.GetString() is { } email)
            {
                claims.Add(new Claim(ClaimTypes.Email, email));
            }

            if (root.TryGetProperty("roles", out var rolesEl) && rolesEl.ValueKind == JsonValueKind.Array)
            {
                foreach (var r in rolesEl.EnumerateArray())
                {
                    if (r.GetString() is { } roleCode)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, roleCode));
                    }
                }
            }

            if (root.TryGetProperty("permissions", out var permsEl) && permsEl.ValueKind == JsonValueKind.Array)
            {
                foreach (var p in permsEl.EnumerateArray())
                {
                    if (p.GetString() is { } permCode)
                    {
                        claims.Add(new Claim("permissions", permCode));
                    }
                }
            }

            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
