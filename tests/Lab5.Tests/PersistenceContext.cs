using Labwork5.Abstractions.Persistence;
using Labwork5.Abstractions.Persistence.Repositories;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests;

public class PersistenceContext : IPersistenceContext
{
    public PersistenceContext(
        IAccountRepository accounts,
        IHistoryRepository operations,
        ISessionRepository sessions)
    {
        Accounts = accounts;
        Operations = operations;
        Sessions = sessions;
    }

    public IAccountRepository Accounts { get; }

    public IHistoryRepository Operations { get; }

    public ISessionRepository Sessions { get; }
}