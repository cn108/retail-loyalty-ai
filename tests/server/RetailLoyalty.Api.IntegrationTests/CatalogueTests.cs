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
        new("fernway-pharmacy-home", DemoDataSeeder.FernwayRetailerId, DateTimeOffset.UtcNow, true, items);
}
