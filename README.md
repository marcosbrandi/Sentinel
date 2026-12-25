# Sentinel

Sentinel is an activity-driven marketplace monitoring platform for collectors. It monitors configured searches across enabled marketplaces, detects new listings and price drops, and presents relevant activity through an inbox and a daily email digest.

Sentinel is not tied to a single marketplace or item category. Its domain is:

```text
Workspace → Collections → Searches → Listings
```

## Project progress overview

**Estimated overall functional progress: 10%.** The platform foundation and solution structure are established; monitoring capabilities remain to be implemented.

| Phase | Progress |
|---|---:|
| Platform and solution foundation | 100% |
| Domain model and application use cases | 0% |
| API and BFF | 0% |
| Marketplace scanning and Worker | 0% |
| Search provider adapters | 0% |
| Web UI and notifications | 0% |
| Public integration API and operations | 0% |

See the [detailed project roadmap](docs/project-roadmap.md) for planned deliverables and acceptance criteria.

## Product behavior and domain rules

- Each user owns one private Workspace. Collections, Searches, Listings and inbox activity are private to that user.
- A Search may exist without a Collection; Collections are optional organizational groupings.
- Search keywords use OR matching: any keyword may match. Excluded terms always block a candidate.
- There is no maximum-price filter.
- Every Search runs against all enabled providers; provider selection is not configured per Search.
- Listing identity is provider + external ID. Similar items on different marketplaces remain distinct Listings.
- Each Search owns its editable price-drop threshold and scan interval. A new Search defaults to a 5% or R$ 10 threshold (whichever is reached first) and a daily scan; these are editable defaults, not fixed rules.
- The inbox tracks new, read, ignored and saved states. An ignored Listing can return when its price drops according to the Search threshold.
- Listing and price history are retained; ended listings are marked ended rather than deleted. Deletion is soft delete.
- Notifications outside the inbox use a daily email digest, not one email per listing. The initial digest time is 07:00 in the user's timezone and is editable per user.
- Discogs is the first provider planned for implementation. Other providers follow in later slices.
- Registration is through Auth-Gateway. Sentinel owns its local profile, roles and authorization; identity mapping uses validated `iss + sub`, never email alone.
- The public integration API uses a user/Workspace-owned API key. The decided initial scope is create a Search and read results (Listings and alerts); finer scopes, rate limits and webhooks remain open.

The authoritative domain decisions are recorded in [docs/domain/decisions.md](docs/domain/decisions.md). Do not reintroduce superseded proposals such as maximum-price filtering, per-Search provider selection or per-listing email notifications.

## Architecture baseline

Sentinel follows the sibling repository architecture:

- .NET 11 / C# 15
- Clean Architecture + Vertical Slices + lightweight CQRS
- ASP.NET Core Minimal APIs; the API is the single write entry point and hosts the BFF
- Blazor WebAssembly + MudBlazor behind the BFF, with login via Auth-Gateway
- PostgreSQL + EF Core
- Separate Worker for scheduled marketplace scanning; writes go through the API
- .NET Aspire orchestration and Docker-backed workloads in development
- FluentValidation and native ASP.NET Core dependency injection
- Mandatory CI on `master`; code and UI text in English

The accepted platform and database decisions are [ADR-001](docs/architecture/adr-001-platform-baseline.md) and [ADR-002](docs/architecture/adr-002-postgresql.md). The BFF/UI decision is [ADR-003](docs/architecture/adr-003-blazor-wasm-bff-auth-gateway.md).

## Live UI updates

The future activity dashboard and inbox will use SSE as the exclusive server-to-browser live-update transport when a concrete feature requires it. Commands and authoritative reads remain on HTTP; SignalR is rejected. This does not imply that an SSE endpoint is implemented in the current scaffold. See [ADR-005](docs/architecture/adr-005-live-ui-updates-sse.md).

## Solution structure

The canonical solution is `Sentinel.slnx`, not `Sentinel.sln`. It contains seven application projects:

| Project | Responsibility |
|---|---|
| `Sentinel.Domain` | Domain entities and invariants; no infrastructure dependencies |
| `Sentinel.Application` | Use cases, ports and validation |
| `Sentinel.Infrastructure` | EF Core persistence, marketplace providers and email integration |
| `Sentinel.Api` | Minimal API, single write entry point and BFF host |
| `Sentinel.Web` | Blazor WebAssembly + MudBlazor interface |
| `Sentinel.Worker` | Scheduled search execution and marketplace scanning |
| `Sentinel.AppHost` | Aspire orchestration for development |

Tests are organized under `tests/`. See [ADR-004](docs/architecture/adr-004-project-structure.md) for the accepted project boundaries. The earlier five-project/Core-based proposal is superseded.

## Current status and validation

The architecture decisions and solution structure are established. Domain implementation, provider adapters, scheduled scanning, API use cases, BFF integration, UI workflows and production operations must be tracked against verified code and CI on the current branch. A successful restore/build/test workflow does not by itself prove marketplace access, scheduled execution, email delivery, local Aspire operation or production readiness.

Before relying on an implementation claim, inspect the current `master` SHA, relevant source code and exact-SHA CI evidence. The project memory and repository instructions provide the required workflow.

## Architecture and domain references

- [Architecture decision index](docs/architecture/README.md)
- [Domain decisions](docs/domain/decisions.md)
- [ADR-001 — Platform baseline](docs/architecture/adr-001-platform-baseline.md)
- [ADR-002 — PostgreSQL](docs/architecture/adr-002-postgresql.md)
- [ADR-003 — Blazor WASM, BFF and Auth-Gateway](docs/architecture/adr-003-blazor-wasm-bff-auth-gateway.md)
- [ADR-004 — Project structure](docs/architecture/adr-004-project-structure.md)
- [Project memory](PROJECT_MEMORY.md)
- [Agent and contributor instructions](AGENTS.md)

## License

See [LICENSE](LICENSE).
