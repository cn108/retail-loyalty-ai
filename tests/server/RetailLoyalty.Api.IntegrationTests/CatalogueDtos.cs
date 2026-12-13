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
    DateTimeOffset SourceTimestamp);

internal sealed record CatalogueSummaryDto(int Listings, int CanonicalProducts, int NeedsReview);

internal sealed record CatalogueDto(
    List<CatalogueListingDto> Listings,
    CatalogueSummaryDto Summary);
