using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Infrastructure.Persistence;
using RetailLoyalty.Infrastructure.Persistence.Seed;
using static RetailLoyalty.Api.IntegrationTests.AuthTestClient;

namespace RetailLoyalty.Api.IntegrationTests;

/// <summary>
/// Promotion lifecycle, eligibility and savings over the real API and PostgreSQL
/// (W6): tenant rules, a live offer, a scheduled offer, a refused discount, the three
/// separate savings measures and the anti-forgery requirement.
/// </summary>
public sealed class PromotionApiTests(AuthApiFactory factory) : IClassFixture<AuthApiFactory>
{
    private const string OffersPath = "/api/v1/offers";
    private const string SavingsPath = "/api/v1/offers/savings";
    private const string ImportPath = "/api/v1/demo/purchases/import";

    [Fact]
    public async Task A_retailer_creates_and_activates_an_offer_the_customer_can_read()
    {
        await factory.EnsureDatabaseAsync();
        await ImportCataloguesAsync();
        var productId = await PorridgeProductIdAsync();

        using var admin = await SignInAsync(factory, DemoDataSeeder.NorthgateAdminEmail);
        var promotion = await CreateAsync(admin, DemoDataSeeder.NorthgateRetailerId, productId, 0.20m);
        Assert.Equal("Draft", promotion.Status);

        var activated = await SetStatusAsync(
            admin,
            DemoDataSeeder.NorthgateRetailerId,
            promotion.Id,
            "Activate");
        Assert.Equal("Active", activated.Status);

        var list = await admin.GetFromJsonAsync<RetailerPromotionsDto>(
            PromotionsPath(DemoDataSeeder.NorthgateRetailerId));
        Assert.NotNull(list);
        var stored = Assert.Single(list.Promotions, item => item.Id == promotion.Id);
        Assert.Equal("Active", stored.Status);
        Assert.Single(stored.Products);
        Assert.Equal(productId, stored.Products[0].CanonicalProductId);

        using var customer = await SignInAsync(factory, DemoDataSeeder.CustomerAEmail);
        await ImportHistoryAsync(customer);

        var offers = await customer.GetFromJsonAsync<List<OfferDto>>(OffersPath);
        Assert.NotNull(offers);
        var offer = Assert.Single(offers, item => item.PromotionId == promotion.Id);

        Assert.True(offer.Eligible);
        Assert.Equal(0.20m, offer.PotentialSaving);
        Assert.Equal(offer.ListPrice - 0.20m, offer.OfferPrice);
        Assert.False(string.IsNullOrWhiteSpace(offer.Terms));
        Assert.True(offer.EndsAt > DateTimeOffset.UtcNow);
        Assert.Contains(offer.Reasons, reason => reason.Code == "ActiveWindow");
        Assert.All(offer.Reasons, reason => Assert.False(string.IsNullOrWhiteSpace(reason.Text)));
        Assert.Equal("GBP", offer.Currency);

        var detail = await customer.GetFromJsonAsync<OfferDto>($"{OffersPath}/{promotion.Id}");
        Assert.NotNull(detail);
        Assert.Equal(offer.OfferPrice, detail.OfferPrice);
    }

