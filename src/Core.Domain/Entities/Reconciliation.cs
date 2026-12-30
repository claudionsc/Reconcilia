using Core.Domain.Enums;
using Core.Domain.ValueObjects;

namespace Core.Domain.Entities;

public class Reconciliation
{
    private readonly List<ReconciliationItem> _items = [];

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

    public IReadOnlyDictionary<TransactionIdentifier, ReconciliationItem> Items => _items.ToDictionary(item => item.TransactionIdentifier);

    public void SetImportBatches(ImportBatch internalBatch, ImportBatch externalBatch)
    {
        if (Status != ReconciliationStatus.Pending)
            throw new InvalidOperationException(
                "Lotes de importação só podem ser atribuídos a reconciliações pendentes."
            );

        if (InternalBatch is not null || ExternalBatch is not null)
            throw new InvalidOperationException("Lotes de importação já foram atribuídos.");

        if (internalBatch is null)
            throw new ArgumentNullException(nameof(internalBatch), "Lote interno é obrigatório.");

        if (externalBatch is null)
            throw new ArgumentNullException(nameof(externalBatch), "Lote externo é obrigatório.");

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
        if (_items.Any(existing => existing.TransactionIdentifier == item.TransactionIdentifier))
            throw new ArgumentException(
                $"Transação '{item.TransactionIdentifier.Value}' já existe nesta reconciliação."
            );

        _items.Add(item);
        item.SetReconciliationId(Id);
    }

    // O agregado mantém um resultado por identificador. Resultados repetidos

    // são consolidados para preservar os totais de cada lado.

    public void AddOrMergeItem(ReconciliationItem item)

    {

        if (Status != ReconciliationStatus.Pending)

            throw new InvalidOperationException("A reconciliação deve estar pendente.");



        var existing = _items.Find(candidate => candidate.TransactionIdentifier == item.TransactionIdentifier);
        if (existing is null)

        {

            AddItem(item);

            return;

        }



        var merged = ReconciliationItem.CreateDuplicate(

            item.TransactionIdentifier,

            SumAmounts(existing.InternalAmount, item.InternalAmount),

            SumAmounts(existing.ExternalAmount, item.ExternalAmount));

        merged.SetReconciliationId(Id);

        _items[_items.IndexOf(existing)] = merged;

    }



    private static decimal? SumAmounts(decimal? left, decimal? right) =>

        left.HasValue || right.HasValue ? (left ?? 0m) + (right ?? 0m) : null;



    public void StartProcessing()
    {
        if (Status != ReconciliationStatus.Pending)
            throw new InvalidOperationException("Apenas reconciliações pendentes podem iniciar processamento.");

        if (InternalBatch is null || ExternalBatch is null)
            throw new InvalidOperationException("Ambos os lotes de importação são obrigatórios para iniciar processamento.");

        Status = ReconciliationStatus.Processing;
    }

    public void Complete()
    {
        if (Status != ReconciliationStatus.Processing)
            throw new InvalidOperationException("Apenas reconciliações em processamento podem ser concluídas.");

        Status = ReconciliationStatus.Completed;
    }

    public void Fail(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Motivo da falha é obrigatório.", nameof(reason));

        if (Status == ReconciliationStatus.Completed)
            throw new InvalidOperationException("Reconciliação concluída não pode ser marcada como falha.");

        Status = ReconciliationStatus.Failed;
    }
}
