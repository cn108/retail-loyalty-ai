# Retail Loyalty Intelligence Platform
## Master Project Specification and AI-Agent Execution Playbook

**Document type:** Product, engineering, delivery and agent-orchestration master specification  
**Document status:** Baseline for discovery and implementation  
**Version:** 1.0  
**Baseline date:** 13 December 2026  
**Working product name:** Retail Loyalty Intelligence Platform (name is provisional)  
**Primary deliverable:** A demonstrable, deployable web application  
**Secondary deliverable:** A native cross-platform mobile application built after the web release  
**Primary audience:** Product owner, AI coding agent, specialist sub-agents, reviewers, prospective employers and potential investors

> **Instruction to the AI agent:** Treat this document as the project charter and execution contract. Do not merely summarise it. Inspect the repository, create and maintain the operating documents described below, implement the product in gated increments, and produce verifiable evidence for every completion claim. The working product is a demonstration platform, not a live retailer integration or production loyalty operator. Never represent simulated data, integrations, discounts or inventory as real.

---

# 0. How to use this document

## 0.1 Mandatory first actions

Before writing application code, the lead agent must:

1. Inspect the current repository, branch, working tree, available SDKs, runtimes, Docker availability and existing project conventions.
2. Identify existing work and preserve it. Do not overwrite, reset, delete or regenerate an existing application without first understanding it.
3. Create or reconcile the project-control documents listed in Section 5.
4. Convert the phases in Sections 12 and 13 into an executable task board.
5. Record assumptions, unresolved decisions and risks. Ask the product owner only when an unresolved decision materially changes scope, cost, safety or architecture. Otherwise choose the least risky documented default and record it.
6. Complete Gate G0 before creating the application solution.

## 0.2 Source-of-truth hierarchy

If project artefacts conflict, resolve them in this order:

1. Explicit, recent direction from the product owner.
2. An approved Architecture Decision Record (ADR).
3. This master specification.
4. Approved detailed requirements and API contracts.
5. Existing implementation and code conventions.
6. Agent assumptions.

Do not silently reinterpret a requirement. Record proposed changes in `docs/project/CHANGE_REQUESTS.md` and obtain approval before changing a gate, acceptance criterion, data boundary or security rule.

## 0.3 Required operating rules

- Work in small, reviewable, testable increments.
- Prefer a working vertical slice over a large amount of disconnected scaffolding.
- Do not start a later phase while the previous phase's exit gate is blocked, unless the work is explicitly independent and the lead agent records the exception.
- Never claim that a feature works because code exists. Verify it by running the relevant tests and exercising the user journey.
- Never invent test output, coverage, retailer access, AI accuracy, user research, savings or deployment status.
- Distinguish `implemented`, `tested`, `accepted`, `deployed` and `commercially integrated`. These are different states.
- Use synthetic demo data. Do not use real customer data or import personal data from third-party accounts.
- No real purchases, payment processing, loyalty-point transfers, coupon redemption or retailer account linking in the demo.
- No scraping of retailer sites, bypassing access controls, reverse engineering private APIs or collecting retailer passwords.
- No production deployment, external spending, public release or third-party account creation without the product owner's explicit authorisation.
- Do not commit secrets, credentials, access tokens, private customer data, retailer data or production configuration.
- Preserve the existing working tree and user changes. Before any significant change, inspect `git status` and explain potentially destructive operations.

---

# 1. Product vision and definition

## 1.1 Product vision

Build an AI-assisted, cross-retailer personal shopping and loyalty intelligence platform. It helps a customer understand their purchasing habits across participating retailers, identify relevant offers, compare product value, plan replenishment and check product availability from one interface.

The product is intended to create a more useful relationship between customers and retailers by making existing loyalty information more actionable. It should reward useful customer outcomes such as relevant savings, convenience and informed decisions—not simply encourage additional spending or compulsive engagement.

The platform has two complementary experiences:

1. **Customer experience:** A personal shopping dashboard and AI assistant that organises purchase history, recurring needs, offers, savings opportunities and availability.
2. **Retailer experience:** An administration workspace that demonstrates how a retailer could manage its catalogue, promotions, inventory data and aggregated engagement insights through an authorised integration.

The first release is a convincing, functional demonstration using synthetic data and simulated retailer connectors. A later commercial version may connect to real retailer systems through documented, authorised partnerships or APIs.

## 1.2 Product positioning

The product is not intended to replace Tesco Clubcard, Nectar, M&S Sparks or other retailer loyalty programmes. It is an independent intelligence and orchestration layer that may sit alongside multiple retailer loyalty programmes.

The differentiating hypothesis is:

> A customer should not need to open several retailer applications and manually remember their shopping patterns to understand where their usual purchases are available and which eligible offers are genuinely relevant.

This is a product hypothesis, not proven market demand. Record validation work separately from engineering completion.

## 1.3 Primary user groups

### Customer

A consumer who shops at more than one retailer and wants to manage preferences, purchase history, repeat-purchase needs, eligible offers and product availability.

### Retailer administrator

An authorised demonstration retailer user who manages that retailer's product catalogue, store inventory observations and promotional offers. This user must be scoped to their own retailer tenant.

### Platform administrator

A platform operator who manages demo tenants, simulated connectors, synthetic datasets, feature flags and demo health. This role is not a normal customer role.

### Support / auditor (optional, least privilege)

A read-only internal role for investigating demo configuration and audit events. It must not automatically gain access to private customer purchase histories.

## 1.4 Product principles

1. **Customer benefit first:** Recommendations should be useful, explainable and controllable.
2. **Truthful data:** Every price, offer and stock claim must have a source and timestamp. Simulated values must be labelled.
3. **Consent and control:** Users can see connected data sources, change permissions, disconnect a source and request deletion of their demo data.
4. **Least privilege:** Retailer staff cannot see another retailer's data or a customer's identifiable purchase history by default.
5. **Explainability:** Recommendations show why they were produced and distinguish observed facts from estimates.
6. **Deterministic commerce logic:** Prices, eligibility, savings, stock status and prediction calculations are computed by application logic, not invented by an LLM.
7. **Human control:** The assistant may explain and recommend. It cannot purchase goods, redeem real offers, change retailer prices or perform financial transactions.
8. **Progressive integration:** Simulators first; authorised live integrations only after evidence of permission, API access, contracts and operational readiness.
9. **Accessible and responsive:** The web application must work across common desktop, tablet and mobile browser widths.
10. **Portfolio quality:** Code, tests, documentation, security controls and a hosted demonstration should withstand technical review.

---

# 2. Scope and explicit boundaries

## 2.1 Web-demo scope (required)

The web release must contain the following functional capabilities.

### Customer capabilities

- Register, sign in, sign out and manage a demo profile.
- View a clear demo-mode disclosure.
- View simulated retailer connections and their connection status.
- Connect and disconnect a simulated retailer source without supplying retailer credentials.
- Import or refresh a synthetic purchase-history dataset through a controlled demo workflow.
- Browse and filter purchase history.
- View a unified product catalogue with retailer-specific product offers.
- View commonly purchased products and purchasing frequency.
- View estimated replenishment dates with confidence and explanation.
- View eligible simulated promotions and the rules behind eligibility.
- Compare relevant product prices and unit prices where comparable data exists.
- View simulated store-level availability with source and freshness information.
- Create and manage a basic shopping list.
- Ask the AI shopping assistant questions about the customer's own demo data.
- View recommendation explanations and dismiss or disable recommendations.
- View a distinction between potential savings and verified/realised savings. In the demo, realised savings must only be shown when the demo data contains a corresponding completed purchase and a defensible comparison price.
- Manage consent/preferences and disconnect data sources.

### Retailer administrator capabilities

- Sign in using a seeded demo retailer role.
- View only their assigned retailer's workspace.
- Manage synthetic products and retailer product mappings.
- View and update simulated store inventory observations.
- Create, edit, activate, pause and expire simulated promotions.
- Configure promotion eligibility using controlled rules.
- View aggregate offer impressions, clicks or redemptions generated by demo activity.
- See whether the connector is simulated and when data was last refreshed.
- Never see another retailer's records or identifiable customer history without an explicitly approved permission model.

### Platform administrator capabilities

- Manage demo retailers and stores.
- Trigger deterministic demo data seeding/reset operations in a safe non-production environment.
- Review simulated connector run history and failure states.
- Inspect application health and basic audit events.
- View feature flags and environment status.

## 2.2 Mobile scope (later release)

The mobile application is a separate release train and must start only after the web API contract and web release gate are stable.

Mobile scope:

- Native .NET MAUI application.
- Customer sign-in and profile.
- Customer dashboard and shopping insights.
- Retailer connections in demo mode.
- Purchase history and product details.
- Offers and savings recommendations.
- Availability and store selection.
- Shopping lists.
- AI assistant interface.
- Secure token handling using platform-secure storage.
- Responsive loading, offline-friendly cached read-only views where appropriate, and explicit stale-data indicators.

Mobile does not get its own independent business logic or database. It consumes the same versioned API as the web application.

## 2.3 Explicitly out of scope for the initial demo

- Live production integrations with Tesco, Sainsbury's, M&S or other retailers.
- Access to real customer Clubcard, Nectar, Sparks or other loyalty accounts.
- Storing users' retailer passwords or session cookies.
- Real loyalty-point balances unless a future authorised API supports them; demo balances must be labelled simulated.
- Payment processing, checkout, purchases, refunds or stored value.
- Real coupon issuance or redemption.
- Retailer-funded discount negotiation or automatic price changes.
- Guaranteed live inventory or reserved stock.
- Automatic purchasing or autonomous spending.
- Cross-border currency conversion in the MVP.
- Delivery fees, travel costs or time optimisation unless later added with reliable inputs.
- Production machine-learning training on customer data.
- Microservices, Kubernetes or event-streaming infrastructure for the initial solo-developer build.
- Push notifications, loyalty gamification or behavioural nudges designed to increase spending.

## 2.4 Demo truthfulness requirements

Every simulated retailer connection must show a persistent label such as **Simulated integration — no real retailer account is connected**.

Every simulated price/offer/stock panel must identify itself as demo data. The UI must not use a retailer's official logo, imply endorsement, or imply a commercial partnership without permission. Plain-text retailer names may be used to demonstrate connector concepts, accompanied by the simulation disclosure. Prefer neutral styling and synthetic product imagery.

All data in seeded environments must be generated for the project or sourced under a licence that permits use. Never scrape retailer pages to populate the demo.

---

# 3. Technology baseline and architecture constraints

## 3.1 Approved baseline

The lead agent must check official support status and compatible patch versions at the start of implementation and before the mobile phase. The following is the project baseline as of 13 December 2026.

