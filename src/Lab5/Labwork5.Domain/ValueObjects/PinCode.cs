namespace Labwork5.Domain.ValueObjects;

public readonly record struct PinCode
{
    public string Value { get; }

    public PinCode(string value)
    {
        if (!(value is { Length: 4 } && value.All(char.IsDigit)))
            throw new ArgumentException("Incorrect pin code value is set", nameof(value));
        Value = value;
    }
}