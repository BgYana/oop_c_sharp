using Itmo.ObjectOrientedProgramming.Lab5.Tests.MockRepositories;
using Labwork5.Application.Contracts.Accounts.Operations;
using Labwork5.Application.Contracts.History.Models.AccountOperations;
using Labwork5.Application.Contracts.Sessions.Operations;
using Labwork5.Application.Services;
using Labwork5.Domain.Accounts;
using Labwork5.Domain.History;
using Labwork5.Domain.Sessions;
using Labwork5.Domain.ValueObjects;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;
using ViewHistory = Labwork5.Domain.History.ViewHistory;
using Withdraw = Labwork5.Domain.History.Withdraw;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests;

public class AtmLogicTests
{
    [Fact]
    public void WithdrawalSuccess()
    {
        // Arrange
        Account initialAccount = CreateAccount(initialBalance: 100);

        var accountRepository = new AccountRepository([initialAccount]);

        var sessionId = Guid.NewGuid();
        var sessionRepository = new SessionRepository([
            new UserSession(sessionId, new AccountId(123))
        ]);

        var historyRepository = new HistoryRepository([]);

        var context = new PersistenceContext(
            accountRepository,
            historyRepository,
            sessionRepository);

        var accountService = new AccountService(context);

        // Act
        Labwork5.Application.Contracts.Accounts.Operations.WithdrawOperation.Response result = accountService.Withdraw(new Labwork5.Application.Contracts.Accounts.Operations.WithdrawOperation.Request(sessionId, 10));

        // Assert
        Assert.IsType<Labwork5.Application.Contracts.Accounts.Operations.WithdrawOperation.Response.Success>(result);
        Account updatedAccount = accountRepository.Values.Single();
        Assert.Equal(90, updatedAccount.Balance.Value);
    }

    [Fact]
    public void WithdrawalFailureInsufficientFunds()
    {
        // Arrange
        Account account = CreateAccount(initialBalance: 5);

        var accountRepository = new AccountRepository([account]);

        var sessionId = Guid.NewGuid();
        var sessionRepository = new SessionRepository([
            new UserSession(sessionId, new AccountId(123))
        ]);
        var historyRepository = new HistoryRepository([]);

        var context = new PersistenceContext(
            accountRepository,
            historyRepository,
            sessionRepository);

        var accountService = new AccountService(context);

        // Act
        Labwork5.Application.Contracts.Accounts.Operations.WithdrawOperation.Response result = accountService.Withdraw(new Labwork5.Application.Contracts.Accounts.Operations.WithdrawOperation.Request(sessionId, 10));

        // Assert
        Assert.IsType<Labwork5.Application.Contracts.Accounts.Operations.WithdrawOperation.Response.Failure>(result);

        Account unchangedAccount = accountRepository.Values.Single();
        Assert.Equal(5, unchangedAccount.Balance.Value);

        Assert.Empty(historyRepository.Values);
    }

    [Fact]
    public void ReplenishmentSuccessUpdatesBalanceCorrectly()
    {
        // Arrange
        Account account = CreateAccount(initialBalance: 50);

        var accountRepository = new AccountRepository([account]);
        var historyRepository = new HistoryRepository([]);

        var sessionId = Guid.NewGuid();
        var sessionRepository = new SessionRepository([
            new UserSession(sessionId, new AccountId(123))
        ]);

        var context = new PersistenceContext(
            accountRepository,
            historyRepository,
            sessionRepository);

        var accountService = new AccountService(context);

        // Act
        DepositOperation.Response result = accountService.Deposit(new DepositOperation.Request(sessionId, 100));

        // Assert
        Assert.IsType<DepositOperation.Response.Success>(result);

        Account updatedAccount = accountRepository.Values.Single();
        Assert.Equal(150, updatedAccount.Balance.Value);

        IEnumerable<AccountOperation> historyOperations = historyRepository.Values;
        Assert.IsType<Labwork5.Domain.History.Deposit>(historyOperations.Single());
    }

    [Fact]
    public void CreateAccountByAdminSavesAccountAndCreatesHistoryRecord()
    {
        // Arrange
        var adminSessionId = Guid.NewGuid();
        var adminSession = new AdminSession(adminSessionId);

        var accountRepository = new AccountRepository([]);
        var historyRepository = new HistoryRepository([]);
        var sessionRepository = new SessionRepository([adminSession]);

        var context = new PersistenceContext(
            accountRepository,
            historyRepository,
            sessionRepository);

        var accountService = new AccountService(context);

        var request = new CreateAccountOperation.Request(
            SessionId: adminSessionId,
            AccountNumber: 1234567890,
            PinCode: "1234");

        // Act
        CreateAccountOperation.Response result = accountService.CreateAccount(request);

        // Assert
        Assert.IsType<CreateAccountOperation.Response.Success>(result);

        var savedAccounts = accountRepository.Values.ToList();
        Assert.Single(savedAccounts);

        Account createdAccount = savedAccounts.Single();
        Assert.Equal(1234567890UL, createdAccount.Number.Value);
        Assert.Equal("1234", createdAccount.Code.Value);
        Assert.Equal(0, createdAccount.Balance.Value);

        Assert.IsType<AccountCreate>(historyRepository.Values.Single());
        Assert.Equal(createdAccount.Id, historyRepository.Values.Single().AccountId);
    }

