using Itmo.ObjectOrientedProgramming.Lab1.Values;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public interface IRouteSegment
{
    PassingSegmentResult ExecuteTrainMovement(Train train, DeltaTime deltaTime);
}