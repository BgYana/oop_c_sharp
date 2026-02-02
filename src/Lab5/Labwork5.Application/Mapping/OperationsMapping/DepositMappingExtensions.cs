using Labwork5.Application.Contracts.History.Models.AccountOperations;
using Labwork5.Domain.History;

namespace Labwork5.Application.Mapping.OperationsMapping;

public static class DepositMappingExtensions
{
    public static DepositDto MapToDto(this Deposit operation)
    {
        return new DepositDto(operation.OperationId, operation.AccountId.Value, operation.Time, operation.Amount.Value);
    }
}