namespace Sentinel.Domain.Entities;

public enum SearchStatus
{
    Active,
    Paused,
}

/// <summary>
/// A configured marketplace search. Any keyword matches, excluded terms
/// block (Q4); no maximum-price filter (Q5); runs against all enabled
/// providers (Q6); price-drop threshold and run frequency are
/// parameterizable per Search (Q8, Q11) with editable defaults (D1, D2).
/// </summary>
public sealed class Search : Entity
{
    public const decimal DefaultPriceDropThresholdPercent = 5m;   // D1
    public const decimal DefaultPriceDropThresholdAmount = 10m;   // D1 (BRL)
    public const string DefaultThresholdCurrency = "BRL";         // D1
    public static readonly TimeSpan DefaultRunInterval = TimeSpan.FromDays(1); // D2

    private Search() { }

    public Search(
        Guid workspaceId,
        string name,
        IReadOnlyList<string> keywords,
        IReadOnlyList<string>? excludedTerms = null,
        Guid? collectionId = null)
    {
        WorkspaceId = workspaceId;
        CollectionId = collectionId; // Q3: Collection is optional.
        Name = RequireText(name, nameof(name));
        Keywords = NormalizeTerms(keywords, nameof(keywords));
        if (Keywords.Count == 0)
            throw new ArgumentException("A Search needs at least one keyword.", nameof(keywords));
        ExcludedTerms = NormalizeTerms(excludedTerms ?? [], nameof(excludedTerms));
        PriceDropThresholdPercent = DefaultPriceDropThresholdPercent;
        PriceDropThresholdAmount = DefaultPriceDropThresholdAmount;
        ThresholdCurrency = DefaultThresholdCurrency;
        RunInterval = DefaultRunInterval;
        Status = SearchStatus.Active;
    }

    public Guid WorkspaceId { get; private set; }
    public Guid? CollectionId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public List<string> Keywords { get; private set; } = [];
    public List<string> ExcludedTerms { get; private set; } = [];
    public decimal PriceDropThresholdPercent { get; private set; }
    public decimal PriceDropThresholdAmount { get; private set; }
    public string ThresholdCurrency { get; private set; } = DefaultThresholdCurrency;
    public TimeSpan RunInterval { get; private set; }
    public SearchStatus Status { get; private set; }
    public DateTimeOffset? LastRunAtUtc { get; private set; }

    /// <summary>Q4: any keyword matches (OR); an excluded term blocks.</summary>
    public bool Matches(string title)
    {
        ArgumentNullException.ThrowIfNull(title);
        if (ExcludedTerms.Any(term => title.Contains(term, StringComparison.OrdinalIgnoreCase)))
            return false;
        return Keywords.Any(keyword => title.Contains(keyword, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Q8: a drop alerts when either the percentage threshold or the
    /// currency-matched amount threshold is reached. The caller must ensure
    /// both observations use the same known currency.
    /// </summary>
    public bool IsPriceDrop(decimal previousPrice, decimal currentPrice, string? listingCurrency)
    {
        if (previousPrice <= 0 || currentPrice >= previousPrice
            || string.IsNullOrWhiteSpace(listingCurrency))
            return false;

        var drop = previousPrice - currentPrice;
        var dropPercent = drop / previousPrice * 100m;
        var reachesPercentThreshold = dropPercent >= PriceDropThresholdPercent;
        var reachesAmountThreshold = string.Equals(
            listingCurrency.Trim(), ThresholdCurrency, StringComparison.OrdinalIgnoreCase)
            && drop >= PriceDropThresholdAmount;

        return reachesPercentThreshold || reachesAmountThreshold;
    }

    public void SetPriceDropThreshold(decimal percent, decimal amount, string currency, DateTimeOffset nowUtc)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(percent);
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        PriceDropThresholdPercent = percent;
        PriceDropThresholdAmount = amount;
        ThresholdCurrency = RequireText(currency, nameof(currency)).ToUpperInvariant();
        Touch(nowUtc);
    }

    public void SetRunInterval(TimeSpan interval, DateTimeOffset nowUtc)
    {
        if (interval <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(interval), "Run interval must be positive.");
        RunInterval = interval;
        Touch(nowUtc);
    }

    public void MoveToCollection(Guid? collectionId, DateTimeOffset nowUtc)
    {
        CollectionId = collectionId;
        Touch(nowUtc);
    }

    public void Pause(DateTimeOffset nowUtc)
    {
        Status = SearchStatus.Paused;
        Touch(nowUtc);
    }

    public void Resume(DateTimeOffset nowUtc)
    {
        Status = SearchStatus.Active;
        Touch(nowUtc);
    }

    public void RecordRun(DateTimeOffset nowUtc)
    {
        LastRunAtUtc = nowUtc;
        Touch(nowUtc);
    }

    private static List<string> NormalizeTerms(IReadOnlyList<string> terms, string parameterName) =>
        terms.Select(term => RequireText(term, parameterName))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
}
