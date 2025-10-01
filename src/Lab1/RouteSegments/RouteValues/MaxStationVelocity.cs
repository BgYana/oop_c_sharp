using Itmo.ObjectOrientedProgramming.Lab1.Exceptions;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments.RouteValues;

public record MaxStationVelocity
{
    public double Velocity { get; }

    public MaxStationVelocity(double velocity)
    {
        if (velocity < 0)
        {
            throw new InitializationException($"A non-negative value is expected for velocity. Actual: {velocity}");
        }

        Velocity = velocity;
    }
}