# Project Structure

```text
NetPulse Cloud
|
+-- src/
|   +-- NetPulse.Cloud.Core/
|   +-- NetPulse.Cloud.Infrastructure/
|   +-- NetPulse.Cloud.Web/
|
+-- tests/
|   +-- NetPulse.Cloud.UnitTests/
|   +-- NetPulse.Cloud.IntegrationTests/
|
+-- samples/
|   +-- NetPulse.AzureStarter/
|
+-- php/
|   +-- netpulse-status-node/
|
+-- scripts/
|
+-- docs/
    +-- architecture/
    +-- api/
    +-- development/
    +-- deployment/
    +-- decisions/
    +-- roadmap/
```

## Core

Owns application-domain contracts and models.

Must not depend on ASP.NET Core or platform-specific packages.

## Infrastructure

Owns implementations that interact with external systems.

Examples:

- HTTP networking
- DNS resolution
- companion-service communication

## Web

Owns:

- host startup
- request handling
- UI
- API
- validation boundary
- configuration binding
- health checks
- logs
- telemetry

## Tests

Unit tests should stay fast and deterministic.

Integration tests should validate web behavior without depending on uncontrolled public hosts.

## Sample

The starter application is kept separate so its deployment can be demonstrated without overwriting the custom application.

## PHP

The PHP companion is intentionally separate from the .NET process and deployment.
