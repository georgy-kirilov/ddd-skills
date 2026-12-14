---
name: entities
description: Conventions for defining, constructing and encapsulating entities and aggregate roots.
---

# Entities

## Shared conventions

- Declare as `public sealed class`.
- Use singular, domain-specific nouns.
- Do not use base classes, inheritance or common interfaces.
- Declare a private parameterless constructor.
- Declare immutable properties using `public required` and `init`.
- Declare mutable properties using `public` and `private set`.
- Do not use `required` on mutable properties.
- Initialize mutable properties during factory construction.
- Enforce invariants concerning the entity's own state.
- Keep all entity and factory methods synchronous.

## Non-root entities

- Construct through an `internal static Create` method.
- Declare domain behavior methods as `internal`.
- Do not implement interfaces.
- Allow creation and state mutation only through the owning aggregate root.
- Delegate aggregate-wide invariants to the aggregate root.

## Aggregate roots

- Implement a dedicated `I{EntityName}` interface.
- Expose domain behavior through that interface.
- Define a dedicated `I{EntityName}Factory` interface.
- Implement the factory as a nested `internal sealed class Factory`.
- Return the aggregate root's interface from factory methods.
- Enforce aggregate-wide invariants.
- Control the creation, mutation and removal of constituent entities.
- Interact with aggregate roots and their factories through their respective interfaces in the application layer.

## Encapsulation

- Keep constituent entity collections private.
- Do not expose mutable constituent entity instances, directly or through read-only collections.
- Expose immutable snapshots only when external access to constituent state is required.
- Introduce query methods and state accessors only when justified by a concrete use case.

## Data access

- Load aggregate roots through repositories for state mutation.
- Do not load non-root entities independently for state mutation.
- Allow read-only queries and projections without loading the aggregate.

## File organization

- Keep types belonging exclusively to the same aggregate in the same folder and namespace.
- Keep the entity implementation in a single file by default.
- Split implementations using `partial` only when explicitly required.
- Keep all entity properties, instance fields and constructors in the main `{EntityName}.cs` file.
- Keep general error definitions in the main file.
- Organize additional partial files by domain operation, not member category.
- Name operation-specific files `{EntityName}.{OperationName}.cs`.
- Keep methods, nested input types, operation-specific errors and exclusive helper methods together.
- Group closely related operations where appropriate.
- Preserve accessibility and encapsulation when splitting implementations.

## References

- When implementing non-root entities, consult [entity.cs](references/entity.cs).
- When implementing aggregate roots, consult [aggregate-root.cs](references/aggregate-root.cs).
