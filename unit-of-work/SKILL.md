---
name: unit-of-work
description: Conventions for persistence coordination, transaction management and unit of work lifecycle.
---

# Unit of work

## Declaration

- Define `IUnitOfWork` in the application layer.
- Implement it in the infrastructure layer.
- Register the implementation as scoped.
- Share the persistence context with participating repositories.
- Coordinate persistence and transaction boundaries in the application layer.

## Contract

```csharp
public interface IUnitOfWork
{
    Task BeginTransaction(CancellationToken cancellationToken);

    Task CommitTransaction(CancellationToken cancellationToken);

    Task<int> SaveChanges(CancellationToken cancellationToken);
}
```

## Persistence

- Allow `SaveChanges` without an explicit transaction.
- Allow multiple `SaveChanges` calls within an explicit transaction.
- Do not commit an active explicit transaction during `SaveChanges`.

## Transactions

- Do not allow nested transactions.
- Throw `InvalidOperationException` when beginning an already active transaction or committing without one.
- Do not implicitly save changes during `CommitTransaction`.
- Dispose of the transaction after a successful commit.

## Disposal and rollback

- Implement `IAsyncDisposable` on the concrete unit of work.
- Roll back uncommitted transactions upon disposal.
- Do not reuse the unit of work after a failed or abandoned transaction.
- Introduce explicit rollback methods only when justified by a concrete use case.
