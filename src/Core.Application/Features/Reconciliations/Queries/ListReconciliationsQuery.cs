using MediatR;

namespace Core.Application.Features.Reconciliations.Queries;

public record ListReconciliationsQuery(
    int Page = 1,
    int PageSize = 20,
    Core.Domain.Enums.ReconciliationStatus? Status = null) : IRequest<PagedResult<ReconciliationSummaryDto>>;

public record ReconciliationSummaryDto(
    Guid Id,
    DateTime CreatedAt,
    Core.Domain.Enums.ReconciliationStatus Status,
    string? InternalFileName,
    string? ExternalFileName,
    int TotalItems);

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize)
{
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
};