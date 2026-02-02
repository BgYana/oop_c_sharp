using Labwork5.Abstractions.Persistence;
using Labwork5.Application.Contracts.Accounts;
using Labwork5.Application.Contracts.Accounts.Operations;
using Labwork5.Application.Contracts.History.Models;
using Labwork5.Application.Contracts.History.Models.AccountOperations;
using Labwork5.Application.Mapping;
using Labwork5.Application.Mapping.OperationsMapping;
using Labwork5.Domain.Accounts;
using Labwork5.Domain.History;
using Labwork5.Domain.Sessions;
using Labwork5.Domain.ValueObjects;
using AccountQuery = Labwork5.Abstractions.Persistence.Queries.AccountQuery;
using Deposit = Labwork5.Application.Contracts.Accounts.Operations.Deposit;
using HistoryQuery = Labwork5.Abstractions.Persistence.Queries.HistoryQuery;
using SessionQuery = Labwork5.Abstractions.Persistence.Queries.SessionQuery;
using ViewHistory = Labwork5.Domain.History.ViewHistory;
using Withdraw = Labwork5.Domain.History.Withdraw;

namespace Labwork5.Application.Services;

public sealed class AccountService : IAccountService
{
    private readonly IPersistenceContext _context;

    public AccountService(IPersistenceContext context)
    {
        _context = context;
    }

    public CreateAccount.Response CreateAccount(CreateAccount.Request request)
    {
        Session? session = GetSession(request.SessionId);

        if (session is null)
            return new CreateAccount.Response.Failure("Invalid session transmitted");

        if (session is not AdminSession)
            return new CreateAccount.Response.Failure("The operation is available only to admins");

        var number = new AccountNumber(request.AccountNumber);

        if (_context.Accounts
            .Query(AccountQuery.Build(builder => builder.WithNumber(number)))
            .SingleOrDefault() is not null)
        {
            return new CreateAccount.Response.Failure("An account with this number is already exists");
        }

        var account = new Account(
            AccountId.Default,
            new PinCode(request.PinCode),
            new AccountNumber(request.AccountNumber));

        account = _context.Accounts.Add(account);
        _context.Operations.Add(new AccountCreate(Guid.NewGuid(), account.Id, DateTime.Now));

        return new CreateAccount.Response.Success(account.MapToDto());
    }

    public Deposit.Response Deposit(Deposit.Request request)
    {
        UserSessionValidationResult validationResult = ValidateUserSession(request.SessionId);

        if (validationResult is UserSessionValidationResult.Failure validationFailure)
            return new Deposit.Response.Failure(validationFailure.ErrorMessage);

        var validationSuccess = (UserSessionValidationResult.Success)validationResult;
        var amount = new Amount(request.Amount);

        OperationResult result = validationSuccess.Account.Deposit(amount);

        if (result is OperationResult.Failure failure)
        {
            return new Deposit.Response.Failure(failure.Message);
        }

        _context.Operations.Add(new Labwork5.Domain.History.Deposit(Guid.NewGuid(), validationSuccess.Account.Id, DateTime.Now, amount));
        return new Deposit.Response.Success(validationSuccess.Account.MapToDto());
    }

    public Labwork5.Application.Contracts.Accounts.Operations.Withdraw.Response Withdraw(Labwork5.Application.Contracts.Accounts.Operations.Withdraw.Request request)
    {
        UserSessionValidationResult validationResult = ValidateUserSession(request.SessionId);

        if (validationResult is UserSessionValidationResult.Failure validationFailure)
            return new Labwork5.Application.Contracts.Accounts.Operations.Withdraw.Response.Failure(validationFailure.ErrorMessage);

        var validationSuccess = (UserSessionValidationResult.Success)validationResult;
        var amount = new Amount(request.Amount);

        OperationResult result = validationSuccess.Account.Withdraw(amount);

        if (result is OperationResult.Failure failure)
        {
            return new Labwork5.Application.Contracts.Accounts.Operations.Withdraw.Response.Failure(failure.Message);
        }

        _context.Operations.Add(new Withdraw(Guid.NewGuid(), validationSuccess.Account.Id, DateTime.Now, amount));
        return new Labwork5.Application.Contracts.Accounts.Operations.Withdraw.Response.Success(validationSuccess.Account.MapToDto());
    }

