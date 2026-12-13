using Microsoft.EntityFrameworkCore;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Domain.Connectors;
using RetailLoyalty.Infrastructure.Persistence;

namespace RetailLoyalty.Infrastructure.Connectors;

internal sealed class RetailerConnectionStore(RetailLoyaltyDbContext db) : IRetailerConnectionStore
{
    public Task<RetailerConnection?> FindAsync(
        Guid retailerId,
        string connectorKey,
        CancellationToken cancellationToken) =>
        db.RetailerConnections.FirstOrDefaultAsync(
            connection => connection.RetailerId == retailerId
                && connection.ConnectorKey == connectorKey,
            cancellationToken);

    public async Task<IReadOnlyList<RetailerConnection>> ListAsync(
        Guid retailerId,
        CancellationToken cancellationToken) =>
        await db.RetailerConnections
            .AsNoTracking()
            .Where(connection => connection.RetailerId == retailerId)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

    public async Task<IReadOnlyList<ConnectorRun>> ListRunsAsync(
        Guid retailerId,
        string connectorKey,
        int take,
        CancellationToken cancellationToken) =>
        await db.ConnectorRuns
            .AsNoTracking()
            .Where(run => run.RetailerId == retailerId && run.ConnectorKey == connectorKey)
            .OrderByDescending(run => run.StartedAt)
            .Take(take)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

    public void Add(RetailerConnection connection) => db.RetailerConnections.Add(connection);

    public void AddRun(ConnectorRun run) => db.ConnectorRuns.Add(run);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        db.SaveChangesAsync(cancellationToken);
}
