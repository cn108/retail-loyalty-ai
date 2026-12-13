using RetailLoyalty.Application.Abstractions;

namespace RetailLoyalty.Infrastructure.Connectors.Simulated;

/// <summary>
/// Finds the demo connectors by key or retailer id. Duplicate keys or duplicate
/// retailers fail at startup, so a lookup can never be ambiguous.
/// </summary>
public sealed class SimulatedRetailerConnectorRegistry : IRetailerConnectorRegistry
{
    private readonly IRetailerConnector[] connectors;

    public SimulatedRetailerConnectorRegistry(IEnumerable<IRetailerConnector> connectors)
    {
        ArgumentNullException.ThrowIfNull(connectors);

        this.connectors = connectors.ToArray();
        if (this.connectors.Length == 0)
        {
            throw new InvalidOperationException("At least one retailer connector is required.");
        }

        if (this.connectors.Select(connector => connector.Descriptor.Key).Distinct(StringComparer.Ordinal).Count()
            != this.connectors.Length)
        {
            throw new InvalidOperationException("Two retailer connectors use the same key.");
        }

        if (this.connectors.Select(connector => connector.Descriptor.RetailerId).Distinct().Count()
            != this.connectors.Length)
        {
            throw new InvalidOperationException("Two retailer connectors use the same retailer id.");
        }
    }

    public IReadOnlyList<IRetailerConnector> All => connectors;

    public IRetailerConnector? FindByRetailerId(Guid retailerId) =>
        connectors.FirstOrDefault(connector => connector.Descriptor.RetailerId == retailerId);

    public IRetailerConnector? FindByKey(string key) =>
        connectors.FirstOrDefault(connector =>
            string.Equals(connector.Descriptor.Key, key, StringComparison.Ordinal));
}
