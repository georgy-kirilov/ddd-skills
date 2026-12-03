---
name: domain-behavior
description: Conventions for defining domain operations, inputs, validation and state mutation.
---

# Domain behavior

## Naming

- Use verb-based, domain-specific method names.
- Express business intent rather than implementation details.
- Use `Set` and `Update` when they accurately describe the operation.
- Name boolean query methods using prefixes such as `Is`, `Has` and `Can`.
- Allow technical method names where justified.

## Parameters

- Prefer individual, strongly typed parameters.
- Introduce dedicated input types when justified by complexity or semantic cohesion.
- Keep execution context parameters separate from business inputs.
- Avoid arbitrary parameter count limits.

## Input types

- Declare as nested `public sealed record` types within the owning entity.
- Name them `{MethodName}Input`.
- Use non-positional record syntax.
- Declare all properties using `public required` and `init`, including nullable properties.
- Treat input types as immutable data carriers.
- Perform business validation within the receiving method.
- Reuse input types only when semantically equivalent.

## Validation and mutation

- Use early-exit guard clauses.
- Avoid unnecessary conditional nesting.
- Perform potentially failing validations and computations before mutating state.
- Ensure failed operations leave the aggregate unchanged.

## Idempotency

- Determine idempotency based on business requirements and the broader application use case.
- Return early when repeated execution is permitted and no state change is necessary.
- Throw domain exceptions when repeated execution violates business requirements.
- Do not modify state, metadata or concurrency tokens during no-op operations.

## Return values

- Default to `void` for state-mutating operations.
- Return values only when the caller requires a meaningful result.
- Return dedicated identifiers for newly created constituent entities when needed.
- Do not return mutable constituent entities.
- Do not return success indicators when failure is communicated through exceptions.
- Return strongly typed values from query methods.

## Operation granularity

- Model each public domain operation around a cohesive business use case.
- Encapsulate all related state changes within the operation.
- Coordinate constituent entity operations within the aggregate root.
- Do not require callers to coordinate multiple methods to preserve invariants.
- Prefer private helpers over composing public state-mutating operations.
- Extract shared behavior when it improves readability or eliminates meaningful duplication.
- Avoid unnecessary helper methods.
- Declare operation members in order: method, input type, operation-specific errors.

## References

- When implementing domain operations with dedicated inputs, consult [configure.cs](references/configure.cs).
