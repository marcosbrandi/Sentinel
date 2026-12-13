namespace Sentinel.Domain.Entities;

/// <summary>Base entity: UUIDv7 identity, timestamps and soft delete (Q14).</summary>
public abstract class Entity
{
    protected Entity()
    {
        Id = Guid.CreateVersion7();
        CreatedAtUtc = DateTimeOffset.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid Id { get; protected set; }
    public DateTimeOffset CreatedAtUtc { get; protected set; }
    public DateTimeOffset UpdatedAtUtc { get; protected set; }
    public bool IsDeleted { get; protected set; }
    public DateTimeOffset? DeletedAtUtc { get; protected set; }

    public void SoftDelete(DateTimeOffset nowUtc)
    {
        if (IsDeleted) return;
        IsDeleted = true;
        DeletedAtUtc = nowUtc;
        UpdatedAtUtc = nowUtc;
    }

    protected void Touch(DateTimeOffset nowUtc) => UpdatedAtUtc = nowUtc;

    protected static string RequireText(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value.Trim();
    }
}
