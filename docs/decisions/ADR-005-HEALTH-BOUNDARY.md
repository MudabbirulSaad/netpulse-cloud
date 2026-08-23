# ADR-005 — Health Endpoint Boundary

**Status:** Accepted

## Context

The application monitors external targets that may fail independently of the application itself.

## Decision

`/health` represents the health of NetPulse Cloud, not the health of arbitrary monitored targets.

## Consequences

- third-party outages do not incorrectly mark the application unhealthy
- platform health checks remain deterministic
- external target state stays in probe results
