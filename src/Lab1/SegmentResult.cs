namespace Itmo.ObjectOrientedProgramming.Lab1;

public abstract record SegmentResult(double Time)
{
    public sealed record Success(double Time) : SegmentResult(Time);

    public sealed record Failure(double Time, string Comment) : SegmentResult(Time);
}