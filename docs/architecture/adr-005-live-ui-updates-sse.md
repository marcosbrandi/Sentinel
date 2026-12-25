# ADR-005: Live UI updates with Server-Sent Events

- Status: Accepted
- Date: 2026-12-25
- Scope: Sentinel Web UI and future server-to-browser live updates
- Decision source: Ecosystem-wide owner decision recorded in [Rockpedia ADR-006](https://github.com/marcosbrandi/Rockpedia/blob/517d04823e95cb273717c06bc1007176239eee6d/docs/decisions/ADR-006-live-ui-updates-sse.md)

## Context

Sentinel's approved UI direction is Blazor WebAssembly + MudBlazor behind a Sentinel-owned BFF. Its future activity dashboard and inbox may need one-way server-to-browser notifications when scheduled marketplace scans produce relevant activity.

The ecosystem has selected SSE as its exclusive live-update transport to preserve compatibility with available, low-cost hosting infrastructure. SignalR is rejected.

## Decision

**SSE is the exclusive approved transport for one-way server-to-browser live updates in Sentinel. HTTP remains authoritative for commands and reads.**

1. Use SSE only when an implemented feature has a concrete server-push requirement. This ADR does not require an SSE endpoint in the current scaffold.
2. Keep user commands and authoritative reads on the HTTP API/BFF boundary.
3. Send minimal, non-sensitive invalidation or notification events. The browser refetches authorized inbox, dashboard or listing state through HTTP.
4. Authenticate and authorize every stream independently. Enforce Workspace/user isolation and never rely on page visibility as authorization.
5. On initial connection and reconnection, refetch authoritative state. Durable replay is not implied by this decision.
6. Bound subscriber queues, coalesce replaceable notifications, send heartbeats and configure reverse proxies to flush SSE responses without buffering.
7. Prefer .NET streaming APIs for Blazor WebAssembly. Do not introduce custom JavaScript when a practical .NET implementation exists.
8. Do not add SignalR hubs, client packages, negotiation endpoints, backplanes, adapters, fallbacks or rollback paths.
9. Validate reconnection, authorization isolation, bounded resource use, proxy flushing and component disposal/lifecycle behavior when implementing a stream.

## Consequences

- The future Web UI notification workstream uses SSE + HTTP.
- The Worker continues to execute scheduled scans; SSE is not a Worker command channel and does not replace API-mediated writes.
- This decision does not change Sentinel's domain, roadmap scope or functional progress percentage.
- No SSE endpoint or runtime behavior is introduced by this documentation-only adoption.

## Current implementation assessment

A default-branch code search for `SignalR` returned no matches on `master` at `a71460b4b57eedcbce89c3f3dd05332fc9dbf0c7`. This is evidence only for the searched default-branch code.

The UI and notification features remain planned. No SignalR migration or SSE implementation is claimed.
