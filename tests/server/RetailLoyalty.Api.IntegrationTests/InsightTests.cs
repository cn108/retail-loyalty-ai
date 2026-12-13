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
/// Repeat-purchase insights over the real API and PostgreSQL (W5): frequency,
/// predictions with confidence, insufficient history, dismissal and isolation.
/// </summary>
public sealed class InsightTests(AuthApiFactory factory) : IClassFixture<AuthApiFactory>
{
    private const string SummaryPath = "/api/v1/insights/summary";
    private const string RepeatPath = "/api/v1/insights/repeat-purchases";
    private const string ReplenishmentPath = "/api/v1/insights/replenishment";
    private const string ImportPath = "/api/v1/demo/purchases/import";

    [Fact]
    public async Task The_demo_history_gives_repeat_purchases_with_confidence_and_reasons()
    {
        await factory.EnsureDatabaseAsync();
        await ImportNorthgateCatalogueAsync();
        var customer = await NewCustomerAsync();
        await ImportDemoAsync(customer);

        var repeats = await customer.GetFromJsonAsync<List<RepeatPurchaseDto>>(RepeatPath);
        Assert.NotNull(repeats);
        Assert.NotEmpty(repeats);

        // Porridge is in both the weekly Northgate basket and the fortnightly Larkspur
        // basket, so the product is one repeat purchase across two retailers.
        var porridge = Assert.Single(
            repeats,
            item => item.ProductName == "Harbour Mill Porridge Oats");
        Assert.Equal(18, porridge.PurchaseCount);
        Assert.Equal("replenishment-1.0.0", porridge.CalculationVersion);
        Assert.All(repeats, item => Assert.True(item.PurchaseCount >= 1));

        // Milk is bought only at Northgate, once a week, so the rhythm is steady.
        var milk = Assert.Single(
            repeats,
            item => item.ProductName == "Northgate Semi-Skimmed Milk");
        Assert.Equal(12, milk.PurchaseCount);
        Assert.Equal(7, milk.MedianIntervalDays);

        var suggestions = await customer.GetFromJsonAsync<List<ReplenishmentDto>>(ReplenishmentPath);
        Assert.NotNull(suggestions);
        var milkSuggestion = Assert.Single(
            suggestions,
            item => item.ProductName == "Northgate Semi-Skimmed Milk");
        Assert.True(milkSuggestion.HasSufficientHistory);
        Assert.Equal("High", milkSuggestion.Confidence);
        Assert.Equal(7, milkSuggestion.MedianIntervalDays);
        Assert.NotNull(milkSuggestion.WindowStart);
        Assert.NotNull(milkSuggestion.WindowEnd);
        Assert.True(milkSuggestion.WindowEnd > milkSuggestion.WindowStart);
        Assert.NotEmpty(milkSuggestion.Reasons);
        Assert.Contains(milkSuggestion.Reasons, reason => reason.Code == "MinimumPurchasesMet");
        Assert.All(milkSuggestion.Reasons, reason => Assert.False(string.IsNullOrWhiteSpace(reason.Text)));

        // The demo history buys apple juice exactly once, so the sparse-data rule is
        // visible in the demo and not only in a test fixture.
        var appleJuice = Assert.Single(
            suggestions,
            item => item.ProductName == "Orchard Gold Apple Juice");
        Assert.False(appleJuice.HasSufficientHistory);
        Assert.Equal("InsufficientHistory", appleJuice.Status);
        Assert.Null(appleJuice.WindowStart);
        Assert.Contains(appleJuice.Reasons, reason => reason.Code == "TooFewPurchases");

        var summary = await customer.GetFromJsonAsync<InsightsSummaryDto>(SummaryPath);
        Assert.NotNull(summary);
        Assert.Equal(repeats.Count, summary.ProductsWithHistory);
        Assert.True(summary.RepeatPurchases > 0);
        Assert.True(summary.InsufficientHistory >= 1);
        Assert.True(summary.NextUp.Count <= 3);
        Assert.All(summary.NextUp, item => Assert.True(item.HasSufficientHistory));
        Assert.Equal(0, summary.Dismissed);
    }

    [Fact]
    public async Task A_product_bought_once_reports_insufficient_history_and_no_dates()
    {
        await factory.EnsureDatabaseAsync();
        await ImportNorthgateCatalogueAsync();
        var customer = await NewCustomerAsync();
        var customerId = await GetUserIdAsync(customer);

        using (var scope = factory.Services.CreateScope())
        {
            var importer = scope.ServiceProvider.GetRequiredService<IPurchaseImporter>();
            var request = new PurchaseBatchRequest(
                "Simulated purchase history (demo)",
                $"test-insufficient-{Guid.NewGuid():N}",
                [
                    new PurchaseImportRow(
                        DemoDataSeeder.NorthgateRetailerId,
                        DemoDataSeeder.NorthgateHighStreetStoreId,
                        $"test-single-{Guid.NewGuid():N}",
                        "GBP",
                        DateTimeOffset.UtcNow.AddDays(-3),
                        [new PurchaseImportLine("Harbour Mill Porridge Oats 1 kg", "5060000000016", 1, 2.15m)]),
                ]);

            await importer.ImportAsync(customerId, request, CancellationToken.None);
        }

        var suggestions = await customer.GetFromJsonAsync<List<ReplenishmentDto>>(ReplenishmentPath);
        Assert.NotNull(suggestions);

        var single = Assert.Single(suggestions);
        Assert.False(single.HasSufficientHistory);
        Assert.Equal("InsufficientHistory", single.Status);
        Assert.Equal("Insufficient", single.Confidence);
        Assert.Equal(1, single.PurchaseCount);
        Assert.Null(single.MedianIntervalDays);
        Assert.Null(single.WindowStart);
        Assert.Null(single.WindowEnd);
        Assert.Contains(single.Reasons, reason => reason.Code == "TooFewPurchases");

        var repeat = await customer.GetFromJsonAsync<List<RepeatPurchaseDto>>(RepeatPath);
        Assert.NotNull(repeat);
        Assert.Equal(1, Assert.Single(repeat).PurchaseCount);
    }

