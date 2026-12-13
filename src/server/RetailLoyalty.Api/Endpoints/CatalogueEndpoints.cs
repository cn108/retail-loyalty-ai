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
        app.MapGet("/api/v1/admin/retailer/{retailerId:guid}/catalogue", async (
                Guid retailerId,
                GetRetailerCatalogueQuery query,
                CancellationToken cancellationToken) =>
                Results.Ok(await query.HandleAsync(retailerId, cancellationToken)))
            .RequireAuthorization(AccountEndpoints.RetailerAdminOnly)
            .WithTags("Retailer catalogue")
            .WithSummary("Stored catalogue with canonical links, match method and confidence. Another tenant is refused.");

        return app;
    }
}
