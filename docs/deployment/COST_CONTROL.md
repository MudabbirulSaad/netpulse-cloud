# Cost Control

## Principles

- prefer eligible low-cost App Service configurations
- minimize unnecessary plans
- reuse a compatible Linux plan when practical
- keep telemetry volume modest
- inventory resources after deployment work
- distinguish stopping an app from removing billable plan capacity

## App Service plans

A stopped web application can still sit on a billable App Service plan.

After operational verification:

1. record the active plan and application states
2. keep required public services available for the intended review window
3. scale down when practical
4. remove paid or orphan resources when no longer required
5. verify the resource group after cleanup

## Telemetry

Avoid generating unnecessary high-volume logs or synthetic traffic.

Keep monitoring focused on operational validation.

## Resource inventory

Maintain a simple table during deployment:

| Resource | Type | Plan/tier | State | Purpose |
|---|---|---|---|---|
| `netpulse-starter-f13755` | Web App | Shared Linux Free F1 plan | Running | Starter deployment baseline |
| `netpulse-cloud-f13755` | Web App | Shared Linux Free F1 plan | Running | Primary monitoring application |
| `netpulse-status-f13755` | Web App | Shared Linux Free F1 plan | Running | PHP Status Node |
| `netpulse-linux-f1-plan` | App Service Plan | Free F1 | Ready | Shared Linux hosting |
| `netpulse-cloud-insights` | Application Insights | Workspace-based | Active | .NET request/dependency telemetry and availability results |
| `netpulse-cloud-logs` | Log Analytics workspace | PerGB2018 | Active | 30-day telemetry store with 0.1 GB/day cap |
| `netpulse-php-health` | Standard web test | Five-minute frequency, one location | Enabled | External PHP `/health` availability |
