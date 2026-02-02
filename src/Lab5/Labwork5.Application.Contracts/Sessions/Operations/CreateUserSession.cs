using Labwork5.Application.Contracts.Sessions.Models;

namespace Labwork5.Application.Contracts.Sessions.Operations;

public static class CreateUserSession
{
    public readonly record struct Request(ulong AccountNumber, string PinCode);

    public abstract record Response
    {
        public sealed record Success(UserSessionDto Session) : Response;

        public sealed record Failure(string Message) : Response;
    }
}