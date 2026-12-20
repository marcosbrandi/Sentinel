# Sentinel

> **Sentinel is an activity-driven platform, not a CRUD application.**

Sentinel is a marketplace monitoring tool for collectors. It watches multiple
online marketplaces for rare items based on configured searches, and notifies
the collector when new listings appear or prices drop — so you never miss the
item you've been hunting for.

> **Architecture foundation (2026-12-13):** Sentinel follows the same
> architecture as its sibling repositories (Rockpedia, Auth-Gateway,
> AI-Gateway): .NET 11, Aspire + Docker in DEV, PostgreSQL, Clean
> Architecture + Vertical Slices + lightweight CQRS, Blazor WASM + MudBlazor
> behind a Sentinel-owned BFF with Auth-Gateway login, mandatory CI on
> `master`, code and UI in English. Decisions are recorded in
> [`docs/architecture/`](docs/architecture/README.md); where this README's
> older text conflicts (SQLite v1, Blazor SSR, five projects), the ADRs win
> and the older choices are superseded. Project state lives in
> [`PROJECT_MEMORY.md`](PROJECT_MEMORY.md).

---

## Project progress overview

**Estimated overall progress: 22%.** This is an early-stage estimate; no end-to-end monitoring workflow is complete.

| Phase | Progress |
|---|---:|
| Architecture and repository foundation | 100% |
| Domain decisions and core model | 40% |
| PostgreSQL persistence | 35% |
| API and application use cases | 5% |
| Background Worker and scheduling | 0% |
| Search provider framework | 0% |
| Inbox, notifications and Blazor UI | 0% |
| Identity, isolation and ecosystem integrations | 10% |
| Runtime, security and production readiness | 20% |

Detailed activities, evidence, priorities and acceptance criteria: [Project roadmap](docs/project-roadmap.md).

---

## Table of Contents

