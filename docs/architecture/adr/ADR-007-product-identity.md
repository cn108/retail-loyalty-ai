# ADR-007 — Canonical product identity with GTIN-first matching

**Status:** Accepted · **Date:** 13 December 2026

## Context

Comparing prices across retailers is only honest when the compared items are the
same product in the same pack size and unit.

## Decision

- `CanonicalProduct` holds brand, name, variant, pack quantity, unit and an
  optional GTIN.
- `RetailerProduct` maps a retailer SKU to a canonical product, with a
  `ProductMatch` record: method, confidence and review state.
- Match order: verified GTIN, then a manual or high-confidence match. Name
  similarity alone never merges products.
- Unresolved lines keep the raw retailer description and are marked unresolved.
- Unit comparison happens only between compatible units (each, g, kg, ml, L, pack).

## Consequences

- Some listings stay unresolved by design; that is shown, not hidden.
- Savings are omitted when a comparable unit price or reference price is missing.
