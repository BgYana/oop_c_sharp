namespace Itmo.ObjectOrientedProgramming.Lab1;

public class ForceTrack : IRouteSegment
{
    private readonly double _length;
    private readonly double _force;
    private readonly double _deltaTime;

    public ForceTrack(double length, double force, double deltaTime)
    {
        if (length <= 0)
        {
            throw new InvalidRouteSegmentConfigurationException($"Segment length must be positive. Provided: {length}");
        }

        _length = length;
        _force = force;
        _deltaTime = deltaTime;
    }

    public ForceTrack(ForceTrack other)
    {
        _length = other._length;
        _force = other._force;
        _deltaTime = other._deltaTime;
    }

    public double? CalculatePassageTime(Train train)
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
            double deltaDistance = train.CalculateDisplacementOverTime(_deltaTime);
            if (deltaDistance <= 0)
            {
                return null;
            }

            curTraveledDistance += deltaDistance;
            elapsedTime += _deltaTime;
        }

        return elapsedTime;
    }
}