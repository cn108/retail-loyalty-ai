using Microsoft.EntityFrameworkCore;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Catalogue;
using RetailLoyalty.Domain.Catalogue;
using RetailLoyalty.Infrastructure.Persistence;

namespace RetailLoyalty.Infrastructure.Catalogue;

internal sealed class CatalogueReader(RetailLoyaltyDbContext db) : ICatalogueReader
{
    public async Task<RetailerCatalogueView> ReadAsync(Guid retailerId, CancellationToken cancellationToken)
    {
        var listings = await (from listing in db.RetailerListings.AsNoTracking()
                              join product in db.CanonicalProducts.AsNoTracking()
                                  on listing.CanonicalProductId equals product.Id
                              where listing.RetailerId == retailerId
                              orderby listing.Name, listing.Gtin
                              select new CatalogueListingView(
                                  listing.Gtin,
                                  listing.Name,
                                  listing.Brand,
                                  listing.Category,
                                  listing.Unit,
                                  listing.Price,
                                  listing.Currency,
                                  listing.MatchMethod,
                                  listing.MatchConfidence,
                                  listing.MatchState,
                                  product.Id,
                                  product.Name,
                                  listing.SourceTimestamp))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var summary = new CatalogueSummaryView(
            Listings: listings.Count,
            CanonicalProducts: listings.Select(listing => listing.CanonicalProductId).Distinct().Count(),
            NeedsReview: listings.Count(listing => listing.MatchState == MatchState.NeedsReview));

        return new RetailerCatalogueView(listings, summary);
    }
}
