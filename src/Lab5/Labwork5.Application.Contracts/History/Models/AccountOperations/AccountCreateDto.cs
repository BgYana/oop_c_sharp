namespace Labwork5.Application.Contracts.History.Models.AccountOperations;

public sealed record AccountCreateDto(Guid OperationId, ulong AccountId, DateTime Time)
    : AccountOperationDto(OperationId, AccountId, Time);