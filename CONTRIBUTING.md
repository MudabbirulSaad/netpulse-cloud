# Contributing

## Development flow

1. Branch from `main`.
2. Keep each change focused.
3. Build and test before merging.
4. Use Conventional Commits.
5. Update documentation when behavior or major technical decisions change.

Suggested branch prefixes:

```text
feat/
fix/
docs/
test/
chore/
refactor/
```

## Commit examples

```text
feat: add DNS probe service
fix: handle HTTP timeout result
docs: document health endpoint
test: cover invalid URL schemes
refactor: move probe contracts into core
```

Avoid vague messages such as `update`, `changes`, or `final`.

## Quality checks

```bash
dotnet restore
dotnet build -c Release
dotnet test -c Release
dotnet format --verify-no-changes
dotnet list package --vulnerable --include-transitive
```

For PHP files, run a syntax check before release.

## Documentation

Architecture and operational changes should update the corresponding document under `docs/`.

Use an Architecture Decision Record when a decision changes a durable system constraint or tradeoff.

## Security

Never include credentials, tokens, publish-profile secrets, private connection strings, or account identifiers in commits, examples, screenshots, or issue descriptions.
