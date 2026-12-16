using Labwork5.Abstractions.Persistence;
using Labwork5.Application.Contracts.Sessions;
using Labwork5.Application.Contracts.Sessions.Operations;
using Labwork5.Application.Mapping.SessionMapping;
using Labwork5.Domain.Accounts;
using Labwork5.Domain.Sessions;
using Labwork5.Domain.ValueObjects;
using Microsoft.Extensions.Configuration;
using AccountQuery = Labwork5.Abstractions.Persistence.Queries.AccountQuery;

namespace Labwork5.Application.Services;

public sealed class SessionService : ISessionService
{
    private readonly IPersistenceContext _context;
    private readonly IConfiguration _configuration;

    public SessionService(IPersistenceContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public CreateUserSession.Response CreateUserSession(CreateUserSession.Request request)
    {
        var accountNumber = new AccountNumber(request.AccountNumber);
        var pinCode = new PinCode(request.PinCode);

        Account? account = _context.Accounts
            .Query(AccountQuery.Build(builder => builder.WithNumber(accountNumber).WithPinCode(pinCode)))
            .SingleOrDefault();

        if (account is null)
            return new CreateUserSession.Response.Failure("Invalid number or pin code");

        var userSession = new UserSession(
            Guid.NewGuid(),
            account.Id);

        _context.Sessions.Add(userSession);

        return new CreateUserSession.Response.Success(userSession.MapToDto());
    }

    public CreateAdminSession.Response CreateAdminSession(CreateAdminSession.Request request)
    {
        string password = request.Password;

        string? correctPassword = _configuration["AdminSettings:Password"];

        if (!string.Equals(password, correctPassword, StringComparison.Ordinal))
        {
            return new CreateAdminSession.Response.Failure("Invalid password");
        }

        var adminSession = new AdminSession(Guid.NewGuid());
        _context.Sessions.Add(adminSession);
        return new CreateAdminSession.Response.Success(adminSession.MapToDto());
    }
}