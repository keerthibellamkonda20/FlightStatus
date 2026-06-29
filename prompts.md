# Copilot / AI Prompt Log

This file captures the significant prompts used during the solution lifecycle. The intent was not to ask AI to build the application in one step, but to use Copilot Chat / Agent-style assistance phase by phase: analyse, design, scaffold, review, test, and document.

## Phase 1 - Requirements Analysis

**Prompt**

```text

Analyze the following flight status case study.

List:
1. Functional requirements
2. Non-functional requirements
3. Assumptions
4. Risks
5. Edge cases
6. Architecture implications
7. Suggested folder structure

Do not generate code.
Think step by step.
The output will be used as the basis for spec.md.
```

**Accepted**

- Used the functional and non-functional checklist to shape `spec.md`.
- Captured assumptions around deterministic stubs, no real credentials, date format, latest timestamp precedence, and graceful provider failure.
- Used the edge-case list to plan tests for missing inputs, unknown flights, provider failure, and conflicting provider responses.

**Modified Manually**

- Simplified the architecture to a Minimal API plus service/provider layers because the problem does not require a repository or database.
- Made the latest `lastUpdatedUtc` rule explicit because it is the highest-risk business rule.

**Rejected**

- Rejected suggestions involving persistence, background jobs, or external flight API integration because the brief requires deterministic stubs.

## Phase 2 - Architecture and Design

**Prompt**

```text
Design a clean architecture for this application.

Requirements:
- .NET 8 Minimal API
- Angular frontend
- Dependency Injection
- SOLID principles
- Service layer
- Provider pattern
- Repository not required
- ILogger for operational visibility
- Unit testing for business rules

Create the folder structure and explain responsibilities.
Do not generate implementation yet.
```

**Accepted**

- Adopted separation between endpoint, resolver service, normaliser, provider abstraction, provider stubs, and models.
- Kept providers behind `IFlightStatusProvider`.
- Kept the endpoint free of concrete provider references.

**Modified Manually**

- Named the orchestration class `FlightStatusResolver` and kept `FlightStatusNormalizer` separate so tests can target each responsibility directly.

**Rejected**

- Rejected controller-based API structure because the assignment specifically asks for .NET Minimal API.
- Rejected repository pattern because there is no persistence requirement.

## Phase 3 - Data Model Specification

**Prompt**

```text
Generate the domain and API models for the flight status application.

Include:
- FlightStatusResult
- ProviderFlightStatus
- UnifiedFlightStatus enum
- Provider contract shape

 .NET 8 naming conventions.
Include nullable fields for data that may not be available from QuickFlight.
Do not generate endpoint or provider implementation yet.
```

**Accepted**

- Used `UnifiedFlightStatus` with `OnTime`, `Delayed`, `Cancelled`, `Diverted`, and `Unknown`.
- Used nullable terminal, gate, delay reason, and actual-time fields because QuickFlight only returns minimal data.
- Documented the model first in `spec.md`.

**Modified Manually**

- Added a `Message` field to `FlightStatusResult` so `Unknown` and provider-selection decisions are user-readable.

**Rejected**

- Rejected provider-specific API result models because the UI should consume one normalised model.

## Phase 4 - Provider Interface

**Prompt**

```text
Generate interface IFlightStatusProvider.

Requirements:
- Async method
- CancellationToken support
- Provider name property
- Return nullable provider result
- Keep implementation out of the interface
- Follow SOLID principles
```

**Accepted**

- Added `Name`.
- Added `Task<ProviderFlightStatus?> GetStatusAsync(string flightNumber, DateOnly date, CancellationToken cancellationToken)`.
- Used nullable return to represent "provider has no usable result".

**Modified Manually**

- Kept the interface small because the case study only needs lookup by flight number and date.

**Rejected**

- Rejected a method returning provider-specific raw DTOs because that would leak provider vocabulary into the resolver.

## Phase 5 - Provider Stub Implementations

**Prompt**

