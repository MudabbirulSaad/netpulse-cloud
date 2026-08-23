# Security Model

## Threat surface

NetPulse Cloud accepts user-provided network targets. The primary risks are:

- malformed inputs
- excessive outbound requests
- internal-address probing
- long-running network operations
- accidental secret exposure
- unsafe diagnostics
- overly detailed error responses

## Input controls

HTTP probing should:

- allow only `http` and `https`
- reject unsupported schemes
- bound input length
- validate URI structure
- use bounded timeouts
- avoid user-controlled headers unless explicitly designed

DNS probing should:

- validate hostname format
- bound input length
- reject result sets containing a non-public address
- return controlled resolution failures

## Internal-address hardening

HTTP validation rejects localhost names and private, loopback, link-local, documentation, multicast, and otherwise reserved IP literals. The infrastructure service also resolves hostnames before sending and rejects a target if any returned address is non-public.

The HTTP transport performs the same public-address policy at connection time and opens the socket directly to the accepted address. This pins the checked address for that connection and prevents a second hostname lookup from rebinding the request to an internal address.

DNS probes reject the entire result without returning addresses when any resolved address is non-public.

Automatic redirects are disabled. A redirect is reported as a reachable HTTP outcome instead of being followed to a potentially unsafe location.

## No shell execution

Do not implement network checks by passing user input to shell commands.

## Error handling

Public responses should be useful but not reveal:

- stack traces
- environment dumps
- filesystem paths
- secret configuration
- account details

Detailed exceptions belong in server-side logs.

## Diagnostics

Public diagnostic endpoints must use an allowlist of fields.

Never expose the complete application configuration object.

## PHP companion

The PHP Status Node has no user input or database surface. It encodes visible environment settings, disables public error display, removes the PHP identity header, applies a restrictive content-security policy, returns no-store responses, and maps unknown routes to controlled JSON 404 responses. Its local development router serves static files only from the resolved asset directory. The Azure NGINX configuration denies dotfiles and internal library/configuration paths, rejects direct PHP controller requests, bounds FastCGI timeouts, and forwards clean non-file routes through the controlled router.
