using RetailLoyalty.Application.Catalogue;

namespace RetailLoyalty.Api.Endpoints;

/// <summary>
/// Read-only catalogue for the signed-in retailer. Identity, unit, price and the
/// match decision are all returned so the demo can show how a listing was linked.
/// </summary>
public static class CatalogueEndpoints
{
    public static IEndpointRouteBuilder MapCatalogueEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/admin/retailer/{retailerId:guid}/catalogue")
            .RequireAuthorization(AccountEndpoints.RetailerAdminOnly)
            .WithTags("Retailer catalogue");

        group.MapGet("/", async (
                Guid retailerId,
                GetRetailerCatalogueQuery query,
                string? search,
                string? matchState,
                string? sort,
                CancellationToken cancellationToken) =>
                Results.Ok(await query.HandleAsync(
                    retailerId,
                    search,
                    matchState,
                    sort,
                    cancellationToken)))
            .WithSummary(
                "Stored catalogue with canonical links, match method and confidence. "
                + "Search, matchState and sort are optional. Another tenant is refused.");

        group.MapGet("/products/{canonicalProductId:guid}", async (
                Guid retailerId,
                Guid canonicalProductId,
                GetProductDetailQuery query,
                CancellationToken cancellationToken) =>
                Results.Ok(await query.HandleAsync(retailerId, canonicalProductId, cancellationToken)))
            .WithSummary(
                "One canonical product with product identity, every simulated retailer listing "
                + "for it and a unit-safe price comparison. A product outside the caller's "
                + "catalogue is not found.");

        return app;
    }
}
