using Labwork5.Application.Contracts.Sessions.Models;

namespace Labwork5.Application.Contracts.Sessions.Operations;

public static class CreateAdminSession
{
    public readonly record struct Request(string Password);

    public abstract record Response
    {
        public sealed record Success(AdminSessionDto Session) : Response;

        public sealed record Failure(string Message) : Response;
    }
}