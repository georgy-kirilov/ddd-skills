---
name: application-use-cases
description: Conventions for organizing and implementing application use cases, commands, queries and handlers.
---

# Application use cases

## Organization

- Organize use cases by feature and operation.
- Define a dedicated command or query and its corresponding handler.
- Keep use-case-specific types, readers and dependencies in the same folder as their handler.
- Move shared components to the nearest common feature scope.
- Do not use mediators, generic handler interfaces or handler base classes.

## Handlers

- Declare as `public sealed class`.
- Name handlers `{CommandName}Handler` or `{QueryName}Handler`.
- Use primary constructors for dependency injection.
- Expose a single public `Handle` method.
- Do not append the `Async` suffix.
- Accept `CancellationToken` as the last parameter of asynchronous methods.

## Inputs

- Declare commands and queries as non-positional `public sealed record` types.
- Declare all properties using `public required` and `init`, including nullable properties.
- Use existing domain types where semantically appropriate.

## Orchestration

- Keep handlers focused on application orchestration.
- Delegate business rules and invariants to the domain.
- Perform application-specific validation within handlers.
- Use repositories for aggregate loading and readers for read-only data acquisition.
- Acquire external data before invoking the domain operations that require it.
- Pass required data explicitly to domain methods and factories.
- Obtain `utcNow` once per use case when needed.
- Prefer one `SaveChanges` call per command.
- Introduce explicit transactions only when required.
- Do not persist changes within query handlers.
- Do not catch domain exceptions unless recovery or translation is required.

## Errors

- Use `DomainException` and `DomainFaultException` for application-level failures.
- Declare handler-specific errors within a single nested `public static class Errors`.
- Follow the `domain-exceptions` skill.

## Aggregate coordination

- Prefer mutating a single aggregate per command.
- Allow multiple aggregate mutations when required by business requirements.
- Coordinate cross-aggregate operations in the application layer.
- Keep aggregates independent of other aggregate instances.
- Reference other aggregates through their identifiers.
- Persist related aggregate mutations atomically when consistency requires it.
- Account for potentially stale data under concurrent execution.
- Introduce additional concurrency controls when required by cross-aggregate invariants.

## Return values

- Use `Task` for operations without a meaningful result.
- Use `Task<TResult>` when a result is required.
- Prefer dedicated identifiers as results of creation commands.
- Introduce dedicated result types when multiple values must be returned.
- Apply projection type conventions to dedicated result types.
- Determine result nullability according to the use case.
- Do not return mutable domain entities.
- Do not introduce generic result wrappers or success indicators when failures are communicated through exceptions.
- Keep HTTP status codes, API contracts and serialization concerns outside handlers.

## Examples

### Command

```csharp
public sealed record RenameTeamCommand
{
    public required TeamId TeamId { get; init; }

    public required TeamName Name { get; init; }
}

public sealed class RenameTeamCommandHandler(
    ITeamRepository teamRepository,
    IUnitOfWork unitOfWork,
    ITimeProvider timeProvider)
{
    public async Task Handle(
        RenameTeamCommand command,
        CancellationToken cancellationToken)
    {
        var team = await teamRepository.Load(
            command.TeamId,
            cancellationToken);

        var utcNow = timeProvider.GetUtcNow();

        team.Rename(command.Name, utcNow);

        await unitOfWork.SaveChanges(cancellationToken);
    }
}
```

### Query

```csharp
public sealed record GetTeamDetailsQuery
{
    public required TeamId TeamId { get; init; }
}

public sealed class GetTeamDetailsQueryHandler(
    ITeamDetailsReader teamDetailsReader)
{
    public Task<TeamDetails?> Handle(
        GetTeamDetailsQuery query,
        CancellationToken cancellationToken)
    {
        return teamDetailsReader.GetDetails(
            query.TeamId,
            cancellationToken);
    }
}
```
