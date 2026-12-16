namespace Labwork5.Application.Contracts.History.Models.AccountOperations;

public abstract record AccountOperationDto(Guid OperationId, ulong AccountId, DateTime Time);
