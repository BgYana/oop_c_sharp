namespace Labwork5.Domain.ValueObjects;

public sealed record AccountNumber
{
    public ulong Value { get; }

    public AccountNumber(ulong value)
    {
        Value = value;
    }
}