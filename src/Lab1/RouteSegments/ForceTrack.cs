using Itmo.ObjectOrientedProgramming.Lab1.Values;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class ForceTrack : TrackBase
{
    private readonly double _force;

    public ForceTrack(double length, double force) : base(length)
    {
        _force = force;
    }

    public override PassingSegmentResult ExecuteTrainMovement(Train train, DeltaTime deltaTime)
    {
        if (train.MaximumPermissibleForce < double.Abs(_force))
        {
            return new PassingSegmentResult(
                false,
                0,
                $"Force applied by segment exceeds the maximum possible force that can be applied to this train:\n force applied by segment: {_force}\n maximum force: {train.MaximumPermissibleForce}");
        }

        double curTraveledDistance = 0;
        double elapsedTime = 0;
        while (curTraveledDistance < Length.Length)
        {
            train.ApplyTheForce(_force);
            double deltaDistance = train.CalculateDisplacementOverTime(deltaTime);
            if (deltaDistance <= 0)
                return new PassingSegmentResult(false, elapsedTime, "Train velocity is less than or equal to zero while moving on segment");

            curTraveledDistance += deltaDistance;
            elapsedTime += deltaTime.Time;
        }

        return new PassingSegmentResult(true, elapsedTime);
    }
}