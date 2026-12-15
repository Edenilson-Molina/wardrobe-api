using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Security;

/// <summary>
/// Emisor y validador de tokens JWT estándar firmados con HMAC-SHA256.
/// </summary>
public sealed class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _settings;

    public JwtTokenService(IOptions<JwtSettings> options)
    {
        _settings = options.Value;
        if (string.IsNullOrWhiteSpace(_settings.SecretKey) || _settings.SecretKey.Length < 32)
        {
            throw new InvalidOperationException(
                "Jwt:SecretKey debe tener al menos 32 caracteres.");
        }
    }

    public (string Token, DateTimeOffset ExpiresAt) GenerateToken(
        Usuario usuario,
        IReadOnlyCollection<string> roles,
        IReadOnlyCollection<string> permisos)
    {
        var now = DateTimeOffset.UtcNow;
        var expiresAt = now.AddMinutes(_settings.ExpirationMinutes);

        var header = new Dictionary<string, object>
        {
            ["alg"] = "HS256",
            ["typ"] = "JWT"
        };

        var payload = new Dictionary<string, object>
        {
            ["sub"] = usuario.Id.ToString(),
            ["unique_name"] = usuario.UserName,
            ["email"] = usuario.Email,
            ["name"] = $"{usuario.Name} {usuario.LastName}".Trim(),
            ["roles"] = roles,
            ["permissions"] = permisos,
            ["jti"] = Guid.NewGuid().ToString(),
            ["iat"] = now.ToUnixTimeSeconds(),
            ["nbf"] = now.ToUnixTimeSeconds(),
            ["exp"] = expiresAt.ToUnixTimeSeconds(),
            ["iss"] = _settings.Issuer,
            ["aud"] = _settings.Audience
        };

        var encodedHeader = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(header));
        var encodedPayload = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(payload));
        var signingInput = $"{encodedHeader}.{encodedPayload}";
        var signature = ComputeSignature(signingInput, _settings.SecretKey);

        return ($"{signingInput}.{signature}", expiresAt);
    }

    private static string ComputeSignature(string signingInput, string secretKey)
    {
        var keyBytes = Encoding.UTF8.GetBytes(secretKey);
        var inputBytes = Encoding.UTF8.GetBytes(signingInput);
        var hash = HMACSHA256.HashData(keyBytes, inputBytes);
        return Base64UrlEncode(hash);
    }

    public static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

    public static byte[] Base64UrlDecode(string input)
    {
        var base64 = input.Replace('-', '+').Replace('_', '/');
        switch (base64.Length % 4)
        {
            case 2: base64 += "=="; break;
            case 3: base64 += "="; break;
        }
        return Convert.FromBase64String(base64);
    }
}
