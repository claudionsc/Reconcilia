using Core.Application.Common.Interfaces;
using Core.Application.Features.Reconciliations.Commands;
using Core.Infra.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.Infra.Storage;

public sealed class ReconciliationFileStore(ReconciliaDbContext context) : IReconciliationFileStore
{
    public async Task SaveAsync(Guid reconciliationId, ReceivedFile internalFile, ReceivedFile externalFile,
        CancellationToken cancellationToken)
    {
        await context.Set<StoredReconciliationFiles>().AddAsync(new StoredReconciliationFiles
        {
            ReconciliationId = reconciliationId,
            InternalFileName = internalFile.FileName,
            InternalContent = internalFile.Content,
            ExternalFileName = externalFile.FileName,
            ExternalContent = externalFile.Content
        }, cancellationToken);
    }

    public async Task<(ReceivedFile InternalFile, ReceivedFile ExternalFile)?> GetAsync(Guid reconciliationId,
        CancellationToken cancellationToken)
    {
        var files = await context.Set<StoredReconciliationFiles>().AsNoTracking()
            .SingleOrDefaultAsync(x => x.ReconciliationId == reconciliationId, cancellationToken);
        return files is null ? null : (
            new ReceivedFile(files.InternalFileName, files.InternalContent),
            new ReceivedFile(files.ExternalFileName, files.ExternalContent));
    }
}
