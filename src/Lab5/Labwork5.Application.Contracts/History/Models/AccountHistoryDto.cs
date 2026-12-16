using Labwork5.Application.Contracts.History.Models.AccountOperations;

namespace Labwork5.Application.Contracts.History.Models;

public sealed record AccountHistoryDto(IEnumerable<AccountOperationDto> Operations);