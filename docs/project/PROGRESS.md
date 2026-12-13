# Progress dashboard

**Last updated:** 13 December 2026 · **Current phase:** W3 (retailer simulator and catalogue) · **Current gate:** G3 `NOT_REACHED`

**Gate status:** G0 `ACCEPTED` · G1 `PASSED` (CI green 13 Dec 2026; owner acceptance pending) · G2 `ACCEPTED` (owner sign-off 13 Dec 2026) · G3 `NOT_REACHED`

## Completion

| Measure | Value | Method |
|---|---|---|
| Web completion (W0–W11) | **~22%** | W0 = 5 of 5 (accepted), W1 = 7 of 7 (CI green on `main`), W2 = 8 of 8 (accepted). W3 is in progress but adds nothing to the score until its gate. See PHASE_REGISTER. |
| Mobile completion (M0–M7) | N/A | Not started. Not counted as zero in the web score. |
| Programme completion | Provisional 16% of the web track | 70/30 weighting applies only after mobile starts. |
| Demo readiness | Gate-based: no demo gate reached | G0 and G2 accepted; G1 passed, owner acceptance pending. |
| Retailer integration readiness | Simulator only (none built yet) | — |
| Commercial validation | Not started | — |

The percentage is gate-weighted, not based on files or lines of code.

## What exists and works (verified)

- Nine simulated stores, three per retailer; canonical products and retailer listings with
  GTIN-first matching, a match method, confidence and a review state.
- Read-only catalogue endpoint for the retailer admin; another tenant is refused.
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
- 111 server tests pass (74 domain, 12 infrastructure, 3 architecture, 22 API integration), 1 web unit test, and 6 Playwright browser tests, including a cross-tenant refusal from a signed-in browser session.
- Auth rate limit exercised by a test: 3-per-minute test window, then 429 (the default stays 30 per minute).
- Build: 0 warnings, 0 errors with `TreatWarningsAsErrors`.
- CI on GitHub Actions at `github.com/cn108/retail-loyalty-ai`, default branch `main`.
  Run 49154404536 (commit `5da062d`) passed all three jobs: server build and 111
  tests against a PostgreSQL 18 service container, web production build and vitest,
  and the secret scan.

## Not built yet

Catalogue search, filters, product detail and retailer comparison pages, connector and
catalogue screens in the web UI, purchases, insights, offers, availability, shopping lists,
assistant, real retailer-admin tools, platform seed and reset controls, CI, deployment.

## Blockers

| Blocker | Owner | Effect |
|---|---|---|
| G1 has technical evidence but no written owner acceptance | Product owner | W1 phase and G1 stay open until the owner writes acceptance |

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
