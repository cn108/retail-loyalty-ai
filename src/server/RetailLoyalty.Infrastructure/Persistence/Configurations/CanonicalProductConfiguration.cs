using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RetailLoyalty.Domain.Catalogue;

namespace RetailLoyalty.Infrastructure.Persistence.Configurations;

internal sealed class CanonicalProductConfiguration : IEntityTypeConfiguration<CanonicalProduct>
{
    public void Configure(EntityTypeBuilder<CanonicalProduct> builder)
    {
        builder.ToTable("canonical_products");
        builder.HasKey(product => product.Id);

        builder.Property(product => product.Gtin).HasMaxLength(14).IsRequired();
        builder.Property(product => product.Name).HasMaxLength(200).IsRequired();
        builder.Property(product => product.Brand).HasMaxLength(120).IsRequired();
        builder.Property(product => product.Category).HasMaxLength(80).IsRequired();
        builder.Property(product => product.Unit).HasMaxLength(40).IsRequired();
        builder.Property(product => product.CreatedAt).IsRequired();

        // One canonical product per GTIN: identity is the barcode, not the name.
        builder.HasIndex(product => product.Gtin).IsUnique();
    }
}
