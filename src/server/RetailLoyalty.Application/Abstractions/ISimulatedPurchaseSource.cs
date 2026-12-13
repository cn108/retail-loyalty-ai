namespace RetailLoyalty.Application.Abstractions;

/// <summary>
/// Produces the fixed synthetic purchase history for a demo customer. The same
/// customer and the same clock day always give the same rows.
/// </summary>
public interface ISimulatedPurchaseSource
{
    string SourceLabel { get; }

    IReadOnlyList<PurchaseImportRow> Create(Guid customerId, DateTimeOffset now);
}
