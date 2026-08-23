# ADR-003 — Prefer Linux App Service

**Status:** Accepted with fallback

## Context

The solution contains both .NET and PHP web applications.

## Decision

Prefer Linux App Service for the main web application so a compatible plan may also host the PHP companion when subscription and runtime constraints allow.

## Fallback

Use separate plans if required by runtime, region, or pricing constraints.

## Consequences

- potentially simpler hosting topology
- lower resource sprawl
- deployment settings must be verified for both runtimes