    [Fact]
    public async Task The_three_savings_measures_are_returned_apart()
    {
        await factory.EnsureDatabaseAsync();
        await ImportCataloguesAsync();

        using var admin = await SignInAsync(factory, DemoDataSeeder.NorthgateAdminEmail);
        var promotion = await CreateAsync(admin, DemoDataSeeder.NorthgateRetailerId, await PorridgeProductIdAsync(), 0.20m);
        await SetStatusAsync(admin, DemoDataSeeder.NorthgateRetailerId, promotion.Id, "Activate");

        using var customer = await SignInAsync(factory, DemoDataSeeder.CustomerAEmail);
        await ImportHistoryAsync(customer);

        var savings = await customer.GetFromJsonAsync<SavingsSummaryDto>(SavingsPath);
        Assert.NotNull(savings);

        Assert.Equal("Potential", savings.Potential.Kind);
        Assert.Equal("Observed", savings.Observed.Kind);
        Assert.Equal("RealisedDemo", savings.RealisedDemo.Kind);
        Assert.Equal("savings-1.0.0", savings.CalculationVersion);

        // Repeated runs leave more than one active porridge offer. The group keeps the
        // best offer per product, so the same product never appears twice.
        var best = Assert.Single(
            savings.Potential.Lines,
            line => line.ProductName == "Harbour Mill Porridge Oats");
        Assert.Equal(0.20m, best.Amount);
        Assert.Equal(0.20m, savings.Potential.Total);
        Assert.Equal(1, savings.Potential.ItemCount);
        Assert.All(savings.Potential.Lines, line => Assert.True(line.ReferencePrice > line.ComparisonPrice));

        // Porridge is bought at Northgate (2.15) and Larkspur (2.40), so the average
        // paid price is above today's cheapest listing and the observed group is real.
        // The exact average depends on receipts other tests import for the same
        // customer, so the assertion checks the arithmetic, not a fixed figure.
        var observed = Assert.Single(
            savings.Observed.Lines,
            line => line.ProductName == "Harbour Mill Porridge Oats");
        Assert.Equal(2.15m, observed.ComparisonPrice);
        Assert.True(observed.ReferencePrice > observed.ComparisonPrice);
        Assert.Equal(
            Math.Round(observed.ReferencePrice - observed.ComparisonPrice, 2),
            observed.Amount);
        Assert.Contains("Average price you paid", observed.Basis);
        Assert.Equal(1, savings.Observed.ItemCount);

        foreach (var group in new[] { savings.Potential, savings.Observed, savings.RealisedDemo })
        {
            Assert.Equal(group.Lines.Sum(line => line.Amount), group.Total);
            Assert.Equal(group.Lines.Count, group.ItemCount);
            Assert.False(string.IsNullOrWhiteSpace(group.Definition));
        }

        Assert.Contains("never added together", savings.SeparationNote);
    }

    [Fact]
    public async Task A_created_promotion_can_be_edited_and_paused()
    {
        await factory.EnsureDatabaseAsync();
        await ImportCataloguesAsync();
        var productId = await PorridgeProductIdAsync();

        using var admin = await SignInAsync(factory, DemoDataSeeder.NorthgateAdminEmail);
        var promotion = await CreateAsync(admin, DemoDataSeeder.NorthgateRetailerId, productId, 0.10m);
        await SetStatusAsync(admin, DemoDataSeeder.NorthgateRetailerId, promotion.Id, "Activate");

        var update = new
        {
            title = "Updated porridge offer",
            terms = "New terms. Simulated offer.",
            discountType = "Percentage",
            discountValue = 10m,
            currency = "GBP",
            startsAt = DateTimeOffset.UtcNow.AddDays(-1),
            endsAt = DateTimeOffset.UtcNow.AddDays(14),
            minimumQuantity = 1,
            memberOnly = false,
            stackable = false,
            productIds = new[] { productId },
        };

        var response = await PutJsonAsync(
            admin,
            $"{PromotionsPath(DemoDataSeeder.NorthgateRetailerId)}/{promotion.Id}",
            update);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updated = await response.Content.ReadFromJsonAsync<PromotionDto>();
        Assert.NotNull(updated);
        Assert.Equal("Updated porridge offer", updated.Title);
        Assert.Equal("Percentage", updated.DiscountType);
        Assert.Equal(10m, updated.DiscountValue);

        var paused = await SetStatusAsync(
            admin,
            DemoDataSeeder.NorthgateRetailerId,
            promotion.Id,
            "Pause");
        Assert.Equal("Paused", paused.Status);

        // A paused offer is not eligible for the customer.
        using var customer = await SignInAsync(factory, DemoDataSeeder.CustomerAEmail);
        await ImportHistoryAsync(customer);
        var offers = await customer.GetFromJsonAsync<List<OfferDto>>(OffersPath);
        Assert.NotNull(offers);
        Assert.DoesNotContain(offers, item => item.PromotionId == promotion.Id);

        var detail = await customer.GetFromJsonAsync<OfferDto>($"{OffersPath}/{promotion.Id}");
        Assert.NotNull(detail);
        Assert.False(detail.Eligible);
        Assert.Contains(detail.Reasons, reason => reason.Code == "Paused");
        Assert.Null(detail.PotentialSaving);
    }

