# Security model

## Roles and resource scope

| Role | Allowed | Denied by default |
|---|---|---|
| Customer | Own profile, connections, purchases, patterns, recommendations, lists, conversations | Any other customer's data, admin routes |
| RetailerAdmin | Own retailer tenant: catalogue, listings, stores, inventory, promotions, aggregate analytics | Another tenant, identifiable customer purchase history |
| PlatformAdmin | Demo tenants, connectors, seeding/reset, health, demo audit | Customer purchase content unless audited and explicit |
| SupportReadOnly | Demo configuration and audit events | Identifiable customer purchase history |

Roles alone are not enough. Every use case checks resource ownership from
authentication claims (customer id, retailer tenant id), never from a client
supplied id.

## Trust boundaries

```text
Untrusted: browser input, imported receipt text, product descriptions, retailer
names, AI tool arguments, AI model output.
Trusted: server configuration, authentication claims issued by this API.

Server-owned facts: prices, offers, eligibility, savings, stock status,
predictions. These are computed by application logic only.
```

## Implemented in slice 2

- ASP.NET Core Identity with secure password hashing, unique email and lockout after 5 failures.
- HttpOnly, SameSite=Lax session cookie, 30-minute sliding expiry, secure policy follows scheme.
- Anti-forgery token required on register, login and logout; 400 when it is missing.
- Roles enforced by authorisation policies; resource ownership and tenant scope enforced in the
  application layer, never from a client-supplied id.
- Fixed-window rate limit of 30 requests per minute per address on the auth group.
- Audit events for sign-in success, sign-in failure and sign-out; no password, token or email content.
- Generic sign-in failure message; the response does not reveal whether an account exists.
- Ten automated negative tests cover the refusal paths.

## Implemented in slice 1

- Correlation id on every response, echoed or generated; invalid length replaced.
- Security headers: `X-Content-Type-Options`, `X-Frame-Options: DENY`,
  `Referrer-Policy: no-referrer`, restrictive CSP.
- ProblemDetails errors; exception details are not returned to clients.
- CORS limited to configured origins with credentials; no wildcard.
- No secret in source: `.env.example` holds placeholders; `.env` is ignored.
- Development database password is a documented placeholder, not a real credential.

## Planned controls

| Control | Phase |
|---|---|
| ASP.NET Core Identity, secure password hashing, lockout | W2 |
| HttpOnly, SameSite, Secure session cookie; anti-forgery on state changes | W2 |
| Rate limiting on auth, import and assistant endpoints | W2, W4, W8 |
| Resource-level authorisation tests for every feature family | W2 onward |
| Audit events for sensitive admin changes | W2 |
| Request size limits, pagination caps | W3/W4 |
| AI prompt-injection and cross-customer evaluation set | W8 |
| Dependency and secrets scanning in CI | W10 |
| Threat model review | W10 |

## Privacy

- Minimum personal data; synthetic purchase data only in the demo.
- Customer can see connected sources, disconnect, and request deletion.
- Disconnecting stops further simulated imports; it does not silently delete history.
- Logs hold identifiers and technical events, not purchase content or prompts.
- Real UK launch would need UK GDPR, DPA 2018 and PECR review. This document is
  not legal advice.