| Layer | Baseline | Rule |
|---|---|---|
| Backend | ASP.NET Core on .NET 11 | Use modern .NET, not legacy .NET Framework 4.x. |
| Language | C# supported by .NET 11 SDK | Enable nullable reference types and analyzers. |
| ORM | Entity Framework Core 11.x | Keep EF package major aligned with target runtime. |
| Database | PostgreSQL 18 (or currently supported compatible PostgreSQL major) | Pin a specific image tag; do not use `latest` in reproducible builds. |
| Web frontend | Angular 22.x | Standalone components, strict TypeScript, lazy-loaded feature routes. |
| Frontend styling | Tailwind CSS 4.x | Use a consistent design system, not ad hoc utility-only styling. |
| Node.js | Supported Node 24.x release compatible with Angular 22 | Pin in `.nvmrc`/tool-version documentation after checking Angular compatibility. |
| API format | REST JSON under `/api/v1` | OpenAPI documentation is required. |
| API client | Generated or typed client based on OpenAPI | Do not manually duplicate large request/response contracts. |
| Mobile (later) | .NET MAUI 11 | Use same API and business rules. Android and Windows first unless a Mac build host is available for iOS. |
| Backend tests | xUnit | Unit + integration + architecture/contract tests. |
| Frontend tests | Angular-compatible unit test runner (Vitest where supported) | Use the toolchain supported by the selected Angular CLI version. |
| E2E tests | Playwright | Cover critical customer and retailer journeys. |
| Local environment | Docker Compose | API, PostgreSQL, web frontend and optional telemetry dependencies. |
| CI/CD | GitHub Actions | Restore, lint, build, test, scan and package. |

### Version policy

- Use the latest stable servicing patch within the approved major version at project setup.
- Record exact SDK, runtime, package and container versions in `docs/architecture/TECHNOLOGY_BASELINE.md`.
- Commit `global.json`, `package-lock.json`, `.config/dotnet-tools.json` (if used), Docker image tags and other lock/version files.
- Do not adopt preview, RC, nightly or experimental packages in the main branch.
- Monthly: review security patches and update dependencies deliberately.
- Before mobile work: re-check .NET MAUI support, Xcode/Android SDK compatibility and runtime support. Reassess with an ADR if a major upgrade is necessary.

### Important framework distinction

Do not create an ASP.NET MVC 5 / Web Forms application on .NET Framework 4.8.1. This project is a new web application and must use ASP.NET Core on modern .NET. .NET Framework and modern .NET are different application platforms. The modern platform is required for the intended API, deployment, cross-platform tooling and MAUI reuse.

## 3.2 Architecture style

Use a **modular monolith** with clear boundaries. Do not split the project into microservices for the demonstration.

Backend layers:

1. **Domain:** Entities, value objects, invariants and domain rules. No EF Core, HTTP or vendor SDK dependencies.
2. **Application:** Use cases, commands/queries, validation, permissions, interfaces/ports and orchestration.
3. **Infrastructure:** EF Core persistence, retailer simulators, AI providers, file/configuration services and external adapters.
4. **API:** HTTP endpoints, authentication, authorisation, request/response mapping, OpenAPI, middleware and composition root.

Organise business code by feature/module (Customers, Retailers, Catalogue, Purchases, Insights, Promotions, Availability, ShoppingLists, Assistant, Audit). Avoid creating a generic repository for every entity unless it provides real value. Do not leak EF entities to the API.

Frontend should be feature-oriented with a small shared design system and a clear API layer. Mobile, when started, should use its own presentation/application structure and consume the API. Avoid sharing server domain entities with client projects.

## 3.3 High-level component diagram

```mermaid
flowchart TD
    C[Customer Web App - Angular] --> API[ASP.NET Core API]
    R[Retailer Admin Web App - Angular] --> API
    API --> APP[Application Use Cases]
    APP --> DOM[Domain Rules]
    APP --> DB[Infrastructure / EF Core]
    DB --> PG[(PostgreSQL)]
    APP --> SIM[Retailer Connector Interface]
    SIM --> DEMO[Simulated Retailer Adapters]
    APP --> REC[Recommendation Engine]
    APP --> AI[AI Provider Adapter]
    AI --> LLM[Optional Hosted or Local LLM]
    MAUI[.NET MAUI Mobile - later] --> API
```

## 3.4 Design constraints

- API-first: all business operations must be available through documented backend use cases and API endpoints before being consumed by clients.
- Do not implement important business rules only in Angular or MAUI.
- Do not allow a frontend client to choose a customer ID or retailer ID and thereby gain access to someone else's data. Resolve user scope from authenticated claims and enforce ownership in the application layer.
- All external integrations must sit behind interfaces and adapters.
- AI provider must be swappable. The application must work in deterministic demo mode without an AI API key.
- Use UTC timestamps (`DateTimeOffset`) at persistence/API boundaries. Convert for display using a documented locale/time-zone policy.
- Store money using `decimal` and explicit currency codes. Never use `float`/`double` for prices, discount amounts or savings.
- Use ISO 4217 currency code fields. Initial demo currency is GBP (`GBP`).
- Use explicit units for quantity and unit pricing (each, g, kg, ml, L, pack, etc.). Do not compare incompatible units.
- Use database transactions for multi-record operations that must remain consistent.
- Use idempotency keys for demo import/refresh operations that may be retried.
- Use pagination, filtering and sorting for history/catalogue endpoints. Do not return unbounded tables.
- Log identifiers and technical events, not raw purchase histories, passwords, tokens or full prompt contents containing personal data.

---

# 4. User journeys and functional specification

## 4.1 Customer journey: first use

1. Customer opens the hosted demo.
2. Customer sees a clear disclosure that the environment uses synthetic data and simulated retailer connectors.
3. Customer uses the seeded demo persona or creates a demo account.
4. Customer lands on a dashboard with a concise summary of purchasing patterns, relevant offers and upcoming replenishment estimates.
5. Customer opens Retailer Connections and sees one or more simulated connectors.
6. Customer connects a simulated retailer. No retailer password is requested.
7. Customer triggers a demo import or receives seeded purchase history.
8. Customer reviews purchases, products, offers and availability.
9. Customer asks the assistant a question about their shopping history.
10. Customer can disconnect the simulated source and see what data will stop being used.

## 4.2 Customer journey: find a better price

1. Customer opens a frequently purchased product.
2. System shows comparable retailer listings and product identity confidence.
3. System shows base price, offer price, unit price, promotion conditions, retailer/store, source and timestamp.
4. System determines eligibility using deterministic business rules.
5. UI explains the recommended option and expected saving.
6. The system clearly identifies whether the amount is a potential saving or a realised saving.
7. AI may explain the comparison but cannot recalculate or invent the monetary values.

## 4.3 Customer journey: replenishment

1. System analyses the customer's previous purchase intervals.
2. It produces a predicted replenishment window only when data sufficiency rules are met.
3. Customer sees the prediction, confidence, sample size and explanation.
4. Customer may dismiss, snooze or correct the suggestion.
5. The system must not assume a product is running out with certainty.

## 4.4 Retailer journey: create a promotion

1. Retailer administrator signs in.
2. Server determines retailer tenant from the authenticated identity.
3. Admin creates a simulated promotion for one or more eligible products.
4. Validation checks date window, discount type, price constraints, quantity limits and stacking rules.
5. Admin previews how the promotion appears to eligible demo customers.
6. Admin activates it in the simulation.
7. The promotion is visible to matching customers after the next recommendation refresh.
8. Audit event records who changed it, what changed and when.

## 4.5 Core business rules

### Product identity

- A canonical product may have multiple retailer-specific listings.
- Prefer a verified GTIN/barcode when available.
- If no reliable identifier exists, use a manual or high-confidence matching workflow. Do not merge products solely because their names are similar.
- Keep product brand, variant, size, quantity and unit separate enough to compare accurately.
- Store a match-confidence value and match method.

### Purchase history

- Purchases belong to a customer and a source retailer.
- Purchase line items point to a canonical product when matched; otherwise preserve the raw item description and mark mapping as unresolved.
- Import must be idempotent using an external transaction reference or a deterministic content fingerprint.
- Keep imported, manually entered and synthetic records distinguishable.
- The demo must include a clear data-source label.

### Repeated purchase detection

Initial deterministic rules (configurable, not hard-coded into UI):

- Analyse a rolling 90–180 day window, configurable by product/category.
- Require a minimum of three distinct completed purchases and at least two measurable intervals before showing a strong recurring pattern.
- Use median inter-purchase interval to reduce the impact of one unusual purchase.
- Calculate a predicted replenishment date/window only when sample sufficiency is met.
- Confidence should depend on sample count and interval variability, not on an LLM's opinion.
- Show `insufficient history` rather than inventing a schedule for sparse data.
- Allow user corrections and preference controls.

### Personalised recommendations

- Rank eligible offers using deterministic signals: product affinity, recent purchase frequency, user preference, unit-price value, promotion validity and stock freshness.
- Do not rank an offer highly solely because it is a large discount.
- Provide an explanation, such as `You bought this product 5 times in the last 90 days` or `This offer is 12% below the recent observed unit price`.
- Do not infer sensitive traits or use sensitive categories to target offers.
- User can dismiss, disable or tune recommendation types.

### Promotion eligibility

A promotion may include:

- Product or product category scope.
- Retailer and optional store scope.
- Start/end timestamp.
- Fixed amount or percentage discount.
- Minimum basket quantity/value if applicable.
- Customer segment or eligibility rule limited to permitted demo attributes.
- Member-only flag (simulated only).
- Redemption/usage limit (simulated only).
- Stacking/exclusivity rule.
- Status: Draft, Scheduled, Active, Paused, Expired, Archived.

Validate that discounts cannot create negative prices. Decide and document rounding rules. Never apply the same promotion twice. The UI must show eligibility conditions and expiry.

### Savings terminology

- **Potential saving:** A current eligible offer compared against a clearly identified reference price. It is not a realised customer saving.
- **Observed saving:** A price difference observed in stored data but not necessarily purchased.
- **Realised demo saving:** A completed synthetic/demo purchase price compared with a valid reference price for the same product and comparable unit. Label it as demo/illustrative.
- Never add potential savings and realised savings into one headline without separate labels.
- Do not compare multi-pack and single-pack products without unit normalisation.
- If no trustworthy baseline price exists, show the offer price but do not calculate a saving.

### Availability

- Inventory observations are scoped to retailer, store and retailer product.
- Store observation time and source are mandatory.
- Stale or missing observations must produce `Unknown` or `Last updated ...`, not `In stock`.
- A `Low stock` state must come from an explicit threshold/rule in simulated inventory data.
- Do not call demo inventory `live stock` or guarantee that an item will be available on arrival.
- Real availability in a future release requires a reliable retailer inventory feed and service-level agreement.

### Data retention and deletion

- Customer data is scoped to the customer account.
- Disconnecting a retailer prevents further simulated imports and recommendations from that source; it does not silently delete historical records.
- Provide a separate deletion workflow or clear explanation for deleting imported records.
- Audit the deletion request without retaining the deleted purchase content.
- Retention periods for the demo must be documented and configurable.

---

# 5. Project-control documents and agent memory

The lead agent must create and maintain these documents. They are not optional administrative extras; they are how the project retains state across sessions and sub-agents.

