# API contract

**Base:** `http://127.0.0.1:5099` · **Document:** `GET /openapi/v1.json` (OpenAPI 3.2, generated from the code)

## Conventions

| Topic | Rule |
|---|---|
| Route prefix | `/api/v1` for business endpoints |
| JSON naming | camelCase |
| Errors | ProblemDetails (RFC 9457 shape) |
| Correlation | `X-Correlation-ID` request header is echoed; otherwise generated |
| Dates | ISO 8601 UTC (`DateTimeOffset`) |
| Money | object with `amount` and `currency` (ISO 4217), never a bare number |
| Pagination | `page` and `pageSize`, maximum page size enforced |
| Auth | Cookie session for the browser (W2); bearer tokens later for mobile |
| CORS | Only configured origins, with credentials |

## Implemented endpoints (slice 2 to W5)

| Method | Route | Access | Purpose |
|---|---|---|---|
| GET | `/health/live` | Public | Liveness; does not touch the database |
| GET | `/health/ready` | Public/internal | Readiness; checks PostgreSQL |
| GET | `/openapi/v1.json` | Development | OpenAPI document |
| GET | `/` | Public | API identity and demo mode marker |
| GET | `/api/v1/auth/csrf` | Anonymous | Anti-forgery token for state-changing requests |
| POST | `/api/v1/auth/register` | Anonymous | Creates a demo customer account and signs in |
| POST | `/api/v1/auth/login` | Anonymous | Signs in with the session cookie |
| POST | `/api/v1/auth/logout` | Authenticated | Ends the session |
| GET | `/api/v1/me` | Authenticated | User id, email, display name, roles, retailer tenant |
| GET | `/api/v1/customers/{customerId}` | Customer | Own profile only; another id is refused with 403 |
| GET | `/api/v1/admin/retailer/{retailerId}/workspace` | Retailer admin | Own tenant only; another tenant is refused with 403 |
| GET | `/api/v1/platform/status` | Platform admin | Environment, data mode, seeded retailer count |
| GET | `/api/v1/admin/retailer/{retailerId}/connectors` | Retailer admin | Own tenant only: connector list with lifecycle state |
| GET | `/api/v1/admin/retailer/{retailerId}/connectors/{connectorKey}/runs` | Retailer admin | Recent refresh attempts, newest first (20) |
| POST | `/api/v1/admin/retailer/{retailerId}/connectors/{connectorKey}/connect` | Retailer admin | Connects a simulated connector; no credential |
| POST | `/api/v1/admin/retailer/{retailerId}/connectors/{connectorKey}/disconnect` | Retailer admin | Disconnects a simulated connector |
| POST | `/api/v1/admin/retailer/{retailerId}/connectors/{connectorKey}/refresh` | Retailer admin | Reads the simulated catalogue, stores the listings and records the run. Body `{ "simulateFailure": true }` forces a recorded failure |
| GET | `/api/v1/admin/retailer/{retailerId}/catalogue` | Retailer admin | Stored listings with canonical product, match method, confidence, review state, source label and summary counts. Optional query: `search` (name, brand, canonical name or GTIN; 100 characters maximum), `matchState` (`Matched`, `NeedsReview` or `all`), `sort` (`name`, `price` or `confidence`). A bad value returns `400` |
| GET | `/api/v1/admin/retailer/{retailerId}/catalogue/products/{canonicalProductId}` | Retailer admin | One product with its identity and every simulated retailer listing for it, plus the lowest comparable price and the difference. A product outside the caller's catalogue returns `404` |
| GET | `/api/v1/purchases` | Customer | The caller's own purchases, newest first, with lines, source label and imported date. Optional `from`, `to`, `retailerId`, `search`, `page`, `pageSize` (maximum 50). `totalCount` and `totalSpend` cover the whole filter |
| POST | `/api/v1/demo/purchases/import` | Customer | Imports the fixed twelve-week synthetic history for the caller. Body `{ "idempotencyKey": "..." }`; the same key returns the stored batch and adds nothing |
| GET | `/api/v1/insights/summary` | Customer | Counts of products with history, repeat purchases, due, overdue, insufficient history and hidden suggestions, plus the three nearest suggestions |
| GET | `/api/v1/insights/repeat-purchases` | Customer | Observed frequency per product: purchase count, gaps, median gap, typical quantity, spend and last purchase inside the window |
| GET | `/api/v1/insights/replenishment` | Customer | One prediction per product with status, confidence, predicted window, reason codes, calculation version and the dismissed flag. Too little history returns `InsufficientHistory` and null dates |
| POST | `/api/v1/insights/{canonicalProductId}/dismiss` | Customer | Hides the suggestion for a product the caller has bought. Returns `204`. A product not in the caller's history returns `404` |
| DELETE | `/api/v1/insights/{canonicalProductId}/dismiss` | Customer | Brings a hidden suggestion back. Returns `204` |
| GET | `/api/v1/offers` | Customer | Eligible simulated offers for products the caller bought: terms, expiry, listed price, offer price and potential saving |
| GET | `/api/v1/offers/savings` | Customer | The three savings measures as separate groups: potential (best offer per product), observed (average paid price against the cheapest listing) and realised demo, each with its lines and basis. No combined total |
| GET | `/api/v1/offers/{promotionId}` | Customer | One offer with every eligibility reason. A promotion that covers none of the caller's purchases returns `404` |
| GET | `/api/v1/admin/retailer/{retailerId}/promotions` | Retailer admin | Own tenant only: promotions with their effective status and counts by state |
| GET | `/api/v1/admin/retailer/{retailerId}/promotions/{promotionId}` | Retailer admin | One promotion in the caller's tenant; another tenant returns `403` |
| POST | `/api/v1/admin/retailer/{retailerId}/promotions` | Retailer admin | Creates a draft promotion. A bad window, discount, quantity, currency or empty product set returns `400` |
| PUT | `/api/v1/admin/retailer/{retailerId}/promotions/{promotionId}` | Retailer admin | Edits a promotion that has not ended |
| POST | `/api/v1/admin/retailer/{retailerId}/promotions/{promotionId}/status` | Retailer admin | Body `{ "action": "Activate" }` (or `Pause`, `Expire`, `Archive`). An action the state forbids returns `409` |

