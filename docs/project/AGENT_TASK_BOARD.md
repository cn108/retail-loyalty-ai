# Agent task board

**Last updated:** 13 December 2026 · **Owner:** lead agent
Statuses: `NOT_STARTED`, `READY`, `IN_PROGRESS`, `BLOCKED`, `IN_REVIEW`, `PASSED`, `ACCEPTED`, `DEFERRED_APPROVED`.

## Slice 1 — foundation

| Task | Objective | Owner | Depends on | Status | Acceptance criteria | Evidence |
|---|---|---|---|---|---|---|
| T1.1 | Install and pin .NET 11 SDK | Lead | — | PASSED | `dotnet --list-sdks` lists 11.0.101; `global.json` pins it | TEST_EVIDENCE 13 Dec |
| T1.2 | Docker + PostgreSQL 18 container | Lead | — | PASSED | Compose service healthy on 127.0.0.1:5433 | TEST_EVIDENCE 13 Dec |
| T1.3 | Repository structure, build settings, central packages | Lead | T1.1 | PASSED | `dotnet build` succeeds with 0 warnings; project references match AGENTS.md | TEST_EVIDENCE 13 Dec |
| T1.4 | Project-control documents | Lead | — | PASSED | Charter, baseline audit, traceability, phase register, task board, progress, decisions, risks, test evidence, known issues, demo data catalogue, change requests exist with real content | this folder |
| T1.5 | API health, OpenAPI, ProblemDetails, correlation id, CORS, security headers | Lead | T1.3 | PASSED | Live and ready return 200; OpenAPI served; correlation id present; CORS limited to 4200 | TEST_EVIDENCE 13 Dec |
| T1.6 | Initial EF Core migration applied to an empty database | Lead | T1.2, T1.3 | PASSED | `dotnet ef database update` succeeds on a clean database | TEST_EVIDENCE 13 Dec |
| T1.7 | Angular 22 shell with Tailwind 4 and demo disclosure | Lead | T1.3 | PASSED | Shell loads on 4200, banner visible, health panel calls the API through the proxy | preview, TEST_EVIDENCE |
| T1.8 | Architecture boundary tests | Lead | T1.3 | PASSED | 3 tests pass; a Layer→EF or Infrastructure→Api reference fails the build test | TEST_EVIDENCE 13 Dec |
| T1.9 | CI workflow | Lead | T1.3 | PASSED | Workflow runs green on the default branch | Run 49154404536 green on `main`, 13 Dec 2026: server, web and secret scan jobs |
| T1.10 | G0 owner acceptance of assumptions | Product owner | T1.4 | ACCEPTED | Owner confirms or changes AS-01…AS-05 | Accepted 13 Dec 2026; PHASE_REGISTER, PROGRESS |

## Slice 2 — identity and shells

| Task | Objective | Status | Evidence |
|---|---|---|---|
| T2.1 | ASP.NET Core Identity with roles and retailer tenant claim | PASSED | Identity migration, claims factory, `TEST_EVIDENCE.md` |
| T2.2 | Cookie session + anti-forgery; no token in local storage | PASSED | `AntiforgeryFilter`, cookie options, 400 on missing token test |
| T2.3 | Seeded demo accounts: persona A, persona B, retailer admin A/B, platform admin | PASSED | psql user and role counts in `TEST_EVIDENCE.md` |
| T2.4 | Application-layer ownership and tenant checks | PASSED | `GetCustomerProfileQuery`, `GetRetailerWorkspaceQuery` |
| T2.5 | Negative tests: unauthenticated, role escalation, cross-customer, cross-tenant | PASSED | 10 tests in `IdentityAccessTests` |
| T2.6 | Angular customer/admin/platform shells, guards, sign-in page | PASSED | browser check and screenshots |
| T2.6a | Registration form in the UI | PASSED | `/register` page, linked from sign-in; Playwright test 5 creates an account |
| T2.7 | Audit event foundation | PASSED | `audit_events` rows for sign-in and sign-out |
| T2.8 | Rate limit on auth endpoints | PASSED | `AuthRateLimitTests`: 3-per-minute window, then 429; default 30 (D-011) |
| T2.9 | Browser E2E for sign-in, guards and tenant refusal | PASSED | Playwright, 6 tests pass, one Chromium worker; test 4 is the cross-tenant refusal |

## Slice 3 — retailer simulator and catalogue (W3, in progress)

| Task | Objective | Status | Evidence |
|---|---|---|---|
| T3.1 | Connector contract and capability model | PASSED | `IRetailerConnector`, `IRetailerConnectorRegistry`, `RetailerConnectorDescriptor`, `ConnectorCapability`; domain tests |
| T3.2 | Three deterministic simulated connectors | PASSED | `NorthgateConnector`, `LarkspurConnector`, `FernwayConnector`; 12 infrastructure tests |
| T3.3 | Connection lifecycle: available, connected, disconnected, error, refresh required | PASSED | `RetailerConnection` state machine, 5 endpoints, 19 domain and 4 integration tests |
| T3.4 | Connector run history and failure simulation | PASSED | `connector_runs` table, run list endpoint, forced failure via `simulateFailure` |
| T3.5 | Retailers, stores, canonical products and retailer listings in the database | PASSED | `stores`, `canonical_products`, `retailer_listings`; 24 domain and 4 integration tests |
| T3.6 | Identifier mapping, match confidence and review state | PASSED | `ProductMatching`: GTIN only, 100 exact, 75 needs review, no name merge |
| T3.7 | Catalogue search, product detail and retailer comparison | PASSED | API search/filter/sort and product detail (2 integration tests); `/admin/catalogue` and `/admin/catalogue/products/:id` pages; Playwright covers search, empty state, detail and comparison |
| T3.8 | Seed synthetic catalogue data | IN_PROGRESS | 9 stores seeded; canonical products created when a catalogue is imported (12 in the development database, 15 with all three connectors); 40-product target not met (KI-13) |
| T3.9 | Persistent demo labels and no-affiliation wording | PASSED | Connector and catalogue screens show "simulated" wording, the source label and its timestamp; the global demo banner stays visible |

