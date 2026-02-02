using Labwork5.Application.Contracts.Accounts.Operations;

namespace Labwork5.Application.Contracts.Accounts;

public interface IAccountService
{
    CreateAccount.Response CreateAccount(CreateAccount.Request request);

    Deposit.Response Deposit(Deposit.Request request);

    Withdraw.Response Withdraw(Withdraw.Request request);

    ViewHistory.Response ViewHistory(ViewHistory.Request request);

    ViewOperation.Response ViewOperation(ViewOperation.Request request); // добавить в контроллер
}