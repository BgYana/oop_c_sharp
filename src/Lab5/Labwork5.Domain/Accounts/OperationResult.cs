namespace Labwork5.Domain.Accounts;

public abstract record OperationResult
{
    public sealed record Success : OperationResult;

    public sealed record Failure(string Message) : OperationResult;
}