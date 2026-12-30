using Core.Domain.ValueObjects;

namespace Core.Domain.Records;

public interface IRecordWithIdentifier
{
    TransactionIdentifier Id { get; }
}