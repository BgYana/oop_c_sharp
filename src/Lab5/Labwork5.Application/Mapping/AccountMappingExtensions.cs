using Labwork5.Application.Contracts.Accounts.Models;
using Labwork5.Domain.Accounts;

namespace Labwork5.Application.Mapping;

public static class AccountMappingExtensions
{
    public static AccountDto MapToDto(this Account account)
    {
        return new AccountDto(account.Id.Value, account.Number.Value, account.Balance.Value);
    }
}