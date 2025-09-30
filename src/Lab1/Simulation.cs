namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Simulation
{
    private readonly Train _train;
    private readonly Route _route;
    private readonly double _deltaTime;
    private double _elapsedTime;

    public Simulation(Train train, Route route, double deltaTime)
    {
        _train = train;
        _route = route;
        _deltaTime = deltaTime;
    }

    public double? RunSimulation()
    {
        for (int segmentIndex = 0; segmentIndex < _route.GetLenght(); segmentIndex++)
        {
            IRouteSegment currentSegment = _route.GetSegment(segmentIndex);
            double? currentElapsedTime = currentSegment.CalculatePassageTime(_train, _deltaTime);

            if (currentElapsedTime is null)
            {
                return null;
            }

            _elapsedTime += currentElapsedTime.Value;
        }

        return _elapsedTime;
    }
}