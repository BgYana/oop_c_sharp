using Itmo.ObjectOrientedProgramming.Lab1.Exceptions;

namespace Itmo.ObjectOrientedProgramming.Lab1.Values;

public record TrainWeight
{
    public double Weight { get; }

    public TrainWeight(double weight)
    {
        if (weight < 0)
        {
            throw new InitializationException($"A non-negative value is expected for train weight. Actual: {weight}");
        }

        Weight = weight;
    }
}