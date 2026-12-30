using Core.Domain.Entities;

namespace Core.Application.Common.Interfaces;

public interface IReconciliationRepository
{
    Task<Reconciliation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Reconciliation>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Reconciliation reconciliation, CancellationToken cancellationToken = default);
    void Update(Reconciliation reconciliation);
}