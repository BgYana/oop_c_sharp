namespace Labwork5.Domain.Accounts;

public readonly record struct AccountId(ulong Value)
{
    public static readonly AccountId Default = new(0);
}