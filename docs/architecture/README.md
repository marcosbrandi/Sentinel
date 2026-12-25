# Sentinel architecture

Decisions are recorded as ADRs. Accepted ADRs are owner decisions; anything
not listed here is still open or deferred to the final phase
(local-machine validation, hosting/HML/PRD, Auth-Gateway upstream providers).

- [ADR-001](adr-001-platform-baseline.md) — .NET 11 platform baseline, Aspire and Docker in DEV
- [ADR-002](adr-002-postgresql.md) — PostgreSQL as the database (supersedes README SQLite v1)
- [ADR-003](adr-003-blazor-wasm-bff-auth-gateway.md) — Blazor WASM + MudBlazor behind a BFF, login via Auth-Gateway (supersedes README Blazor SSR)
- [ADR-004](adr-004-project-structure.md) — Sibling project structure plus Worker (supersedes README five projects)
- [ADR-005](adr-005-live-ui-updates-sse.md) — SSE-only transport for future one-way live UI updates; HTTP remains authoritative
