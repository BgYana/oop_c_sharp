namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Train
{
    public double Velocity { get; private set; }

    public double MaximumPermissibleForce { get; private set; }

    private readonly double _weight;

    private double _acceleration;

    public Train(double weight, double maximumPermissibleForce)
    {
        _weight = weight;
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

        _acceleration = force / _weight;
    }

    public double CalculateDisplacementOverTime(double time)
    {
        ApplyAcceleration(time);
        return time * Velocity;
    }

    private void ApplyAcceleration(double deltaTime)
    {
        Velocity += _acceleration * deltaTime;
    }
}