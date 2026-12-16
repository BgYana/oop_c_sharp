using Labwork5.Abstractions.Persistence.Repositories;
using Labwork5.Domain.Sessions;
using SessionQuery = Labwork5.Abstractions.Persistence.Queries.SessionQuery;

namespace Labwork5.Infrastructure.Persistence.Repositories;

internal class SessionRepository : ISessionRepository
{
    private readonly Dictionary<Guid, Session> _values = [];

    public void Add(Session session)
    {
        _values.Add(session.SessionId, session);
    }

    public IEnumerable<Session> Query(SessionQuery query)
    {
        return _values.Values
            .Where(x => query.Ids is [] || query.Ids.Contains(x.SessionId));
    }
}