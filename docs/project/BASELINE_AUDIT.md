# Baseline audit

**Date:** 13 December 2026 · **Agent:** lead · **Purpose:** W0 reconnaissance record

## Repository state at start

| Item | Finding |
|---|---|
| Working folder | `C:\Users\Chukwuka Nwabueze\Documents\RETAIL_LOYALTY_AI` |
| Files | None. Only `.cloud-attachments/` (the master spec) and `.freebuff/`. |
| Git | Not a repository. A new repository was initialised during this slice. |
| Existing app | None. Nothing was overwritten or regenerated. |

## Toolchain before the build

| Tool | Found | Required | Action |
|---|---|---|---|
| .NET SDK | 10.0.401 only | 11 | Installed `Microsoft.DotNet.SDK.11` 11.0.101 with winget |
| ASP.NET Core runtime | 10.0.12, 8.0.19 | 11 | Provided by SDK 11.0.101 |
| Node.js | 24.19.0 | 24.x | None |
| npm | 11.17.0 | — | None |
| Angular CLI | 22.3.1 (npx) | 22.x | Used to generate the web app |
| Docker CLI | 29.10.1 | — | Engine was not running; started Docker Desktop |
| Docker engine | 29.10.1, linux containers | — | Up after start |
| PostgreSQL server | Existing server on host port **5432** (PID 7072) | 18 | Left untouched. The demo container uses host port **5433**. |
| psql client | Not installed | optional | Not needed; `dotnet ef` is used |

## Conflicts and decisions

1. **Port 5432 is in use** by an existing PostgreSQL process that does not belong
   to this project. Attempting to bind it caused
   `bind: An attempt was made to access a socket in a way forbidden by its
   access permissions`. The compose service maps `127.0.0.1:5433`, and the
   development connection string uses port 5433.
2. **The spec names .NET 11.** It is now installed. `global.json` pins 11.0.101
   with `rollForward: disable`.
3. **The .NET 11 CLI creates `.slnx` by default.** The solution was regenerated
   as a classic `RetailLoyalty.sln` to match the spec structure.
4. **The Angular CLI cannot use port 4200 from the environment default** in this
   shell because `PORT` is preset to `0`. Start the dev server with
   `PORT=4200 npm start`.
5. **`.NET 11` xunit template naming:** the template created
   `RetailLoyalty.Api.Integration.Tests`. The folder was renamed to
   `RetailLoyalty.Api.IntegrationTests` to match the spec.

## State after this slice

- Solution builds with zero warnings (`TreatWarningsAsErrors` is on).
- 6 tests pass (3 architecture, 3 API integration).
- PostgreSQL 18 container healthy; `InitialCreate` migration applied.
- API ready probe answers `Healthy`; web shell serves on 4200.

See `docs/project/TEST_EVIDENCE.md` for commands and results, and
`docs/project/KNOWN_ISSUES.md` for open items.
