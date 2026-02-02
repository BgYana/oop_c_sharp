using Labwork5.Domain.Accounts;

namespace Labwork5.Domain.History;

public abstract record AccountOperation(Guid OperationId,  AccountId AccountId, DateTime Time);