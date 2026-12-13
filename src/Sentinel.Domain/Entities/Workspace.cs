namespace Sentinel.Domain.Entities;

/// <summary>
/// One private Workspace per user (Q1), created on first Auth-Gateway
/// sign-in (Q2) and keyed by validated iss + sub, never by email.
/// </summary>
public sealed class Workspace : Entity
{
    private Workspace() { }

    public Workspace(string issuer, string subject, string timeZoneId)
    {
        Issuer = RequireText(issuer, nameof(issuer));
        Subject = RequireText(subject, nameof(subject));
        TimeZoneId = RequireText(timeZoneId, nameof(timeZoneId));
        DigestTime = new TimeOnly(7, 0); // D3 default, editable per user.
    }

    public string Issuer { get; private set; } = string.Empty;
    public string Subject { get; private set; } = string.Empty;

    /// <summary>Daily digest time in the user's timezone (Q10, D3).</summary>
    public TimeOnly DigestTime { get; private set; }
    public string TimeZoneId { get; private set; } = string.Empty;

    public void SetDigestSchedule(TimeOnly digestTime, string timeZoneId, DateTimeOffset nowUtc)
    {
        DigestTime = digestTime;
        TimeZoneId = RequireText(timeZoneId, nameof(timeZoneId));
        Touch(nowUtc);
    }
}
