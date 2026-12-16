namespace Labwork5.Application.Contracts.History.Models.AccountOperations;

public sealed record ViewHistoryDto(Guid OperationId, ulong AccountId, DateTime Time)
    : AccountOperationDto(OperationId, AccountId, Time);