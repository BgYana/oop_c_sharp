using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;
using Itmo.ObjectOrientedProgramming.Lab1.Values;
using System.Diagnostics;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Route
{
    private readonly MaxAllowedVelocity _maxVelocityAtTheEnd;

    private readonly IReadOnlyCollection<IRouteSegment> _routeSegments;

    public Route(IReadOnlyCollection<IRouteSegment> routeSegments, MaxAllowedVelocity maxVelocityAtTheEnd)
    {
        _routeSegments = routeSegments;
        _maxVelocityAtTheEnd = maxVelocityAtTheEnd;
    }

    public RouteResult RunSimulation(Train train, DeltaTime deltaTime)
    {
        double elapsedTime = 0;
        int segmentIndex = 0;

        foreach (IRouteSegment currentSegment in _routeSegments)
        {
            SegmentResult currentResult = currentSegment.ExecuteTrainMovement(train, deltaTime);

            if (currentResult is SegmentResult.Failure failure)
            {
                return new RouteResult.Failure(
                    elapsedTime + failure.Time,
                    $"Failure on segment №{segmentIndex}:\n" + failure.Comment);
            }

            if (currentResult is SegmentResult.Success success)
            {
                elapsedTime += success.Time;
                segmentIndex++;
            }
            else
            {
                throw new UnreachableException();
            }
        }

        if (!PossibleToCompleteTheRoute(train.Velocity))
        {
            return new RouteResult.Failure(
                elapsedTime,
                $"The train' velocity exceeds the permissible route completion velocity:\n route completion velocity: {_maxVelocityAtTheEnd}\n train velocity: {train.Velocity}\n");
        }

        return new RouteResult.Success(elapsedTime);
    }

    private bool PossibleToCompleteTheRoute(double velocity)
    {
        return velocity <= _maxVelocityAtTheEnd.Velocity;
    }
}