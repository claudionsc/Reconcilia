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
        ReconciliationItemStatus status,
        Guid reconciliationId = default)
    {
        Id = id;
        TransactionIdentifier = transactionIdentifier;
        InternalAmount = internalAmount;
        ExternalAmount = externalAmount;
        Status = status;
        ReconciliationId = reconciliationId;
    }

    public static ReconciliationItem CreateMatched(TransactionIdentifier identifier, decimal amount)
    {
        return new ReconciliationItem(
            Guid.NewGuid(),
            identifier,
            amount,
            amount,
            ReconciliationItemStatus.Matched);
    }

    public static ReconciliationItem CreateDivergent(
        TransactionIdentifier identifier,
        decimal internalAmount,
        decimal externalAmount)
    {
        if (internalAmount == externalAmount)
            throw new ArgumentException("Os valores devem ser diferentes.");

        return new ReconciliationItem(
            Guid.NewGuid(),
            identifier,
            internalAmount,
            externalAmount,
            ReconciliationItemStatus.Divergent);
    }

    public static ReconciliationItem CreateMissingInternal(TransactionIdentifier identifier, decimal externalAmount)
    {
        if (externalAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(externalAmount), "Valor externo não pode ser negativo.");

        return new ReconciliationItem(
            Guid.NewGuid(),
            identifier,
            null,
            externalAmount,
            ReconciliationItemStatus.MissingInternal);
    }

    public static ReconciliationItem CreateMissingExternal(TransactionIdentifier identifier, decimal internalAmount)
    {
        if (internalAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(internalAmount), "Valor interno não pode ser negativo.");

        return new ReconciliationItem(
            Guid.NewGuid(),
            identifier,
            internalAmount,
            null,
            ReconciliationItemStatus.MissingExternal);
    }

    public static ReconciliationItem CreateDuplicate(TransactionIdentifier identifier, decimal? internalAmount, decimal? externalAmount)
    {
        return new ReconciliationItem(
            Guid.NewGuid(),
            identifier,
            internalAmount,
            externalAmount,
            ReconciliationItemStatus.Duplicate);
    }

    public static ReconciliationItem CreateInvalid(TransactionIdentifier identifier, string? reason = null)
    {
        return new ReconciliationItem(
            Guid.NewGuid(),
            identifier,
            null,
            null,
            ReconciliationItemStatus.Invalid);
    }

    public Guid Id { get; private set; }

    public TransactionIdentifier TransactionIdentifier { get; private set; }

    public decimal? InternalAmount { get; private set; }

    public decimal? ExternalAmount { get; private set; }

    public ReconciliationItemStatus Status { get; private set; }

    public Guid ReconciliationId { get; private set; }

    internal void SetReconciliationId(Guid reconciliationId)
    {
        ReconciliationId = reconciliationId;
    }
}