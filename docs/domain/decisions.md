# Sentinel domain decisions

Decided by the owner item by item on 2026-12-13 (Q1–Q16). These decisions
govern the domain construction slices. Anything not listed here is still
open; numeric defaults named at the end are proposals pending the owner's
decision, not decided values.

## Q1 — Workspace ownership

One Workspace per user, private. Collections, Searches, Listings and the
inbox belong to that user only; there is no sharing between users.

## Q2 — Registration

Registration is open through Auth-Gateway. Anyone who signs in through
Auth-Gateway gets their own private Workspace (Q1). Local identity follows
the architecture decisions: validated `iss + sub`, never linked by email,
Sentinel owns the local profile, roles and permissions.

## Q3 — Collection is optional

A Search may be created without a Collection and organized into one later.
Collection is an organizational grouping, never a prerequisite.

## Q4 — Search matching criteria

Any keyword matches (OR): a listing that contains at least one of the
Search keywords is a candidate. Excluded terms block: a listing containing
an excluded term never matches, even if a keyword also matches.

## Q5 — No maximum-price filter

There is no maximum-price filter on a Search. Every listing that matches
Q4 appears, whatever its price. Price only drives price-drop alerts (Q8).
This supersedes the README's earlier "Max Price" Search field.

## Q6 — All providers, always

Every Search runs against all enabled providers. A Search does not select
providers. This supersedes the README's earlier per-Search provider
selection.

## Q7 — Listing identity

A Listing is identified by provider + external ID. The same physical item
offered on different marketplaces is a different Listing on each; Sentinel
does not try to merge listings across providers.

## Q8 — Price-drop threshold per Search

The price-drop alert threshold is parameterizable per Search, edited
through an input and saved on the Search. It has two components — a
percentage and a money amount — and an alert fires when either one is
reached first.

## Q9 — Inbox states

A Listing in the inbox is in one of four states: new, read, ignored, or
saved. An ignored Listing returns to the inbox if its price drops,
respecting the Search threshold (Q8).

## Q10 — Daily email digest

Notification outside the inbox is a daily email digest. There is no email
per listing. This supersedes the README's earlier optional per-Search email
notification.

## Q11 — Run frequency per Search

The scan frequency is parameterizable per Search: each Search carries its
own interval.

## Q12 — First provider

Discogs is the first provider to be built. Other providers (eBay, Mercado
Livre, ...) follow in later slices; Q6 still applies — once a provider is
enabled, every Search runs against it.

## Q13 — History kept forever

Listing history is kept forever, including price history, even after the
listing ends on the provider. Ended listings are marked as ended, not
deleted.

## Q14 — Soft delete

Deletion is soft delete, the same standard as the sibling repositories:
records are marked deleted and remain recoverable in the database instead
of being physically removed.

## Q15 — Same pages for every role, no admin area

The same pages, routes and endpoints serve every role; only what is
editable or shown changes. There is no separate admin area. This resolves
the proposal that was pending in `AGENTS.md` — it is now a decided rule.

## Q16 — Public integration API with API key

Sentinel exposes a public integration API authenticated by API key, for
other applications. Example: Rockpedia can create a Search to monitor an
item from its Title catalog and read the results. Decided scope: the API
key can create a Search and read results (Listings and alerts). Nothing
beyond that scope is decided yet.

## Still open (proposals, not decided)

Numeric defaults were not decided on 2026-12-13 and remain pending the
owner's decision:

- Initial price-drop threshold values (percentage and amount) for a new
  Search (Q8).
- Initial run frequency for a new Search (Q11).
- Time of day and timezone handling for the daily email digest (Q10).
- Integration API (Q16): who owns an API key (user or Workspace), fine
  scopes beyond create-Search/read-results, rate limits, and webhooks.
