# Demo data catalogue

**State:** planned, not seeded. Nothing in this file exists in a database yet.

All data is synthetic and generated for this project. No retailer page is
scraped and no real customer data is used. Every value will carry a source label
and, where relevant, an observation timestamp.

## Retailers (simulated)

| Retailer | Mode | Stores | Notes |
|---|---|---|---|
| Northgate Market | Simulated | 3 | Full grocery range, regular promotions |
| Larkspur Local | Simulated | 3 | Convenience focus, higher unit prices |
| Fernway Pharmacy & Home | Simulated | 3 | Personal care and household |
| (4th, optional) | Simulated | — | A connector in `error` or `refresh required` state for demo of failure handling |

## Seeded demo accounts (slice 2, implemented)

Password for every account: `Demo!Passw0rd`. Development and Demo environments only.

| Email | Role | Retailer tenant | Display name |
|---|---|---|---|
| customer.a@demo.local | Customer | — | Alex Morgan |
| customer.b@demo.local | Customer | — | Blair Okafor |
| admin.northgate@demo.local | RetailerAdmin | Northgate Market | Northgate Store Team |
| admin.larkspur@demo.local | RetailerAdmin | Larkspur Local | Larkspur Store Team |
| platform.admin@demo.local | PlatformAdmin | — | Platform Operator |

Retailer ids are fixed so tests and screenshots stay reproducible:
Northgate `11111111-1111-4111-8111-111111111111`,
Larkspur `22222222-2222-4222-8222-222222222222`,
Fernway `33333333-3333-4333-8333-333333333333` (no admin account yet).

## Personas

| Persona | Pattern | Purpose |
|---|---|---|
| A — "Regular weekly shopper" | Repeat purchases with stable intervals, 12+ weeks of history | Shows replenishment, frequent items, relevant offers |
| B — "Irregular shopper" | Limited history, long gaps | Shows `insufficient history` and no prediction |
| C (optional) | Brand loyal with a cheaper alternative | Shows value comparison and unit price |

## Products

Target: at least 40 canonical products across groceries, household and personal
care, with retailer listings. Include:
- Pack-size variants that must not be compared without unit normalisation.
- At least three ambiguous listings to demonstrate unresolved mapping.
- Products with and without a reliable GTIN.
- Recurring, irregular and insufficient-history purchase patterns.

## Promotions (planned coverage)

Active, scheduled, expired, paused, ineligible for the persona, stacked,
quantity-capped, and one that would create a negative price if applied naively
(validation must reject it).

## Inventory observations (planned coverage)

In stock, low stock, out of stock, stale beyond the freshness threshold, and
missing (unknown). Each stores retailer, store, observed-at and source.

## Determinism

Seed data uses fixed identifiers and fixed timestamps relative to a documented
demo date, so tests and screenshots stay reproducible. A reset command will be
restricted to Development and Demo environments.

## Required labels

- App-level: "Demo environment — simulated with synthetic data."
- Connection: "Simulated integration — no real retailer account is connected."
- Price/offer/stock panels: demo data, source and observation time.
- Savings: potential, observed or realised-demo, never combined.
