using Microsoft.EntityFrameworkCore;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Domain.Insights;
using RetailLoyalty.Infrastructure.Persistence;

namespace RetailLoyalty.Infrastructure.Insights;

/// <summary>
/// Stores which suggestions the customer hid. Dismissing twice keeps one row, and
/// restoring removes it, so the choice is reversible and the history is untouched.
/// </summary>
internal sealed class InsightDismissalStore(RetailLoyaltyDbContext db) : IInsightDismissalStore
{
    public async Task<IReadOnlySet<Guid>> ReadAsync(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        var ids = await db.InsightDismissals
            .AsNoTracking()
            .Where(row => row.CustomerId == customerId)
            .Select(row => row.CanonicalProductId)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return ids.ToHashSet();
    }

    public async Task DismissAsync(
        Guid customerId,
        Guid canonicalProductId,
        DateTimeOffset dismissedAt,
        CancellationToken cancellationToken)
    {
        var exists = await db.InsightDismissals
            .AnyAsync(
                row => row.CustomerId == customerId && row.CanonicalProductId == canonicalProductId,
                cancellationToken)
            .ConfigureAwait(false);

        if (exists)
        {
            return;
        }

        db.InsightDismissals.Add(InsightDismissal.Create(customerId, canonicalProductId, dismissedAt));
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<bool> RestoreAsync(
        Guid customerId,
        Guid canonicalProductId,
        CancellationToken cancellationToken)
    {
        var row = await db.InsightDismissals
            .FirstOrDefaultAsync(
                row => row.CustomerId == customerId && row.CanonicalProductId == canonicalProductId,
                cancellationToken)
            .ConfigureAwait(false);

        if (row is null)
        {
            return false;
        }

        db.InsightDismissals.Remove(row);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
