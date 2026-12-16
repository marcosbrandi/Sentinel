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
- Domain decisions Q1–Q16 merged via PR #2 (merge commit `28a25ea6`) and
  defaults D1–D4 via PR #3 (merge commit `3b154546`, current `master` head).
- Branch `feat/domain-persistence` (this branch, **not merged**) implements
  slice 1, domain and persistence, approved by the owner on 2026-12-13:
  Workspace (one per user, iss + sub), Collection, Search (Q3–Q6, Q8, Q11,
  D1, D2), Listing with inbox states (Q7, Q9), PriceHistory (Q13), ApiKey
  hash-only (Q16, D4); EF Core/PostgreSQL with the initial migration,
  soft delete (Q14), UUIDv7, snake_case, partial unique indexes and
  RESTRICT foreign keys; domain tests for the applicable Q/D rules. No UI,
  no Worker execution, no provider, no new endpoints, no auth wiring.
- PR #4 is open and unmerged at HEAD
  `8f4c6f509b602584d803073ce6320c7dcafebd00`. Its currency-safe price
  threshold correction is implemented and all required GitHub Actions checks
  passed on that exact SHA in run #24 (`dotnet-test`, `dotnet-build`,
  `docker-build`). This is validation evidence, not merge approval.
- PR #5 (`docs/rockpedia-title-release-integration`) is open and unmerged
  at HEAD `ad02bf57df0e06ec7b70bc3d5954ac63c153389b`; CI run #20 passed on
  that exact SHA. It records the future Rockpedia integration direction.
- RockPedia PR #31, which records the corresponding future Sentinel feature
  and Title/Release-only scope, was merged on 2026-12-14 with merge commit
  `fd62443eb2bd00e8207f50630a278b549f222f2a`.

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
results (Listings/alerts), e.g. Rockpedia monitoring a Title or Release
(Q16). Q5, Q6 and Q10 supersede the README's earlier max-price field,
per-Search provider selection and optional per-Search email.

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

Owner review and merge decision for slice 1 (domain/persistence); then
construction slices with owner approval, item by item (use cases/API,
Discogs provider + Worker, inbox/UI, daily digest, public API key API), each
with green CI on its exact head. PR #4's currency correction has passed CI;
the owner review and explicit merge decision are still outstanding. PR #5
also remains open pending owner decision.

## Slice 1 review status — currency-safe price thresholds (2026-12-16)

PR #4 (`feat/domain-persistence`) remains open and unmerged. The initial
review found that the absolute amount threshold was applied without checking
the listing currency against `ThresholdCurrency`.

The issue is corrected on this PR branch:
- `Search.IsPriceDrop` receives the observed listing currency.
- The percentage threshold remains currency-independent, but is evaluated
  only when both price observations have the same known currency.
- The absolute amount threshold applies only when the listing currency
  matches `ThresholdCurrency`.
- `Listing.ApplyObservedPrice` suppresses the comparison when the observed
  currency is missing or differs from the previous observation. It still
  records the observation; a missing currency is retained as null in that
  PriceHistory row, while the Listing keeps its last known currency value.
- Domain tests cover matching/mismatching/missing currencies, percentage
  threshold behavior in a non-configured currency, and changed/missing
  currency observations.

Implementation commits: `ccd8aa52e00d85818ffa36f3bf54330c3db733dc`,
`3679e4df9c3aeea2a3757655ecc8cf367acf38db`, and
`5f488d90cb4885568d6fcbb725978ad1105daee7`. The resulting PR HEAD is
`8f4c6f509b602584d803073ce6320c7dcafebd00`; GitHub Actions run #24
(`49288365023`) completed successfully on this exact SHA, with all three
required jobs (`dotnet-test`, `dotnet-build`, `docker-build`) successful.

A formal GitHub REQUEST_CHANGES review could not be submitted because the
linked account is the PR author. CI success does not replace owner review or
authorize merge. Keep PR #4 open until the owner explicitly decides.
