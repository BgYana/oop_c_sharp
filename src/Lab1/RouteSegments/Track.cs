using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments.RouteValues;
using Itmo.ObjectOrientedProgramming.Lab1.Values;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class Track : IRouteSegment
{
    private readonly TrackLength _length;

    public Track(TrackLength length)
    {
        _length = length;
    }

    public SegmentResult ExecuteTrainMovement(Train train, DeltaTime deltaTime)
    {
        if (train.Velocity <= 0)
            return new SegmentResult.Failure(0, "Train velocity is less than or equal to zero while moving on segment");

        double curTraveledDistance = 0;
        double elapsedTime = 0;
        while (curTraveledDistance < _length.Length)
        {
            double deltaDistance = train.CalculateDisplacementOverTime(deltaTime);

            curTraveledDistance += deltaDistance;
            elapsedTime += deltaTime.Time;
        }

        return new SegmentResult.Success(elapsedTime);
    }
}