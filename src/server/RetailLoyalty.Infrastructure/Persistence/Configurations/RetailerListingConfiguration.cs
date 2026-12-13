using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RetailLoyalty.Domain.Catalogue;
using RetailLoyalty.Domain.Retailers;

namespace RetailLoyalty.Infrastructure.Persistence.Configurations;

internal sealed class RetailerListingConfiguration : IEntityTypeConfiguration<RetailerListing>
{
    public void Configure(EntityTypeBuilder<RetailerListing> builder)
    {
        builder.ToTable("retailer_listings");
        builder.HasKey(listing => listing.Id);

        builder.Property(listing => listing.Gtin).HasMaxLength(14).IsRequired();
        builder.Property(listing => listing.Name).HasMaxLength(200).IsRequired();
        builder.Property(listing => listing.Brand).HasMaxLength(120).IsRequired();
        builder.Property(listing => listing.Category).HasMaxLength(80).IsRequired();
        builder.Property(listing => listing.Unit).HasMaxLength(40).IsRequired();
        builder.Property(listing => listing.Price).HasPrecision(10, 2).IsRequired();
        builder.Property(listing => listing.Currency).HasMaxLength(3).IsRequired();
        builder.Property(listing => listing.MatchMethod).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(listing => listing.MatchConfidence).IsRequired();
        builder.Property(listing => listing.MatchState).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(listing => listing.SourceLabel).HasMaxLength(120).IsRequired();
        builder.Property(listing => listing.SourceTimestamp).IsRequired();
        builder.Property(listing => listing.CreatedAt).IsRequired();
        builder.Property(listing => listing.UpdatedAt).IsRequired();

        builder.HasIndex(listing => new { listing.RetailerId, listing.Gtin }).IsUnique();
        builder.HasIndex(listing => new { listing.RetailerId, listing.Name });

        builder.HasOne<Retailer>()
            .WithMany()
            .HasForeignKey(listing => listing.RetailerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<CanonicalProduct>()
            .WithMany()
            .HasForeignKey(listing => listing.CanonicalProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
