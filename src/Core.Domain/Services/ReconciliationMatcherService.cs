using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Domain.Interfaces;
using Core.Domain.Records;
using Core.Domain.ValueObjects;

namespace Core.Domain.Services;

public sealed class ReconciliationMatcherService : IReconciliationMatcherService
{
    public IReadOnlyList<ReconciliationItem> Match(
        IReadOnlyList<InternalRecord> internalRecords,
        IReadOnlyList<ExternalRecord> externalRecords)
    {
        ArgumentNullException.ThrowIfNull(internalRecords);
        ArgumentNullException.ThrowIfNull(externalRecords);

        var internalMap = BuildLookup(internalRecords);
        var externalMap = BuildLookup(externalRecords);

        var allIds = internalMap.Keys
            .Union(externalMap.Keys)
            .ToList();

        var result = new List<ReconciliationItem>();

        foreach (var id in allIds)
        {
            var internals = internalMap.GetValueOrDefault(id, []);
            var externals = externalMap.GetValueOrDefault(id, []);

            ProcessRecords(id, internals, externals, result);
        }

        return result;
    }

    private static Dictionary<TransactionIdentifier, List<T>> BuildLookup<T>(IReadOnlyList<T> records)
        where T : IRecordWithIdentifier
    {
        return records
            .GroupBy(r => r.Id)
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    private static void ProcessRecords(
        TransactionIdentifier id,
        IReadOnlyList<InternalRecord> internals,
        IReadOnlyList<ExternalRecord> externals,
        List<ReconciliationItem> result)
    {
        var internalCount = internals.Count;
        var externalCount = externals.Count;

        switch ((internalCount, externalCount))
        {
            case (1, 1):
                AddSingleMatch(id, internals[0], externals[0], result);
                break;

            case (1, 0):
                result.Add(ReconciliationItem.CreateMissingExternal(id, internals[0].Amount));
                break;

            case (0, 1):
                result.Add(ReconciliationItem.CreateMissingInternal(id, externals[0].Amount));
                break;

            default:
                ProcessDuplicates(id, internals, externals, result);
                break;
        }
    }

    private static void AddSingleMatch(
        TransactionIdentifier id,
        InternalRecord internalRec,
        ExternalRecord externalRec,
        List<ReconciliationItem> result)
    {
        result.Add(internalRec.Amount == externalRec.Amount
            ? ReconciliationItem.CreateMatched(id, internalRec.Amount)
            : ReconciliationItem.CreateDivergent(id, internalRec.Amount, externalRec.Amount));
    }

    private static void ProcessDuplicates(
        TransactionIdentifier id,
        IReadOnlyList<InternalRecord> internals,
        IReadOnlyList<ExternalRecord> externals,
        List<ReconciliationItem> result)
    {
        var pairs = Math.Min(internals.Count, externals.Count);

        for (int i = 0; i < pairs; i++)
        {
            AddSingleMatch(id, internals[i], externals[i], result);
        }

        for (int i = pairs; i < internals.Count; i++)
        {
            result.Add(ReconciliationItem.CreateDuplicate(id, internals[i].Amount, null));
        }

        for (int i = pairs; i < externals.Count; i++)
        {
            result.Add(ReconciliationItem.CreateDuplicate(id, null, externals[i].Amount));
        }
    }
}