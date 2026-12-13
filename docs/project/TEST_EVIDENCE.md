# Test evidence

Every entry is a command that was run on the developer machine, with its date and
result. No result is copied from another run.

## 13 December 2026 — slice 1 (Windows 11, Git Bash, Chromium)

Scope: foundation only. There is no business logic in this slice, so no domain
algorithm tests exist yet.

### Toolchain

```
$ dotnet --list-sdks
10.0.401 [C:\Program Files\dotnet\sdk]
11.0.101 [C:\Program Files\dotnet\sdk]

$ node -v && npm -v
v24.19.0
11.17.0

$ npx @angular/cli@22.3.1 version
Angular CLI: 22.3.1, Node.js: 24.19.0, npm 11.17.0

$ docker info --format '{{.ServerVersion}} {{.OSType}}'
29.10.1 linux
```

### Database

```
$ docker compose up -d
Container retail-loyalty-postgres Started
$ docker compose ps
retail-loyalty-postgres  postgres:18  Up (healthy)  127.0.0.1:5433->5432/tcp
```

```
$ dotnet ef database update --project src/server/RetailLoyalty.Infrastructure \
    --startup-project src/server/RetailLoyalty.Api
Applying migration '20261213172021_InitialCreate'.
Done.
```

Design-time warning (expected, empty model): `No instantiatable types implementing
IEntityTypeConfiguration were found`.

### Build

```
$ dotnet build RetailLoyalty.sln
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

### Tests

```
$ dotnet test RetailLoyalty.sln
RetailLoyalty.Architecture.Tests  Total 3, Passed 3
RetailLoyalty.Api.IntegrationTests Total 3, Passed 3
Test Run Successful. (both projects)
```

Covered:
- `Domain_has_no_web_or_persistence_dependencies`
- `Application_has_no_web_or_persistence_dependencies`
- `Infrastructure_does_not_reference_the_api_assembly`
- `Liveness_returns_200`
- `Responses_carry_a_correlation_id`
- `OpenApi_document_is_published`

Not covered yet: any business rule. There is no business logic in this slice.

### Running services

```
$ curl -i http://127.0.0.1:5099/health/live
HTTP/1.1 200 OK

$ curl -i http://127.0.0.1:5099/health/ready
HTTP/1.1 200 OK
Healthy

$ curl http://127.0.0.1:5099/
{"name":"Retail Loyalty Intelligence Platform API","status":"running",
 "dataMode":"simulated-demo","openApi":"/openapi/v1.json"}

$ curl -o /dev/null -w '%{http_code}' http://127.0.0.1:4200/
200

$ curl -o /dev/null -w '%{http_code}' http://127.0.0.1:4200/health/live
200   (dev-server proxy to the API)
```

### Web build

```
$ npm run build --prefix src/web/retail-loyalty-web
Application bundle generation complete.
Initial total 239.03 kB (66.27 kB transfer)
```

### Frontend unit test

```
$ PORT=4200 npx ng test --watch=false
 ✓ src/app/app.spec.ts (1 test) 86ms
 Test Files  1 passed (1) | Tests  1 passed (1)
```

### CORS behaviour

```
$ curl -X OPTIONS -H 'Origin: http://127.0.0.1:4200' ... /health/live
204 (preflight allowed)

$ curl -X OPTIONS -H 'Origin: http://evil.example' ... /health/live
no access-control-allow-origin header  (correct)
```

### Browser check (Local browser, Chromium)

- Shell loads at `http://127.0.0.1:4200/`, title "Overview | Retail Loyalty Intelligence Platform".
- Demo disclosure visible at the top and in the footer.
- Health panel: after the fix below, `Liveness Up` and `Readiness (database) Up`.
- 360 × 800 viewport: single column, no horizontal overflow.
- Screenshots: `docs/qa/screenshots/slice1-shell-desktop-1366.png` and
  `docs/qa/screenshots/slice1-shell-mobile-360.png`.

### Defect found and fixed during the check

The health panel first showed "Unreachable" for both checks although the network
log reported `200`. Angular's `HttpClient` tried to parse the `text/plain` body as
JSON, which turned the 200 into an error. Fixed by adding `responseType: 'text'`.
Re-checked in the browser: both checks show `Up`.

### Not run in this slice

- Playwright E2E — not created yet.
- CI workflow — written, never executed (no git remote).
- Accessibility and performance checks — later phases.
- API runtime load or performance measurement — later phases.

## 13 December 2026 — slice 2 (identity, roles, tenant scope, shells)

Environment: same machine and containers. API on 127.0.0.1:5099, web on 127.0.0.1:4200.

### Migration

```
$ dotnet ef migrations add Slice2Identity --project src/server/RetailLoyalty.Infrastructure \
    --startup-project src/server/RetailLoyalty.Api --output-dir Persistence/Migrations
Done.
$ dotnet ef database update ...
Applying migration '20261213174234_Slice2Identity'.
Done.
```

Creates the Identity tables, `customer_profiles`, `retailers` and `audit_events`.

### Build

```
$ dotnet build RetailLoyalty.sln
Build succeeded. 0 Warning(s) 0 Error(s)
```

### Automated tests

