using Core.Application.Common.Interfaces;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Core.Infra.Persistence.Repositories;

public sealed class ReconciliationRepository(ReconciliaDbContext context) : IReconciliationRepository
{
    private IQueryable<Reconciliation> Aggregate => context.Reconciliations
        .Include(x => x.InternalBatch)
        .Include(x => x.ExternalBatch)
        .Include("_items");

    public Task<Reconciliation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Aggregate.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<(IReadOnlyList<Reconciliation> Items, int TotalCount)> GetPageAsync(
        int page, int pageSize, ReconciliationStatus? status, CancellationToken cancellationToken = default)
    {
        var query = context.Reconciliations.AsNoTracking();
        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        var count = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
            .Skip(checked((page - 1) * pageSize)).Take(pageSize)
            .Include(x => x.InternalBatch).Include(x => x.ExternalBatch).Include("_items")
            .AsSplitQuery().ToListAsync(cancellationToken);
        return (items, count);
    }

    public async Task AddAsync(Reconciliation reconciliation, CancellationToken cancellationToken = default)
    {
        await context.Reconciliations.AddAsync(reconciliation, cancellationToken);
    }

    public void Update(Reconciliation reconciliation)
    {
        // The processing handler loads the aggregate in this unit of work.
        if (context.Entry(reconciliation).State == EntityState.Detached)
            throw new InvalidOperationException("Load the aggregate in the current unit of work before updating.");
        context.ChangeTracker.DetectChanges();
    }
}