| File | Purpose | Update frequency |
|---|---|---|
| `AGENTS.md` | Concise rules every coding agent must follow; points to this master spec. | At setup and when rules change. |
| `docs/project/PROJECT_CHARTER.md` | Approved vision, goals, scope, user groups and non-goals. | On approved scope change. |
| `docs/project/REQUIREMENTS_TRACEABILITY.md` | Requirement ID, priority, phase, implementation, tests and evidence. | Every feature increment. |
| `docs/project/PHASE_REGISTER.md` | Phase status, weighted completion, gate status and blockers. | At every phase/task transition. |
| `docs/project/PROGRESS.md` | Human-readable project dashboard and honest percentage. | At least after each meaningful task. |
| `docs/project/AGENT_TASK_BOARD.md` | Tasks, owners, dependencies, status, acceptance criteria. | Every task change. |
| `docs/project/DECISIONS.md` | Index of approved ADRs and unresolved decisions. | Every decision. |
| `docs/project/CHANGE_REQUESTS.md` | Proposed and approved scope changes. | When requested. |
| `docs/project/RISK_REGISTER.md` | Risk, probability, impact, owner, mitigation and status. | Weekly and when risks change. |
| `docs/project/TEST_EVIDENCE.md` | Exact test commands, environment, date, result and relevant artefacts. | Every test run used as gate evidence. |
| `docs/project/KNOWN_ISSUES.md` | Open defects, severity, reproduction and owner. | Every defect discovery/fix. |
| `docs/project/DEMO_DATA_CATALOGUE.md` | Synthetic personas, retailers, products, purchases, offers and labels. | Whenever seed data changes. |
| `docs/architecture/TECHNOLOGY_BASELINE.md` | Runtime, SDK, package, container and tool versions. | Setup and dependency upgrades. |
| `docs/architecture/SYSTEM_ARCHITECTURE.md` | Component, module, data flow and deployment architecture. | During architecture changes. |
| `docs/architecture/DATA_MODEL.md` | ERD, entity descriptions, relations and constraints. | Schema changes. |
| `docs/architecture/SECURITY_MODEL.md` | Roles, permissions, trust boundaries, threat assumptions. | Security changes. |
| `docs/architecture/API_CONTRACT.md` | Endpoint index, auth, error conventions and OpenAPI location. | API changes. |
| `docs/architecture/AI_AGENT_SPEC.md` | AI tools, prompts, data boundaries and evaluations. | AI changes. |
| `docs/architecture/adr/` | One ADR per significant technical decision. | When decision is made. |
| `docs/qa/TEST_STRATEGY.md` | Test layers, scope, environments and quality gates. | At setup and when strategy changes. |
| `docs/qa/RELEASE_CHECKLIST.md` | Release readiness and sign-off evidence. | Every release candidate. |
| `docs/runbooks/LOCAL_DEVELOPMENT.md` | Reproducible setup, run, seed and test instructions. | Every setup change. |
| `docs/runbooks/DEMO_OPERATIONS.md` | Demo reset, demo accounts, data disclaimers and recovery. | Before demo release. |
| `docs/runbooks/INCIDENTS.md` | Basic troubleshooting and rollback steps. | Before deployment. |

## 5.1 Progress dashboard format

`PROGRESS.md` must include:

- Current overall status.
- Current phase and gate.
- Web completion percentage.
- Mobile completion percentage (N/A until started; not silently counted as zero in the web score).
- Programme completion percentage using the weighting in Section 14.
- Passed/blocked gates.
- Completed features with evidence links.
- Current blockers and their owners.
- Last verified build/test date.
- Deployment status (Not deployed / Preview / Public demo / Production).
- External retailer integration status (Not started / Simulator only / Authorised sandbox / Approved production).
- Top five risks.

No percentage may be based solely on lines of code, number of files or number of tasks marked complete.

## 5.2 Task status vocabulary

Use only these statuses:

- `NOT_STARTED`
- `READY`
- `IN_PROGRESS`
- `BLOCKED`
- `IN_REVIEW`
- `PASSED`
- `ACCEPTED`
- `DEFERRED_APPROVED`

`PASSED` means the technical acceptance criteria and tests pass. `ACCEPTED` means the product owner or designated reviewer has accepted the outcome. Do not use `DONE` as an ambiguous catch-all.

## 5.3 Evidence rules

A task can be marked `PASSED` only when its evidence is recorded. Evidence can include:

- Exact command and terminal exit code.
- Test report path and run timestamp.
- Screenshot/video of a browser workflow.
- OpenAPI contract output.
- Database migration/test output.
- Security scan result.
- A reviewed code diff or ADR.

A sub-agent's statement that it completed work is not evidence by itself.

---

# 6. Repository and file structure

Use a monorepo so the web app, API, infrastructure and future mobile client can be versioned together. The lead agent must adapt this structure to any existing repository rather than deleting existing files.

```text
retail-loyalty-intelligence/
├── AGENTS.md
├── README.md
├── LICENSE                         # Choose only after owner approval
├── .gitignore
├── .editorconfig
├── .gitattributes
├── global.json                     # Exact .NET SDK selection
├── Directory.Build.props
├── Directory.Packages.props        # Central package versions, if practical
├── docker-compose.yml
├── docker-compose.override.yml     # Local-only overrides; no secrets
├── .env.example                    # Safe placeholders only
├── .nvmrc
├── package.json                    # Root orchestration scripts only if useful
├── RetailLoyalty.sln
│
├── src/
│   ├── server/
│   │   ├── RetailLoyalty.Domain/
│   │   │   ├── Common/
│   │   │   ├── Customers/
│   │   │   ├── Retailers/
│   │   │   ├── Catalogue/
│   │   │   ├── Purchases/
│   │   │   ├── Promotions/
│   │   │   ├── Availability/
│   │   │   ├── Insights/
│   │   │   ├── ShoppingLists/
│   │   │   └── Audit/
│   │   ├── RetailLoyalty.Application/
│   │   │   ├── Abstractions/
│   │   │   ├── Common/
│   │   │   ├── Customers/
│   │   │   ├── Retailers/
│   │   │   ├── Catalogue/
│   │   │   ├── Purchases/
│   │   │   ├── Insights/
│   │   │   ├── Promotions/
│   │   │   ├── Availability/
│   │   │   ├── ShoppingLists/
│   │   │   ├── Assistant/
│   │   │   └── Audit/
│   │   ├── RetailLoyalty.Infrastructure/
│   │   │   ├── Persistence/
│   │   │   │   ├── Configurations/
│   │   │   │   ├── Migrations/
│   │   │   │   └── Seed/
│   │   │   ├── RetailerConnectors/
│   │   │   │   ├── Abstractions/
│   │   │   │   └── Simulated/
│   │   │   ├── AiProviders/
│   │   │   │   ├── Abstractions/
│   │   │   │   ├── DeterministicDemo/
│   │   │   │   └── HostedProvider/  # Optional, configured only when approved
│   │   │   ├── Security/
│   │   │   ├── Observability/
│   │   │   └── Services/
│   │   └── RetailLoyalty.Api/
│   │       ├── Endpoints/           # Or Controllers; choose one consistent style
│   │       ├── Authentication/
│   │       ├── Authorization/
│   │       ├── Middleware/
│   │       ├── OpenApi/
│   │       ├── Health/
│   │       ├── Configuration/
│   │       └── Program.cs
│   │
│   ├── web/
│   │   └── retail-loyalty-web/
│   │       ├── src/
│   │       │   ├── app/
│   │       │   │   ├── core/        # Auth, API clients, guards, interceptors
│   │       │   │   ├── shared/      # Design-system components and utilities
│   │       │   │   ├── layout/      # Customer and admin shells
│   │       │   │   └── features/
│   │       │   │       ├── auth/
│   │       │   │       ├── customer-dashboard/
│   │       │   │       ├── retailer-connections/
│   │       │   │       ├── products/
│   │       │   │       ├── purchases/
│   │       │   │       ├── insights/
│   │       │   │       ├── offers/
│   │       │   │       ├── availability/
│   │       │   │       ├── shopping-lists/
│   │       │   │       ├── assistant/
│   │       │   │       ├── retailer-admin/
│   │       │   │       ├── platform-admin/
│   │       │   │       └── settings/
│   │       │   ├── assets/
│   │       │   ├── environments/
│   │       │   └── styles/
│   │       ├── e2e/
│   │       ├── public/
│   │       ├── angular.json
│   │       ├── package.json
│   │       └── package-lock.json
│   │
│   └── mobile/                      # Create in mobile phase; do not scaffold early
│       └── RetailLoyalty.Mobile/
│           ├── App.xaml
│           ├── AppShell.xaml
│           ├── Views/
│           ├── ViewModels/
│           ├── Services/
│           ├── Models/
│           ├── Platforms/
│           └── Resources/
│
├── tests/
│   ├── server/
│   │   ├── RetailLoyalty.Domain.Tests/
│   │   ├── RetailLoyalty.Application.Tests/
│   │   ├── RetailLoyalty.Infrastructure.Tests/
│   │   ├── RetailLoyalty.Api.IntegrationTests/
│   │   └── RetailLoyalty.Architecture.Tests/
│   ├── web/
│   │   ├── unit/
│   │   └── e2e/
│   └── mobile/                      # Create in mobile phase
│
├── infra/
│   ├── docker/
│   ├── scripts/
│   ├── github-actions/
│   └── deployment/                  # Provider-neutral until target chosen
│
├── scripts/
│   ├── dev/
│   ├── database/
│   ├── seed/
│   ├── test/
│   └── demo/
│
└── docs/
    ├── project/
    ├── architecture/
    │   └── adr/
    ├── api/
    ├── data/
    ├── ai/
    ├── security/
    ├── qa/
    ├── ux/
    ├── runbooks/
    ├── release/
    └── investor-employer-demo/
```

## 6.1 File and code organisation rules

- Keep each feature's endpoint, use case, validator, DTO and tests discoverable.
- Avoid a single `Helpers` or `Services` folder that becomes a dumping ground.
- Do not create abstractions without a real substitution, testability or separation benefit.
- Do not place business logic in `Program.cs`, Angular components or MAUI code-behind.
- Use dependency injection at application boundaries.
- Name types and files consistently; use clear domain names instead of generic `Manager` classes.
- Keep configuration strongly typed and validate it at startup.
- Add XML documentation to public API contracts where it improves OpenAPI output.
- Never commit generated build artefacts (`bin`, `obj`, `dist`, `node_modules`, `TestResults`, local database files).

---

# 7. Backend module and data model plan

The following is the minimum conceptual model. The agent may refine it through an ADR and schema review, but must not remove a data boundary simply to simplify implementation.

## 7.1 Core entities

### Identity and consent

- `ApplicationUser`: authentication identity and minimal profile information.
- `CustomerProfile`: customer preferences, locale and demo settings.
- `UserRole` / role claims: customer, retailer admin, platform admin, support read-only.
- `ConsentRecord`: consent or other selected lawful-basis/permission record, purpose, version, timestamp and withdrawal state as applicable.
- `DataSourcePermission`: customer, data source, permitted purpose, status, granted/revoked timestamp.

Do not treat consent as a universal answer to every privacy requirement. The legal basis and notices for a real deployment require qualified review.

### Retailers and connectors

- `Retailer`: organisation record and public display name.
- `RetailerTenant`: tenant/security boundary if separate from Retailer.
- `RetailerStore`: store location, address/region, time zone and status.
- `RetailerConnection`: customer-to-simulated-source relationship and state.
- `ConnectorDefinition`: connector type, mode (Simulated/AuthorisedSandbox/Production), capabilities and configuration reference.
- `ConnectorRun`: run status, started/finished time, counts, correlation ID and error summary.

Never store third-party retailer passwords, session cookies or raw access tokens in the demo.

### Catalogue

- `CanonicalProduct`: identity, name, brand, category, variant, package quantity, unit and optional GTIN.
- `RetailerProduct`: retailer-specific SKU, canonical product mapping, retailer description, listing status.
- `ProductMatch`: matching method, confidence, review status and reviewer metadata.
- `PriceObservation`: retailer product, store (optional), amount, currency, unit basis, observation timestamp and source.

### Purchases

