namespace RetailLoyalty.Application.Abstractions;

/// <summary>An audit entry. Summaries must never contain secrets or personal content.</summary>
public sealed record AuditEntry(
    string Action,
    Guid? ActorUserId = null,
    Guid? RetailerId = null,
    string? TargetType = null,
    string? TargetId = null,
    string? CorrelationId = null,
    string? Summary = null);

/// <summary>Writes security-relevant audit events.</summary>
public interface IAuditWriter
{
    Task RecordAsync(AuditEntry entry, CancellationToken cancellationToken);
}
