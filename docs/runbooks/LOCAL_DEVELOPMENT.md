# Local development runbook

Commands below were run on Windows 11 with Git Bash on 13 December 2026.

## Prerequisites

| Tool | Version | Check |
|---|---|---|
| .NET SDK | 11.0.101 | `dotnet --list-sdks` |
| Node.js | 24.19.0 | `node -v` |
| npm | 11.17.0 | `npm -v` |
| Docker Desktop | engine 29.10.1 | `docker info` |
| dotnet-ef | 11.0.1 (local tool) | `dotnet ef --version` |

If the SDK is missing on Windows: `winget install --id Microsoft.DotNet.SDK.11`.
The local tool is restored with `dotnet tool restore`.

## First run

```bash
# 1. Database (host port 5433, because 5432 is already used on this machine)
docker compose up -d
docker compose ps                 # wait for "(healthy)"

# 2. Local settings (optional; the defaults already point at the compose database)
cp .env.example .env

# 3. Schema
dotnet tool restore
dotnet ef database update --project src/server/RetailLoyalty.Infrastructure \
  --startup-project src/server/RetailLoyalty.Api

# 4. API on http://127.0.0.1:5099
dotnet run --project src/server/RetailLoyalty.Api

# 5. Web on http://127.0.0.1:4200 (second terminal)
PORT=4200 npm start --prefix src/web/retail-loyalty-web
```

`dotnet run` uses `Properties/launchSettings.json`, which sets
`ASPNETCORE_ENVIRONMENT=Development`. Without the Development environment the API
stops at startup because no connection string is configured. That is intentional
(D-004).

## Demo accounts (Development only)

Seeding runs at startup when `Demo:SeedOnStartup` is true and the environment is
Development or Demo. Password for every account: `Demo!Passw0rd`.

| Email | Role | Tenant |
|---|---|---|
| customer.a@demo.local | Customer | — |
| customer.b@demo.local | Customer | — |
| admin.northgate@demo.local | RetailerAdmin | Northgate Market |
| admin.larkspur@demo.local | RetailerAdmin | Larkspur Local |
| platform.admin@demo.local | PlatformAdmin | — |

Integration tests use a separate database, `retail_loyalty_tests`. The test run
drops, migrates and seeds it. It needs the same container up; without it the tests
fail with a connection error. The test factory refuses to reset any database whose
name is not `retail_loyalty_tests`, so a wrong connection string cannot wipe the
development data.

## Checks

```bash
curl -i http://127.0.0.1:5099/health/live      # 200
curl -i http://127.0.0.1:5099/health/ready     # 200, body "Healthy"
curl    http://127.0.0.1:5099/openapi/v1.json  # OpenAPI 3.2 document
curl -o /dev/null -w '%{http_code}' http://127.0.0.1:4200/   # 200
```

## Build and test

```bash
dotnet build RetailLoyalty.sln
dotnet test RetailLoyalty.sln
npm run build --prefix src/web/retail-loyalty-web
npm test --prefix src/web/retail-loyalty-web
```

## Browser tests (Playwright)

```bash
npx playwright install chromium        # once per machine
npm run test:e2e --prefix src/web/retail-loyalty-web
```

The config starts the API and the web dev server if they are not running, and reuses
them if they are. It needs the database container up. The registration test creates
one `customer.e2e.<timestamp>@demo.local` account in the development database on each
run. The suite uses a single Chromium worker so that auth requests stay below the
30-per-minute rate limit.

## Stop

```bash
docker compose down          # keep the database volume
docker compose down -v       # delete the demo database (destructive, demo only)
```

## Troubleshooting

| Symptom | Cause | Fix |
|---|---|---|
| `Connection string 'Default' is not configured` | API started without the Development environment | `dotnet run --project src/server/RetailLoyalty.Api` (no `--no-launch-profile`) |
| `bind: An attempt was made to access a socket in a way forbidden by its access permissions` on 5432 | Another PostgreSQL server already uses 5432 | Use host port 5433 (`docker compose ps` shows the mapping) |
| `ng serve` picks a random port | The shell presets `PORT=0` | Start with `PORT=4200 npm start -- --port 4200` |
| `ready` returns 503 | Database not up yet or migration not applied | `docker compose ps`, then `dotnet ef database update` |
| Design-time warning about `IEntityTypeConfiguration` | The model has no entity configurations yet | Expected until W3 adds entities |
