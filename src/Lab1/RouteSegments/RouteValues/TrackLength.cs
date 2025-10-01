using Itmo.ObjectOrientedProgramming.Lab1.Exceptions;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments.RouteValues;

public record TrackLength
{
    public double Length { get; }

    public TrackLength(double length)
    {
        if (length < 0)
        {
            throw new InitializationException($"A non-negative value is expected for length. Actual: {length}");
        }

        Length = length;
    }
}
