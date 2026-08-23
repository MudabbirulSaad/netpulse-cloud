# Component Model

## Probe models

### HTTP result

Recommended fields:

```text
Target
Outcome
StatusCode
ElapsedMs
CheckedAtUtc
ErrorCode
Message
```

### DNS result

Recommended fields:

```text
Hostname
Outcome
Addresses
ElapsedMs
CheckedAtUtc
ErrorCode
Message
```

## Probe outcomes

A small shared outcome model is recommended:

```text
Healthy
Degraded
Failed
Invalid
```

The implementation may refine these names if tests and API semantics remain clear.

## Contracts

Suggested contracts:

```csharp
public interface IHttpProbeService
{
    Task<HttpProbeResult> ProbeAsync(
        Uri target,
        CancellationToken cancellationToken = default);
}

public interface IDnsProbeService
{
    Task<DnsProbeResult> ResolveAsync(
        string hostname,
        CancellationToken cancellationToken = default);
}

public interface IPhpNodeClient
{
    Task<CompanionNodeStatus> GetStatusAsync(
        CancellationToken cancellationToken = default);
}
```

These signatures are architectural guidance rather than fixed API requirements.

## HTTP probe behavior

1. accept only HTTP/HTTPS and reject embedded credentials
2. normalize input
3. use `IHttpClientFactory`
4. apply configured timeout
5. measure elapsed time
6. return a structured result
7. resolve the host and reject any non-public address before sending
8. do not follow redirects automatically
9. treat HTTP error responses as reachable HTTP outcomes
10. convert DNS, transport, and timeout failures into controlled results

## DNS probe behavior

1. accept a hostname
2. normalize input
3. resolve through supported .NET DNS APIs
4. measure elapsed time
5. return a bounded readable address list
6. convert resolution failures into controlled results

The shared host resolver keeps DNS behavior replaceable in unit tests and avoids automated-test dependence on public DNS.

## Companion-node behavior

The PHP client is optional for the main page and must fail softly.

A companion outage should result in an unavailable/degraded companion state rather than a failed main application request.
