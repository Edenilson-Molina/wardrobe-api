using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wardrobe.Application.Dtos.Auth;
using Wardrobe.Application.Interfaces;

namespace Wardrobe.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IValidator<LoginRequest> _loginValidator;
    private readonly ITokenRevocationService _tokenRevocationService;

    public AuthController(
        IAuthService authService,
        IValidator<LoginRequest> loginValidator,
        ITokenRevocationService tokenRevocationService)
    {
        _authService = authService;
        _loginValidator = loginValidator;
        _tokenRevocationService = tokenRevocationService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _loginValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(new
            {
                message = "Datos de inicio de sesión inválidos.",
                errors = validation.Errors.Select(e => e.ErrorMessage)
            });
        }

        var response = await _authService.LoginAsync(request, cancellationToken);
        if (response is null)
        {
            return Unauthorized(new { message = "Usuario o contraseña incorrectos." });
        }

        return Ok(response);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<AuthenticatedUserResponse>> Me(CancellationToken cancellationToken)
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(sub, out var userId))
        {
            return Unauthorized();
        }

        var usuario = await _authService.GetCurrentUserAsync(userId, cancellationToken);
        if (usuario is null)
        {
            return Unauthorized();
        }

        return Ok(usuario);
    }

    [HttpPut("me")]
    [Authorize]
    public async Task<ActionResult<AuthenticatedUserResponse>> UpdateMe(
        [FromBody] ActualizarMiPerfilRequest request,
        [FromServices] IValidator<ActualizarMiPerfilRequest> validator,
        CancellationToken cancellationToken)
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(sub, out var userId))
        {
            return Unauthorized();
        }

        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var updated = await _authService.UpdateCurrentUserProfileAsync(userId, request, cancellationToken);
        return Ok(updated);
    }

    [HttpPatch("me/password")]
    [Authorize]
    public async Task<IActionResult> ChangeMyPassword(
        [FromBody] CambiarMiPasswordRequest request,
        [FromServices] IValidator<CambiarMiPasswordRequest> validator,
        CancellationToken cancellationToken)
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(sub, out var userId))
        {
            return Unauthorized();
        }

        await validator.ValidateAndThrowAsync(request, cancellationToken);
        await _authService.ChangeCurrentUserPasswordAsync(userId, request, cancellationToken);
        return NoContent();
    }

    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout()
    {
        var jti = User.FindFirstValue("jti");
        var expRaw = User.FindFirstValue("exp");

        if (!string.IsNullOrWhiteSpace(jti))
        {
            var expiresAt = long.TryParse(expRaw, out var expUnix)
                ? DateTimeOffset.FromUnixTimeSeconds(expUnix)
                : DateTimeOffset.UtcNow.AddHours(8);

            _tokenRevocationService.Revoke(jti, expiresAt);
        }

        return Ok(new { message = "Sesión cerrada correctamente." });
    }
}
