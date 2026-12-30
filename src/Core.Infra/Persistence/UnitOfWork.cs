using Core.Application.Common.Interfaces;

namespace Core.Infra.Persistence;

public sealed class UnitOfWork(ReconciliaDbContext context) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
