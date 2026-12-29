# Sentinel project memory

Repository-wide memory. Branch-local work is labeled as such; nothing here
claims a branch or PR is merged unless it says so with a merge commit.

## What Sentinel is

Marketplace monitoring for collectors: configured searches run on a schedule
in a Worker, query pluggable providers (eBay, Discogs, Mercado Livre, ...),
detect new listings and price drops, and notify through an inbox-style UI.
Domain: Workspace -> Collections -> Searches -> Listings. It was born from
hunting the rare book "Rock Raro Volume 1". Activity-driven, not CRUD.

## Repository state

- Public, MIT. Default branch `master` (renamed from `main` on 2026-12-13 by
  owner decision). Ruleset "master protection" active: pull request required,
  0 required approvals, required status checks `dotnet-build`, `dotnet-test`
  and `docker-build`, force-push and deletion blocked, no bypass. Actions
  workflow permissions read-only; fork workflows require approval for all
  external contributors; secret scanning and push protection enabled.
- Architecture foundation merged to `master` on 2026-12-13 via PR #1, merge
  commit `4e6a9deb` (branch `foundation/architecture` kept): documents, ADRs
  and the .NET 11 scaffold, CI green on the merged head.
- Branch `docs/domain-decisions` (this branch) records domain decisions
  Q1–Q16 in `docs/domain/decisions.md`. It is **not merged**; merge is a
  separate owner decision.

## Decisions (owner, 2026-12-13)

Architecture equals the sibling repositories (Rockpedia, Auth-Gateway,
AI-Gateway), decided item by item:

