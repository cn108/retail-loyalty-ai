using RetailLoyalty.Api.Authentication;
using RetailLoyalty.Application.Connectors;

namespace RetailLoyalty.Api.Endpoints;

/// <summary>Optional body for a refresh. The demo control can force a failure.</summary>
public sealed record RefreshConnectorRequest(bool SimulateFailure);

/// <summary>
/// Retailer connector lifecycle and run history. Every connector here is simulated:
/// no credential is requested and no retailer system is called.
/// </summary>
public static class ConnectorEndpoints
{
    public static IEndpointRouteBuilder MapConnectorEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/admin/retailer/{retailerId:guid}/connectors")
            .RequireAuthorization(AccountEndpoints.RetailerAdminOnly)
            .WithTags("Retailer connectors");

        group.MapGet("/", async (
                Guid retailerId,
                GetConnectorStatusQuery query,
                CancellationToken cancellationToken) =>
                Results.Ok(await query.HandleAsync(retailerId, cancellationToken)))
            .WithSummary("Lists the caller's retailer connectors and their lifecycle state.");

        group.MapGet("/{connectorKey}/runs", async (
                Guid retailerId,
                string connectorKey,
                GetConnectorRunsQuery query,
                CancellationToken cancellationToken) =>
                Results.Ok(await query.HandleAsync(retailerId, connectorKey, cancellationToken)))
            .WithSummary("Lists recent refresh attempts for one connector, newest first.");

        group.MapPost("/{connectorKey}/connect", async (
                Guid retailerId,
                string connectorKey,
                ConnectConnectorCommand command,
                CancellationToken cancellationToken) =>
                Results.Ok(await command.HandleAsync(retailerId, connectorKey, cancellationToken)))
            .AddEndpointFilter<AntiforgeryFilter>()
            .WithSummary("Connects a simulated connector. No credential is needed.");

        group.MapPost("/{connectorKey}/disconnect", async (
                Guid retailerId,
                string connectorKey,
                DisconnectConnectorCommand command,
                CancellationToken cancellationToken) =>
                Results.Ok(await command.HandleAsync(retailerId, connectorKey, cancellationToken)))
            .AddEndpointFilter<AntiforgeryFilter>()
            .WithSummary("Disconnects a simulated connector.");

        group.MapPost("/{connectorKey}/refresh", async (
                Guid retailerId,
                string connectorKey,
                RefreshConnectorRequest? request,
                RefreshConnectorCommand command,
                CancellationToken cancellationToken) =>
                Results.Ok(await command.HandleAsync(
                    retailerId,
                    connectorKey,
                    request?.SimulateFailure ?? false,
                    cancellationToken)))
            .AddEndpointFilter<AntiforgeryFilter>()
            .WithSummary("Reads the simulated catalogue and records the attempt. A demo flag can force a failure.");

        return app;
    }
}
