using RetailLoyalty.Domain.Catalogue;
using RetailLoyalty.Domain.Retailers;

namespace RetailLoyalty.Domain.Tests;

/// <summary>Store, canonical product and listing rules for W3.</summary>
public sealed class CatalogueEntityTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 13, 10, 0, 0, TimeSpan.Zero);
    private static readonly Guid Retailer = Guid.Parse("11111111-1111-4111-8111-111111111111");

    [Fact]
    public void Store_is_simulated_and_trims_its_text()
    {
        var store = Store.CreateSimulated(
            Guid.NewGuid(),
            Retailer,
            "  Northgate High Street ",
            " Manchester ",
            Now);

        Assert.True(store.IsSimulated);
        Assert.Equal("Northgate High Street", store.Name);
        Assert.Equal("Manchester", store.Town);
    }

    [Theory]
    [InlineData("", "Manchester")]
    [InlineData(" ", "Manchester")]
    [InlineData("Northgate High Street", "")]
    public void Store_rejects_empty_text(string name, string town)
    {
        Assert.Throws<ArgumentException>(() =>
            Store.CreateSimulated(Guid.NewGuid(), Retailer, name, town, Now));
    }

    [Fact]
    public void Store_rejects_an_empty_retailer_or_id()
    {
        Assert.Throws<ArgumentException>(() =>
            Store.CreateSimulated(Guid.Empty, Retailer, "Northgate High Street", "Manchester", Now));
        Assert.Throws<ArgumentException>(() =>
            Store.CreateSimulated(Guid.NewGuid(), Guid.Empty, "Northgate High Street", "Manchester", Now));
    }

    [Fact]
    public void Canonical_product_keeps_the_gtin_and_unit()
    {
        var product = CanonicalProduct.Create(
            "5060000000016",
            "Harbour Mill Porridge Oats",
            "Harbour Mill",
            "Breakfast",
            "1 kg",
            Now);

        Assert.Equal("5060000000016", product.Gtin);
        Assert.Equal("1 kg", product.Unit);
        Assert.NotEqual(Guid.Empty, product.Id);
    }

    [Theory]
    [InlineData("5060000000017")]
    [InlineData("")]
    public void Canonical_product_rejects_a_bad_gtin(string gtin)
    {
        Assert.Throws<ArgumentException>(() =>
            CanonicalProduct.Create(gtin, "Oats", "Harbour Mill", "Breakfast", "1 kg", Now));
    }

    [Fact]
    public void Canonical_product_rejects_an_empty_name()
    {
        Assert.Throws<ArgumentException>(() =>
            CanonicalProduct.Create("5060000000016", " ", "Harbour Mill", "Breakfast", "1 kg", Now));
    }

    [Fact]
    public void Listing_starts_unlinked_until_the_match_is_applied()
    {
        var listing = NewListing();

        Assert.Equal(Guid.Empty, listing.CanonicalProductId);
        Assert.Equal("2.15", listing.Price.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
    }

    [Fact]
    public void Listing_stores_the_match_decision()
    {
        var listing = NewListing();
        var canonicalId = Guid.NewGuid();

        listing.ApplyMatch(
            canonicalId,
            new MatchDecision(MatchMethod.GtinExact, 75, MatchState.NeedsReview),
            Now.AddMinutes(1));

        Assert.Equal(canonicalId, listing.CanonicalProductId);
        Assert.Equal(MatchMethod.GtinExact, listing.MatchMethod);
        Assert.Equal(75, listing.MatchConfidence);
        Assert.Equal(MatchState.NeedsReview, listing.MatchState);
    }

    [Fact]
    public void Listing_rejects_a_confidence_outside_zero_to_one_hundred()
    {
        var listing = NewListing();

        Assert.Throws<ArgumentOutOfRangeException>(() => listing.ApplyMatch(
            Guid.NewGuid(),
            new MatchDecision(MatchMethod.GtinExact, 101, MatchState.Matched),
            Now));
    }

    [Fact]
    public void Listing_rejects_an_empty_canonical_id()
    {
        var listing = NewListing();

        Assert.Throws<ArgumentException>(() => listing.ApplyMatch(
            Guid.Empty,
            new MatchDecision(MatchMethod.GtinNew, 100, MatchState.Matched),
            Now));
    }

    [Fact]
    public void Refresh_values_updates_the_price_and_source()
    {
        var listing = NewListing();

        listing.RefreshValues(
            "Harbour Mill Porridge Oats",
            "Harbour Mill",
            "Breakfast",
            "1 kg",
            2.40m,
            "GBP",
            "Simulated source: Larkspur Local",
            Now.AddMinutes(5),
            Now.AddMinutes(6));

        Assert.Equal(2.40m, listing.Price);
        Assert.Equal("Simulated source: Larkspur Local", listing.SourceLabel);
        Assert.Equal(Now.AddMinutes(6), listing.UpdatedAt);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1.999)]
    public void Listing_rejects_a_bad_price(decimal price)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RetailerListing.Create(
            Retailer,
            "5060000000016",
            "Harbour Mill Porridge Oats",
            "Harbour Mill",
            "Breakfast",
            "1 kg",
            price,
            "GBP",
            "Simulated source: Northgate Market",
            Now,
            Now));
    }

    [Fact]
    public void Listing_rejects_a_bad_currency_and_empty_source()
    {
        Assert.Throws<ArgumentException>(() => RetailerListing.Create(
            Retailer, "5060000000016", "Oats", "Harbour Mill", "Breakfast", "1 kg",
            2.15m, "gbp", "Simulated", Now, Now));

        Assert.Throws<ArgumentException>(() => RetailerListing.Create(
            Retailer, "5060000000016", "Oats", "Harbour Mill", "Breakfast", "1 kg",
            2.15m, "GBP", " ", Now, Now));
    }

    [Fact]
    public void Listing_rejects_a_bad_gtin()
    {
        Assert.Throws<ArgumentException>(() => RetailerListing.Create(
            Retailer, "5060000000017", "Oats", "Harbour Mill", "Breakfast", "1 kg",
            2.15m, "GBP", "Simulated", Now, Now));
    }

    private static RetailerListing NewListing() => RetailerListing.Create(
        Retailer,
        "5060000000016",
        "Harbour Mill Porridge Oats",
        "Harbour Mill",
        "Breakfast",
        "1 kg",
        2.15m,
        "GBP",
        "Simulated source: Northgate Market",
        Now,
        Now);
}
