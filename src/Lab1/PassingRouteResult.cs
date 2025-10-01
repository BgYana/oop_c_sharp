namespace Itmo.ObjectOrientedProgramming.Lab1;

public class PassingRouteResult : PassingResultBase
{
    public PassingRouteResult(
        bool result,
        double time,
        string comment = "")
        : base(result, time, comment) { }
}