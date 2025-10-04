namespace Itmo.ObjectOrientedProgramming.Lab1.Exceptions;

public class ExcessiveForceException : Exception
{
    public ExcessiveForceException(double appliedForce, double maximumPermissibleForce)
        : base($"Applied force {appliedForce}N exceeds maximum permissible force {maximumPermissibleForce}N") { }
}