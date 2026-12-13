using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace RetailLoyalty.Api.IntegrationTests;

/// <summary>
/// Hosts the real API pipeline without a database dependency. Demo seeding is
/// switched off, so health and OpenAPI tests do not touch PostgreSQL. Endpoints
/// that need PostgreSQL use <see cref="AuthApiFactory"/> instead.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Demo:SeedOnStartup"] = "false",
            }));
    }
}
