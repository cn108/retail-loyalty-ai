using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Domain.Connectors;
using RetailLoyalty.Infrastructure.Connectors.Simulated;
using RetailLoyalty.Infrastructure.Persistence;
using RetailLoyalty.Infrastructure.Persistence.Seed;
using static RetailLoyalty.Api.IntegrationTests.AuthTestClient;

namespace RetailLoyalty.Api.IntegrationTests;

/// <summary>
/// Stored catalogue, canonical products, GTIN-first matching and match confidence
/// over the real API and PostgreSQL (W3).
/// </summary>
public sealed class CatalogueTests(AuthApiFactory factory) : IClassFixture<AuthApiFactory>
{
    [Fact]
    public async Task Import_links_both_retailers_to_one_canonical_product_and_the_api_shows_it()
    {
        await factory.EnsureDatabaseAsync();

        using var scope = factory.Services.CreateScope();
        var importer = scope.ServiceProvider.GetRequiredService<ICatalogueImporter>();
        var clock = new FixedClock(DateTimeOffset.UtcNow);

        await importer.ImportAsync(
            DemoDataSeeder.NorthgateRetailerId,
            await new NorthgateConnector(clock).FetchCatalogueAsync(CancellationToken.None),
            CancellationToken.None);
        await importer.ImportAsync(
            DemoDataSeeder.LarkspurRetailerId,
            await new LarkspurConnector(clock).FetchCatalogueAsync(CancellationToken.None),
            CancellationToken.None);

        using var northgate = await SignInAsync(factory, DemoDataSeeder.NorthgateAdminEmail);
        var northgatePath = $"/api/v1/admin/retailer/{DemoDataSeeder.NorthgateRetailerId}";
        var northgateCatalogue = await northgate.GetFromJsonAsync<CatalogueDto>($"{northgatePath}/catalogue");

        Assert.NotNull(northgateCatalogue);
        Assert.Equal(6, northgateCatalogue.Summary.Listings);
        Assert.Equal(6, northgateCatalogue.Summary.CanonicalProducts);
        Assert.Equal(0, northgateCatalogue.Summary.NeedsReview);

        var northgateShared = Assert.Single(
            northgateCatalogue.Listings,
            listing => listing.Gtin == "5060000000016");
        Assert.Equal("Matched", northgateShared.MatchState);
        Assert.Equal(100, northgateShared.MatchConfidence);
        Assert.Equal("Harbour Mill Porridge Oats", northgateShared.CanonicalName);
        Assert.Equal("GBP", northgateShared.Currency);

        using var larkspur = await SignInAsync(factory, DemoDataSeeder.LarkspurAdminEmail);
        var larkspurPath = $"/api/v1/admin/retailer/{DemoDataSeeder.LarkspurRetailerId}";
        var larkspurCatalogue = await larkspur.GetFromJsonAsync<CatalogueDto>($"{larkspurPath}/catalogue");
        var larkspurShared = Assert.Single(
            larkspurCatalogue!.Listings,
            listing => listing.Gtin == "5060000000016");

        // Same GTIN, so the same canonical product, at a different price.
        Assert.Equal(northgateShared.CanonicalProductId, larkspurShared.CanonicalProductId);
        Assert.Equal("GtinExact", larkspurShared.MatchMethod);
        Assert.NotEqual(northgateShared.Price, larkspurShared.Price);
    }

    [Fact]
    public async Task Importer_flags_a_unit_mismatch_for_review_without_merging()
    {
        await factory.EnsureDatabaseAsync();

        using var scope = factory.Services.CreateScope();
        var importer = scope.ServiceProvider.GetRequiredService<ICatalogueImporter>();
        var db = scope.ServiceProvider.GetRequiredService<RetailLoyaltyDbContext>();

        const string reviewedGtin = "5060000000405";
        const string newGtin = "5060000000412";

        var first = await importer.ImportAsync(
            DemoDataSeeder.FernwayRetailerId,
            Snapshot(Product(reviewedGtin, "Test Oats", "Test Brand", "500 g")),
            CancellationToken.None);
        Assert.Equal(1, first.Created);
        Assert.Equal(1, first.Matched);

        var second = await importer.ImportAsync(
            DemoDataSeeder.FernwayRetailerId,
            Snapshot(
                Product(reviewedGtin, "Test Oats", "Test Brand", "750 g"),
                Product(newGtin, "Test Soap", "Test Brand", "250 ml")),
            CancellationToken.None);

        Assert.Equal(1, second.Created);
        Assert.Equal(1, second.Updated);
        Assert.Equal(1, second.NeedsReview);

        var reviewed = await db.RetailerListings
            .SingleAsync(listing => listing.RetailerId == DemoDataSeeder.FernwayRetailerId
                && listing.Gtin == reviewedGtin);
        Assert.Equal("NeedsReview", reviewed.MatchState.ToString());
        Assert.Equal(75, reviewed.MatchConfidence);
        Assert.Equal("GtinExact", reviewed.MatchMethod.ToString());

        // The mismatch did not create a second canonical product.
        Assert.Equal(1, await db.CanonicalProducts.CountAsync(product => product.Gtin == reviewedGtin));

        var created = await db.RetailerListings.SingleAsync(listing =>
            listing.RetailerId == DemoDataSeeder.FernwayRetailerId && listing.Gtin == newGtin);
        Assert.Equal("GtinNew", created.MatchMethod.ToString());
        Assert.Equal(100, created.MatchConfidence);
    }

