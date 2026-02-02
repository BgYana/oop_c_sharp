namespace Labwork5.Domain.ValueObjects;

public readonly record struct Amount
{
    public decimal Value { get; init; }

    public Amount(decimal value)
    {
        if (value < 0)
            throw new ArgumentException("The amount cannot be negative", nameof(value));
        Value = value;
    }
}