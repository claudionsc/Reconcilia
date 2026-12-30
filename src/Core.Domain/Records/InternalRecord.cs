using Core.Domain.ValueObjects;

namespace Core.Domain.Records;

public readonly record struct InternalRecord(
    TransactionIdentifier Id,
    Money Amount,
    int LineNumber) : IRecordWithIdentifier;