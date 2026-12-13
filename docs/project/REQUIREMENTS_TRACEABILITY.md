# Requirements traceability

Status vocabulary: `NOT_STARTED`, `READY`, `IN_PROGRESS`, `BLOCKED`, `IN_REVIEW`,
`PASSED`, `ACCEPTED`. A requirement is `PASSED` only with recorded evidence in
`TEST_EVIDENCE.md`.

Priority: Must / Should / Could (MVP) or Later.

## Product and principles

| ID | Requirement | Priority | Phase | Status |
|---|---|---|---|---|
| REQ-PRD-001 | Every simulated value (connection, price, offer, stock) carries a visible demo label and source timestamp | Must | W2/W3 | IN_PROGRESS — connector and catalogue screens show the source label and timestamp; offer and stock pages are later |
| REQ-PRD-002 | No retailer logo, partnership or endorsement claim without permission | Must | W3/W9 | NOT_STARTED |
| REQ-PRD-003 | Money uses decimal with ISO 4217 code; GBP is the demo currency | Must | W1/W6 | PASSED — catalogue, purchase, offer and savings amounts are decimal with a GBP code; a saving rounds at two decimals (D-021) |

## Identity and access

| ID | Requirement | Priority | Phase | Status |
|---|---|---|---|---|
| REQ-IDN-001 | Register, sign in, sign out with ASP.NET Core Identity | Must | W2 | PASSED — API register/login/logout; `/register` page linked from sign-in (T2.6a); Playwright test 5 creates an account |
| REQ-IDN-002 | Roles: customer, retailer admin, platform admin; tenant claim for retailer staff | Must | W2 | PASSED — `ApplicationUserClaimsPrincipalFactory`, role policies |
| REQ-IDN-003 | Browser session uses HttpOnly cookie, SameSite, anti-forgery; no long-lived token in local storage | Must | W2 | PASSED — cookie options, `AntiforgeryFilter`, in-memory token store |
| REQ-IDN-004 | Cross-customer and cross-tenant access denied and covered by negative tests | Must | W2 | PASSED — `IdentityAccessTests` (10 tests) |
| REQ-IDN-005 | Retailer admin sees only their own retailer tenant | Must | W2 | PASSED — `GetRetailerWorkspaceQuery`, tenant test |

## Customer experience

| ID | Requirement | Priority | Phase | Status |
|---|---|---|---|---|
| REQ-CUS-001 | Customer dashboard summarises patterns, offers and replenishment | Must | W9 | NOT_STARTED |
| REQ-CUS-002 | Simulated retailer connections with connect/disconnect, no credentials requested | Must | W3 | IN_PROGRESS — the lifecycle (connect, disconnect, refresh, forced failure) works for the retailer admin and asks for no credentials (T3.3, T3.4); the customer has no connect or disconnect control yet |
| REQ-CUS-003 | Purchase history list and detail with source and import date | Must | W4 | PASSED — `/app/purchases` list with date and text filters, paging, receipt lines, source label and imported time (T4.5, T4.6); every purchase shows its lines in the list, there is no separate detail route |
| REQ-CUS-004 | Product catalogue, product detail, retailer listing comparison | Must | W3 | PASSED — `/admin/catalogue` with search, match filter and sort; product detail with every simulated retailer listing, lowest comparable price and unit-safe comparison (T3.7); 2 integration tests and Playwright coverage |
| REQ-CUS-005 | Repeat purchases and estimated replenishment with confidence and explanation | Must | W5 | PASSED — `/app/insights` shows repeat count, median gap, typical quantity, predicted window, confidence and plain reason codes; the customer hides and restores a suggestion; 12 domain tests and 4 integration tests |
| REQ-CUS-006 | Eligible offers with terms and expiry | Must | W6 | PASSED — `/app/offers` lists eligible offers with terms, end date, listed and offer price, and every eligibility reason; 1 browser test |
| REQ-CUS-007 | Savings shown as potential, observed or realised-demo, never combined | Must | W6 | PASSED — three separate groups with their own definition and total, and a note that they are never added; `SavingsCalculator` omits a saving it cannot defend |
| REQ-CUS-008 | Store availability with status, store and observation time; stale means unknown | Must | W7 | NOT_STARTED |
| REQ-CUS-009 | Shopping list create and item management | Should | W9 | NOT_STARTED |
| REQ-CUS-010 | Assistant answers only from backend tools with source metadata | Must | W8 | NOT_STARTED |
| REQ-CUS-011 | Preference controls, dismiss/snooze, consent view, disconnect, deletion request | Must | W2/W9 | NOT_STARTED |

## Retailer administration

