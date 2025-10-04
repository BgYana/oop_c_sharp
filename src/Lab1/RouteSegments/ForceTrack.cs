using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments.RouteValues;
using Itmo.ObjectOrientedProgramming.Lab1.Values;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class ForceTrack : IRouteSegment
{
    private readonly TrackLength _length;

    private readonly double _force;

    public ForceTrack(TrackLength length, double force)
    {
        _length = length;
        _force = force;
    }

    public SegmentResult ExecuteTrainMovement(Train train, DeltaTime deltaTime)
    {
        if (train.MaximumPermissibleForce < double.Abs(_force))
        {
            return new SegmentResult.Failure(
                0,
                $"Force applied by segment exceeds the maximum possible force that can be applied to this train:\n force applied by segment: {_force}\n maximum force: {train.MaximumPermissibleForce}");
        }

        double curTraveledDistance = 0;
        double elapsedTime = 0;
        while (curTraveledDistance < _length.Length)
        {
            train.ApplyTheForce(_force);
            double deltaDistance = train.CalculateDisplacementOverTime(deltaTime);
            if (deltaDistance <= 0)
                return new SegmentResult.Failure(elapsedTime, "Train velocity is less than or equal to zero while moving on segment");

            curTraveledDistance += deltaDistance;
            elapsedTime += deltaTime.Time;
        }

        train.ApplyTheForce(0);
        return new SegmentResult.Success(elapsedTime);
    }
}