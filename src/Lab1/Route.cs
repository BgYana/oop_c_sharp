namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Route
{
    private readonly List<RouteSegment> _routeSegments = new();
    private readonly List<StationWithIndex> _stations = new();
    private double _maxVelocityAtTheEnd;

    public void AddSegment(RouteSegment routeSegment)
    {
        _routeSegments.Add(new RouteSegment(routeSegment));
    }

    public void AddStation(Station station)
    {
        ValidateStationAddition();
        _stations.Add(new StationWithIndex(new Station(station), _routeSegments.Count));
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

    // Iterator
    public class Iterator
    {
        private readonly Route _route;
        private int _currentSegmentIndex;
        private int _currentStationIndex;

        internal Iterator(Route route, int segmentIndex, int stationIndex)
        {
            _route = route;
            _currentSegmentIndex = stationIndex;
            _currentStationIndex = segmentIndex;
        }

        public RouteElementType GetCurType()
        {
            return _currentStationIndex < _route._stations.Count
                   && _route._stations[_currentStationIndex].Index == _currentSegmentIndex
                ? RouteElementType.StationType
                : RouteElementType.SegmentType;
        }

        public Station GetStation()
        {
            return GetCurType() == RouteElementType.StationType
                ? _route._stations[_currentStationIndex].Station
                : throw new InvalidOperationException("The current element is not a station");
        }

        public RouteSegment GetSegment()
        {
            return GetCurType() == RouteElementType.SegmentType
                ? _route._routeSegments[_currentSegmentIndex]
                : throw new InvalidOperationException("The current element is not a segment");
        }

        public void Next()
        {
            if (Equals(_route.End()))
            {
                throw new InvalidOperationException("Attempting to increment an End() iterator");
            }

            if (GetCurType() == RouteElementType.StationType)
            {
                _currentStationIndex += 1;
            }
            else
            {
                _currentSegmentIndex += 1;
            }
        }

        public int GetIndex()
        {
            return (GetCurType() == RouteElementType.SegmentType
                ? _currentSegmentIndex
                : _currentStationIndex) + 1;
        }

        public override bool Equals(object? obj)
        {
            return obj is not null && Equals(obj as Iterator);
        }

        public bool Equals(Iterator? other)
        {
            return other is not null && _route == other._route &&
                   _currentSegmentIndex == other._currentSegmentIndex &&
                   _currentStationIndex == other._currentStationIndex;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_route, _currentSegmentIndex, _currentStationIndex);
        }
    }

    public Iterator Begin()
    {
        return new Iterator(this, 0, 0);
    }

    public Iterator End()
    {
        return new Iterator(
            this,
            _stations.Count,
            _routeSegments.Count);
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
        if (_stations.Count <= 0) return;
        int lastStationIndex = _stations[^1].Index;
        if (lastStationIndex == _routeSegments.Count)
        {
            throw new InvalidRouteConfigurationException(
                "Cannot add two stations in a row without adding a route segment");
        }
    }
}