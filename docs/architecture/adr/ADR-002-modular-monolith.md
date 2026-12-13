# ADR-002 — Modular monolith with four layers

**Status:** Accepted · **Date:** 13 December 2026

## Context

One developer plus AI agents must deliver a coherent demo. Microservices,
Kubernetes and event streaming would add operational cost without product value.

## Decision

One deployable API split into Domain, Application, Infrastructure and Api. Business
code is grouped by feature module. Boundaries are enforced by an architecture test.

## Consequences

- Simple local run: one API, one database, one web client.
- A boundary violation fails CI rather than eroding quietly.
- A future split into services stays possible because modules are separated by
  interfaces, but it is not planned for this release.
