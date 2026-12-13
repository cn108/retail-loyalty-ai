# Requirements traceability

Status vocabulary: `NOT_STARTED`, `READY`, `IN_PROGRESS`, `BLOCKED`, `IN_REVIEW`,
`PASSED`, `ACCEPTED`. A requirement is `PASSED` only with recorded evidence in
`TEST_EVIDENCE.md`.

Priority: Must / Should / Could (MVP) or Later.

## Product and principles

| ID | Requirement | Priority | Phase | Status |
|---|---|---|---|---|
| REQ-PRD-001 | Every simulated value (connection, price, offer, stock) carries a visible demo label and source timestamp | Must | W2/W3 | IN_PROGRESS — connector products carry a source label and timestamp; no catalogue UI shows them yet |
| REQ-PRD-002 | No retailer logo, partnership or endorsement claim without permission | Must | W3/W9 | NOT_STARTED |
| REQ-PRD-003 | Money uses decimal with ISO 4217 code; GBP is the demo currency | Must | W1/W6 | NOT_STARTED |

## Identity and access

| ID | Requirement | Priority | Phase | Status |
|---|---|---|---|---|
| REQ-IDN-001 | Register, sign in, sign out with ASP.NET Core Identity | Must | W2 | IN_REVIEW — API register/login/logout pass; no registration form in the UI |
| REQ-IDN-002 | Roles: customer, retailer admin, platform admin; tenant claim for retailer staff | Must | W2 | PASSED — `ApplicationUserClaimsPrincipalFactory`, role policies |
| REQ-IDN-003 | Browser session uses HttpOnly cookie, SameSite, anti-forgery; no long-lived token in local storage | Must | W2 | PASSED — cookie options, `AntiforgeryFilter`, in-memory token store |
| REQ-IDN-004 | Cross-customer and cross-tenant access denied and covered by negative tests | Must | W2 | PASSED — `IdentityAccessTests` (10 tests) |
| REQ-IDN-005 | Retailer admin sees only their own retailer tenant | Must | W2 | PASSED — `GetRetailerWorkspaceQuery`, tenant test |

## Customer experience

| ID | Requirement | Priority | Phase | Status |
|---|---|---|---|---|
| REQ-CUS-001 | Customer dashboard summarises patterns, offers and replenishment | Must | W9 | NOT_STARTED |
| REQ-CUS-002 | Simulated retailer connections with connect/disconnect, no credentials requested | Must | W3 | NOT_STARTED |
| REQ-CUS-003 | Purchase history list and detail with source and import date | Must | W4 | NOT_STARTED |
| REQ-CUS-004 | Product catalogue, product detail, retailer listing comparison | Must | W3 | NOT_STARTED |
| REQ-CUS-005 | Repeat purchases and estimated replenishment with confidence and explanation | Must | W5 | NOT_STARTED |
| REQ-CUS-006 | Eligible offers with terms and expiry | Must | W6 | NOT_STARTED |
| REQ-CUS-007 | Savings shown as potential, observed or realised-demo, never combined | Must | W6 | NOT_STARTED |
| REQ-CUS-008 | Store availability with status, store and observation time; stale means unknown | Must | W7 | NOT_STARTED |
| REQ-CUS-009 | Shopping list create and item management | Should | W9 | NOT_STARTED |
| REQ-CUS-010 | Assistant answers only from backend tools with source metadata | Must | W8 | NOT_STARTED |
| REQ-CUS-011 | Preference controls, dismiss/snooze, consent view, disconnect, deletion request | Must | W2/W9 | NOT_STARTED |

## Retailer administration

