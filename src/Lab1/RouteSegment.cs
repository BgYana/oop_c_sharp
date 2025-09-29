namespace Itmo.ObjectOrientedProgramming.Lab1;

public class RouteSegment
{
    public double Length { get; }

    public double Force { get; }

    public RouteSegment(double length, double force = 0)
    {
        if (length <= 0)
        {
            throw new InvalidRouteSegmentConfigurationException($"Segment length must be positive. Provided: {length}");
        }

        Length = length;
        Force = force;
    }

    public RouteSegment(RouteSegment other)
    {
        Length = other.Length;
        Force = other.Force;
    }
}