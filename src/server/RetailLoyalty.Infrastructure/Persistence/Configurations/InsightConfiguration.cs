using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RetailLoyalty.Domain.Catalogue;
using RetailLoyalty.Domain.Insights;

namespace RetailLoyalty.Infrastructure.Persistence.Configurations;

internal sealed class InsightDismissalConfiguration : IEntityTypeConfiguration<InsightDismissal>
{
    public void Configure(EntityTypeBuilder<InsightDismissal> builder)
    {
        builder.ToTable("insight_dismissals");
        builder.HasKey(row => row.Id);

        builder.Property(row => row.DismissedAt).IsRequired();

        // One hidden suggestion per customer and product, so a repeat click is safe.
        builder.HasIndex(row => new { row.CustomerId, row.CanonicalProductId }).IsUnique();

        builder.HasOne<CanonicalProduct>()
            .WithMany()
            .HasForeignKey(row => row.CanonicalProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
