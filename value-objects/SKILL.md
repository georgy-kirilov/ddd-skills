---
name: value-objects
description: Conventions for defining, constructing and using immutable value objects.
---

# Value objects

## Introduction

- Introduce value objects for domain-specific validation, behavior, structural composition or meaningful type safety.
- Do not wrap primitives solely for consistency.
- Reuse semantically equivalent domain types.
- Use nullability to represent optional values rather than artificial empty or default instances.

## Declaration

- Default to `public sealed record`.
- Use `public readonly record struct` only when justified by potential performance benefits or explicitly required.

## Construction and state

- Declare a private parameterized constructor accepting all instance state.
- Expose state through public get-only properties.
- Construct instances through a public static `Create` method.
- Perform validation and normalization within the factory method.
- Restrict constructors to state assignment.
- Name the underlying property of single-value objects `Value`.
- Use domain-specific property names for composite value objects.

## Equality

- Rely on compiler-generated value equality.
- Do not customize equality unless domain semantics require it.

## Behavior

- Encapsulate behavior concerning the value object's own state.
- Keep all methods synchronous.
- Never mutate existing instances.
- Construct transformed values through the `Create` method.
- Prefer named methods over operator overloads.
- Access underlying values directly through their properties.
- Introduce operators and conversions only when justified by a concrete use case or explicitly required.

## Predefined values

- Introduce predefined instances only when semantically meaningful or justified by recurring usage.
- Declare them as `public static readonly` fields.
- Initialize them through the `Create` method.

## References

- When implementing single-value objects, consult [single-value.cs](references/single-value.cs).
- When implementing composite value objects, consult [composite-value.cs](references/composite-value.cs).
