using RetailLoyalty.Api.Authentication;
using RetailLoyalty.Application.Promotions;

namespace RetailLoyalty.Api.Endpoints;

/// <summary>The lifecycle action a retailer admin sends.</summary>
public sealed record ChangePromotionStatusRequest(string? Action);

/// <summary>
/// Customer offers with their terms, expiry and potential saving, and retailer
/// promotion management scoped to the caller's own tenant. Every price here is
/// simulated and the three savings measures are returned apart.
/// </summary>
public static class PromotionEndpoints
{
    public static IEndpointRouteBuilder MapPromotionEndpoints(this IEndpointRouteBuilder app)
    {
        var offers = app.MapGroup("/api/v1/offers")
            .RequireAuthorization(AccountEndpoints.CustomerOnly)
            .WithTags("Offers");

        offers.MapGet("/", async (
                GetOffersQuery query,
                CancellationToken cancellationToken) =>
                Results.Ok(await query.HandleAsync(cancellationToken)))
            .WithSummary(
                "Eligible simulated offers for products the caller has bought, with terms, expiry "
                + "and the potential saving. An offer without a defensible reference price carries no saving.");

        offers.MapGet("/savings", async (
                GetSavingsSummaryQuery query,
                CancellationToken cancellationToken) =>
                Results.Ok(await query.HandleAsync(cancellationToken)))
            .WithSummary(
                "The three savings measures as separate groups: potential, observed and realised "
                + "demo. They are never combined into one total.");

        offers.MapGet("/{promotionId:guid}", async (
                Guid promotionId,
                GetOfferQuery query,
                CancellationToken cancellationToken) =>
                Results.Ok(await query.HandleAsync(promotionId, cancellationToken)))
            .WithSummary(
                "One offer with every eligibility reason. A promotion that covers none of the "
                + "caller's purchases returns 404.");

        var admin = app.MapGroup("/api/v1/admin/retailer/{retailerId:guid}/promotions")
            .RequireAuthorization(AccountEndpoints.RetailerAdminOnly)
            .WithTags("Retailer promotions");

        admin.MapGet("/", async (
                Guid retailerId,
                GetRetailerPromotionsQuery query,
                CancellationToken cancellationToken) =>
                Results.Ok(await query.HandleAsync(retailerId, cancellationToken)))
            .WithSummary("Promotions for the caller's own retailer with counts by state.");

        admin.MapGet("/{promotionId:guid}", async (
                Guid retailerId,
                Guid promotionId,
                GetRetailerPromotionQuery query,
                CancellationToken cancellationToken) =>
                Results.Ok(await query.HandleAsync(retailerId, promotionId, cancellationToken)))
            .WithSummary("One promotion in the caller's tenant. Another tenant returns 403 or 404.");

        admin.MapPost("/", async (
                Guid retailerId,
                PromotionInput input,
                CreatePromotionCommand command,
                CancellationToken cancellationToken) =>
                Results.Created(
                    $"/api/v1/admin/retailer/{retailerId}/promotions",
                    await command.HandleAsync(retailerId, input, cancellationToken)))
            .AddEndpointFilter<AntiforgeryFilter>()
            .WithSummary("Creates a draft simulated promotion for the caller's retailer.");

        admin.MapPut("/{promotionId:guid}", async (
                Guid retailerId,
                Guid promotionId,
                PromotionInput input,
                UpdatePromotionCommand command,
                CancellationToken cancellationToken) =>
                Results.Ok(await command.HandleAsync(retailerId, promotionId, input, cancellationToken)))
            .AddEndpointFilter<AntiforgeryFilter>()
            .WithSummary("Changes a promotion that has not ended.");

        admin.MapPost("/{promotionId:guid}/status", async (
                Guid retailerId,
                Guid promotionId,
                ChangePromotionStatusRequest request,
                ChangePromotionStatusCommand command,
                CancellationToken cancellationToken) =>
            {
                if (!Enum.TryParse<PromotionAction>(request.Action, ignoreCase: true, out var action))
                {
                    return Results.ValidationProblem(new Dictionary<string, string[]>
                    {
                        ["action"] = ["Use Activate, Pause, Expire or Archive."],
                    });
                }

                return Results.Ok(await command.HandleAsync(
                    retailerId,
                    promotionId,
                    action,
                    cancellationToken));
            })
            .AddEndpointFilter<AntiforgeryFilter>()
            .WithSummary(
                "Moves a promotion through its lifecycle. A state that forbids the action returns 409.");

        return app;
    }
}
