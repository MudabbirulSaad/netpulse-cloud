# NetPulse PHP Status Node

The Status Node is the separately deployable PHP companion for NetPulse Cloud.

## Routes

- `/` — runtime status page
- `/health` — lightweight JSON health contract
- `/version` — release and PHP runtime identity

## Local run

```bash
php -S 127.0.0.1:8080 router.php
```

## Configuration

```text
NETPULSE_DEPLOYMENT_LABEL
NETPULSE_BUILD_IDENTIFIER
NETPULSE_PRIMARY_NODE_URL
```

Only a valid HTTPS primary-node URL is rendered. No secrets are required.
