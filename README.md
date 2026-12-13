# Retail Loyalty Intelligence Platform

An independent, AI-assisted demonstration platform that helps a customer see
purchase patterns, relevant offers and product availability across several
retailers from one interface.

**Status: foundation only.** This repository currently contains the repository
structure, the API health endpoints, the PostgreSQL container and the Angular
web shell. Sign-in, retailer connections, purchase history, insights, offers,
availability and the assistant are not built yet.

> This is an independent product demonstration. Retailer connections, purchase
> histories, prices, promotions, stock observations and analytics are simulated
> using synthetic data. No live retailer account or production retailer system is
> connected, and no affiliation or endorsement by a named retailer is implied.

## Stack

- API: ASP.NET Core on .NET 11, EF Core 11, Npgsql, PostgreSQL 18 (Docker)
- Web: Angular 22 (standalone, strict TypeScript), Tailwind CSS 4
- Tests: xUnit (domain, application, infrastructure, API integration, architecture)

Exact versions: `docs/architecture/TECHNOLOGY_BASELINE.md`.

## Run it locally

```bash
docker compose up -d                          # PostgreSQL 18 on 127.0.0.1:5433
dotnet run --project src/server/RetailLoyalty.Api      # http://127.0.0.1:5099
PORT=4200 npm start --prefix src/web/retail-loyalty-web # http://127.0.0.1:4200
```

Health: `http://127.0.0.1:5099/health/live` and `/health/ready`.
OpenAPI: `http://127.0.0.1:5099/openapi/v1.json`.

Full instructions, ports and troubleshooting: `docs/runbooks/LOCAL_DEVELOPMENT.md`.

## Project documents

- `docs/project/MASTER_SPEC.md` — the product charter and delivery playbook
- `docs/project/PROGRESS.md` — honest status and current gate
- `docs/project/PHASE_REGISTER.md` — phase and gate states
- `docs/project/AGENT_TASK_BOARD.md` — tasks, owners and acceptance criteria
- `docs/project/DEMO_DATA_CATALOGUE.md` — the synthetic dataset
- `docs/architecture/` — baseline, architecture, data model, security, API, AI and ADRs
- `AGENTS.md` — rules for coding agents
