using Core.Domain.ValueObjects;

namespace Core.Domain.Records;

public readonly record struct ExternalRecord(
    TransactionIdentifier Id,
    Money Amount,
    int LineNumber) : IRecordWithIdentifier;