    [Fact]
    public void ViewHistorySuccess()
    {
        // Arrange
        Account account = CreateAccount(initialBalance: 100);
        var sessionId = Guid.NewGuid();
        AccountId accountId = account.Id;

        var historyOperations = new List<AccountOperation>
        {
            new Labwork5.Domain.History.Deposit(Guid.NewGuid(), accountId, DateTime.Now.AddHours(-2), new Amount(50)),
            new Withdraw(Guid.NewGuid(), accountId, DateTime.Now.AddHours(-1), new Amount(30)),
            new Labwork5.Domain.History.Deposit(Guid.NewGuid(), accountId, DateTime.Now, new Amount(80)),
        };

        var accountRepository = new AccountRepository([account]);
        var historyRepository = new HistoryRepository(historyOperations);
        var sessionRepository = new SessionRepository([
            new UserSession(sessionId, accountId)
        ]);

        var context = new PersistenceContext(
            accountRepository,
            historyRepository,
            sessionRepository);

        var accountService = new AccountService(context);

        var request = new Labwork5.Application.Contracts.Accounts.Operations.ViewHistoryOperation.Request(sessionId);

        // Act
        Labwork5.Application.Contracts.Accounts.Operations.ViewHistoryOperation.Response result = accountService.ViewHistory(request);

        // Assert
        Assert.IsType<Labwork5.Application.Contracts.Accounts.Operations.ViewHistoryOperation.Response.Success>(result);

        var successResult = (Labwork5.Application.Contracts.Accounts.Operations.ViewHistoryOperation.Response.Success)result;
        Assert.Equal(3, successResult.AccountHistory.Operations.Count());

        foreach (AccountOperationDto operationDto in
                 successResult.AccountHistory.Operations)
        {
            Assert.Equal(accountId.Value, operationDto.AccountId);
        }

        Assert.Equal(4, historyRepository.Values.Count());
        Assert.IsType<ViewHistory>(historyRepository.Values.Last());
    }

    [Fact]
    public void ViewHistoryFailureInvalidSession()
    {
        // Arrange
        Account account = CreateAccount();

        var accountRepository = new AccountRepository([account]);
        var historyRepository = new HistoryRepository([]);
        var sessionRepository = new SessionRepository([]);

        var context = new PersistenceContext(
            accountRepository,
            historyRepository,
            sessionRepository);

        var accountService = new AccountService(context);

        var request = new Labwork5.Application.Contracts.Accounts.Operations.ViewHistoryOperation.Request(Guid.NewGuid());

        // Act
        Labwork5.Application.Contracts.Accounts.Operations.ViewHistoryOperation.Response result = accountService.ViewHistory(request);

        // Assert
        Assert.IsType<Labwork5.Application.Contracts.Accounts.Operations.ViewHistoryOperation.Response.Failure>(result);
    }

    [Fact]
    public void ViewOperationSuccess()
    {
        // Arrange
        var accountId = new AccountId(123);

        var operationId = Guid.NewGuid();

        var sessionId = Guid.NewGuid();
        var session = new UserSession(sessionId, accountId);

        var expectedOperation = new Labwork5.Domain.History.Deposit(operationId, accountId, DateTime.Now, new Amount(100));

        var accountRepository = new AccountRepository([]);
        var historyRepository = new HistoryRepository([expectedOperation]);
        var sessionRepository = new SessionRepository([session]);

        var context = new PersistenceContext(
            accountRepository,
            historyRepository,
            sessionRepository);

        var accountService = new AccountService(context);

        var request = new ViewOperation.Request(
            OperationId: operationId,
            SessionId: sessionId);

        // Act
        ViewOperation.Response result = accountService.ViewOperation(request);

        // Assert
        Assert.IsType<ViewOperation.Response.Success>(result);

        var successResult = (ViewOperation.Response.Success)result;
        Assert.NotNull(successResult.Operation);
        Assert.Equal(operationId, successResult.Operation.OperationId);
        Assert.Equal(accountId.Value, successResult.Operation.AccountId);
        Assert.IsType<DepositDto>(successResult.Operation);
    }

