using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Common;
using RetailLoyalty.Domain.Identity;

namespace RetailLoyalty.Application.Purchases;

/// <summary>
/// Reads the signed-in customer's own purchase history. The customer id is taken
/// from the authentication ticket, never from the request, so one customer cannot
/// read another customer's purchases.
/// </summary>
public sealed class GetPurchasesQuery(
    ICurrentUser currentUser,
    IPurchaseReader reader)
{
    public Task<PagedPurchasesView> HandleAsync(
        DateTimeOffset? from,
        DateTimeOffset? to,
        Guid? retailerId,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var customerId = currentUser.UserId;
        if (!currentUser.IsInRole(DemoRoles.Customer) || customerId is null)
        {
            throw new ForbiddenAccessException("Purchase history belongs to a customer account.");
        }

        var filter = PurchaseFilter.Create(from, to, retailerId, search, page, pageSize);
        return reader.ReadAsync(customerId.Value, filter, cancellationToken);
    }
}
