using Labwork5.Application.Contracts.Accounts.Models;

namespace Labwork5.Application.Contracts.Accounts.Operations;

public static class ViewBalanceOperation
{
    public readonly record struct Request(Guid SessionId);

    public abstract record Response
    {
        public sealed record Success(AccountDto Account) : Response;

        public sealed record Failure(string Message) : Response;
    }
}