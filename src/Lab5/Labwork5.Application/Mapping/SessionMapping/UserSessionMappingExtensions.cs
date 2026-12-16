using Labwork5.Application.Contracts.Sessions.Models;
using Labwork5.Domain.Sessions;

namespace Labwork5.Application.Mapping.SessionMapping;

public static class UserSessionMappingExtensions
{
    public static UserSessionDto MapToDto(this UserSession session)
    {
        return new UserSessionDto(session.SessionId, session.AccountId.Value);
    }
}