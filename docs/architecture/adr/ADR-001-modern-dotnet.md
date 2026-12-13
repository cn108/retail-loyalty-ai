# ADR-001 — ASP.NET Core on modern .NET 11

**Status:** Accepted · **Date:** 13 December 2026

## Context

The spec requires a modern API that can share business rules with a future .NET
MAUI client. The machine had only .NET 10; .NET 11.0.101 was available and
installed.

## Decision

Build the API on ASP.NET Core with target framework `net11.0`, SDK pinned to
11.0.101 in `global.json` with `rollForward: disable`. No .NET Framework, no
Web Forms, no MVC 5.

## Consequences

- Cross-platform tooling and container images work as expected.
- MAUI can reuse the API and any shared contracts later.
- The SDK version must be re-checked at each release boundary.
- Anything older than .NET 11 must not be introduced into the main branch.