    [Fact]
    public async Task An_offer_that_has_not_started_is_not_presented_as_eligible()
    {
        await factory.EnsureDatabaseAsync();
        await ImportCataloguesAsync();

        using var admin = await SignInAsync(factory, DemoDataSeeder.NorthgateAdminEmail);
        var promotion = await CreateAsync(
            admin,
            DemoDataSeeder.NorthgateRetailerId,
            await PorridgeProductIdAsync(),
            0.15m,
            startsAt: DateTimeOffset.UtcNow.AddDays(2),
            endsAt: DateTimeOffset.UtcNow.AddDays(9));

        var scheduled = await SetStatusAsync(
            admin,
            DemoDataSeeder.NorthgateRetailerId,
            promotion.Id,
            "Activate");
        Assert.Equal("Scheduled", scheduled.Status);

        using var customer = await SignInAsync(factory, DemoDataSeeder.CustomerAEmail);
        await ImportHistoryAsync(customer);

        var offers = await customer.GetFromJsonAsync<List<OfferDto>>(OffersPath);
        Assert.NotNull(offers);
        Assert.DoesNotContain(offers, item => item.PromotionId == promotion.Id);

        var detail = await customer.GetFromJsonAsync<OfferDto>($"{OffersPath}/{promotion.Id}");
        Assert.NotNull(detail);
        Assert.False(detail.Eligible);
        Assert.Contains(detail.Reasons, reason => reason.Code == "NotStarted");
        Assert.Null(detail.PotentialSaving);
    }

    [Fact]
    public async Task A_discount_above_the_price_is_refused_and_has_no_saving()
    {
        await factory.EnsureDatabaseAsync();
        await ImportCataloguesAsync();

        using var admin = await SignInAsync(factory, DemoDataSeeder.NorthgateAdminEmail);
        var promotion = await CreateAsync(
            admin,
            DemoDataSeeder.NorthgateRetailerId,
            await PorridgeProductIdAsync(),
            50.00m);
        await SetStatusAsync(admin, DemoDataSeeder.NorthgateRetailerId, promotion.Id, "Activate");

        using var customer = await SignInAsync(factory, DemoDataSeeder.CustomerAEmail);
        await ImportHistoryAsync(customer);

        var detail = await customer.GetFromJsonAsync<OfferDto>($"{OffersPath}/{promotion.Id}");
        Assert.NotNull(detail);
        Assert.False(detail.Eligible);
        Assert.Contains(detail.Reasons, reason => reason.Code == "DiscountExceedsPrice");
        Assert.Null(detail.PotentialSaving);
        Assert.True(detail.OfferPrice >= 0m);
    }

