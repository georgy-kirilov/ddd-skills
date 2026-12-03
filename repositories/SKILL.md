---
name: repositories
description: Conventions for aggregate repositories, loading and persistence.
---

# Repositories

## Declaration

- Define repository interfaces in the domain layer.
- Implement repositories in the infrastructure layer.
- Define one repository per aggregate root where needed.
- Name interfaces `I{AggregateName}Repository`.
- Use dedicated aggregate interfaces and strongly typed identifiers.
- Do not introduce generic repositories or common repository interfaces.
- Do not access repositories from entities or factories.

## Naming and signatures

- Name aggregate loading methods `Load`.
- Use `Add` and `Remove` for aggregate lifecycle operations.
- Do not append the `Async` suffix to method names.
- Accept `CancellationToken` as the last parameter of asynchronous methods.
- Determine missing-aggregate behavior according to the specific use case.

## Aggregate loading

- Load complete aggregates, including constituent entities.
- Use tracked queries for aggregate loading.
- Do not use lazy loading.
- Do not expose `IQueryable<T>` or persistence-specific types.
- Do not accept arbitrary include expressions or loading options.
- Encapsulate aggregate hydration within repository implementations.
- Keep read-only queries and projections in separate application-layer query interfaces.

## Partial loading

- Allow partial aggregate loading only for justified performance requirements.
- Require explicit approval, documentation and thorough testing.
- Use dedicated, operation-specific loading methods.
- Ensure omitted state cannot compromise aggregate invariants.
- Account for EF Core navigation fixup when using filtered includes.

## Persistence

- Keep `Add` and `Remove` synchronous unless they require I/O.
- Rely on change tracking for aggregate updates.
- Do not introduce `Update` or `Save` methods.
- Do not commit changes or manage transactions within repositories.
- Delegate transaction scope and persistence commits to the unit of work, coordinated by the application layer.
- Share the same persistence context across repositories participating in a unit of work.

## Example

```csharp
public interface ITeamRepository
{
    Task<ITeam?> Load(
        TeamId id,
        CancellationToken cancellationToken);

    void Add(ITeam team);

    void Remove(ITeam team);
}
```
