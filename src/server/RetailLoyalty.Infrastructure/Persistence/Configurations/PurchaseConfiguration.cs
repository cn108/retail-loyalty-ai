using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RetailLoyalty.Domain.Catalogue;
using RetailLoyalty.Domain.Purchases;
using RetailLoyalty.Domain.Retailers;

namespace RetailLoyalty.Infrastructure.Persistence.Configurations;

internal sealed class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
{
    public void Configure(EntityTypeBuilder<Purchase> builder)
    {
        builder.ToTable("purchases");
        builder.HasKey(purchase => purchase.Id);

        builder.Property(purchase => purchase.ExternalReference).HasMaxLength(100).IsRequired();
        builder.Property(purchase => purchase.Currency).HasMaxLength(3).IsRequired();
        builder.Property(purchase => purchase.SourceLabel).HasMaxLength(120).IsRequired();
        builder.Property(purchase => purchase.OccurredAt).IsRequired();
        builder.Property(purchase => purchase.ImportedAt).IsRequired();
        builder.Property(purchase => purchase.Total).HasPrecision(12, 2).IsRequired();

        // The receipt reference plus the customer is the duplicate key.
        builder.HasIndex(purchase => new { purchase.CustomerId, purchase.ExternalReference }).IsUnique();
        builder.HasIndex(purchase => new { purchase.CustomerId, purchase.OccurredAt });

        builder.HasOne<Retailer>()
            .WithMany()
            .HasForeignKey(purchase => purchase.RetailerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Store>()
            .WithMany()
            .HasForeignKey(purchase => purchase.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        var items = builder.HasMany(purchase => purchase.Items)
            .WithOne()
            .HasForeignKey(item => item.PurchaseId)
            .OnDelete(DeleteBehavior.Restrict);

        items.HasPrincipalKey(purchase => purchase.Id);

        // The list is read-only to callers; EF writes through the private field.
        builder.Navigation(purchase => purchase.Items)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasField("_items");
    }
}

internal sealed class PurchaseItemConfiguration : IEntityTypeConfiguration<PurchaseItem>
{
    public void Configure(EntityTypeBuilder<PurchaseItem> builder)
    {
        builder.ToTable("purchase_items");
        builder.HasKey(item => item.Id);

        builder.Property(item => item.RawDescription).HasMaxLength(200).IsRequired();
        builder.Property(item => item.Gtin).HasMaxLength(14);
        builder.Property(item => item.Quantity).IsRequired();
        builder.Property(item => item.UnitPrice).HasPrecision(12, 4).IsRequired();
        builder.Property(item => item.LineTotal).HasPrecision(12, 2).IsRequired();

        builder.HasIndex(item => item.PurchaseId);
        builder.HasIndex(item => item.CanonicalProductId);

        builder.HasOne<CanonicalProduct>()
            .WithMany()
            .HasForeignKey(item => item.CanonicalProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ImportBatchConfiguration : IEntityTypeConfiguration<ImportBatch>
{
    public void Configure(EntityTypeBuilder<ImportBatch> builder)
    {
        builder.ToTable("import_batches");
        builder.HasKey(batch => batch.Id);

        builder.Property(batch => batch.SourceLabel).HasMaxLength(120).IsRequired();
        builder.Property(batch => batch.IdempotencyKey).HasMaxLength(100).IsRequired();
        builder.Property(batch => batch.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(batch => batch.StartedAt).IsRequired();
        builder.Property(batch => batch.FinishedAt).IsRequired();

        // One batch per customer, source and key: a repeat request finds it.
        builder.HasIndex(batch => new { batch.CustomerId, batch.SourceLabel, batch.IdempotencyKey })
            .IsUnique();

        builder.HasMany(batch => batch.Issues)
            .WithOne()
            .HasForeignKey(issue => issue.ImportBatchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(batch => batch.Issues)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasField("_issues");
    }
}

internal sealed class ImportBatchIssueConfiguration : IEntityTypeConfiguration<ImportBatchIssue>
{
    public void Configure(EntityTypeBuilder<ImportBatchIssue> builder)
    {
        builder.ToTable("import_batch_issues");
        builder.HasKey(issue => issue.Id);

        builder.Property(issue => issue.Reason).HasMaxLength(300).IsRequired();
        builder.HasIndex(issue => issue.ImportBatchId);
    }
}
