# Phase register

Weights come from master spec section 12.1 and must not change without an
approved change request.

| Phase | Weight | Status | Gate | Gate state | Blocking items |
|---|---:|---|---|---|---|
| W0 Discovery and requirements | 5 | ACCEPTED | G0 Product baseline approved | ACCEPTED | None |
| W1 Architecture and repository foundation | 7 | ACCEPTED | G1 Reproducible foundation | ACCEPTED | None |
| W2 Identity, profile and web shell | 8 | ACCEPTED | G2 Secure application shell | ACCEPTED | None (G1 still `BLOCKED`) |
| W3 Retailer simulator and catalogue | 8 | ACCEPTED | G3 Simulator and catalogue | ACCEPTED | None. The owner accepted on 13 December 2026 with REQ-DAT-004 at 12 canonical products; the 40-product target is carried as KI-13 into W9 |
| W4 Purchase history and ingestion | 9 | ACCEPTED | G4 Reliable purchase ingestion | ACCEPTED | None. The owner accepted on 13 December 2026. The demo reset/reseed control (T4.7, KI-16) moves to W11 and the retailer filter in the page is a W9 UI follow-up |
| W5 Purchase intelligence and replenishment | 10 | ACCEPTED | G5 Explainable insights | ACCEPTED | None. The owner accepted on 13 December 2026. Customer correction of a predicted date stays open as T5.9 (KI-17) for W9 |
| W6 Promotions and savings engine | 10 | IN_REVIEW | G6 Correct offer logic | IN_REVIEW | Lifecycle, eligibility, savings and tests have evidence. Offer ranking by affinity (T6.5), promotion analytics (T6.9) and a retailer preview (T6.11) are open. Owner acceptance pending |
| W7 Availability and store inventory | 8 | NOT_STARTED | G7 Honest availability | NOT_REACHED | — |
| W8 AI shopping assistant | 9 | NOT_STARTED | G8 Grounded assistant | NOT_REACHED | — |
| W9 Complete customer and retailer experiences | 10 | NOT_STARTED | G9 Integrated application | NOT_REACHED | — |
| W10 QA, security, accessibility, performance | 9 | NOT_STARTED | G10 Release candidate quality | NOT_REACHED | — |
| W11 Deployment, demo and handover | 7 | NOT_STARTED | G11 Web demo accepted | NOT_REACHED | — |

## Gate evidence received so far

**G1 — evidence, 13 December 2026**
- Clean build: `dotnet build RetailLoyalty.sln` → 0 warnings, 0 errors.
- API starts; `/health/live` → 200; `/health/ready` → 200 `Healthy`.
- Angular shell serves on 127.0.0.1:4200 and its health panel calls the API through the dev proxy.
- PostgreSQL 18 container healthy on 127.0.0.1:5433.
- `InitialCreate` migration applied to the empty database.
- No secrets committed; only documented development placeholders.
- Public repository `https://github.com/cn108/retail-loyalty-ai` with `main` as the
  default branch. The local branch was renamed from `master` to `main`, so the
  workflow trigger and the default branch now match.
- First commit `ea26622` pushed 13 Dec 2026. GitHub Actions run 49154110638:
  server job success, web job success, secret scan failed on the documented demo
  password.
- Commit `5da062d` (secret scan allows that one placeholder) pushed 13 Dec 2026.
  GitHub Actions run 49154404536: **all three jobs success** — `Server build and
  tests` (build, 111 tests against a PostgreSQL 18 service container), `Web build
  and tests` (production build and vitest), `Secret scan`.
- The CI run is itself a clean checkout on a fresh runner: it restores, builds and
  tests from the commit alone, with no local state. That is stronger evidence than
  a clone in another local folder.
- **G1 accepted, 13 December 2026.** The product owner wrote "I accept gate G1"
  after reviewing the run above. Acceptance is the owner's written statement, not
  a technical test result.

**G2 — evidence, 13 December 2026**
- Cookie session with ASP.NET Core Identity; HttpOnly, SameSite=Lax, 30-minute sliding expiry.
- Roles: Customer, RetailerAdmin, PlatformAdmin, SupportReadOnly; retailer tenant stored on the
  account and issued as a `retailer_id` claim at sign-in.
- Five seeded demo accounts; four roles; three simulated retailers.
- Server-side ownership check (own profile only) and tenant check (own retailer only).
- 10 security tests, including cross-customer id substitution, cross-tenant access, a customer
  calling admin routes and sign-out.
- Anti-forgery token required and validated for login, registration, logout and future writes.
- Rate limit policy on the auth group (30 requests per minute per address). Not covered by a test.
- Audit events recorded for sign-in success, sign-in failure and sign-out.
- Customer, retailer admin and platform admin shells with route guards and a permission-denied page.
- Registration form at `/register`, linked from the sign-in page; it creates a demo customer
  account and lands on `/app`. Browser test 5 covers it.
- Playwright 1.66.0 browser suite: 6 tests pass with one Chromium worker (`npm run test:e2e`).
  Test 4 covers cross-tenant refusal in a browser session: the admin reads the own
  retailer workspace (200) and the same session gets 403 for the Larkspur URL. The UI
  has no page URL that names a retailer, so the swap is made on the session's API call.
