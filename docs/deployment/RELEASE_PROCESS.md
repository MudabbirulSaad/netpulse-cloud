# Release Process

## Versioning

Use Semantic Versioning:

```text
MAJOR.MINOR.PATCH
```

During initial development, minor versions represent meaningful capability milestones.

## Suggested progression

```text
v0.1.0  repository and solution baseline
v0.2.0  starter deployment baseline
v0.3.0  monitoring core
v0.4.0  complete custom web experience
v0.5.0  cloud deployment baseline
v0.6.0  external configuration and health
v0.7.0  live logging and diagnostics
v0.8.0  PHP Status Node
v0.9.0  telemetry and multi-app operations
v1.0.0  verified first complete release
```

## Commit convention

Use Conventional Commits.

Examples:

```text
feat: add HTTP probe endpoint
fix: handle DNS lookup failure
docs: document deployment configuration
test: cover invalid schemes
chore: update build configuration
```

## Release gate

Before tagging:

- Release build succeeds
- automated tests pass
- version endpoint matches intended version
- documentation reflects current behavior
- no secrets are staged
- cloud deployment is verified when relevant
- operational checks are complete

## Tags

Use annotated tags.

Example:

```bash
git tag -a v1.0.0 -m "NetPulse Cloud v1.0.0"
```

## Changelog

Update `CHANGELOG.md` with user-visible and operationally meaningful changes.
