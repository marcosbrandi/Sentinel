# ADR-001: .NET 11 platform baseline, Aspire and Docker in DEV

- Status: Accepted
- Date: 2026-12-13
- Decided by: repository owner

## Context

Sentinel joins Rockpedia, Auth-Gateway and AI-Gateway as a sibling project with the same architecture and repository standards. The README described the product and domain but predated the sibling baseline.

## Decision

Sentinel targets .NET 11 (C# 15) with .NET Aspire orchestration and Docker in development, Clean Architecture + Vertical Slices + lightweight CQRS, Minimal APIs, EF Core, mandatory CI on `master`, and code and UI text in English always. Repository governance follows the siblings: `AGENTS.md`, `PROJECT_MEMORY.md` and `docs/` with ADRs.

## Consequences

One toolchain and one set of conventions across the four projects. Local-machine validation and hosting/HML/PRD stay in the deferred final phase.
