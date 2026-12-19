namespace Sentinel.Domain.Entities;

/// <summary>Optional organizational grouping of Searches (Q3).</summary>
public sealed class Collection : Entity
{
    private Collection() { }

    public Collection(Guid workspaceId, string name)
    {
        WorkspaceId = workspaceId;
        Name = RequireText(name, nameof(name));
    }

    public Guid WorkspaceId { get; private set; }
    public string Name { get; private set; } = string.Empty;

    public void Rename(string name, DateTimeOffset nowUtc)
    {
        Name = RequireText(name, nameof(name));
        Touch(nowUtc);
    }
}
