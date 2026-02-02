using Labwork5.Application.Contracts.Accounts;
using Labwork5.Application.Contracts.Accounts.Models;
using Labwork5.Application.Contracts.Accounts.Operations;
using Labwork5.Application.Contracts.History.Models.AccountOperations;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Labwork5.Presentation.Http.Controllers;

[ApiController]
[Route("/api/account")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost("creation")]
    public ActionResult<AccountDto> CreateAccount(Guid sessionId, ulong accountNumber, string pinCode)
    {
        var request = new CreateAccountOperation.Request(sessionId, accountNumber, pinCode);
        CreateAccountOperation.Response response = _accountService.CreateAccount(request);

        return response switch
        {
            CreateAccountOperation.Response.Success success => Ok(success.Account),
            CreateAccountOperation.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("replenishment")]
    public ActionResult<AccountDto> Deposit(Guid sessionId, decimal amount)
    {
        var request = new DepositOperation.Request(sessionId, amount);
        DepositOperation.Response response = _accountService.Deposit(request);

        return response switch
        {
            DepositOperation.Response.Success success => Ok(success.Account),
            DepositOperation.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("withdrawal")]
    public ActionResult<AccountDto> Withdraw(Guid sessionId, decimal amount)
    {
        var request = new WithdrawOperation.Request(sessionId, amount);
        WithdrawOperation.Response response = _accountService.Withdraw(request);

        return response switch
        {
            WithdrawOperation.Response.Success success => Ok(success.Account),
            WithdrawOperation.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("history")]
    public ActionResult<AccountDto> ViewHistory(Guid sessionId)
    {
        var request = new ViewHistoryOperation.Request(sessionId);
        ViewHistoryOperation.Response response = _accountService.ViewHistory(request);

        return response switch
        {
            ViewHistoryOperation.Response.Success success => Ok(success.AccountHistory),
            ViewHistoryOperation.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("operation")]
    public ActionResult<AccountOperationDto> ViewOperation(Guid sessionId, Guid operationId)
    {
        var request = new ViewOperation.Request(sessionId, operationId);
        ViewOperation.Response response = _accountService.ViewOperation(request);

        return response switch
        {
            ViewOperation.Response.Success success => Ok(success.Operation),
            ViewOperation.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }
}