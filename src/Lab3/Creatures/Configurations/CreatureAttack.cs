namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

public record CreatureAttack
{
    public int Value { get; }

    public CreatureAttack(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        Value = value;
    }
}