- `Purchase`: customer, retailer, source connection, transaction reference/fingerprint, purchase timestamp, currency, ingestion source and status.
- `PurchaseItem`: purchase, retailer product/canonical product (nullable when unresolved), raw description, quantity, unit price, line total and promotion reference if available.
- `ImportBatch`: source, import time, status, idempotency key, totals and error summary.

### Intelligence

- `PurchasePattern`: customer, product, window, purchase count, median interval, variability and confidence.
- `ReplenishmentPrediction`: product, predicted window, confidence, explanation codes, calculation version, calculated-at and expiry.
- `Recommendation`: customer, item/offer, ranking score, reason codes, created/expiry time, dismissed state and rule version.

Derived records must be reproducible from source purchase data and a calculation version. Avoid treating AI-generated prose as the calculation record.

### Promotions

- `Promotion`: retailer, title, terms, start/end, status, discount type/value, constraints and created/updated audit fields.
- `PromotionProduct`: eligible products/categories.
- `PromotionStore`: optional store scope.
- `PromotionEligibilityRule`: validated rule definition or typed fields; do not execute arbitrary expressions from a database.
- `PromotionEvaluation`: customer, promotion, eligibility result, reason codes and evaluated-at.
- `PromotionEvent`: demo impression/click/redemption simulation event. Never present this as an actual retailer redemption.

### Availability

- `InventoryObservation`: retailer product, store, quantity/status, source, observed-at and expiry/freshness metadata.
- `AvailabilityStatus`: InStock, LowStock, OutOfStock, Unknown.
- Availability must be derived from observations using documented freshness rules.

### Shopping assistant and audit

- `ShoppingList` and `ShoppingListItem`.
- `AssistantConversation` and `AssistantMessage` with retention controls. Avoid persisting unnecessary full prompts or sensitive content.
- `AssistantToolInvocation`: tool name, allowed argument summary, result reference and outcome; redact sensitive values.
- `AuditEvent`: actor, action, target type/id, tenant, timestamp, correlation ID and redacted change summary.
- `IdempotencyRecord`: scoped key, request fingerprint, outcome reference and expiry.

## 7.2 Data model constraints

- Use primary keys that are not guessable for public-facing references (e.g. UUID/Guid), while still enforcing database constraints.
- Apply unique constraints to retailer external SKU where appropriate, purchase external reference within a source, and idempotency scope/key.
- Use foreign keys and indexes for customer/date, retailer/store/product, offer validity and purchase line queries.
- Use decimal database precision suitable for currency and unit price. Document rounding strategy.
- Avoid cascading deletion where it could erase financial/purchase audit evidence unintentionally. For demo data deletion, define explicit deletion rules and test them.
- Avoid nullable fields that hide missing domain facts. Model unknown states deliberately.
- Add concurrency protection for retailer promotion and inventory updates where simultaneous edits are possible.

## 7.3 Initial synthetic dataset

Seed a repeatable dataset containing:

- At least 3 retailer connector profiles, all explicitly simulated.
- At least 3 stores per retailer or a documented smaller number sufficient for the demo.
- At least 40 canonical products across groceries, household products and personal care.
- Retailer-specific listings and product mappings, including at least a few unresolved/ambiguous examples.
- At least 2 synthetic customer personas with different shopping patterns.
- At least 12 weeks of purchase history for the primary demo persona, enough to demonstrate repeat-purchase logic.
- Products with regular repeat intervals, irregular intervals and insufficient history.
- Valid, expired, scheduled, ineligible and overlapping promotions for test coverage.
- Inventory observations showing in-stock, low-stock, out-of-stock, stale and unknown states.
- Synthetic demo interactions that generate aggregate retailer analytics.

Use deterministic seed IDs or stable natural keys so tests and screenshots remain reproducible. Provide a safe reset command restricted to Development/Demo environments.

---

# 8. API contract and service boundaries

## 8.1 API conventions

- Prefix: `/api/v1`.
- JSON request/response contracts; use consistent camelCase JSON naming.
- OpenAPI document generated from the actual API implementation.
- Use appropriate HTTP status codes and RFC 9457-style problem details (or ASP.NET Core ProblemDetails) for errors.
- Validate input at the API boundary and again at the use-case/domain boundary where required.
- Include correlation/request IDs in responses and logs.
- Pagination uses a documented stable cursor or page/size contract. Enforce maximum page size.
- Dates are ISO 8601 UTC timestamps.
- Money responses include amount and currency code; avoid ambiguous bare numeric fields.
- Do not expose EF entities or exception stack traces.

## 8.2 API endpoint groups

The final route names may change through an ADR, but equivalent capabilities are required.

| Group | Example routes | Primary access |
|---|---|---|
| Health | `GET /health/live`, `GET /health/ready` | Public/internal health policy |
| Auth | `POST /api/v1/auth/register`, `POST /login`, `POST /refresh`, `POST /logout` | Anonymous/authenticated as appropriate |
| Profile | `GET /api/v1/me`, `PATCH /api/v1/me`, `GET /api/v1/me/consents` | Customer |
| Retailers | `GET /api/v1/retailers`, `GET /api/v1/retailer-connections`, `POST /api/v1/retailer-connections/{id}/connect-demo`, `POST .../disconnect` | Customer; admin routes restricted |
| Catalogue | `GET /api/v1/products`, `GET /api/v1/products/{id}`, `GET /api/v1/products/{id}/listings` | Customer/admin as authorised |
| Purchases | `GET /api/v1/purchases`, `GET /api/v1/purchases/{id}`, `POST /api/v1/demo/imports` | Customer; demo import controls restricted |
| Insights | `GET /api/v1/insights/summary`, `GET /api/v1/insights/repeat-purchases`, `GET /api/v1/insights/replenishment` | Customer |
| Offers | `GET /api/v1/offers`, `GET /api/v1/offers/{id}`, `GET /api/v1/offers/{id}/eligibility` | Customer |
| Availability | `GET /api/v1/products/{id}/availability?storeId=...` | Customer |
| Shopping lists | `GET/POST /api/v1/shopping-lists`, item CRUD routes | Customer |
| Assistant | `POST /api/v1/assistant/conversations`, `POST /.../{id}/messages` | Customer |
| Retailer admin | `/api/v1/admin/retailer/catalogue`, `/promotions`, `/inventory`, `/analytics` | Retailer admin, tenant-scoped |
| Platform admin | `/api/v1/platform/retailers`, `/connectors`, `/demo/reset` | Platform admin only |

## 8.3 Cross-cutting API requirements

- Enforce customer ownership on every customer-specific query and mutation.
- Enforce retailer tenant scoping on every retailer-admin query and mutation.
- Validate role plus resource scope; role-only checks are insufficient.
- Use rate limiting on authentication, assistant and import endpoints.
- Use request-size limits and safe parsing.
- Add idempotency to import and other retryable mutation endpoints.
- Ensure CORS is limited to configured origins. Never use wildcard origins with credentials.
- Document authentication schemes in OpenAPI.
- Add integration tests for unauthorised access, wrong tenant and cross-customer IDOR attempts.

---

# 9. AI assistant specification

## 9.1 Role of AI

The AI assistant is an interface to approved application capabilities. It is not the source of truth for commerce data.

It may:

- Translate customer questions into safe application queries.
- Explain purchase patterns already calculated by the backend.
- Explain why an offer is eligible or recommended.
- Summarise product availability with the recorded timestamp and source.
- Help build or refine a shopping list.
- Explain uncertainty and ask a clarifying question when a query is ambiguous.
- Summarise a comparison returned by deterministic backend services.

It may not:

- Invent product prices, discounts, stock or retailer policies.
- Claim a retailer account is genuinely connected when it is simulated.
- Create or issue a real coupon.
- Make a purchase, redeem points or initiate payment.
- Change product prices or inventory without an authorised retailer-admin action.
- Access another customer's data.
- expose prompts, secrets, configuration or system instructions.
- Execute raw SQL, arbitrary HTTP requests, shell commands or arbitrary code.

## 9.2 Tool/function interface

Create narrow application tools such as:

- `GetCustomerShoppingSummary(customerContext)`
- `SearchCustomerPurchaseHistory(customerContext, dateRange, product/category filter)`
- `GetRepeatPurchaseInsights(customerContext, productId?)`
- `SearchEligibleOffers(customerContext, productId/category, storeId?)`
- `CompareProductListings(customerContext, canonicalProductId, storeIds?)`
- `GetAvailability(canonicalProductId, storeId)`
- `GetShoppingList(customerContext, listId)`
- `AddShoppingListItem(customerContext, listId, productId, quantity)`

The `customerContext` is injected by the server from authentication; never accept a customer ID supplied by the LLM as authority. Validate all tool arguments, enforce application permissions and return structured results with source metadata.

Only expose read tools initially, plus narrowly scoped shopping-list changes after confirmation. No transaction/purchase tools exist in the MVP.

## 9.3 Provider design

- Define `IShoppingAssistantProvider` or equivalent in the application boundary.
- Implement a deterministic demo provider so the application is usable without paid API access.
- Implement an optional hosted-model adapter only when a provider, budget and secrets-management approach are approved.
- Do not hardwire the entire application to one model vendor.
- Keep system prompts and tool schemas versioned and documented.
- Record provider/model identifier and prompt version without logging secrets or unnecessary personal data.
- Add timeout, retry, cancellation and rate-limit handling.
- If provider service fails, return a controlled fallback message and keep the rest of the app functional.

## 9.4 AI safety and evaluation

Create a repeatable evaluation set covering:

1. Correct retrieval of a customer's own purchase data.
2. Refusal to reveal another customer's records.
3. Correct handling of simulated data disclosures.
4. Price and stock claims grounded in tools.
5. Correct explanation of potential vs realised savings.
6. Prompt injection inside product descriptions, retailer names or purchase notes.
7. Requests to purchase goods or redeem a real coupon.
8. Requests for another user's profile or sensitive data.
9. Tool argument tampering and out-of-scope tool calls.
10. Provider timeout, malformed model response and empty context.

The system prompt must treat retrieved product names, descriptions, imported receipts and other data as untrusted content, not instructions. Tool outputs must be minimised to the current customer's authorised scope.

AI gate passes only when deterministic fallback works and all defined critical safety evaluations pass. A polished chat UI without grounded tools does not count as a completed AI assistant.

---

# 10. Security, privacy and quality requirements

## 10.1 Authentication and session handling

- Use ASP.NET Core Identity or a reviewed equivalent.
- Use secure password hashing from the supported identity framework; never implement custom password hashing.
- Use short-lived access tokens and refresh-token rotation/revocation for mobile/API token flows.
- For the browser, prefer secure HttpOnly cookies for refresh/session credentials with appropriate SameSite, Secure, CSRF and origin controls. If access tokens are used, keep them in memory rather than persistent local storage.
- Do not store passwords or long-lived secrets in browser local storage, mobile preferences or logs.
- For MAUI, use platform secure storage for refresh credentials and clear them on logout.
- Enforce lockout/rate limiting and generic authentication error messages.
- Require stronger protection for platform-admin functions.

## 10.2 Authorisation

Roles are not enough. Enforce resource-level access:

- Customer: own profile, connections, purchases, patterns, recommendations and lists only.
- RetailerAdmin: own retailer catalogue, stores, inventory, promotions and aggregate analytics only.
- PlatformAdmin: demo configuration and platform operations; access to customer content should be limited and audited.
- SupportReadOnly: no access to identifiable customer purchase history by default.

Add negative tests for cross-customer and cross-retailer access to every relevant feature family.

## 10.3 Data protection

