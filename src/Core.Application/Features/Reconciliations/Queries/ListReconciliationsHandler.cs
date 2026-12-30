using FluentValidation;
using Core.Application.Common.Interfaces;
using Core.Domain.Entities;

namespace Core.Application.Features.Reconciliations.Queries;

public class ListReconciliationsHandler
{
    private readonly IReconciliationRepository _repository;

    private readonly IValidator<ListReconciliationsQuery> _validator;

    public ListReconciliationsHandler(IReconciliationRepository repository, IValidator<ListReconciliationsQuery> validator)
    {
        _repository = repository;
        _validator = validator;
    }

    public async Task<PagedResult<ReconciliationSummaryDto>> Handle(
        ListReconciliationsQuery request,
        CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        var all = await _repository.GetAllAsync(cancellationToken);

        var filtered = all.Where(r => 
            request.Status is null || r.Status == request.Status)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();

        var totalCount = filtered.Count;
        var items = filtered
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(MapToSummary)
            .ToList();

        return new PagedResult<ReconciliationSummaryDto>(
            items,
            totalCount,
            request.Page,
            request.PageSize);
    }

    private static ReconciliationSummaryDto MapToSummary(Reconciliation r)
    {
        return new ReconciliationSummaryDto(
            r.Id,
            r.CreatedAt,
            r.Status,
            r.InternalBatch?.FileName,
            r.ExternalBatch?.FileName,
            r.Items.Count);
    }
}