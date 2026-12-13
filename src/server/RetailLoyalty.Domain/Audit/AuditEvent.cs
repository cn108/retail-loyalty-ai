namespace RetailLoyalty.Domain.Audit;

/// <summary>
/// Security-relevant event. It stores identifiers and a short summary only: no
/// passwords, tokens, prompt content or purchase details.
/// </summary>
public sealed class AuditEvent
{
    private AuditEvent()
    {
    }

    public Guid Id { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    public string Action { get; private set; } = string.Empty;

    public Guid? ActorUserId { get; private set; }

    public Guid? RetailerId { get; private set; }

    public string? TargetType { get; private set; }

    public string? TargetId { get; private set; }

    public string? CorrelationId { get; private set; }

    public string? Summary { get; private set; }

    public static AuditEvent Record(
        string action,
        DateTimeOffset occurredAt,
        Guid? actorUserId,
        Guid? retailerId = null,
        string? targetType = null,
        string? targetId = null,
        string? correlationId = null,
        string? summary = null)
    {
        if (string.IsNullOrWhiteSpace(action) || action.Length > 100)
        {
            throw new ArgumentException("An audit action is required and must be 100 characters or fewer.", nameof(action));
        }

        return new AuditEvent
        {
            Id = Guid.NewGuid(),
            Action = action,
            OccurredAt = occurredAt,
            ActorUserId = actorUserId,
            RetailerId = retailerId,
            TargetType = Truncate(targetType, 100),
            TargetId = Truncate(targetId, 100),
            CorrelationId = Truncate(correlationId, 100),
            Summary = Truncate(summary, 400),
        };
    }

    private static string? Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        return trimmed.Length <= maxLength ? trimmed : trimmed[..maxLength];
    }
}

/// <summary>Known audit action names.</summary>
public static class AuditActions
{
    public const string SignInSucceeded = "auth.sign-in.succeeded";
    public const string SignInFailed = "auth.sign-in.failed";
    public const string SignedOut = "auth.sign-out";
    public const string Registered = "auth.registered";
    public const string AccessDenied = "security.access-denied";
    public const string PromotionCreated = "promotion.created";
    public const string PromotionUpdated = "promotion.updated";
    public const string PromotionActivated = "promotion.activated";
    public const string PromotionPaused = "promotion.paused";
    public const string PromotionExpired = "promotion.expired";
    public const string PromotionArchived = "promotion.archived";
}
