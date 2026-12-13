# ADR-009 — Promotion eligibility and savings model

**Status:** Accepted · **Date:** 13 December 2026

## Context

Savings are the most trust-sensitive number in the product. Discount terms can be
complex, stackable or capped, and a naive calculation can produce a negative price
or an inflated total.

## Decision

- Promotions are typed records: scope (products/categories), retailer and optional
  stores, start/end, discount type and value, minimum basket, permitted demo
  segment, member-only flag, usage limit, stacking rule, status
  (Draft, Scheduled, Active, Paused, Expired, Archived).
- Eligibility is evaluated server-side by typed rules. No expression string from a
  database is ever executed.
- Discount arithmetic uses `decimal` with `numeric(12,2)` storage and
  banker's-safe rounding documented here: apply the discount to the unit price,
  round half away from zero to 2 decimal places, and clamp at zero. If a discount
  would produce a negative price, the promotion is invalid and rejected.
- A promotion is applied at most once per basket line.
- Savings classes stay separate: potential, observed and realised-demo. They are
  never added into one headline.
- A saving is shown only when a defensible reference price exists for the same
  product and a comparable unit.

## Consequences

- Expired, paused and ineligible promotions cannot appear as active offers.
- Tests cover expired, overlapping, stacked, capped, ineligible and
  negative-price cases.
