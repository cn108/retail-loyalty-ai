# Known issues

| ID | Severity | Summary | Reproduction | Status |
|---|---|---|---|---|
| KI-01 | Low | EF Core logs `No instantiatable types implementing IEntityTypeConfiguration` at design time and model build, because the context has no configurations yet. | Run `dotnet ef migrations add` or start the API. | Resolved 13 Dec 2026 — entity configurations exist for every table |
| KI-02 | Low | The initial migration is empty; only the EF migrations history table is created. | `dotnet ef database update` on a clean database | Open — intentional for slice 1 |
| KI-03 | Medium | CI workflow has never run, so G1 cannot pass. | No git remote configured | Resolved 13 Dec 2026 — public repo `cn108/retail-loyalty-ai`; run 49154404536 green on `main` |
| KI-04 | Low | Demo database uses host port 5433, not the default 5432, because another PostgreSQL server already listens on 5432. | `docker compose ps` | Accepted (D-001) |
| KI-05 | Low | `ng serve` uses a random port unless `PORT` is set, because the shell presets `PORT=0`. | `npm start` without `PORT=4200` | Documented in the runbook |
| KI-06 | Low | Angular shell shows "Sign in (next slice)" as a disabled text item, not a link. | Open the shell | Open — W2 replaces it |
| KI-07 | Low | The web app has no lint configuration, and the unit test suite has only one shell test. | — | Open — W10 |
| KI-08 | Low | The OpenAPI document lists no paths, because the only endpoints are health checks, which ASP.NET Core does not describe. | `curl /openapi/v1.json` | Resolved 13 Dec 2026 — 13 paths published; health routes are documented in API_CONTRACT |

| KI-09 | Medium | No registration form in the web UI. `POST /api/v1/auth/register` works, but a visitor cannot create an account from the app. | Open `/sign-in` | Resolved 13 Dec 2026 — `/register` page (T2.6a) |
| KI-10 | Low | The auth rate limit (30 per minute per address) has no automated test. | — | Resolved 13 Dec 2026 — `AuthRateLimitTests` (T2.8) |
| KI-11 | Low | A signed-in user can still open `/sign-in` and see the form; the page does not redirect them to their landing page. | Sign in, then go to `/sign-in` | Resolved 13 Dec 2026 — guest guard; Playwright test 4 |

| KI-12 | Medium | Integration tests were resetting and seeding the development database because the connection string was read at startup, before the test configuration applied. | Run `dotnet test` and inspect `retail_loyalty_tests` | Resolved 13 Dec 2026 — lazy read and a guard that refuses any database not named `retail_loyalty_tests` (D-014) |

| KI-13 | Medium | The seed does not reach the 40 canonical products in REQ-DAT-004. Products come from catalogue imports: 12 in the development database, 15 with all three connectors imported | Inspect `canonical_products` | Open — W3 seed gap; the owner decides whether G3 needs more seed data |
| KI-14 | Low | Catalogue responses send `price` as a number plus a `currency` code, while `API_CONTRACT.md` states that money is an object with `amount` and `currency` | Read `CatalogueListingView` | Open — align the contract or the DTO before G4 |

| KI-15 | Low | A batch that failed cannot be re-run with the same idempotency key; the stored failed batch is returned. A retry needs a new key | Import an invalid batch twice with the same key | Open — documented in D-018 |
| KI-16 | Low | There is no demo reset or reseed control. Removing imported purchases needs a database command | — | Open — W4 task, needs a demo-environment guard |

| KI-17 | Low | A customer can hide a suggestion but cannot correct a predicted quantity or date. The W5 task board keeps T5.9 open | — | Open — correction belongs to W9 |
| KI-18 | Low | The analysis window is fixed at the default 120 days. `ReplenishmentSettings.Create` accepts 90–180, but no configuration or request value selects it yet | Inspect `ReplenishmentSettings` | Open — W9 |

No Critical or High defects are open.
