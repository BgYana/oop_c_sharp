using Itmo.ObjectOrientedProgramming.Lab1.Exceptions;
using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Route
{
    public double MaxVelocityAtTheEnd { get; private set; }

    private readonly List<IRouteSegment> _routeSegments = [];

    public void AddSegment(TrackBase track)
    {
        _routeSegments.Add(track);
    }

    public void AddStation(Station station)
    {
        ValidateStationAddition();
        _routeSegments.Add(station);
    }

    public void SetMaxVelocityAtTheEnd(double maxVelocityAtTheEnd)
    {
        if (maxVelocityAtTheEnd < 0)
        {
            throw new ArgumentException("The maximum stopping velocity must be non-negative");
        }

        MaxVelocityAtTheEnd = maxVelocityAtTheEnd;
    }

    public bool PossibleToCompleteTheRoute(double velocity)
    {
        return velocity <= MaxVelocityAtTheEnd;
    }

    public int GetLenght()
    {
        return _routeSegments.Count;
    }

    public IRouteSegment GetSegment(int index)
    {
        return _routeSegments[index];
    }

    private void ValidateStationAddition()
    {
        // Невозможно добавить станцию без сегментов
        if (_routeSegments.Count == 0)
        {
            throw new InvalidRouteConfigurationException(
                "Cannot add station: the route contains no segments");
        }

        // Невозможно добавить две станции подряд
        if (_routeSegments[^1] is Station)
        {
            throw new InvalidRouteConfigurationException(
                "Cannot add station: two stations cannot be added consecutively");
        }
    }
}