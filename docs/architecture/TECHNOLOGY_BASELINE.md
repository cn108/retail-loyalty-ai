# Technology baseline

**Recorded:** 13 December 2026 · **Machine:** Windows 11, Git Bash · **Verified by:** commands in `docs/project/TEST_EVIDENCE.md`

## Runtime and tools

| Component | Version | Pin |
|---|---|---|
| .NET SDK | 11.0.101 | `global.json` (`rollForward: disable`) |
| ASP.NET Core runtime | 11.0.101 (from SDK) | — |
| Target framework | `net11.0` | `Directory.Build.props` |
| Node.js | 24.19.0 | `.nvmrc` |
| npm | 11.17.0 | `packageManager` in `src/web/retail-loyalty-web/package.json` |
| Angular CLI | 22.3.1 | dev dependency |
| Angular | 22.3.x | `package-lock.json` |
| TypeScript | 6.0.2 | `package-lock.json` |
| Tailwind CSS | 4.3.5 | `package-lock.json` (`@tailwindcss/postcss` 4.3.5) |
| PostgreSQL | 18 (`postgres:18` image, digest `sha256:64c8b0d3…`) | `docker-compose.yml` |
| Docker engine | 29.10.1, linux containers | — |
| Docker Compose | v5.8.1 | — |
| dotnet-ef tool | 11.0.1 | `.config/dotnet-tools.json` |

## NuGet packages (central versions)

| Package | Version | Project |
|---|---|---|
| Microsoft.EntityFrameworkCore | 11.0.1 | Infrastructure |
| Microsoft.EntityFrameworkCore.Design | 11.0.1 | Api (PrivateAssets) |
| Npgsql.EntityFrameworkCore.PostgreSQL | 11.0.0 | Infrastructure |
| Microsoft.AspNetCore.OpenApi | 11.0.1 | Api |
| Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore | 11.0.1 | Api |
| Microsoft.AspNetCore.Mvc.Testing | 11.0.1 | Api.IntegrationTests |
| Microsoft.NET.Test.Sdk | 17.14.1 | all test projects |
| xunit | 2.9.3 | all test projects |
| xunit.runner.visualstudio | 3.1.5 | all test projects |
| coverlet.collector | 6.0.4 | all test projects |

## Local service addresses

| Service | Address |
|---|---|
| API | `http://127.0.0.1:5099` |
| Web dev server | `http://127.0.0.1:4200` |
| PostgreSQL (container) | `127.0.0.1:5433` → container 5432 |

## Notes and constraints

- Host port 5432 is used by another PostgreSQL server on this machine (CR-001).
- No preview, RC or nightly package is used.
- `TreatWarningsAsErrors` is on; a warning fails the build.
- Re-check the official support policy before the mobile phase and before a release.
- Angular 22 requires Node 24.x; the installed pair was used to scaffold the app.
