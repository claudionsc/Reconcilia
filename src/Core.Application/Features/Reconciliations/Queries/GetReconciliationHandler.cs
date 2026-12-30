using MediatR;
using Core.Application.Common.Interfaces;
using Core.Application.Features.Reconciliations.Queries;
using Core.Domain.Entities;

namespace Core.Application.Features.Reconciliations.Queries;

public class GetReconciliationHandler : IRequestHandler<GetReconciliationQuery, ReconciliationDto?>
{
    private readonly IReconciliationRepository _repository;

    public GetReconciliationHandler(IReconciliationRepository repository)
    {
        _repository = repository;
    }

    public async Task<ReconciliationDto?> Handle(
        GetReconciliationQuery request,
        CancellationToken cancellationToken)
    {
        var reconciliation = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (reconciliation is null)
            return null;

        return MapToDto(reconciliation);
    }

    private static ReconciliationDto MapToDto(Reconciliation reconciliation)
    {
        return new ReconciliationDto(
            reconciliation.Id,
            reconciliation.CreatedAt,
            reconciliation.Status,
            reconciliation.InternalBatch is not null ? MapBatch(reconciliation.InternalBatch) : null,
            reconciliation.ExternalBatch is not null ? MapBatch(reconciliation.ExternalBatch) : null,
            reconciliation.Items.Select(MapItem).ToList());
    }

    private static ImportBatchDto MapBatch(ImportBatch batch)
    {
        return new ImportBatchDto(
            batch.Id,
            batch.FileName,
            batch.FileHash.Value,
            batch.Type,
            batch.TotalRecords,
            batch.ImportedAt);
    }

    private static ReconciliationItemDto MapItem(KeyValuePair<Core.Domain.ValueObjects.TransactionIdentifier, ReconciliationItem> kvp)
    {
        var item = kvp.Value;
        return new ReconciliationItemDto(
            item.Id,
            item.TransactionIdentifier.Value,
            item.InternalAmount,
            item.ExternalAmount,
            item.Status);
    }
}