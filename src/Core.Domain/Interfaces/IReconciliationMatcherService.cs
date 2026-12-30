using Core.Domain.Entities;
using Core.Domain.Records;

namespace Core.Domain.Interfaces;

public interface IReconciliationMatcherService
{
    IReadOnlyList<ReconciliationItem> Match(
        IReadOnlyList<InternalRecord> internalRecords,
        IReadOnlyList<ExternalRecord> externalRecords);
}