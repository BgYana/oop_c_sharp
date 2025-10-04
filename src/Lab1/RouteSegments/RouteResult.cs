namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public abstract record RouteResult(double Time)
{
    public sealed record Success(double Time) : RouteResult(Time);

    public sealed record Failure(double Time, string Comment) : RouteResult(Time);
}