using Itmo.ObjectOrientedProgramming.Lab1.Exceptions;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments.RouteValues;

public record StopTime
{
    public double Time { get; }

    public StopTime(double time)
    {
        if (time < 0)
        {
            throw new InitializationException($"A non-negative value is expected for stop time. Actual: {time}");
        }

        Time = time;
    }
}