| ID | Requirement | Priority | Phase | Status |
|---|---|---|---|---|
| REQ-RET-001 | Retailer catalogue and product mapping management | Must | W3 | NOT_STARTED |
| REQ-RET-002 | Inventory observation update with source and time | Must | W7 | NOT_STARTED |
| REQ-RET-003 | Promotion create, edit, schedule, pause, expire with typed validation | Must | W6 | NOT_STARTED |
| REQ-RET-004 | Promotion preview and aggregate demo analytics | Should | W6/W9 | NOT_STARTED |
| REQ-RET-005 | Connector status and last refresh shown | Must | W3 | NOT_STARTED |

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
| REQ-DAT-001 | Purchases, purchase items, import batches, idempotency records | Must | W4 | NOT_STARTED |
| REQ-DAT-002 | Repeated import adds no duplicate purchases | Must | W4 | NOT_STARTED |
| REQ-DAT-003 | Unresolved product mapping preserved with raw description | Must | W3/W4 | NOT_STARTED |
| REQ-DAT-004 | Seed at least 40 canonical products, 3 retailers, 3 stores each, 2 personas, 12 weeks of history | Must | W3/W4 | IN_PROGRESS — 3 retailers, 9 stores and 2 personas seeded; canonical products come from catalogue imports (12 at present); 40-product target not met; history is W4 |
| REQ-CAT-001 | GTIN-first matching with confidence and review state; no merge on name similarity | Must | W3 | PASSED — GTIN-only matching, 100 exact, 75 needs review, tested at domain and database level; no name merge |

## Insights, offers, availability

| ID | Requirement | Priority | Phase | Status |
|---|---|---|---|---|
| REQ-INS-001 | Median interval, sufficiency rules (3 purchases, 2 intervals), confidence, reason codes | Must | W5 | NOT_STARTED |
| REQ-INS-002 | Insufficient history shown instead of a prediction | Must | W5 | NOT_STARTED |
| REQ-OFF-001 | Server-side deterministic eligibility; expired or paused offers never shown as active | Must | W6 | NOT_STARTED |
| REQ-OFF-002 | No negative price, no duplicate discount, documented rounding | Must | W6 | NOT_STARTED |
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
| REQ-API-001 | REST JSON under `/api/v1`, OpenAPI generated from the implementation | Must | W1 | IN_PROGRESS — eight paths published; more to come |
| REQ-API-002 | ProblemDetails errors, correlation id on every response | Must | W1 | PASSED |
| REQ-API-003 | CORS limited to configured origins, no wildcard with credentials | Must | W1 | PASSED |
| REQ-API-004 | Pagination with a maximum page size on list endpoints | Must | W3/W4 | NOT_STARTED |
| REQ-SEC-001 | Security headers, no stack traces to clients, no secrets in the repository | Must | W1 | IN_PROGRESS |
| REQ-SEC-002 | Rate limiting on auth, assistant and import endpoints | Must | W2/W8 | NOT_STARTED |
| REQ-SEC-003 | Audit events for security-sensitive changes | Must | W2 | IN_PROGRESS — sign-in, failure and sign-out audited; admin mutations later |
| REQ-UX-001 | Keyboard navigation, visible focus, semantic headings, contrast | Must | W9 | IN_PROGRESS — skip link, landmarks, labels, focus ring in sign-in and shells |
| REQ-IDN-006 | Every refusal is enforced on the server, not only in the browser | Must | W2 | PASSED — guards plus server policies; API tests prove the server refuses |
| REQ-UX-002 | Responsive layout from 360px to desktop | Must | W9 | IN_PROGRESS |
| REQ-UX-003 | Loading, empty, error, stale and permission-denied states | Must | W9 | NOT_STARTED |
| REQ-OPS-001 | Reproducible local environment with Docker Compose and documented commands | Must | W1 | PASSED |
| REQ-OPS-002 | CI runs restore, build, tests and dependency scan | Must | W1 | IN_PROGRESS |
| REQ-OPS-003 | Hosted demo with health, logs and reset controls | Must | W11 | NOT_STARTED |
| REQ-MOB-001 | .NET MAUI client using the same API | Later | M1+ | NOT_STARTED |

## Slice 1 evidence map

| Requirement | Evidence |
|---|---|
| REQ-API-002 | `HealthEndpointTests.Responses_carry_a_correlation_id` |
| REQ-API-003 | `src/server/RetailLoyalty.Api/Program.cs` CORS policy; manual review |
| REQ-OPS-001 | `TEST_EVIDENCE.md` build, migration and health records |
| REQ-UX-001 | Skip link, focus styles, landmarks in `app.html`; manual review only |
