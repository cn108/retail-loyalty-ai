# ADR-011 — AI provider abstraction and tool execution security

**Status:** Accepted · **Date:** 13 December 2026

## Context

The demo must work without a paid API key, and it must not let a language model
state prices, stock or savings that the application did not compute.

## Decision

- `IShoppingAssistantProvider` lives at the application boundary.
- `DeterministicDemoProvider` is the default: it maps supported intents to approved
  application tools and formats their results. No network call, no key, no cost.
- A hosted adapter can be added only after the provider, budget and secret storage
  are approved. It cannot add business logic.
- Tools are narrow, read-only by default, permission-checked, and receive customer
  context from authentication—never from model output.
- Tool results carry source and timestamp metadata. Money, stock and savings are
  quoted from those results only.
- Retrieved content is untrusted data. The prompt treats it as data, and the
  evaluation set includes injection attempts inside product and receipt text.
- Failures return a controlled message; the rest of the app keeps working.
- Prompt and tool-schema versions are recorded with each conversation.

## Consequences

- No external AI cost or key is needed for the demo.
- An evaluation suite is required before G8; a chat UI alone does not pass.