```
$ dotnet test RetailLoyalty.sln
Passed! - Failed: 0, Passed: 3, Total: 3  - RetailLoyalty.Architecture.Tests
Passed! - Failed: 0, Passed: 13, Total: 13 - RetailLoyalty.Api.IntegrationTests
```

Slice 2 security tests (all passed, real PostgreSQL `retail_loyalty_tests`):

1. Unauthenticated `/api/v1/me` returns 401.
2. Valid demo sign-in returns the customer role.
3. Wrong password returns a generic 401 with no account-existence hint.
4. Login without an anti-forgery token returns 400.
5. Customer reads own profile (200) and is refused another customer's id (403).
6. Customer calling a retailer admin route is refused (403).
7. Retailer admin reaches own tenant (200, Northgate Market) and is refused another tenant (403).
8. Platform status refused for customer and retailer admin (403), allowed for platform admin (200).
9. Sign-out ends the session; `/api/v1/me` then returns 401.
10. Larkspur admin refused the Northgate workspace (403).

### Database state after seeding (development database)

```
$ docker compose exec -T postgres psql -U retail_loyalty -d retail_loyalty -c "select ..."
 admin.larkspur@demo.local  | Larkspur Local
 admin.northgate@demo.local | Northgate Market
 customer.a@demo.local      |
 customer.b@demo.local      |
 platform.admin@demo.local  |

 roles: Customer 1, RetailerAdmin 1, PlatformAdmin 1, SupportReadOnly 1

 audit_events: auth.sign-in.failed 1, auth.sign-in.succeeded 13, auth.sign-out 2
```

### Browser checks (Chromium, Local browser)

- `/` redirects to `/sign-in?returnUrl=%2Fapp` when signed out.
- Demo account button fills the form; submit signs in and lands on `/app`.
- Customer shell shows the display name, role chip, customer nav and `Hello, Alex Morgan`.
- Sign out returns to `/sign-in`.
- Retailer admin lands on `/admin` and shows `Northgate Market` with a simulated-integration label.
- Retailer admin opening `/platform` is redirected to `/forbidden`.
- Platform admin lands on `/platform` and shows Development, simulated-demo, 3 retailers.
- 360 × 800 viewport: `scrollWidth` 345 < `innerWidth` 360, so no horizontal overflow.
- Screenshots: `slice2-customer-overview.png`, `slice2-retailer-workspace.png`,
  `slice2-platform-status.png` in `docs/qa/screenshots/`.

Note on the browser tool: pointer clicks landed on the wrong element at a device pixel
ratio of 1.5, so some steps were driven with DOM `click()` and `requestSubmit()`. The
same handlers work with real clicks, as the sign-out check showed. A Playwright E2E test
is still required for G2.

### OpenAPI

```
$ curl /openapi/v1.json → 8 paths
/api/v1/admin/retailer/{retailerId}/workspace, /api/v1/auth/csrf, /api/v1/auth/login,
/api/v1/auth/logout, /api/v1/auth/register, /api/v1/customers/{customerId},
/api/v1/me, /api/v1/platform/status
```
This resolves KI-08 for the endpoints that exist.

### Not run in this slice

- Playwright or other browser E2E (done in the follow-up below).
- A test for the rate limit (done in the follow-up below).
- Registration through the UI (done in the follow-up below).

## 13 December 2026 — slice 2 follow-up: registration UI, browser E2E, rate limit, KI-11

Scope: the three G2 items that were still missing, plus the `/sign-in` redirect.

At the start, Docker Desktop was stopped, so the API could not reach PostgreSQL. It
was started again, and `retail-loyalty-postgres` reached `healthy` before any check.

### Build

```
$ dotnet build RetailLoyalty.sln
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

### Automated tests

```
$ dotnet test RetailLoyalty.sln --no-build
Passed! - Failed: 0, Passed: 3,  Total: 3  - RetailLoyalty.Architecture.Tests
Passed! - Failed: 0, Passed: 14, Total: 14 - RetailLoyalty.Api.IntegrationTests
```

`RetailLoyalty.Domain.Tests` reports "No test is available": the domain has no
behaviour yet, as in slice 1. All 17 tests that exist pass.

New tests:

1. `AuthRateLimitTests.Auth_group_allows_the_limit_then_rejects_with_429` — with a
   3-per-minute test window, requests 1–3 return 200, request 4 returns 429 with a
   correlation id, and `/health/live` still returns 200 (health is not in the group).
2. The other 13 integration tests still pass, including the 10 security refusal tests.

The rate limit reads `RateLimiting:Auth:PermitLimit` (default 30) and
`WindowSeconds` (default 60) per request. The test host sets 3, so the default is not
weakened. `AuthApiFactory` sets 1000 so that many sign-ins in one run do not trip the
limit; the limit itself is covered by the test above (D-011).

Observed while building this: the limit did not apply when the values were read once
at startup, because the test host adds its configuration later. The policy now reads
the values from the request's `IConfiguration`; a manual check with
`RateLimiting__Auth__PermitLimit=2` returned 200, 200, 429, 429.

### Web build and unit test

```
$ npm run build --prefix src/web/retail-loyalty-web
Application bundle generation complete.

