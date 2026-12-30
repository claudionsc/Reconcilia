using Core.Domain.Enums;
using Core.Domain.ValueObjects;

namespace Core.Domain.Entities;

public class ImportBatch
{
    protected ImportBatch() { }

    public ImportBatch(
        Guid id,
        string fileName,
        FileHash fileHash,
        ImportBatchType type,
        int totalRecords
    )
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("Nome do arquivo é obrigatório.");

        if (totalRecords < 0)
            throw new ArgumentOutOfRangeException(nameof(totalRecords));

        Id = id;
        FileName = fileName;
        FileHash = fileHash;
        Type = type;
        TotalRecords = totalRecords;
        ImportedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public string FileName { get; private set; } = string.Empty;

    public FileHash FileHash { get; private set; }

    public ImportBatchType Type { get; private set; }

    public int TotalRecords { get; private set; }

    public DateTime ImportedAt { get; private set; }
}
