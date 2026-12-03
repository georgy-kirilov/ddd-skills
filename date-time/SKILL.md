---
name: date-time
description: Conventions for date and time types, UTC timestamps and time acquisition.
---

# Date and time

## Types

- Use `DateTimeOffset` for timestamps.
- Use `DateOnly` for calendar dates.
- Use `TimeOnly` for times of day.
- Use `TimeSpan` for durations.
- Do not use `DateTime` unless explicitly required.

## UTC conventions

- Represent all timestamps in UTC.
- Normalize external timestamps at application boundaries.
- Assume timestamps received by the domain are already in UTC.
- Do not validate or normalize UTC offsets within the domain.

## Time acquisition

- Do not access the system clock directly within the domain.
- Obtain the current timestamp through `ITimeProvider.GetUtcNow()` in the application layer.
- Pass required timestamps explicitly to domain methods and factories.

## Naming

- Name current UTC timestamp parameters `utcNow`.
- Use domain-specific names for all other timestamps.
- Use the `At` suffix where semantically appropriate.
- Do not append `Utc` to domain-specific timestamp names.

## Time zones

- Use IANA time zone identifiers.
- Perform time zone conversions explicitly.
- Do not depend on the system's local time zone.
