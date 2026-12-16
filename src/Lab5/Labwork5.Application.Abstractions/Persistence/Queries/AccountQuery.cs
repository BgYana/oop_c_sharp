using Labwork5.Domain.Accounts;
using Labwork5.Domain.ValueObjects;
using SourceKit.Generators.Builder.Annotations;

namespace Labwork5.Abstractions.Persistence.Queries;

[GenerateBuilder]
public sealed partial record AccountQuery(AccountId[] Ids, AccountNumber[] Numbers, PinCode[] PinCodes);
