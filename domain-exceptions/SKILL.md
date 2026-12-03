---
name: domain-exceptions
description: Conventions for domain exceptions, error definitions, codes, messages and parameters.
---

# Domain exceptions

## Exception types

- Use `DomainException` for expected business and application-level rejections.
- Use `DomainFaultException` for unexpected inconsistencies or failed internal assumptions.
- Use both exception types in the domain and application layers.
- Do not introduce separate application exception types.
- Support optional inner exceptions only in `DomainFaultException`.
- Introduce additional exception types only when justified.

## Error definitions

- Declare `DomainError` as a positional `public readonly record struct`.
- Include `int Code` and `string MessageTemplate` properties.
- Declare predefined errors as `public static readonly` fields.
- Keep error definitions independent of exception types, HTTP status codes and logging severity.

## Error codes

- Use four-digit integer codes.
- Reserve the first two digits (10–99) for the domain area and the last two (01–99) for the specific error.
- Maintain an explicit allocation of error code ranges.
- Assign codes explicitly using integer literals.
- Ensure codes are globally unique across all layers.
- Never change or reuse published codes.
- Enforce uniqueness and range validity through automated tests.

## Messages and parameters

- Use concise, human-readable messages in sentence case.
- Use named placeholders when contextual information improves the message.
- Supply occurrence-specific parameters through optional anonymous objects.
- Use descriptive, domain-specific parameter names.
- Expose underlying primitive values rather than domain objects.
- Resolve placeholders through case-sensitive parameter property matching.
- Allow parameters not referenced in the message template.
- Treat braces exclusively as placeholder delimiters.
- Throw `InvalidOperationException` for malformed or unresolved placeholders.
- Do not support escaped braces, nested placeholders or format specifiers.
- Use culture-invariant parameter formatting.
- Render null parameter values as empty strings.
- Use `GeneratedRegex` for placeholder matching.

## Error organization

- Declare general domain errors within a nested `public static class Errors`.
- Declare operation-specific domain errors within nested `public static class {MethodName}Errors` classes.
- Declare application handler errors within a single nested `public static class Errors`.
- Classify errors by semantic ownership rather than usage frequency.
- Reuse semantically equivalent error definitions.
- Avoid redundant entity or operation prefixes in error names.
- Introduce error classes only when needed.

## Exception handling

- Return structured, client-safe errors through the API.
- Do not log `DomainException` by default.
- Log `DomainFaultException` with its stack trace and relevant diagnostic context.
- Default to HTTP 4xx for `DomainException` and HTTP 500 for `DomainFaultException`.
- Never expose sensitive or internal diagnostic information through API responses.
- Keep logging and HTTP response mapping outside the domain.

## Implementation

- Follow the canonical implementations below.
- Reuse existing implementations that conform to these conventions.
- Do not introduce alternative exception or message rendering mechanisms.

### Assets

- [DomainError.cs](assets/DomainError.cs)
- [DomainExceptionBase.cs](assets/DomainExceptionBase.cs)
- [DomainException.cs](assets/DomainException.cs)
- [DomainFaultException.cs](assets/DomainFaultException.cs)
- [ErrorMessageRenderer.cs](assets/ErrorMessageRenderer.cs)

## References

- When defining errors or throwing domain exceptions, consult [examples.cs](references/examples.cs).
