# Progress dashboard

**Last updated:** 13 December 2026 · **Current phase:** W4 (purchase history and ingestion) · **Current gate:** G4 `IN_REVIEW`

**Gate status:** G0 `ACCEPTED` · G1 `ACCEPTED` (owner sign-off 13 Dec 2026) · G2 `ACCEPTED` (owner sign-off 13 Dec 2026) · G3 `IN_REVIEW` (evidence complete except the 40-product seed target) · G4 `IN_REVIEW` (reset/reseed control not built)

## Completion

| Measure | Value | Method |
|---|---|---|
| Web completion (W0–W11) | **~22%** | W0 = 5 of 5 (accepted), W1 = 7 of 7 (accepted), W2 = 8 of 8 (accepted). W3 and W4 are in review but add nothing to the score until their gates. See PHASE_REGISTER. |
| Mobile completion (M0–M7) | N/A | Not started. Not counted as zero in the web score. |
| Programme completion | Provisional 16% of the web track | 70/30 weighting applies only after mobile starts. |
| Demo readiness | Gate-based: no demo gate reached | G0 and G2 accepted; G1 passed, owner acceptance pending. |
| Retailer integration readiness | Simulator only (none built yet) | — |
| Commercial validation | Not started | — |

The percentage is gate-weighted, not based on files or lines of code.

## What exists and works (verified)

- Nine simulated stores, three per retailer; canonical products and retailer listings with
  GTIN-first matching, a match method, confidence and a review state.
- Retailer catalogue screen with search, a match-state filter, sort by name, price or
  confidence, summary counts, the source label and its timestamp. Another tenant is refused.
- Product detail screen with the canonical identity, unit, every simulated retailer's listing
  for the product, the lowest comparable price, the price difference and a review badge.
  Units that differ are excluded from the comparison.
- Connector screen showing each simulated connector's state and capabilities, with connect,
  disconnect, refresh, a forced-failure control and the run history with safe-to-retry.
- Purchase history for the customer: a demo import with an idempotency key, a list with date
  and text filters, paging, the source label and the imported time, and receipt lines with
  resolved products and unresolved raw descriptions.
- Purchase ingestion that reports imported, skipped and rejected rows per batch, and refuses
  one customer's data to another customer and to retailer staff.
- Connector lifecycle: available, refresh required, connected, error and disconnected, with
  connect, disconnect and refresh endpoints for the retailer admin.
- Stored connector run history (newest first) and a demo control that forces a failure and a
  safe retry.
- Connector contract with a capability model, plus three deterministic simulated retailers
  (Northgate Market, Larkspur Local, Fernway Pharmacy & Home). Fixed synthetic catalogues with
  valid GTINs, GBP prices, a source label and a source timestamp. No credentials and no network.
- Registration page at `/register`, linked from sign-in; a visitor creates a demo customer account and lands on `/app`.
- Identity with cookie sessions, four roles, retailer tenant claims and five seeded demo accounts.
- Server-side ownership and tenant checks, with 10 passing security tests for the refusal cases.
- Customer, retailer admin and platform admin shells with route guards and a permission-denied page.
- Audit events for sign-in success, sign-in failure and sign-out (13 successes, 1 failure, 2 sign-outs
  in the development database after the browser checks).

- .NET 11 solution: Domain, Application, Infrastructure, Api + 5 test projects.
- PostgreSQL 18 in Docker on 127.0.0.1:5433, healthy; `InitialCreate` migration applied.
- API: `/health/live` 200, `/health/ready` 200 `Healthy`, `/openapi/v1.json` served
  (the document lists no business paths yet), correlation id header, ProblemDetails,
  security headers, CORS limited to the web origin (unapproved origin gets no header).
- Web: Angular 22 shell with Tailwind 4 design tokens, demo disclosure banner,
  skip link, health panel showing real live/ready state through the dev proxy;
  checked at 1366px and 360px width in the browser.
- 124 server tests pass (80 domain, 12 infrastructure, 3 architecture, 29 API integration), 1 web unit test, and 11 Playwright browser tests, including a cross-tenant refusal from a signed-in browser session and the catalogue, connector and purchase screens.
- Auth rate limit exercised by a test: 3-per-minute test window, then 429 (the default stays 30 per minute).
- Build: 0 warnings, 0 errors with `TreatWarningsAsErrors`.
- CI on GitHub Actions at `github.com/cn108/retail-loyalty-ai`, default branch `main`.
  Run 49154404536 (commit `5da062d`) passed all three jobs: server build and 111
  tests against a PostgreSQL 18 service container, web production build and vitest,
  and the secret scan.
  Run 49161393042 (commit `dfa38e4`) passed the same three jobs on the committed W3 and
  W4 work: https://github.com/cn108/retail-loyalty-ai/actions/runs/49161393042

## Not built yet

Insights, offers, availability, shopping lists, assistant, real retailer-admin tools, the
safe reset/reseed control, deployment. The 40-product seed target in REQ-DAT-004 is not met
(12 canonical products).

## Blockers

| Blocker | Owner | Effect |
|---|---|---|
| G3 and G4 have evidence but no written owner acceptance | Product owner | W3 and W4 stay `IN_REVIEW` until the owner accepts or asks for changes |
| No demo reset/reseed control (KI-16) | Lead | A W4 task remains |

Resolved: G0 passed on 13 December 2026 when the product owner accepted assumptions AS-01…AS-05.

## Last verified

Build, unit and integration tests, Playwright browser tests, migration and health
checks: 13 December 2026. Commands and results are in `TEST_EVIDENCE.md`.

## Deployment

Not deployed. Local development only.

## Top five risks

R01 no retailer data access · R03 cross-retailer product matching · R05 purchase
history privacy · R06 AI hallucination of prices or stock · R08 scope expansion.
Full register: `RISK_REGISTER.md`.
