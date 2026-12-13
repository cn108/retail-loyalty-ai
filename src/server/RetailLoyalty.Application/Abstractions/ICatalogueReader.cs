using RetailLoyalty.Application.Catalogue;

namespace RetailLoyalty.Application.Abstractions;

/// <summary>Reads the stored catalogue for one retailer.</summary>
public interface ICatalogueReader
{
    Task<RetailerCatalogueView> ReadAsync(Guid retailerId, CancellationToken cancellationToken);
}
