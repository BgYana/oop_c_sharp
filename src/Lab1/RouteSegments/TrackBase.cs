using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments.RouteValues;
using Itmo.ObjectOrientedProgramming.Lab1.Values;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public abstract class TrackBase : IRouteSegment
{
    protected TrackLength Length { get; }

    protected TrackBase(double length)
    {
        Length = new TrackLength(length);
    }

    public abstract PassingSegmentResult ExecuteTrainMovement(Train train, DeltaTime deltaTime);
}