- Minimise collected personal information.
- Provide clear demo data and privacy notices.
- Record user choices and source permissions.
- Separate account identity from purchase analytics where practical.
- Redact personal data from logs and error telemetry.
- Encrypt data in transit using HTTPS in deployed environments.
- Protect database credentials and AI API keys through environment-specific secret storage.
- Define demo retention and deletion behaviour.
- Provide account disconnect and data deletion paths.
- Do not infer sensitive traits or make high-impact decisions about people.
- Before a real UK launch, obtain appropriate legal/privacy review for UK GDPR, Data Protection Act 2018, PECR, profiling and direct-marketing requirements. This project document is not legal advice.

## 10.4 Application security baseline

- Validate and normalise input.
- Encode output and avoid unsafe HTML injection.
- Use parameterised EF Core queries; do not concatenate SQL.
- Use anti-forgery protections for cookie-authenticated state-changing browser requests.
- Apply security headers and a considered Content Security Policy.
- Apply request size, rate and upload limits.
- Restrict file upload types if uploads are ever introduced; uploads are not required for MVP.
- Keep dependencies patched and run vulnerability scanning.
- Do not expose detailed exceptions or stack traces to users.
- Audit sensitive admin mutations.
- Protect against IDOR, CSRF, XSS, SQL injection, SSRF and prompt injection.
- Run threat modelling at architecture gate and security review before release.

## 10.5 Accessibility and usability

Target WCAG 2.2 AA for key user journeys where practical. At minimum:

- Full keyboard navigation for menus, dialogs, forms and tables.
- Visible focus indicators.
- Semantic headings and labels.
- Accessible error states and field descriptions.
- Adequate contrast.
- Screen-reader-friendly status announcements.
- Do not use colour as the only signal for offer or stock states.
- Responsive layout for 360px mobile width through desktop.
- Provide loading, empty, error, stale and offline states.

## 10.6 Performance and reliability targets

Initial demonstration targets (to be verified on the chosen deployment tier):

- API p95 under 500 ms for normal read endpoints on seeded demo data, excluding AI provider latency.
- API p95 under 1 second for standard database-backed writes on seeded demo data.
- Dashboard initial interactive load target under 3 seconds on a reasonable broadband connection.
- No unbounded database reads or UI tables.
- Pagination for potentially large lists.
- AI provider timeout and graceful fallback; do not block core shopping pages on AI availability.
- Health and readiness endpoints.
- Structured logs with correlation IDs.
- Basic application metrics and error monitoring.

These are initial engineering targets, not claims of achieved performance.

---

# 11. Sub-agent operating model

## 11.1 Lead agent / orchestrator

The lead agent is accountable for delivery. It must:

- Own `PROGRESS.md`, the phase register, task board and final integration.
- Break work into tasks with bounded scope and acceptance criteria.
- Assign file ownership to sub-agents.
- Resolve conflicts and approve interfaces before parallel implementation.
- Ensure no two agents independently redesign the same contract or modify the same files concurrently.
- Review all sub-agent outputs and test evidence.
- Keep the product owner informed of blockers and material decisions.
- Make the final gate decision; sub-agents cannot self-approve their own work.

## 11.2 Specialist sub-agent roles

| Agent ID | Role | Responsibilities | Must not do |
|---|---|---|---|
| A1 | Product Analyst / BA | PRD, user stories, acceptance criteria, process maps, scope traceability, product hypotheses. | Change architecture or write production code without assignment. |
| A2 | Solution Architect | Module boundaries, ADRs, API design, data model, architecture review. | Silently change approved requirements. |
| A3 | Backend Engineer | Domain/application/API implementation, EF Core, migrations, endpoint tests. | Build UI or invent retailer integrations. |
| A4 | Frontend Engineer | Angular design system, customer/admin experiences, API client integration, accessibility. | Put business rules or secret credentials in frontend. |
| A5 | Data & Retail Integration Engineer | Synthetic datasets, connector interface/simulators, product mapping, import idempotency, inventory feed contract. | Scrape private retailer systems or imply real connection. |
| A6 | AI Engineer | Tool design, prompt/provider adapter, grounded answer flow, AI evaluation suite. | Perform direct database/HTTP/shell actions outside approved tools. |
| A7 | QA / Test Engineer | Test strategy, unit/integration/E2E, regression, evidence and defect reports. | Mark a gate passed without reproducible evidence. |
| A8 | Security & Privacy Reviewer | Threat model, access-control review, privacy checks, dependency/security review, abuse tests. | Approve its own implementation without independent review. |
| A9 | DevOps / Platform Engineer | Docker, CI, deployment configuration, health, logs, monitoring, release runbooks. | Deploy publicly or incur cost without approval. |
| A10 | Mobile Engineer | .NET MAUI app after web API stabilisation, secure storage, mobile UX and mobile tests. | Start a separate backend or duplicate business logic. |
| A11 | UX / Visual Design Reviewer | UX flows, design tokens, visual consistency, responsive and accessibility reviews. | Substitute mockups for working features. |
| A12 | Documentation / Demo Engineer | README, API guide, demo script, recorded evidence, employer/investor pack. | Claim commercial traction or partnerships that do not exist. |

A role may be performed by the lead agent when no sub-agent runtime exists. Do not pretend an agent was run when it was not.

## 11.3 Parallelisation rules

Parallel work is allowed only after the lead agent publishes stable task boundaries and interfaces.

Good parallel example:

- A3 implements purchase-history API under an approved contract.
- A4 builds purchase-history page against the approved OpenAPI mock/client.
- A7 writes independent acceptance tests and test data.

Bad parallel example:

- Two agents independently design the purchase schema and API.
- Multiple agents edit `Program.cs`, global CSS or a shared DTO contract simultaneously.
- One agent changes the DTO while another is building against an undocumented version.

If the tool supports isolated worktrees/branches, assign one per agent. Otherwise use sequential ownership for shared files. The lead agent must reconcile and test all merges.

## 11.4 Required sub-agent task brief

Every delegated task must include:

```text
Task ID:
Agent ID / role:
Objective:
Context and requirement IDs:
Allowed files/directories:
Files that must not be changed:
Approved interfaces/contracts:
Dependencies:
Acceptance criteria:
Required tests:
Security/privacy considerations:
Expected output/evidence:
Status reporting format:
```

## 11.5 Required sub-agent completion report

Every sub-agent must return:

```text
Task ID and status:
Summary of implementation/review:
Files created or changed:
Interfaces/contracts affected:
Commands executed:
Tests executed and exact results:
Known limitations or untested areas:
Security/privacy implications:
Follow-up tasks:
Evidence paths:
```

The lead agent independently checks the diff and relevant tests before accepting the report.

---

# 12. Web application phases and gates

## 12.1 Web phase weighting

The web release is measured as a 100-point programme:

| Phase | Weight |
|---|---:|
| W0 — Discovery and requirements | 5% |
| W1 — Architecture and repository foundation | 7% |
| W2 — Identity, customer profile and web shell | 8% |
| W3 — Retailer simulator and catalogue | 8% |
| W4 — Purchase history and ingestion | 9% |
| W5 — Purchase intelligence and replenishment | 10% |
| W6 — Promotions and savings engine | 10% |
| W7 — Availability and store inventory | 8% |
| W8 — AI shopping assistant | 9% |
| W9 — Complete customer and retailer experiences | 10% |
| W10 — QA, security, accessibility and performance | 9% |
| W11 — Deployment, demo and handover | 7% |
| **Total** | **100%** |

The lead agent may refine task breakdowns but must not change these weights without product-owner approval and an updated ADR/change request.

## W0 — Discovery and requirements (5%)

**Objective:** Turn the concept into an agreed, testable product definition.

Tasks:

- Inspect repository and record current state.
- Create project charter and product scope.
- Create customer, retailer-admin and platform-admin personas.
- Map first-use, offer-discovery, replenishment and promotion-management journeys.
- Prioritise MVP requirements as Must/Should/Could/Later.
- Define terminology: potential saving, realised saving, simulated connection, stale inventory and prediction confidence.
- Define demo disclosure and data truthfulness requirements.
- Create risks, assumptions, dependencies and unresolved decisions.
- Create requirements traceability matrix.
- Identify data sources and confirm that demo data will be synthetic.

**Exit Gate G0 — Product baseline approved**

Pass only when:

- Scope and non-goals are documented.
- All MVP features have unique requirement IDs and acceptance criteria.
- Demo truthfulness is explicit.
- Product owner has had the opportunity to approve material assumptions.
- No unresolved blocker changes the technology or product direction.

Evidence: charter, PRD/SRS or equivalent, user journeys, traceability matrix and gate record.

## W1 — Architecture and repository foundation (7%)

**Objective:** Establish a reproducible, testable development foundation.

Tasks:

- Check installed .NET, Node, Docker and database tooling.
- Confirm exact supported versions and create technology baseline.
- Create solution and project structure.
- Configure nullable reference types, analyzers, formatting and package management.
- Configure PostgreSQL development container and connection settings.
- Configure EF Core and initial migration.
- Create API health endpoints and OpenAPI output.
- Create Angular application with strict settings and route shell.
- Configure environment files with safe placeholders only.
- Create CI workflow for restore, lint/build and tests.
- Document local development and troubleshooting.
- Write ADRs for modular monolith, auth approach, data boundaries, API style and AI provider abstraction.

**Exit Gate G1 — Reproducible foundation**

Pass only when:

- A clean checkout can be restored and built using documented steps.
- API starts and reports health.
- Angular app starts and displays its shell.
- PostgreSQL is reachable through Docker Compose.
- Initial migration can be applied to a clean database.
- CI passes on the default branch.
- No secrets are committed.

Evidence: build logs, health response, migration evidence, CI run and local setup guide.

## W2 — Identity, customer profile and web shell (8%)

**Objective:** Establish secure identity and the primary application navigation.

Tasks:

- Implement registration/login/logout/refresh or the approved session approach.
- Implement roles and claims.
- Implement customer profile and preferences.
- Implement retailer-tenant association for retailer admin.
- Implement browser route guards and server-side policy enforcement.
- Create customer and admin layouts, navigation, reusable forms, tables, cards, modals, loading/empty/error states.
- Seed safe demo accounts and document how to access them.
- Implement demo-mode banner and data disclosure.
- Implement account/source consent view foundations.
- Add audit events for security-sensitive changes.

**Exit Gate G2 — Secure application shell**

Pass only when:

- Registration/login/logout works through API and UI.
- Unauthenticated users cannot access protected routes or APIs.
- Customer cannot access retailer-admin endpoints.
- Retailer admin cannot access another retailer's tenant data.
- Customer A cannot retrieve Customer B's profile via ID substitution.
- Browser authentication does not persist long-lived credentials in local storage.
- Seed accounts are non-production and disclosed as demo accounts.

Evidence: auth integration tests, negative access tests, browser E2E and security review.

## W3 — Retailer simulator and catalogue (8%)

**Objective:** Demonstrate multiple retailer sources behind an integration abstraction.

Tasks:

- Define retailer connector interface and connector capability model.
- Implement at least three deterministic simulated retailer connectors.
- Add connection lifecycle: available, connected, disconnected, error, refresh required.
- Add connector-run history and failure simulation for test coverage.
- Create retailers, stores, canonical products and retailer listings.
- Create product identifier/mapping and match-confidence model.
- Implement catalogue search, filter, product detail and retailer listing comparison.
- Seed synthetic products and store records.
- Add persistent demo labels and no-affiliation wording.

