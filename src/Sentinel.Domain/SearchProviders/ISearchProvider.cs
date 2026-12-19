namespace Sentinel.Domain.SearchProviders;

/// <summary>
/// A marketplace search provider plugin (eBay, Discogs, Mercado Livre, ...).
/// Providers know nothing about each other; adding a marketplace means
/// implementing this contract and registering it in dependency injection.
/// </summary>
public interface ISearchProvider
{
    string Name { get; }

    Task<SearchResult> SearchAsync(SearchDefinition definition, CancellationToken cancellationToken);
}

public sealed record SearchDefinition(string Name, IReadOnlyList<string> Keywords);

public sealed record SearchResult(
    string Provider,
    IReadOnlyList<ProviderListing> Listings,
    TimeSpan Elapsed,
    bool Success,
    string? Error);

public sealed record ProviderListing(string ExternalId, string Title, string Url, decimal? Price, string? Currency);
