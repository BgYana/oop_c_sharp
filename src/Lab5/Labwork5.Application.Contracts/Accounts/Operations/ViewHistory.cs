using Labwork5.Application.Contracts.History.Models;

namespace Labwork5.Application.Contracts.Accounts.Operations;

public static class ViewHistory
{
    public readonly record struct Request(Guid SessionId);

    public abstract record Response
    {
        public sealed record Success(AccountHistoryDto AccountHistory) : Response;

        public sealed record Failure(string Message) : Response;
    }
}