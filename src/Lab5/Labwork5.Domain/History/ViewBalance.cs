using Labwork5.Domain.Accounts;

namespace Labwork5.Domain.History;

public record ViewBalance(Guid OperationId, AccountId AccountId, DateTime Time)
    : AccountOperation(OperationId, AccountId, Time);