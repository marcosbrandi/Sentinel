# ADR-003: Blazor WASM + MudBlazor behind a BFF, login via Auth-Gateway

- Status: Accepted
- Date: 2026-12-13
- Decided by: repository owner

## Context

The README chose Blazor SSR for the UI. Rockpedia, the sibling consumer reference, uses Blazor WASM + MudBlazor behind its own confidential BFF with Auth-Gateway login.

## Decision

Sentinel.Web is Blazor WebAssembly with MudBlazor. Sentinel.Api hosts the Sentinel-owned confidential BFF: Authorization Code + PKCE server-side against Auth-Gateway, tokens never reach the browser, the browser receives only a Secure HttpOnly host-only session cookie, local users are keyed by validated `iss + sub`, accounts are never linked by email, and Sentinel owns its local profile, roles and permissions. No parallel local login. The README's Blazor SSR decision is superseded.

## Consequences

Identity wiring follows the Auth-Gateway consumer contract; which upstream providers are enabled is a usage decision for the final phase. Until login is wired, the scaffold exposes no write endpoints and fails closed outside Development.
