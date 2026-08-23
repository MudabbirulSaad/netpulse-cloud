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
| TBD | Web App | TBD | TBD | Main application |
| TBD | Web App | TBD | TBD | PHP Status Node |
| TBD | App Service Plan | TBD | TBD | Hosting |
| TBD | Application Insights | TBD | TBD | Telemetry |
