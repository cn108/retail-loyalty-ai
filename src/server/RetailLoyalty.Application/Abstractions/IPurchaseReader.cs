using RetailLoyalty.Application.Purchases;

namespace RetailLoyalty.Application.Abstractions;

/// <summary>Reads one customer's purchase history. The customer id comes from claims.</summary>
public interface IPurchaseReader
{
    Task<PagedPurchasesView> ReadAsync(
        Guid customerId,
        PurchaseFilter filter,
        CancellationToken cancellationToken);
}
