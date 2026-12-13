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
    public Task<RetailerCatalogueView> HandleAsync(
        Guid retailerId,
        string? search,
        string? matchState,
        string? sort,
        CancellationToken cancellationToken)
    {
        RetailerScope.Ensure(currentUser, retailerId);

        var filter = CatalogueFilter.Create(search, matchState, sort);
        return reader.ReadAsync(retailerId, filter, cancellationToken);
    }
}
