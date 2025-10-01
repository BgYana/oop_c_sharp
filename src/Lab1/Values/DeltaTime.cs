using Itmo.ObjectOrientedProgramming.Lab1.Exceptions;

namespace Itmo.ObjectOrientedProgramming.Lab1.Values;

public record DeltaTime
{
    public double Time { get; }

    public DeltaTime(double time)
    {
        if (time <= 0)
        {
            throw new InitializationException($"Delta time is expected to be a positive value of no more than 1s. Actual: {time}");
        }

        Time = time;
    }
}