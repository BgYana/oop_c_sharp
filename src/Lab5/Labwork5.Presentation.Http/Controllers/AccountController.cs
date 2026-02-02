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
        var request = new CreateAccount.Request(sessionId, accountNumber, pinCode);
        CreateAccount.Response response = _accountService.CreateAccount(request);

        return response switch
        {
            CreateAccount.Response.Success success => Ok(success.Account),
            CreateAccount.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("replenishment")]
    public ActionResult<AccountDto> Deposit(Guid sessionId, decimal amount)
    {
        var request = new Deposit.Request(sessionId, amount);
        Deposit.Response response = _accountService.Deposit(request);

        return response switch
        {
            Deposit.Response.Success success => Ok(success.Account),
            Deposit.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("withdrawal")]
    public ActionResult<AccountDto> Withdraw(Guid sessionId, decimal amount)
    {
        var request = new Withdraw.Request(sessionId, amount);
        Withdraw.Response response = _accountService.Withdraw(request);

        return response switch
        {
            Withdraw.Response.Success success => Ok(success.Account),
            Withdraw.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("history")]
    public ActionResult<AccountDto> ViewHistory(Guid sessionId)
    {
        var request = new ViewHistory.Request(sessionId);
        ViewHistory.Response response = _accountService.ViewHistory(request);

        return response switch
        {
            ViewHistory.Response.Success success => Ok(success.AccountHistory),
            ViewHistory.Response.Failure failure => BadRequest(failure.Message),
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