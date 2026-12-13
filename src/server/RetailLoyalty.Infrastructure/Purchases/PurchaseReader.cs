using Microsoft.EntityFrameworkCore;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Purchases;
using RetailLoyalty.Infrastructure.Persistence;

namespace RetailLoyalty.Infrastructure.Purchases;

/// <summary>
/// Reads one customer's purchases with date, retailer and text filters. Totals and
/// counts cover the whole filter; only the rows are paged.
/// </summary>
internal sealed class PurchaseReader(RetailLoyaltyDbContext db) : IPurchaseReader
{
    public async Task<PagedPurchasesView> ReadAsync(
        Guid customerId,
        PurchaseFilter filter,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);

        var query = from purchase in db.Purchases.AsNoTracking()
                    join retailer in db.Retailers.AsNoTracking()
                        on purchase.RetailerId equals retailer.Id
                    join store in db.Stores.AsNoTracking()
                        on purchase.StoreId equals (Guid?)store.Id into stores
                    from store in stores.DefaultIfEmpty()
                    where purchase.CustomerId == customerId
                    select new
                    {
                        Purchase = purchase,
                        RetailerName = retailer.Name,
                        StoreName = store == null ? null : store.Name,
                    };

        if (filter.From is { } from)
        {
            query = query.Where(row => row.Purchase.OccurredAt >= from);
        }

        if (filter.To is { } to)
        {
            query = query.Where(row => row.Purchase.OccurredAt <= to);
        }

        if (filter.RetailerId is { } retailerId)
        {
            query = query.Where(row => row.Purchase.RetailerId == retailerId);
        }

        if (filter.Search is { } search)
        {
            var pattern = $"%{EscapeLike(search)}%";
            query = query.Where(row => row.Purchase.Items.Any(item =>
                EF.Functions.ILike(item.RawDescription, pattern, "\\")));
        }

        var totalCount = await query.CountAsync(cancellationToken).ConfigureAwait(false);
        var totalSpend = totalCount == 0
            ? 0m
            : await query.SumAsync(row => row.Purchase.Total, cancellationToken).ConfigureAwait(false);

        var page = await query
            .OrderByDescending(row => row.Purchase.OccurredAt)
            .ThenBy(row => row.Purchase.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var ids = page.Select(row => row.Purchase.Id).ToArray();

        var itemRows = await (from item in db.PurchaseItems.AsNoTracking()
                              join product in db.CanonicalProducts.AsNoTracking()
                                  on item.CanonicalProductId equals (Guid?)product.Id into products
                              from product in products.DefaultIfEmpty()
                              where ids.Contains(item.PurchaseId)
                              orderby item.RawDescription
                              select new
                              {
                                  item.PurchaseId,
                                  item.RawDescription,
                                  item.Gtin,
                                  item.CanonicalProductId,
                                  CanonicalName = product == null ? null : product.Name,
                                  item.Quantity,
                                  item.UnitPrice,
                                  item.LineTotal,
                              })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var itemsByPurchase = itemRows
            .GroupBy(row => row.PurchaseId)
            .ToDictionary(group => group.Key, group => group
                .Select(row => new PurchaseItemView(
                    row.RawDescription,
                    row.Gtin,
                    row.CanonicalProductId,
                    row.CanonicalName,
                    row.Quantity,
                    row.UnitPrice,
                    row.LineTotal,
                    Resolved: row.CanonicalProductId is not null))
                .ToArray());

        var purchases = page
            .Select(row => new PurchaseView(
                row.Purchase.Id,
                row.Purchase.RetailerId,
                row.RetailerName,
                row.StoreName,
                row.Purchase.OccurredAt,
                row.Purchase.Currency,
                row.Purchase.Total,
                row.Purchase.SourceLabel,
                row.Purchase.ImportedAt,
                itemsByPurchase.TryGetValue(row.Purchase.Id, out var items) ? items : []))
            .ToArray();

        return new PagedPurchasesView(purchases, filter.Page, filter.PageSize, totalCount, totalSpend);
    }

    /// <summary>Stops a search for % or _ from matching everything.</summary>
    private static string EscapeLike(string value) =>
        value.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal);
}
