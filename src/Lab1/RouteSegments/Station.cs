using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments.RouteValues;
using Itmo.ObjectOrientedProgramming.Lab1.Values;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class Station : IRouteSegment
{
    private readonly MaxAllowedVelocity _maxVelocity;

    private readonly StopTime _stopTime;

    public Station(MaxAllowedVelocity maxVelocity, StopTime stopTime)
    {
        _maxVelocity = maxVelocity;
        _stopTime = stopTime;
    }

    public SegmentResult ExecuteTrainMovement(Train train, DeltaTime deltaTime)
    {
        if (train.Velocity > _maxVelocity.Velocity || train.Velocity == 0)
        {
            return new SegmentResult.Failure(0, $"Train velocity exceeds the maximum allowable arrival velocity for station:\n train velocity: {train.Velocity}\n maximum station arrival velocity: {_maxVelocity.Velocity}");
        }

        return new SegmentResult.Success(_stopTime.Time);
    }
}