using RetailLoyalty.Domain.Connectors;

namespace RetailLoyalty.Application.Abstractions;

/// <summary>The current UTC time. Injected so connector output is testable.</summary>
public interface IClock
{
    DateTimeOffset UtcNow { get; }
}

/// <summary>
/// One retailer data source. In this product every implementation is simulated:
/// it makes no network call and needs no credential.
/// </summary>
public interface IRetailerConnector
{
    RetailerConnectorDescriptor Descriptor { get; }

    /// <summary>Returns the current catalogue. Safe to call again: no side effects.</summary>
    Task<ConnectorCatalogueSnapshot> FetchCatalogueAsync(CancellationToken cancellationToken);
}

/// <summary>Finds the connectors that the demo platform knows about.</summary>
public interface IRetailerConnectorRegistry
{
    IReadOnlyList<IRetailerConnector> All { get; }

    IRetailerConnector? FindByRetailerId(Guid retailerId);

    IRetailerConnector? FindByKey(string key);
}
