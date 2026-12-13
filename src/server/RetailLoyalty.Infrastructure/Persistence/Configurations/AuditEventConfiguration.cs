using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RetailLoyalty.Domain.Audit;

namespace RetailLoyalty.Infrastructure.Persistence.Configurations;

internal sealed class AuditEventConfiguration : IEntityTypeConfiguration<AuditEvent>
{
    public void Configure(EntityTypeBuilder<AuditEvent> builder)
    {
        builder.ToTable("audit_events");
        builder.HasKey(audit => audit.Id);

        builder.Property(audit => audit.Action).HasMaxLength(100).IsRequired();
        builder.Property(audit => audit.TargetType).HasMaxLength(100);
        builder.Property(audit => audit.TargetId).HasMaxLength(100);
        builder.Property(audit => audit.CorrelationId).HasMaxLength(100);
        builder.Property(audit => audit.Summary).HasMaxLength(400);
        builder.Property(audit => audit.OccurredAt).IsRequired();

        builder.HasIndex(audit => new { audit.OccurredAt, audit.Action });
        builder.HasIndex(audit => audit.ActorUserId);
    }
}
