namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Train
{
    public double Velocity { get; private set; }

    public double MaximumPermissibleForce { get; }

    protected double Weight { get; }

    protected double Acceleration { get; set; }

    public Train(double weight, double maximumPermissibleForce)
    {
        Weight = weight;
        MaximumPermissibleForce = maximumPermissibleForce;

        Velocity = 0;
        Acceleration = 0;
    }

    public void ApplyTheForce(double force)
    {
        Acceleration = force / Weight;
    }

    public double CalculateDisplacementOverTime(double time)
    {
        ApplyAcceleration(time);
        return time * Velocity;
    }

    protected void ApplyAcceleration(double deltaTime)
    {
        Velocity += Acceleration * deltaTime;
    }
}