using Labwork5.Domain.Sessions;
using SessionQuery = Labwork5.Abstractions.Persistence.Queries.SessionQuery;

namespace Labwork5.Abstractions.Persistence.Repositories;

public interface ISessionRepository
{
    void Add(Session session);

    IEnumerable<Session> Query(SessionQuery query);
}