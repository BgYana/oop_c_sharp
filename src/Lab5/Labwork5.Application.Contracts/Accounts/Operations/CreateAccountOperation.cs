using Labwork5.Application.Contracts.Accounts.Models;

namespace Labwork5.Application.Contracts.Accounts.Operations;

public static class CreateAccountOperation
{
    public readonly record struct Request(Guid SessionId, ulong AccountNumber, string PinCode);

    public abstract record Response
    {
        public sealed record Success(AccountDto Account) : Response;

        public sealed record Failure(string Message) : Response;
    }
}