## Slice 4 — purchase history and ingestion (W4, in review)

| Task | Objective | Status | Evidence |
|---|---|---|---|
| T4.1 | Purchase, purchase line, import batch and source mapping | PASSED | `purchases`, `purchase_items`, `import_batches`, `import_batch_issues`; migration `Slice4Purchases`; 6 domain tests |
| T4.2 | Deterministic demo import pipeline | PASSED | `POST /api/v1/demo/purchases/import`; fixed twelve-week history, 21 purchases per customer |
| T4.3 | Idempotency and duplicate detection | PASSED | Stored batch per customer, source and key; unique receipt reference; 2 integration tests |
| T4.4 | Preserve unresolved product descriptions | PASSED | Unmatched line keeps its text and no canonical id; shown in the UI; tested |
| T4.5 | Purchase history search, filters, date range, pagination and lines | PASSED | Date and text filters and paging in the UI; retailer filter in the API; reconciliation tested |
| T4.6 | Source labels and import status in the UI | PASSED | Every row shows the source label and the imported time; the import result reports imported, skipped and rejected counts |
| T4.7 | Safe reset/reseed restricted to demo environments | NOT_STARTED | KI-16 |
| T4.8 | Negative tests for malformed, duplicated and partially valid batches | PASSED | Partial batch, bad page, bad page size, cross-customer isolation and a forced duplicate |

## Slice 5 — purchase intelligence and replenishment (W5, in review)

| Task | Objective | Status | Evidence |
|---|---|---|---|
| T5.1 | Repeat-purchase frequency per canonical product, across retailers | PASSED | `InsightReader` groups by canonical product; `InsightTests` sees 18 porridge purchases across Northgate and Larkspur |
| T5.2 | Median inter-purchase gap and median deviation | PASSED | `ReplenishmentCalculator`; `ReplenishmentCalculatorTests` hand-checked values |
| T5.3 | Sufficiency rules and confidence bands | PASSED | 3 purchase days and 2 gaps required; High, Medium and Low bands; settings limited to 90–180 days |
| T5.4 | Missing, uneven, old, same-day, multi-line and overdue data handled | PASSED | 12 domain tests including duplicates, an old purchase and an overdue window; the demo history buys apple juice once, so the page shows "Not enough history" (D-020) |
| T5.5 | Customer dismissal and restore of a suggestion | PASSED | `insight_dismissals` table; `POST` and `DELETE /api/v1/insights/{id}/dismiss`; integration and browser tests |
| T5.6 | Insight API and customer page | PASSED | 3 GET routes, `/app/insights`, navigation link; `e2e/insights.spec.ts` |
| T5.7 | Calculation version and explanation reason codes | PASSED | `replenishment-1.0.0`; 10 reason codes with plain sentences from `InsightReasonText` |
| T5.8 | Unit tests with fixed datasets and edge cases | PASSED | `ReplenishmentCalculatorTests`; 92 domain tests in total |
| T5.9 | Customer correction of a predicted quantity or date | NOT_STARTED | KI-17 |

## Slice 6 — promotions and savings (W6, in review)

| Task | Objective | Status | Evidence |
|---|---|---|---|
| T6.1 | Promotion lifecycle, dates and typed validation | PASSED | `Promotion` state machine; creation refuses a bad window, discount, quantity, currency or empty product set; 17 domain tests |
| T6.2 | Retailer promotion create, edit, activate, pause, expire, archive | PASSED | 5 admin routes; `/admin/promotions` page; audit events for each change |
| T6.3 | Product scope eligibility | PASSED | Product links stored in `promotion_products`; an offer covers only listed canonical products. Store scope is W7 |
| T6.4 | Customer eligibility evaluation | PASSED | `PromotionPricing.Quote` with reason codes; member-only, minimum quantity and window rules; integration test |
| T6.5 | Offer ranking by affinity, preference, unit price and validity | IN_PROGRESS — the customer list orders by potential saving, then title. No affinity or preference weighting yet |
| T6.6 | Reference price selection and currency handling | PASSED | Listed price for potential, last paid price for observed, highest listing for realised demo; decimal with an ISO 4217 code |
| T6.7 | Unit-price normalisation | PASSED | A saving needs matching units; the reader checks the listing unit against the canonical unit |
| T6.8 | Potential, observed and realised demo savings kept apart | PASSED | Three groups in `SavingsSummaryView`; `SavingsCalculator` returns null when a saving cannot be defended; no combined total |
| T6.9 | Promotion events for simulated analytics | NOT_STARTED | REQ-RET-004, a Should item for W9 |
| T6.10 | Tests for expired, overlapping, ineligible, capped and invalid promotions | PASSED | 17 domain tests and 7 API tests cover expired, paused, scheduled, over-large discount, minimum quantity, member-only, tenant refusal and anti-forgery |
| T6.11 | Retailer preview of an offer as the customer sees it | NOT_STARTED | W9 retailer tools |

## Backlog (not started)

T9.x retailer preview and promotion analytics · T7.x availability ·
T8.x assistant · T9.x full journeys · T10.x QA, security, accessibility ·
T11.x deployment and handover. Each will be broken down when its phase starts.
