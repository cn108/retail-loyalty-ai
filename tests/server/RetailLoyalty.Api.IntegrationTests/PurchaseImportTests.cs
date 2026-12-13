using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Domain.Purchases;
using RetailLoyalty.Infrastructure.Persistence;
using RetailLoyalty.Infrastructure.Persistence.Seed;
using static RetailLoyalty.Api.IntegrationTests.AuthTestClient;

namespace RetailLoyalty.Api.IntegrationTests;

/// <summary>
/// Purchase ingestion and history over the real API and PostgreSQL (W4): idempotency,
/// duplicate suppression, partially valid batches, reconciliation and isolation.
/// </summary>
public sealed class PurchaseImportTests(AuthApiFactory factory) : IClassFixture<AuthApiFactory>
{
    private const string HistoryPath = "/api/v1/purchases";
    private const string ImportPath = "/api/v1/demo/purchases/import";

    [Fact]
    public async Task Repeating_the_same_import_returns_the_stored_batch_and_adds_nothing()
    {
        await factory.EnsureDatabaseAsync();
        using var customer = await SignInAsync(factory, DemoDataSeeder.CustomerAEmail);
        var customerId = await GetUserIdAsync(customer);

        var key = $"test-idem-{Guid.NewGuid():N}";
        var first = await ImportAsync(customer, key);
        var between = await CountPurchasesAsync(customerId);

        var second = await ImportAsync(customer, key);

        Assert.True(second.Duplicate);
        Assert.Equal(0, second.PurchasesImported);
        Assert.Equal(between, await CountPurchasesAsync(customerId));
        Assert.Equal(first.BatchId, second.BatchId);
    }

    [Fact]
    public async Task A_new_key_with_the_same_receipts_skips_them_instead_of_duplicating()
    {
        await factory.EnsureDatabaseAsync();
        using var customer = await SignInAsync(factory, DemoDataSeeder.CustomerAEmail);
        var customerId = await GetUserIdAsync(customer);

        await ImportAsync(customer, $"test-first-{Guid.NewGuid():N}");
        var between = await CountPurchasesAsync(customerId);

        var again = await ImportAsync(customer, $"test-second-{Guid.NewGuid():N}");

        Assert.False(again.Duplicate);
        Assert.Equal(0, again.PurchasesImported);
        Assert.True(again.PurchasesSkipped > 0);
        Assert.Equal(between, await CountPurchasesAsync(customerId));
    }

    [Fact]
    public async Task A_partially_valid_batch_keeps_valid_rows_and_reports_the_bad_one()
    {
        await factory.EnsureDatabaseAsync();

        using var scope = factory.Services.CreateScope();
        var importer = scope.ServiceProvider.GetRequiredService<IPurchaseImporter>();
        var customerId = await CustomerIdAsync(DemoDataSeeder.CustomerAEmail);

        var reference = $"test-partial-{Guid.NewGuid():N}";
        var request = new PurchaseBatchRequest(
            "Simulated purchase history (demo)",
            $"test-batch-{Guid.NewGuid():N}",
            [
                new PurchaseImportRow(
                    DemoDataSeeder.NorthgateRetailerId,
                    DemoDataSeeder.NorthgateHighStreetStoreId,
                    reference,
                    "GBP",
                    DateTimeOffset.UtcNow.AddDays(-1),
                    [new PurchaseImportLine("Harbour Mill Porridge Oats 1 kg", "5060000000016", 1, 2.15m)]),
                new PurchaseImportRow(
                    DemoDataSeeder.NorthgateRetailerId,
                    DemoDataSeeder.NorthgateHighStreetStoreId,
                    $"{reference}-bad",
                    "GBP",
                    DateTimeOffset.UtcNow.AddDays(-1),
                    [new PurchaseImportLine("Broken line", null, 0, 1.00m)]),
            ]);

        var outcome = await importer.ImportAsync(customerId, request, CancellationToken.None);

        Assert.Equal(ImportBatchStatus.Partial, outcome.Status);
        Assert.Equal(1, outcome.PurchasesImported);
        var issue = Assert.Single(outcome.Issues);
        Assert.Equal(2, issue.LineNumber);

        using var check = factory.Services.CreateScope();
        var db = check.ServiceProvider.GetRequiredService<RetailLoyaltyDbContext>();
        Assert.True(await db.Purchases.AnyAsync(purchase =>
            purchase.CustomerId == customerId && purchase.ExternalReference == reference));
        Assert.False(await db.Purchases.AnyAsync(purchase =>
            purchase.CustomerId == customerId && purchase.ExternalReference == $"{reference}-bad"));
    }

