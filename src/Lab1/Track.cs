namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Track : IRouteSegment
{
    private readonly double _length;

    public Track(double length)
    {
        if (length <= 0)
        {
            throw new InvalidRouteSegmentConfigurationException($"Segment length must be positive. Provided: {length}");
        }

        _length = length;
    }

    public Track(Track other)
    {
        _length = other._length;
    }

    public double? CalculatePassageTime(Train train, double deltaTime)
    {
        if (train.Velocity <= 0)
        {
            return null;
        }

        train.ApplyTheForce(0);

        double curTraveledDistance = 0;
        double elapsedTime = 0;
        while (curTraveledDistance < _length)
        {
            double deltaDistance = train.CalculateDisplacementOverTime(deltaTime);

            curTraveledDistance += deltaDistance;
            elapsedTime += deltaTime;
        }

        return elapsedTime;
    }
}