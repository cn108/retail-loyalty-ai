using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Common;

namespace RetailLoyalty.Application.Connectors;

/// <summary>
/// Lists the connectors of the caller's retailer with their lifecycle state. A
/// connector that was never used still appears, in the Available state.
/// </summary>
public sealed class GetConnectorStatusQuery(
    ICurrentUser currentUser,
    IRetailerConnectorRegistry connectors,
    IRetailerConnectionStore store)
{
    public async Task<IReadOnlyList<ConnectorStatusView>> HandleAsync(
        Guid retailerId,
        CancellationToken cancellationToken)
    {
        RetailerScope.Ensure(currentUser, retailerId);

        var connections = await store.ListAsync(retailerId, cancellationToken);

        return connectors.All
            .Where(connector => connector.Descriptor.RetailerId == retailerId)
            .Select(connector => ConnectorViews.Create(
                connector,
                connections.FirstOrDefault(connection =>
                    string.Equals(connection.ConnectorKey, connector.Descriptor.Key, StringComparison.Ordinal))))
            .OrderBy(view => view.DisplayName, StringComparer.Ordinal)
            .ToArray();
    }
}