Refusal responses are `application/problem+json` and carry `X-Correlation-ID`.
The API answers 401 for an anonymous protected call and 403 for a role or tenant
refusal, because the identity cookie handler is configured not to redirect.

Responses observed on 13 December 2026: `/health/live` → `200`,
`/health/ready` → `200 Healthy`, `/openapi/v1.json` → `200` with 27 business and
profile paths (5 operations in the insights group and 8 in the offers and
promotions groups). ASP.NET Core does not describe `MapHealthChecks` endpoints, so the
health routes are documented here instead.

A connector refresh that the demo control forces to fail returns `200` with state
`Error` and a recorded failed run. The refusal cases return `409 Conflict`: a
refresh before connecting, and any action the current state does not allow.

Connector enums use names in JSON (`"RefreshRequired"`, `"Succeeded"`), not numbers.

## Planned endpoint groups

| Group | Routes | Access |
|---|---|---|
| Auth | `POST /api/v1/auth/register`, `/login`, `/logout`, `GET /me` | Anonymous / authenticated |
| Profile | `GET/PATCH /api/v1/me`, `GET /api/v1/me/consents` | Customer |
| Retailers | `GET /api/v1/retailers`, `GET /api/v1/retailer-connections`, `POST .../{id}/connect-demo`, `POST .../disconnect` | Customer |
| Catalogue | `GET /api/v1/products`, `/products/{id}`, `/products/{id}/listings` | Customer/admin |
| Purchases | `GET /api/v1/purchases`, `/purchases/{id}`, `POST /api/v1/demo/imports` | Customer (import restricted) |
| Insights | Implemented: `GET /api/v1/insights/summary`, `/repeat-purchases`, `/replenishment`, `POST` and `DELETE /api/v1/insights/{id}/dismiss` | Customer |
| Offers | Implemented: `GET /api/v1/offers`, `/offers/{id}`, `/offers/savings` | Customer |
| Availability | `GET /api/v1/products/{id}/availability?storeId=` | Customer |
| Shopping lists | `GET/POST /api/v1/shopping-lists`, item CRUD | Customer |
| Assistant | `POST /api/v1/assistant/conversations`, `/.../{id}/messages` | Customer |
| Retailer admin | Implemented: `catalogue` and `promotions`; `inventory` and `analytics` are W7 and W9 | RetailerAdmin, tenant-scoped |
| Platform admin | `/api/v1/platform/{retailers,connectors,demo/reset}` | PlatformAdmin |

Route names may change only through an ADR or a recorded decision.

## Negative cases that must have tests (from spec 15.2)

Cross-customer id substitution, cross-tenant access, customer calling admin
endpoints, expired offer treated as active, stale stock shown as current,
duplicate import, negative price, ambiguous product match, malformed or oversized
request, unapproved CORS origin, database unavailable.
