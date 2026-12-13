using RetailLoyalty.Application.Catalogue;

namespace RetailLoyalty.Application.Abstractions;

/// <summary>Reads the stored catalogue for one retailer.</summary>
public interface ICatalogueReader
{
    /// <summary>The caller's catalogue, filtered and sorted as asked.</summary>
    Task<RetailerCatalogueView> ReadAsync(
        Guid retailerId,
        CatalogueFilter filter,
        CancellationToken cancellationToken);

    /// <summary>
    /// One canonical product with its listings. Returns null when the product does
    /// not exist or is not in the caller's catalogue, so another tenant's product
    /// is never revealed.
    /// </summary>
    Task<ProductDetailView?> ReadProductAsync(
        Guid retailerId,
        Guid canonicalProductId,
        CancellationToken cancellationToken);
}
