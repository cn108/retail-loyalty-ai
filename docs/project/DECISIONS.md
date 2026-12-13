# Decisions

Approved architecture decision records live in `docs/architecture/adr/`. This
page is the index plus the decisions that do not need a full ADR.

## ADR index

| ID | Decision | State |
|---|---|---|
| ADR-001 | ASP.NET Core on modern .NET 11, not .NET Framework | Accepted |
| ADR-002 | Modular monolith with four layers | Accepted |
| ADR-003 | Angular 22 with a Tailwind 4 design system | Accepted |
| ADR-004 | PostgreSQL 18 with EF Core 11 | Accepted |
| ADR-005 | Cookie session for the browser, tokens later for mobile | Accepted |
| ADR-006 | Simulated retailer connector abstraction | Accepted |
| ADR-007 | Canonical product identity and GTIN-first matching | Accepted |
| ADR-008 | Deterministic repeat-purchase and replenishment algorithm | Accepted |
| ADR-009 | Promotion eligibility and savings model | Accepted |
| ADR-010 | Inventory freshness and availability semantics | Accepted |
| ADR-011 | AI provider abstraction and tool execution security | Accepted |

## Local decisions (slice 1)

| ID | Decision | Reason |
|---|---|---|
| D-001 | Demo database host port **5433** | Host port 5432 is used by an existing PostgreSQL server on the developer machine. |
| D-002 | `.sln` instead of `.slnx` | The spec structure names `RetailLoyalty.sln`; some tools still expect the classic format. |
| D-003 | `TreatWarningsAsErrors` on, `AnalysisLevel latest-minimum` | Keeps the build clean without failing on stylistic suggestions. |
| D-004 | API fails fast when `ConnectionStrings:Default` is missing | A silent start without a database hides configuration errors. |
| D-005 | Dev server started with `PORT=4200` | The shell environment presets `PORT=0`, which makes `ng serve` pick a random port. |
| D-006 | OpenAPI is published with the real API title and description; health-check endpoints are not listed in it, because ASP.NET Core does not describe `MapHealthChecks` endpoints | Documented instead in `API_CONTRACT.md`. Business routes will appear automatically as they are added. |
| D-007 | The health panel reads the endpoints with `responseType: 'text'` | The endpoints answer `text/plain`; Angular's default JSON parse turns a 200 into an error. |
| D-008 | Use cases are registered in the API composition root, not in the Application assembly | Keeps Application free of a DI dependency, which the architecture test enforces. |
| D-009 | Sign-in, sign-up and sign-out are explicit minimal-API endpoints, not `MapIdentityApi` | The product needs its own DTOs, audit events and role rules. |
| D-010 | Integration tests use a separate PostgreSQL database `retail_loyalty_tests` | Tests can drop and reseed it without touching the development database. |
| D-011 | Auth rate-limit values are configuration (`RateLimiting:Auth:PermitLimit`, default 30; `WindowSeconds`, default 60) and are read per request | The rate-limit test uses a 3-per-minute window without weakening the default, and the values are not fixed at startup, which the test host could not override. |
| D-012 | A forced connector failure is a recorded outcome, not a failed request: refresh returns 200 with state `Error` and a failed run; an action the state forbids returns 409 | The demo must show the error state and the retry path without pretending the request crashed. The flag exists only on simulated connectors and changes no external system. |
| D-013 | Matching uses the GTIN only. Same GTIN with the same brand and unit matches at 100; a brand or unit difference gives 75 and `NeedsReview`. A new GTIN creates the canonical product. Names never merge products | Follows ADR-007 and keeps ambiguous matches visible instead of guessed. |
| D-014 | Integration tests read the connection string when the context is built and refuse to reset a database not named `retail_loyalty_tests` | The earlier startup read made the tests use the development database. The guard makes that mistake impossible to repeat silently. |
| D-015 | CI supplies PostgreSQL 18 as a GitHub Actions service container on `127.0.0.1:5433`; the secret scan reports a match only when it is not the documented demo password | The integration tests need a real database, and the tests must type the demo password to sign in. Both are test needs, not secrets. |
| D-016 | The product comparison shows every simulated retailer's listing for a canonical product, to a retailer admin whose own catalogue contains that product. It returns only listing facts (retailer name, listed name, unit, price, source, match) and never another tenant's admin data. Prices are compared only when the unit matches the canonical unit | The demo exists to show the value of GTIN matching across retailers (spec capability list). A multi-pack is never compared with a single item, and the tenant rule still refuses a product the caller's retailer does not list. |
| D-017 | The development settings raise the auth rate limit to 120 requests per minute; the default stays 30 and the rate-limit test still sets its own small window | The browser suite signs in for every test and tripped the 30-per-minute window, which made unrelated tests fail. The limit is configuration (D-011). |
| D-018 | A purchase import is one transaction with a stored `ImportBatch`. The same idempotency key returns the stored batch; a purchase whose receipt reference already exists is skipped and counted. A row that fails validation is recorded with its line number while valid rows are stored | Satisfies "a repeated import adds nothing" and "valid and invalid rows are reported accurately". A failed batch is retried with a new key, not the same one (KI-15). |
| D-021 | Promotion rules: eligibility is decided by `PromotionPricing.Quote` (window, product scope, minimum quantity, simulated membership, price limit). A discount that would exceed the listed price refuses the offer instead of clamping the price. Percentage discounts round half away from zero at two decimals. Savings use three fixed reference bases: the listed price (potential), the customer's quantity-weighted average paid price against the cheapest current listing (observed) and the highest current listing (realised demo). `SavingsCalculator` returns null when units differ, the reference price is missing or the comparison price is not lower. The potential group keeps the best eligible offer per product, never two offers that cannot stack | ADR-008 and ADR-009 require deterministic commerce logic and honest savings. Refusing an impossible offer keeps a negative price out of the API entirely, three named bases make every figure checkable, and one line per product stops the total from adding offers the customer cannot use together. |
| D-020 | The demo purchase history is versioned by its idempotency key: the page asks for `demo-history-v2`. Version 2 adds one product bought once (Orchard Gold Apple Juice) so the sparse-data state is visible in the demo. A customer who imported version 1 keeps that batch and receives only the new row on the next import | The import must stay idempotent, and a changed fixed dataset must reach existing demo accounts without duplicating the twelve weeks of baskets. Changing the key does exactly that: existing receipt references are skipped and the new reference is inserted. |
| D-019 | Insights are calculated on demand from stored purchases with calculation version `replenishment-1.0.0`. Rules: a 120-day window (90–180 allowed), three distinct purchase days, two measured gaps, median gap and median absolute deviation, a window of the median gap ± the larger of 2 days and the deviation. Confidence is High at four or more gaps varying by 25% or less, Medium at three or more gaps varying by 40% or less, otherwise Low. Purchases of one canonical product at two retailers are one product. A dismissal is a stored row per customer and product that hides the suggestion only; the history stays and the customer can restore it | ADR-008 fixes a deterministic, explainable algorithm. Storing the version and the reason codes makes every figure traceable and testable. Keeping the history on dismissal satisfies the customer-control rule without a deletion workflow before W9. |

## Unresolved decisions

| ID | Question | Needed by |
|---|---|---|
| ~~UD-001~~ | Owner acceptance of charter assumptions AS-01…AS-05 — **resolved 13 Dec 2026**: accepted as written, G0 `ACCEPTED` | Done |
| ~~UD-002~~ | Where CI will run (GitHub remote) and whether a public demo host is authorised — **resolved 13 Dec 2026**: public GitHub repository `cn108/retail-loyalty-ai`, CI on GitHub Actions; a public demo host is still not decided | Done |
| UD-003 | Whether a hosted LLM provider and budget are approved | Before W8 |
| UD-004 | Session timeout and retention values for demo data | Before W2 |
