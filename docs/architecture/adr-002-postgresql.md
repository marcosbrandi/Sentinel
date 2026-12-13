# ADR-002: PostgreSQL as the database

- Status: Accepted
- Date: 2026-12-13
- Decided by: repository owner

## Context

The README chose SQLite for v1 (zero-config, single file, local-first), with PostgreSQL as a later migration. The sibling repositories all run PostgreSQL under Aspire in DEV.

## Decision

PostgreSQL from the start, provisioned by the Aspire AppHost in DEV (`sentinel-db`). The README's SQLite v1 decision is superseded.

## Consequences

No SQLite-to-PostgreSQL migration later; EF Core mappings target Npgsql. The foundation scaffold ships no schema or production migration.