    [Fact]
    public async Task Stores_are_seeded_three_per_retailer()
    {
        await factory.EnsureDatabaseAsync();

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<RetailLoyaltyDbContext>();

        var stores = await db.Stores.AsNoTracking().ToListAsync();

        Assert.Equal(DemoDataSeeder.SeededStoreCount, stores.Count);
        Assert.Equal(3, stores.Count(store => store.RetailerId == DemoDataSeeder.NorthgateRetailerId));
        Assert.Equal(3, stores.Count(store => store.RetailerId == DemoDataSeeder.LarkspurRetailerId));
        Assert.Equal(3, stores.Count(store => store.RetailerId == DemoDataSeeder.FernwayRetailerId));
        Assert.All(stores, store => Assert.True(store.IsSimulated));
    }

    [Fact]
    public async Task Another_tenant_cannot_read_the_catalogue()
    {
        await factory.EnsureDatabaseAsync();
        using var northgate = await SignInAsync(factory, DemoDataSeeder.NorthgateAdminEmail);

        var response = await northgate.GetAsync(
            $"/api/v1/admin/retailer/{DemoDataSeeder.LarkspurRetailerId}/catalogue");

        AssertProblem(response, HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Catalogue_supports_search_match_state_filter_and_sort()
    {
        await factory.EnsureDatabaseAsync();

        using var scope = factory.Services.CreateScope();
        var importer = scope.ServiceProvider.GetRequiredService<ICatalogueImporter>();

        const string rollGtin = "5060000000504";
        const string soapGtin = "5060000000511";

        await importer.ImportAsync(
            DemoDataSeeder.LarkspurRetailerId,
            SnapshotFor(
                DemoDataSeeder.LarkspurRetailerId,
                Product(rollGtin, "Demo Search Roll", "Demo Bakery", "400 g"),
                Product(soapGtin, "Demo Search Soap", "Demo Home", "250 ml")),
            CancellationToken.None);

        // The same GTIN with a different unit goes to review and is never merged.
        await importer.ImportAsync(
            DemoDataSeeder.LarkspurRetailerId,
            SnapshotFor(
                DemoDataSeeder.LarkspurRetailerId,
                Product(rollGtin, "Demo Search Roll", "Demo Bakery", "800 g")),
            CancellationToken.None);

        using var larkspur = await SignInAsync(factory, DemoDataSeeder.LarkspurAdminEmail);
        var path = $"/api/v1/admin/retailer/{DemoDataSeeder.LarkspurRetailerId}/catalogue";

        var all = await larkspur.GetFromJsonAsync<CatalogueDto>(path);
        Assert.NotNull(all);
        Assert.True(all.Summary.Listings >= 2);

        var searched = await larkspur.GetFromJsonAsync<CatalogueDto>(
            $"{path}?search=demo%20search%20roll");
        Assert.NotNull(searched);
        var hit = Assert.Single(searched.Listings, listing => listing.Gtin == rollGtin);
        Assert.DoesNotContain(searched.Listings, listing => listing.Gtin == soapGtin);

        // A filter narrows the rows, not the summary counts.
        Assert.Equal(all.Summary.Listings, searched.Summary.Listings);
        Assert.Equal(1, searched.Summary.NeedsReview);

        var review = await larkspur.GetFromJsonAsync<CatalogueDto>($"{path}?matchState=NeedsReview");
        Assert.NotNull(review);
        Assert.NotEmpty(review.Listings);
        Assert.All(review.Listings, listing => Assert.Equal("NeedsReview", listing.MatchState));
        Assert.Contains(review.Listings, listing => listing.Gtin == rollGtin && listing.Unit == "800 g");

        var byPriceResponse = await larkspur.GetAsync($"{path}?sort=price");
        Assert.True(
            byPriceResponse.IsSuccessStatusCode,
            $"sort=price returned {(int)byPriceResponse.StatusCode}: {await byPriceResponse.Content.ReadAsStringAsync()}");
        var byPrice = await byPriceResponse.Content.ReadFromJsonAsync<CatalogueDto>();
        Assert.NotNull(byPrice);
        var prices = byPrice.Listings.Select(listing => listing.Price).ToList();
        Assert.Equal(prices.OrderBy(price => price).ToList(), prices);

        // A percent sign in the search text is escaped, so it matches nothing here.
        var escaped = await larkspur.GetFromJsonAsync<CatalogueDto>($"{path}?search=%25");
        Assert.NotNull(escaped);
        Assert.Empty(escaped.Listings);

        Assert.Equal("Demo Bakery", hit.Brand);
        Assert.False(string.IsNullOrWhiteSpace(hit.SourceLabel));

        var badState = await larkspur.GetAsync($"{path}?matchState=Nonsense");
        Assert.Equal(HttpStatusCode.BadRequest, badState.StatusCode);

        var longSearch = new string('a', 101);
        var badSearch = await larkspur.GetAsync($"{path}?search={longSearch}");
        AssertProblem(badSearch, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Product_detail_compares_retailers_and_hides_another_retailers_product()
    {
        await factory.EnsureDatabaseAsync();

        using var scope = factory.Services.CreateScope();
        var importer = scope.ServiceProvider.GetRequiredService<ICatalogueImporter>();
        var db = scope.ServiceProvider.GetRequiredService<RetailLoyaltyDbContext>();
        var clock = new FixedClock(DateTimeOffset.UtcNow);

        await importer.ImportAsync(
            DemoDataSeeder.NorthgateRetailerId,
            await new NorthgateConnector(clock).FetchCatalogueAsync(CancellationToken.None),
            CancellationToken.None);
        await importer.ImportAsync(
            DemoDataSeeder.LarkspurRetailerId,
            await new LarkspurConnector(clock).FetchCatalogueAsync(CancellationToken.None),
            CancellationToken.None);

        const string northgateOnlyGtin = "5060000000528";
        await importer.ImportAsync(
            DemoDataSeeder.NorthgateRetailerId,
            SnapshotFor(
                DemoDataSeeder.NorthgateRetailerId,
                Product(northgateOnlyGtin, "Demo Northgate Only", "Demo Brand", "1 each")),
            CancellationToken.None);

        using var larkspur = await SignInAsync(factory, DemoDataSeeder.LarkspurAdminEmail);
        var path = $"/api/v1/admin/retailer/{DemoDataSeeder.LarkspurRetailerId}/catalogue";
        var catalogue = await larkspur.GetFromJsonAsync<CatalogueDto>(path);
        Assert.NotNull(catalogue);

        var shared = Assert.Single(catalogue.Listings, listing => listing.Gtin == "5060000000016");
        var detail = await larkspur.GetFromJsonAsync<ProductDetailDto>(
            $"{path}/products/{shared.CanonicalProductId}");

        Assert.NotNull(detail);
        Assert.Equal("5060000000016", detail.Gtin);
        Assert.Equal(shared.CanonicalName, detail.Name);
        Assert.Equal(shared.CanonicalProductId, detail.CanonicalProductId);

        // The shared GTIN is listed by two simulated retailers.
        Assert.Equal(2, detail.Listings.Count);
        Assert.All(detail.Listings, listing => Assert.True(listing.UnitComparable));
        Assert.Equal(2, detail.ComparableListings);

        var own = Assert.Single(detail.Listings, listing => listing.IsOwnRetailer);
        Assert.Equal("Larkspur Local", own.RetailerName);
        Assert.Equal(own.Unit, detail.Unit);

        var lowest = detail.Listings.Min(listing => listing.Price);
        var highest = detail.Listings.Max(listing => listing.Price);
        Assert.Equal(lowest, detail.LowestComparablePrice);
        Assert.Equal(highest - lowest, detail.PriceDifference);
        Assert.Equal(
            detail.Listings.Single(listing => listing.Price == lowest).RetailerName,
            detail.CheapestRetailerName);

        // A product that only Northgate lists is not visible to Larkspur.
        var northgateOnlyId = await db.CanonicalProducts
            .Where(product => product.Gtin == northgateOnlyGtin)
            .Select(product => product.Id)
            .SingleAsync();
        var refused = await larkspur.GetAsync($"{path}/products/{northgateOnlyId}");
        AssertProblem(refused, HttpStatusCode.NotFound);

        var unknown = await larkspur.GetAsync($"{path}/products/{Guid.NewGuid()}");
        AssertProblem(unknown, HttpStatusCode.NotFound);
    }

    private static ConnectorProduct Product(string gtin, string name, string brand, string unit) =>
        ConnectorProduct.Create(
            gtin,
            name,
            brand,
            "Test",
            unit,
            1.00m,
            "GBP",
            "Simulated source: test",
            DateTimeOffset.UtcNow);

    private sealed class FixedClock(DateTimeOffset now) : IClock
    {
        public DateTimeOffset UtcNow { get; } = now;
    }

    private static ConnectorCatalogueSnapshot Snapshot(params ConnectorProduct[] items) =>
        SnapshotFor(DemoDataSeeder.FernwayRetailerId, items);

    private static ConnectorCatalogueSnapshot SnapshotFor(Guid retailerId, params ConnectorProduct[] items) =>
        new("simulated-demo", retailerId, DateTimeOffset.UtcNow, true, items);
}
