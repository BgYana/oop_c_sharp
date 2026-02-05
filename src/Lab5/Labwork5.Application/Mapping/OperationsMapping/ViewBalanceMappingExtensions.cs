using Labwork5.Application.Contracts.History.Models.AccountOperations;
using Labwork5.Domain.History;

namespace Labwork5.Application.Mapping.OperationsMapping;

public static class ViewBalanceMappingExtensions
{
    public static ViewBalanceDto MapToDto(this ViewBalance operation)
    {
        return new ViewBalanceDto(operation.OperationId, operation.AccountId.Value, operation.Time);
    }
}