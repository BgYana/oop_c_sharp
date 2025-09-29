namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Simulation
{
    private readonly Train _train;
    private readonly Route _route;
    private readonly double _deltaTime;

    private double _distanceCovered;
    private double _elapsedTime;

    public Simulation(
        Train train,
        Route route,
        double deltaTime)
    {
        _train = train;
        _route = route;
        _deltaTime = deltaTime;
        _distanceCovered = 0;
        _elapsedTime = 0;
    }

    public ResultOfSimulation RunSimulation()
    {
        Route.Iterator it = _route.Begin();
        while (!it.Equals(_route.End()))
        {
            RouteElementType type = it.GetCurType();
            if (type == RouteElementType.StationType)
            {
                Station curStation = it.GetStation();
                if (_train.Velocity > curStation.MaxVelocity)
                {
                    return GetResult(
                        false,
                        $"Train velocity exceeds the maximum allowable arrival velocity for station #{it.GetIndex()}:\n train velocity: {_train.Velocity}\n maximum station arrival velocity: {curStation.MaxVelocity}");
                }

                _elapsedTime += curStation.StopTime;
            }
            else
            {
                RouteSegment curSegment = it.GetSegment();
                if (_train.MaximumPermissibleForce < double.Abs(curSegment.Force))
                {
                    return GetResult(
                        false,
                        $"Force applied by segment #{it.GetIndex()} exceeds the maximum possible force that can be applied to this train:\n force applied by segment: {curSegment.Force}\n maximum force: {_train.MaximumPermissibleForce}");
                }

                double curTraveledDistance = 0;
                while (curTraveledDistance < curSegment.Length)
                {
                    _train.ApplyTheForce(curSegment.Force);
                    double deltaDistance = _train.CalculateDisplacementOverTime(_deltaTime);
                    if (deltaDistance <= 0)
                    {
                        return GetResult(
                            false,
                            $"Train velocity is less than or equal to zero while moving on segment {it.GetIndex()}");
                    }

                    curTraveledDistance += deltaDistance;
                    _distanceCovered += deltaDistance;
                    _elapsedTime += _deltaTime;

                    Console.WriteLine($"_elapsedTime: {_elapsedTime}, curTraveledDistance: {curTraveledDistance}, _distanceСovered: {_distanceCovered}, trainVelocity: {_train.Velocity}");
                }
            }

            it.Next();
        }

        if (!_route.PossibleToCompleteTheRoute(_train.Velocity))
        {
            return GetResult(false, $"The train's velocity exceeds the permissible route completion velocity:\n train velocity: {_train.Velocity}\n");
        }

        return GetResult(true);
    }

    private ResultOfSimulation GetResult(bool result, string comment = "")
    {
        return new ResultOfSimulation(result, _elapsedTime, _distanceCovered, comment);
    }
}