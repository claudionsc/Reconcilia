using Core.Domain.Entities;
using Core.Domain.Enums;

namespace Core.Application.Common.Interfaces;

public interface IReconciliationRepository
{
    Task<Reconciliation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Reconciliation> Items, int TotalCount)> GetPageAsync(
        int page, int pageSize, ReconciliationStatus? status, CancellationToken cancellationToken = default);
    Task AddAsync(Reconciliation reconciliation, CancellationToken cancellationToken = default);
    void Update(Reconciliation reconciliation);
}