    [Fact]
    public async Task A_dismissed_suggestion_hides_from_the_summary_and_can_be_restored()
    {
        await factory.EnsureDatabaseAsync();
        var customer = await NewCustomerAsync();
        await ImportDemoAsync(customer);

        var suggestions = await customer.GetFromJsonAsync<List<ReplenishmentDto>>(ReplenishmentPath);
        Assert.NotNull(suggestions);
        var chosen = suggestions.First(item => item.HasSufficientHistory);

        var dismissPath = $"/api/v1/insights/{chosen.CanonicalProductId}/dismiss";
        var dismissed = await PostJsonAsync(customer, dismissPath, new { });
        Assert.Equal(HttpStatusCode.NoContent, dismissed.StatusCode);

        // A second click keeps one row and still succeeds.
        var again = await PostJsonAsync(customer, dismissPath, new { });
        Assert.Equal(HttpStatusCode.NoContent, again.StatusCode);

        var afterDismiss = await customer.GetFromJsonAsync<InsightsSummaryDto>(SummaryPath);
        Assert.NotNull(afterDismiss);
        Assert.Equal(1, afterDismiss.Dismissed);
        Assert.DoesNotContain(afterDismiss.NextUp, item => item.CanonicalProductId == chosen.CanonicalProductId);

        var refreshed = await customer.GetFromJsonAsync<List<ReplenishmentDto>>(ReplenishmentPath);
        Assert.NotNull(refreshed);
        Assert.True(refreshed.Single(item => item.CanonicalProductId == chosen.CanonicalProductId).Dismissed);

        var restored = await DeleteAsync(customer, dismissPath);
        Assert.Equal(HttpStatusCode.NoContent, restored.StatusCode);

        var afterRestore = await customer.GetFromJsonAsync<InsightsSummaryDto>(SummaryPath);
        Assert.NotNull(afterRestore);
        Assert.Equal(0, afterRestore.Dismissed);
    }

    [Fact]
    public async Task Insights_are_refused_to_retailer_staff_and_unknown_products_are_not_found()
    {
        await factory.EnsureDatabaseAsync();

        using var retailer = await SignInAsync(factory, DemoDataSeeder.NorthgateAdminEmail);
        AssertProblem(await retailer.GetAsync(SummaryPath), HttpStatusCode.Forbidden);
        AssertProblem(await retailer.GetAsync(ReplenishmentPath), HttpStatusCode.Forbidden);

        // A customer with no purchases gets an honest empty summary.
        var customer = await NewCustomerAsync();
        var empty = await customer.GetFromJsonAsync<InsightsSummaryDto>(SummaryPath);
        Assert.NotNull(empty);
        Assert.Equal(0, empty.ProductsWithHistory);
        Assert.Empty(empty.NextUp);

        // A product this customer never bought cannot be dismissed.
        var missing = await PostJsonAsync(customer, $"/api/v1/insights/{Guid.NewGuid()}/dismiss", new { });
        AssertProblem(missing, HttpStatusCode.NotFound);

        // The write needs an anti-forgery token.
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"/api/v1/insights/{Guid.NewGuid()}/dismiss");
        var withoutToken = await customer.SendAsync(request);
        Assert.Equal(HttpStatusCode.BadRequest, withoutToken.StatusCode);
    }

    private async Task<HttpClient> NewCustomerAsync()
    {
        var client = factory.CreateClient();
        var email = $"customer.w5.{Guid.NewGuid():N}@demo.local";

        var registered = await PostJsonAsync(client, "/api/v1/auth/register", new
        {
            email,
            password = DemoDataSeeder.DemoPassword,
            displayName = "W5 Shopper",
        });
        Assert.Equal(HttpStatusCode.Created, registered.StatusCode);

        return client;
    }

    private static async Task ImportDemoAsync(HttpClient customer)
    {
        var response = await PostJsonAsync(
            customer,
            ImportPath,
            new { idempotencyKey = $"test-w5-{Guid.NewGuid():N}" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static async Task<HttpResponseMessage> DeleteAsync(HttpClient client, string path)
    {
        using var request = new HttpRequestMessage(HttpMethod.Delete, path);
        request.Headers.Add(CsrfHeaderName, await GetCsrfTokenAsync(client));
        return await client.SendAsync(request);
    }

    private async Task ImportNorthgateCatalogueAsync()
    {
        using var scope = factory.Services.CreateScope();
        var importer = scope.ServiceProvider.GetRequiredService<ICatalogueImporter>();
        var clock = new FixedClock();
        await importer.ImportAsync(
            DemoDataSeeder.NorthgateRetailerId,
            await new Infrastructure.Connectors.Simulated.NorthgateConnector(clock)
                .FetchCatalogueAsync(CancellationToken.None),
            CancellationToken.None);
    }

    private sealed class FixedClock : IClock
    {
        public DateTimeOffset UtcNow { get; } = DateTimeOffset.UtcNow;
    }
}
