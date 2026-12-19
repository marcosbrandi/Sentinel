namespace Sentinel.Domain.Entities;

/// <summary>One observed price of a Listing; kept forever (Q13).</summary>
public sealed class PriceHistory : Entity
{
    private PriceHistory() { }

    public PriceHistory(Guid listingId, decimal price, string? currency, DateTimeOffset observedAtUtc)
    {
        ListingId = listingId;
        Price = price;
        Currency = string.IsNullOrWhiteSpace(currency) ? null : currency.Trim().ToUpperInvariant();
        ObservedAtUtc = observedAtUtc;
    }

    public Guid ListingId { get; private set; }
    public decimal Price { get; private set; }
    public string? Currency { get; private set; }
    public DateTimeOffset ObservedAtUtc { get; private set; }
}
