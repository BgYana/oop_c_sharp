namespace Itmo.ObjectOrientedProgramming.Lab1.Exceptions;

public class InvalidRouteConfigurationException : Exception
{
    public InvalidRouteConfigurationException(string message) : base(message) { }
}