$ npx ng test --watch=false
1 test passed (app shell)
```

### Browser tests (Playwright 1.66.0, Chromium, 1 worker)

```
$ npm run test:e2e --prefix src/web/retail-loyalty-web
Running 6 tests using 1 worker
  ok 1 signed-out visitor is sent to sign-in and keeps the return URL
  ok 2 customer signs in and lands on the overview
  ok 3 retailer admin reaches the workspace and is refused the platform page
  ok 4 retailer admin session is refused another retailer workspace URL
  ok 5 signed-in customer is redirected away from sign-in
  ok 6 visitor can create a demo account from the registration page
6 passed (7.2s)
```

Test 4 checks tenant refusal, not only role refusal. The web UI has no page URL
that names a retailer: `/admin` asks for the workspace of the retailer in the
signed-in account (`/api/v1/me`). So there is no other-tenant page to visit. The
test signs in as the Northgate admin, confirms the workspace shows `Northgate
Market`, then makes two calls with that same browser session: the Northgate URL
returns 200 with Northgate data, and the Larkspur URL returns 403 with no Larkspur
text. Tenant refusal is still enforced by the server; this test proves it holds for
a real signed-in browser session, not only for a test client.

What the suite proves in a real browser:

- `/app` sends a signed-out visitor to `/sign-in?returnUrl=%2Fapp`.
- `customer.a@demo.local` lands on `/app` and sees `Hello, Alex Morgan`.
- `admin.northgate@demo.local` lands on `/admin`, sees `Northgate Market`, and
  `/platform` sends them to `/forbidden` (role refusal).
- The same admin session reads its own retailer workspace (200) and is refused the
  Larkspur workspace URL with 403 and no Larkspur data (tenant refusal).
- A signed-in customer who opens `/sign-in` is sent to `/app` (KI-11).
- The sign-in page links to `/register`; the form creates an account and lands on
  `/app` with the new display name.

The registration test creates `customer.e2e.<timestamp>@demo.local` in the
**development** database. It is a synthetic demo account. The integration tests use
`retail_loyalty_tests` and are not affected.

### Registration page (visual check)

Screenshots taken with Playwright at `http://127.0.0.1:4200/register`:

| File | Viewport | Horizontal overflow |
|---|---|---|
| `docs/qa/screenshots/register-desktop-1366.png` | 1366 × 900 | none (scrollWidth 1366) |
| `docs/qa/screenshots/register-mobile-360.png` | 360 × 800 | none (scrollWidth 360) |

The page shows the demo disclosure, display name, email, password, confirm password,
the password rule, the submit button and a link back to sign-in. Labels are bound to
their inputs, and errors appear in a `role="alert"` block.

### Running services after the checks

```
$ curl -o /dev/null -w '%{http_code}' http://127.0.0.1:5099/health/live    → 200
$ curl -o /dev/null -w '%{http_code}' http://127.0.0.1:5099/health/ready   → 200
$ curl -o /dev/null -w '%{http_code}' http://127.0.0.1:4200/              → 200
```

### Not run in this follow-up

- No deployment, no commit and no push.
- No accessibility audit of the new page (W10).
- The E2E suite has only the Chromium project, not other browsers.

## 13 December 2026 — W3 start: connector contract and three simulated connectors

Scope: the connector interface, the capability model, three deterministic simulated
retailers and their unit tests. No catalogue persistence, no connection lifecycle and
no catalogue pages yet.

### Build

```
$ dotnet build RetailLoyalty.sln
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

### Tests

```
$ dotnet test RetailLoyalty.sln --no-build
Passed! - Failed: 0, Passed: 31, Total: 31 - RetailLoyalty.Domain.Tests
Passed! - Failed: 0, Passed: 12, Total: 12 - RetailLoyalty.Infrastructure.Tests
Passed! - Failed: 0, Passed: 3,  Total: 3  - RetailLoyalty.Architecture.Tests
Passed! - Failed: 0, Passed: 14, Total: 14 - RetailLoyalty.Api.IntegrationTests
```

`RetailLoyalty.Application.Tests` still has no tests: the new interfaces have no
application use case yet, so there is nothing to test there.

What the 31 domain tests cover:

- GTIN check digits accepted for GTIN-8, GTIN-12, GTIN-13 and GTIN-14 examples.
- Wrong check digit, wrong length, letters, empty, null and a leading space rejected.
- A product needs a valid GTIN, name, brand, category, unit, a price of zero or more
  with at most two decimals, three upper-case currency letters, a source label and a
  source timestamp.
- A connector descriptor needs a lower-case key, a retailer id, a display name and
  the catalogue capability, and it always reports `IsSimulated = true`.

What the 12 infrastructure tests cover:

- Each connector returns at least three items with unique, valid GTINs, GBP prices,
  a non-empty unit, a timestamp from the clock, and a source label that names the
  simulated retailer.
- Two calls on the same connector return the same items and the same timestamp.
- Northgate and Larkspur publish the same GTIN at different prices.
- A cancelled token stops the fetch.
- The registry holds three connectors, finds each by key and by retailer id, returns
  null for an unknown key or retailer, and rejects duplicates or an empty set.
- Fernway has no promotions capability and Larkspur has no inventory capability.

### API startup

```
$ curl -o /dev/null -w '%{http_code}' http://127.0.0.1:5099/health/live   → 200
$ curl -o /dev/null -w '%{http_code}' http://127.0.0.1:5099/health/ready  → 200
```

The connectors are registered in the API composition root with
`AddSimulatedRetailerConnectors()`. There is no endpoint for them yet, so the
OpenAPI document is unchanged.

### Not run in this slice

- No connector endpoint, no persistence of catalogue data and no catalogue page.
- No connection lifecycle or connector run history (next W3 tasks).
- No product matching beyond the GTIN rule.

## 13 December 2026 — W3: connector lifecycle and run history

Scope: the states available, refresh required, connected, error and disconnected;
connect, disconnect and refresh actions; a stored run for every refresh; and a demo
control that forces a failure.

### Migration

```
$ dotnet ef migrations add Slice3ConnectorLifecycle ...
Done.
$ dotnet ef database update ...
Applying migration '20261213185755_Slice3ConnectorLifecycle'.
Done.
```

Creates `retailer_connections` and `connector_runs`.

### Build and tests

```
$ dotnet build RetailLoyalty.sln
Build succeeded. 0 Warning(s) 0 Error(s)

