using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments.RouteValues;
using Itmo.ObjectOrientedProgramming.Lab1.Values;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class Station : IRouteSegment
{
    private readonly MaxStationVelocity _maxVelocity;

    private readonly StopTime _stopTime;

    public Station(double maxVelocity, double stopTime)
    {
        _maxVelocity = new MaxStationVelocity(maxVelocity);
        _stopTime = new StopTime(stopTime);
    }

    public PassingSegmentResult ExecuteTrainMovement(Train train, DeltaTime deltaTime)
    {
        return train.Velocity > _maxVelocity.Velocity ? new PassingSegmentResult(false, 0, $"Train velocity exceeds the maximum allowable arrival velocity for station:\n train velocity: {train.Velocity}\n maximum station arrival velocity: {_maxVelocity.Velocity}")
            : new PassingSegmentResult(true, _stopTime.Time);
    }
}