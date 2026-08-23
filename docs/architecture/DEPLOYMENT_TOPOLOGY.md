# Deployment Topology

## Preferred topology

```text
Azure Resource Group
|
+-- Linux App Service Plan
|   |
|   +-- Starter web application
|   +-- NetPulse Cloud
|   +-- NetPulse PHP Status Node
|
+-- Application Insights
```

This topology minimizes unnecessary resource sprawl when the selected subscription, region, runtime, and plan support the required applications.

## Fallback topology

```text
Azure Resource Group
|
+-- .NET App Service Plan
|   +-- Starter web application
|   +-- NetPulse Cloud
|
+-- PHP Linux App Service Plan
|   +-- NetPulse PHP Status Node
|
+-- Application Insights
```

Use the fallback if runtime or plan constraints prevent a shared Linux plan.

## Naming

Use clear names without personal identifiers.

Suggested patterns:

```text
netpulse-cloud-rg
netpulse-cloud-plan
netpulse-cloud-web-<unique>
netpulse-cloud-starter-<unique>
netpulse-status-node-<unique>
netpulse-cloud-insights
```

Public App Service names must be globally unique.

## Region

Choose a region supported by:

- the active subscription
- the intended pricing tier
- .NET runtime support
- PHP runtime support
- required monitoring features

Prefer geographic proximity when practical, but service availability and cost control take priority.

## Deployment identity

The application should expose a safe version/build identifier so a running deployment can be traced back to a release.
