namespace RetailLoyalty.Domain.Insights;

/// <summary>
/// A customer's choice to stop showing a replenishment suggestion for one product.
/// The history is kept; only the suggestion is hidden, so the choice is reversible.
/// </summary>
public sealed class InsightDismissal
{
    private InsightDismissal()
    {
    }

    public Guid Id { get; private set; }

    public Guid CustomerId { get; private set; }

    public Guid CanonicalProductId { get; private set; }

    public DateTimeOffset DismissedAt { get; private set; }

    public static InsightDismissal Create(
        Guid customerId,
        Guid canonicalProductId,
        DateTimeOffset dismissedAt)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("A dismissal needs a customer id.", nameof(customerId));
        }

        if (canonicalProductId == Guid.Empty)
        {
            throw new ArgumentException(
                "A dismissal needs a canonical product id.",
                nameof(canonicalProductId));
        }

        if (dismissedAt == default)
        {
            throw new ArgumentException("A dismissal needs the time it happened.", nameof(dismissedAt));
        }

        return new InsightDismissal
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            CanonicalProductId = canonicalProductId,
            DismissedAt = dismissedAt,
        };
    }
}
