using Core.Application.Features.Reconciliations.Commands;

namespace Core.Application.Common.Interfaces;

// A implementação deve participar da mesma unidade de trabalho do repositório.
public interface IReconciliationFileStore
{
    Task SaveAsync(Guid reconciliationId, ReceivedFile internalFile, ReceivedFile externalFile,
        CancellationToken cancellationToken);
    Task<(ReceivedFile InternalFile, ReceivedFile ExternalFile)?> GetAsync(Guid reconciliationId,
        CancellationToken cancellationToken);
}
