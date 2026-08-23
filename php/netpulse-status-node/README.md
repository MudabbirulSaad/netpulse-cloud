# NetPulse PHP Status Node

The Status Node is the separately deployable PHP companion for NetPulse Cloud.

Azure App Service uses the tracked `default` NGINX site configuration and the startup command below so public requests follow the same front-controller behavior as local development:

```bash
cp /home/site/wwwroot/default /etc/nginx/sites-available/default && service nginx reload
```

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
