# ADR-008 — No-code .NET Telemetry and External PHP Availability

**Status:** Accepted

## Context

The primary ASP.NET Core application needs current request and dependency telemetry. The PHP companion needs supported availability evidence, but Azure App Service does not provide automatic server-side Application Insights instrumentation for PHP.

Using both an in-process .NET telemetry SDK and App Service automatic instrumentation could duplicate telemetry and increase ingestion cost.

## Decision

Use exactly one .NET instrumentation path: App Service's recommended no-code Application Insights integration connected to a workspace-based resource.

Monitor the PHP Status Node through App Service logs and a Standard availability test against its public `/health` route. Describe availability results as external monitoring rather than PHP request instrumentation.

Use one shared Log Analytics workspace with 30-day retention and a 0.1 GB/day ingestion safety cap. Run the availability test every five minutes from one Sydney location with retry, TLS validation, and HTTP 200 validation.

## Alternatives considered

- Compile an Application Insights or OpenTelemetry SDK into the .NET application.
- Layer an SDK over automatic instrumentation.
- Use an archived PHP Application Insights SDK.
- Use a retiring classic URL ping test.

## Consequences

- telemetry is configured independently of application packages
- the source has no telemetry connection string or SDK dependency
- the .NET process can emit request and dependency data without duplicate instrumentation
- PHP availability is observable without claiming unsupported runtime telemetry
- a small volume of billable availability executions and log ingestion can occur

## Verification trigger

Revisit this decision if custom spans or enrichment become necessary, if App Service changes its supported instrumentation matrix, or if the monitoring cost model changes materially.