$ dotnet test RetailLoyalty.sln --no-build
Passed! - Failed: 0, Passed: 50, Total: 50 - RetailLoyalty.Domain.Tests
Passed! - Failed: 0, Passed: 12, Total: 12 - RetailLoyalty.Infrastructure.Tests
Passed! - Failed: 0, Passed: 3,  Total: 3  - RetailLoyalty.Architecture.Tests
Passed! - Failed: 0, Passed: 18, Total: 18 - RetailLoyalty.Api.IntegrationTests
```

83 tests pass. The 19 new domain tests cover:

- A new connection is `Available` and simulated; connect moves it to
  `RefreshRequired` before the first successful read.
- A successful refresh moves it to `Connected` and records the time.
- A failure sets `Error` and a reason; the next success clears the reason.
- Disconnect keeps the last successful refresh time; reconnecting after a success
  goes straight to `Connected`.
- Connect twice, disconnect before connecting, disconnect twice, and refresh while
  available or disconnected are refused with `InvalidConnectorStateException`.
- A failure reason is required; runs reject a finish before the start, a negative
  item count and an empty failure reason; a failed run is marked safe to retry.

The 4 new integration tests cover, through the real API and PostgreSQL:

- Northgate admin: list (one connector, `Available`), connect (`RefreshRequired`),
  refresh (`Connected`, run `Succeeded` with 6 items), run list, disconnect
  (`Disconnected`), then refresh refused with `409` and a problem body.
- Larkspur admin: connect, forced failure (`Error`, run `Failed`, safe to retry),
  retry success (`Connected`, 5 items), run list shows the new run first.
- Refresh before connect returns `409` with `application/problem+json` and a
  correlation id.
- A Northgate admin reading Larkspur connectors gets `403`; a customer calling a
  connector action gets `403`.

### API

```
$ curl /openapi/v1.json → 13 paths, including the 5 connector routes
$ /health/live → 200, /health/ready → 200
```

### Defect found and fixed during the test run

One run failed with `DbUpdateConcurrencyException` while a login wrote its audit
row. Two test hosts seeded the shared demo users at the same time; the Identity
`ConcurrencyStamp` made the second update affect no row. The test factory now seeds
once per run (`Demo:SeedOnStartup` off), and the seeder updates a user only when a
value changed. The integration project then passed twice in a row (18 of 18 each).

### Not run in this slice

- No connector page in the web UI. The endpoints exist, but no screen calls them.
- No catalogue persistence or product matching yet.
- No scheduled background refresh; refresh only happens on request.

## 13 December 2026 — W3: stores, canonical products, listings and matching

Scope: seeded stores, canonical products, retailer listings, GTIN-first matching
with confidence and review state, and a read-only catalogue endpoint.

### Migration

```
$ dotnet ef migrations add Slice3Catalogue ...
Done.
$ dotnet ef database update ...
Applying migration '20261213190855_Slice3Catalogue'.
Done.
```

Creates `stores`, `canonical_products` and `retailer_listings`.

### Build and tests

```
$ dotnet build RetailLoyalty.sln
Build succeeded. 0 Warning(s) 0 Error(s)

