using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Domain.ValueObjects;

namespace Core.Application.Tests.Entities;

public class ReconciliationMergeTests
{
    [Fact]
    public void RepeatedItems_AreConsolidatedWithoutLosingAmounts()
    {
        var id = TransactionIdentifier.Create("A");
        var reconciliation = new Reconciliation(Guid.NewGuid());
        reconciliation.AddOrMergeItem(ReconciliationItem.CreateMatched(id, 10m));
        reconciliation.AddOrMergeItem(ReconciliationItem.CreateDuplicate(id, 5m, null));
        var item = Assert.Single(reconciliation.Items).Value;
        Assert.Equal(ReconciliationItemStatus.Duplicate, item.Status);
        Assert.Equal(15m, item.InternalAmount);
        Assert.Equal(10m, item.ExternalAmount);
        Assert.Equal(reconciliation.Id, item.ReconciliationId);
    }
}
