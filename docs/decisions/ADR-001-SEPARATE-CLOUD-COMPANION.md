# ADR-001 — Separate Cloud Companion

**Status:** Accepted

## Context

NetPulse already exists as a desktop monitoring product. Cloud hosting introduces a different runtime and operational model.

## Decision

Build NetPulse Cloud as a separate web companion rather than converting the desktop application directly.

## Consequences

### Positive

- preserves the desktop product boundary
- allows cloud-native health and observability
- enables independent testing and deployment
- avoids a risky UI/runtime port

### Negative

- some monitoring concepts exist in two products
- shared behavior may require future library extraction if the products converge

## Review trigger

Revisit if desktop/cloud synchronization becomes a product requirement.