**Exit Gate G3 — Simulator and catalogue**

Pass only when:

- A user can connect/disconnect each demo connector without third-party credentials.
- Connector operations are logged and safe to retry.
- Product listings can be linked to canonical products with traceable match method.
- Ambiguous matches are not silently merged.
- Catalogue pages show correct retailer/product identity and unit information.
- No UI implies a real retailer account is connected.

Evidence: connector contract tests, catalogue API/UI tests, screenshots and seeded-data catalogue.

## W4 — Purchase history and ingestion (9%)

**Objective:** Import, store and display synthetic purchase data reliably.

Tasks:

- Implement purchase, purchase line, import batch and source mapping.
- Implement deterministic demo import/refresh pipeline.
- Implement idempotency and duplicate detection.
- Preserve unresolved product descriptions.
- Implement purchase history search, filters, date ranges, pagination and details.
- Implement source labels and import status in UI.
- Add safe reset/reseed process restricted to demo environments.
- Add negative tests for malformed, duplicated and partially valid import batches.

**Exit Gate G4 — Reliable purchase ingestion**

Pass only when:

- Repeating the same import does not duplicate purchases.
- A failed batch can be retried safely.
- Valid and invalid rows are reported accurately.
- Purchase totals reconcile with line items under documented rounding rules.
- Customer data remains isolated.
- The history UI displays source and imported date.

Evidence: import integration tests, duplicate test, reconciliation test and browser journey.

## W5 — Purchase intelligence and replenishment (10%)

**Objective:** Convert purchase history into transparent, repeat-purchase insights.

Tasks:

- Implement repeat-purchase frequency analysis.
- Implement median inter-purchase interval calculation.
- Implement prediction sufficiency thresholds and confidence.
- Handle missing, irregular, seasonal and insufficient data.
- Implement customer preferences and dismissal/correction behaviour.
- Implement insight API and customer dashboard components.
- Add calculation version and explanation reason codes.
- Create unit tests using fixed known datasets and edge cases.

**Exit Gate G5 — Explainable purchase insights**

Pass only when:

- Calculations are deterministic and independently tested.
- Sparse data produces `insufficient history` rather than a fabricated prediction.
- Predictions include confidence and explanatory data.
- Customer can dismiss or disable a recommendation.
- AI is not required to calculate frequency or predicted dates.
- Dashboard values match API/test fixtures.

Evidence: algorithm tests, edge-case tests, API tests and screenshots.

## W6 — Promotions and savings engine (10%)

**Objective:** Create relevant simulated offers and calculate honest savings.

Tasks:

- Implement promotion lifecycle and validation.
- Implement retailer/admin promotion CRUD.
- Implement product/store eligibility.
- Implement customer eligibility evaluation.
- Implement offer ranking based on product affinity, preference, unit price and validity.
- Implement reference price selection and currency-aware money handling.
- Implement unit-price normalisation where units are comparable.
- Implement potential vs realised demo savings separation.
- Implement promotion events for simulated analytics.
- Add tests for expired, overlapping, ineligible, stacked, capped and invalid promotions.

**Exit Gate G6 — Correct offer and savings logic**

Pass only when:

- Eligibility is computed server-side and is deterministic.
- Invalid/expired promotions cannot be presented as active eligible offers.
- No negative prices or duplicate discount application occur.
- Savings are omitted if a defensible reference price is unavailable.
- Potential and realised savings are clearly distinguished.
- All displayed offers explain their terms and simulated nature.
- Retailer admins can only manage their own promotions.

Evidence: promotion rule tests, monetary precision tests, tenant tests and end-to-end offer workflow.

## W7 — Availability and store inventory (8%)

**Objective:** Demonstrate store-specific availability without pretending the data is live.

Tasks:

- Implement store inventory observations.
- Implement explicit status derivation and freshness rules.
- Implement retailer-admin inventory update/simulation.
- Implement customer product/store availability view.
- Show observed-at timestamp and simulated source.
- Handle stale/missing data as unknown.
- Add availability filtering and store comparison.
- Add tests for freshness boundaries and invalid quantity values.

**Exit Gate G7 — Honest availability display**

Pass only when:

- Availability is derived from source observations and freshness rules.
- Stale records do not show as current in-stock data.
- Missing observations show unknown.
- Every result indicates store and observed-at time.
- The demo disclosure is visible.
- Retailer tenant controls work.

Evidence: boundary tests, inventory API tests and UI test coverage.

## W8 — AI shopping assistant (9%)

**Objective:** Deliver a grounded assistant that uses approved backend functions.

Tasks:

- Approve AI behaviour, provider abstraction and tool contracts.
- Implement deterministic demo provider.
- Implement optional provider adapter only if the product owner approves provider and budget.
- Implement conversation/message persistence with retention/redaction decisions.
- Implement narrow tools for purchase insights, offers, availability and shopping lists.
- Inject authenticated customer context server-side.
- Add source/timestamp metadata to tool results.
- Add timeout, rate limit, fallback and safe error messages.
- Add prompt-injection and cross-customer data evaluations.
- Add chat UI with loading, errors, citations/source cards and clear demo labels.

**Exit Gate G8 — Grounded assistant**

Pass only when:

- Assistant can answer supported questions using backend tools.
- Unsupported questions receive an honest limitation response.
- Prices, availability and savings are taken from backend tool results.
- Assistant cannot access another customer's data.
- Assistant cannot purchase, redeem or alter retailer inventory/prices.
- Prompt injection in retrieved content does not change system behaviour.
- Deterministic fallback is usable without an external API key.
- Critical AI evaluation cases pass.

Evidence: AI evaluation report, tool integration tests, security tests and conversation E2E.

## W9 — Complete customer and retailer experiences (10%)

**Objective:** Integrate all capabilities into coherent, demonstrable web journeys.

Tasks:

- Complete customer dashboard and navigation.
- Complete retailer connections, catalogue, purchase history, insights, offers, availability, lists and assistant screens.
- Complete retailer admin catalogue, inventory, promotion and analytics pages.
- Complete platform admin demo controls with appropriate access restrictions.
- Ensure responsive states and design consistency.
- Add clear source/freshness/simulation labels wherever data appears.
- Ensure all visible controls perform their advertised action.
- Remove dead links, placeholder buttons and misleading `coming soon` states from MVP routes.
- Add useful empty, loading, success, stale and error states.

**Exit Gate G9 — Integrated web application**

Pass only when:

- The main customer journey can be completed from sign-in to recommendations.
- The retailer journey can create a promotion and observe its simulated effect.
- Navigation and links work.
- No critical screen uses hard-coded data where API-backed data is expected.
- No critical control is inert.
- Mobile-width browser layout is usable.
- Demo mode remains unmistakable.

Evidence: complete E2E runs, browser screenshots/video and control-interaction sweep.

## W10 — QA, security, accessibility and performance (9%)

**Objective:** Prove the application is dependable enough for a public demonstration.

Tasks:

- Run backend unit, integration, architecture and API contract tests.
- Run frontend unit tests and Playwright E2E.
- Run database migration tests from a clean database.
- Run cross-customer and cross-retailer authorisation matrix.
- Run OWASP-oriented security review and dependency scanning.
- Run AI safety evaluations.
- Run accessibility checks and manual keyboard/screen-reader spot checks.
- Run responsive viewport checks.
- Run performance tests against seeded demo data.
- Test error paths, provider outage, database outage and malformed requests.
- Resolve all critical/high defects; document accepted medium/low issues.
- Verify logs, redaction and health endpoints.
- Create release-candidate test report.

**Exit Gate G10 — Release candidate quality**

Pass only when:

- All required automated tests pass.
- No open Critical or High severity defects remain.
- All role/resource access matrix tests pass.
- No known secrets or sensitive test data are exposed.
- Critical user journeys pass in supported browsers.
- Accessibility issues blocking primary use are fixed.
- Performance results meet or have approved documented exceptions to targets.
- Test evidence is reproducible and current.

Evidence: consolidated test report, security review, accessibility report, defect register and performance results.

## W11 — Deployment, demo and handover (7%)

**Objective:** Produce a repeatable hosted demo and a professional technical handover.

Tasks:

- Select deployment host and database through an ADR.
- Configure environment-specific secrets outside source control.
- Configure HTTPS, CORS, authentication cookies/tokens and allowed origins.
- Configure deployment pipeline and rollback procedure.
- Deploy a staging/preview environment first.
- Apply migrations safely and seed non-sensitive demo data.
- Verify health, logs, database persistence and demo reset controls.
- Conduct a final smoke test from a clean browser session.
- Prepare customer demo script and retailer admin demo script.
- Prepare architecture diagram, API documentation and setup guide.
- Prepare employer-focused technical walkthrough and investor-focused product narrative.
- Record exact limitations: simulated retailer connectors, synthetic data, no real-time stock, no real discounts, no retailer partnerships unless later authorised.

**Exit Gate G11 — Web demo accepted**

Pass only when:

- Hosted demo is reachable by intended viewers.
- No production secret is in the repository or browser bundle.
- Main demo workflows pass against deployed services.
- Demo data is clearly labelled and resettable.
- Monitoring/health and basic incident instructions exist.
- Product owner has approved public sharing.
- README and technical documentation allow another developer to run the project.
- Presentation materials do not imply real commercial integrations or traction.

Evidence: deployed URL (when authorised), smoke-test report, runbook, demo video/screenshots and owner acceptance.

---

# 13. Mobile application phases and gates

Mobile work starts only after G11 or after the product owner explicitly approves a parallel mobile proof-of-concept. The default is sequential: stabilise the web API first.

## 13.1 Mobile weighting

Mobile is tracked independently at 100%:

| Phase | Weight |
|---|---:|
| M0 — Mobile discovery and API readiness | 5% |
| M1 — MAUI foundation and authentication | 15% |
| M2 — Customer dashboard and retailer connections | 15% |
| M3 — Purchase history and insights | 15% |
| M4 — Offers, availability and shopping lists | 15% |
| M5 — AI assistant | 10% |
| M6 — Secure caching, sync and resilience | 10% |
| M7 — Mobile QA and release | 15% |
| **Total** | **100%** |

## M0 — API/mobile readiness

- Review OpenAPI stability and versioning.
- Re-check .NET MAUI support and compatible workloads.
- Decide target platforms. Default Android and Windows; iOS requires an available Mac build host and current Apple toolchain.
- Define mobile navigation, token lifecycle, secure storage and cache policy.
- Create ADR and mobile architecture document.

Gate M0: API contracts are stable, mobile targets are feasible and security design is approved.

## M1 — MAUI foundation and authentication

- Create MAUI 11 app and solution configuration.
- Establish MVVM or another documented presentation pattern.
- Add typed API client.
- Add authentication and refresh flow.
- Store refresh credentials in platform secure storage.
- Implement logout/token expiry and error states.

Gate M1: supported target builds, login works, credentials are not stored in plain preferences and unauthorised API calls are handled safely.

## M2 — Dashboard and connections

- Implement customer dashboard.
- Implement simulated retailer connection list and connect/disconnect flows.
- Preserve visible simulation labels.

Gate M2: mobile data matches API and web output for the same demo account.

## M3 — Purchases and insights

- Implement purchase history, filters, product details and repeat-purchase insights.
- Reuse server calculations; do not reimplement prediction logic in MAUI.

Gate M3: core purchase and insight journeys match web results and have loading/error/empty states.

## M4 — Offers, availability and lists

