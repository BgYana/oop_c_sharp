using Labwork5.Application.Contracts.History.Models.AccountOperations;

namespace Labwork5.Application.Contracts.Accounts.Operations;

public static class ViewOperation
{
    public readonly record struct Request(Guid SessionId, Guid OperationId);

    public abstract record Response
    {
        public sealed record Success(AccountOperationDto Operation) : Response;

        public sealed record Failure(string Message) : Response;
    }
}