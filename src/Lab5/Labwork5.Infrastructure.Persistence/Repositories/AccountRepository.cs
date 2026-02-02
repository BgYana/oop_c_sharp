using Labwork5.Abstractions.Persistence.Repositories;
using Labwork5.Domain.Accounts;
using AccountQuery = Labwork5.Abstractions.Persistence.Queries.AccountQuery;

namespace Labwork5.Infrastructure.Persistence.Repositories;

internal class AccountRepository : IAccountRepository
{
    private readonly Dictionary<AccountId, Account> _values = [];

    public Account Add(Account account)
    {
        account = new Account(new AccountId((ulong)(_values.Count + 1)), account.Code, account.Number);
        _values.Add(account.Id, account);

        return account;
    }

    public IEnumerable<Account> Query(AccountQuery query)
    {
        return _values.Values
            .Where(x => query.Ids is [] || query.Ids.Contains(x.Id))
            .Where(x => query.Numbers is [] || query.Numbers.Contains(x.Number))
            .Where(x => query.PinCodes is [] || query.PinCodes.Contains(x.Code));
    }
}