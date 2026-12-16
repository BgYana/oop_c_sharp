namespace Labwork5.Domain.Sessions;

public sealed class AdminSession : Session
{
    public AdminSession(Guid sessionId) : base(sessionId) { }
}