| ID | Requirement | Priority | Phase | Status |
|---|---|---|---|---|
| REQ-RET-001 | Retailer catalogue and product mapping management | Must | W3 | IN_PROGRESS — the retailer admin reads its own catalogue with match state, confidence and a review badge, and another tenant is refused (T3.7); there is no edit or manual mapping action yet |
| REQ-RET-002 | Inventory observation update with source and time | Must | W7 | NOT_STARTED |
| REQ-RET-003 | Promotion create, edit, schedule, pause, expire with typed validation | Must | W6 | PASSED — draft, edit, activate (active or scheduled), pause, expire and archive; a forbidden state returns 409 and a bad field returns 400; tenant-scoped; audited |
| REQ-RET-004 | Promotion preview and aggregate demo analytics | Should | W6/W9 | NOT_STARTED |
| REQ-RET-005 | Connector status and last refresh shown | Must | W3 | PASSED — connector screen shows state, capabilities, last refresh and run history with safe-to-retry (T3.3, T3.4); Playwright covers connect, refresh and forced failure |

## Platform administration

| ID | Requirement | Priority | Phase | Status |
|---|---|---|---|---|
| REQ-PLT-001 | Demo retailer/store management | Should | W9 | NOT_STARTED |
| REQ-PLT-002 | Deterministic seed and reset, development/demo only | Must | W4 | NOT_STARTED |
| REQ-PLT-003 | Connector run history and failure states | Should | W9 | NOT_STARTED |
| REQ-PLT-004 | Health and audit event view | Should | W9 | NOT_STARTED |

## Data, catalogue and ingestion

| ID | Requirement | Priority | Phase | Status |
|---|---|---|---|---|
| REQ-DAT-001 | Purchases, purchase items, import batches, idempotency records | Must | W4 | PASSED — `purchases`, `purchase_items`, `import_batches`, `import_batch_issues`; migration `Slice4Purchases` |
| REQ-DAT-002 | Repeated import adds no duplicate purchases | Must | W4 | PASSED — same key returns the stored batch; a new key skips existing receipt references; both tested |
| REQ-DAT-003 | Unresolved product mapping preserved with raw description | Must | W3/W4 | PASSED — an unmatched receipt line keeps its text, shown as "Not matched to a catalogue product"; tested through the API |
| REQ-DAT-004 | Seed at least 40 canonical products, 3 retailers, 3 stores each, 2 personas, 12 weeks of history | Must | W3/W4 | IN_PROGRESS — 3 retailers, 9 stores and 2 personas seeded; canonical products come from catalogue imports (12 in the development database, 15 with all three connectors); 40-product target not met (KI-13); the twelve-week history is imported on demand (21 purchases per customer) |
| REQ-CAT-001 | GTIN-first matching with confidence and review state; no merge on name similarity | Must | W3 | PASSED — GTIN-only matching, 100 exact, 75 needs review, tested at domain and database level; no name merge |

## Insights, offers, availability

| ID | Requirement | Priority | Phase | Status |
|---|---|---|---|---|
| REQ-INS-001 | Median interval, sufficiency rules (3 purchases, 2 intervals), confidence, reason codes | Must | W5 | PASSED — `ReplenishmentCalculator` with a 120-day window (90–180 allowed), median gap, median deviation, confidence bands and reason codes; version `replenishment-1.0.0` (D-019) |
| REQ-INS-002 | Insufficient history shown instead of a prediction | Must | W5 | PASSED — a product with fewer than three purchase days returns `InsufficientHistory` with null dates and the `TooFewPurchases` reason; proven by a domain test and an API test |
| REQ-OFF-001 | Server-side deterministic eligibility; expired or paused offers never shown as active | Must | W6 | PASSED — `PromotionPricing.Quote` runs on the server; the customer list contains eligible offers only; a scheduled, paused or expired offer appears only on the detail route with its reason |
| REQ-OFF-002 | No negative price, no duplicate discount, documented rounding | Must | W6 | PASSED — a discount above the price is refused, not clamped; one quote per promotion and product; percentage amounts round half away from zero at two decimals (D-021) |
| REQ-AVL-001 | Status derived from observations and freshness rules; stale shows last updated | Must | W7 | NOT_STARTED |
| REQ-AVL-002 | Missing observation shows unknown | Must | W7 | NOT_STARTED |

## AI

| ID | Requirement | Priority | Phase | Status |
|---|---|---|---|---|
| REQ-AI-001 | Deterministic provider works with no API key | Must | W8 | NOT_STARTED |
| REQ-AI-002 | Customer context injected server-side; tool arguments validated | Must | W8 | NOT_STARTED |
| REQ-AI-003 | Cannot state prices, stock or savings outside tool results | Must | W8 | NOT_STARTED |
| REQ-AI-004 | Refuses purchases, redemptions, other customers' data, prompt injection | Must | W8 | NOT_STARTED |
| REQ-AI-005 | Timeout, rate limit and controlled fallback message | Must | W8 | NOT_STARTED |

## Security, API and operations

