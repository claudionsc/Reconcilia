using MediatR;
using Core.Domain.Entities;
using Core.Domain.ValueObjects;

namespace Core.Application.Features.Reconciliations.Commands;

public record CreateReconciliationCommand(
    string InternalFileName,
    byte[] InternalFileContent,
    string ExternalFileName,
    byte[] ExternalFileContent
) : IRequest<Guid>;