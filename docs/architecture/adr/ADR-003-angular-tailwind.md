# ADR-003 — Angular 22 web client with a Tailwind 4 design system

**Status:** Accepted · **Date:** 13 December 2026

## Context

The spec names Angular 22 with standalone components, strict TypeScript,
lazy-loaded feature routes and Tailwind CSS 4. Node 24.19.0 and Angular CLI 22.3.1
are installed and compatible.

## Decision

Generate the app with the Angular CLI (standalone, routing, no SSR, CSS) and
define design tokens in `src/styles.css` with Tailwind 4 `@theme`. Shared
component classes (`.card`, `.status-pill`) live in one place; templates do not
repeat long utility chains for the same pattern.

## Consequences

- One design system for customer, retailer and platform screens.
- Stylesheet is small (about 13 kB before compression at this size).
- Business rules stay on the server; the client only presents data.
