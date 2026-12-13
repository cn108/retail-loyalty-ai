using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Common;

namespace RetailLoyalty.Application.Catalogue;

/// <summary>
/// Returns the catalogue stored for the caller's retailer. Another tenant is refused
/// by the shared retailer scope rule.
/// </summary>
public sealed class GetRetailerCatalogueQuery(
    ICurrentUser currentUser,
    ICatalogueReader reader)
{
    public Task<RetailerCatalogueView> HandleAsync(Guid retailerId, CancellationToken cancellationToken)
    {
        RetailerScope.Ensure(currentUser, retailerId);
        return reader.ReadAsync(retailerId, cancellationToken);
    }
}