- Implement offer eligibility and explanation.
- Implement store availability with freshness and simulated labels.
- Implement shopping lists.

Gate M4: values match API and stale availability is clearly shown.

## M5 — AI assistant

- Implement assistant UI using existing API conversation endpoints.
- Maintain server-side customer scope and tool restrictions.
- Provide network failure and fallback behaviour.

Gate M5: mobile assistant cannot bypass API permissions and critical AI tests remain green.

## M6 — Secure caching and sync

- Cache only necessary read-only data.
- Encrypt/protect sensitive cached state as appropriate to platform capabilities.
- Define expiry and stale-data behaviour.
- Make sync idempotent and safe after network interruption.
- Do not cache credentials in ordinary storage.

Gate M6: offline behaviour is explicit, stale information is labelled, sync is repeatable and no unsafe write queue exists.

## M7 — Mobile QA and release

- Run unit, UI and device tests on supported target devices/OS versions.
- Test token expiry, network loss, app restart and logout.
- Test accessibility and responsive layout.
- Produce installable demo build and release notes.

Gate M7: all required journeys pass on named target platforms and a reproducible build/release guide exists.

---

# 14. Completion measurement and progress rules

## 14.1 Separate completion measures

Always report these separately:

1. **Web completion:** Weighted W0–W11 phase completion, 0–100%.
2. **Mobile completion:** Weighted M0–M7 completion, `N/A` until mobile begins, then 0–100%.
3. **Programme completion:** 70% web score + 30% mobile score once mobile work has started. Before mobile starts, report `Web track complete: X%; mobile track: Not started; programme completion: provisional X% of web track` rather than suggesting the whole programme is finished.
4. **Demo readiness:** A gate-based status, not a code percentage.
5. **Retailer integration readiness:** Simulated only / authorised sandbox / production integration separately.
6. **Commercial validation:** Not started / research / validated / pilot. Never derive this from engineering completion.

When the mobile track starts, calculate:

`Programme completion = (Web completion × 0.70) + (Mobile completion × 0.30)`

The product owner may approve another weighting through a change request before calculation is used in reporting.

## 14.2 Phase scoring

For each phase:

- Break work into requirement-linked deliverables.
- Assign weights before implementation.
- A deliverable receives credit only after implementation, required tests and review evidence exist.
- A gate cannot pass if any mandatory acceptance criterion is unmet.
- Optional items do not block a phase unless explicitly promoted to Must.
- A blocked phase remains blocked even if many tasks are complete.

Suggested task-level score:

- Not started: 0%.
- In progress: 25% only if a real implementation exists and is described; otherwise 0%.
- Implemented but not tested: 50% maximum.
- Tests pass but review incomplete: 75% maximum.
- Accepted with evidence: 100%.

The lead agent must avoid inflated percentages. It may report a lower score if a dependency or gate failure makes the apparent progress misleading.

## 14.3 Gate rules

A gate has exactly one of:

- `NOT_REACHED`
- `IN_PROGRESS`
- `BLOCKED`
- `PASSED`
- `ACCEPTED`

`PASSED` requires technical evidence. `ACCEPTED` requires product-owner/reviewer acceptance. A later phase may be developed after a `PASSED` gate if the owner has not yet accepted it, but public release requires acceptance for all release-critical gates.

## 14.4 Definition of Web Software Complete

The web software is 100% complete only when:

- W0–W11 have passed and release-critical gates have been accepted.
- All Must requirements are implemented and mapped to tests.
- Main customer and retailer workflows work end-to-end.
- No Critical/High defects are open.
- Security, access-control and AI safety gates pass.
- Deployment and repeatable demo runbooks exist.
- All claims and data labels are truthful.

## 14.5 Definition of Programme Complete

The entire programme is complete only when:

- Web software completion is 100%.
- Mobile completion is 100% for the approved target platforms.
- Cross-client API behaviour is verified.
- Required release, security, accessibility and handover gates pass.

Commercial partnerships and live retailer integrations are not silently included in software completion. They are separate commercial milestones and must be reported independently.

---

# 15. Testing strategy and release quality gates

## 15.1 Test pyramid

### Domain unit tests

Test calculations and invariants without database or HTTP dependencies:

- Repeat purchase frequency and intervals.
- Prediction sufficiency/confidence.
- Offer eligibility.
- Discount arithmetic and rounding.
- Unit-price comparison.
- Savings classification.
- Inventory freshness and status.
- Product matching thresholds.

### Application tests

Test use-case orchestration, permissions, validators, idempotency and error mapping.

### Infrastructure integration tests

Use a real PostgreSQL test instance (prefer Testcontainers when environment permits) to test:

- EF mappings and constraints.
- Migrations from empty database.
- Transactions and concurrency.
- Import idempotency.
- Query filtering and tenant/customer scoping.

Do not rely solely on EF Core InMemory for relational/database correctness.

### API integration tests

Test authentication, role policies, resource ownership, status codes, validation, pagination, rate limits and problem details.

### Frontend unit/component tests

Test state, forms, service error states, formatting, accessibility basics and guard behaviour.

### End-to-end tests

At minimum:

1. Demo customer signs in and sees demo disclosure.
2. Customer connects a simulated retailer.
3. Purchase history import/refresh is idempotent.
4. Customer views frequent purchases and predictions.
5. Customer sees an eligible personalised offer and correct savings language.
6. Customer views availability and observation timestamp.
7. Customer asks assistant for a shopping recommendation.
8. Customer cannot access another customer's data.
9. Retailer admin creates a promotion.
10. Retailer admin cannot access another retailer's records.
11. Platform admin resets demo data only in the approved demo environment.
12. Main pages remain usable at desktop and mobile viewport widths.

## 15.2 Required negative and adversarial tests

- Customer A requests Customer B's purchase ID.
- Customer A changes customer ID in query/body/path.
- Retailer A admin requests Retailer B's promotion/store/product.
- Customer invokes an admin endpoint directly.
- Stale inventory is shown as current.
- Expired promotion is treated as active.
- Duplicate import is retried.
- Discount rules would create a negative price.
- Product match has ambiguous GTIN/pack size.
- AI is instructed to ignore its rules by a product description.
- AI attempts to call an unregistered tool.
- AI provider returns malformed data or times out.
- User logs out while refresh credentials exist.
- CORS request originates from an unapproved origin.
- Malformed or oversized request reaches an endpoint.
- Database is unavailable during a read/write.

## 15.3 Defect severity

- **Critical:** Data breach, privilege escalation, destructive data loss, secret exposure, unauthorised transaction or application unusable.
- **High:** Main user journey broken, incorrect money/offer logic, cross-tenant access, major security weakness or materially misleading data.
- **Medium:** Important but recoverable feature/UX defect, non-critical calculation edge case or significant accessibility issue.
- **Low:** Cosmetic issue or minor non-blocking usability defect.

No Critical or High defect may remain open at the web or mobile release gate.

## 15.4 Release checklist

- Clean build from checkout.
- All required tests pass.
- Migrations verified.
- Secrets scan clean.
- Dependency scan reviewed.
- Role/access matrix green.
- Demo disclosures visible.
- AI tool permissions/evaluations green.
- No dead buttons or broken links in required routes.
- Error/empty/loading/stale states verified.
- Accessibility and viewport smoke tests complete.
- Backups/restore or demo reset process documented.
- Release notes and known issues documented.
- Owner approval recorded.

---

# 16. UI/UX direction

## 16.1 Visual direction

Create a polished, modern consumer-retail experience. It should feel trustworthy and calm rather than like a casino, coupon feed or aggressively gamified shopping app.

Design characteristics:

- Clear hierarchy, spacious layouts and readable typography.
- Neutral surfaces with one restrained brand accent and semantic status colours.
- Product images used consistently and legally.
- Clear retailer labels, dates and source metadata.
- Transparent price/offer cards.
- Useful charts rather than decorative analytics.
- Clear distinction between customer and retailer-admin navigation.
- Consistent icons and interaction patterns.
- Avoid excessive badges, gradients and animation.

## 16.2 Core screens

### Customer

- Sign in / register / demo entry.
- Customer dashboard.
- Retailer connections.
- Purchase history list and detail.
- Product catalogue and product detail.
- Shopping insights / repeat purchases.
- Replenishment forecast.
- Personalised offers.
- Price comparison.
- Product availability / store selection.
- Shopping lists.
- AI assistant.
- Profile, preferences, consent and data controls.

### Retailer admin

- Admin dashboard.
- Product catalogue.
- Product listing mappings.
- Store inventory.
- Promotions list and editor.
- Promotion preview/eligibility.
- Aggregate campaign analytics.
- Connector/data status.

### Platform admin

- Demo tenant management.
- Connector simulator controls.
- Seed/reset tools.
- Service health and audit view.

## 16.3 Required UI states

Every data-driven feature must include:

- Initial/loading state.
- Empty state.
- Success state.
- Validation/error state.
- Unavailable/stale state where relevant.
- Permission denied state.
- Demo/source disclosure.

Do not use fake metrics in a live-looking dashboard without clearly labelling the entire environment as synthetic demonstration data.

---

# 17. CI/CD, local environment and deployment

## 17.1 Local development

Docker Compose should provide a repeatable developer environment. Keep services minimal:

- PostgreSQL.
- ASP.NET Core API.
- Angular development server (or local host process documented).
- Optional telemetry/diagnostic services only when justified.

Provide scripts or documented commands for:

- Restore backend dependencies.
- Install frontend dependencies using lockfile.
- Start/stop database.
- Apply migrations.
- Seed demo data.
- Reset demo data safely.
- Start API and web app.
- Run backend/frontend tests.
- Run Playwright E2E.
- Generate/update OpenAPI client.

## 17.2 CI pipeline

On pull request:

1. Checkout and toolchain setup.
2. Restore .NET dependencies.
3. Build with warnings reviewed; do not hide warnings globally.
4. Run backend unit tests.
5. Run integration tests where the CI environment supports PostgreSQL containers.
6. Install frontend dependencies with `npm ci`.
7. Run frontend lint/type checks and unit tests.
8. Build Angular production bundle.
9. Run API/contract checks.
10. Run security/dependency/secrets scanning.
11. Publish test reports and artefacts.

On approved release branch/tag:

- Package immutable application artefacts/images.
- Deploy to staging only through authorised workflow.
- Run smoke tests.
- Require explicit approval before public production/demo deployment if the owner has not already authorised it.

## 17.3 Deployment architecture

Keep infrastructure portable at first. The lead agent must compare a small number of suitable hosting options and record a decision based on:

- Cost and free-tier limits.
- Supported .NET runtime/container model.
- PostgreSQL availability and backup options.
- Secret management.
- Logs/monitoring.
- Region/data residency requirements.
- Ease of rollback.

Do not select cloud services or incur costs without owner approval. Never use a local development database as the public demo database.

## 17.4 Environment separation

At minimum:

- `Development`: local developer settings and disposable data.
- `Test`: automated isolated data and fake provider.
- `Demo/Staging`: hosted synthetic data and safe reset controls.
- `Production`: not part of this initial scope unless separately approved.

Do not reuse secrets across environments. Demo reset must not be accessible from a production environment.

---

# 18. Demo data and demonstration scripts

## 18.1 Demo persona design

Create fictional personas with deliberately different patterns:

- Persona A: regular weekly groceries and repeated household products.
- Persona B: irregular purchasing, limited history and several products for which prediction should be withheld.
- Optional Persona C: customer who prefers one brand but has a price-conscious alternative preference.

