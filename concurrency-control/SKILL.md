---
name: concurrency-control
description: Conventions for aggregate concurrency tokens and their lifecycle.
---

# Concurrency control

- Declare a public `ConcurrencyToken` property with `private set` on every aggregate root.
- Default to `Guid` unless explicitly required otherwise.
- Generate Guid-based tokens using `Guid.NewGuid()`.
- Initialize the token during aggregate creation.
- Declare a private parameterless `RenewConcurrencyToken()` method.
- Renew the token exactly once after every successful state-mutating aggregate operation, including mutations of constituent entities.
- Do not renew the token during read-only, failed or no-op operations.
- Expose `RenewConcurrencyToken()` publicly and through the aggregate root's interface only when explicitly required for cross-aggregate concurrency control.