1. [Origin](#origin)
2. [Purpose](#purpose)
3. [Domain Model](#domain-model)
4. [Architecture](#architecture)
5. [Project Structure](#project-structure)
6. [Technical Decisions](#technical-decisions)
7. [Search Providers](#search-providers)
8. [UI Design](#ui-design)
9. [Configuration](#configuration)
10. [Naming](#naming)
11. [Roadmap](#roadmap)

---

## Origin

The idea came from a real experience: searching for a rare Brazilian rock
reference book — **"Rock Raro Volume 1"** by Wagner Xavier — across multiple
marketplaces over weeks, manually checking each site every day.

That tedious process revealed a clear need: a tool that automates the search,
runs continuously in the background, and alerts the collector the moment a
listing appears.

What started as a monitor for a single book evolved into a general-purpose
platform for any collector — rocks, vintage hi-fi, sci-fi books, vinyl records,
or anything else.

---

## Purpose

Sentinel monitors online marketplaces for items a collector is looking for.

**What it does:**

- Runs configured **Searches** on a schedule via a background **Worker**.
- Queries multiple **Search Providers** (eBay, Discogs, Mercado Livre, etc.).
- Detects **new listings** and **price drops** on previously seen items.
- Delivers notifications through an **Inbox-style** UI and a daily email digest.
- Organizes searches into **Collections** (e.g., Rock Collection, Vintage
  Hi-Fi, Sci-Fi Books).

**What it is not:**

- It is not a web scraper script.
- It is not a CRUD admin panel.
- It is not tied to a single marketplace or item type.

The domain is intentionally generic: **Workspace → Collections → Searches →
Listings**. Today it monitors for a rare book; tomorrow it can monitor for a
Sansui AU-717 amplifier. The domain doesn't change — only the content does.

---

## Domain Model

```
Workspace
    │
    ▼
Collections
    │
    ▼
Searches
    │
    ▼
Listings
```

| Entity | Description | Example |
|---|---|---|
| **Workspace** | The top-level container for a collector. | "Marcos's Workspace" |
| **Collection** | An organizational grouping of related searches. | 🎸 Rock Collection, 📻 Vintage Hi-Fi, 📚 Sci-Fi Books |
| **Search** | A configured search with keywords, excluded terms, a price-drop threshold, and a run frequency. Runs against all providers; no maximum-price filter (see `docs/domain/decisions.md`). | "Rock Raro Volume 1" with keywords ["Rock Raro", "Wagner Xavier", "Volume 1"] |
| **Listing** | A result returned by a provider — a specific item listing on a marketplace. | "Rock Raro Vol.1 — Mercado Livre — R$ 220" |

A **Search** is richer than a simple keyword list. It encapsulates:

```
Search
├── Name              "Rock Raro Volume 1"
├── Keywords          ["Rock Raro", "Wagner Xavier", "Volume 1"]  (any matches)
├── Excluded terms    ["PDF", "copy"]  (block a match)
├── Price-drop alert  percentage and/or amount, whichever hits first
├── Run frequency     per Search
└── Status            Active / Paused

Every Search runs against all enabled providers (Discogs first) and has no
maximum-price filter. Notification is a daily email digest. Domain
decisions Q1–Q16 (2026-12-13) live in
[`docs/domain/decisions.md`](docs/domain/decisions.md).
```

---

## Architecture

### Principles

Sentinel follows a pragmatic Clean Architecture approach — clean enough to
keep concerns separated, but without creating 20 projects just because a
diagram says so.

| Principle | Choice |
|---|---|
| **Architecture pattern** | Vertical Slice |
| **API style** | Minimal APIs |
| **ORM** | EF Core (with migrations) |
| **Database** | PostgreSQL (ADR-002; supersedes SQLite v1) |
| **UI framework** | Blazor WebAssembly + MudBlazor behind a BFF (ADR-003; supersedes Blazor SSR) |
| **Background processing** | Separate Worker service |
| **Write entry point** | API is the single entry point for all writes |
| **Validation** | FluentValidation |
| **Dependency Injection** | Native ASP.NET Core DI |

### What we explicitly avoid

| Anti-pattern | Why |
|---|---|
| **No Repository Pattern** | `DbContext` already solves this. A repository wrapper adds indirection without value. |
| **No AutoMapper** | DTOs are small. Manual mapping (`return new Response(id, name, enabled)`) is more readable. |
| **No MediatR** | Handlers are injected directly into minimal API endpoints. No need for an in-process bus. |

### Core isolation

The **Core** project knows nothing about infrastructure:

- It does not know about PostgreSQL, EF Core, eBay, Mercado Livre, or SMTP.
- It knows only **contracts** (interfaces, entities, DTOs).

This means the domain logic is testable in isolation and portable across
infrastructure choices.

### Use-case oriented design (not CRUD)

Instead of generic CRUD controllers:

```
// ❌ Not this
SearchController
    GET / POST / PUT / DELETE
```

Sentinel thinks in **actions**, not entities:

```
// ✅ This
Searches
    Create
    Update
    Delete
    Run
    Pause
    Resume
    List
```

This aligns naturally with Vertical Slice and keeps each endpoint focused on
a single use case.

---

## Project Structure

```
Sentinel.sln
/src
    Sentinel.Api              ← Minimal API (single write entry point)
    Sentinel.Web              ← Blazor WASM + MudBlazor (dashboard + inbox UI)
    Sentinel.Worker           ← Background service (scheduled scanning)
    Sentinel.Domain           ← Domain (entities, contracts)
    Sentinel.Infrastructure   ← Persistence, search providers, email
/tests
```

**Seven projects** (ADR-004, superseding the earlier five), each with a clear responsibility:

| Project | Responsibility |
|---|---|
| `Sentinel.Api` | HTTP endpoints (Minimal APIs), request handling, validation |
| `Sentinel.Web` | Blazor WASM + MudBlazor frontend — activity dashboard, inbox, search management |
| `Sentinel.Application` | Use cases (vertical slices), ports, validation |
| `Sentinel.AppHost` | Aspire orchestration for DEV (PostgreSQL, Api, Web) |
| `Sentinel.Worker` | Background service that runs searches on a schedule |
| `Sentinel.Domain` | Domain entities and contracts — no infrastructure dependencies |
| `Sentinel.Infrastructure` | EF Core `DbContext`, search provider implementations, email sender |

---

## Technical Decisions

| # | Decision | Rationale |
|---|---|---|
| 1 | **Vertical Slice** over Layered | Each feature is self-contained. Easier to navigate, test, and evolve. |
| 2 | **Minimal APIs** over Controllers | Less boilerplate. Native to ASP.NET Core. Pairs well with Vertical Slice. |
| 3 | **EF Core** with migrations | Standard, well-supported ORM for .NET. No need for a custom data layer. |
| 4 | **PostgreSQL** | Same database as the sibling repositories, provisioned by Aspire in DEV. Supersedes the earlier SQLite v1 choice (ADR-002). |
| 5 | **Blazor WASM + MudBlazor + BFF** for UI | Same UI stack as Rockpedia; login via Auth-Gateway, tokens never reach the browser. Supersedes the earlier Blazor SSR choice (ADR-003). |
| 6 | **Separate Worker** | Scanning marketplaces is I/O-bound and long-running. Keeps the web app responsive. |
| 7 | **API as single write entry point** | All writes go through the API. The Worker and Web both call the API. Consistency and validation in one place. |
| 8 | **No Repository Pattern** | `DbContext` is the repository. Wrapping it adds noise. |
| 9 | **No AutoMapper** | Manual DTO mapping is explicit and readable for small DTOs. |
| 10 | **No MediatR** | Direct handler injection is simpler. No in-process message bus needed. |
| 11 | **FluentValidation** | Clean, expressive validation rules. Decoupled from models. |
| 12 | **Native ASP.NET Core DI** | No need for a third-party DI container. Built-in DI is sufficient. |

---

## Search Providers

Search providers are **plugins**. The Worker doesn't know which sites exist —
it discovers them through dependency injection.

```
ISearchProvider
    ↓
EbayProvider
DiscogsProvider
MercadoLivreProvider
GoogleProvider
OlxProvider
EstanteVirtualProvider
AmazonProvider
...
```

**Contract:**

```csharp
public interface ISearchProvider
{
    string Name { get; }

    Task<SearchResult> SearchAsync(
        SearchDefinition definition,
        CancellationToken ct);
}
```

**Rich result (not just a list of listings):**

```csharp
public sealed record SearchResult(
    string Provider,
    IReadOnlyList<Listing> Listings,
    TimeSpan Elapsed,
    bool Success,
    string? Error);
```

This allows the dashboard to show provider health:

```
Provider          Status   Time     Listings
Mercado Livre     ✅       520 ms   3
OLX               ❌       1.8 s    Timeout
Estante Virtual   ✅       340 ms   1
```

**Rules:**

- No provider knows about another provider.
- All providers return `Listing`.
- Adding a new marketplace = implement `ISearchProvider` + register in DI.
- If a site changes its HTML layout, only that provider needs updating.

---

## UI Design

### Philosophy

The Home page does **not** show tables. It shows **happenings**.

Sentinel behaves like an **email client** — the collector opens it and
immediately sees what happened since the last visit.

### Home / Dashboard

```
Good evening, Marcos.
────────────────────────────────────────
🟢 3 new listings found
📉 2 price drops
⚠️ 1 provider failed
⏱ Last scan: 5 minutes ago
────────────────────────────────────────

Recent Activity

🟢 Rock Raro Volume 1
   eBay   R$ 220

🟢 Genesis - Foxtrot
   Discogs   US$ 35

📉 Marantz 2270
   Price dropped from R$ 9.500 → R$ 8.700

⚠️ Mercado Livre
   Timeout
```

### Inbox

```
Inbox (•)

  New Listings      (•)
  Price Drops       (•)
  Provider Alerts   (•)
  Search Completed
```

Each item in the inbox can be:

```
New Listing
  Rock Raro Volume 1
  Provider: eBay
  Price: US$ 40

  [Open Listing]  [Mark as Read]  [Ignore Similar]
```

**Actions per item:**

| Action | Effect |
|---|---|
| **Open Listing** | Navigates to the marketplace URL |
| **Mark as Read** | Removes from unread; item stays in history |
| **Ignore Similar** | Suppresses future listings matching the same pattern |

### Design intent

- It should feel like a **product**, not an ERP.
- The collector should know everything without navigating menus.
- Activity is the default view; configuration is secondary.

---

## Configuration

Searches are defined in `appsettings.json` (or via the UI):

```json
{
  "Searches": [
    {
      "Name": "Rock Raro Volume 1",
      "Keywords": [
        "Rock Raro Volume 1 Wagner Xavier",
        "\"Rock Raro\" \"Volume 1\""
      ]
    }
  ]
}
```

In the future, searches are managed through the Web UI and persisted in the
database. The `appsettings.json` format serves as the initial seed and
fallback configuration.

---

## Naming

The project was originally named **CollectorSentinel** — a sentinel that
watches over a collector's interests.

The singular form was preferred over the plural ("CollectorsSentinel") because
each instance serves a single collector.

The name was simplified to **Sentinel** for brevity and brand clarity.

**Logo concept:** 🛡️ — a shield (sentinel/protection) with an implied
magnifying glass (search/discovery).

---

## Roadmap

### Phase 0 — Foundation

- [x] Solution structure (`Sentinel.slnx` + Domain/Application/Infrastructure/Api/Web/Worker/AppHost)
- [ ] Core domain entities (Workspace, Collection, Search, Listing)
- [ ] `ISearchProvider` contract
- [ ] EF Core + PostgreSQL setup with initial migration
- [ ] DI registration

### Phase 1 — Domain

- [ ] Workspace aggregate
- [ ] Collection aggregate
- [ ] Search aggregate (with Run/Pause/Resume states)
- [ ] Listing aggregate (with deduplication and price tracking)

### Phase 2 — API

- [ ] Search endpoints (Create, Update, Delete, Run, Pause, Resume, List)
- [ ] Listing endpoints (List, Mark as Read, Ignore Similar)
- [ ] FluentValidation rules
- [ ] API as single write entry point

### Phase 3 — Worker

- [ ] Scheduled scanning service
- [ ] Provider orchestration (parallel queries with timeout)
- [ ] New listing detection (dedup against history)
- [ ] Price drop detection
- [ ] Daily email digest of new listings / price drops (no email per listing)

### Phase 4 — Search Providers

- [ ] DiscogsProvider (first provider, Q12)
- [ ] MercadoLivreProvider
- [ ] EstanteVirtualProvider
- [ ] OlxProvider
- [ ] GoogleProvider
- [ ] eBayProvider
- [ ] Provider health monitoring (success rate, latency, error tracking)

### Phase 5 — Web UI

- [ ] Activity dashboard (Home)
- [ ] Inbox (New Listings, Price Drops, Provider Alerts)
- [ ] Search management (Create, Edit, Pause, Resume)
- [ ] Collection management
- [ ] Listing detail view with "Open Listing" / "Mark as Read" / "Ignore Similar"

### Phase 6 — Polish

- [ ] Provider failure recovery and retry policies
- [ ] Rate limiting per provider
- [ ] Search scheduling (intervals per search)
- [ ] Notification preferences (daily digest decided, Q10)
- [ ] Internationalization (i18n) — terms in English, future support for PT-BR

---

## Playbook

Architecture decisions live in [`docs/architecture/`](docs/architecture/)
(ADRs) and the project memory in [`PROJECT_MEMORY.md`](PROJECT_MEMORY.md).
The legacy `playbook/` drafts are historical and are not carried into new
code.

---

## License

See [LICENSE](LICENSE).