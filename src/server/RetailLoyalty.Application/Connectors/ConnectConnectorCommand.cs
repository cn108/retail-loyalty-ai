using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Common;
using RetailLoyalty.Domain.Connectors;

namespace RetailLoyalty.Application.Connectors;

/// <summary>
/// Connects a simulated retailer connector. No credential or network call is
/// involved; the connection exists only in the demo database.
/// </summary>
public sealed class ConnectConnectorCommand(
    ICurrentUser currentUser,
    IRetailerConnectorRegistry connectors,
    IRetailerConnectionStore store,
    IClock clock)
{
    public async Task<ConnectorStatusView> HandleAsync(
        Guid retailerId,
        string connectorKey,
        CancellationToken cancellationToken)
    {
        RetailerScope.Ensure(currentUser, retailerId);
        var connector = ConnectorViews.RequireConnector(connectors, retailerId, connectorKey);

        var connection = await store.FindAsync(retailerId, connectorKey, cancellationToken);
        if (connection is null)
        {
            connection = RetailerConnection.CreateSimulated(retailerId, connectorKey, clock.UtcNow);
            store.Add(connection);
        }

        connection.Connect(clock.UtcNow);
        await store.SaveChangesAsync(cancellationToken);

        return ConnectorViews.Create(connector, connection);
    }
}
