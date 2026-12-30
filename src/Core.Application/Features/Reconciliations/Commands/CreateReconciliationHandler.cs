using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using MediatR;
using Core.Application.Common.Interfaces;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Domain.Interfaces;
using Core.Domain.Records;
using Core.Domain.Services;
using Core.Domain.ValueObjects;

namespace Core.Application.Features.Reconciliations.Commands;

public class CreateReconciliationHandler : IRequestHandler<CreateReconciliationCommand, Guid>
{
    private readonly IReconciliationMatcherService _matcher;
    private readonly IReconciliationRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateReconciliationHandler(
        IReconciliationMatcherService matcher,
        IReconciliationRepository repository,
        IUnitOfWork unitOfWork)
    {
        _matcher = matcher;
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(
        CreateReconciliationCommand command,
        CancellationToken cancellationToken)
    {
        // 1. Parse CSV files para records de domínio
        var internalRecords = ParseCsv<InternalRecordDto>(
            command.InternalFileContent,
            command.InternalFileName);
        
        var externalRecords = ParseCsv<ExternalRecordDto>(
            command.ExternalFileContent,
            command.ExternalFileName);

        // 2. Converter para records de domínio
        var internalDomainRecords = internalRecords
            .Select((dto, i) => new InternalRecord(
                TransactionIdentifier.Create(dto.Id),
                Money.From(dto.Amount),
                i + 1))
            .ToList();

        var externalDomainRecords = externalRecords
            .Select((dto, i) => new ExternalRecord(
                TransactionIdentifier.Create(dto.Id),
                Money.From(dto.Amount),
                i + 1))
            .ToList();

        // 3. Executar matching via Domain Service
        var reconciliationItems = _matcher.Match(internalDomainRecords, externalDomainRecords);

        // 4. Criar ImportBatches para auditoria
        var internalHash = FileHash.FromBytes(ComputeSha256(command.InternalFileContent));
        var externalHash = FileHash.FromBytes(ComputeSha256(command.ExternalFileContent));

        var internalBatch = new ImportBatch(
            Guid.NewGuid(),
            command.InternalFileName,
            internalHash,
            ImportBatchType.Internal,
            internalDomainRecords.Count);

        var externalBatch = new ImportBatch(
            Guid.NewGuid(),
            command.ExternalFileName,
            externalHash,
            ImportBatchType.External,
            externalDomainRecords.Count);

        // 5. Criar Aggregate Root Reconciliation
        var reconciliation = new Reconciliation(Guid.NewGuid());
        reconciliation.SetImportBatches(internalBatch, externalBatch);

        // 6. Adicionar itens (define ReconciliationId automaticamente)
        foreach (var item in reconciliationItems)
        {
            reconciliation.AddItem(item);
        }

        // 7. Processar e completar
        reconciliation.StartProcessing();
        reconciliation.Complete();

        // 8. Persistir
        await _repository.AddAsync(reconciliation, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return reconciliation.Id;
    }

    private static List<T> ParseCsv<T>(byte[] content, string fileName)
        where T : class
    {
        using var stream = new MemoryStream(content);
        using var reader = new StreamReader(stream, Encoding.UTF8);
        using var csv = new CsvReader(reader, new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            MissingFieldFound = null,
            BadDataFound = null
        });

        var records = csv.GetRecords<T>().ToList();
        
        if (records.Count == 0)
            throw new InvalidOperationException($"Arquivo {fileName} não contém dados válidos.");

        return records;
    }

    private static byte[] ComputeSha256(byte[] data)
    {
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        return sha256.ComputeHash(data);
    }

    // DTOs para parsing CSV
    private sealed class InternalRecordDto
    {
        public string Id { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    private sealed class ExternalRecordDto
    {
        public string Id { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}