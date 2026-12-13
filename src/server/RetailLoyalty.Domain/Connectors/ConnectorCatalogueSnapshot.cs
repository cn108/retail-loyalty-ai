namespace RetailLoyalty.Domain.Connectors;

/// <summary>
/// The result of one simulated catalogue fetch. It carries the connector identity,
/// the fetch time and the simulated flag, so no caller has to guess where the data
/// came from.
/// </summary>
public sealed record ConnectorCatalogueSnapshot(
    string ConnectorKey,
    Guid RetailerId,
    DateTimeOffset RetrievedAt,
    bool IsSimulated,
    IReadOnlyList<ConnectorProduct> Items);
