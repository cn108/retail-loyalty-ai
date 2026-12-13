# Progress dashboard

**Last updated:** 13 December 2026 · **Current phase:** W6 (promotions and savings) · **Current gate:** G6 `IN_REVIEW`

**Gate status:** G0 `ACCEPTED` · G1 `ACCEPTED` · G2 `ACCEPTED` · G3 `ACCEPTED` · G4 `ACCEPTED` · G5 `ACCEPTED` (all owner sign-off 13 Dec 2026) · G6 `IN_REVIEW`

## Completion

| Measure | Value | Method |
|---|---|---|
| Web completion (W0–W11) | **47%** | W0 5 + W1 7 + W2 8 + W3 8 + W4 9 + W5 10 = 47 of 100. Each accepted phase scores 100% of its weight (spec 14.2). W6 is in review and scores nothing until G6. |
| Mobile completion (M0–M7) | N/A | Not started. Not counted as zero in the web score. |
| Programme completion | Provisional 47% of the web track | 70/30 weighting applies only after mobile starts. |
| Demo readiness | Gate-based: G3 and G4 accepted, no demo release gate yet | G11 is the demo gate. |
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
- Repeat-purchase insights for the customer: purchase count, median gap, how much the gap
  varies, typical quantity and last purchase date per product, calculated across retailers.
- Replenishment suggestions with a predicted window, a confidence band, the sample size and
  plain reason codes, plus a visible "not enough history" state instead of a guessed date.
  One demo product (apple juice) is bought once, so that state is on screen with real data.
- The customer hides a suggestion with one click and can bring it back. The history is unchanged.
- Retailer promotion management: draft, activate or schedule, pause, expire and archive, with
  typed validation, a tenant check and an audit event for each change.
- Customer offers for products the customer bought, with terms, expiry, both prices and the
  eligibility reasons. A scheduled, paused or expired offer is never listed as live.
- Three separate savings measures: potential (offer against listed price), observed (cheapest
  listing against the last paid price) and realised demo (a completed purchase against the
  highest listing). A saving the demo cannot defend is left out.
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
- 164 server tests pass (109 domain, 12 infrastructure, 3 architecture, 40 API integration), 1 web unit test, and 14 Playwright browser tests, including a cross-tenant refusal from a signed-in browser session and the catalogue, connector, purchase, insight, promotion and offer screens.
- Auth rate limit exercised by a test: 3-per-minute test window, then 429 (the default stays 30 per minute).
- Build: 0 warnings, 0 errors with `TreatWarningsAsErrors`.
- CI on GitHub Actions at `github.com/cn108/retail-loyalty-ai`, default branch `main`.
  Run 49154404536 (commit `5da062d`) passed all three jobs: server build and 111
  tests against a PostgreSQL 18 service container, web production build and vitest,
  and the secret scan.
  Run 49161393042 (commit `dfa38e4`) passed the same three jobs on the committed W3 and
  W4 work: https://github.com/cn108/retail-loyalty-ai/actions/runs/49161393042

## Not built yet

Availability, shopping lists, the assistant, retailer promotion preview and analytics, the
safe reset/reseed control, deployment. The 40-product seed target in REQ-DAT-004 is not met
(12 canonical products).

## Blockers

| Blocker | Owner | Effect |
|---|---|---|
| No demo reset/reseed control (KI-16) | Lead | Moves to W11 with deployment |
| G6 has evidence but no written owner acceptance | Product owner | W6 stays `IN_REVIEW` until the owner accepts or asks for changes |

Resolved: G0 passed on 13 December 2026 when the product owner accepted assumptions AS-01…AS-05.
Resolved: G3 and G4 accepted in writing on 13 December 2026 ("I accept gate G3", "I accept gate G4").
Resolved: G5 accepted in writing on 13 December 2026 ("I accept gate G5").

## Last verified

Build, unit and integration tests, Playwright browser tests, migration and health
checks: 13 December 2026. Commands and results are in `TEST_EVIDENCE.md`.

## Deployment

Not deployed. Local development only.

## Top five risks

R01 no retailer data access · R03 cross-retailer product matching · R05 purchase
history privacy · R06 AI hallucination of prices or stock · R08 scope expansion.
Full register: `RISK_REGISTER.md`.
