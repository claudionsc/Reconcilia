using MediatR;

namespace Core.Application.Features.Reconciliations.Queries;

public record GetReconciliationResultQuery(Guid Id) : IRequest<ReconciliationResultDto?>;

public record ReconciliationResultDto(
    Guid ReconciliationId,
    DateTime CreatedAt,
    Core.Domain.Enums.ReconciliationStatus Status,
    int TotalMatched,
    int TotalDivergent,
    int TotalMissingInternal,
    int TotalMissingExternal,
    int TotalDuplicates,
    int TotalInvalid,
    decimal TotalInternalAmount,
    decimal TotalExternalAmount,
    IReadOnlyList<ReconciliationItemSummaryDto> Items);

public record ReconciliationItemSummaryDto(
    string TransactionIdentifier,
    decimal? InternalAmount,
    decimal? ExternalAmount,
    Core.Domain.Enums.ReconciliationItemStatus Status);