using RetailLoyalty.Application.Customers;

namespace RetailLoyalty.Application.Abstractions;

/// <summary>Reads customer profiles. Implemented by infrastructure.</summary>
public interface ICustomerProfileReader
{
    Task<CustomerProfileView?> FindAsync(Guid userId, CancellationToken cancellationToken);
}

/// <summary>Creates the demo customer profile row for a new account.</summary>
public interface ICustomerProfileWriter
{
    Task CreateAsync(Guid userId, string displayName, CancellationToken cancellationToken);
}
