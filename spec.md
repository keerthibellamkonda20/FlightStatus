# Flight Status Specification

## Assumptions

- The system uses deterministic stub providers only. No live flight APIs, credentials, or external network calls are used.
- `flightNumber` is treated case-insensitively and normalised to upper case.
- `date` must be supplied in `yyyy-MM-dd` format and must parse as a valid date.
- If both providers return usable data, the response with the later `lastUpdatedUtc` is selected.
- If a provider fails, the API logs the failure and continues with the remaining provider result.
- If neither provider returns a usable result, the API returns a successful `Unknown` result with a user-readable message.
- On-time means the provider status indicates normal operation or available actual times are within 15 minutes of schedule.
- Delayed means the provider status indicates delay or available actual times are more than 15 minutes after schedule.

## Unified Status Enum

```csharp
public enum UnifiedFlightStatus
{
    OnTime,
    Delayed,
    Cancelled,
    Diverted,
    Unknown
}
```

## API Result Model

```csharp
public sealed record FlightStatusResult(
    string FlightNumber,
    DateOnly Date,
    UnifiedFlightStatus Status,
    string Provider,
    DateTimeOffset? ScheduledDepartureUtc,
    DateTimeOffset? ActualDepartureUtc,
    DateTimeOffset? ScheduledArrivalUtc,
    DateTimeOffset? ActualArrivalUtc,
    string? Terminal,
    string? Gate,
    string? DelayReason,
    DateTimeOffset? LastUpdatedUtc,
    string Message);
```

## Provider Contract

```csharp
public interface IFlightStatusProvider
{
    string Name { get; }

    Task<ProviderFlightStatus?> GetStatusAsync(
        string flightNumber,
        DateOnly date,
        CancellationToken cancellationToken);
}
```

## Internal Provider Model

```csharp
public sealed record ProviderFlightStatus(
    string ProviderName,
    string FlightNumber,
    DateOnly Date,
    string RawStatus,
    DateTimeOffset? ScheduledDepartureUtc,
    DateTimeOffset? ActualDepartureUtc,
    DateTimeOffset? ScheduledArrivalUtc,
    DateTimeOffset? ActualArrivalUtc,
    string? Terminal,
    string? Gate,
    string? DelayReason,
    DateTimeOffset LastUpdatedUtc);
```

## Normalisation Rules

| Provider vocabulary | Unified status |
| --- | --- |
| `ON_TIME`, `ARRIVED`, `SCHEDULED`, `OK`, `ONTIME` | `OnTime` |
| `DELAYED`, `LATE`, `RUNNING_LATE` | `Delayed` |
| `CANCELLED`, `CANCELED`, `CNCL` | `Cancelled` |
| `DIVERTED`, `REROUTED` | `Diverted` |
| Null, empty, or unmapped values | `Unknown` |

If the vocabulary maps to `OnTime` but actual departure or arrival is more than 15 minutes later than scheduled, the normalised status becomes `Delayed`.
