# Architecture

## System context

```text
                        +----------------------+
                        |      Web Browser     |
                        +----------+-----------+
                                   |
                  +----------------+----------------+
                  | HTTPS                           | HTTPS
                  v                                 v
        +---------+----------+             +--------+---------+
        | NetPulse Cloud     |             | PHP Status Node  |
        | ASP.NET Core       |             | PHP 8.x          |
        +---------+----------+             +--------+---------+
                  |                                 |
                  | HTTP/DNS probes                 | availability test
                  v                                 v
          +-------+-------+               +---------+----------+
          | Public Targets |               | Cloud Monitoring   |
          +---------------+               | Logs / Telemetry   |
                                           +---------+----------+
                                                     ^
                                                     |
                                  .NET telemetry/logs and health
                                                     |
                                            +--------+--------+
                                            | Platform Health |
                                            +-----------------+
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

A separate PHP 8.x web application providing stable status and health endpoints. It remains operationally independent: the .NET application records only whether its externally configured node URL exists, while Azure monitors the PHP health contract from outside both applications.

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