| ID | Requirement | Priority | Phase | Status |
|---|---|---|---|---|
| REQ-API-001 | REST JSON under `/api/v1`, OpenAPI generated from the implementation | Must | W1 | IN_PROGRESS — 17 business and profile paths published; more to come |
| REQ-API-002 | ProblemDetails errors, correlation id on every response | Must | W1 | PASSED |
| REQ-API-003 | CORS limited to configured origins, no wildcard with credentials | Must | W1 | PASSED |
| REQ-API-004 | Pagination with a maximum page size on list endpoints | Must | W3/W4 | PASSED — purchases use page and page size with a maximum of 50, and a page size outside 1–50 returns a validation error (T4.5, T4.8); catalogue list is filtered and sorted |
| REQ-SEC-001 | Security headers, no stack traces to clients, no secrets in the repository | Must | W1 | IN_PROGRESS |
| REQ-SEC-002 | Rate limiting on auth, assistant and import endpoints | Must | W2/W8 | IN_PROGRESS — the auth group is limited to 30 per minute per address, proven by a test; the import and assistant limits are not built |
| REQ-SEC-003 | Audit events for security-sensitive changes | Must | W2 | IN_PROGRESS — sign-in, failure, sign-out and every promotion create, edit and state change are audited; other admin mutations later |
| REQ-UX-001 | Keyboard navigation, visible focus, semantic headings, contrast | Must | W9 | IN_PROGRESS — skip link, landmarks, labels, focus ring in sign-in and shells |
| REQ-IDN-006 | Every refusal is enforced on the server, not only in the browser | Must | W2 | PASSED — guards plus server policies; API tests prove the server refuses |
| REQ-UX-002 | Responsive layout from 360px to desktop | Must | W9 | IN_PROGRESS |
| REQ-UX-003 | Loading, empty, error, stale and permission-denied states | Must | W9 | NOT_STARTED |
| REQ-OPS-001 | Reproducible local environment with Docker Compose and documented commands | Must | W1 | PASSED |
| REQ-OPS-002 | CI runs restore, build, tests and dependency scan | Must | W1 | PASSED |
| REQ-OPS-003 | Hosted demo with health, logs and reset controls | Must | W11 | NOT_STARTED |
| REQ-MOB-001 | .NET MAUI client using the same API | Later | M1+ | NOT_STARTED |

## W3 and W4 evidence map

| Requirement | Evidence |
|---|---|
| REQ-CUS-003 | `PurchaseImportTests` (import, duplicate skip, partial batch, isolation, paging); `/app/purchases`; `e2e/purchases.spec.ts` |
| REQ-CUS-004 | `CatalogueTests` (search, filter, sort, detail, comparison); `/admin/catalogue`; `e2e/catalogue.spec.ts` |
| REQ-RET-005 | `ConnectorLifecycleTests`; `/admin/connectors`; `e2e/catalogue.spec.ts` connector case |
| REQ-API-004 | `PurchaseViews.PurchaseFilter` maximum page size 50; `PurchaseImportTests` bad page and bad page size |
| REQ-DAT-001 | Migration `Slice4Purchases`; `PurchaseTests` (6 domain tests) |
| REQ-DAT-002 | `PurchaseImportTests` same key and new key with an existing receipt reference |
| REQ-DAT-003 | `PurchaseImportTests` unresolved line keeps its text and no canonical id |
| REQ-CAT-001 | `ProductMatchingTests`; `CatalogueTests` match state, confidence and review badge |
| REQ-CUS-005 | `ReplenishmentCalculatorTests`; `InsightTests`; `/app/insights`; `e2e/insights.spec.ts` |
| REQ-INS-001 | `ReplenishmentCalculatorTests` (12 fixed datasets); `InsightTests` confidence and reason checks |
| REQ-INS-002 | `Two_purchases_are_not_enough_for_a_prediction`; `A_product_bought_once_reports_insufficient_history_and_no_dates` |
| REQ-CUS-006 | `PromotionApiTests`; `/app/offers`; `e2e/promotions.spec.ts` |
| REQ-CUS-007 | `The_three_savings_measures_are_returned_apart`; `Potential_observed_and_realised_savings_are_calculated_apart`; `A_saving_is_omitted_when_it_cannot_be_defended` |
| REQ-RET-003 | `PromotionTests` (17); `A_retailer_creates_and_activates_an_offer_the_customer_can_read`; `A_created_promotion_can_be_edited_and_paused` |
| REQ-OFF-001 | `An_expired_promotion_is_not_eligible`; `An_offer_that_has_not_started_is_not_presented_as_eligible`; `A_created_promotion_can_be_edited_and_paused` |
| REQ-OFF-002 | `A_discount_larger_than_the_price_is_refused_not_clamped`; `A_discount_above_the_price_is_refused_and_has_no_saving`; `A_percentage_discount_rounds_away_from_zero` |

Commands, counts and screenshots: `TEST_EVIDENCE.md`.

## Slice 1 evidence map

| Requirement | Evidence |
|---|---|
| REQ-API-002 | `HealthEndpointTests.Responses_carry_a_correlation_id` |
| REQ-API-003 | `src/server/RetailLoyalty.Api/Program.cs` CORS policy; manual review |
| REQ-OPS-001 | `TEST_EVIDENCE.md` build, migration and health records |
| REQ-UX-001 | Skip link, focus styles, landmarks in `app.html`; manual review only |
