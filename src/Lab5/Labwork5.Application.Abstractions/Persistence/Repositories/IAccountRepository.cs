using Labwork5.Domain.Accounts;
using AccountQuery = Labwork5.Abstractions.Persistence.Queries.AccountQuery;

namespace Labwork5.Abstractions.Persistence.Repositories;

public interface IAccountRepository
{
    Account Add(Account account);

    IEnumerable<Account> Query(AccountQuery query);
}