namespace Core.Domain.ValueObjects;

public readonly record struct Money
{
    public decimal Amount { get; }

    private Money(decimal amount) => Amount = amount;

    public static Money From(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Valor monetário não pode ser negativo.");

        return new Money(amount);
    }

    public static Money Zero => new(0m);

    public static implicit operator decimal(Money money) => money.Amount;

    public override string ToString() => Amount.ToString("C2", new System.Globalization.CultureInfo("pt-BR"));
}