using Core.Application.Common.Interfaces;
using Core.Domain.Entities;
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

    public async Task<IReadOnlyList<Reconciliation>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await Aggregate.AsNoTracking().ToListAsync(cancellationToken);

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
