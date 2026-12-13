using RetailLoyalty.Application.Common;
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
    string SourceLabel,
    DateTimeOffset SourceTimestamp);

/// <summary>Counts shown above the catalogue. They describe the whole catalogue, not a filter.</summary>
public sealed record CatalogueSummaryView(int Listings, int CanonicalProducts, int NeedsReview);

/// <summary>The retailer's catalogue, after the optional filter is applied.</summary>
public sealed record RetailerCatalogueView(
    IReadOnlyList<CatalogueListingView> Listings,
    CatalogueSummaryView Summary);

/// <summary>Order in which the catalogue list is returned.</summary>
public enum CatalogueSort
{
    Name,
    Price,
    Confidence,
}

/// <summary>
/// What the caller asked to see. An empty search and a null match state mean
/// "everything". Sorting happens in the database, so a large catalogue does not
/// have to be sent before it is ordered.
/// </summary>
public sealed record CatalogueFilter(string? Search, MatchState? MatchState, CatalogueSort Sort)
{
    public const int MaxSearchLength = 100;

    /// <summary>Reads and checks the raw query values from the URL.</summary>
    public static CatalogueFilter Create(string? search, string? matchState, string? sort)
    {
        var trimmed = (search ?? string.Empty).Trim();

        if (trimmed.Length > MaxSearchLength)
        {
            throw new ValidationFailedException(
                $"The search text must be {MaxSearchLength} characters or fewer.");
        }

        MatchState? state = null;
        if (!string.IsNullOrWhiteSpace(matchState) && !matchState.Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            state = Enum.TryParse<MatchState>(matchState, ignoreCase: true, out var parsedState)
                ? parsedState
                : throw new ValidationFailedException("matchState must be Matched or NeedsReview.");
        }

        var order = CatalogueSort.Name;
        if (!string.IsNullOrWhiteSpace(sort)
            && !Enum.TryParse(sort, ignoreCase: true, out order))
        {
            throw new ValidationFailedException("sort must be name, price or confidence.");
        }

        return new CatalogueFilter(trimmed.Length == 0 ? null : trimmed, state, order);
    }
}

/// <summary>One retailer's price for a canonical product, used for the comparison.</summary>
public sealed record ProductListingView(
    Guid RetailerId,
    string RetailerName,
    bool IsOwnRetailer,
    string Name,
    string Unit,
    decimal Price,
    string Currency,
    MatchMethod MatchMethod,
    int MatchConfidence,
    MatchState MatchState,
    string SourceLabel,
    DateTimeOffset SourceTimestamp,
    bool UnitComparable);

/// <summary>
/// A canonical product with every simulated retailer listing for it. The price
/// figures only use listings whose unit matches the canonical unit, so a multi-pack
/// is never compared with a single item.
/// </summary>
public sealed record ProductDetailView(
    Guid CanonicalProductId,
    string Gtin,
    string Name,
    string Brand,
    string Category,
    string Unit,
    IReadOnlyList<ProductListingView> Listings,
    int ComparableListings,
    decimal? LowestComparablePrice,
    decimal? PriceDifference,
    string? CheapestRetailerName);
