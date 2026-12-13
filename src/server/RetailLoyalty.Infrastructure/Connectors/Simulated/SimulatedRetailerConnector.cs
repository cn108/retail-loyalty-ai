using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Domain.Connectors;

namespace RetailLoyalty.Infrastructure.Connectors.Simulated;

/// <summary>
/// Shared behaviour for the deterministic demo connectors. The catalogue is fixed
/// data written into the code: no network call, no random value and no clock read
/// other than the injected one. Two calls with the same clock give the same result.
/// </summary>
public abstract class SimulatedRetailerConnector : IRetailerConnector
{
    /// <summary>AS-01: the demo market is the United Kingdom, so prices are in GBP.</summary>
    public const string Currency = "GBP";

    private readonly IClock clock;

    protected SimulatedRetailerConnector(RetailerConnectorDescriptor descriptor, IClock clock)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        ArgumentNullException.ThrowIfNull(clock);

        Descriptor = descriptor;
        this.clock = clock;
    }

    public RetailerConnectorDescriptor Descriptor { get; }

    protected string SourceLabel => $"Simulated source: {Descriptor.DisplayName}";

    protected abstract IReadOnlyList<CatalogueLine> Lines { get; }

    public Task<ConnectorCatalogueSnapshot> FetchCatalogueAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var retrievedAt = clock.UtcNow;
        var items = Lines
            .Select(line => ConnectorProduct.Create(
                line.Gtin,
                line.Name,
                line.Brand,
                line.Category,
                line.Unit,
                line.Price,
                Currency,
                SourceLabel,
                retrievedAt))
            .ToArray();

        return Task.FromResult(new ConnectorCatalogueSnapshot(
            Descriptor.Key,
            Descriptor.RetailerId,
            retrievedAt,
            Descriptor.IsSimulated,
            items));
    }

    /// <summary>One fixed catalogue line owned by a concrete simulated connector.</summary>
    protected sealed record CatalogueLine(
        string Gtin,
        string Name,
        string Brand,
        string Category,
        string Unit,
        decimal Price);
}
