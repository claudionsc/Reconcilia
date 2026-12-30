using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Core.Application.Common.Interfaces;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Domain.Interfaces;
using Core.Domain.Records;
using Core.Domain.ValueObjects;
using CsvHelper;
using CsvHelper.Configuration;
using FluentValidation;

namespace Core.Application.Features.Reconciliations.Commands;

public sealed class ProcessReconciliationHandler(
    IReconciliationRepository repository, IReconciliationFileStore files, IUnitOfWork unitOfWork,
    IReconciliationMatcherService matcher, IValidator<ProcessReconciliationCommand> validator)
{
    public async Task Handle(ProcessReconciliationCommand command, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken);
        var reconciliation = await repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Conciliação não encontrada.");
        if (reconciliation.Status != ReconciliationStatus.Pending)
            throw new InvalidOperationException("A conciliação deve estar pendente.");
        var input = await files.GetAsync(command.Id, cancellationToken)
            ?? throw new InvalidOperationException("Arquivos da conciliação não encontrados.");
        var internalRows = Read(input.InternalFile);
        var externalRows = Read(input.ExternalFile);
        var invalid = new List<ReconciliationItem>();
        var internalRecords = new List<InternalRecord>();
        var externalRecords = new List<ExternalRecord>();
        for (var i = 0; i < internalRows.Count; i++)
        {
            var row = internalRows[i];
            var id = TransactionIdentifier.Create(row.Id);
            if (TryAmount(row.Amount, out var amount))
                internalRecords.Add(new InternalRecord(id, amount, i + 1));
            else
                invalid.Add(ReconciliationItem.CreateInvalid(id));
        }
        for (var i = 0; i < externalRows.Count; i++)
        {
            var row = externalRows[i];
            var id = TransactionIdentifier.Create(row.Id);
            if (TryAmount(row.Amount, out var amount))
                externalRecords.Add(new ExternalRecord(id, amount, i + 1));
            else
                invalid.Add(ReconciliationItem.CreateInvalid(id));
        }
        var items = matcher.Match(internalRecords, externalRecords);
        reconciliation.SetImportBatches(
            Batch(input.InternalFile, ImportBatchType.Internal, internalRows.Count),
            Batch(input.ExternalFile, ImportBatchType.External, externalRows.Count));
        foreach (var item in items.Concat(invalid))
            reconciliation.AddOrMergeItem(item);
        reconciliation.StartProcessing();
        reconciliation.Complete();
        repository.Update(reconciliation);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static bool TryAmount(string value, out Money amount)
    {
        amount = Money.Zero;
        if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed) || parsed < 0)
            return false;
        amount = Money.From(parsed);
        return true;
    }

    private static ImportBatch Batch(ReceivedFile file, ImportBatchType type, int count) =>
        new(Guid.NewGuid(), file.FileName, FileHash.FromBytes(SHA256.HashData(file.Content)), type, count);

    private static List<CsvRow> Read(ReceivedFile file)
    {
        using var stream = new MemoryStream(file.Content);
        using var reader = new StreamReader(stream, Encoding.UTF8, true);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true
        });
        var rows = csv.GetRecords<CsvRow>().ToList();
        if (rows.Count == 0)
            throw new InvalidOperationException($"Arquivo {file.FileName} não contém registros.");
        return rows;
    }

    public sealed class CsvRow
    {
        public string Id { get; set; } = string.Empty;
        public string Amount { get; set; } = string.Empty;
    }
}
