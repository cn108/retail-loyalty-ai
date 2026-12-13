namespace RetailLoyalty.Api.IntegrationTests;

internal sealed record CatalogueListingDto(
    string Gtin,
    string Name,
    string Brand,
    string Category,
    string Unit,
    decimal Price,
    string Currency,
    string MatchMethod,
    int MatchConfidence,
    string MatchState,
    Guid CanonicalProductId,
    string CanonicalName,
    string SourceLabel,
    DateTimeOffset SourceTimestamp);

internal sealed record CatalogueSummaryDto(int Listings, int CanonicalProducts, int NeedsReview);

internal sealed record CatalogueDto(
    List<CatalogueListingDto> Listings,
    CatalogueSummaryDto Summary);

internal sealed record ProductListingDto(
    Guid RetailerId,
    string RetailerName,
    bool IsOwnRetailer,
    string Name,
    string Unit,
    decimal Price,
    string Currency,
    string MatchMethod,
    int MatchConfidence,
    string MatchState,
    string SourceLabel,
    DateTimeOffset SourceTimestamp,
    bool UnitComparable);

internal sealed record ProductDetailDto(
    Guid CanonicalProductId,
    string Gtin,
    string Name,
    string Brand,
    string Category,
    string Unit,
    List<ProductListingDto> Listings,
    int ComparableListings,
    decimal? LowestComparablePrice,
    decimal? PriceDifference,
    string? CheapestRetailerName);
