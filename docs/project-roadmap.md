# Sentinel — Project Roadmap

**Status:** Architecture decisions and the seven-project solution structure are established. Product implementation and real marketplace/runtime validation remain future work. Percentages are provisional functional-scope estimates, not code metrics or production-readiness claims.

## Progress overview

| Phase | Progress | Scope |
|---|---:|---|
| Platform and solution foundation | 100% | .NET 11, PostgreSQL, Aspire/Docker direction, ADRs and seven-project scaffold |
| Domain model and application use cases | 0% | Workspace, Collection, Search, Listing, inbox and lifecycle rules |
| API and BFF | 0% | Minimal API write boundary, validation, Auth-Gateway session integration |
| Marketplace scanning and Worker | 0% | Scheduling, orchestration, deduplication and price history |
| Search provider adapters | 0% | Discogs first, followed by other approved marketplaces |
| Web UI and notifications | 0% | Activity dashboard, inbox, search management and daily digest |
| Public integration API and operations | 0% | Workspace-owned API keys, consumer access, production operations |

**Estimated overall functional progress: 10%.** The foundation is established, but the monitoring product has not yet been delivered.

## Phase 0 — Platform and solution foundation

- [x] Establish the .NET 11 / C# 15 baseline.
- [x] Accept PostgreSQL as the database (ADR-002).
- [x] Accept Blazor WebAssembly + MudBlazor behind a BFF with Auth-Gateway login (ADR-003).
- [x] Accept the seven-project structure, including the separate Worker (ADR-004).
- [x] Create the `Sentinel.slnx` solution scaffold and repository documentation.
- [ ] Validate the local Aspire + Docker topology.

## Phase 1 — Domain model and application use cases

- [ ] Implement Workspace ownership and user isolation.
- [ ] Implement optional Collections.
- [ ] Implement Search matching, excluded terms, threshold and interval rules.
- [ ] Implement Listing identity, lifecycle, inbox states and permanent price history.
- [ ] Implement soft-delete and audit behavior.

## Phase 2 — API and BFF

- [ ] Implement vertical-slice API use cases and validation.
- [ ] Keep the API as the single write entry point.
- [ ] Implement BFF login/session/logout integration with Auth-Gateway.
- [ ] Enforce local profile, role and resource ownership rules.

## Phase 3 — Marketplace scanning and Worker

- [ ] Implement per-Search scheduling.
- [ ] Implement provider orchestration, timeout and resilience policies.
- [ ] Detect new Listings and price changes without cross-provider merging.
- [ ] Persist scan outcomes and provider diagnostics.

## Phase 4 — Search provider adapters

- [ ] Implement Discogs as the first provider.
- [ ] Add further marketplace adapters through the provider contract.
- [ ] Validate real provider behavior, rate limits and failure handling.

## Phase 5 — Web UI and notifications

The approved live-update transport for future one-way browser notifications is SSE + HTTP, as recorded in [ADR-005](architecture/adr-005-live-ui-updates-sse.md). No endpoint is implemented by this decision.

- [ ] Implement activity dashboard and inbox states.
- [ ] Implement Search and Collection management.
- [ ] Implement Listing detail and user actions.
- [ ] Implement the daily email digest at the user's configured timezone/time.

## Phase 6 — Public integration API and operations

- [ ] Implement user/Workspace-owned API keys.
- [ ] Expose the decided initial scope: create Search and read Listings/alerts.
- [ ] Validate consumer integration, authorization and rate limiting.
- [ ] Complete local runtime, deployment, observability, backup/restore and security validation.

## Evidence and authority

- [Architecture decisions](architecture/README.md) — accepted ADR index.
- [Domain decisions](domain/decisions.md) — owner-approved domain behavior.
- [Project memory](../PROJECT_MEMORY.md) — current repository context and verified work.
- Revise estimates only when accepted deliverables are merged and validated.
