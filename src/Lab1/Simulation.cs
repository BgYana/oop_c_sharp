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
                        $"Скорость поезда превышает максимально возможную скорость для прибытия на станцию №{it.GetIndex()}");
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
                        $"Сила прикладываемая путём №{it.GetIndex()} превышает максимально возможную силу, котрую можно приложить к данному поезду");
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
                            $"Скорость поезда меньше или равно 0 при движени по пути №{it.GetIndex()}");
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
            return GetResult(false, "The train's Velocity exceeds the permissible route completion Velocity");
        }

        return GetResult(true);
    }

    private ResultOfSimulation GetResult(bool result, string comment = "")
    {
        return new ResultOfSimulation(result, _elapsedTime, _distanceCovered, comment);
    }
}