```text
Generate AeroTrackProvider.

Requirements:
- Implements IFlightStatusProvider
- Deterministic hardcoded responses
- Full detail: status, scheduled and actual departure/arrival, terminal, gate, delay reason
- Include on-time, delayed, cancelled, and simulated provider failure cases
- Return Task
- Respect CancellationToken
```

**Prompt**

```text
Generate QuickFlightProvider.

Requirements:
- Implements IFlightStatusProvider
- Deterministic hardcoded responses
- Minimal detail only: status and scheduled times
- Use different provider vocabulary from AeroTrack
- Include diverted and one-provider-only scenarios
- No gate, terminal, or delay reason
- Return Task
- Respect CancellationToken
```

**Accepted**

- Used deterministic sample flights: `SR101`, `SR202`, `SR303`, `SR404`, and `SR500`.
- Included full AeroTrack fields and minimal QuickFlight fields.
- Included a simulated AeroTrack failure for `SR500` to prove graceful degradation.

**Modified Manually**

- Tuned timestamps so `SR202` demonstrates the rule that the later provider wins even if the earlier provider has richer data.

**Rejected**

- Rejected random response generation because evaluator and unit tests need repeatable behaviour.

## Phase 6 - Normalisation and Selection Logic

**Prompt**

```text
Generate the business logic for resolving flight status.

Responsibilities:
- Call all injected IFlightStatusProvider implementations
- Continue if one provider fails
- Log provider failures with ILogger
- Normalize provider status values into UnifiedFlightStatus
- Apply 15-minute delay threshold
- Select the result with the latest LastUpdatedUtc
- Return Unknown with a useful message if neither provider responds
- Use async and CancellationToken
- Follow SOLID principles

This is the most important class in the project.
```

**Accepted**

- Implemented `FlightStatusResolver` to orchestrate provider calls, failure handling, latest timestamp selection, and unknown fallback.
- Implemented `FlightStatusNormalizer` to isolate status vocabulary and delay-threshold rules.

**Modified Manually**

- Split normalisation from provider orchestration to make business rules easier to test.
- Ensured `OperationCanceledException` is not swallowed.

**Rejected**

- Rejected logic that prefers AeroTrack because it has more fields; the brief explicitly says latest `lastUpdatedUtc` wins.

## Phase 7 - Minimal API Endpoint

**Prompt**

```text
Generate a .NET 8 Minimal API endpoint.

Endpoint:
GET /flights/status?flightNumber={code}&date={yyyy-MM-dd}

Requirements:
- Validate flightNumber is required
- Validate date is required
- Validate date format yyyy-MM-dd
- Return 400 for invalid input
- Inject the resolver/service, not concrete providers
- Return the unified FlightStatusResult
- Use dependency injection best practices
```

**Accepted**

- Added `/flights/status` endpoint.
- Added validation for missing flight number, missing date, and invalid date format.
- Injected `IFlightStatusResolver`.
- Returned string enum values in JSON for frontend readability.

**Modified Manually**

- Added CORS support for local Angular development.
- Added a simple root health response.

**Rejected**

- Did not add Swagger package in this version to keep the dependency set small in the available environment. This is listed as a future improvement in `reflection.md`.

## Phase 8 - Angular Application Structure

**Prompt**

```text
Act as a Senior Angular Developer.

Generate a standalone Angular application structure for the flight status UI.

Use:
- Standalone component
- Separate component template and CSS
- Separate service for API calls
- Strongly typed model
- HttpClient
- No NgModules
- Responsive layout

Do not put all logic in main.ts.
```

**Accepted**

- Split the UI into `app.component.ts`, `app.component.html`, `app.component.css`, `app.config.ts`, model, and service files.
- Kept `main.ts` as bootstrap-only.
- Used a typed `FlightStatusResult` model.

**Modified Manually**

- Used a lightweight CSS layout instead of Angular Material because Node/npm were not available locally to install and verify Material dependencies.

**Rejected**

- Rejected a single-file Angular component because it looked like a prototype and was less professional for review.

## Phase 9 - Angular Service

**Prompt**

