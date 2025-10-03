using Itmo.ObjectOrientedProgramming.Lab1.Values;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public interface IRouteSegment
{
    SegmentResult ExecuteTrainMovement(Train train, DeltaTime deltaTime);
}