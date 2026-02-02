namespace Labwork5.Domain.Sessions;

public abstract class Session
{
    internal Session(Guid sessionId)
    {
        SessionId = sessionId;
    }

    public Guid SessionId { get; }
}