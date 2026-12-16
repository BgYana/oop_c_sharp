using Labwork5.Domain.ValueObjects;

namespace Labwork5.Domain.Accounts;

public sealed class Account
{
    public Account(AccountId id, PinCode code, AccountNumber number)
    {
        Id = id;
        Code = code;
        Number = number;
    }

    public PinCode Code { get; }

    public Amount Balance { get; private set; }

    public AccountId Id { get; }

    public AccountNumber Number { get; }

    public OperationResult Withdraw(Amount amount)
    {
        if (amount.Value > Balance.Value)
        {
            return new OperationResult.Failure($"Insufficient funds on account {Id}");
        }

        Balance = new Amount(Balance.Value - amount.Value);
        return new OperationResult.Success();
    }

    public OperationResult Deposit(Amount amount)
    {
        Balance = new Amount(Balance.Value + amount.Value);
        return new OperationResult.Success();
    }
}