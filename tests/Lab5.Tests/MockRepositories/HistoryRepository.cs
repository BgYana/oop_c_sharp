using Labwork5.Abstractions.Persistence.Repositories;
using Labwork5.Domain.History;
using HistoryQuery = Labwork5.Abstractions.Persistence.Queries.HistoryQuery;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests.MockRepositories;

public class HistoryRepository : IHistoryRepository
{
    public HistoryRepository(IEnumerable<AccountOperation> values)
    {
        _values = values.ToList();
    }

    private readonly List<AccountOperation> _values;

    public IEnumerable<AccountOperation> Values => _values;

    public void Add(AccountOperation operation)
    {
        _values.Add(operation);
    }

    public IEnumerable<AccountOperation> Query(HistoryQuery query)
    {
        return _values
            .Where(x => query.Ids is [] || query.Ids.Contains(x.OperationId))
            .Where(x => query.AccountIds is [] || query.AccountIds.Contains(x.AccountId));
    }
}