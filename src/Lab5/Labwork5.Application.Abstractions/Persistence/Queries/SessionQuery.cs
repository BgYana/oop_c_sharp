using SourceKit.Generators.Builder.Annotations;

namespace Labwork5.Abstractions.Persistence.Queries;

[GenerateBuilder]
public sealed partial record SessionQuery(Guid[] Ids);