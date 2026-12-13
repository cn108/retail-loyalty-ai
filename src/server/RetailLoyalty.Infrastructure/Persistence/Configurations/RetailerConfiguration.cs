using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RetailLoyalty.Domain.Retailers;

namespace RetailLoyalty.Infrastructure.Persistence.Configurations;

internal sealed class RetailerConfiguration : IEntityTypeConfiguration<Retailer>
{
    public void Configure(EntityTypeBuilder<Retailer> builder)
    {
        builder.ToTable("retailers");
        builder.HasKey(retailer => retailer.Id);

        builder.Property(retailer => retailer.Name).HasMaxLength(120).IsRequired();
        builder.Property(retailer => retailer.IsSimulated).IsRequired();
        builder.Property(retailer => retailer.CreatedAt).IsRequired();

        builder.HasIndex(retailer => retailer.Name).IsUnique();
    }
}
