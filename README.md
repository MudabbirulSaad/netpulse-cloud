# NetPulse Cloud

NetPulse Cloud is a lightweight web-based service monitoring application built with ASP.NET Core. It provides on-demand HTTP and DNS checks, deployment health information, and operational diagnostics for cloud-hosted environments.

A separate PHP Status Node provides a small second-runtime companion that can be monitored independently.

## Features

- HTTP/HTTPS availability checks
- DNS resolution checks
- response-time measurement
- structured probe results
- application version and deployment information
- externalized configuration
- health endpoint
- structured application logging
- Azure App Service deployment
- Application Insights integration
- separate PHP status endpoint

## Technology

- .NET 8
- ASP.NET Core
- C#
- PHP 8.x
- Azure App Service
- Azure Application Insights

## Project layout

```text
src/
  NetPulse.Cloud.Core/
  NetPulse.Cloud.Infrastructure/
  NetPulse.Cloud.Web/

tests/
  NetPulse.Cloud.UnitTests/
  NetPulse.Cloud.IntegrationTests/

samples/
  NetPulse.AzureStarter/

php/
  netpulse-status-node/

docs/
  architecture/
  api/
  development/
  deployment/
  decisions/
  roadmap/
```

## Architecture

The main application uses a small layered design:

```text
NetPulse.Cloud.Web
        |
        +--> NetPulse.Cloud.Core
        |
        +--> NetPulse.Cloud.Infrastructure
```

`Core` defines probe models and contracts. `Infrastructure` contains external probe implementations. `Web` hosts the UI, API, health checks, configuration, logging, and cloud integration.

See [`docs/architecture/ARCHITECTURE.md`](docs/architecture/ARCHITECTURE.md).

## Local development

Detailed setup is documented in [`docs/development/LOCAL_DEVELOPMENT.md`](docs/development/LOCAL_DEVELOPMENT.md).

Expected .NET workflow:

```bash
dotnet restore
dotnet build -c Release
dotnet test -c Release
dotnet run --project src/NetPulse.Cloud.Web
```

Expected PHP workflow:

```bash
php -S 127.0.0.1:8080 -t php/netpulse-status-node php/netpulse-status-node/router.php
```

## Configuration

Runtime behavior is configured through ASP.NET Core configuration providers and environment variables.

Typical settings include:

```text
NetPulse__DeploymentLabel
NetPulse__ProbeTimeoutSeconds
NetPulse__BuildIdentifier
NetPulse__PhpNodeBaseUrl
```

The PHP companion uses `NETPULSE_DEPLOYMENT_LABEL`, `NETPULSE_BUILD_IDENTIFIER`, and `NETPULSE_PRIMARY_NODE_URL` environment settings.

No secrets should be committed to the repository.

## Health and observability

The main application exposes `/health` for platform health monitoring and emits structured application logs for probe activity. The Azure deployment is configured to use this path for App Service Health Check.

The interactive dashboard and JSON API share the same validators and probe services. Only public HTTP/HTTPS targets and valid DNS hostnames are accepted; automatic HTTP redirects and non-public resolved addresses are rejected.

The cloud deployment can use:

- App Service Health Check
- App Service Logs
- Log Stream
- Application Insights
- availability monitoring for the PHP Status Node

The current primary App Service uses workspace-based Application Insights through Azure's supported no-code .NET instrumentation. The PHP node is not described as server-instrumented; its platform logs and external Standard availability test provide the supported operational evidence.

## Hosted endpoints

| Service | URL | State |
|---|---|---|
| Azure starter | https://netpulse-starter-f13755.azurewebsites.net/ | Running on Linux App Service |
| NetPulse Cloud | https://netpulse-cloud-f13755.azurewebsites.net/ | Running on Linux App Service |
| PHP Status Node | https://netpulse-status-f13755.azurewebsites.net/ | Running on Linux App Service |

The primary application's public configuration reports the PHP node as configured. Each application is independently deployable and exposes its own health or status contract.

## API

See [`docs/api/API_CONTRACT.md`](docs/api/API_CONTRACT.md).

Local routes include:

```text
/
/targets
/diagnostics
/about
/health
/api/v1/status
/api/v1/version
/api/v1/config/public
```

## Security

Probe inputs are validated and external operations use bounded timeouts. The application does not execute user-controlled shell commands.

See [`SECURITY.md`](SECURITY.md) and [`docs/architecture/SECURITY_MODEL.md`](docs/architecture/SECURITY_MODEL.md).

## Roadmap

See [`docs/roadmap/ROADMAP.md`](docs/roadmap/ROADMAP.md).
