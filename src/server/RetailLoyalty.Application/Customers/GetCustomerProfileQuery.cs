using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Common;

namespace RetailLoyalty.Application.Customers;

/// <summary>Customer profile as returned by the API.</summary>
public sealed record CustomerProfileView(
    Guid UserId,
    string DisplayName,
    string Locale,
    string TimeZone,
    DateTimeOffset CreatedAt);

/// <summary>
/// Reads a customer profile. The requested id must match the authenticated user,
/// so a client cannot substitute another customer's id.
/// </summary>
public sealed class GetCustomerProfileQuery(
    ICurrentUser currentUser,
    ICustomerProfileReader reader)
{
    public async Task<CustomerProfileView> HandleAsync(Guid requestedCustomerId, CancellationToken cancellationToken)
    {
        var callerId = currentUser.UserId;
        if (!currentUser.IsAuthenticated || callerId is null)
        {
            throw new ForbiddenAccessException("Authentication is required to read a customer profile.");
        }

        if (requestedCustomerId != callerId.Value)
        {
            throw new ForbiddenAccessException("You can only read your own customer profile.");
        }

        return await reader.FindAsync(callerId.Value, cancellationToken)
            ?? throw new NotFoundException("Customer profile not found.");
    }
}
