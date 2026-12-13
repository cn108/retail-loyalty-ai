# ADR-006 — Simulated retailer connector abstraction

**Status:** Accepted · **Date:** 13 December 2026

## Context

No retailer API, contract or credential exists. The product must still show how a
cross-retailer integration would work, without implying that one exists.

## Decision

Define `IRetailerConnector` in the Application layer with capabilities (purchase
import, catalogue, price, inventory), a mode (Simulated, AuthorisedSandbox,
Production) and deterministic simulated adapters. Connection state, connector runs,
counts and error summaries are persisted. A live adapter can be added later behind
the same interface.

## Consequences

- The demo needs no third-party credentials and no scraping.
- Every surface must show "Simulated integration — no real retailer account is
  connected".
- A failed run is retryable and safe, because ingestion is idempotent.
