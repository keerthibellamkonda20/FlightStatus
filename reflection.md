# Reflection

## What I Prioritised

I prioritised a small, testable backend design because the core risk in the brief is not UI complexity; it is the provider abstraction, status normalisation, latest-update selection rule, and graceful failure handling.

## What I Would Improve With More Time

- Add integration tests for the Minimal API endpoint validation responses.
- Add Angular component tests once Node.js and Angular tooling are available.
- Add OpenAPI documentation for the endpoint.
- Add configuration-driven provider toggles and timeout policies.
- Persist a correlation ID through logs to make provider troubleshooting easier.

## Evaluator Feedback

No external evaluator feedback has been received yet.

## Fixes After Feedback

Not applicable yet.

## Tradeoffs

The frontend is intentionally simple and operational. It focuses on the support-agent workflow: enter flight number and date, submit, and scan a colour-coded result. AeroTrack-only fields are conditionally rendered only when the selected provider includes them.

The resolver chooses the latest provider response exactly as specified. This means QuickFlight can win over AeroTrack even though QuickFlight has fewer fields. That behaviour is covered by tests because it is a likely source of accidental over-engineering.
