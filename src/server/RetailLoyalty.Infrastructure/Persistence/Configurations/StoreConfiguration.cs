using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RetailLoyalty.Domain.Retailers;

namespace RetailLoyalty.Infrastructure.Persistence.Configurations;

internal sealed class StoreConfiguration : IEntityTypeConfiguration<Store>
{
    public void Configure(EntityTypeBuilder<Store> builder)
    {
        builder.ToTable("stores");
        builder.HasKey(store => store.Id);

        builder.Property(store => store.Name).HasMaxLength(120).IsRequired();
        builder.Property(store => store.Town).HasMaxLength(80).IsRequired();
        builder.Property(store => store.IsSimulated).IsRequired();
        builder.Property(store => store.CreatedAt).IsRequired();

        builder.HasIndex(store => new { store.RetailerId, store.Name }).IsUnique();
        builder.HasOne<Retailer>()
            .WithMany()
            .HasForeignKey(store => store.RetailerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
