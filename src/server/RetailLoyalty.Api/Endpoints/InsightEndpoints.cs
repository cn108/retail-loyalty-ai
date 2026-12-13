using RetailLoyalty.Api.Authentication;
using RetailLoyalty.Application.Insights;

namespace RetailLoyalty.Api.Endpoints;

/// <summary>
/// The signed-in customer's repeat-purchase insights. Every figure comes from
/// stored synthetic purchases and the deterministic calculator, never from an AI
/// model, and the calculation version travels with the result.
/// </summary>
public static class InsightEndpoints
{
    public static IEndpointRouteBuilder MapInsightEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/insights")
            .RequireAuthorization(AccountEndpoints.CustomerOnly)
            .WithTags("Insights");

        group.MapGet("/summary", async (
                GetInsightsSummaryQuery query,
                CancellationToken cancellationToken) =>
                Results.Ok(await query.HandleAsync(cancellationToken)))
            .WithSummary(
                "Counts of products with history, due and overdue suggestions and the three nearest, "
                + "for the signed-in customer.");

        group.MapGet("/repeat-purchases", async (
                GetRepeatPurchasesQuery query,
                CancellationToken cancellationToken) =>
                Results.Ok(await query.HandleAsync(cancellationToken)))
            .WithSummary(
                "Observed repeat purchases per product: purchase count, median gap, typical quantity "
                + "and spend within the analysis window.");

        group.MapGet("/replenishment", async (
                GetReplenishmentQuery query,
                CancellationToken cancellationToken) =>
                Results.Ok(await query.HandleAsync(cancellationToken)))
            .WithSummary(
                "One prediction per product with confidence, predicted window and reason codes. "
                + "A product with too little history returns status InsufficientHistory and no dates.");

        group.MapPost("/{canonicalProductId:guid}/dismiss", async (
                Guid canonicalProductId,
                DismissInsightCommand command,
                CancellationToken cancellationToken) =>
            {
                await command.HandleAsync(canonicalProductId, cancellationToken);
                return Results.NoContent();
            })
            .AddEndpointFilter<AntiforgeryFilter>()
            .WithSummary("Hides the suggestion for one product the caller has bought. History is kept.");

        group.MapDelete("/{canonicalProductId:guid}/dismiss", async (
                Guid canonicalProductId,
                RestoreInsightCommand command,
                CancellationToken cancellationToken) =>
            {
                await command.HandleAsync(canonicalProductId, cancellationToken);
                return Results.NoContent();
            })
            .AddEndpointFilter<AntiforgeryFilter>()
            .WithSummary("Brings back a suggestion the caller hid earlier.");

        return app;
    }
}
