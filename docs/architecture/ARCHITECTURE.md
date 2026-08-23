# Architecture

## System context

```text
                        +----------------------+
                        |      Web Browser     |
                        +----------+-----------+
                                   |
                                   | HTTPS
                                   v
+------------------+     +---------+----------+
| Platform Health  |---->| NetPulse Cloud     |
| Monitoring       |     | ASP.NET Core       |
+------------------+     +---------+----------+
                                   |
                         +---------+-----------+
                         |                     |
                         | HTTP/DNS probes     | optional companion check
                         v                     v
                 +-------+-------+     +-------+---------+
                 | Public Targets |     | PHP Status Node |
                 +---------------+     | PHP 8.x         |
                                       +-----------------+

                                   |
                                   | logs/telemetry
                                   v
                         +---------+-----------+
                         | Cloud Monitoring    |
                         | Logs / Telemetry    |
                         +---------------------+
```

## Design goals

- keep monitoring logic independent from presentation
- make external failures controlled and observable
- keep deployment configuration outside source code
- expose a deterministic health endpoint
- make deployed builds identifiable
- keep the PHP companion independent from the main process
- avoid unnecessary infrastructure

## Components

### NetPulse.Cloud.Core

Contains:

- probe result models
- probe interfaces
- shared validation contracts
- domain-level value types

It must not depend on ASP.NET Core or Azure-specific packages.

### NetPulse.Cloud.Infrastructure

Contains:

- HTTP probe implementation
- DNS probe implementation
- PHP Status Node client
- infrastructure timing and timeout behavior

### NetPulse.Cloud.Web

Contains:

- ASP.NET Core host
- UI/pages/controllers
- JSON endpoints
- dependency-injection composition
- health endpoint
- configuration binding
- structured logging
- telemetry integration
- central exception handling

### PHP Status Node

A separate PHP 8.x web application providing stable status and health endpoints.

## Dependency direction

```text
Web -------------> Core
  \                ^
   \               |
    +--> Infrastructure
            |
            +-------> Core
```

`Core` is the innermost dependency boundary.

## Operational boundaries

The main application must not become unhealthy because an arbitrary monitored website is unavailable.

External probe failures are monitoring results, not application-fatal conditions.

The `/health` endpoint represents the application's ability to serve requests, not the health of every external target.
