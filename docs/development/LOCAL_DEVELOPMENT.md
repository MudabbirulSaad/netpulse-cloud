# Local Development

## Prerequisites

- .NET 8 SDK
- an IDE or editor with C# support
- PHP 8.x for the companion service
- Git
- an Azure account only when testing cloud deployment

## Restore and build

```bash
dotnet restore
dotnet build -c Release
```

## Run the main application

```bash
dotnet run --project src/NetPulse.Cloud.Web
```

Open the local HTTPS/HTTP address shown by the application.

Useful local routes are `/`, `/targets`, `/diagnostics`, `/health`, and `/api/v1/status`.

## Run tests

```bash
dotnet test -c Release
```

## Run the PHP Status Node

```bash
php -S 127.0.0.1:8080 -t php/netpulse-status-node php/netpulse-status-node/router.php
```

Expected local routes:

```text
http://localhost:8080/
http://localhost:8080/health
http://localhost:8080/version
```

## Local configuration

Use safe defaults in source-controlled configuration.

Use local secret storage for any sensitive values that become necessary.

## Development checks

Before merging meaningful work:

```text
restore
build
test
format verification
dependency vulnerability scan
review staged diff
review documentation impact
```

Lint the PHP application with:

```bash
find php/netpulse-status-node -name '*.php' -exec php -l {} \;
```

Verify that `/`, `/health`, `/version`, and `/assets/site.css` succeed; unknown routes and direct implementation paths such as `/router.php`, `/lib/runtime.php`, and `/default` must return a controlled error without exposing source or configuration.

## Troubleshooting

If the web project fails to start:

1. verify .NET 8 is installed
2. inspect startup exceptions
3. confirm configuration binding
4. check occupied local ports
5. rebuild from a clean state if necessary

If PHP fails to start:

1. verify `php --version`
2. run syntax checks
3. confirm the document root
4. inspect routing/front-controller behavior
