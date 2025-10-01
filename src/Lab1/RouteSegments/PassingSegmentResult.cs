namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class PassingSegmentResult : PassingResultBase
{
    public PassingSegmentResult(
        bool result,
        double time,
        string comment = "")
        : base(result, time, comment) { }
}