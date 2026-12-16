using Labwork5.Abstractions.Persistence.Repositories;
using Labwork5.Domain.Sessions;
using SessionQuery = Labwork5.Abstractions.Persistence.Queries.SessionQuery;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests.MockRepositories;

public sealed class SessionRepository : ISessionRepository
{
    public SessionRepository(IEnumerable<Session> values)
    {
        _values = values.ToList();
    }

    private readonly List<Session> _values;

    public IEnumerable<Session> Values => _values;

    public void Add(Session session)
    {
        _values.Add(session);
    }

    public IEnumerable<Session> Query(SessionQuery query)
    {
        return _values
            .Where(x => query.Ids is [] || query.Ids.Contains(x.SessionId));
    }
}