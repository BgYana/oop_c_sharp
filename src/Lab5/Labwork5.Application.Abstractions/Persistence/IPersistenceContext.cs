using Labwork5.Abstractions.Persistence.Repositories;

namespace Labwork5.Abstractions.Persistence;

public interface IPersistenceContext
{
    IAccountRepository Accounts { get; }

    IHistoryRepository Operations { get; }

    ISessionRepository Sessions { get; }
}