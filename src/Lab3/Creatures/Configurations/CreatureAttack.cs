namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

public readonly struct CreatureAttack : IEquatable<CreatureAttack>
{
    public int Value { get; }

    public CreatureAttack(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        Value = value;
    }

    public bool Equals(CreatureAttack other)
    {
        return Value == other.Value;
    }

    public override bool Equals(object? obj)
    {
        return obj is CreatureAttack other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public static bool operator ==(CreatureAttack left, CreatureAttack right) => left.Equals(right);

    public static bool operator !=(CreatureAttack left, CreatureAttack right) => !(left == right);
}