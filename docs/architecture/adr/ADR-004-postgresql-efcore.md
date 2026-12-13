# ADR-004 — PostgreSQL 18 with EF Core 11

**Status:** Accepted · **Date:** 13 December 2026

## Context

The data model needs decimal money, UTC timestamps, relational integrity and
migrations. The spec names PostgreSQL 18 and EF Core 11.

## Decision

PostgreSQL 18 from the pinned `postgres:18` image in Docker Compose, accessed with
Npgsql.EntityFrameworkCore.PostgreSQL 11.0.0 and EF Core 11.0.1. Migrations live in
`RetailLoyalty.Infrastructure/Persistence/Migrations`. Tests that need relational
behaviour use a real PostgreSQL instance, not the in-memory provider.

## Consequences

- Host port is 5433 because another PostgreSQL server already uses 5432 (CR-001).
- The demo database is disposable and seeded from synthetic data.
- Integration tests must have a database available; CI needs a service container.