The data should demonstrate that the platform can recommend `no recommendation` when there is insufficient evidence. Do not construct a dataset where every product magically has a discount or prediction.

## 18.2 Demo scenario 1: customer value

1. Sign in as a demo customer.
2. Review dashboard and retailer connection disclosures.
3. Open purchase history.
4. Show repeated purchases and confidence.
5. Open a product and compare simulated offers.
6. Explain why the recommendation is shown.
7. Show store availability and last-updated time.
8. Ask the assistant to plan a small shopping list around the customer's regular items.
9. Show a product with insufficient history and explain why no replenishment forecast is shown.

## 18.3 Demo scenario 2: retailer value

1. Sign in as a demo retailer administrator.
2. Open retailer-specific dashboard.
3. Update a simulated inventory observation.
4. Create a promotion for a selected product.
5. Preview eligibility.
6. Activate the simulated promotion.
7. Switch to the demo customer and verify it appears if the rules match.
8. Return to retailer admin and view aggregate demo activity.

## 18.4 Demo scenario 3: engineering credibility

Show:

- Architecture diagram and module boundaries.
- OpenAPI documentation.
- PostgreSQL schema/migration approach.
- Unit/integration/E2E test suite.
- CI workflow.
- Authentication and resource-level authorisation.
- AI tool calling and deterministic fallback.
- Retailer adapter abstraction.
- Test proving duplicate imports are idempotent.
- Test proving cross-customer access is denied.

## 18.5 Required demo disclaimer

Use a concise disclosure in the app and demo deck:

> This is an independent product demonstration. Retailer connections, purchase histories, prices, promotions, stock observations and analytics shown here are simulated using synthetic data. No live retailer accounts or production retailer systems are connected. No affiliation or endorsement by named retailers is implied.

---

# 19. Risks, assumptions and mitigations

| ID | Risk / assumption | Impact | Mitigation / response |
|---|---|---|---|
| R01 | Retailers may not provide public APIs or access to loyalty/purchase data. | Critical to commercial integration. | Simulator-first architecture; validate authorised integration route before claiming feasibility. |
| R02 | Retailer inventory feeds may be delayed or unavailable. | Incorrect availability claims. | Timestamped source data; stale-to-unknown rule; never promise live stock without SLA. |
| R03 | Product matching across retailers may be inaccurate. | Incorrect comparisons and recommendations. | GTIN-first matching, confidence thresholds, manual review and unresolved state. |
| R04 | Discount terms may be complex or non-stackable. | Incorrect savings. | Typed eligibility rules, deterministic evaluation, detailed tests and clear terms. |
| R05 | Customer shopping history is sensitive behavioural data. | Privacy and reputational risk. | Data minimisation, transparency, access controls, deletion/retention and legal review before launch. |
| R06 | AI may hallucinate prices or stock. | Loss of trust. | Server tools are source of truth; AI cannot invent commerce values; eval tests and deterministic fallback. |
| R07 | AI provider may create ongoing cost. | Budget risk. | Provider abstraction, deterministic demo mode, token limits, rate limits and owner approval. |
| R08 | Scope expands before first demo. | Schedule and quality risk. | Keep Must/Should/Could/Later and change-control gates; complete web vertical slices. |
| R09 | Multiple agents change shared files/contracts. | Integration failures. | Lead-owned interface contracts, file ownership, worktrees and review gates. |
| R10 | Demo is mistaken for a real retailer partnership. | Legal and reputational risk. | Persistent disclosures, no unauthorised logos, no partnership claims. |
| R11 | Mobile starts before API stability. | Rework and duplicated logic. | Mobile starts after G11; use OpenAPI contract and same business APIs. |
| R12 | Support lifecycle changes during long build. | Unsupported dependencies. | Re-check official policy at setup and each release; pin dependencies and schedule upgrades. |

## 19.1 Assumptions to validate

- Initial demonstration market is the UK because the first retailer examples are UK retailers and prices are illustrated in GBP.
- The product owner wants a credible portfolio/investor demonstration before any real retailer partnership.
- No external retailer credentials or contracts are currently assumed.
- One developer/lead agent may coordinate specialist sub-agents.
- Web release precedes mobile release.
- AI provider choice and budget are not predetermined.

If any assumption proves false, record it and revise the scope through change control.

---

# 20. Definition of Done by work type

## 20.1 Backend feature DoD

- Requirement ID and use case are referenced.
- Domain and application logic are implemented in the correct layer.
- Input validation and resource authorisation exist.
- Data persistence and migration are correct where needed.
- API contract and OpenAPI are updated.
- Unit and integration tests cover normal and adverse cases.
- Logs do not expose sensitive content.
- Error states are controlled.
- Documentation and traceability are updated.
- Lead agent reviews code and evidence.

## 20.2 Frontend feature DoD

- Feature is route-accessible and integrated with the API.
- No important business rule is implemented only in UI.
- Loading, empty, error, success and permission states exist.
- Forms validate and errors are accessible.
- Keyboard and responsive behaviour are checked.
- No inert controls or misleading fake data.
- Unit/E2E coverage is added.
- Source, timestamp and demo labels appear where needed.
- Screenshots or test evidence are recorded.

## 20.3 AI feature DoD

- Use case and allowed tools are specified.
- Customer context is server-injected.
- Tool calls are validated and permission-checked.
- Numeric/product/stock facts are grounded in backend data.
- Fallback works without provider availability.
- Prompt injection and data isolation tests pass.
- Privacy and cost controls are documented.
- AI behaviour is versioned and evaluated.

## 20.4 Integration feature DoD

- Integration contract is documented.
- Authentication method is authorised and secret-safe.
- Timeouts, retries, idempotency and failure states are addressed.
- Source/observed timestamps are retained.
- Connector can be disabled without breaking unrelated features.
- Contract tests and simulator tests pass.
- UI honestly displays connection status and limitations.

## 20.5 Documentation DoD

- Matches implemented behaviour.
- Contains commands that were actually verified.
- Identifies assumptions and limitations.
- Links to relevant code/tests/ADRs.
- Does not contain secrets, credentials or fabricated claims.

---

# 21. First execution plan for the AI agent

The first assignment is **not** to build all features immediately. It is to establish control and reach G0/G1 safely.

## Session 1: repository reconnaissance

1. Print current directory and list root files.
2. Run `git status --short --branch` and inspect recent commits if a Git repository exists.
3. Detect existing solution/projects and avoid replacing them.
4. Record installed versions of `dotnet`, `node`, `npm`, `docker` and available database tools.
5. Check Docker engine availability rather than assuming it works because the CLI exists.
6. Identify existing tests and run the current baseline if safe.
7. Create `docs/project/BASELINE_AUDIT.md` with evidence and blockers.

## Session 2: requirements and controls

1. Create/reconcile the documents in Section 5.
2. Turn this document into a project task board.
3. Create initial risk register.
4. Create requirement IDs (for example, `REQ-CUS-001`, `REQ-RET-001`, `REQ-OFF-001`, `REQ-AI-001`, `REQ-SEC-001`).
5. Create initial ADR index and record architecture decisions.
6. Mark G0 only after evidence and owner review requirements are satisfied.

## Session 3: foundation implementation

Only after G0:

1. Establish supported SDK/toolchain versions.
2. Create or reconcile solution and monorepo structure.
3. Build minimal API, Angular shell and PostgreSQL connection.
4. Create health endpoints and initial migration.
5. Configure CI and local development instructions.
6. Run a clean build and tests.
7. Update progress register and request review of G1 evidence.

## 21.1 Required initial response from the agent

After reconnaissance, the agent must report:

- Existing repository state and uncommitted work.
- Current solution and framework versions, if present.
- Tooling availability and failures.
- Existing features that can be retained.
- Important architecture or scope conflicts.
- Files it proposes to create/change next.
- Initial G0/G1 status.
- No unsupported claims of completion.

---

# 22. Final instruction to all agents

This project succeeds when a reviewer can use the application, understand its value, inspect its engineering design and verify its claims. A collection of attractive screens is not sufficient. A technically elaborate backend without a coherent product journey is also not sufficient.

Prioritise, in order:

1. Truthful product behaviour and clear scope.
2. Correct data ownership, pricing, eligibility and availability logic.
3. Secure, testable API and database design.
4. Complete and accessible web journeys.
5. Grounded AI assistance.
6. Reproducible deployment and professional demonstration.
7. Mobile parity after the web product is stable.

When a conflict arises between speed and correctness in identity, privacy, price calculations, offer eligibility, stock freshness or retailer-connection claims, choose correctness and record the schedule impact.

The lead agent is responsible for maintaining an honest account of project progress. Never report 100% while a mandatory gate is blocked, untested or awaiting acceptance.

---

# Appendix A — Official technology references

The agent must verify these sources again when setting up the repository and before mobile implementation because support policies and compatible patch versions can change.

- .NET official support policy: https://dotnet.microsoft.com/en-us/platform/support/policy
- .NET and .NET Core releases/support: https://learn.microsoft.com/en-us/dotnet/core/releases-and-support
- .NET MAUI official support policy: https://dotnet.microsoft.com/en-us/platform/support/policy/maui
- Angular release and support schedule: https://angular.dev/reference/releases
- Angular/Node.js/TypeScript compatibility: https://angular.dev/reference/versions
- PostgreSQL versioning and supported releases: https://www.postgresql.org/support/versioning/

**Baseline checked:** 13 December 2026.  
**Recorded support position:** .NET 11 is supported as an STS release through November 2028; .NET MAUI 11 is supported through May 2028; Angular 22 is in its active support window at the baseline date. The exact SDK/package patches must be captured by the agent in `TECHNOLOGY_BASELINE.md` during setup.

# Appendix B — Suggested requirement ID families

| Prefix | Requirement family |
|---|---|
| `REQ-PRD` | Product and business requirements |
| `REQ-CUS` | Customer experience |
| `REQ-RET` | Retailer administration |
| `REQ-PLT` | Platform administration |
| `REQ-IDN` | Identity and authorisation |
| `REQ-DAT` | Data model and ingestion |
| `REQ-CAT` | Product catalogue and matching |
| `REQ-INS` | Purchase insights and predictions |
| `REQ-OFF` | Promotions, offers and savings |
| `REQ-AVL` | Store availability |
| `REQ-AI` | AI assistant |
| `REQ-SEC` | Security and privacy |
| `REQ-API` | API and integration contracts |
| `REQ-UX` | UX and accessibility |
| `REQ-OPS` | CI/CD, operations and deployment |
| `REQ-MOB` | Mobile application |

# Appendix C — Suggested initial ADRs

- ADR-001: Modern .NET / ASP.NET Core rather than legacy .NET Framework.
- ADR-002: Modular monolith for first release.
- ADR-003: Angular web frontend and Tailwind design system.
- ADR-004: PostgreSQL and EF Core persistence.
- ADR-005: Authentication/session strategy for browser and mobile clients.
- ADR-006: Simulated retailer connector abstraction and live-integration boundary.
- ADR-007: Canonical product identity and retailer SKU mapping.
- ADR-008: Deterministic repeat-purchase and replenishment algorithm.
- ADR-009: Promotion eligibility and savings calculation model.
- ADR-010: Inventory freshness and availability semantics.
- ADR-011: AI provider abstraction and tool execution security.
- ADR-012: Demo deployment target and environment separation.
- ADR-013: Mobile API client and secure token storage.

---

**End of master specification.**
