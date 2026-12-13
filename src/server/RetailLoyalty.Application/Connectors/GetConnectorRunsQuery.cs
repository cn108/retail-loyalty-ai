using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Common;

namespace RetailLoyalty.Application.Connectors;

/// <summary>
/// Recent refresh attempts for one connector of the caller's retailer. Newest first.
/// </summary>
public sealed class GetConnectorRunsQuery(
    ICurrentUser currentUser,
    IRetailerConnectorRegistry connectors,
    IRetailerConnectionStore store)
{
    public const int MaxRuns = 20;

    public async Task<IReadOnlyList<ConnectorRunView>> HandleAsync(
        Guid retailerId,
        string connectorKey,
        CancellationToken cancellationToken)
    {
        RetailerScope.Ensure(currentUser, retailerId);
        _ = ConnectorViews.RequireConnector(connectors, retailerId, connectorKey);

        var runs = await store.ListRunsAsync(retailerId, connectorKey, MaxRuns, cancellationToken);
        return runs.Select(ConnectorViews.Create).ToArray();
    }
}
