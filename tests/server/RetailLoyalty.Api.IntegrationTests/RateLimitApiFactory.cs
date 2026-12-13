using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace RetailLoyalty.Api.IntegrationTests;

/// <summary>
/// Hosts the real API with a small auth rate limit (3 requests per minute) so the
/// refusal case can be tested quickly. It uses its own host, so its limiter is
/// separate from the one <see cref="AuthApiFactory"/> tests use. Seeding is off
/// because the auth endpoints under test do not touch the database.
/// </summary>
public sealed class RateLimitApiFactory : WebApplicationFactory<Program>
{
    public const int PermitLimit = 3;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Demo:SeedOnStartup"] = "false",
                ["RateLimiting:Auth:PermitLimit"] = PermitLimit.ToString(),
                ["RateLimiting:Auth:WindowSeconds"] = "60",
            }));
    }
}
