using Labwork5.Abstractions.Persistence.Repositories;
using Labwork5.Domain.History;
using HistoryQuery = Labwork5.Abstractions.Persistence.Queries.HistoryQuery;

namespace Labwork5.Infrastructure.Persistence.Repositories;

internal class HistoryRepository : IHistoryRepository
{
    private readonly Dictionary<Guid, AccountOperation> _values = [];

    public void Add(AccountOperation operation)
    {
        _values.Add(operation.OperationId, operation);
    }

    public IEnumerable<AccountOperation> Query(HistoryQuery query)
    {
        return _values.Values
            .Where(x => query.Ids is [] || query.Ids.Contains(x.OperationId))
            .Where(x => query.AccountIds is [] || query.AccountIds.Contains(x.AccountId));
    }
}