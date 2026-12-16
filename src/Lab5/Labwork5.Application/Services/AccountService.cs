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

    public CreateAccountOperation.Response CreateAccount(CreateAccountOperation.Request request)
    {
        Session? session = GetSession(request.SessionId);

        if (session is null)
            return new CreateAccountOperation.Response.Failure("Invalid session transmitted");

        if (session is not AdminSession)
            return new CreateAccountOperation.Response.Failure("The operation is available only to admins");

        AccountNumber number;
        PinCode pinCode;

        try
        {
            number = new AccountNumber(request.AccountNumber);
            pinCode = new PinCode(request.PinCode);
        }
        catch (ArgumentException e)
        {
            return new CreateAccountOperation.Response.Failure(e.Message);
        }

        if (_context.Accounts
                .Query(AccountQuery.Build(builder => builder.WithNumber(number)))
                .SingleOrDefault() is not null)
        {
            return new CreateAccountOperation.Response.Failure("An account with this number is already exists");
        }

        var account = new Account(AccountId.Default, pinCode, number);

        account = _context.Accounts.Add(account);
        _context.Operations.Add(new AccountCreate(Guid.NewGuid(), account.Id, DateTime.Now));

        return new CreateAccountOperation.Response.Success(account.MapToDto());
    }

    public DepositOperation.Response Deposit(DepositOperation.Request request)
    {
        UserSessionValidationResult validationResult = ValidateUserSession(request.SessionId);

        if (validationResult is UserSessionValidationResult.Failure validationFailure)
            return new DepositOperation.Response.Failure(validationFailure.ErrorMessage);

        var validationSuccess = (UserSessionValidationResult.Success)validationResult;

        Amount amount;
        try
        {
            amount = new Amount(request.Amount);
        }
        catch (ArgumentException e)
        {
            return new DepositOperation.Response.Failure(e.Message);
        }

        OperationResult result = validationSuccess.Account.Deposit(amount);

        if (result is OperationResult.Failure failure)
        {
            return new DepositOperation.Response.Failure(failure.Message);
        }

        _context.Operations.Add(new Deposit(Guid.NewGuid(), validationSuccess.Account.Id, DateTime.Now, amount));
        return new DepositOperation.Response.Success(validationSuccess.Account.MapToDto());
    }

    public WithdrawOperation.Response Withdraw(WithdrawOperation.Request request)
    {
        UserSessionValidationResult validationResult = ValidateUserSession(request.SessionId);

        if (validationResult is UserSessionValidationResult.Failure validationFailure)
            return new WithdrawOperation.Response.Failure(validationFailure.ErrorMessage);

        var validationSuccess = (UserSessionValidationResult.Success)validationResult;

        Amount amount;
        try
        {
            amount = new Amount(request.Amount);
        }
        catch (ArgumentException e)
        {
            return new WithdrawOperation.Response.Failure(e.Message);
        }

        OperationResult result = validationSuccess.Account.Withdraw(amount);

        if (result is OperationResult.Failure failure)
        {
            return new WithdrawOperation.Response.Failure(failure.Message);
        }

        _context.Operations.Add(new Withdraw(Guid.NewGuid(), validationSuccess.Account.Id, DateTime.Now, amount));
        return new WithdrawOperation.Response.Success(validationSuccess.Account.MapToDto());
    }

    public ViewHistoryOperation.Response ViewHistory(ViewHistoryOperation.Request request)
    {
        UserSessionValidationResult validationResult = ValidateUserSession(request.SessionId);

        if (validationResult is UserSessionValidationResult.Failure validationFailure)
            return new ViewHistoryOperation.Response.Failure(validationFailure.ErrorMessage);

        var validationSuccess = (UserSessionValidationResult.Success)validationResult;

        IEnumerable<AccountOperation> operations
            = _context.Operations.Query(HistoryQuery.Build(builder => builder.WithAccountId(validationSuccess.Account.Id)));

        var operationDtos = operations
            .Select(MapOperationToDto)
            .ToList();

        var accountHistoryDto = new AccountHistoryDto(operationDtos);
        _context.Operations.Add(new ViewHistory(Guid.NewGuid(), validationSuccess.Account.Id, DateTime.Now));

        return new ViewHistoryOperation.Response.Success(accountHistoryDto);
    }

    public ViewBalanceOperation.Response ViewBalance(ViewBalanceOperation.Request request)
    {
        UserSessionValidationResult validationResult = ValidateUserSession(request.SessionId);

        if (validationResult is UserSessionValidationResult.Failure validationFailure)
            return new ViewBalanceOperation.Response.Failure(validationFailure.ErrorMessage);

        var validationSuccess = (UserSessionValidationResult.Success)validationResult;

        _context.Operations.Add(new ViewBalance(Guid.NewGuid(), validationSuccess.Account.Id, DateTime.Now));
        return new ViewBalanceOperation.Response.Success(validationSuccess.Account.MapToDto());
    }

    private AccountOperationDto MapOperationToDto(AccountOperation operation)
    {
        return operation switch
        {
            AccountCreate creation => creation.MapToDto(),
            Withdraw withdrawal => withdrawal.MapToDto(),
            Deposit replenishment => replenishment.MapToDto(),
            ViewHistory historyViewing => historyViewing.MapToDto(),
            ViewBalance viewBalance => viewBalance.MapToDto(),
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