using Labwork5.Domain.Accounts;
using Labwork5.Domain.ValueObjects;

namespace Labwork5.Domain.History;

public record Withdraw(Guid OperationId, AccountId AccountId, DateTime Time, Amount Amount)
    : AccountOperation(OperationId, AccountId, Time);