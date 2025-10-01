using Itmo.ObjectOrientedProgramming.Lab1.Values;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class Track : TrackBase
{
    public Track(double length) : base(length) { }

    public override PassingSegmentResult ExecuteTrainMovement(Train train, DeltaTime deltaTime)
    {
        if (train.Velocity <= 0)
            return new PassingSegmentResult(false, 0, "Train velocity is less than or equal to zero while moving on segment");

        train.ApplyTheForce(0);

        double curTraveledDistance = 0;
        double elapsedTime = 0;
        while (curTraveledDistance < Length.Length)
        {
            double deltaDistance = train.CalculateDisplacementOverTime(deltaTime);

            curTraveledDistance += deltaDistance;
            elapsedTime += deltaTime.Time;
        }

        return new PassingSegmentResult(true, elapsedTime);
    }
}