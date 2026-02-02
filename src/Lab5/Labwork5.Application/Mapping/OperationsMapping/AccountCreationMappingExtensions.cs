using Labwork5.Application.Contracts.History.Models.AccountOperations;
using Labwork5.Domain.History;

namespace Labwork5.Application.Mapping.OperationsMapping;

public static class AccountCreationMappingExtensions
{
    public static AccountCreateDto MapToDto(this AccountCreate operation)
    {
        return new AccountCreateDto(operation.OperationId, operation.AccountId.Value, operation.Time);
    }
}