using Labwork5.Domain.History;
using HistoryQuery = Labwork5.Abstractions.Persistence.Queries.HistoryQuery;

namespace Labwork5.Abstractions.Persistence.Repositories;

public interface IHistoryRepository
{
    void Add(AccountOperation operation);

    IEnumerable<AccountOperation> Query(HistoryQuery query);
}