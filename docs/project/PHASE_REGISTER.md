# Phase register

Weights come from master spec section 12.1 and must not change without an
approved change request.

| Phase | Weight | Status | Gate | Gate state | Blocking items |
|---|---:|---|---|---|---|
| W0 Discovery and requirements | 5 | ACCEPTED | G0 Product baseline approved | ACCEPTED | None |
| W1 Architecture and repository foundation | 7 | ACCEPTED | G1 Reproducible foundation | ACCEPTED | None |
| W2 Identity, profile and web shell | 8 | ACCEPTED | G2 Secure application shell | ACCEPTED | None (G1 still `BLOCKED`) |
| W3 Retailer simulator and catalogue | 8 | IN_REVIEW | G3 Simulator and catalogue | IN_REVIEW | REQ-DAT-004 seed target not met: 12 canonical products in the development database, 40 required. Everything else in G3 has evidence. Owner decides whether the seed gap blocks acceptance |
| W4 Purchase history and ingestion | 9 | IN_REVIEW | G4 Reliable purchase ingestion | IN_REVIEW | Import, idempotency, partial-batch reporting, reconciliation, isolation and the history UI have evidence. No demo reset/reseed control; the retailer filter exists in the API but not in the UI |
| W5 Purchase intelligence and replenishment | 10 | NOT_STARTED | G5 Explainable insights | NOT_REACHED | — |
| W6 Promotions and savings engine | 10 | NOT_STARTED | G6 Correct offer logic | NOT_REACHED | — |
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
