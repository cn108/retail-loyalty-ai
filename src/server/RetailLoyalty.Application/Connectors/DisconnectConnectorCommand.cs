using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Common;

namespace RetailLoyalty.Application.Connectors;

/// <summary>Disconnects a simulated retailer connector.</summary>
public sealed class DisconnectConnectorCommand(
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

        var connection = await store.FindAsync(retailerId, connectorKey, cancellationToken)
            ?? throw new Domain.Connectors.InvalidConnectorStateException("The connector is not connected.");

        connection.Disconnect(clock.UtcNow);
        await store.SaveChangesAsync(cancellationToken);

        return ConnectorViews.Create(connector, connection);
    }
}
