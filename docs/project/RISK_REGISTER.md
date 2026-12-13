# Risk register

**Reviewed:** 13 December 2026

| ID | Risk | Probability | Impact | Owner | Mitigation | Status |
|---|---|---|---|---|---|---|
| R01 | Retailers provide no public API or loyalty-data access | High | Critical to commercial value | Lead | Simulator-first architecture; no claim of feasibility without authorisation | Open |
| R02 | Inventory feeds delayed or missing | Medium | Wrong availability claims | Lead | Timestamped observations; stale → unknown; never promise live stock | Open |
| R03 | Cross-retailer product matching inaccurate | High | Wrong comparisons and savings | Lead | GTIN-first, confidence thresholds, unresolved state, no name-only merge | Open |
| R04 | Discount terms complex or non-stackable | Medium | Incorrect savings | Lead | Typed eligibility rules, deterministic evaluation, boundary tests | Open |
| R05 | Purchase history is sensitive behavioural data | Medium | Privacy and reputational harm | Lead | Minimisation, access control, deletion path, legal review before real launch | Open |
| R06 | AI states invented prices or stock | Medium | Loss of trust | Lead | Tools are the source of truth; eval cases; deterministic fallback | Open |
| R07 | AI provider cost | Medium | Budget risk | Product owner | Deterministic provider default; provider abstraction; rate limits | Mitigated in design |
| R08 | Scope expands before first demo | High | Schedule and quality risk | Lead | Phased gates, Must/Should/Could, change requests | Open |
| R09 | Parallel agents change shared contracts | Medium | Integration failure | Lead | Contract ownership, boundaries, architecture tests | Open |
| R10 | Demo mistaken for a real partnership | Medium | Legal and reputational risk | Lead | Persistent disclosure, no retailer logos, no partnership claims | Mitigated in shell |
| R11 | Mobile starts before API stability | Low | Rework | Lead | Mobile after G11 | Open |
| R12 | Support lifecycle changes during the build | Medium | Unsupported dependencies | Lead | Pinned versions, monthly review, re-check before mobile | Open |
| R13 | Local port 5432 already used by another PostgreSQL server | Confirmed | Blocks the demo database | Lead | Compose uses 5433; connection string documents it | Closed (D-001) |
| R14 | CI cannot be verified without a git remote | Confirmed | G1 cannot pass | Product owner | Recorded as a blocker; workflow is written and ready | Open |
