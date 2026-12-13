namespace Sentinel.Domain.Entities;

public enum InboxState
{
    New,
    Read,
    Ignored,
    Saved,
}

/// <summary>
/// A marketplace listing found by a Search, identified by provider +
/// external ID (Q7). Inbox states are new/read/ignored/saved; an ignored
/// Listing returns to the inbox on a price drop within the Search
/// threshold (Q9). Ended listings are marked ended, never deleted (Q13).
/// </summary>
public sealed class Listing : Entity
{
    private readonly List<PriceHistory> _priceHistory = [];

    private Listing() { }

    public Listing(
        Guid searchId,
        string provider,
        string externalId,
        string title,
        string url,
        decimal? price,
        string? currency,
        DateTimeOffset seenAtUtc)
    {
        SearchId = searchId;
        Provider = RequireText(provider, nameof(provider));
        ExternalId = RequireText(externalId, nameof(externalId));
        Title = RequireText(title, nameof(title));
        Url = RequireText(url, nameof(url));
        CurrentPrice = price;
        Currency = string.IsNullOrWhiteSpace(currency) ? null : currency.Trim().ToUpperInvariant();
        State = InboxState.New;
        FirstSeenAtUtc = seenAtUtc;
        LastSeenAtUtc = seenAtUtc;
        if (price is not null)
            _priceHistory.Add(new PriceHistory(Id, price.Value, Currency, seenAtUtc));
    }

    public Guid SearchId { get; private set; }
    public string Provider { get; private set; } = string.Empty;
    public string ExternalId { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Url { get; private set; } = string.Empty;
    public decimal? CurrentPrice { get; private set; }
    public string? Currency { get; private set; }
    public InboxState State { get; private set; }
    public DateTimeOffset FirstSeenAtUtc { get; private set; }
    public DateTimeOffset LastSeenAtUtc { get; private set; }
    public DateTimeOffset? EndedAtUtc { get; private set; }
    public bool IsEnded => EndedAtUtc is not null;

    public IReadOnlyList<PriceHistory> PriceHistory => _priceHistory;

    public void MarkAsRead(DateTimeOffset nowUtc) => SetState(InboxState.Read, nowUtc);
    public void Ignore(DateTimeOffset nowUtc) => SetState(InboxState.Ignored, nowUtc);
    public void Save(DateTimeOffset nowUtc) => SetState(InboxState.Saved, nowUtc);

    /// <summary>
    /// Records an observed price. Returns true when the drop reaches the
    /// Search threshold (Q8) and should alert; an ignored Listing then
    /// returns to the inbox as New (Q9).
    /// </summary>
    public bool ApplyObservedPrice(decimal price, string? currency, Search search, DateTimeOffset nowUtc)
    {
        ArgumentNullException.ThrowIfNull(search);
        var previousPrice = CurrentPrice;
        CurrentPrice = price;
        Currency = string.IsNullOrWhiteSpace(currency) ? Currency : currency.Trim().ToUpperInvariant();
        LastSeenAtUtc = nowUtc;
        EndedAtUtc = null;
        _priceHistory.Add(new PriceHistory(Id, price, Currency, nowUtc));
        Touch(nowUtc);

        var alert = previousPrice is not null && search.IsPriceDrop(previousPrice.Value, price);
        if (alert && State == InboxState.Ignored)
            State = InboxState.New;
        return alert;
    }

    public void MarkEnded(DateTimeOffset nowUtc)
    {
        EndedAtUtc ??= nowUtc;
        Touch(nowUtc);
    }

    private void SetState(InboxState state, DateTimeOffset nowUtc)
    {
        State = state;
        Touch(nowUtc);
    }
}
