using Labwork5.Application.Contracts.Sessions.Models;
using Labwork5.Domain.Sessions;

namespace Labwork5.Application.Mapping.SessionMapping;

public static class AdminSessionMappingExtensions
{
    public static AdminSessionDto MapToDto(this AdminSession session)
    {
        return new AdminSessionDto(session.SessionId);
    }
}