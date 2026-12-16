using Labwork5.Application.Contracts.History.Models.AccountOperations;
using Labwork5.Domain.History;

namespace Labwork5.Application.Mapping.OperationsMapping;

public static class HistoryViewingMappingExtensions
{
    public static ViewHistoryDto MapToDto(this ViewHistory operation)
    {
        return new ViewHistoryDto(operation.OperationId, operation.AccountId.Value, operation.Time);
    }
}