# Sentinel — Project Roadmap

**Baseline date:** 2026-12-19  
**Canonical branch:** `master`  
**Tracking issue:** [#9](https://github.com/marcosbrandi/Sentinel/issues/9)  
**Status:** Initial baseline; estimates are provisional and distinguish merged foundation from open implementation PRs.

## Project autonomy and README synchronization

This project owns its scope, architecture, priorities, roadmap, acceptance criteria and releases independently. Other projects are integration partners, not governance authorities. Record cross-project dependencies as versioned contracts, risks and integration status; each owner validates its own deliverables with repository evidence. Contract changes require coordination, not unilateral changes to another project's priorities.

After each completed activity, update this roadmap and its tracking issue. Keep the master README's compact phase/percentage table and roadmap link synchronized with this document; do not duplicate task details there. Update the README through a PR, respecting branch protection. Percentages remain estimates, not production-readiness claims.

## Purpose and measurement rules

Sentinel is an activity-driven marketplace monitoring service for collectors. Users define Searches; a Worker queries pluggable providers, detects new listings and price drops, and delivers activity through an inbox and daily digest. It is not a generic CRUD application.

- Domain: Workspace → Collections → Searches → Listings.
- One private Workspace per user; records are isolated by user.
- Every Search runs against all enabled providers; provider selection is not per Search.
- A Listing is provider + external ID; no cross-provider merging.
- Discogs is the first provider.
- Open PRs and unmerged domain decisions are not counted as integrated.
- Update this roadmap and its tracking issue after every completed activity, with exact branch/SHA/CI evidence and cross-project impacts.
- Percentages are provisional estimates, not test coverage or production-readiness claims.

## Executive baseline

| Workstream | Estimate | State |
|---|---:|---|
| Architecture and repository foundation | 100% | Foundation merged |
| Domain decisions and domain model | 40% | Decisions documented on an unmerged branch; domain slice PR open |
| PostgreSQL persistence | 35% | Initial implementation in open PR |
| API and use cases | 5% | Planned |
| Background Worker and scheduling | 0% | Not implemented |
| Search provider framework and Discogs | 0% | Contract planned; no integrated provider confirmed |
| Blazor/MudBlazor UI and inbox | 0% | Scaffold/foundation only |
| Auth-Gateway and user isolation | 10% | Architecture decided; runtime integration pending |
| RockPedia integration API | 10% | Scope decided; implementation pending |
| Runtime and production operations | 20% | CI foundation exists; local/production gates deferred |

**Provisional overall progress: 22%.** This reflects foundation and early domain/persistence work; no end-to-end monitoring workflow is complete.

## Phases and activities

### Phase 0 — Architecture and repository foundation
**Estimate: 100% — merged**

- [x] .NET 11, Clean Architecture, Vertical Slices and lightweight CQRS.
- [x] PostgreSQL, EF Core, Aspire + Docker development direction.
- [x] API as the single write entry point; separate Worker.
- [x] Blazor WASM + MudBlazor behind a Sentinel-owned BFF.
- [x] CI and master branch protection.
- [x] ADRs and architecture foundation merged through PR #1.

### Phase 1 — Domain decisions and core model
**Estimate: 40% — decisions/implementation not fully integrated**

- [x] Owner decisions Q1–Q16 documented on branch `docs/domain-decisions`.
- [ ] Merge/resolve domain decision documentation through its owning PR (currently branch-specific; verify live PR).
- [ ] Implement Workspace aggregate and private ownership.
- [ ] Implement Collection aggregate (optional grouping).
- [ ] Implement Search aggregate with Run/Pause/Resume and matching criteria.
- [ ] Implement Listing identity, deduplication, ended state and permanent price history.
- [ ] Implement inbox states: new/read/ignored/saved.
- [ ] Implement soft delete and user-scoped invariants.

### Phase 2 — PostgreSQL persistence
**Estimate: 35% — initial slice in open PR**

- [ ] Complete EF Core mappings and initial migration.
- [ ] Enforce unique provider + external listing ID.
- [ ] Implement price history and durable scan state.
- [ ] Add concurrency-safe upsert/deduplication.
- [ ] Add integration tests using PostgreSQL.
- [ ] Validate migrations and persistence lifecycle.

### Phase 3 — API and application use cases
**Estimate: 5% — not implemented**

- [ ] Search create/update/delete/list and Run/Pause/Resume.
- [ ] Listing list/detail, Mark as Read, Ignore Similar and Save.
- [ ] Validation and consistent error contracts.
- [ ] API as single write entry point for Web and Worker.
- [ ] User/Workspace authorization on every use case.
- [ ] Public integration API: create Search and read Listings/alerts only, subject to final API-key details.

### Phase 4 — Background Worker and scheduling
**Estimate: 0% — not started**

- [ ] Per-Search scheduling and run frequency.
- [ ] Provider orchestration with bounded parallelism, timeouts and cancellation.
- [ ] Persist scan attempts and provider health.
- [ ] Detect new listings and price changes.
- [ ] Retry transient failures without duplicating listings or alerts.
- [ ] Worker lifecycle, leases and multi-instance safety.

### Phase 5 — Search provider framework
**Estimate: 0% — not started**

- [ ] Define and test `ISearchProvider` contract.
- [ ] Implement Discogs first, after official API/terms validation.
- [ ] Add provider capability and enablement model.
- [ ] Add later providers (eBay, Mercado Livre, Estante Virtual, OLX, etc.) only after feasibility review.
- [ ] Enforce that each Search queries every enabled provider.
- [ ] Provider health, latency and error reporting.

### Phase 6 — Inbox, notifications and Blazor UI
**Estimate: 0% — not started**

- [ ] Activity-driven Home dashboard.
- [ ] Inbox for new listings, price drops and provider alerts.
- [ ] Search and Collection management.
- [ ] Listing details and marketplace navigation.
- [ ] Daily email digest only; no per-listing email.
- [ ] MudBlazor responsive UI and accessibility validation.

### Phase 7 — Identity, isolation and ecosystem integrations
**Estimate: 10% — architecture decided**

- [x] Auth-Gateway login direction and local identity keyed by validated issuer + subject.
- [x] One private Workspace per signed-in user.
- [x] RockPedia integration API scope: create Search and read results.
- [ ] Implement Sentinel-owned BFF and Auth-Gateway integration.
- [ ] Enforce tenant/user isolation across API, Worker, inbox and notifications.
- [ ] Implement API-key lifecycle and narrow scopes for external integration.
- [ ] Add contract tests with Auth-Gateway and RockPedia.

### Phase 8 — Runtime, security and production readiness
**Estimate: 20% — foundation only**

- [x] Required CI and repository protections.
- [ ] Local Docker + Aspire validation.
- [ ] End-to-end monitoring workflow with PostgreSQL and Worker.
- [ ] Secrets, Data Protection, HTTPS and rate limiting.
- [ ] Backup/restore, monitoring, alerting and operational runbooks.
- [ ] HML/PRD deployment and rollback.
- [ ] Security and multi-user isolation review.

## Current queue

| Order | Activity | Priority | Status |
|---:|---|---|---|
| 1 | Reconcile open domain and persistence PRs (#4 and #5) against current master | Critical | Open; not merged |
| 2 | Finish Workspace/Search/Listing domain and persistence acceptance criteria | High | Partially implemented |
| 3 | Build API use cases and user-isolation tests | High | Not started |
| 4 | Build Worker scheduling and durable scan lifecycle | High | Not started |
| 5 | Validate Discogs API/terms and implement first provider | High | Not started |
| 6 | Build inbox and MudBlazor UI | Later | Not started |
| 7 | Auth-Gateway BFF and RockPedia integration | Later | Architecture decided; runtime pending |
| 8 | Local runtime, HML/PRD and operations | Later | Deferred |

## Open PRs and decision boundaries at baseline

- PR #4 — domain entities and PostgreSQL persistence: open, not merged.
- PR #5 — future RockPedia Title/Release integration record: open, not merged.
- Domain decisions are present on `docs/domain-decisions`; do not assume they are merged into `master`.
- Numeric defaults for price-drop threshold, run frequency and digest time remain undecided.
- Q16 details beyond create-Search/read-results (API-key ownership, fine scopes, rate limits, webhooks) remain open.
- Local execution and HML/PRD delivery remain deferred until the construction phase is ready.

## Change history

- **2026-12-19:** Initial roadmap created from current repository memory, architecture and open PR evidence. Percentages are provisional.
