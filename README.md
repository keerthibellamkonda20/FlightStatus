# Flight Status Case Study

## Overview

This submission implements the SkyRoute Flight Status lookup feature as a small full-stack application:

- `.NET 8 Minimal API` backend
- `IFlightStatusProvider` abstraction with deterministic `AeroTrack` and `QuickFlight` stubs
- Provider response normalisation into a unified status model
- Latest `lastUpdatedUtc` provider selection rule
- Graceful provider failure handling with logging
- xUnit tests for normalisation and provider selection behaviour
- Angular frontend source for searching and displaying status results

## Folder Structure

```text
submissions/keerthi/UseCase/
+-- README.md
+-- spec.md
+-- FlightStatus.Api/
+-- FlightStatus.Tests/
+-- flight-status-ui/
+-- prompts.md
+-- reflection.md
```

## Assumptions

- Providers are deterministic stubs and do not call real APIs.
- Flight numbers are normalised to upper case.
- The endpoint requires both `flightNumber` and `date`.
- `date` must be in `yyyy-MM-dd` format.
- When both providers return a result, the latest `lastUpdatedUtc` wins even if the older provider has richer fields.
- If one provider fails, the API logs the warning and returns the other provider result when available.
- If no provider returns a result, the API returns `Unknown` with an explanatory message.

## Backend Setup

Prerequisite: .NET 8 SDK.

From `submissions/keerthi/UseCase`:

```powershell
dotnet restore
dotnet test
dotnet run --project FlightStatus.Api
```

The API runs on:

```text
http://localhost:5000
```

Example requests:

```text
GET http://localhost:5000/flights/status?flightNumber=SR101&date=2026-06-29
GET http://localhost:5000/flights/status?flightNumber=SR202&date=2026-06-29
GET http://localhost:5000/flights/status?flightNumber=SR303&date=2026-06-29
GET http://localhost:5000/flights/status?flightNumber=SR404&date=2026-06-29
GET http://localhost:5000/flights/status?flightNumber=SR500&date=2026-06-29
GET http://localhost:5000/flights/status?flightNumber=SR000&date=2026-06-29
```

## Frontend Setup

Prerequisites: Node.js and Angular CLI.

From `submissions/keerthi/UseCase/flight-status-ui`:

```powershell
npm install
npm start
```

The UI calls the API at `http://localhost:5000`.

## Architecture Decisions

The endpoint is intentionally thin. It validates input, parses the date, and delegates to `IFlightStatusResolver`.

Provider-specific logic is isolated behind `IFlightStatusProvider`, so the API endpoint does not reference `AeroTrackProvider` or `QuickFlightProvider` directly. Providers are registered through dependency injection.

Normalisation is implemented in `FlightStatusNormalizer`, separate from provider selection. This keeps vocabulary mapping and delay-threshold logic testable without running the web app.

Provider selection and failure handling live in `FlightStatusResolver`. It catches provider exceptions, logs warnings, keeps successful results, chooses the latest update, and returns `Unknown` when there are no usable results.

## Test Coverage

The xUnit test project covers:

- provider vocabulary mapping to unified enum values
- `OnTime` becoming `Delayed` when actual time is more than 15 minutes late
- selecting the provider with the later `lastUpdatedUtc`
- continuing when one provider throws an exception
- returning `Unknown` when no provider has data

## AI / Copilot Usage

AI assistance was used to interpret the brief, design the model, draft implementation structure, generate focused tests, and produce documentation. Significant prompts and accepted/rejected outputs are recorded in `prompts.md`.

No live secrets, real API credentials, or real flight provider calls are included.
