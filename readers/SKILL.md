---
name: readers
description: Conventions for read-only data access, projections and data acquisition.
---

# Readers

## Declaration

- Define reader interfaces and projection types in the application layer.
- Implement readers in the infrastructure layer.
- Name interfaces `I{ConceptName}Reader`.
- Name implementations `{ConceptName}Reader`.
- Do not introduce generic reader interfaces.
- Do not restrict readers to aggregate boundaries.
- Keep use-case-specific reader interfaces and projection types in the same folder as their consuming use case.
- Move shared readers and projections to the nearest common feature scope.

## Naming and signatures

- Use descriptive, purpose-specific method names.
- Do not append the `Async` suffix to method names.
- Accept `CancellationToken` as the last parameter of asynchronous methods.
- Do not expose `IQueryable<T>` or persistence-specific types.
- Do not return mutable domain entities.

## Projection types

- Declare as non-positional `public sealed record` types.
- Declare all properties using `public required` and `init`, including nullable properties.
- Use existing domain types where semantically appropriate.
- Use primitives for values without dedicated domain types.
- Do not introduce value objects solely for projections.
- Keep projections free of business behavior.
- Avoid redundant `Dto`, `Response` or `Projection` suffixes.
- Reuse projection types only when semantically equivalent.

## Domain interaction

- Use readers for read operations and application-level data acquisition.
- Pass relevant projected values explicitly to domain methods and factories.
- Keep the domain independent of reader interfaces and projection types.

## Implementation

- Use no-tracking queries.
- Project directly into result types using `Select()`.
- Retrieve only the data required by the use case.
- Perform filtering, sorting, aggregation and pagination in the database whenever possible.
- Avoid loading complete entities or aggregates.
- Avoid `Include()` when direct projection is sufficient.
- Materialize results within reader implementations.
- Do not mutate state or persist changes.

## Example

```csharp
public interface IPlayerRegistrationReader
{
    Task<PlayerRegistrationData?> GetRegistrationData(
        PlayerId playerId,
        CancellationToken cancellationToken);
}

public sealed record PlayerRegistrationData
{
    public required DateOnly BirthDate { get; init; }

    public required bool HasActiveRegistration { get; init; }
}
```
