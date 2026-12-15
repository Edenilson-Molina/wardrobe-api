using System.Collections.Concurrent;
using Wardrobe.Application.Interfaces;

namespace Wardrobe.Infrastructure.Security;

/// <summary>
/// Registro en memoria de tokens revocados (por jti) hasta su fecha de expiración.
/// </summary>
public sealed class TokenRevocationService : ITokenRevocationService
{
    private readonly ConcurrentDictionary<string, DateTimeOffset> _revokedTokens = new(StringComparer.Ordinal);

    public void Revoke(string jti, DateTimeOffset expiresAt)
    {
        if (string.IsNullOrWhiteSpace(jti))
        {
            return;
        }

        CleanupExpired();
        _revokedTokens[jti] = expiresAt;
    }

    public bool IsRevoked(string jti)
    {
        if (string.IsNullOrWhiteSpace(jti))
        {
            return false;
        }

        if (!_revokedTokens.TryGetValue(jti, out var expiresAt))
        {
            return false;
        }

        if (expiresAt <= DateTimeOffset.UtcNow)
        {
            _revokedTokens.TryRemove(jti, out _);
            return false;
        }

        return true;
    }

    private void CleanupExpired()
    {
        var now = DateTimeOffset.UtcNow;
        foreach (var entry in _revokedTokens)
        {
            if (entry.Value <= now)
            {
                _revokedTokens.TryRemove(entry.Key, out _);
            }
        }
    }
}
