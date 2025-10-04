using Itmo.ObjectOrientedProgramming.Lab1.Exceptions;
using Itmo.ObjectOrientedProgramming.Lab1.Values;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Train
{
    private readonly TrainWeight _weight;

    private double _acceleration;

    public double Velocity { get; private set; }

    public double MaximumPermissibleForce { get; }

    public Train(double weight, double maximumPermissibleForce)
    {
        _weight = new TrainWeight(weight);
        MaximumPermissibleForce = maximumPermissibleForce;

        Velocity = 0;
        _acceleration = 0;
    }

    public void ApplyTheForce(double force)
    {
        if (force > MaximumPermissibleForce)
        {
            throw new ExcessiveForceException(force, MaximumPermissibleForce);
        }

        _acceleration = force / _weight.Weight;
    }

    public double CalculateDisplacementOverTime(DeltaTime deltaTime)
    {
        ApplyAcceleration(deltaTime);
        return deltaTime.Time * Velocity;
    }

    private void ApplyAcceleration(DeltaTime deltaTime)
    {
        Velocity += _acceleration * deltaTime.Time;
    }
}