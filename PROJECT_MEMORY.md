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
results (Listings/alerts), e.g. Rockpedia monitoring a `Title` or a `Release` (Q16). Q5, Q6 and Q10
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


## Future Rockpedia integration (owner decision, 2026-12-14)

Sentinel is being developed initially as an independent repository/product,
but its planned long-term role is to become a feature of Rockpedia. This is
an explicit product and integration direction; it does not mean that the
repositories are being merged now.

The monitoring target is strictly limited to Rockpedia catalog entities
`Title` and `Release`. Sentinel must not monitor `Artist`, `Person` or
`Song` directly. Any relationship to those entities is indirect, through a
monitored Title or Release.

The future Rockpedia integration API must therefore accept a Rockpedia
`Title` or `Release` identifier as the monitoring target. The existing Q16
integration capability (API-key-authenticated creation of Searches and
reading Listings/alerts) must be shaped around these two target types.
Preserve Sentinel's own domain and data ownership; integration details such
as identifier representation, lifecycle synchronization, fine-grained
API scopes, rate limits and webhooks remain to be designed.

Until that integration is implemented, Sentinel's independent collector
workflow remains valid. Do not interpret this direction as authorization
to merge repositories or as a decision to monitor other Rockpedia entities.


## Persistent memory maintenance policy (owner instruction, 2026-12-14)

Keep `PROJECT_MEMORY.md` current as the repository-wide source of truth.
For every project change handled in this repository workflow, update the
memory in the same change set/PR whenever the change affects decisions,
requirements, architecture, domain behavior, implementation status,
branches/PRs, validation evidence, or known blockers.

Maintenance rules:
- Record owner-approved decisions as authoritative; clearly label proposals,
  assumptions and unresolved questions as such.
- Distinguish planned, in-progress, implemented, validated and merged work.
- Record the relevant branch/PR and exact validation status when applicable;
  never imply that a change is merged or verified before evidence supports it.
- Preserve useful history, but make the latest state and superseding decisions
  easy to identify. Correct stale statements when they could mislead.
- Update the memory alongside the code/docs change, not as a later optional
  cleanup. For changes that do not alter project knowledge or status, no
  artificial memory entry is required.
- When work spans related repositories, update each repository's own memory
  with its side of the decision and the cross-repository contract.

This is an ongoing working rule for future project work. It does not create
an autonomous background watcher; updates are made as project changes are
performed through the available repository workflow.
