namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Station
{
    public double MaxVelocity { get; }

    public double StopTime { get; }

    public Station(double maxVelocity, double stopTime)
    {
        if (maxVelocity < 0)
        {
            throw new InvalidStationConfigurationException(
                $"Station max velocity cannot be negative. Provided: {maxVelocity}");
        }

        if (stopTime <= 0)
        {
            throw new InvalidStationConfigurationException(
                $"Station stop time must be positive. Provided: {stopTime}");
        }

        MaxVelocity = maxVelocity;
        StopTime = stopTime;
    }

    public Station(Station other)
    {
        MaxVelocity = other.MaxVelocity;
        StopTime = other.StopTime;
    }
}