$ dotnet test RetailLoyalty.sln --no-build
Passed! - Failed: 0, Passed: 74, Total: 74 - RetailLoyalty.Domain.Tests
Passed! - Failed: 0, Passed: 12, Total: 12 - RetailLoyalty.Infrastructure.Tests
Passed! - Failed: 0, Passed: 3,  Total: 3  - RetailLoyalty.Architecture.Tests
Passed! - Failed: 0, Passed: 22, Total: 22 - RetailLoyalty.Api.IntegrationTests
```

111 tests pass. The 24 new domain tests cover:

- A new GTIN creates the canonical product at confidence 100.
- Same GTIN with the same brand and unit matches exactly; brand or unit text is
  compared without case or surrounding spaces.
- Same GTIN with a different unit or brand goes to review at confidence 75 and is
  not merged silently.
- A product name difference alone does not change the match.
- Store, canonical product and listing validation: empty text, bad GTIN, negative
  price, three decimals, lower-case currency, empty source label, confidence outside
  0 to 100, and an empty canonical id.
- A refresh updates the price and source on the same listing row.

The 4 new integration tests cover, through the real API, services and PostgreSQL:

- Importing the Northgate and Larkspur catalogues links the shared GTIN
  (`5060000000016`) to one canonical product; the two listings have different prices
  and confidence 100. The catalogue API returns 6 Northgate listings, 6 canonical
  products and no review items.
- Two imports for Fernway: a new GTIN creates a canonical product, and the same GTIN
  with a different unit is stored as `NeedsReview` at 75 with `GtinExact` and does
  not create a second canonical product.
- Nine stores are seeded, three per retailer, all simulated.
- A Northgate admin reading the Larkspur catalogue gets 403.

### Data observed in PostgreSQL

```
retail_loyalty (development): 9 stores
retail_loyalty_tests:         9 stores, 12 canonical products, 13 listings, 3 runs
```

### Defect found and fixed: tests were using the development database

While checking these counts, `retail_loyalty_tests` did not exist, and the catalogue
rows from the test run were in `retail_loyalty`. The connection string was read when
`AddDbContext` was registered, before the test host added its in-memory override, so
the tests had been resetting and seeding the development database.

Fixed in two ways:

1. `AddPersistence()` now reads the connection string when the context is built, so
   the test override applies.
2. `AuthApiFactory` refuses to delete a database whose name is not
   `retail_loyalty_tests`.

After the fix, the full suite passed, `retail_loyalty_tests` exists, and the
development database counts stayed the same before and after the run
(2 connections, 3 runs, 13 listings). Those rows are leftovers from the faulty test
runs and are disposable demo data.

### Not run in this slice

- No catalogue page in the web UI and no search, filter, product detail or
  retailer comparison screen. The read-only catalogue endpoint exists.
- The seed does not reach the 40 canonical products in REQ-DAT-004; products are
  created when a connector catalogue is imported.

## 13 December 2026 — G1: first commit, GitHub remote and CI

Scope: close the three G1 gaps — no commit, no remote, `master` versus the `main`
trigger.

### What was done

```
$ git branch -m master main
$ git config user.name "cn108"
$ git config user.email "cn108@users.noreply.github.com"
$ git add -A
$ git commit -m "Add the Retail Loyalty Intelligence demo baseline (slices 1 to 3) ..."
[main ea26622] 210 files changed
$ git remote add origin https://github.com/cn108/retail-loyalty-ai.git
$ git push -u origin main
 * [new branch]      main -> main
```

The repository is public, created with no initial files, so `main` is the default
branch and the workflow trigger matches.

### CI change

`.github/workflows/ci.yml` now starts PostgreSQL 18 as a service container on
`127.0.0.1:5433` for the server job, because the integration tests need a real
database. The secret scan now fails only on a credential-like value that is not
the documented demo password.

### First run — commit `ea26622`, run 49154110638

| Job | Result |
|---|---|
| Server build and tests | success |
| Web build and tests | success |
| Secret scan | **failure** — reported `Demo!Passw0rd` in `e2e/identity.spec.ts` and `Wrong!Password1` in `IdentityAccessTests.cs`, both documented test placeholders |

### Second run — commit `5da062d`, run 49154404536

| Job | Result | Duration |
|---|---|---|
| Server build and tests | success | 59 s |
| Web build and tests | success | 25 s |
| Secret scan | success | 5 s |

All three jobs completed with conclusion `success` on the default branch. The
server job restored, built and ran the full test suite from a fresh checkout on
`ubuntu-latest`, with a new PostgreSQL 18 service container, so the suite does not
depend on the developer machine.

URL: `https://github.com/cn108/retail-loyalty-ai/actions/runs/49154404536`

### Not done

- No deployment and no pull request; the push went straight to `main` on a new
  repository where nothing else could be overwritten.

## 13 December 2026 — W3: catalogue search, product detail, comparison and screens

Scope: catalogue search, filter and sort; product detail with the simulated retailer
comparison; connector and catalogue screens in the web UI.

### API changes

- `GET .../catalogue` accepts `search`, `matchState` and `sort`. Filters run in
  PostgreSQL and the summary counts always describe the whole catalogue.
- `GET .../catalogue/products/{canonicalProductId}` returns the product identity,
  every simulated retailer listing for it, the lowest comparable price and the
  price difference. A product outside the caller's catalogue is `404`.
- A bad `matchState` or `sort` value returns a `400` ProblemDetails.

### Build and server tests

```
$ dotnet build RetailLoyalty.sln
Build succeeded. 0 Warning(s) 0 Error(s)

$ dotnet test tests/server/RetailLoyalty.Api.IntegrationTests/...csproj
Passed! - Failed: 0, Passed: 24, Skipped: 0, Total: 24

$ dotnet test RetailLoyalty.sln   (earlier in the slice)
74 domain + 12 infrastructure + 3 architecture + 22 integration = 111 pass
```

