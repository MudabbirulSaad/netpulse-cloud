# Security

## Sensitive information

Never commit or publish:

- passwords
- access tokens
- cloud publish credentials
- private connection strings
- secret environment values
- full subscription identifiers
- user-secret storage
- credential caches

## Probe safety

NetPulse Cloud validates inputs and applies bounded timeouts to outbound checks.

The application should:

- allow only supported network probe types
- reject unsupported URL schemes
- validate hostnames
- avoid user-controlled shell execution
- avoid user-controlled file paths
- avoid reflecting server secrets
- keep public diagnostics intentionally limited

## Logging

Do not write secrets or full private configuration values to application logs.

Use structured fields for operational values such as:

- probe type
- target hostname or URL when safe
- elapsed time
- outcome
- HTTP status code
- request identifier

## Dependency handling

Keep the runtime and dependencies on supported versions. Review security-impacting dependency updates before release.

Run `dotnet list package --vulnerable --include-transitive` as part of the release audit and resolve reported advisories before publishing a release.

## Reporting

When documenting a security problem, provide the affected component, reproduction conditions, and impact without publishing active credentials.
