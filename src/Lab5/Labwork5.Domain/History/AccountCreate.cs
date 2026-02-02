using Labwork5.Domain.Accounts;

namespace Labwork5.Domain.History;

public record AccountCreate(Guid OperationId, AccountId AccountId, DateTime Time)
    : AccountOperation(OperationId, AccountId, Time);