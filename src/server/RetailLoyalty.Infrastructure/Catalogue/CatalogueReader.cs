using Microsoft.EntityFrameworkCore;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Catalogue;
using RetailLoyalty.Domain.Catalogue;
using RetailLoyalty.Infrastructure.Persistence;

namespace RetailLoyalty.Infrastructure.Catalogue;

/// <summary>
/// Reads the stored catalogue. Search, review state and sort run in the database.
/// The comparison shows every simulated retailer's listing for one canonical
/// product, so the demo can show what the GTIN match is for.
/// </summary>
internal sealed class CatalogueReader(RetailLoyaltyDbContext db) : ICatalogueReader
{
    public async Task<RetailerCatalogueView> ReadAsync(
        Guid retailerId,
        CatalogueFilter filter,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);

        var summaryRows = await db.RetailerListings
            .AsNoTracking()
            .Where(listing => listing.RetailerId == retailerId)
            .Select(listing => new { listing.CanonicalProductId, listing.MatchState })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var summary = new CatalogueSummaryView(
            Listings: summaryRows.Count,
            CanonicalProducts: summaryRows.Select(row => row.CanonicalProductId).Distinct().Count(),
            NeedsReview: summaryRows.Count(row => row.MatchState == MatchState.NeedsReview));

        var query = from listing in db.RetailerListings.AsNoTracking()
                    join product in db.CanonicalProducts.AsNoTracking()
                        on listing.CanonicalProductId equals product.Id
                    where listing.RetailerId == retailerId
                    select new { Listing = listing, Product = product };

        if (filter.Search is { } search)
        {
            var pattern = $"%{EscapeLike(search)}%";

            query = query.Where(row =>
                EF.Functions.ILike(row.Listing.Name, pattern, "\\")
                || EF.Functions.ILike(row.Listing.Brand, pattern, "\\")
                || EF.Functions.ILike(row.Product.Name, pattern, "\\")
                || EF.Functions.ILike(row.Listing.Gtin, pattern, "\\"));
        }

        if (filter.MatchState is { } matchState)
        {
            query = query.Where(row => row.Listing.MatchState == matchState);
        }

        query = filter.Sort switch
        {
            CatalogueSort.Price => query
                .OrderBy(row => row.Listing.Price)
                .ThenBy(row => row.Listing.Name),
            CatalogueSort.Confidence => query
                .OrderBy(row => row.Listing.MatchConfidence)
                .ThenBy(row => row.Listing.Name),
            _ => query
                .OrderBy(row => row.Product.Name)
                .ThenBy(row => row.Listing.Name),
        };

        var listings = await query
            .Select(row => new CatalogueListingView(
                row.Listing.Gtin,
                row.Listing.Name,
                row.Listing.Brand,
                row.Listing.Category,
                row.Listing.Unit,
                row.Listing.Price,
                row.Listing.Currency,
                row.Listing.MatchMethod,
                row.Listing.MatchConfidence,
                row.Listing.MatchState,
                row.Product.Id,
                row.Product.Name,
                row.Listing.SourceLabel,
                row.Listing.SourceTimestamp))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return new RetailerCatalogueView(listings, summary);
    }

    public async Task<ProductDetailView?> ReadProductAsync(
        Guid retailerId,
        Guid canonicalProductId,
        CancellationToken cancellationToken)
    {
        var product = await db.CanonicalProducts
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == canonicalProductId, cancellationToken)
            .ConfigureAwait(false);

        if (product is null)
        {
            return null;
        }

        var rows = await (from listing in db.RetailerListings.AsNoTracking()
                          join retailer in db.Retailers.AsNoTracking()
                              on listing.RetailerId equals retailer.Id
                          where listing.CanonicalProductId == canonicalProductId
                          select new { Listing = listing, RetailerName = retailer.Name })
            .OrderBy(row => row.Listing.Price)
            .ThenBy(row => row.RetailerName)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        // Tenant rule: a product the caller's retailer does not list is not revealed.
        if (!rows.Any(row => row.Listing.RetailerId == retailerId))
        {
            return null;
        }

        var listings = rows
            .Select(row => new ProductListingView(
                row.Listing.RetailerId,
                row.RetailerName,
                IsOwnRetailer: row.Listing.RetailerId == retailerId,
                row.Listing.Name,
                row.Listing.Unit,
                row.Listing.Price,
                row.Listing.Currency,
                row.Listing.MatchMethod,
                row.Listing.MatchConfidence,
                row.Listing.MatchState,
                row.Listing.SourceLabel,
                row.Listing.SourceTimestamp,
                UnitComparable: string.Equals(
                    row.Listing.Unit.Trim(),
                    product.Unit.Trim(),
                    StringComparison.OrdinalIgnoreCase)))
            .ToList();

        // Only listings with the same unit are compared, so a multi-pack is never
        // set against a single item (spec 9.4, ADR-007).
        var comparable = listings.Where(listing => listing.UnitComparable).ToList();
        decimal? lowest = comparable.Count == 0 ? null : comparable.Min(listing => listing.Price);
        decimal? highest = comparable.Count == 0 ? null : comparable.Max(listing => listing.Price);
        var cheapest = comparable.OrderBy(listing => listing.Price).FirstOrDefault();

        return new ProductDetailView(
            product.Id,
            product.Gtin,
            product.Name,
            product.Brand,
            product.Category,
            product.Unit,
            listings,
            comparable.Count,
            lowest,
            lowest is null || highest is null ? null : highest - lowest,
            cheapest?.RetailerName);
    }

    /// <summary>Stops a search for % or _ from matching everything.</summary>
    private static string EscapeLike(string value) =>
        value.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal);
}
