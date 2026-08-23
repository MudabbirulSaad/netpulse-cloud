# Azure Deployment

## Main application

NetPulse Cloud is designed for Azure App Service.

Recommended deployment sequence:

1. create or select a resource group
2. create an eligible App Service plan
3. create the .NET web application
4. verify runtime, operating system, and region
5. build in Release configuration
6. publish the application
7. verify the public HTTPS domain
8. verify version/build information
9. configure application settings
10. configure health monitoring
11. enable logs and telemetry

## PHP Status Node

The PHP companion requires App Service for Linux with a supported PHP 8.x runtime.

Deployment sequence:

1. create/select compatible Linux plan
2. create separate web application
3. select PHP 8.x runtime
4. deploy the companion source
5. verify `/`
6. verify `/health`
7. verify `/version`
8. enable platform logs/metrics
9. configure availability monitoring

The tracked `php/netpulse-status-node/default` NGINX configuration preserves the `/health` and `/version` front-controller contracts, rejects dotfile requests, blocks direct controller/library/configuration paths, and bounds FastCGI timeouts. Configure it at container startup with:

```text
cp /home/site/wwwroot/default /etc/nginx/sites-available/default && service nginx reload
```

## Configuration

Use App Service application settings for environment-specific values.

Example:

```text
NetPulse__DeploymentLabel
NetPulse__ProbeTimeoutSeconds
NetPulse__BuildIdentifier
NetPulse__PhpNodeBaseUrl
```

## Public verification

Always verify the deployed application using the App Service HTTPS hostname rather than assuming successful publishing means successful runtime startup.

## Secret handling

Do not commit publish profiles or credentials.

Review deployment-generated files before adding anything to source control.

## Current deployment

The independently deployable applications are hosted at:

```text
https://netpulse-starter-f13755.azurewebsites.net/
https://netpulse-cloud-f13755.azurewebsites.net/
https://netpulse-status-f13755.azurewebsites.net/
```

All three applications use Linux App Service in Australia East and share the `netpulse-linux-f1-plan` Free (F1) plan reserved for the NetPulse services. The starter and primary application use .NET 8; the companion uses PHP 8.5. HTTPS-only is enabled.

The primary and PHP applications configure App Service Health Check at `/health`. The primary application receives the companion URL through `NetPulse__PhpNodeBaseUrl`; the PHP application receives its deployment label, build identifier, and primary-node URL through external application settings. Free F1 does not support Always On or instance replacement, so anonymous public checks may include cold-start delay after inactivity and the health feature supplies monitoring rather than failover.

The telemetry deployment consists of workspace-based `netpulse-cloud-insights`, the `netpulse-cloud-logs` Log Analytics workspace, and the `netpulse-php-health` Standard availability test. The primary App Service uses the supported no-code Linux instrumentation settings. The web test monitors PHP externally; no unsupported PHP server instrumentation is claimed.
