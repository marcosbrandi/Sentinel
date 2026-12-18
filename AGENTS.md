# Sentinel repository agent instructions

The canonical repository-wide project memory is `PROJECT_MEMORY.md`. It belongs
to the repository, not to one branch. It must describe the state of all
relevant branches and clearly separate branch-local work from
integrated/default-branch state.

## Coupled projects

Sentinel is a sibling of Rockpedia, Auth-Gateway and AI-Gateway and follows the
same architecture and repository standards. Sentinel is an Auth-Gateway
consumer: before any task touching identity, OIDC, client registration, BFF,
sessions, cookies or logout, read the latest Auth-Gateway `PROJECT_MEMORY.md`
and the applicable contracts there. Do not re-decide what those documents
already decide.

## Mandatory preflight

1. Confirm the repository and task-owning branch from live GitHub refs; the
   default branch is `master`.
2. Read `PROJECT_MEMORY.md`, `README.md` and applicable `docs/architecture/`.
3. Fetch the exact current head SHA and inspect open PRs and CI for that SHA.
4. Search existing branches and documents for already-made decisions before
   marking anything pending. If there is doubt or contradiction, ask the owner
   instead of deciding alone.

## Standing conventions

- All code and UI text in English, always: names, comments, XML docs, error
  messages, test names and interface text. Localization is a future branch.
- Clean Architecture + Vertical Slices + lightweight CQRS. Domain is
  independent; Application owns use cases and ports; Infrastructure implements
  persistence and provider adapters; Api is the HTTP/BFF boundary and the
  single write entry point; Web is presentation only; Worker runs scheduled
  scans and writes through the Api.
- No Repository Pattern, no AutoMapper, no MediatR. FluentValidation for
  validation, native ASP.NET Core DI, manual DTO mapping.
- Use-case oriented design, not CRUD: features are actions (Create, Run,
  Pause, Resume, Mark as Read), organized as vertical slices.
- MudBlazor is the standard component library for Web pages and layouts.
- Same pages, routes and endpoints for every role; only what is
  editable/shown changes, with no separate admin area (domain decision
  Q15, decided 2026-12-13; see `docs/domain/decisions.md`).
- Legacy content (`legacy.zip`, playbook drafts) is never carried into new
  code. New code is written fresh against the decided architecture.
- Tokens never reach the browser. The browser gets only a Secure HttpOnly
  host-only session cookie from the Sentinel-owned confidential BFF. Local
  users are keyed by validated `iss + sub`, never linked by email. Sentinel
  owns its local profile, roles and permissions. No parallel local login.

## Change rules

- One decision per question. A short affirmative covers only the step just
  proposed, never the merge or the next slice bundled after it.
- Never record a proposal as the owner's decision. Mark items as decided,
  proposed, or open.
- Every substantive change updates `PROJECT_MEMORY.md` on the branch where the
  work occurs. Never describe branch-only work as integrated or an open PR as
  merged.
- CI evidence applies only to the exact SHA tested.
- Do not store secrets, tokens, private keys or personal data.
- Do not merge, rebase, cherry-pick, reset, force-push, retarget, close or
  delete branches/PRs without explicit authorization.
- Construction proceeds in approved slices. Local-machine validation,
  hosting/HML/PRD and Auth-Gateway upstream provider selection are grouped
  into a final phase; do not reopen them at each step.

## Mandatory closeout

1. Re-fetch the branch head after the final write.
2. Verify CI for that exact SHA.
3. Update `PROJECT_MEMORY.md` and the relevant README/ADR before handoff.
4. Record exact branch, SHA, changed files, validation evidence and remaining
   gates, and state whether anything is still running.

## UI standard — shared across the ecosystem (owner, 2026-12-17)

All of the owner's projects follow the same MudBlazor UI pattern:

- MudBlazor is the component library for pages, layouts, navigation, forms, tables, dialogs and dashboard visualizations.
- The home page is a MudBlazor dashboard component — statistics with charts and stat cards, expandable and filterable, with drill-down — not a static landing page.
- The app bar shows the logged-in user icon/menu at the top-right (profile, settings, sign out). Before Auth-Gateway login lands, the Development-only admin-mode toggle occupies that role; afterwards the logged-in role decides what is editable.
- Same pages, routes and endpoints for Admin, regular user and Visitor — the only difference is what is editable or shown; never a separate admin area.
- All code and UI text in English, always and without exception; localization is a future stage.

- Technical reference for evaluating Blazor dashboard/component libraries: https://adminlte.io/blog/blazor-admin-dashboard-templates/ — evaluate and suggest libraries from it when dashboard work comes up. MudBlazor remains the ecosystem standard unless the owner decides otherwise. Candidates worth evaluating: Radzen (charts/data grid), ApexCharts-style charts, and TabBlazor shell/layout ideas. Premium templates are visual reference only; no adoption without an explicit owner decision.
- Visual template reference: https://mudblazorwithjwt.azurewebsites.net/personal/dashboard — dashboard shell (app bar with user avatar/menu top-right, left navigation drawer with sections, breadcrumb, stat cards/charts) and its login component (centered Sign In card) as template references.
