# ADR-004 — No Database in the Initial Release

**Status:** Accepted

## Context

The application performs on-demand probes and does not require persistent user history for its initial scope.

## Decision

Do not add a database to the initial release.

## Consequences

### Positive

- simpler deployment
- fewer secrets
- lower cost
- fewer runtime dependencies
- clearer operational behavior

### Negative

- no historical monitoring data
- no user-saved targets

## Review trigger

Revisit when persistence becomes a product requirement.
