namespace Core.Domain.ValueObjects;

public readonly record struct TransactionIdentifier
{
    public string Value { get; }

    private TransactionIdentifier(string value) => Value = value;

    public static TransactionIdentifier Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Identificador da transação não pode ser vazio.", nameof(value));

        return new TransactionIdentifier(value.Trim());
    }

    public override string ToString() => Value;
}