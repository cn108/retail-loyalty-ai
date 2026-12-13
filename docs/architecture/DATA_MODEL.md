# Data model (draft)

**State:** design only. The database contains the EF migration history table and
no business tables yet.

## Identity and consent

| Entity | Key fields | Notes |
|---|---|---|
| ApplicationUser | Id (Guid), email, normalised email, password hash, roles, retailer tenant id (nullable) | ASP.NET Core Identity |
| CustomerProfile | UserId, display name, locale, time zone, preferences | One per customer |
| ConsentRecord | Id, userId, purpose, policy version, granted/withdrawn at | Append-only history |
| DataSourcePermission | Id, userId, source, purpose, status, granted/revoked at | Drives connector use |

## Retailers and connectors

| Entity | Key fields | Notes |
|---|---|---|
| Retailer | Id, display name, status | Plain text names only |
| RetailerStore | Id, retailerId, name, region, time zone | Tenant-scoped |
| RetailerConnection | Id, customerId, retailerId, connectorId, state, last refresh | Never stores retailer credentials |
| ConnectorDefinition | Id, type, mode (Simulated/Sandbox/Production), capabilities | Mode label shown in the UI |
| ConnectorRun | Id, connectorId, state, started/finished, counts, correlation id, error summary | Retry-safe |

## Catalogue

| Entity | Key fields | Notes |
|---|---|---|
| CanonicalProduct | Id, name, brand, category, variant, pack quantity, unit, GTIN (nullable) | GTIN preferred |
| RetailerProduct | Id, retailerId, external sku, canonicalProductId (nullable), description, status | Unique (retailerId, external sku) |
| ProductMatch | Id, retailerProductId, method, confidence, review state | No name-only merge |
| PriceObservation | Id, retailerProductId, storeId (nullable), amount, currency, unit basis, observed at, source | Basis for savings |

## Purchases

| Entity | Key fields | Notes |
|---|---|---|
| Purchase | Id, customerId, retailerId, connectionId, occurred at, currency, source, status, external reference/fingerprint | Idempotent ingestion |
| PurchaseItem | Id, purchaseId, retailerProductId (nullable), canonicalProductId (nullable), raw description, quantity, unit price, line total | Unresolved rows keep the raw text |
| ImportBatch | Id, source, started/finished, status, idempotency key, counts, error summary | Retry-safe |

## Intelligence (derived)

| Entity | Keys | Notes |
|---|---|---|
| PurchasePattern | customerId, productId, window, count, median interval, variability, confidence | Computed |
| ReplenishmentPrediction | productId, window, confidence, reason codes, calculation version, calculated at | Computed when sufficiency is met |
| Recommendation | customerId, target, score, reason codes, rule version, dismissed state | Ranked deterministically |

Computed on demand from purchase data and a calculation version (CR-004, proposed).

## Promotions, availability, lists, assistant, audit

`Promotion`, `PromotionProduct`, `PromotionStore`, `PromotionEligibilityRule`
(typed fields only, never an executable expression), `PromotionEvaluation`,
`PromotionEvent`; `InventoryObservation` with source, observed-at and freshness;
`ShoppingList`, `ShoppingListItem`; `AssistantConversation`, `AssistantMessage`,
`AssistantToolInvocation`; `AuditEvent`; `IdempotencyRecord`.

## Constraints

- Public identifiers are GUIDs; no sequential ids in URLs.
- Unique indexes: retailer external SKU, purchase external reference within a
  source, idempotency scope + key.
- Indexes for customer/date, retailer/store/product, offer validity, purchase lines.
- `numeric(12,2)` for money, `numeric(12,4)` for unit price; rounding documented in ADR-009.
- No cascading delete that would erase purchase or audit evidence; demo deletion is
  explicit and tested.
- Optimistic concurrency on promotion and inventory updates.
