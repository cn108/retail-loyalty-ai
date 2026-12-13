using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RetailLoyalty.Domain.Connectors;

namespace RetailLoyalty.Infrastructure.Persistence.Configurations;

internal sealed class ConnectorRunConfiguration : IEntityTypeConfiguration<ConnectorRun>
{
    public void Configure(EntityTypeBuilder<ConnectorRun> builder)
    {
        builder.ToTable("connector_runs");
        builder.HasKey(run => run.Id);

        builder.Property(run => run.ConnectorKey).HasMaxLength(60).IsRequired();
        builder.Property(run => run.Outcome).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(run => run.StartedAt).IsRequired();
        builder.Property(run => run.FinishedAt).IsRequired();
        builder.Property(run => run.ItemCount).IsRequired();
        builder.Property(run => run.FailureReason).HasMaxLength(ConnectorRun.FailureReasonMaxLength);
        builder.Property(run => run.SafeToRetry).IsRequired();

        builder.HasIndex(run => new { run.RetailerId, run.ConnectorKey, run.StartedAt });
    }
}
