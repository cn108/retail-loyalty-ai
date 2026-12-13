using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Domain.Audit;
using RetailLoyalty.Infrastructure.Persistence;

namespace RetailLoyalty.Infrastructure.Audit;

internal sealed class AuditWriter(RetailLoyaltyDbContext db) : IAuditWriter
{
    public async Task RecordAsync(AuditEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);

        db.AuditEvents.Add(AuditEvent.Record(
            entry.Action,
            DateTimeOffset.UtcNow,
            entry.ActorUserId,
            entry.RetailerId,
            entry.TargetType,
            entry.TargetId,
            entry.CorrelationId,
            entry.Summary));

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
