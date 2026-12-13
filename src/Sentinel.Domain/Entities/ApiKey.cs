using System.Security.Cryptography;
using System.Text;

namespace Sentinel.Domain.Entities;

/// <summary>
/// Integration API key belonging to the user/Workspace (Q16, D4), scoped to
/// creating a Search and reading results. Only the SHA-256 hash is stored,
/// never the plain key.
/// </summary>
public sealed class ApiKey : Entity
{
    private ApiKey() { }

    private ApiKey(Guid workspaceId, string name, string keyHash, string keyPrefix)
    {
        WorkspaceId = workspaceId;
        Name = name;
        KeyHash = keyHash;
        KeyPrefix = keyPrefix;
    }

    public Guid WorkspaceId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string KeyHash { get; private set; } = string.Empty;

    /// <summary>Short non-secret prefix so the owner can recognize the key.</summary>
    public string KeyPrefix { get; private set; } = string.Empty;
    public DateTimeOffset? LastUsedAtUtc { get; private set; }
    public DateTimeOffset? RevokedAtUtc { get; private set; }
    public bool IsRevoked => RevokedAtUtc is not null;

    public static ApiKey Create(Guid workspaceId, string name, string plainKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(plainKey);
        var prefix = plainKey.Length <= 8 ? plainKey : plainKey[..8];
        return new ApiKey(workspaceId, RequireText(name, nameof(name)), Hash(plainKey), prefix);
    }

    public bool Verify(string plainKey) =>
        !IsRevoked
        && !IsDeleted
        && CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(KeyHash),
            Encoding.UTF8.GetBytes(Hash(plainKey)));

    public void RecordUse(DateTimeOffset nowUtc)
    {
        LastUsedAtUtc = nowUtc;
        Touch(nowUtc);
    }

    public void Revoke(DateTimeOffset nowUtc)
    {
        RevokedAtUtc ??= nowUtc;
        Touch(nowUtc);
    }

    public static string Hash(string plainKey) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(plainKey)));
}
