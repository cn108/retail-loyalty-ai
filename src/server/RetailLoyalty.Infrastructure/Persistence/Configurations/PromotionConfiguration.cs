using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RetailLoyalty.Domain.Catalogue;
using RetailLoyalty.Domain.Promotions;

namespace RetailLoyalty.Infrastructure.Persistence.Configurations;

internal sealed class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.ToTable("promotions");
        builder.HasKey(promotion => promotion.Id);

        builder.Property(promotion => promotion.Title).HasMaxLength(120).IsRequired();
        builder.Property(promotion => promotion.Terms).HasMaxLength(400).IsRequired();
        builder.Property(promotion => promotion.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(promotion => promotion.DiscountType).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(promotion => promotion.DiscountValue).HasPrecision(12, 2).IsRequired();
        builder.Property(promotion => promotion.Currency).HasMaxLength(3).IsRequired();
        builder.Property(promotion => promotion.StartsAt).IsRequired();
        builder.Property(promotion => promotion.EndsAt).IsRequired();
        builder.Property(promotion => promotion.CreatedAt).IsRequired();
        builder.Property(promotion => promotion.UpdatedAt).IsRequired();

        builder.HasIndex(promotion => new { promotion.RetailerId, promotion.EndsAt });

        builder.HasMany(promotion => promotion.Products)
            .WithOne()
            .HasForeignKey(product => product.PromotionId)
            .OnDelete(DeleteBehavior.Cascade);

        // The list is read-only to callers; EF writes through the private field.
        builder.Navigation(promotion => promotion.Products)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasField("_products");
    }
}

internal sealed class PromotionProductConfiguration : IEntityTypeConfiguration<PromotionProduct>
{
    public void Configure(EntityTypeBuilder<PromotionProduct> builder)
    {
        builder.ToTable("promotion_products");
        builder.HasKey(product => product.Id);

        builder.HasIndex(product => new { product.PromotionId, product.CanonicalProductId }).IsUnique();

        builder.HasOne<CanonicalProduct>()
            .WithMany()
            .HasForeignKey(product => product.CanonicalProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
