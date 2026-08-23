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

The .NET application should use supported platform integration.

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

Do not assume unsupported automatic request instrumentation.
