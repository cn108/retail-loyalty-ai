# Agent rules

This repository builds the Retail Loyalty Intelligence Platform. It is a
demonstration product with synthetic data and simulated retailer connectors.
`docs/project/MASTER_SPEC.md` is the project charter and execution contract.
Read it before you change anything.

## Hard rules

1. Never claim a feature works because code exists. Record the command, the date
   and the result in `docs/project/TEST_EVIDENCE.md`.
2. Use truthful labels. Every retailer connection, price, offer, stock value and
   saving is simulated. Never imply a real retailer account, partnership or
   endorsement.
3. Keep the existing working tree. Inspect `git status` before a large change.
   Do not reset, delete or regenerate another agent's work.
4. Business logic belongs in Domain or Application, never in Angular templates,
   controllers or `Program.cs`.
5. No secrets, tokens, real customer data or retailer credentials in the
   repository. Local development placeholders only, documented in `.env.example`.
6. Money is `decimal` with an explicit ISO 4217 currency. Never `float`/`double`.
7. Timestamps are `DateTimeOffset` in UTC at storage and API boundaries.
8. Resolve customer and retailer scope from authentication claims. Never accept
   an id from the client as authority.
9. AI may explain data. It may not invent prices, stock or savings, or perform a
   purchase, redemption or price change.
10. Update the control documents when a decision, risk, gate or scope changes:
    `PROGRESS.md`, `PHASE_REGISTER.md`, `AGENT_TASK_BOARD.md`,
    `REQUIREMENTS_TRACEABILITY.md`, `DECISIONS.md`, `RISK_REGISTER.md`,
    `KNOWN_ISSUES.md`.

## Layer boundaries (modular monolith, ADR-002)

| Project | May reference | Must not reference |
|---|---|---|
| `RetailLoyalty.Domain` | .NET base library | EF Core, ASP.NET Core, Npgsql, HTTP |
| `RetailLoyalty.Application` | Domain | EF Core, ASP.NET Core, Npgsql |
| `RetailLoyalty.Infrastructure` | Domain, Application | `RetailLoyalty.Api` |
| `RetailLoyalty.Api` | all of the above | — |

`tests/server/RetailLoyalty.Architecture.Tests` enforces these rules. A failure
means the design regressed.

## Commands

See `docs/runbooks/LOCAL_DEVELOPMENT.md`. Status vocabulary is limited to
`NOT_STARTED`, `READY`, `IN_PROGRESS`, `BLOCKED`, `IN_REVIEW`, `PASSED`,
`ACCEPTED`, `DEFERRED_APPROVED`. Do not use `DONE`.
