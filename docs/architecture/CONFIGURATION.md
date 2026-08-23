# Configuration

## Principles

- source code contains safe defaults only
- environment-specific values remain external
- secrets are never committed
- public diagnostics expose only explicitly approved values
- configuration keys are stable and documented

## Recommended settings

```text
NetPulse__DeploymentLabel
NetPulse__ProbeTimeoutSeconds
NetPulse__BuildIdentifier
NetPulse__PhpNodeBaseUrl
```

The double underscore maps naturally to nested ASP.NET Core configuration keys.

## Local configuration

Use:

```text
appsettings.json
appsettings.Development.json
```

If sensitive local values are ever required, use local secret storage rather than checked-in files.

## Cloud configuration

Use the App Service environment/application settings facility.

At least one visible non-secret setting should affect deployed behavior, such as the deployment label.

The current Azure deployment sets `NetPulse__DeploymentLabel` to `Azure Australia East`, `NetPulse__BuildIdentifier` to the abbreviated source commit, and `NetPulse__PhpNodeBaseUrl` to the separately deployed PHP node. The safe public contract exposes the label and whether the companion URL is configured, but not the configured URL value.

The PHP node uses `NETPULSE_DEPLOYMENT_LABEL`, `NETPULSE_BUILD_IDENTIFIER`, and `NETPULSE_PRIMARY_NODE_URL`. These settings are also externalized and only bounded, encoded release metadata is displayed.

## Validation

Configuration should be validated at application startup where practical.

Examples:

- probe timeout must be within a bounded acceptable range
- build identifier must be a short printable value
- optional companion URL must be HTTP/HTTPS
- missing optional values should degrade safely
- required values should fail clearly rather than causing ambiguous behavior

The current probe timeout accepts values from 1 through 30 seconds. Configuration is validated during application startup.

## Public diagnostics

Safe fields may include:

- application name
- application version
- deployment label
- runtime name/version
- current UTC time

Do not expose:

- raw environment variable dumps
- tokens
- connection strings
- subscription identifiers
- filesystem secrets