    [Fact]
    public async Task History_is_paged_filtered_and_reconciles_with_its_lines()
    {
        await factory.EnsureDatabaseAsync();

        // A fresh account keeps this test independent of purchases other tests stored,
        // and the catalogue import lets a known GTIN resolve on the receipt line.
        using (var scope = factory.Services.CreateScope())
        {
            var importer = scope.ServiceProvider.GetRequiredService<ICatalogueImporter>();
            var clock = new FixedClock(DateTimeOffset.UtcNow);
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

        var email = $"customer.w4.{Guid.NewGuid():N}@demo.local";
        var customer = factory.CreateClient();
        var registered = await PostJsonAsync(customer, "/api/v1/auth/register", new
        {
            email,
            password = DemoDataSeeder.DemoPassword,
            displayName = "W4 Shopper",
        });
        Assert.Equal(HttpStatusCode.Created, registered.StatusCode);
        var customerId = await GetUserIdAsync(customer);

        await ImportAsync(customer, $"test-history-{Guid.NewGuid():N}");

        var page = await customer.GetFromJsonAsync<PagedPurchasesDto>($"{HistoryPath}?page=1&pageSize=5");
        Assert.NotNull(page);
        Assert.Equal(5, page.Purchases.Count);
        Assert.True(page.TotalCount >= 21);


        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<RetailLoyaltyDbContext>();
            var all = await db.Purchases
                .Where(purchase => purchase.CustomerId == customerId)
                .Select(purchase => purchase.Total)
                .ToListAsync();
            Assert.Equal(all.Sum(), page.TotalSpend);
        }

        Assert.Contains(
            page.Purchases.SelectMany(purchase => purchase.Items),
            item => item.Resolved && item.CanonicalName == "Harbour Mill Porridge Oats");

        foreach (var purchase in page.Purchases)
        {
            Assert.Equal(purchase.Items.Sum(item => item.LineTotal), purchase.Total);
            Assert.False(string.IsNullOrWhiteSpace(purchase.SourceLabel));
            Assert.NotEqual(default, purchase.ImportedAt);
            Assert.False(string.IsNullOrWhiteSpace(purchase.RetailerName));
        }

        var larkspurPath = $"{HistoryPath}?retailerId={DemoDataSeeder.LarkspurRetailerId}&pageSize=50";
        var larkspur = await customer.GetFromJsonAsync<PagedPurchasesDto>(larkspurPath);
        Assert.NotNull(larkspur);
        Assert.NotEmpty(larkspur.Purchases);
        Assert.All(larkspur.Purchases, purchase =>
            Assert.Equal(DemoDataSeeder.LarkspurRetailerId, purchase.RetailerId));

        var from = DateTimeOffset.UtcNow.AddDays(-14);
        var recent = await customer.GetFromJsonAsync<PagedPurchasesDto>(
            $"{HistoryPath}?from={Uri.EscapeDataString(from.ToString("O"))}&pageSize=50");
        Assert.NotNull(recent);
        Assert.All(recent.Purchases, purchase => Assert.True(purchase.OccurredAt >= from));

        var searched = await customer.GetFromJsonAsync<PagedPurchasesDto>(
            $"{HistoryPath}?search=porridge&pageSize=50");
        Assert.NotNull(searched);
        Assert.NotEmpty(searched.Purchases);
        Assert.All(searched.Purchases, purchase => Assert.Contains(
            purchase.Items,
            item => item.RawDescription.Contains("Porridge", StringComparison.OrdinalIgnoreCase)));

        // An unresolved receipt line keeps its text and stays unresolved.
        var everything = await customer.GetFromJsonAsync<PagedPurchasesDto>($"{HistoryPath}?pageSize=50");
        Assert.NotNull(everything);
        var unresolved = everything.Purchases
            .SelectMany(purchase => purchase.Items)
            .First(item => item.RawDescription == "Market stall apples, loose");
        Assert.False(unresolved.Resolved);
        Assert.Null(unresolved.CanonicalProductId);
        Assert.Null(unresolved.Gtin);

        var tooBig = await customer.GetAsync($"{HistoryPath}?pageSize=100");
        AssertProblem(tooBig, HttpStatusCode.BadRequest);

        var badPage = await customer.GetAsync($"{HistoryPath}?page=0");
        AssertProblem(badPage, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task One_customer_cannot_read_another_customers_purchases()
    {
        await factory.EnsureDatabaseAsync();

        using var customerA = await SignInAsync(factory, DemoDataSeeder.CustomerAEmail);
        var customerAId = await GetUserIdAsync(customerA);
        await ImportAsync(customerA, $"test-isolation-{Guid.NewGuid():N}");

        using var customerB = await SignInAsync(factory, DemoDataSeeder.CustomerBEmail);
        var customerBId = await GetUserIdAsync(customerB);

        var history = await customerB.GetFromJsonAsync<PagedPurchasesDto>($"{HistoryPath}?pageSize=50");
        Assert.NotNull(history);

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<RetailLoyaltyDbContext>();
            var aIds = await db.Purchases
                .Where(purchase => purchase.CustomerId == customerAId)
                .Select(purchase => purchase.Id)
                .ToListAsync();

            Assert.NotEmpty(aIds);
            Assert.All(history.Purchases, purchase => Assert.DoesNotContain(purchase.Id, aIds));
        }

        Assert.Equal(customerBId, await CustomerIdAsync(DemoDataSeeder.CustomerBEmail));

        // A retailer administrator may not read customer purchase history.
        using var retailer = await SignInAsync(factory, DemoDataSeeder.NorthgateAdminEmail);
        var refused = await retailer.GetAsync(HistoryPath);
        AssertProblem(refused, HttpStatusCode.Forbidden);
    }

    private sealed class FixedClock(DateTimeOffset now) : IClock
    {
        public DateTimeOffset UtcNow { get; } = now;
    }

    private static Task<ImportResultDto> ImportAsync(HttpClient client, string key) =>
        PostImportAsync(client, key);

    private static async Task<ImportResultDto> PostImportAsync(HttpClient client, string key)
    {
        var response = await PostJsonAsync(client, ImportPath, new { idempotencyKey = key });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<ImportResultDto>();
        Assert.NotNull(result);
        return result;
    }

    private async Task<int> CountPurchasesAsync(Guid customerId)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<RetailLoyaltyDbContext>();
        return await db.Purchases.CountAsync(purchase => purchase.CustomerId == customerId);
    }

    private async Task<Guid> CustomerIdAsync(string email)
    {
        using var scope = factory.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<
            RetailLoyalty.Infrastructure.Persistence.Identity.ApplicationUser>>();
        var user = await users.FindByEmailAsync(email);
        Assert.NotNull(user);
        return user.Id;
    }
}
