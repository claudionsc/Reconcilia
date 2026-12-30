using System;
using Core.Domain.Entities;
using Core.Domain.Interfaces;

namespace Core.Domain.Services;

public class ReconciliationMatcherService : IReconciliationMatcherService
{
    public IReadOnlyCollection<ReconciliationItem> Match(
        IEnumerable<string> internalRecords,
        IEnumerable<string> externalRecords
    )
    {
        throw new NotImplementedException();
    }
}
