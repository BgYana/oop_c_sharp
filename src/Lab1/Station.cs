namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Station : IRouteSegment
{
    private readonly double _maxVelocity;

    private readonly double _stopTime;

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

        _maxVelocity = maxVelocity;
        _stopTime = stopTime;
    }

    public Station(Station other)
    {
        _maxVelocity = other._maxVelocity;
        _stopTime = other._stopTime;
    }

    public double? CalculatePassageTime(Train train,  double deltaTime)
    {
        return train.Velocity > _maxVelocity ? null : _stopTime;
    }
}