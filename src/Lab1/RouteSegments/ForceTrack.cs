using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments.RouteValues;
using Itmo.ObjectOrientedProgramming.Lab1.Values;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class ForceTrack : IRouteSegment
{
    private TrackLength Length { get; }

    private double Force { get; }

    public ForceTrack(TrackLength length, double force)
    {
        Length = length;
        Force = force;
    }

    public SegmentResult ExecuteTrainMovement(Train train, DeltaTime deltaTime)
    {
        if (train.MaximumPermissibleForce < double.Abs(Force))
        {
            return new SegmentResult.Failure(
                0,
                $"Force applied by segment exceeds the maximum possible force that can be applied to this train:\n force applied by segment: {Force}\n maximum force: {train.MaximumPermissibleForce}");
        }

        double curTraveledDistance = 0;
        double elapsedTime = 0;
        while (curTraveledDistance < Length.Length)
        {
            train.ApplyTheForce(Force);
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