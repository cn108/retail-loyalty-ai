using RetailLoyalty.Domain.Connectors;

namespace RetailLoyalty.Application.Abstractions;

/// <summary>What one catalogue import changed.</summary>
public sealed record CatalogueImportResult(int Created, int Updated, int Matched, int NeedsReview);

/// <summary>
/// Stores a connector catalogue snapshot as retailer listings, creates canonical
/// products for new GTINs and records the match decision for each listing.
/// </summary>
public interface ICatalogueImporter
{
    Task<CatalogueImportResult> ImportAsync(
        Guid retailerId,
        ConnectorCatalogueSnapshot snapshot,
        CancellationToken cancellationToken);
}
