# Observability

## Goals

Operational behavior should be visible through deterministic health checks, structured logs, and cloud telemetry.

## Health

The primary health path is:

```text
/health
```

It should:

- be unauthenticated
- return 2xx when the application can serve requests
- remain lightweight
- avoid dependency on arbitrary third-party targets
- avoid redirect-only behavior

The Azure App Service Health Check path is `/health`. On the Free F1 plan the health signal and metrics remain useful, but unhealthy-instance replacement is not available.

## Structured logging

Use `ILogger<T>` and structured fields.

Suggested event names:

```text
NetPulse.App.Started
NetPulse.HttpProbe.Started
NetPulse.HttpProbe.Completed
NetPulse.HttpProbe.Failed
NetPulse.DnsProbe.Started
NetPulse.DnsProbe.Completed
NetPulse.DnsProbe.Failed
NetPulse.Validation.Rejected
NetPulse.PhpNode.CheckCompleted
```

Implemented .NET event IDs:

```text
1001 NetPulse.App.Started
1002 NetPulse.Request.Completed
1201 NetPulse.Validation.Rejected
2001 NetPulse.HttpProbe.Started
2002 NetPulse.HttpProbe.Completed
2003 NetPulse.HttpProbe.Failed
2101 NetPulse.DnsProbe.Started
2102 NetPulse.DnsProbe.Completed
2103 NetPulse.DnsProbe.Failed
```

The PHP companion emits `NetPulse.PhpNode.RequestCompleted` with the bounded request path and status code. Azure Log Stream has been verified against known `/health`, `/version`, and controlled 404 traffic.

Suggested fields:

```text
ProbeType
Target
ElapsedMs
Outcome
StatusCode
RequestId
```

## Cloud log flow

```text
Application event
   |
   +--> ILogger
          |
          +--> App Service logging
          +--> Log Stream
          +--> Application Insights
```

The current custom App Service enables Information-level filesystem application logging and filesystem web-server logging. Detailed error messages and failed-request tracing remain disabled. Validation-rejection events record the probe type, stable error code, input length, and request identifier rather than the rejected raw input.

## Application Insights

The .NET application uses the App Service no-code instrumentation path on Linux. The deployment provides the workspace-based connection string through App Service configuration and enables the recommended agent mode. No Application Insights SDK is compiled into the application, which avoids duplicate telemetry paths.

Generate real traffic when validating telemetry.

Useful views include:

- requests
- response time
- failures
- live metrics
- transaction/search data

## PHP monitoring

The PHP Status Node is monitored with supported mechanisms such as:

- App Service logs
- App Service metrics
- availability checks

The current Standard availability test requests the public `/health` endpoint every five minutes from one Sydney test location. It expects HTTP 200, retries transient failures, validates TLS, and checks certificate lifetime. This is external availability monitoring, not PHP server-side Application Insights instrumentation.

## Telemetry cost boundary

Application telemetry is stored in the shared `netpulse-cloud-logs` workspace with 30-day retention and a 0.1 GB/day ingestion safety cap. Traffic generation is deliberately small and deterministic.
