# Test Strategy

## Testing layers

### Unit tests

Cover deterministic behavior:

- URL validation
- hostname validation
- outcome mapping
- configuration validation
- timeout handling logic
- result formatting

### Integration tests

Use the ASP.NET Core test host for routes such as:

```text
/
 /api/v1/status
 /api/v1/version
 /api/v1/config/public
 /health
```

Also test invalid probe requests without relying on public internet availability.

The integration host replaces both outbound probe services with deterministic fakes. Current coverage exercises four Razor pages, three diagnostics/configuration endpoints, the health contract, valid probe responses, and invalid input handling.

### Manual deployment verification

Cloud-specific behavior requires real environment verification:

- public App Service pages
- environment/application settings
- platform health configuration
- live logs
- telemetry
- PHP runtime
- lifecycle actions

## Determinism

Automated tests should avoid depending on arbitrary public internet hosts.

Use fakes, test doubles, or controlled local endpoints for external-service behavior where practical.

The probe-service tests use a fake host resolver and HTTP message handler. They exercise success, HTTP error mapping, transport failure, cancellation/timeout mapping, non-public address rejection, and DNS resolution failure without sending network traffic.

## Release checks

Before a release:

```bash
dotnet restore
dotnet build -c Release
dotnet test -c Release
dotnet list package --vulnerable --include-transitive
```

Run PHP syntax checks for the companion application.

The PHP release check lints every source file and verifies `/`, `/health`, `/version`, an unknown route, security headers, visible deployment/runtime identity, and the absence of the `X-Powered-By` header against a real local PHP server.
