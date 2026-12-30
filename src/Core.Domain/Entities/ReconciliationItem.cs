using Core.Domain.Enums;
using Core.Domain.ValueObjects;

namespace Core.Domain.Entities;

public class ReconciliationItem
{
    protected ReconciliationItem() { }

    public ReconciliationItem(
        Guid id,
        TransactionIdentifier transactionIdentifier,
        decimal? internalAmount,
        decimal? externalAmount,
        ReconciliationItemStatus status
    )
    {
        Id = id;
        TransactionIdentifier = transactionIdentifier;
        InternalAmount = internalAmount;
        ExternalAmount = externalAmount;
        Status = status;
    }

    public static ReconciliationItem CreateMatched(TransactionIdentifier identifier, decimal amount)
    {
        return new ReconciliationItem(
            Guid.NewGuid(),
            identifier,
            amount,
            amount,
            ReconciliationItemStatus.Matched
        );
    }

    public static ReconciliationItem CreateDivergent(
        TransactionIdentifier identifier,
        decimal internalAmount,
        decimal externalAmount
    )
    {
        if (internalAmount == externalAmount)
            throw new ArgumentException("Os valores devem ser diferentes.");

        return new ReconciliationItem(
            Guid.NewGuid(),
            identifier,
            internalAmount,
            externalAmount,
            ReconciliationItemStatus.Divergent
        );
    }

    public Guid Id { get; private set; }

    public TransactionIdentifier TransactionIdentifier { get; private set; }

    public decimal? InternalAmount { get; private set; }

    public decimal? ExternalAmount { get; private set; }

    public ReconciliationItemStatus Status { get; private set; }
}
