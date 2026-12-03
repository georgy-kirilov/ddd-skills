---
name: entity-identifiers
description: Conventions for defining, generating and referencing strongly typed entity identifiers.
---

# Entity identifiers

- Always use dedicated identifier types instead of primitives.
- Declare as positional `public readonly record struct`.
- Name the type `{EntityName}Id` and its underlying property `Value`.
- Default to `Guid` unless explicitly required otherwise.
- Generate GUIDs using `Guid.CreateVersion7()`.
- Do not add custom members unless explicitly required.
- Name an entity's own identifier `Id`.
- Name references to other entities `{EntityName}Id`.
- Use role-specific prefixes when multiple references target the same entity type.

## Example

```csharp
public readonly record struct ProfileId(Guid Value);
```
