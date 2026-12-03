---
name: collections
description: Conventions for declaring, querying and mutating domain collections.
---

# Collections

## Declaration

- Default to `List<T>`.
- Use alternative collection types only when justified by domain semantics or performance requirements.
- Declare backing fields as `private readonly`.
- Use plural, domain-specific camelCase names without prefixes.
- Initialize empty collections using `[]`.
- Mutate existing collections rather than replacing them.
- Keep persistence configuration outside the domain.

## Element lookup

- Use `Any()` for existence checks.
- Use `Single()` or `SingleOrDefault()` when exactly one element is expected, depending on whether absence is permitted.
- Use `First()` or `FirstOrDefault()` only when selecting the first matching element is intentional.
- Enforce domain-specific uniqueness explicitly.

## Mutation

- Use `Add()` and `Remove()` for constituent entity creation and removal.
- Mutate existing entities through their domain methods.
- Preserve entity instances and identifiers during updates.
- Validate collection-wide invariants before mutation.
- Materialize affected elements before structurally modifying a collection during iteration.
- Use `Clear()` only when removing all elements is the intended operation.

## Bulk operations

- Materialize incoming sequences when multiple enumeration is required.
- Validate the entire operation before applying mutations.
- Check uniqueness against both existing and incoming elements.
- Prefer LINQ for querying and explicit `foreach` loops for mutation.
- Do not use LINQ for side effects.
- Do not rely on implicit collection ordering.
- Apply explicit ordering when required by domain semantics.
- Avoid generic collection synchronization helpers.
