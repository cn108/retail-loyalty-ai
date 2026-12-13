# ADR-008 — Deterministic repeat-purchase and replenishment algorithm

**Status:** Accepted · **Date:** 13 December 2026

## Context

Predictions must be explainable, testable and free of invented certainty. An LLM
must not produce them.

## Decision

For each customer and product, over a rolling window (default 90 days,
configurable 90–180):

1. Count distinct completed purchases with a measurable interval.
2. Require at least 3 purchases and at least 2 intervals before any prediction.
3. Use the median interval, not the mean, to limit the effect of one unusual purchase.
4. Compute variability (e.g. median absolute deviation of the intervals).
5. Confidence combines sample count and variability. It is not an LLM opinion.
6. Predicted window = last purchase + median interval ± one variability band.
7. If sufficiency fails, return `insufficient history` with the reason code.
8. Store the calculation version with every result so it can be reproduced.

The customer can dismiss, snooze or correct a suggestion.

## Consequences

- Fixed test datasets cover regular, irregular, seasonal, single-purchase and
  empty histories.
- Threshold changes require a new calculation version and an ADR update.
