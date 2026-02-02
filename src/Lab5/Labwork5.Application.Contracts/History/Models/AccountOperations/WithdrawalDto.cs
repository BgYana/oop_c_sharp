namespace Labwork5.Application.Contracts.History.Models.AccountOperations;

public sealed record WithdrawalDto(Guid OperationId, ulong AccountId, DateTime Time, decimal Amount)
    : AccountOperationDto(OperationId, AccountId, Time);