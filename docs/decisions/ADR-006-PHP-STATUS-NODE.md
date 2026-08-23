# ADR-006 — Separate PHP Status Node

**Status:** Accepted

## Context

A small second runtime is useful for validating multi-runtime cloud operations and availability monitoring.

## Decision

Create a separate PHP 8.x Status Node with:

```text
/
 /health
 /version
```

## Consequences

- independent deployment and health
- simple second-runtime operational surface
- minimal coupling with the main application
