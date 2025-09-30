namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Track : IRouteSegment
{
    private readonly double _length;
    private readonly double _deltaTime;

    public Track(double length, double deltaTime)
    {
        if (length <= 0)
        {
            throw new InvalidRouteSegmentConfigurationException($"Segment length must be positive. Provided: {length}");
        }

        _length = length;
        _deltaTime = deltaTime;
    }

    public Track(Track other)
    {
        _length = other._length;
        _deltaTime = other._deltaTime;
    }

    public double? CalculatePassageTime(Train train)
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
            double deltaDistance = train.CalculateDisplacementOverTime(_deltaTime);

            curTraveledDistance += deltaDistance;
            elapsedTime += _deltaTime;
        }

        return elapsedTime;
    }
}