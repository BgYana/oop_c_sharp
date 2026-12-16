using Labwork5.Domain.Accounts;

namespace Labwork5.Domain.Sessions;

public sealed class UserSession : Session
{
    public UserSession(Guid sessionId, AccountId accountId) : base(sessionId)
    {
        AccountId = accountId;
    }

    public AccountId AccountId { get; }
}