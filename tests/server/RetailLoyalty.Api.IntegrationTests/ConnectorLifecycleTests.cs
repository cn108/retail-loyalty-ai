using System.Net;
using System.Net.Http.Json;
using RetailLoyalty.Application.Connectors;
using RetailLoyalty.Domain.Connectors;
using RetailLoyalty.Infrastructure.Persistence.Seed;
using static RetailLoyalty.Api.IntegrationTests.AuthTestClient;

namespace RetailLoyalty.Api.IntegrationTests;

/// <summary>
/// Connector lifecycle and run history over the real API and PostgreSQL (W3).
/// Each test uses a different demo retailer, so the tests do not depend on order.
/// </summary>
public sealed class ConnectorLifecycleTests(AuthApiFactory factory) : IClassFixture<AuthApiFactory>
{
    [Fact]
    public async Task Connected_connector_refreshes_records_a_run_and_disconnects()
    {
        await factory.EnsureDatabaseAsync();
        using var client = await SignInAsync(factory, DemoDataSeeder.NorthgateAdminEmail);
        var basePath = $"/api/v1/admin/retailer/{DemoDataSeeder.NorthgateRetailerId}/connectors";

        var listed = await client.GetFromJsonAsync<List<ConnectorStatusDto>>(basePath);
        var available = Assert.Single(listed!);
        Assert.Equal("northgate-market", available.Key);
        Assert.Equal("Available", available.State);
        Assert.True(available.Simulated);
        Assert.Null(available.LastRefreshAt);

        var connected = await PostJsonAsync(client, $"{basePath}/northgate-market/connect", new { });
        Assert.Equal(HttpStatusCode.OK, connected.StatusCode);
        var afterConnect = await connected.Content.ReadFromJsonAsync<ConnectorStatusDto>();
        Assert.Equal("RefreshRequired", afterConnect!.State);

        var refreshed = await PostJsonAsync(client, $"{basePath}/northgate-market/refresh", new { });
        Assert.Equal(HttpStatusCode.OK, refreshed.StatusCode);
        var afterRefresh = await refreshed.Content.ReadFromJsonAsync<ConnectorRefreshDto>();
        Assert.Equal("Connected", afterRefresh!.Status.State);
        Assert.Equal("Succeeded", afterRefresh.Run.Outcome);
        Assert.Equal(6, afterRefresh.Run.ItemCount);
        Assert.NotNull(afterRefresh.Status.LastRefreshAt);

        var runs = await client.GetFromJsonAsync<List<ConnectorRunDto>>($"{basePath}/northgate-market/runs");
        var run = Assert.Single(runs!);
        Assert.Equal("Succeeded", run.Outcome);
        Assert.Equal(6, run.ItemCount);
        Assert.True(run.SafeToRetry);

        var disconnected = await PostJsonAsync(client, $"{basePath}/northgate-market/disconnect", new { });
        var afterDisconnect = await disconnected.Content.ReadFromJsonAsync<ConnectorStatusDto>();
        Assert.Equal("Disconnected", afterDisconnect!.State);

        var refused = await PostJsonAsync(client, $"{basePath}/northgate-market/refresh", new { });
        AssertProblem(refused, HttpStatusCode.Conflict);
        Assert.Contains("Connect the connector", await refused.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Simulated_failure_shows_the_error_state_and_the_retry_succeeds()
    {
        await factory.EnsureDatabaseAsync();
        using var client = await SignInAsync(factory, DemoDataSeeder.LarkspurAdminEmail);
        var basePath = $"/api/v1/admin/retailer/{DemoDataSeeder.LarkspurRetailerId}/connectors";

        await PostJsonAsync(client, $"{basePath}/larkspur-local/connect", new { });

        var failed = await PostJsonAsync(
            client,
            $"{basePath}/larkspur-local/refresh",
            new { simulateFailure = true });
        Assert.Equal(HttpStatusCode.OK, failed.StatusCode);

        var failure = await failed.Content.ReadFromJsonAsync<ConnectorRefreshDto>();
        Assert.Equal("Error", failure!.Status.State);
        Assert.Equal("Failed", failure.Run.Outcome);
        Assert.Equal(0, failure.Run.ItemCount);
        Assert.True(failure.Run.SafeToRetry);
        Assert.Equal(RefreshConnectorCommand.SimulatedFailureReason, failure.Run.FailureReason);
        Assert.Equal(RefreshConnectorCommand.SimulatedFailureReason, failure.Status.LastError);

        var retry = await PostJsonAsync(client, $"{basePath}/larkspur-local/refresh", new { });
        var recovered = await retry.Content.ReadFromJsonAsync<ConnectorRefreshDto>();
        Assert.Equal("Connected", recovered!.Status.State);
        Assert.Null(recovered.Status.LastError);
        Assert.Equal("Succeeded", recovered.Run.Outcome);
        Assert.Equal(5, recovered.Run.ItemCount);

        var runs = await client.GetFromJsonAsync<List<ConnectorRunDto>>($"{basePath}/larkspur-local/runs");
        Assert.Equal(2, runs!.Count);
        Assert.Equal("Succeeded", runs[0].Outcome);
        Assert.Equal("Failed", runs[1].Outcome);
    }

    [Fact]
    public async Task Refresh_before_connect_is_refused_with_409()
    {
        await factory.EnsureDatabaseAsync();
        using var client = await SignInAsync(factory, DemoDataSeeder.NorthgateAdminEmail);

        // A refresh needs a connection row and a connected state.
        var response = await PostJsonAsync(
            client,
            $"/api/v1/admin/retailer/{DemoDataSeeder.NorthgateRetailerId}/connectors/northgate-market/refresh",
            new { });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.True(response.Headers.Contains("X-Correlation-ID"));
    }

    [Fact]
    public async Task Another_tenant_and_a_customer_are_refused()
    {
        await factory.EnsureDatabaseAsync();

        using var northgate = await SignInAsync(factory, DemoDataSeeder.NorthgateAdminEmail);
        var otherTenant = await northgate.GetAsync(
            $"/api/v1/admin/retailer/{DemoDataSeeder.LarkspurRetailerId}/connectors");
        AssertProblem(otherTenant, HttpStatusCode.Forbidden);

        using var customer = await SignInAsync(factory, DemoDataSeeder.CustomerAEmail);
        var customerAttempt = await PostJsonAsync(
            customer,
            $"/api/v1/admin/retailer/{DemoDataSeeder.NorthgateRetailerId}/connectors/northgate-market/connect",
            new { });
        AssertProblem(customerAttempt, HttpStatusCode.Forbidden);
    }
}
