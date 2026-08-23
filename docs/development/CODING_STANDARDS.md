# Coding Standards

## C#

- target .NET 8
- enable nullable reference types
- prefer async APIs for network operations
- pass `CancellationToken` through external operations
- use dependency injection
- use `IHttpClientFactory`
- keep controllers/pages thin
- keep domain models free from web-framework concerns
- use structured logging
- avoid catch-all exception swallowing

## Validation

Validate at the boundary.

Do not allow invalid network targets to reach infrastructure services.

## Error handling

Differentiate:

- invalid user input
- expected probe failure
- external timeout
- unexpected application error

## Naming

Use clear product/domain names rather than implementation abbreviations.

## Tests

New behavior should include tests where deterministic coverage is practical.

## Documentation

Durable architecture changes require documentation updates.

Major tradeoffs should use an ADR under `docs/decisions/`.

## PHP

- keep the companion application small
- validate route behavior
- avoid embedded secrets
- keep status responses deterministic
- use supported PHP 8.x syntax
