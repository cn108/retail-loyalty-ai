using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Common;
using RetailLoyalty.Domain.Audit;
using RetailLoyalty.Domain.Promotions;

namespace RetailLoyalty.Application.Promotions;

/// <summary>The lifecycle actions a retailer admin may ask for.</summary>
public enum PromotionAction
{
    Activate,
    Pause,
    Expire,
    Archive,
}

/// <summary>Creates a draft promotion for the caller's own retailer.</summary>
public sealed class CreatePromotionCommand(
    ICurrentUser currentUser,
    IPromotionStore store,
    IClock clock,
    IAuditWriter audit)
{
    public async Task<PromotionView> HandleAsync(
        Guid retailerId,
        PromotionInput input,
        CancellationToken cancellationToken)
    {
        RetailerScope.Ensure(currentUser, retailerId);
        ArgumentNullException.ThrowIfNull(input);

        var now = clock.UtcNow;
        var promotion = Promotion.Create(
            retailerId,
            input.Title,
            input.Terms,
            input.ParseDiscountType(),
            input.DiscountValue,
            input.Currency,
            input.StartsAt,
            input.EndsAt,
            input.MinimumQuantity,
            input.MemberOnly,
            input.Stackable,
            input.ProductIdsOrEmpty(),
            now);

        await store.AddAsync(promotion, cancellationToken).ConfigureAwait(false);
        await RecordAsync(AuditActions.PromotionCreated, promotion, now, cancellationToken)
            .ConfigureAwait(false);

        return await store
            .ReadOneAsync(retailerId, promotion.Id, now, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new NotFoundException("The promotion could not be read back after saving.");
    }

    private Task RecordAsync(
        string action,
        Promotion promotion,
        DateTimeOffset now,
        CancellationToken cancellationToken) =>
        audit.RecordAsync(
            new AuditEntry(
                action,
                currentUser.UserId,
                promotion.RetailerId,
                "promotion",
                promotion.Id.ToString(),
                Summary: $"Promotion '{promotion.Title}' in state {promotion.Status}."),
            cancellationToken);
}

/// <summary>Changes a promotion the caller's retailer owns.</summary>
public sealed class UpdatePromotionCommand(
    ICurrentUser currentUser,
    IPromotionStore store,
    IClock clock,
    IAuditWriter audit)
{
    public async Task<PromotionView> HandleAsync(
        Guid retailerId,
        Guid promotionId,
        PromotionInput input,
        CancellationToken cancellationToken)
    {
        RetailerScope.Ensure(currentUser, retailerId);
        ArgumentNullException.ThrowIfNull(input);

        var promotion = await store
            .FindAsync(retailerId, promotionId, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new NotFoundException("No promotion with that id belongs to this retailer.");

        var now = clock.UtcNow;
        promotion.UpdateDetails(
            input.Title,
            input.Terms,
            input.ParseDiscountType(),
            input.DiscountValue,
            input.Currency,
            input.StartsAt,
            input.EndsAt,
            input.MinimumQuantity,
            input.MemberOnly,
            input.Stackable,
            input.ProductIdsOrEmpty(),
            now);

        await store.SaveAsync(promotion, cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync(
                new AuditEntry(
                    AuditActions.PromotionUpdated,
                    currentUser.UserId,
                    retailerId,
                    "promotion",
                    promotion.Id.ToString(),
                    Summary: $"Updated promotion '{promotion.Title}'."),
                cancellationToken)
            .ConfigureAwait(false);

        return await store
            .ReadOneAsync(retailerId, promotion.Id, now, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new NotFoundException("The promotion could not be read back after saving.");
    }
}

/// <summary>Activate, pause, expire or archive a promotion the caller owns.</summary>
public sealed class ChangePromotionStatusCommand(
    ICurrentUser currentUser,
    IPromotionStore store,
    IClock clock,
    IAuditWriter audit)
{
    public async Task<PromotionView> HandleAsync(
        Guid retailerId,
        Guid promotionId,
        PromotionAction action,
        CancellationToken cancellationToken)
    {
        RetailerScope.Ensure(currentUser, retailerId);

        var promotion = await store
            .FindAsync(retailerId, promotionId, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new NotFoundException("No promotion with that id belongs to this retailer.");

        var now = clock.UtcNow;
        var (auditAction, summary) = action switch
        {
            PromotionAction.Activate => (AuditActions.PromotionActivated, "Activated"),
            PromotionAction.Pause => (AuditActions.PromotionPaused, "Paused"),
            PromotionAction.Expire => (AuditActions.PromotionExpired, "Expired"),
            PromotionAction.Archive => (AuditActions.PromotionArchived, "Archived"),
            _ => throw new ValidationFailedException("The promotion action is not known."),
        };

        switch (action)
        {
            case PromotionAction.Activate:
                promotion.Activate(now);
                break;
            case PromotionAction.Pause:
                promotion.Pause(now);
                break;
            case PromotionAction.Expire:
                promotion.Expire(now);
                break;
            case PromotionAction.Archive:
                promotion.Archive(now);
                break;
        }

        await store.SaveAsync(promotion, cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync(
                new AuditEntry(
                    auditAction,
                    currentUser.UserId,
                    retailerId,
                    "promotion",
                    promotion.Id.ToString(),
                    Summary: $"{summary} promotion '{promotion.Title}'."),
                cancellationToken)
            .ConfigureAwait(false);

        return await store
            .ReadOneAsync(retailerId, promotion.Id, now, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new NotFoundException("The promotion could not be read back after saving.");
    }
}
