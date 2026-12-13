using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Common;

namespace RetailLoyalty.Application.Catalogue;

/// <summary>
/// One product with every retailer's listing for it. The product must be in the
/// caller's own catalogue; the comparison then shows the other simulated retailers.
/// </summary>
public sealed class GetProductDetailQuery(
    ICurrentUser currentUser,
    ICatalogueReader reader)
{
    public async Task<ProductDetailView> HandleAsync(
        Guid retailerId,
        Guid canonicalProductId,
        CancellationToken cancellationToken)
    {
        RetailerScope.Ensure(currentUser, retailerId);

        var product = await reader
            .ReadProductAsync(retailerId, canonicalProductId, cancellationToken)
            .ConfigureAwait(false);

        return product
            ?? throw new NotFoundException("No product with that id is in this retailer's catalogue.");
    }
}
