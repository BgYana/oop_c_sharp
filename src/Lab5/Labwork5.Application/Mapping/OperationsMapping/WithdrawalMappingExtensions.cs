using Labwork5.Application.Contracts.History.Models.AccountOperations;
using Labwork5.Domain.History;

namespace Labwork5.Application.Mapping.OperationsMapping;

public static class WithdrawalMappingExtensions
{
    public static WithdrawalDto MapToDto(this Withdraw operation)
    {
        return new WithdrawalDto(operation.OperationId, operation.AccountId.Value, operation.Time, operation.Amount.Value);
    }
}