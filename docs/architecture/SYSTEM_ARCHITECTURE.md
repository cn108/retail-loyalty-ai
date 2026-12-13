# System architecture

**Style:** modular monolith (ADR-002). One deployable API, one web client, one
PostgreSQL database. No microservices, no message broker, no Kubernetes.

## Components

```mermaid
flowchart TD
    WEB[Angular 22 web client] -->|/api/v1, cookies| API[RetailLoyalty.Api]
    API --> APP[RetailLoyalty.Application]
    APP --> DOM[RetailLoyalty.Domain]
    API --> INF[RetailLoyalty.Infrastructure]
    INF --> PG[(PostgreSQL 18)]
    INF --> SIM[Simulated retailer connectors]
    APP --> REC[Deterministic insight and offer engines]
    APP --> AI[IShoppingAssistantProvider]
    AI --> DET[Deterministic demo provider]
```

## Layers

| Layer | Responsibility | Not allowed |
|---|---|---|
| Domain | Entities, value objects, invariants, deterministic calculations | EF Core, HTTP, vendor SDKs |
| Application | Use cases, validation, permissions, ports, orchestration | EF Core, ASP.NET Core |
| Infrastructure | EF Core persistence, connectors, AI adapters, services | `RetailLoyalty.Api` |
| Api | HTTP endpoints, auth, mapping, middleware, composition root | Business rules |

The boundaries are enforced by `RetailLoyalty.Architecture.Tests`.

## Current state (slice 1)

```text
Browser ──► ng dev server :4200 ──proxy──► API :5099 ──► PostgreSQL :5433
                                             │
                                             └─ /health/live, /health/ready, /openapi/v1.json
```

Implemented: composition root, DbContext with no entities, health endpoints,
OpenAPI, ProblemDetails, correlation id, security headers, CORS, Angular shell
with design tokens and the demo disclosure.

## Module map for later slices

`Customers`, `Retailers`, `Catalogue`, `Purchases`, `Insights`, `Promotions`,
`Availability`, `ShoppingLists`, `Assistant`, `Audit`. Each module owns its
endpoints, use cases, DTOs and tests; no shared "Helpers" dumping ground.

## Cross-cutting rules

- Authentication resolves customer and retailer scope from claims, never from the
  request body or path.
- Money is `decimal` with an ISO 4217 code. Timestamps are `DateTimeOffset` UTC.
- Deterministic engines compute prices, eligibility, savings, stock status and
  predictions. AI only explains results of these tools.
- Every list endpoint is paginated with a maximum page size.
- Logs carry identifiers and correlation ids, not purchase content or secrets.

## Deployment (planned, not done)

Environment separation: Development (local Docker), Test (CI, isolated data),
Demo/Staging (hosted synthetic data with reset controls), Production (out of
scope). Host selection is an ADR before W11.