113 server tests in total after the two new integration tests:

- `Catalogue_supports_search_match_state_filter_and_sort`: a search matches the
  product and brand, a filter returns only review rows, `sort=price` returns
  ascending prices, a `%` in the search matches nothing, and a long search or a bad
  match state returns `400`. The summary stays the whole-catalogue count.
- `Product_detail_compares_retailers_and_hides_another_retailers_product`: the shared
  GTIN has two comparable listings, the lowest price and the difference are right,
  the caller's own listing is marked, and a product only another retailer lists
  returns `404`.

### Web build

```
$ npm run build
Application bundle generation complete. 3 lazy chunks: connectors-page,
catalogue-page, product-detail-page
```

### Browser suite

```
$ npm run test:e2e
9 passed (12.3s)
```

The three new checks drive the real UI and API against the development database:

- The connector screen connects, refreshes, shows "Succeeded" in the run history and
  the "no credential is needed" wording.
- The catalogue screen searches, shows the empty state, filters to review rows, opens
  a product and shows the retailer comparison with "Your listing".
- A customer account is sent to `/forbidden` for `/admin/catalogue`.

Screenshots: `docs/qa/screenshots/w3-connectors-desktop-1366.png`,
`w3-catalogue-desktop-1366.png`, `w3-product-detail-desktop-1366.png`.

### Defect found and fixed in this slice

A browser test failed because its sign-in helper navigated again before the login
response arrived, so the reload cancelled the response and dropped the session
cookie. The helper now waits for the URL to leave `/sign-in`. The anti-forgery token
is also fetched before a connector write, so a write after a page reload does not
fail with `400`.

### Not done

- REQ-DAT-004 asks for 40 canonical products. The development database has 12, and
  all three connectors together produce 15. The gap is recorded as KI-13.
- No catalogue pagination; the demo catalogue is small enough to return at once.

## 13 December 2026 — W4: purchase history and ingestion

Scope: purchase, purchase line, import batch and rejected-row storage; a deterministic
demo import with an idempotency key; the customer purchase list with filters, paging and
lines.

### Migration

```
$ dotnet ef migrations add Slice4Purchases ...
Done.
$ dotnet ef database update ...
Applying migration '20261213201302_Slice4Purchases'.
Done.
```

Creates `purchases`, `purchase_items`, `import_batches` and `import_batch_issues`, with
a unique receipt reference per customer and a unique import key per customer and source.

### Build and tests

```
$ dotnet build RetailLoyalty.sln
Build succeeded. 0 Warning(s) 0 Error(s)

$ dotnet test RetailLoyalty.Domain.Tests
Passed! - Failed: 0, Passed: 80, Total: 80

$ dotnet test RetailLoyalty.Api.IntegrationTests
Passed! - Failed: 0, Passed: 29, Total: 29
```

The 6 new domain tests cover line rounding at two decimal places, total reconciliation,
quantity and price limits, a bad GTIN, an unresolved line, purchase validation, and the
succeeded, partial and failed batch outcomes.

The 5 new integration tests cover, through the real API and PostgreSQL:

- The same idempotency key twice returns the stored batch, imports nothing and leaves
the purchase count unchanged.
- A new key with the same receipts skips every existing reference instead of duplicating.
- A batch with one valid and one invalid row reports `Partial`, keeps the valid purchase
  and records the rejected line number.
- History pages and filters by retailer, date and item text; each purchase total equals
  the sum of its lines; the whole-filter spend matches the database; a page size over 50
  and page 0 return `400`.
- Customer B cannot see customer A's purchases, and a retailer administrator gets `403`.

### Web build and browser suite

```
$ npm run build
Application bundle generation complete.

$ npm run test:e2e
11 passed (14.6s)
```

The 2 new browser checks import the demo history from the page, see the source label and
the imported time, open the receipt lines, repeat the import and read the "already
imported" message, search for an item, and confirm a retailer administrator is refused.

Screenshot: `docs/qa/screenshots/w4-purchases-desktop-1366.png` (21 purchases, £246.45,
lines open, one unresolved line).

### Defect found and fixed in this slice

The browser suite grew to 11 tests and each test signs in, so the 30-per-minute auth rate
limit made later tests fail with a silent 401. The development settings now allow 120 per
minute (D-017); the default stays 30 and the rate-limit test keeps its own small window.

### Not done

- No demo reset/reseed control (KI-16).
- The retailer filter exists in the API but not in the page.
- A failed batch cannot be re-run with the same idempotency key (KI-15).
- No store-level availability yet (W7).

## 13 December 2026 — CI on the committed W3 and W4 work

Scope: the same build, tests and secret scan on a fresh GitHub runner, from commit
`dfa38e4` alone, with no local state.

```
$ git push origin main
   c1f7e5c..dfa38e4  main -> main
```

GitHub Actions run 49161393042 (`ci`) completed with conclusion `success`:

```
Server build and tests -> success
Web build and tests    -> success
Secret scan            -> success
```

https://github.com/cn108/retail-loyalty-ai/actions/runs/49161393042

This supersedes the G1 run for the current head: the earlier run covered slices 1 to 3
only. The run does not change the gate states. The owner accepted G3 and G4 in writing on
13 December 2026.

