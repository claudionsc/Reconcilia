using MediatR;
using Core.Application.Common.Interfaces;
using Core.Application.Features.Reconciliations.Queries;
using Core.Domain.Entities;

namespace Core.Application.Features.Reconciliations.Queries;

public class GetReconciliationResultHandler : IRequestHandler<GetReconciliationResultQuery, ReconciliationResultDto?>
{
    private readonly IReconciliationRepository _repository;

    public GetReconciliationResultHandler(IReconciliationRepository repository)
    {
        _repository = repository;
    }

    public async Task<ReconciliationResultDto?> Handle(
        GetReconciliationResultQuery request,
        CancellationToken cancellationToken)
    {
        var reconciliation = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (reconciliation is null)
            return null;

        var items = reconciliation.Items.Select(kvp => kvp.Value).ToList();

        return new ReconciliationResultDto(
            reconciliation.Id,
            reconciliation.CreatedAt,
            reconciliation.Status,
            items.Count(i => i.Status == Core.Domain.Enums.ReconciliationItemStatus.Matched),
            items.Count(i => i.Status == Core.Domain.Enums.ReconciliationItemStatus.Divergent),
            items.Count(i => i.Status == Core.Domain.Enums.ReconciliationItemStatus.MissingInternal),
            items.Count(i => i.Status == Core.Domain.Enums.ReconciliationItemStatus.MissingExternal),
            items.Count(i => i.Status == Core.Domain.Enums.ReconciliationItemStatus.Duplicate),
            items.Count(i => i.Status == Core.Domain.Enums.ReconciliationItemStatus.Invalid),
            items.Where(i => i.InternalAmount.HasValue).Sum(i => i.InternalAmount!.Value),
            items.Where(i => i.ExternalAmount.HasValue).Sum(i => i.ExternalAmount!.Value),
            items.Select(MapToSummary).ToList());
    }

    private static ReconciliationItemSummaryDto MapToSummary(ReconciliationItem item)
    {
        return new ReconciliationItemSummaryDto(
            item.TransactionIdentifier.Value,
            item.InternalAmount,
            item.ExternalAmount,
            item.Status);
    }
}