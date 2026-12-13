# ADR-010 — Inventory freshness and availability semantics

**Status:** Accepted · **Date:** 13 December 2026

## Context

Calling simulated or stale data "in stock" would mislead a customer into a trip.

## Decision

Every `InventoryObservation` stores retailer, store, retailer product, quantity or
state, source and observed-at. Availability is derived, never entered directly:

| Condition | Status |
|---|---|
| No observation for the store/product | `Unknown` |
| Observation older than the freshness threshold (default 24 hours, configurable) | `Unknown` with "Last updated …" |
| Quantity 0 | `OutOfStock` |
| Quantity above 0 but at or below the low-stock threshold (default 3) | `LowStock` |
| Otherwise | `InStock` |

Every response includes store, source, observed-at and the freshness rule used.
Stock is never described as live, guaranteed or reserved.

## Consequences

- Boundary tests are required at exactly the threshold and one second past it.
- Stale or missing data produces `Unknown`, never `InStock`.