## 13 December 2026 — W5: purchase patterns and replenishment

Scope: repeat-purchase frequency, median gap, confidence, a predicted window with reason
codes, insufficient history, and customer dismissal.

### Migration

```
$ dotnet ef migrations add Slice5Insights ...
Done.
$ dotnet ef database update ...
Applying migration '20261213205922_Slice5Insights'.
Done.
```

Creates `insight_dismissals`, one row per customer and canonical product.

### Build and tests

```
$ dotnet build RetailLoyalty.sln
Build succeeded. 0 Warning(s) 0 Error(s)

$ dotnet test RetailLoyalty.sln
Passed! - Failed: 0, Passed: 92, Total: 92 - RetailLoyalty.Domain.Tests
Passed! - Failed: 0, Passed: 12, Total: 12 - RetailLoyalty.Infrastructure.Tests
Passed! - Failed: 0, Passed: 3,  Total: 3  - RetailLoyalty.Architecture.Tests
Passed! - Failed: 0, Passed: 33, Total: 33 - RetailLoyalty.Api.IntegrationTests
```

140 tests pass. The 12 domain tests use fixed datasets with hand-written expectations:

- Six weekly purchases: median 7 days, deviation 0, High confidence, window 10 to 14
  November around a 12 November prediction, reasons `MinimumPurchasesMet`,
  `MinimumIntervalsMet` and `DueNow`.
- Gaps of 5, 20, 5 and 20 days: median 12.5 rounds to 13, deviation 8, Low confidence and
  the `IrregularIntervals` reason.
- Three monthly purchases: two gaps, Low confidence, no fabricated precision.
- Two purchases: `InsufficientHistory`, null dates, `TooFewPurchases`.
- A purchase 200 days old is outside the window: count 2 and `OutsideWindow`.
- Two lines of one product on one receipt count as one purchase; two trips on one day count
  once.
- A last purchase 90 days ago with a weekly rhythm is `Overdue`.
- Gaps of 7, 7, 40 and 7 days add `LongGap`.
- The same input twice gives the same median, window, status, confidence and reasons.
- The window accepts 90 and 180 days and rejects 89 and 181.

The 4 integration tests cover, through the real API and PostgreSQL:

- A fresh customer's demo import gives 12 weekly milk purchases (median 7, High confidence,
  window dates, reason text) and 18 porridge purchases across two retailers as one product.
- A product bought once returns `InsufficientHistory`, `Insufficient` confidence and null dates.
- Dismiss returns `204`, is idempotent, removes the item from `nextUp`, shows `Dismissed:
true`, and restore returns the count to 0.
- A retailer admin gets `403`; a product outside the customer's history gets `404`; a dismiss
  without the anti-forgery token gets `400`.

### Web build and browser suite

```
$ npm run build
Application bundle generation complete.

$ npm run test:e2e
12 passed (16.8s)
```

The new browser check imports the demo history, opens `/app/insights`, sees the milk card
with "High confidence" and "Usually every 7 days", hides the suggestion, reads the hidden
section and restores it.

Screenshot: `docs/qa/screenshots/w5-insights-desktop-1366.png` (8 products, 7 repeat
purchases, 1 product with too little history, reason lists, calculation version and
timestamp).

### Sparse data in the demo (D-020)

The fixed history gained one row after the W4 evidence was recorded: Orchard Gold Apple
Juice, bought once at Northgate. The development database now holds 22 purchases, 83
lines and £248.75 for customer A (checked with `psql`). The page shows "Not enough
history: 1" and the card "Orchard Gold Apple Juice · 1 purchase(s) · Fewer than three
purchases in the window, so no date is predicted". The W4 screenshot was recaptured in the same browser
run and now shows 22 purchases and £248.75; the earlier 21-purchase, £246.45 text in the
W4 evidence was the state before that row.

The browser test now checks that section, so the sparse rule is visible in the demo and
not only in a unit test.

### API

```
$ curl /openapi/v1.json → 21 paths, including the 5 insight operations
```

### Not done

- No customer correction of a predicted quantity or date (T5.9, KI-17).
- The 120-day window is not configurable from settings or a request (KI-18).
- The demo has only one sparse product, so the rule shows one card and no more.

## 13 December 2026 — W6: promotions and savings

Scope: promotion lifecycle and validation, tenant-scoped management, server-side
eligibility, offers with terms and expiry, and three separate savings measures.

### Migration

```
$ dotnet ef migrations add Slice6Promotions ...
Done.
$ dotnet ef database update ...
Applying migration '20261213212923_Slice6Promotions'.
Done.
```

Creates `promotions` and `promotion_products`.

### Build and tests

```
$ dotnet build RetailLoyalty.sln
Build succeeded. 0 Warning(s) 0 Error(s)

$ dotnet test RetailLoyalty.sln
Passed! - Failed: 0, Passed: 109, Total: 109 - RetailLoyalty.Domain.Tests
Passed! - Failed: 0, Passed: 12,  Total: 12  - RetailLoyalty.Infrastructure.Tests
Passed! - Failed: 0, Passed: 3,   Total: 3   - RetailLoyalty.Architecture.Tests
Passed! - Failed: 0, Passed: 40,  Total: 40  - RetailLoyalty.Api.IntegrationTests
```

