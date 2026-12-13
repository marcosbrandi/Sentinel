# ADR-004: Sibling project structure plus Worker

- Status: Accepted
- Date: 2026-12-13
- Decided by: repository owner

## Context

The README proposed five projects (Api, Web, Worker, Core, Infrastructure). The siblings use Domain/Application/Infrastructure/Api/Web/AppHost boundaries, and Sentinel additionally needs scheduled marketplace scanning.

## Decision

Projects: `Sentinel.Domain`, `Sentinel.Application`, `Sentinel.Infrastructure`, `Sentinel.Api` (Minimal APIs, single write entry point, hosts the BFF), `Sentinel.Web`, `Sentinel.Worker` (scheduled scanning; writes go through the Api), `Sentinel.AppHost`, plus `tests/`. The README's five-project structure is superseded. Preserved from the README: Workspace -> Collections -> Searches -> Listings, pluggable `ISearchProvider`, new-listing and price-drop detection, inbox, use-case oriented design, no Repository Pattern / AutoMapper / MediatR, FluentValidation and native DI.

## Consequences

Dependency direction follows Clean Architecture; features are vertical slices across the participating projects. Domain entities, persistence and providers land in later approved slices.
