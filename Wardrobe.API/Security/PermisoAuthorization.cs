using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace Wardrobe.API.Security;

/// <summary>
/// Requiere que el usuario autenticado posea el código de permiso indicado.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class TienePermisoAttribute : AuthorizeAttribute
{
    public const string PolicyPrefix = "Permiso:";

    public TienePermisoAttribute(string permisoCode)
    {
        Policy = $"{PolicyPrefix}{permisoCode}";
    }
}

public sealed class PermisoRequirement : IAuthorizationRequirement
{
    public string PermisoCode { get; }

    public PermisoRequirement(string permisoCode)
    {
        PermisoCode = permisoCode;
    }
}

public sealed class PermisoAuthorizationHandler : AuthorizationHandler<PermisoRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermisoRequirement requirement)
    {
        var tienePermiso = context.User.Claims.Any(c =>
            c.Type == "permissions" &&
            string.Equals(c.Value, requirement.PermisoCode, StringComparison.OrdinalIgnoreCase));

        if (tienePermiso)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

public sealed class PermisoAuthorizationPolicyProvider : IAuthorizationPolicyProvider
{
    private readonly DefaultAuthorizationPolicyProvider _fallback;

    public PermisoAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options)
    {
        _fallback = new DefaultAuthorizationPolicyProvider(options);
    }

    public Task<AuthorizationPolicy> GetDefaultPolicyAsync()
        => _fallback.GetDefaultPolicyAsync();

    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync()
        => _fallback.GetFallbackPolicyAsync();

    public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (policyName.StartsWith(TienePermisoAttribute.PolicyPrefix, StringComparison.OrdinalIgnoreCase))
        {
            var permisoCode = policyName[TienePermisoAttribute.PolicyPrefix.Length..];
            var policy = new AuthorizationPolicyBuilder()
                .AddRequirements(new PermisoRequirement(permisoCode))
                .Build();

            return Task.FromResult<AuthorizationPolicy?>(policy);
        }

        return _fallback.GetPolicyAsync(policyName);
    }
}
