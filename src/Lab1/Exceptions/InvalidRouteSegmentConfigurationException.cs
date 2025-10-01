namespace Itmo.ObjectOrientedProgramming.Lab1.Exceptions;

public class InvalidRouteSegmentConfigurationException : Exception
{
    public InvalidRouteSegmentConfigurationException(string message) : base(message) { }
}