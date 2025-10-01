using Itmo.ObjectOrientedProgramming.Lab1.Exceptions;
using Itmo.ObjectOrientedProgramming.Lab1.Values;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Train
{
    public double Velocity { get; private set; }

    public double MaximumPermissibleForce { get; }

    private double Acceleration { get; set; }

    private TrainWeight Weight { get; }

    public Train(double weight, double maximumPermissibleForce)
    {
        Weight = new TrainWeight(weight);
        MaximumPermissibleForce = maximumPermissibleForce;

        Velocity = 0;
        Acceleration = 0;
    }

    public void ApplyTheForce(double force)
    {
        if (force > MaximumPermissibleForce)
        {
            throw new ExcessiveForceException(force, MaximumPermissibleForce);
        }

        Acceleration = force / Weight.Weight;
    }

    public double CalculateDisplacementOverTime(DeltaTime deltaTime)
    {
        ApplyAcceleration(deltaTime);
        return deltaTime.Time * Velocity;
    }

    private void ApplyAcceleration(DeltaTime deltaTime)
    {
        Velocity += Acceleration * deltaTime.Time;
    }
}