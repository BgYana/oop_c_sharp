using Labwork5.Application.Contracts.Accounts.Operations;

namespace Labwork5.Application.Contracts.Accounts;

public interface IAccountService
{
    CreateAccountOperation.Response CreateAccount(CreateAccountOperation.Request request);

    DepositOperation.Response Deposit(DepositOperation.Request request);

    WithdrawOperation.Response Withdraw(WithdrawOperation.Request request);

    ViewHistoryOperation.Response ViewHistory(ViewHistoryOperation.Request request);

    ViewOperation.Response ViewOperation(ViewOperation.Request request); // добавить в контроллер
}