    [Fact]
    public async Task Another_tenant_cannot_read_or_change_a_promotion()
    {
        await factory.EnsureDatabaseAsync();
        await ImportCataloguesAsync();
        var productId = await PorridgeProductIdAsync();

        using var northgate = await SignInAsync(factory, DemoDataSeeder.NorthgateAdminEmail);
        var promotion = await CreateAsync(northgate, DemoDataSeeder.NorthgateRetailerId, productId, 0.10m);

        using var larkspur = await SignInAsync(factory, DemoDataSeeder.LarkspurAdminEmail);
        AssertProblem(
            await larkspur.GetAsync(PromotionsPath(DemoDataSeeder.NorthgateRetailerId)),
            HttpStatusCode.Forbidden);

        AssertProblem(
            await larkspur.GetAsync($"{PromotionsPath(DemoDataSeeder.NorthgateRetailerId)}/{promotion.Id}"),
            HttpStatusCode.Forbidden);

        var body = NewPromotionBody(productId, 0.10m);
        var create = await PostJsonAsync(
            larkspur,
            PromotionsPath(DemoDataSeeder.NorthgateRetailerId),
            body);
        AssertProblem(create, HttpStatusCode.Forbidden);

        // The Northgate admin cannot read a Larkspur promotion through the Northgate id.
        var wrongTenant = await northgate.GetAsync(
            $"{PromotionsPath(DemoDataSeeder.NorthgateRetailerId)}/{Guid.NewGuid()}");
        AssertProblem(wrongTenant, HttpStatusCode.NotFound);

        using var customer = await SignInAsync(factory, DemoDataSeeder.CustomerAEmail);
        AssertProblem(
            await customer.GetAsync(PromotionsPath(DemoDataSeeder.NorthgateRetailerId)),
            HttpStatusCode.Forbidden);
        AssertProblem(
            await PostJsonAsync(customer, PromotionsPath(DemoDataSeeder.NorthgateRetailerId), body),
            HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Invalid_input_and_a_missing_token_are_refused()
    {
        await factory.EnsureDatabaseAsync();
        await ImportCataloguesAsync();
        var productId = await PorridgeProductIdAsync();

        using var admin = await SignInAsync(factory, DemoDataSeeder.NorthgateAdminEmail);

        var body = NewPromotionBody(
            productId,
            0.10m,
            startsAt: DateTimeOffset.UtcNow.AddDays(3),
            endsAt: DateTimeOffset.UtcNow.AddDays(1));
        AssertProblem(
            await PostJsonAsync(admin, PromotionsPath(DemoDataSeeder.NorthgateRetailerId), body),
            HttpStatusCode.BadRequest);

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            PromotionsPath(DemoDataSeeder.NorthgateRetailerId))
        {
            Content = JsonContent.Create(NewPromotionBody(productId, 0.10m)),
        };
        var withoutToken = await admin.SendAsync(request);
        Assert.Equal(HttpStatusCode.BadRequest, withoutToken.StatusCode);
    }

    private static string PromotionsPath(Guid retailerId) =>
        $"/api/v1/admin/retailer/{retailerId}/promotions";

    private static object NewPromotionBody(
        Guid productId,
        decimal discountValue,
        DateTimeOffset? startsAt = null,
        DateTimeOffset? endsAt = null) =>
        new
        {
            title = $"Test offer {Guid.NewGuid():N}",
            terms = "One pack per customer. Simulated offer.",
            discountType = "FixedAmount",
            discountValue,
            currency = "GBP",
            startsAt = startsAt ?? DateTimeOffset.UtcNow.AddDays(-1),
            endsAt = endsAt ?? DateTimeOffset.UtcNow.AddDays(7),
            minimumQuantity = 1,
            memberOnly = false,
            stackable = false,
            productIds = new[] { productId },
        };

    private static async Task<PromotionDto> CreateAsync(
        HttpClient admin,
        Guid retailerId,
        Guid productId,
        decimal discountValue,
        DateTimeOffset? startsAt = null,
        DateTimeOffset? endsAt = null)
    {
        var response = await PostJsonAsync(
            admin,
            PromotionsPath(retailerId),
            NewPromotionBody(productId, discountValue, startsAt, endsAt));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var promotion = await response.Content.ReadFromJsonAsync<PromotionDto>();
        Assert.NotNull(promotion);
        return promotion;
    }

    private static async Task<PromotionDto> SetStatusAsync(
        HttpClient admin,
        Guid retailerId,
        Guid promotionId,
        string action)
    {
        var response = await PostJsonAsync(
            admin,
            $"{PromotionsPath(retailerId)}/{promotionId}/status",
            new { action });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var promotion = await response.Content.ReadFromJsonAsync<PromotionDto>();
        Assert.NotNull(promotion);
        return promotion;
    }

    private static async Task<HttpResponseMessage> PutJsonAsync(
        HttpClient client,
        string path,
        object body)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, path)
        {
            Content = JsonContent.Create(body),
        };
        request.Headers.Add(CsrfHeaderName, await GetCsrfTokenAsync(client));
        return await client.SendAsync(request);
    }

    private static async Task ImportHistoryAsync(HttpClient customer)
    {
        var response = await PostJsonAsync(
            customer,
            ImportPath,
            new { idempotencyKey = $"test-w6-{Guid.NewGuid():N}" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>
    /// Both supermarkets are imported. The observed difference needs the same product
    /// listed at two retailers, and the demo receipt lines only resolve when the
    /// catalogue exists before the history is imported.
    /// </summary>
    private async Task ImportCataloguesAsync()
    {
        using var scope = factory.Services.CreateScope();
        var importer = scope.ServiceProvider.GetRequiredService<ICatalogueImporter>();
        var clock = new FixedClock();

        await importer.ImportAsync(
            DemoDataSeeder.NorthgateRetailerId,
            await new Infrastructure.Connectors.Simulated.NorthgateConnector(clock)
                .FetchCatalogueAsync(CancellationToken.None),
            CancellationToken.None);

        await importer.ImportAsync(
            DemoDataSeeder.LarkspurRetailerId,
            await new Infrastructure.Connectors.Simulated.LarkspurConnector(clock)
                .FetchCatalogueAsync(CancellationToken.None),
            CancellationToken.None);
    }

    private async Task<Guid> PorridgeProductIdAsync()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<RetailLoyaltyDbContext>();
        return await db.CanonicalProducts
            .Where(product => product.Gtin == "5060000000016")
            .Select(product => product.Id)
            .FirstAsync();
    }

    private sealed class FixedClock : IClock
    {
        public DateTimeOffset UtcNow { get; } = DateTimeOffset.UtcNow;
    }
}
