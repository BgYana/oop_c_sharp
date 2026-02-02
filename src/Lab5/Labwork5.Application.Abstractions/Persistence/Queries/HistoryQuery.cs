using Labwork5.Domain.Accounts;
using SourceKit.Generators.Builder.Annotations;

namespace Labwork5.Abstractions.Persistence.Queries;

[GenerateBuilder]
public sealed partial record HistoryQuery(Guid[] Ids, AccountId[] AccountIds);