164 tests pass. The 17 new domain tests cover:

- A new promotion is a draft, links its products and does not cover other products.
- Creation refuses an end before a start, a zero or 3-decimal discount, a percentage over
  100, a minimum quantity of 0, an empty title, no products and a lower-case currency.
- Activation before the start schedules the promotion, and it reads as active after the start.
- Pausing a draft, re-activating an expired promotion and archiving a live one are refused.
- A stored active promotion reads as expired after its end.
- A fixed discount gives the offer price; 10% of 2.15 rounds to 0.22 and leaves 1.93.
- A 5.00 discount on a 2.15 price is refused, not clamped, and carries no offer price.
- An expired promotion is not eligible; a minimum quantity of 2 fails for one pack.
- A member-only offer needs the simulated membership.
- The same quote is produced on every call.
- Potential, observed and realised savings are separate, and a saving is omitted when units
  differ, the reference price is zero, or the comparison price is not lower.
- 1.155 rounds to 1.16, and a bad quantity, currency or basis is refused.

The 7 API tests cover, through the real API and PostgreSQL:

- Northgate admin creates a draft, activates it, and the customer sees the offer with terms,
  expiry, a 0.20 saving and reason text; the detail route matches the list.
- The savings response has the three groups, each total equals its lines, and the separation
  note is present; the potential group contains one porridge line at 0.20 and its total is 0.20,
  even when earlier runs left more offers on the same product. The observed group has the
  porridge line: average paid 2.2333 against the cheapest listing 2.15, a 0.08 difference.
- Edit changes the title and discount, and pause removes the offer from the customer list while
  the detail route reports `Paused` and no saving.
- A promotion with a future start reads `Scheduled`, is absent from the list and its detail
  reports `NotStarted`.
- A 50.00 discount on a 2.15 price is ineligible with `DiscountExceedsPrice`, no saving and a
  price that is still zero or more.
- A Larkspur admin is refused the Northgate list, detail and create; a customer is refused the
  admin route; a missing id returns 404.
- A bad window returns 400 and a write without the anti-forgery token returns 400.

### Web build and browser suite

```
$ npm run build
Application bundle generation complete.

$ npm run test:e2e
14 passed (21.7s)
```

The new browser check creates a 0.10 fixed offer as the Northgate admin, activates it, sees the
notification and the `Active` badge, then signs in as the customer, finds the offer with
"Save £0.10", and reads the three savings groups and the separation note.

Screenshots: `docs/qa/screenshots/w6-promotions-desktop-1366.png` (form, notification, the
active offer) and `w6-offers-desktop-1366.png` (potential £0.10, observed £0.00, realised demo
£0.25, live offer with terms and reasons).

### API

```
$ curl /openapi/v1.json → 27 paths, including 6 offers and promotions paths
```

### Observed group fixed after the first browser run

The first version compared the customer's *last* paid price with the cheapest current listing.
Every demo product is bought most recently at today's price, so that difference was always zero
and the box read "£0.00 across 0 products". The measure now uses the quantity-weighted average
price the customer paid, which is a real difference in stored data: 18 porridge purchases at
2.15 (Northgate) and 2.40 (Larkspur) average 2.2333, so the observed difference against the
2.15 listing is 0.08. The card states this basis in words, and the line shows both prices.

CI run 49168794938 (commit `1e6f6ad`) failed the server job in the test step. The savings test
imported only the Northgate catalogue, so on an empty database the Larkspur porridge receipt
line did not resolve, the average paid price equalled the Northgate price and the observed line
was missing. The test now imports both supermarket catalogues before the purchase history. A second run on an
empty database then failed on the average price (2.2333 expected, 2.2289 seen), because the
purchase-import test adds one more 2.15 porridge receipt for the same customer. The savings test
now checks the arithmetic (comparison price 2.15, average above it, amount equal to the
difference rounded to pence) instead of a figure that other tests move. Both fixes were checked
the way CI runs: `retail_loyalty_tests` dropped and recreated empty, then the full server suite
run twice, each time with 164 tests passing (109 domain, 12 infrastructure, 3 architecture, 40
integration).

CI then passed on commit `e4ad958`: run
[49169745776](https://github.com/cn108/retail-loyalty-ai/actions/runs/49169745776), with the
server build and tests, web build and tests, and secret scan all green. The W6 commit `25b9931`
also passed ([run 49168042872](https://github.com/cn108/retail-loyalty-ai/actions/runs/49168042872)).

The browser runs also left three identical 0.10 offers on the porridge, and the potential group
added them to 0.30. Two offers that do not stack cannot both be used, so the group now keeps
the best offer per product: one porridge line at 0.10 and a total of 0.10. The API test asserts
that the product appears once and the total equals that single line.

### Not done

- Offer ranking by affinity or preference (T6.5). The list is ordered by potential saving.
- Promotion impression, click and redemption events (T6.9, REQ-RET-004, a Should item).
- A retailer preview of the customer view (T6.11).
- Store-level promotion scope, which arrives with W7 inventory.
