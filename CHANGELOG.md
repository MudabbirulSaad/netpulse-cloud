# Changelog

All notable changes to NetPulse Cloud are documented in this file.

The project uses Semantic Versioning.

## [Unreleased]

### Added

- Initial project architecture and technical documentation.

### Changed

### Fixed

### Security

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
