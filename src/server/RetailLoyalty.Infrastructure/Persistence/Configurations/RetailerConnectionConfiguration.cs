using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RetailLoyalty.Domain.Connectors;

namespace RetailLoyalty.Infrastructure.Persistence.Configurations;

internal sealed class RetailerConnectionConfiguration : IEntityTypeConfiguration<RetailerConnection>
{
    public void Configure(EntityTypeBuilder<RetailerConnection> builder)
    {
        builder.ToTable("retailer_connections");
        builder.HasKey(connection => connection.Id);

        builder.Property(connection => connection.ConnectorKey).HasMaxLength(60).IsRequired();
        builder.Property(connection => connection.State).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(connection => connection.IsSimulated).IsRequired();
        builder.Property(connection => connection.CreatedAt).IsRequired();
        builder.Property(connection => connection.UpdatedAt).IsRequired();
        builder.Property(connection => connection.LastError).HasMaxLength(RetailerConnection.ErrorMaxLength);

        builder.HasIndex(connection => new { connection.RetailerId, connection.ConnectorKey }).IsUnique();
    }
}
