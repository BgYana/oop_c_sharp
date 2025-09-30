namespace Itmo.ObjectOrientedProgramming.Lab1;

public interface IRouteSegment
{
    double? CalculatePassageTime(Train train, double deltaTime);
}