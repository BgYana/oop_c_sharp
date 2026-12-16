namespace Labwork5.Application.Contracts.History.Models.AccountOperations;

public record ViewBalanceDto(Guid OperationId, ulong AccountId, DateTime Time)
    : AccountOperationDto(OperationId, AccountId, Time);