# Change requests

Proposed changes to scope, gates, acceptance criteria, data boundaries or
security rules. A change needs product-owner approval before it is applied.

| ID | Date | Proposed change | Reason | Impact | Status |
|---|---|---|---|---|---|
| CR-001 | 13 Dec 2026 | Demo PostgreSQL container maps host port 5433 instead of 5432 | An existing PostgreSQL server on the machine already uses 5432 | Local only; no effect on the data boundary or schema | Approved by plan approval |
| CR-002 | 13 Dec 2026 | Solution file is `RetailLoyalty.sln` (classic format) | .NET 11 CLI defaults to `.slnx`, but the spec names `.sln` and tooling expects it | None | Approved by plan approval |
| CR-003 | 13 Dec 2026 | `/health/live` and `/health/ready` appear in the OpenAPI document | G1 evidence should be visible without inventing business routes | None | Approved by plan approval |
| CR-004 | 13 Dec 2026 | Derived insight records are computed on demand rather than stored | Reproducibility is guaranteed by a versioned calculation; less storage and less drift | W5 implementation detail; data model note needed | Proposed |
| CR-005 | 13 Dec 2026 | CI workflow is committed but not run until a git remote exists | No remote configured; the plan forbids pushing without permission | G1 cannot pass until then; recorded as a blocker | Proposed |

## How to raise a change

1. Add a row here with the reason and the affected requirement or gate.
2. State the effect on scope, cost, safety or architecture.
3. Wait for approval, then record it in `DECISIONS.md` and, where relevant, a new ADR.
