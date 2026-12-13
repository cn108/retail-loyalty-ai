using RetailLoyalty.Api.Authentication;
using RetailLoyalty.Application.Purchases;

namespace RetailLoyalty.Api.Endpoints;

/// <summary>Optional body for a demo import. The default key makes a retry safe.</summary>
public sealed record ImportDemoPurchasesRequest(string? IdempotencyKey);

/// <summary>
/// Customer purchase history. The customer is always the signed-in account, so one
/// customer cannot read another customer's data. Every purchase here is synthetic.
/// </summary>
public static class PurchaseEndpoints
{
    public static IEndpointRouteBuilder MapPurchaseEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/purchases")
            .RequireAuthorization(AccountEndpoints.CustomerOnly)
            .WithTags("Purchases");

        group.MapGet("/", async (
                GetPurchasesQuery query,
                CancellationToken cancellationToken,
                DateTimeOffset? from = null,
                DateTimeOffset? to = null,
                Guid? retailerId = null,
                string? search = null,
                int page = 1,
                int pageSize = 20) =>
                Results.Ok(await query.HandleAsync(
                    from,
                    to,
                    retailerId,
                    search,
                    page,
                    pageSize,
                    cancellationToken)))
            .WithSummary(
                "The caller's own purchase history with lines, page and whole-filter totals. "
                + "Date, retailer and text filters are optional.");

        app.MapPost("/api/v1/demo/purchases/import", async (
                ImportDemoPurchasesRequest? request,
                ImportDemoPurchasesCommand command,
                CancellationToken cancellationToken) =>
                Results.Ok(await command.HandleAsync(request?.IdempotencyKey, cancellationToken)))
            .RequireAuthorization(AccountEndpoints.CustomerOnly)
            .AddEndpointFilter<AntiforgeryFilter>()
            .WithTags("Purchases")
            .WithSummary(
                "Imports the fixed twelve-week synthetic history for the signed-in customer. "
                + "The same idempotency key returns the stored batch and imports nothing.");

        return app;
    }
}