    [Fact]
    public void CreateUserSessionSuccess()
    {
        // Arrange
        Account account = CreateAccount(pinCode: "5678", accountNumber: 9876543210);

        var accountRepository = new AccountRepository([account]);
        var historyRepository = new HistoryRepository([]);
        var sessionRepository = new SessionRepository([]);

        var context = new PersistenceContext(
            accountRepository,
            historyRepository,
            sessionRepository);

        var configurationMock = new Mock<IConfiguration>();
        configurationMock.Setup(c => c["AdminSettings:Password"]).Returns("admin123");

        var sessionService = new SessionService(context, configurationMock.Object);

        var request = new CreateUserSession.Request(
            AccountNumber: 9876543210,
            PinCode: "5678");

        // Act
        CreateUserSession.Response result = sessionService.CreateUserSession(request);

        // Assert
        Assert.IsType<CreateUserSession.Response.Success>(result);

        var successResult = (CreateUserSession.Response.Success)result;
        Assert.NotNull(successResult.Session);

        var sessions = sessionRepository.Values.ToList();
        Assert.Single(sessions);
        Assert.IsType<UserSession>(sessions.Single());

        var userSession = (UserSession)sessions.Single();
        Assert.Equal(account.Id, userSession.AccountId);
    }

    [Fact]
    public void CreateUserSessionFailureInvalidCredentials()
    {
        // Arrange
        Account account = CreateAccount(pinCode: "1234", accountNumber: 9876543210);

        var accountRepository = new AccountRepository([account]);
        var historyRepository = new HistoryRepository([]);
        var sessionRepository = new SessionRepository([]);

        var context = new PersistenceContext(
            accountRepository,
            historyRepository,
            sessionRepository);

        var configurationMock = new Mock<IConfiguration>();
        configurationMock.Setup(c => c["AdminSettings:Password"]).Returns("admin123");

        var sessionService = new SessionService(context, configurationMock.Object);

        var request = new CreateUserSession.Request(
            AccountNumber: 9876543210,
            PinCode: "5678");

        // Act
        CreateUserSession.Response result = sessionService.CreateUserSession(request);

        // Assert
        Assert.IsType<CreateUserSession.Response.Failure>(result);
        Assert.Empty(sessionRepository.Values);
    }

    [Fact]
    public void CreateAdminSessionSuccess()
    {
        // Arrange
        var accountRepository = new AccountRepository([]);
        var historyRepository = new HistoryRepository([]);
        var sessionRepository = new SessionRepository([]);

        var context = new PersistenceContext(
            accountRepository,
            historyRepository,
            sessionRepository);

        var configurationMock = new Mock<IConfiguration>();
        configurationMock.Setup(c => c["AdminSettings:Password"]).Returns("admin123");

        var sessionService = new SessionService(context, configurationMock.Object);

        var request = new CreateAdminSession.Request(
            Password: "admin123");

        // Act
        CreateAdminSession.Response result = sessionService.CreateAdminSession(request);

        // Assert
        Assert.IsType<CreateAdminSession.Response.Success>(result);

        var successResult = (CreateAdminSession.Response.Success)result;
        Assert.NotNull(successResult.Session);

        var sessions = sessionRepository.Values.ToList();
        Assert.Single(sessions);
        Assert.IsType<AdminSession>(sessions.Single());
    }

    [Fact]
    public void CreateAdminSessionFailureInvalidPassword()
    {
        // Arrange
        var accountRepository = new AccountRepository([]);
        var historyRepository = new HistoryRepository([]);
        var sessionRepository = new SessionRepository([]);

        var context = new PersistenceContext(
            accountRepository,
            historyRepository,
            sessionRepository);

        var configurationMock = new Mock<IConfiguration>();
        configurationMock.Setup(c => c["AdminSettings:Password"]).Returns("admin123");

        var sessionService = new SessionService(context, configurationMock.Object);

        var request = new CreateAdminSession.Request(
            Password: "wrongpassword");

        // Act
        CreateAdminSession.Response result = sessionService.CreateAdminSession(request);

        // Assert
        Assert.IsType<CreateAdminSession.Response.Failure>(result);

        Assert.Empty(sessionRepository.Values);
    }

    private static Account CreateAccount(
        AccountId? id = null,
        string pinCode = "1234",
        ulong accountNumber = 1234567890,
        decimal initialBalance = 0)
    {
        var account = new Account(
            id ?? new AccountId(123),
            new PinCode(pinCode),
            new AccountNumber(accountNumber));
        account.Deposit(new Amount(initialBalance));

        return account;
    }
}