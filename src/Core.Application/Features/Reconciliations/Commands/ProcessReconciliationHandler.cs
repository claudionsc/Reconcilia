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
        var internalRecords = Read(input.InternalFile).Select((r, i) =>
            new InternalRecord(TransactionIdentifier.Create(r.Id), Money.From(r.Amount), i + 1)).ToList();
        var externalRecords = Read(input.ExternalFile).Select((r, i) =>
            new ExternalRecord(TransactionIdentifier.Create(r.Id), Money.From(r.Amount), i + 1)).ToList();
        var items = matcher.Match(internalRecords, externalRecords);
        reconciliation.SetImportBatches(
            Batch(input.InternalFile, ImportBatchType.Internal, internalRecords.Count),
            Batch(input.ExternalFile, ImportBatchType.External, externalRecords.Count));
        foreach (var item in items)
            reconciliation.AddOrMergeItem(item);
        reconciliation.StartProcessing();
        reconciliation.Complete();
        repository.Update(reconciliation);
        await unitOfWork.SaveChangesAsync(cancellationToken);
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
        public decimal Amount { get; set; }
    }
}
