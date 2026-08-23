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
  "version": "0.1.0",
  "deployment": "Local",
  "timestampUtc": "2026-08-22T00:00:00Z"
}
```

## Version

### `GET /api/v1/version`

Returns product/build information.

Example:

```json
{
  "version": "0.1.0",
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

## Public configuration

### `GET /api/v1/config/public`

Returns only explicitly approved non-secret deployment information.

## Health

### `GET /health`

Returns a 2xx response when the application is operational.

The response format may remain minimal to keep platform health checks reliable.

## Error conventions

Validation errors should be distinguishable from unexpected server failures.

Do not expose raw exception text in production responses.
