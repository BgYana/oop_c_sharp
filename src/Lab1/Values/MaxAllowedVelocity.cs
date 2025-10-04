using Itmo.ObjectOrientedProgramming.Lab1.Exceptions;

namespace Itmo.ObjectOrientedProgramming.Lab1.Values;

public record MaxAllowedVelocity
{
    public double Velocity { get; }

    public MaxAllowedVelocity(double velocity)
    {
        if (velocity < 0)
            throw new InitializationException($"A non-negative value is expected for velocity. Actual: {velocity}");

        Velocity = velocity;
    }
}