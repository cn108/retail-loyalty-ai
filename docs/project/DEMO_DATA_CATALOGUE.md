# Demo data catalogue

**State:** partly implemented. Retailers, nine stores, five demo accounts and the three
simulated catalogues exist in the database. The twelve-week purchase history exists after
the customer presses "Import demo purchases". Promotions, stock and shopping lists are
still planned.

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

## Purchase history (W4, implemented on demand)

`POST /api/v1/demo/purchases/import` stores a fixed twelve-week history for the
signed-in customer. It is the same history on every request for that customer and
that day.

| Retailer | Rhythm | Lines per purchase | Notes |
|---|---|---:|---|
| Northgate Market | Every week | 4 | Porridge, milk, coffee, soup |
| Larkspur Local | Every second week | 4 | Porridge at a higher price, cheddar, eggs, sourdough |
| Fernway Pharmacy & Home | Every fourth week | 2 | Paracetamol, cotton wool pads |
| Northgate Market (one-off) | Once | 1 | Orchard Gold Apple Juice, bought once so the sparse-data state is visible (D-020) |

That gives 22 purchases and 83 lines for a customer, with a total of £248.75. Every
third Northgate purchase also has a line with no GTIN, "Market stall apples, loose",
which stays unresolved and keeps its raw text. Each purchase carries the source label
"Simulated purchase history (demo)" and the import time.

One product is bought exactly once: the apple juice. The insights page shows it under
"Not enough history" with the reason "Fewer than three purchases in the window, so no
date is predicted", and it never receives a predicted date.

The import uses the idempotency key `demo-history-v2` (D-020), and a receipt reference
plus the customer is unique, so a second import adds nothing. A customer who imported
version 1 keeps the stored batch and receives only the one-off apple juice row.

## Products

Target: at least 40 canonical products across groceries, household and personal
care, with retailer listings. Include:
- Pack-size variants that must not be compared without unit normalisation.
- At least three ambiguous listings to demonstrate unresolved mapping.
- Products with and without a reliable GTIN.
- Recurring, irregular and insufficient-history purchase patterns.

## Promotions (W6, created through the admin page)

Promotions are not seeded. A retailer administrator creates them on `/admin/promotions` from
the retailer's own catalogue, then activates them. The browser suite creates one 0.10 fixed
offer on the porridge each run, so the development database holds live offers after a browser
run. Each promotion stores its title, terms, discount, window, product links and state, and
every change records an audit event.

The customer sees only eligible offers, with terms, expiry, both prices and the reason codes.
The savings panel always shows three separate groups: potential, observed and realised demo.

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
