# Operations Runbook

## Main application startup failure

Check:

1. configured runtime
2. deployment logs
3. application logs
4. configuration binding
5. Release build output
6. startup exceptions

## Old deployment appears

Check:

1. target App Service
2. version endpoint
3. browser cache
4. deployment logs
5. deployed artifact

## Configuration value does not apply

Check:

1. exact key spelling
2. nested-key mapping
3. save/apply state
4. application restart
5. configuration validation
6. public safe diagnostics

## Health check reports unhealthy

Check:

1. public `/health`
2. 2xx response
3. redirects
4. authentication requirements
5. startup errors
6. configured platform path

## Log stream is empty

Check:

1. application logging enabled
2. effective log level
3. current traffic
4. deterministic `ILogger` event
5. stream/session refresh

For a deterministic check, request `/api/v1/status`, submit a valid `example.com` probe, and submit a loopback target that should return HTTP 400. Match the resulting `NetPulse.Request.Completed`, probe-completed, and `NetPulse.Validation.Rejected` event names and request identifiers.

## PHP application returns 404 or blank output

Check:

1. Linux runtime
2. PHP version
3. entry point
4. document root
5. deployment location
6. application logs

## Telemetry is empty

Check:

1. correct telemetry resource
2. integration enabled
3. application restart
4. current time range
5. generated traffic
6. live/request views

Workspace-based verification queries should use current time bounds and the appropriate tables:

```kusto
AppRequests
| where TimeGenerated > ago(30m)
| summarize Requests=count(), Failed=countif(Success == false)

AppAvailabilityResults
| where TimeGenerated > ago(30m)
| summarize Tests=count(), Successful=countif(Success == true)
```

Allow for ingestion latency before concluding that configuration failed. Do not expose the Application Insights connection string while inspecting App Service settings.

## Cost review

Inventory:

- App Service plan(s)
- web applications
- telemetry resources
- any automatically created supporting resources

Stop, scale down, or delete resources only when it is safe to do so.

On Free F1, stopping one web app demonstrates lifecycle control but does not reduce the shared plan below its already-free tier. Restore any app needed for live review and verify `/health` returns HTTP 200 after the cold start.