    public Labwork5.Application.Contracts.Accounts.Operations.ViewHistory.Response ViewHistory(Labwork5.Application.Contracts.Accounts.Operations.ViewHistory.Request request)
    {
        UserSessionValidationResult validationResult = ValidateUserSession(request.SessionId);

        if (validationResult is UserSessionValidationResult.Failure validationFailure)
            return new Labwork5.Application.Contracts.Accounts.Operations.ViewHistory.Response.Failure(validationFailure.ErrorMessage);

        var validationSuccess = (UserSessionValidationResult.Success)validationResult;

        IEnumerable<AccountOperation> operations
            = _context.Operations.Query(HistoryQuery.Build(builder => builder.WithAccountId(validationSuccess.Account.Id)));

        var operationDtos = operations
            .Select(MapOperationToDto)
            .ToList();

        var accountHistoryDto = new AccountHistoryDto(operationDtos);
        _context.Operations.Add(new ViewHistory(Guid.NewGuid(), validationSuccess.Account.Id, DateTime.Now));

        return new Labwork5.Application.Contracts.Accounts.Operations.ViewHistory.Response.Success(accountHistoryDto);
    }

    public ViewOperation.Response ViewOperation(ViewOperation.Request request)
    {
        Guid operationId = request.OperationId;
        Guid sessionId = request.SessionId;

        Session? session = GetSession(sessionId);

        if (session is null)
            return new ViewOperation.Response.Failure("Invalid session transmitted");

        if (session is not UserSession userSession)
            return new ViewOperation.Response.Failure("The operation is available only to users");

        AccountId accountId = userSession.AccountId;

        AccountOperation? operation = _context.Operations.Query(HistoryQuery.Build(builder =>
            builder.WithId(operationId).WithAccountId(accountId))).SingleOrDefault();

        if (operation is not null)
        {
            return new ViewOperation.Response.Success(MapOperationToDto(operation));
        }

        return new ViewOperation.Response.Failure("Operation not found");
    }

    private AccountOperationDto MapOperationToDto(AccountOperation operation)
    {
        return operation switch
        {
            AccountCreate creation => creation.MapToDto(),
            Withdraw withdrawal => withdrawal.MapToDto(),
            Labwork5.Domain.History.Deposit replenishment => replenishment.MapToDto(),
            ViewHistory viewing => viewing.MapToDto(),
            _ => throw new InvalidOperationException($"Unsupported operation type: {operation.GetType().Name}"),
        };
    }

    private UserSessionValidationResult ValidateUserSession(Guid sessionId)
    {
        Session? session = GetSession(sessionId);

        if (session is null)
            return new UserSessionValidationResult.Failure("Invalid session transmitted");

        if (session is not UserSession userSession)
            return new UserSessionValidationResult.Failure("The operation is available only to users");

        Account? account = GetAccount(userSession.AccountId);

        if (account is null)
            return new UserSessionValidationResult.Failure("Account not found");

        return new UserSessionValidationResult.Success(account);
    }

    private Session? GetSession(Guid sessionId)
    {
        return _context.Sessions
            .Query(SessionQuery.Build(builder => builder.WithId(sessionId)))
            .SingleOrDefault();
    }

    private Account? GetAccount(AccountId accountId)
    {
        return _context.Accounts
            .Query(AccountQuery.Build(builder => builder.WithId(accountId)))
            .SingleOrDefault();
    }

    private abstract record UserSessionValidationResult
    {
        public sealed record Success(Account Account) : UserSessionValidationResult;

        public sealed record Failure(string ErrorMessage) : UserSessionValidationResult;
    }
}