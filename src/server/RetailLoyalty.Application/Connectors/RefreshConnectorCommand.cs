using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Common;
using RetailLoyalty.Domain.Connectors;

namespace RetailLoyalty.Application.Connectors;

/// <summary>
/// Reads the current catalogue from a connected simulated connector and records the
/// attempt. A demo control can force a failure, so the error state and the retry
/// path can be shown without waiting for a real fault.
/// </summary>
public sealed class RefreshConnectorCommand(
    ICurrentUser currentUser,
    IRetailerConnectorRegistry connectors,
    IRetailerConnectionStore store,
    ICatalogueImporter catalogue,
    IClock clock)
{
    public const string SimulatedFailureReason =
        "Simulated upstream failure requested by the demo control. Retry is safe.";

    public async Task<ConnectorRefreshView> HandleAsync(
        Guid retailerId,
        string connectorKey,
        bool simulateFailure,
        CancellationToken cancellationToken)
    {
        RetailerScope.Ensure(currentUser, retailerId);
        var connector = ConnectorViews.RequireConnector(connectors, retailerId, connectorKey);

        var connection = await store.FindAsync(retailerId, connectorKey, cancellationToken)
            ?? throw new InvalidConnectorStateException("Connect the connector before refreshing it.");

        var startedAt = clock.UtcNow;

        if (simulateFailure)
        {
            connection.RecordRefreshFailure(startedAt, SimulatedFailureReason);
            var failedRun = ConnectorRun.Failed(
                retailerId,
                connectorKey,
                startedAt,
                clock.UtcNow,
                SimulatedFailureReason);

            store.AddRun(failedRun);
            await store.SaveChangesAsync(cancellationToken);

            return new ConnectorRefreshView(
                ConnectorViews.Create(connector, connection),
                ConnectorViews.Create(failedRun));
        }

        var snapshot = await connector.FetchCatalogueAsync(cancellationToken);

        // Store the listings and the match decisions before the run is recorded, so a
        // successful run always means the catalogue was written.
        await catalogue.ImportAsync(retailerId, snapshot, cancellationToken);

        connection.RecordRefreshSuccess(clock.UtcNow);
        var run = ConnectorRun.Succeeded(
            retailerId,
            connectorKey,
            startedAt,
            clock.UtcNow,
            snapshot.Items.Count);

        store.AddRun(run);
        await store.SaveChangesAsync(cancellationToken);

        return new ConnectorRefreshView(
            ConnectorViews.Create(connector, connection),
            ConnectorViews.Create(run));
    }
}