1. Default branch is `master`.
2. PostgreSQL (supersedes the README's SQLite v1).
3. Blazor WASM + MudBlazor + Sentinel-owned confidential BFF, login via
   Auth-Gateway (supersedes the README's Blazor SSR). Tokens never reach the
   browser; local identity keyed by validated `iss + sub`; never link by
   email; Sentinel owns local profile, roles and permissions.
4. Project structure: `Sentinel.Domain`, `Sentinel.Application`,
   `Sentinel.Infrastructure`, `Sentinel.Api` (Minimal APIs, single write
   entry point, hosts the BFF), `Sentinel.Web` (Blazor WASM + MudBlazor),
   `Sentinel.Worker` (scheduled scanning), `Sentinel.AppHost` (Aspire +
   Docker in DEV, PostgreSQL), `tests/` (supersedes the README's five
   projects Api/Web/Worker/Core/Infrastructure).
5. Baseline: .NET 11, Aspire + Docker in DEV, Clean Architecture + Vertical
   Slice + lightweight CQRS, EF Core, mandatory CI on `master`, code and UI
   in English always, `AGENTS.md` + `PROJECT_MEMORY.md` + `docs/` with ADRs.

Preserved from the README: the domain above, pluggable `ISearchProvider`,
new-listing and price-drop detection, inbox, Api as single write entry point,
no Repository Pattern / AutoMapper / MediatR, FluentValidation, native DI,
use-case oriented design.

## Domain decisions (owner, 2026-12-13, Q1–Q16, defaults D1–D4)

Full text in `docs/domain/decisions.md`. Summary: one private Workspace per
user (Q1); open registration via Auth-Gateway, Workspace created on entry
(Q2); Collection optional (Q3); any keyword matches, excluded terms block
(Q4); no maximum-price filter, price only alerts on drops (Q5); all
providers always, Search does not select providers (Q6); Listing identity is
provider + external ID, no cross-provider merging (Q7); price-drop threshold
parameterizable per Search, percentage and money amount, whichever hits
first (Q8); inbox states new/read/ignored/saved, ignored returns on a price
drop within the threshold (Q9); daily email digest, no email per listing
(Q10); run frequency parameterizable per Search (Q11); Discogs is the first
provider (Q12); history kept forever, including price history (Q13); soft
delete (Q14); same pages for every role, no separate admin area (Q15,
resolving the former pending proposal in `AGENTS.md`); public integration
API authenticated by API key, scoped to creating a Search and reading
results (Listings/alerts), e.g. Rockpedia monitoring a Title (Q16). Q5, Q6 and Q10
supersede the README's earlier max-price field, per-Search provider
selection and optional per-Search email.

Defaults (owner, 2026-12-13; initial values only, all editable): new Search
price-drop threshold 5% or R$ 10, whichever hits first, editable per Search
(D1); new Search runs once a day, editable per Search (D2); daily digest at
07:00 in the user's timezone, editable per user (D3); API key belongs to the
user/Workspace, not the integrating application (D4).

Still open (proposals, not decided): Q16 details beyond D4 — fine scopes,
rate limits, webhooks.

## Deferred final phase (not decided now)

Local-machine validation, hosting/HML/PRD delivery, and which Auth-Gateway
upstream providers are enabled. These gates stay closed until construction is
ready for them.

## Next steps

Owner review and merge decision for the domain-decisions PR; then
construction slices with owner approval, item by item (domain, persistence,
use cases, Discogs provider, UI), each with green CI on its exact head.

## Rockpedia ecosystem membership — owner-confirmed (2026-12-22)

This repository is an active component of the **Rockpedia ecosystem**. The
complete active component set is:

- **Rockpedia** — central catalog/product.
- **Auth-Gateway** — shared authentication component.
- **MusicHub** — reusable music-provider integration and discovery component.
- **AI-Gateway** — AI gateway component.
- **Sentinel** — marketplace-monitoring component.

This is an ecosystem-membership statement, not a claim that every component
has a direct runtime dependency on every other component. Each repository
retains its own product scope and authoritative project decisions; cross-repo
dependencies and integration contracts must be explicit and verified.

**Out of scope:** Forge is not part of the Rockpedia ecosystem or this
ecosystem-governance scope. A possible future adaptation of Forge to shared
practices would require a separate decision and does not make it a current
member. Historical/reference repositories RockLibV2, RockLib-V1, RockLibNew
and RockCatalog are not active ecosystem components.

When consulting or updating cross-repository context, use this exact
five-repository membership list. Do not infer membership from architectural
similarity, shared tooling, or historical lineage.


## Ecosystem SSE-only architecture adoption — documentation branch (2026-12-25)

- Branch: `docs/adopt-sse-only-architecture-2026-12-25`, based on `master` at `a71460b4b57eedcbce89c3f3dd05332fc9dbf0c7`; proposed work is not integrated.
- Added accepted ADR-005 adopting SSE as the exclusive transport for future one-way server-to-browser live updates. HTTP remains authoritative for commands and reads.
- Sentinel's dashboard/inbox remain planned; this decision does not add an SSE endpoint or change functional roadmap progress. Future streams must enforce Workspace/user authorization and bounded lifecycle behavior.
- Default-branch code search for `SignalR` returned no matches at the recorded base SHA. No SignalR migration or runtime implementation is claimed.
- README, architecture index and roadmap link to ADR-005. No runtime code changed.


## Validated merged-branch cleanup harmonization — 2026-12-29

- Proposed on branch `automation/validated-branch-cleanup-2026-12-29`; this work is not integrated until its pull request is merged.
- The cleanup workflow now supports immediate post-merge validation, scheduled backfill of successful exact-SHA push validations, and controlled manual verification by validation run ID (manual mode defaults to dry-run).
- Deletion is limited to one confirmed merged same-repository PR for the exact validated merge SHA. Open-PR heads, protected/retained branches, and source branches whose current head differs from the merged PR head are preserved.
- No branch was deleted by this change. The workflow change itself requires review and exact-SHA CI before merge.


## Branch cleanup PR validation — 2026-12-29

- PR #24 is open against `master`; current proposed head: `7579d898e348b771b2335401597555783f289954`.
- Exact-head GitHub Actions validation run [52579271357](https://github.com/marcosbrandi/Sentinel/actions/runs/52579271357) completed successfully.
- This confirms the repository's configured CI for the PR head only. The cleanup workflow has not yet been merged or executed; no branch deletion is claimed.
