namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Route
{
    private readonly List<IRouteSegment> _routeSegments = new();
    private double _maxVelocityAtTheEnd;

    public void AddSegment(ForceTrack forceTrack)
    {
        _routeSegments.Add(new ForceTrack(forceTrack));
    }

    public void AddSegment(Track track)
    {
        _routeSegments.Add(new Track(track));
    }

    public void AddStation(Station station)
    {
        ValidateStationAddition();
        _routeSegments.Add(new Station(station));
    }

    public void SetMaxVelocityAtTheEnd(double maxVelocityAtTheEnd)
    {
        if (maxVelocityAtTheEnd < 0)
        {
            throw new ArgumentException("The maximum stopping velocity must be non-negative");
        }

        _maxVelocityAtTheEnd = maxVelocityAtTheEnd;
    }

    public bool PossibleToCompleteTheRoute(double velocity)
    {
        return velocity <= _maxVelocityAtTheEnd;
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