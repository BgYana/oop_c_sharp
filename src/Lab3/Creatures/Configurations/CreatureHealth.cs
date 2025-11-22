namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

public readonly struct CreatureHealth : IEquatable<CreatureHealth>
{
    public int Value { get; }

    public CreatureHealth(int value)
    {
        Value = value;
    }

    public bool Equals(CreatureHealth other)
    {
        return Value == other.Value;
    }

    public override bool Equals(object? obj)
    {
        return obj is CreatureHealth other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public static bool operator ==(CreatureHealth left, CreatureHealth right) => left.Equals(right);

    public static bool operator !=(CreatureHealth left, CreatureHealth right) => !(left == right);
}