```text
Generate an Angular FlightStatusService.

Requirements:
- Use HttpClient
- Return Observable<FlightStatusResult>
- Strong typing
- Encode query parameters safely
- Keep API call logic out of the component
- Target local API at http://localhost:5000
```

**Accepted**

- Created `FlightStatusService`.
- Returned `Observable<FlightStatusResult>`.
- Moved API URL construction out of the component.

**Modified Manually**

- Kept the base URL inline for this small case study. In a production app, this would move to environment configuration.

**Rejected**

- Rejected putting HTTP logic directly in the component.

## Phase 10 - UI Behaviour and Presentation

**Prompt**

```text
Create a professional support-agent flight status UI.

Requirements:
- Flight number textbox
- Date picker
- Search button
- Loading state
- Error state
- Result card
- Status colors:
  - green for OnTime
  - amber for Delayed
  - red for Cancelled and Diverted
  - grey for Unknown
- Hide gate, terminal, and delay reason when null
- Responsive layout
```

**Accepted**

- Added the search form, date input, loading state, API error display, status card, and conditional AeroTrack-only fields.
- Added colour-coded status styling.

**Modified Manually**

- Kept the page utilitarian and support-workflow focused rather than making it a marketing-style page.

**Rejected**

- Rejected always showing empty gate/terminal/delay reason rows because the brief says those fields should be hidden when absent.

## Phase 11 - Unit Tests

**Prompt**

```text
Generate xUnit tests for the flight status business logic.

Cover:
- Normalisation mappings
- Delayed threshold greater than 15 minutes
- Latest timestamp wins
- Only one provider succeeds
- Provider failure is handled gracefully
- Neither provider returns data
- Unknown status fallback
```

**Accepted**

- Added focused tests for `FlightStatusNormalizer`.
- Added focused tests for `FlightStatusResolver`.
- Verified 10 passing tests.

**Modified Manually**

- Used test doubles for providers so resolver behaviour is tested without relying only on concrete stubs.

**Rejected**

- Rejected broad snapshot-style tests because they would be brittle and less useful than business-rule tests.

## Phase 12 - README

**Prompt**

```text
Generate a professional README for this case-study submission.

Include:
- Overview
- Architecture
- Folder structure
- How to run backend
- How to run frontend
- Example API calls
- Assumptions
- Testing
- Copilot usage summary
- Future improvements or limitations
```

**Accepted**

- Added architecture summary, setup steps, example requests, assumptions, and test coverage.
- Documented that the UI calls `http://localhost:5000`.

**Modified Manually**

- Converted the folder tree to ASCII for reliable rendering.
- Kept limitations concise instead of over-explaining.

**Rejected**

- Rejected claims that Angular was locally built because Node/npm were not installed in the available environment.

## Phase 13 - Reflection

**Prompt**

```text
Generate reflection.md for the evaluator.

Include:
- What was prioritised
- Trade-offs
- Known limitations
- Future improvements
- What evaluator feedback would be recorded after review
- Evaluation readiness
```

**Accepted**

- Added rationale for prioritising backend business rules.
- Added future improvements such as endpoint integration tests, Angular tests, OpenAPI/Swagger, provider timeouts, and correlation IDs.

**Modified Manually**

- Kept the evaluator feedback section honest: no external evaluator feedback has been received yet.

**Rejected**

- Rejected fabricated evaluator feedback.

## Phase 14 - Final Review

**Prompt**

```text
Act as a senior reviewer.

Review the complete submission against the case-study brief.

Check:
- Analyze
- Architect
- Design
- Develop
- Test
- Deploy
- Operate
- Document

List gaps first, then covered items.
Recommend only changes that materially improve evaluation readiness.
```

**Accepted**

- Confirmed the implementation covers the required backend, frontend, tests, documentation, assumptions, provider abstraction, and deterministic stubs.
- Added `.gitignore` to prevent build artifacts from being submitted.

**Modified Manually**

- Noted the remaining Git limitation: `spec.md` must be committed before implementation files when creating the final GitHub repository.

**Rejected**

- Rejected removing build output with a destructive command during review. Build folders are ignored and should simply not be included in a submitted zip.
