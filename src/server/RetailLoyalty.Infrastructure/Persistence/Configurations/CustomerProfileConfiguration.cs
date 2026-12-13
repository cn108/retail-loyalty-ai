using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RetailLoyalty.Domain.Customers;
using RetailLoyalty.Infrastructure.Persistence.Identity;

namespace RetailLoyalty.Infrastructure.Persistence.Configurations;

internal sealed class CustomerProfileConfiguration : IEntityTypeConfiguration<CustomerProfile>
{
    public void Configure(EntityTypeBuilder<CustomerProfile> builder)
    {
        builder.ToTable("customer_profiles");
        builder.HasKey(profile => profile.UserId);

        builder.Property(profile => profile.DisplayName)
            .HasMaxLength(CustomerProfile.DisplayNameMaxLength)
            .IsRequired();

        builder.Property(profile => profile.Locale).HasMaxLength(16).IsRequired();
        builder.Property(profile => profile.TimeZone).HasMaxLength(64).IsRequired();
        builder.Property(profile => profile.CreatedAt).IsRequired();

        builder.HasOne<ApplicationUser>()
            .WithOne()
            .HasForeignKey<CustomerProfile>(profile => profile.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
