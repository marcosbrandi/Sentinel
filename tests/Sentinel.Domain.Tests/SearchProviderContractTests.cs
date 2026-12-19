using Sentinel.Domain.SearchProviders;

namespace Sentinel.Domain.Tests;

public sealed class SearchProviderContractTests
{
    [Fact]
    public void SearchResult_CarriesProviderListingsAndHealth()
    {
        var listing = new ProviderListing("ext-1", "Rock Raro Volume 1", "https://example.invalid/item", 220m, "BRL");
        var result = new SearchResult("Mercado Livre", [listing], TimeSpan.FromMilliseconds(520), true, null);

        Assert.True(result.Success);
        Assert.Single(result.Listings);
        Assert.Equal("Rock Raro Volume 1", result.Listings[0].Title);
    }
}