- Rate-limit test: a 3-per-minute test window allows requests 1–3, returns 429 on request 4, and
  leaves `/health/live` at 200. The default stays 30 per minute; the values are configuration
  (D-011).
- KI-11 fixed: a guest guard sends signed-in users from `/sign-in` and `/register` to their role's
  landing page.
- **G2 accepted, 13 December 2026.** The product owner wrote "I accept gate G2" in the project
  thread after reviewing the evidence above. Acceptance is the owner's written statement, not a
  technical test result. G1 was `BLOCKED` here (no commit, no remote, CI never
  run); it moved to `PASSED` on 13 December 2026 after the push and the green run.

**G6 — evidence, 13 December 2026**
- Server-side eligibility in `PromotionPricing.Quote`: window, product scope, minimum quantity,
  simulated membership and the price limit, with one reason code per rule.
- Lifecycle in `Promotion`: draft, scheduled, active, paused, expired and archived, with a
  forbidden transition refused (`409`).
- No negative price: a discount above the listed price refuses the offer instead of clamping.
  A percentage discount rounds half away from zero at two decimals (D-021).
- Savings are three separate groups with fixed, named reference bases. A saving is omitted
  when units differ, the reference price is missing or the comparison price is not lower.
- Customer offers show terms, expiry, both prices and their eligibility reasons; the retailer
  page keeps the tenant rule and every change is audited.
- 17 domain tests and 7 API tests; 1 browser test; migration `Slice6Promotions` applied;
  build 0 warnings; 164 server tests and 14 browser tests pass.
- Not built: offer ranking by affinity (T6.5), promotion analytics events (T6.9) and a retailer
  preview of the customer view (T6.11).
- Screenshots: `docs/qa/screenshots/w6-promotions-desktop-1366.png`,
  `w6-offers-desktop-1366.png`.

**G5 — ACCEPTED, 13 December 2026**
- Deterministic calculator with a fixed window, median gap, median deviation, confidence bands
  and reason codes; calculation version `replenishment-1.0.0` returned with every result.
- 12 domain tests use fixed datasets with hand-written expected values: weekly, uneven, monthly,
  two purchases, old purchases, two lines on one receipt, two trips in one day, overdue, long
  gap, repeatability and the settings limits.
- Sparse data returns `InsufficientHistory` with null dates and the `TooFewPurchases` reason.
- Every prediction carries confidence, the predicted window, the sample size and reason codes.
- The customer hides a suggestion and restores it; the history is unchanged.
- No AI provider is involved in any calculation or explanation.
- 4 API integration tests and 1 browser test; the page values match the API.
- Migration `Slice5Insights` applied; build 0 warnings; 140 server tests and 12 browser tests pass.
- Not built: customer correction of a predicted date (T5.9, KI-17).
- The demo history buys apple juice once, so the sparse-data state is on screen (D-020).
- Screenshot: `docs/qa/screenshots/w5-insights-desktop-1366.png`.
- CI run 49164960874 passed on the committed W5 work.
- **G5 accepted, 13 December 2026.** The product owner wrote "I accept gate G5".

**G3 — ACCEPTED, 13 December 2026**
- Evidence: three deterministic simulated connectors, connection lifecycle and run history,
  stores and canonical products with GTIN-first matching, catalogue search with filter and
  sort, product detail with cross-retailer comparison, 29 API integration tests and the
  catalogue and connector browser tests. Recorded in `TEST_EVIDENCE.md` (W3 sections).
- Known gap at acceptance: REQ-DAT-004 asks for 40 canonical products and the development
  database has 12 (15 with all three connectors). The owner accepted the gate with this gap
  open; it is recorded as KI-13 and is carried into W9.
- CI run 49161393042 passed on the committed W3 and W4 code.
- **G3 accepted, 13 December 2026.** The product owner wrote "I accept gate G3".

**G4 — ACCEPTED, 13 December 2026**
- Evidence: purchase aggregate with a reconciled total, idempotent import batches, rejected
  rows with line numbers, unresolved receipt lines kept with their text, the purchase list
  with filters, paging and the source label, 6 domain tests and 5 integration tests, plus the
  purchase browser tests. Recorded in `TEST_EVIDENCE.md` (W4 section).
- Known gaps at acceptance: no demo reset/reseed control (KI-16, T4.7) and no retailer filter
  control in the page. Neither blocks the ingestion behaviour the gate covers.
- CI run 49161393042 passed on the committed W3 and W4 code.
- **G4 accepted, 13 December 2026.** The product owner wrote "I accept gate G4".

**G0 — ACCEPTED, 13 December 2026**
- Charter, personas, journeys, requirement IDs, disclosures, risks and decisions exist.
- The product owner accepted assumptions AS-01 (UK market, GBP), AS-02 (credible
  portfolio and investor demo first), AS-03 (no retailer credentials or contracts),
  AS-04 (web before mobile) and AS-05 (no AI provider budget; deterministic provider).
- Acceptance is the owner's written statement dated 13 December 2026, held in this
  project thread. It is not a technical test result.
- Recorded in `PROGRESS.md` and `DECISIONS.md` (UD-001 resolved).

## Rules

- A phase stays `BLOCKED` while a mandatory gate criterion fails, even when most
  tasks are complete.
- `PASSED` needs technical evidence. `ACCEPTED` needs owner or reviewer sign-off.
- Mobile (M0–M7) is `N/A` until the web release gate passes.
