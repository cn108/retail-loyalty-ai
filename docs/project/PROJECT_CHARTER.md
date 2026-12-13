# Project charter

**Version:** 1.0 · **Date:** 13 December 2026 · **Status:** accepted by the product owner on 13 December 2026 (G0 `ACCEPTED`)
**Source:** `docs/project/MASTER_SPEC.md`

## Vision

Build a cross-retailer personal shopping and loyalty intelligence platform. It
helps a customer understand purchasing habits across retailers, find relevant
offers, compare product value, plan replenishment and check simulated stock
availability from one interface.

The differentiator is a hypothesis, not a proven fact: a customer should not need
to open several retailer apps and remember their own patterns to know where their
usual items are and which eligible offers matter.

## Users

| User | Needs |
|---|---|
| Customer | See own purchases, repeat needs, eligible offers, price comparison and availability; control consent and data. |
| Retailer administrator | Manage the catalogue, inventory observations and promotions of their own retailer tenant only. |
| Platform administrator | Manage demo tenants, simulated connectors, seeding and health. |
| Support / auditor (optional) | Read-only investigation of demo configuration and audit events. |

## In scope (web release, demo)

Customer registration and sign-in, demo disclosure, simulated retailer
connections, synthetic purchase import, purchase history, catalogue and price
comparison, repeat-purchase insights and replenishment estimates, promotion
eligibility and honest savings, store availability with freshness, shopping
lists, a grounded AI assistant, consent and disconnect controls. Retailer admin
catalogue, inventory, promotions and aggregate demo analytics. Platform admin
demo controls, connector runs, health and audit.

## Out of scope

- Live retailer integrations, loyalty account access, stored retailer passwords
- Real payments, purchases, coupons, point balances or price changes
- Guaranteed live stock or reserved inventory
- Scraping retailer sites or reverse engineering private APIs
- Production machine learning, microservices, Kubernetes, push notifications
- Mobile (.NET MAUI) — separate release after the web API is stable

## Principles

1. Customer benefit first; explainable and controllable recommendations.
2. Truthful data: every price, offer and stock claim has a source and timestamp.
3. Consent and control; the customer can see, disconnect and delete.
4. Least privilege; retailer staff see only their own tenant.
5. Deterministic commerce logic; an LLM never invents money or stock.
6. Human control; the assistant cannot transact.
7. Simulators first; live integrations only after authorisation.
8. Accessible and responsive (WCAG 2.2 AA target for key journeys).
9. Portfolio quality: tests, documentation, security evidence, honest reporting.

## Success measure

A reviewer can use the deployed demo, understand its value, inspect the
engineering design and verify every claim in this repository. Attractive screens
alone are not success.

## Assumptions (need owner confirmation)

| ID | Assumption | Status |
|---|---|---|
| AS-01 | UK market, GBP prices | Confirmed 13 Dec 2026 |
| AS-02 | Goal is a credible portfolio/investor demo before any partnership | Confirmed 13 Dec 2026 |
| AS-03 | No retailer credentials or contracts exist today | Confirmed 13 Dec 2026 |
| AS-04 | Web release before mobile release | Confirmed 13 Dec 2026 |
| AS-05 | No AI provider budget is approved; deterministic provider is the default | Confirmed 13 Dec 2026 |

Confirmed by the product owner in writing on 13 December 2026. A change to any
of these assumptions needs a change request (`CHANGE_REQUESTS.md`).

## Non-goals for truthfulness

No simulated price, saving, connection or stock value may be presented as real.
No retailer logo or endorsement claim. No claim of commercial traction.
