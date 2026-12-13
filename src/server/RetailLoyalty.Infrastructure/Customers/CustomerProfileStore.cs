using Microsoft.EntityFrameworkCore;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Customers;
using RetailLoyalty.Domain.Customers;
using RetailLoyalty.Infrastructure.Persistence;

namespace RetailLoyalty.Infrastructure.Customers;

internal sealed class CustomerProfileStore(RetailLoyaltyDbContext db) : ICustomerProfileReader, ICustomerProfileWriter
{
    public async Task<CustomerProfileView?> FindAsync(Guid userId, CancellationToken cancellationToken)
    {
        var profile = await db.CustomerProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(candidate => candidate.UserId == userId, cancellationToken)
            .ConfigureAwait(false);

        return profile is null
            ? null
            : new CustomerProfileView(
                profile.UserId,
                profile.DisplayName,
                profile.Locale,
                profile.TimeZone,
                profile.CreatedAt);
    }

    public async Task CreateAsync(Guid userId, string displayName, CancellationToken cancellationToken)
    {
        var exists = await db.CustomerProfiles
            .AnyAsync(profile => profile.UserId == userId, cancellationToken)
            .ConfigureAwait(false);

        if (exists)
        {
            return;
        }

        db.CustomerProfiles.Add(CustomerProfile.Create(userId, displayName, DateTimeOffset.UtcNow));
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
