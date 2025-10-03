using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments.RouteValues;
using Itmo.ObjectOrientedProgramming.Lab1.Values;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class Track : IRouteSegment
{
    private TrackLength Length { get; }

    public Track(TrackLength length)
    {
        Length = length;
    }

    public SegmentResult ExecuteTrainMovement(Train train, DeltaTime deltaTime)
    {
        if (train.Velocity <= 0)
            return new SegmentResult.Failure(0, "Train velocity is less than or equal to zero while moving on segment");

        train.ApplyTheForce(0);

        double curTraveledDistance = 0;
        double elapsedTime = 0;
        while (curTraveledDistance < Length.Length)
        {
            double deltaDistance = train.CalculateDisplacementOverTime(deltaTime);

            curTraveledDistance += deltaDistance;
            elapsedTime += deltaTime.Time;
        }

        return new SegmentResult.Success(elapsedTime);
    }
}