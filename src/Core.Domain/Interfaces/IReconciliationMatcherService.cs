using System;
using Core.Domain.Entities;

namespace Core.Domain.Interfaces;

public interface IReconciliationMatcherService
{
public IReadOnlyCollection<ReconciliationItem> Match(
        IEnumerable<string> internalRecords,
        IEnumerable<string> externalRecords
    );
}
