# Changelog

All notable changes to NetPulse Cloud are documented in this file.

The project uses Semantic Versioning.

## [Unreleased]

### Added

- Initial project architecture and technical documentation.

### Changed

### Fixed

### Security

## [0.8.0] - 2026-08-24

### Added

- Added the independent PHP Status Node with a branded status page and `/health` and `/version` JSON contracts.
- Added external deployment, build, and primary-node settings for the PHP runtime.
- Added structured PHP request-completion log events.
- Added an Azure App Service NGINX configuration that preserves the documented front-controller routes.

### Verified

- Verified PHP 8.4.24 locally, linted every PHP file, exercised all routes, and confirmed unknown routes return HTTP 404.
- Verified the independent Azure deployment on PHP 8.5.1 with direct `/health` and `/version` contracts, a controlled JSON 404, HTTPS redirection, denied dotfiles, valid NGINX syntax, and structured live log events.
- Connected the primary App Service through external configuration and verified its public contract reports the PHP node as configured.

### Security

- Added no-store, content-type, frame, referrer, permissions, and content-security response headers.
- Removed the PHP identity header, disabled public error display, encoded displayed configuration, confined local static routing to the asset directory, and denied public access to dotfiles.

## [0.7.0] - 2026-08-24

### Added

- Enabled Information-level filesystem application logging and web-server logging for the custom App Service.
- Documented deterministic startup, request, validation, HTTP-probe, and DNS-probe event contracts.

### Verified

- Matched generated public traffic to structured `NetPulse.HttpProbe.Completed`, `NetPulse.DnsProbe.Completed`, `NetPulse.Validation.Rejected`, and `NetPulse.Request.Completed` events in the live Azure log stream.
- Verified controlled HTTP 400 input rejection without logging the raw submitted target.

## [0.6.0] - 2026-08-24

### Added

- Configured Azure App Service Health Check to use the lightweight `/health` endpoint.
- Documented the verified external deployment metadata and Free F1 health behavior.

### Verified

- Verified the external deployment label and source build identifier through the public dashboard and diagnostics API.
- Verified anonymous `/health` responses and Azure's `100% (Healthy 1 / Degraded 0)` platform state.

## [0.5.0] - 2026-08-24

### Added

- Deployed the custom NetPulse Cloud application to a separate Azure App Service on the existing Linux Free F1 plan.
- Added the verified custom public HTTPS URL to the project documentation.

### Changed

- Applied the deployment label and source build identifier through external App Service settings.

### Verified

- Verified the dashboard, health, status, version, public-configuration, HTTP-probe, and DNS-probe behavior in Azure.
- Demonstrated the app's stopped state and restored it to a healthy running state.

## [0.4.0] - 2026-08-24

### Added

- Added the NetPulse operations dashboard, target policy, diagnostics, and about pages.
- Added versioned status, version, public-configuration, HTTP-probe, and DNS-probe endpoints.
- Added a lightweight JSON health contract for cloud health monitoring.
- Added 12 in-process integration tests covering the public routes and probe API contracts.

### Changed

- Added startup validation for the build identifier and deployment metadata.
- Serialized probe outcomes as stable JSON names rather than numeric enum values.

### Fixed

- Isolated the two dashboard forms so posting one probe does not validate the other form.

### Security

- Added an allowlisted diagnostics surface and controlled validation-problem responses.
- Kept production exception details and raw configuration outside the public surface.
- Rejected DNS result sets containing non-public addresses and pinned HTTP connections to a connection-time validated public address.

## [0.3.0] - 2026-08-23

### Added

- Added HTTP and DNS probe contracts with structured outcomes.
- Added deterministic URL, hostname, address-policy, timeout, and failure-mapping tests.
- Added infrastructure services with bounded cancellation and structured operational events.

### Security

- Rejected embedded URL credentials, local hostnames, and non-public resolved addresses.
- Disabled automatic HTTP redirects so a public target cannot redirect a probe into an internal network.

## [0.2.0] - 2026-08-23

### Added

- Added the independently deployable NetPulse Azure Starter page.

## [0.1.0] - 2026-08-23

### Added

- Established the .NET 8 solution, project boundaries, test projects, and engineering documentation.
