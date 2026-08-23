# API Contract

## Versioning

Use a stable version prefix:

```text
/api/v1
```

## Status

### `GET /api/v1/status`

Returns safe application status.

Example shape:

```json
{
  "name": "NetPulse Cloud",
  "status": "Operational",
  "version": "0.4.0",
  "deployment": "Local Development",
  "timestampUtc": "2026-08-22T00:00:00Z"
}
```

## Version

### `GET /api/v1/version`

Returns product/build information.

Example:

```json
{
  "version": "0.4.0",
  "build": "local"
}
```

## HTTP probe

### `POST /api/v1/probes/http`

Request:

```json
{
  "target": "https://example.com"
}
```

Expected response fields:

```text
target
outcome
statusCode
elapsedMs
checkedAtUtc
errorCode
message
```

`outcome` is one of `Healthy`, `Degraded`, `Failed`, or `Invalid`. A successful HTTP exchange can be degraded when the remote response is not 2xx.

## DNS probe

### `POST /api/v1/probes/dns`

Request:

```json
{
  "hostname": "example.com"
}
```

Expected response fields:

```text
hostname
outcome
addresses
elapsedMs
checkedAtUtc
errorCode
message
```

The address list is bounded to eight entries.

## Public configuration

### `GET /api/v1/config/public`

Returns only explicitly approved non-secret deployment information.

Response fields:

```text
deploymentLabel
probeTimeoutSeconds
phpNodeConfigured
environment
```

## Health

### `GET /health`

Returns a 2xx response when the application is operational. The stable fields are `status`, `service`, `version`, and `checkedAtUtc`.

## Error conventions

Validation errors should be distinguishable from unexpected server failures.

Invalid probe inputs return RFC-compatible HTTP 400 validation details with an `errorCode` extension. Known probe failures return HTTP 200 with a structured `Failed` or `Invalid` probe result so clients can distinguish application availability from target availability.

Do not expose raw exception text in production responses.
