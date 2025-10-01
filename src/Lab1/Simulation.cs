using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;
using Itmo.ObjectOrientedProgramming.Lab1.Values;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Simulation
{
    private readonly Train _train;
    private readonly Route _route;
    private readonly DeltaTime _deltaTime;
    private double _elapsedTime;

    public Simulation(Train train, Route route, double deltaTime)
    {
        _train = train;
        _route = route;
        _deltaTime = new DeltaTime(deltaTime);
    }

    public PassingRouteResult RunSimulation()
    {
        for (int segmentIndex = 0; segmentIndex < _route.GetLenght(); segmentIndex++)
        {
            IRouteSegment currentSegment = _route.GetSegment(segmentIndex);
            PassingSegmentResult currentResult = currentSegment.ExecuteTrainMovement(_train, _deltaTime);

            if (!currentResult.Result)
            {
                return new PassingRouteResult(false, _elapsedTime + currentResult.Time, $"Failure on segment №{segmentIndex}:\n" + currentResult.Comment);
            }

            _elapsedTime += currentResult.Time;
        }

        return !_route.PossibleToCompleteTheRoute(_train.Velocity) ? new PassingRouteResult(false, _elapsedTime, $"The train's velocity exceeds the permissible route completion velocity:\n route completion velocity: {_route.MaxVelocityAtTheEnd}\n train velocity: {_train.Velocity}\n") : new PassingRouteResult(true, _elapsedTime);
    }
}