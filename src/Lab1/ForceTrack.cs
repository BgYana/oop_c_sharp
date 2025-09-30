namespace Itmo.ObjectOrientedProgramming.Lab1;

public class ForceTrack : IRouteSegment
{
    private readonly double _length;
    private readonly double _force;

    public ForceTrack(double length, double force)
    {
        if (length <= 0)
        {
            throw new InvalidRouteSegmentConfigurationException($"Segment length must be positive. Provided: {length}");
        }

        _length = length;
        _force = force;
    }

    public ForceTrack(ForceTrack other)
    {
        _length = other._length;
        _force = other._force;
    }

    public double? CalculatePassageTime(Train train, double deltaTime)
    {
        if (train.MaximumPermissibleForce < double.Abs(_force))
        {
            return null;
        }

        double curTraveledDistance = 0;
        double elapsedTime = 0;
        while (curTraveledDistance < _length)
        {
            train.ApplyTheForce(_force);
            double deltaDistance = train.CalculateDisplacementOverTime(deltaTime);
            if (deltaDistance <= 0)
            {
                return null;
            }

            curTraveledDistance += deltaDistance;
            elapsedTime += deltaTime;
        }

        return elapsedTime;
    }
}