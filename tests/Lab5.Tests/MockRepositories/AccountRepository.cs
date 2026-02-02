using Labwork5.Abstractions.Persistence.Repositories;
using Labwork5.Domain.Accounts;
using AccountQuery = Labwork5.Abstractions.Persistence.Queries.AccountQuery;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests.MockRepositories;

public class AccountRepository : IAccountRepository
{
    public AccountRepository(IEnumerable<Account> values)
    {
        _values = values.ToList();
    }

    private readonly List<Account> _values;

    public IEnumerable<Account> Values => _values;

    public Account Add(Account account)
    {
        account = new Account(new AccountId((ulong)(_values.Count + 1)), account.Code, account.Number);
        _values.Add(account);

        return account;
    }

    public IEnumerable<Account> Query(AccountQuery query)
    {
        return _values
            .Where(x => query.Ids is [] || query.Ids.Contains(x.Id))
            .Where(x => query.Numbers is [] || query.Numbers.Contains(x.Number))
            .Where(x => query.PinCodes is [] || query.PinCodes.Contains(x.Code));
    }
}