# ADR-005 — Browser session with HttpOnly cookies

**Status:** Accepted · **Date:** 13 December 2026

## Context

The web client and API run on different local origins. The spec allows either
short-lived tokens or a secure cookie session, and warns against long-lived
credentials in browser storage.

## Decision

- Web: ASP.NET Core Identity with an HttpOnly, SameSite=Lax (Strict where it does
  not break sign-in), Secure-in-deployed-environments session cookie, plus
  anti-forgery tokens on state-changing requests.
- No access or refresh token in `localStorage` or `sessionStorage`.
- Mobile (later): refresh token in platform secure storage, rotated on use, with
  the same Identity backend.

## Consequences

- XSS cannot read the session credential.
- CORS and CSRF configuration become mandatory and must be tested.
- The API stays same-site for the web client; a split domain would need
  `SameSite=None; Secure` and extra origin checks.
