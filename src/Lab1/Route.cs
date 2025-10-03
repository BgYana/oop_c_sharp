using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;
using Itmo.ObjectOrientedProgramming.Lab1.Values;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Route
{
    private MaxAllowedVelocity MaxVelocityAtTheEnd { get; }

    private List<IRouteSegment> RouteSegments { get; }

    public Route(IReadOnlyCollection<IRouteSegment> routeSegments, MaxAllowedVelocity maxVelocityAtTheEnd)
    {
        RouteSegments = routeSegments.ToList();
        MaxVelocityAtTheEnd = maxVelocityAtTheEnd;
    }

    public RouteResult RunSimulation(Train train, DeltaTime deltaTime)
    {
        double elapsedTime = 0;
        int segmentIndex = 0;

        foreach (IRouteSegment currentSegment in RouteSegments)
        {
            SegmentResult currentResult = currentSegment.ExecuteTrainMovement(train, deltaTime);

            if (currentResult is SegmentResult.Failure failure)
            {
                return new RouteResult.Failure(elapsedTime + failure.Time, $"Failure on segment №{segmentIndex}:\n" + failure.Comment);
            }

            elapsedTime += currentResult.Time;
            segmentIndex++;
        }

        return !PossibleToCompleteTheRoute(train.Velocity) ? new RouteResult.Failure(elapsedTime, $"The train's velocity exceeds the permissible route completion velocity:\n route completion velocity: {MaxVelocityAtTheEnd}\n train velocity: {train.Velocity}\n") : new RouteResult.Success(elapsedTime);
    }

    private bool PossibleToCompleteTheRoute(double velocity)
    {
        return velocity <= MaxVelocityAtTheEnd.Velocity;
    }
}