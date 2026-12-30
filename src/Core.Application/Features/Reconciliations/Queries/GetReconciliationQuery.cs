using MediatR;
using Core.Domain.Entities;

namespace Core.Application.Features.Reconciliations.Queries;

public record GetReconciliationQuery(Guid Id) : IRequest<ReconciliationDto?>;

public record ReconciliationDto(
    Guid Id,
    DateTime CreatedAt,
    Core.Domain.Enums.ReconciliationStatus Status,
    ImportBatchDto? InternalBatch,
    ImportBatchDto? ExternalBatch,
    IReadOnlyList<ReconciliationItemDto> Items);

public record ImportBatchDto(
    Guid Id,
    string FileName,
    string FileHash,
    Core.Domain.Enums.ImportBatchType Type,
    int TotalRecords,
    DateTime ImportedAt);

public record ReconciliationItemDto(
    Guid Id,
    string TransactionIdentifier,
    decimal? InternalAmount,
    decimal? ExternalAmount,
    Core.Domain.Enums.ReconciliationItemStatus Status);