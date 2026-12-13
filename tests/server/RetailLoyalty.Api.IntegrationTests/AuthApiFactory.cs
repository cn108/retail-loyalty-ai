using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RetailLoyalty.Infrastructure.Persistence;
using RetailLoyalty.Infrastructure.Persistence.Seed;

namespace RetailLoyalty.Api.IntegrationTests;

/// <summary>
/// Hosts the real API against a dedicated PostgreSQL database
/// (<c>retail_loyalty_tests</c>) on the local Docker container. The database is
/// dropped, migrated and seeded once per test run. These tests need
/// <c>docker compose up -d</c>; without it they fail with a clear connection error.
/// </summary>
public sealed class AuthApiFactory : WebApplicationFactory<Program>
{
    public const string TestConnectionString =
        "Host=127.0.0.1;Port=5433;Database=retail_loyalty_tests;Username=retail_loyalty;Password=localdevpassword";

    public const string TestDatabaseName = "retail_loyalty_tests";

    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static bool _databaseReady;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = TestConnectionString,
                // EnsureDatabaseAsync seeds once per run. A second host-level seed would
                // update the shared demo users while another test host signs in, which
                // trips the Identity concurrency stamp.
                ["Demo:SeedOnStartup"] = "false",
                // These tests sign in many times in one run. A high limit keeps them
                // independent of the 30-per-minute default; the limit itself is tested
                // in AuthRateLimitTests with its own small window.
                ["RateLimiting:Auth:PermitLimit"] = "1000",
            }));
    }

    /// <summary>Drops, migrates and seeds the test database once.</summary>
    public async Task EnsureDatabaseAsync()
    {
        await Gate.WaitAsync();
        try
        {
            if (_databaseReady)
            {
                return;
            }

            using var scope = Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<RetailLoyaltyDbContext>();

            // Refuse to reset anything but the dedicated test database. Without this
            // guard a configuration mistake could drop the development database.
            var database = db.Database.GetDbConnection().Database;
            if (!string.Equals(database, TestDatabaseName, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    $"Integration tests refused to reset database '{database}'. They only reset '{TestDatabaseName}'.");
            }

            await db.Database.EnsureDeletedAsync();
            await db.Database.MigrateAsync();
            await DemoDataSeeder.SeedAsync(scope.ServiceProvider);
            _databaseReady = true;
        }
        finally
        {
            Gate.Release();
        }
    }
}
