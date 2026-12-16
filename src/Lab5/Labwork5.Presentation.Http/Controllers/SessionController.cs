using Labwork5.Application.Contracts.Sessions;
using Labwork5.Application.Contracts.Sessions.Models;
using Labwork5.Application.Contracts.Sessions.Operations;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Labwork5.Presentation.Http.Controllers;

[ApiController]
[Route("/api/session")]
public sealed class SessionController : ControllerBase
{
    private readonly ISessionService _sessionService;

    public SessionController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpPost("user")]
    public ActionResult<UserSessionDto> CreateUserSession(ulong accountNumber, string pinCode)
    {
        var request = new CreateUserSession.Request(accountNumber, pinCode);
        CreateUserSession.Response response = _sessionService.CreateUserSession(request);

        return response switch
        {
            CreateUserSession.Response.Success success => Ok(success.Session),
            CreateUserSession.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("admin")]
    public ActionResult<AdminSessionDto> CreateAdminSession(string password)
    {
        var request = new CreateAdminSession.Request(password);
        CreateAdminSession.Response response = _sessionService.CreateAdminSession(request);

        return response switch
        {
            CreateAdminSession.Response.Success success => Ok(success.Session),
            CreateAdminSession.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }
}