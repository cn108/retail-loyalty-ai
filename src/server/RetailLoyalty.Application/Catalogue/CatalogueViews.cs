using RetailLoyalty.Domain.Catalogue;

namespace RetailLoyalty.Application.Catalogue;

/// <summary>One retailer listing with its canonical product and match details.</summary>
public sealed record CatalogueListingView(
    string Gtin,
    string Name,
    string Brand,
    string Category,
    string Unit,
    decimal Price,
    string Currency,
    MatchMethod MatchMethod,
    int MatchConfidence,
    MatchState MatchState,
    Guid CanonicalProductId,
    string CanonicalName,
    DateTimeOffset SourceTimestamp);

/// <summary>Counts shown above the catalogue.</summary>
public sealed record CatalogueSummaryView(int Listings, int CanonicalProducts, int NeedsReview);

/// <summary>The retailer's current catalogue.</summary>
public sealed record RetailerCatalogueView(
    IReadOnlyList<CatalogueListingView> Listings,
    CatalogueSummaryView Summary);
