using Sentinel.Domain.Entities;

namespace Sentinel.Domain.Tests;

public sealed class DomainRulesTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 13, 12, 0, 0, TimeSpan.Zero);

    private static Search NewSearch() =>
        new(Guid.CreateVersion7(), "Rock Raro", ["Rock Raro", "Wagner Xavier"], ["PDF", "copy"]);

    [Fact]
    public void Workspace_DefaultsDigestToSevenAm_Editable()
    {
        var workspace = new Workspace("https://issuer.example", "subject-1", "America/Sao_Paulo");
        Assert.Equal(new TimeOnly(7, 0), workspace.DigestTime); // D3
        workspace.SetDigestSchedule(new TimeOnly(20, 30), "America/Sao_Paulo", Now);
        Assert.Equal(new TimeOnly(20, 30), workspace.DigestTime);
        Assert.Equal(7, workspace.Id.Version); // UUIDv7
    }

    [Fact]
    public void Search_CollectionIsOptional_AndDefaultsApply()
    {
        var search = NewSearch();
        Assert.Null(search.CollectionId); // Q3
        Assert.Equal(5m, search.PriceDropThresholdPercent); // D1
        Assert.Equal(10m, search.PriceDropThresholdAmount); // D1
        Assert.Equal("BRL", search.ThresholdCurrency);
        Assert.Equal(TimeSpan.FromDays(1), search.RunInterval); // D2
        Assert.Equal(SearchStatus.Active, search.Status);
    }

    [Fact]
    public void Search_AnyKeywordMatches_ExcludedTermBlocks()
    {
        var search = NewSearch();
        Assert.True(search.Matches("Wagner Xavier - rarities")); // Q4 OR
        Assert.True(search.Matches("rock raro volume 1"));
        Assert.False(search.Matches("Rock Raro PDF")); // excluded blocks
        Assert.False(search.Matches("Some other book"));
    }

    [Fact]
    public void Search_RequiresAtLeastOneKeyword()
    {
        Assert.Throws<ArgumentException>(() =>
            new Search(Guid.CreateVersion7(), "Empty", []));
    }

    [Theory]
    [InlineData(300, 284, true)]   // 5.33% drop reaches percent threshold
    [InlineData(1000, 990, true)]  // R$ 10 drop reaches amount threshold
    [InlineData(300, 295, false)]  // neither threshold reached
    [InlineData(300, 300, false)]  // no drop
    [InlineData(300, 320, false)]  // increase
    public void Search_PriceDropThreshold_PercentOrAmountWhicheverFirst(
        decimal previous, decimal current, bool expected)
    {
        Assert.Equal(expected, NewSearch().IsPriceDrop(previous, current, "BRL")); // Q8/D1
    }

    [Fact]
    public void Search_AmountThresholdAppliesOnlyInConfiguredCurrency()
    {
        var search = NewSearch();
        search.SetPriceDropThreshold(100m, 10m, "BRL", Now);

        Assert.True(search.IsPriceDrop(100m, 89m, "BRL"));
        Assert.False(search.IsPriceDrop(100m, 89m, "USD"));
        Assert.False(search.IsPriceDrop(100m, 89m, null));
    }

    [Fact]
    public void Search_PercentageThresholdIsIndependentOfConfiguredAmountCurrency()
    {
        var search = NewSearch();
        search.SetPriceDropThreshold(5m, 10m, "BRL", Now);

        Assert.True(search.IsPriceDrop(100m, 94m, "USD"));
    }

    [Fact]
    public void Search_ThresholdAndFrequencyAreEditablePerSearch()
    {
        var search = NewSearch();
        search.SetPriceDropThreshold(10m, 50m, "usd", Now);
        search.SetRunInterval(TimeSpan.FromHours(6), Now);
        Assert.Equal(10m, search.PriceDropThresholdPercent);
        Assert.Equal("USD", search.ThresholdCurrency);
        Assert.Equal(TimeSpan.FromHours(6), search.RunInterval);
        search.Pause(Now);
        Assert.Equal(SearchStatus.Paused, search.Status);
        search.Resume(Now);
        Assert.Equal(SearchStatus.Active, search.Status);
    }

    [Fact]
    public void Listing_InboxStates_AndIgnoredReturnsOnPriceDrop()
    {
        var search = NewSearch();
        var listing = new Listing(search.Id, "Discogs", "ext-1", "Rock Raro Volume 1",
            "https://example.invalid/item", 450m, "BRL", Now);
        Assert.Equal(InboxState.New, listing.State); // Q9

        listing.Ignore(Now);
        var smallDrop = listing.ApplyObservedPrice(445m, "BRL", search, Now);
        Assert.False(smallDrop);
        Assert.Equal(InboxState.Ignored, listing.State);

        var bigDrop = listing.ApplyObservedPrice(250m, "BRL", search, Now);
        Assert.True(bigDrop);
        Assert.Equal(InboxState.New, listing.State); // Q9: ignored returns

        listing.MarkAsRead(Now);
        Assert.Equal(InboxState.Read, listing.State);
        listing.Save(Now);
        Assert.Equal(InboxState.Saved, listing.State);
        Assert.Equal(3, listing.PriceHistory.Count); // Q13: history kept
    }

    [Fact]
    public void Listing_DoesNotAlertWhenObservedCurrencyIsMissing()
    {
        var search = NewSearch();
        var listing = new Listing(search.Id, "Discogs", "ext-missing", "Title",
            "https://example.invalid/item", 100m, "BRL", Now);

        var alert = listing.ApplyObservedPrice(80m, null, search, Now);

        Assert.False(alert);
        Assert.Equal("BRL", listing.Currency); // retain last known display currency
        Assert.Null(listing.PriceHistory[^1].Currency); // observation itself has no currency
    }

    [Fact]
    public void Listing_DoesNotAlertWhenObservedCurrencyChanges()
    {
        var search = NewSearch();
        var listing = new Listing(search.Id, "Discogs", "ext-change", "Title",
            "https://example.invalid/item", 100m, "BRL", Now);

        var changedCurrency = listing.ApplyObservedPrice(50m, "USD", search, Now);
        var sameCurrencyDrop = listing.ApplyObservedPrice(40m, "USD", search, Now);

        Assert.False(changedCurrency); // do not compare BRL with USD
        Assert.True(sameCurrencyDrop); // percentage threshold applies within USD
        Assert.Equal("USD", listing.Currency);
        Assert.Equal("USD", listing.PriceHistory[^1].Currency);
    }

    [Fact]
    public void Listing_EndedIsMarkedNotDeleted()
    {
        var search = NewSearch();
        var listing = new Listing(search.Id, "Discogs", "ext-2", "Title",
            "https://example.invalid/item", 100m, "BRL", Now);
        listing.MarkEnded(Now);
        Assert.True(listing.IsEnded);
        Assert.False(listing.IsDeleted); // Q13
    }

    [Fact]
    public void ApiKey_StoresHashOnly_AndVerifies()
    {
        var apiKey = ApiKey.Create(Guid.CreateVersion7(), "Rockpedia", "sentinel_test_key_value");
        Assert.NotEqual("sentinel_test_key_value", apiKey.KeyHash); // Q16/D4
        Assert.Equal(64, apiKey.KeyHash.Length);
        Assert.True(apiKey.Verify("sentinel_test_key_value"));
        Assert.False(apiKey.Verify("wrong_key_value"));
        apiKey.Revoke(Now);
        Assert.False(apiKey.Verify("sentinel_test_key_value"));
    }

    [Fact]
    public void SoftDelete_MarksRecordRecoverable()
    {
        var collection = new Collection(Guid.CreateVersion7(), "Rock");
        collection.SoftDelete(Now);
        Assert.True(collection.IsDeleted); // Q14
        Assert.Equal(Now, collection.DeletedAtUtc);
    }
}
