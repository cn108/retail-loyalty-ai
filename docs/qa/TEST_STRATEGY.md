# Test strategy

## Layers

| Layer | Project | Scope | Runs when |
|---|---|---|---|
| Domain unit | `tests/server/RetailLoyalty.Domain.Tests` | Intervals, prediction sufficiency, eligibility, discount arithmetic, unit price, savings class, freshness, match thresholds | Every change |
| Application | `tests/server/RetailLoyalty.Application.Tests` | Use-case orchestration, permissions, validators, idempotency, error mapping | Every change |
| Infrastructure | `tests/server/RetailLoyalty.Infrastructure.Tests` | EF mappings, constraints, transactions, provider registration | Every change |
| API integration | `tests/server/RetailLoyalty.Api.IntegrationTests` | Auth, roles, resource ownership, status codes, validation, pagination, rate limits, problem details | Every change |
| Architecture | `tests/server/RetailLoyalty.Architecture.Tests` | Layer boundaries | Every change |
| Frontend unit | `src/web/retail-loyalty-web` (`ng test`, Vitest) | Components, services, guards, formatting | Every change |
| End-to-end | Playwright (planned) | The 12 journeys in the spec, section 15.1 | Before a release gate |

Rules:
- Do not rely on the EF in-memory provider for relational correctness. Use a real
  PostgreSQL instance for mapping, constraint and concurrency tests.
- A fixed dataset and a stated calculation version accompany every algorithm test.
- Negative tests are mandatory for every new feature family: another customer's
  id, another retailer's tenant, an admin route from a customer, stale stock,
  expired offer, duplicate import, negative price.

## Current coverage

6 tests: 3 architecture, 3 API integration. No business logic exists yet, so no
domain tests exist yet. This is recorded honestly in `TEST_EVIDENCE.md`.

## Quality gates

| Gate | Requirement |
|---|---|
| Any slice | Build with 0 warnings; all tests green; no secret in the diff |
| G9 | Main journeys pass at desktop and 360px width |
| G10 | No open Critical or High defect; access matrix green; AI evaluation green; accessibility blocking issues fixed |
| G11 | Deployed demo smoke test from a clean session |

## Not in scope yet

Performance testing (k6 or similar), visual regression, load tests, mobile device
tests. These arrive at W10 and M7.
