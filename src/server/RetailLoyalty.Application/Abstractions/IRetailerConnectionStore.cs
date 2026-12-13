using RetailLoyalty.Domain.Connectors;

namespace RetailLoyalty.Application.Abstractions;

/// <summary>Stores connector lifecycle state and refresh history.</summary>
public interface IRetailerConnectionStore
{
    Task<RetailerConnection?> FindAsync(
        Guid retailerId,
        string connectorKey,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<RetailerConnection>> ListAsync(
        Guid retailerId,
        CancellationToken cancellationToken);

    /// <summary>Newest runs first, at most <paramref name="take"/> rows.</summary>
    Task<IReadOnlyList<ConnectorRun>> ListRunsAsync(
        Guid retailerId,
        string connectorKey,
        int take,
        CancellationToken cancellationToken);

    void Add(RetailerConnection connection);

    void AddRun(ConnectorRun run);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
