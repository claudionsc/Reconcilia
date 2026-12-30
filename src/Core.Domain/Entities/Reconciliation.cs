using Core.Domain.Enums;
using Core.Domain.ValueObjects;

namespace Core.Domain.Entities;

public class Reconciliation
{
    private readonly Dictionary<TransactionIdentifier, ReconciliationItem> _items =
        new Dictionary<TransactionIdentifier, ReconciliationItem>();

    public Reconciliation() { }

    public Reconciliation(Guid id)
    {
        Id = id;
        CreatedAt = DateTime.UtcNow;
        Status = ReconciliationStatus.Pending;
    }

    public Guid Id { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public ReconciliationStatus Status { get; private set; }

    public ImportBatch? InternalBatch { get; private set; }

    public ImportBatch? ExternalBatch { get; private set; }

    public IReadOnlyDictionary<TransactionIdentifier, ReconciliationItem> Items => _items;

    public void SetImportBatches(ImportBatch internalBatch, ImportBatch externalBatch)
    {
        if (Status != ReconciliationStatus.Pending)
            throw new InvalidOperationException(
                "Lotes de importação só podem ser atribuídos a reconciliações pendentes."
            );

        if (InternalBatch is not null || ExternalBatch is not null)
            throw new InvalidOperationException("Lotes de importação já foram atribuídos.");

        if (internalBatch.Type != ImportBatchType.Internal)
            throw new InvalidOperationException("O primeiro lote deve ser do tipo interno.");

        if (externalBatch.Type != ImportBatchType.External)
            throw new InvalidOperationException("O segundo lote deve ser do tipo externo.");

        InternalBatch = internalBatch;
        ExternalBatch = externalBatch;
    }

    public void AddItem(ReconciliationItem item)
    {
        if (Status != ReconciliationStatus.Pending)
            throw new InvalidOperationException(
                "Itens não podem ser adicionados a uma reconciliação não pendente."
            );
        if (!_items.TryAdd(item.TransactionIdentifier, item))
            throw new ArgumentException(
                $"Transação '{item.TransactionIdentifier.Value}' já existe nesta reconciliação."
            );

        // _items.TryAdd(item.TransactionIdentifier, item);
    }

    public void Complete()
    {
        if (InternalBatch is null || ExternalBatch is null)
            throw new InvalidOperationException("Ambos os lotes de importação são obrigatórios.");

        Status = ReconciliationStatus.Completed;
    }
}
