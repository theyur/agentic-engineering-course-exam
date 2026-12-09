# ADR 0037 — MCP host and credential boundary

**Status:** Accepted  
**Date:** 2026-12-09  
**Feature:** [F014 — Personal AI assistant integration (MCP)](../../specs/014-mcp-integration/spec.md)

## Context

Habit Tracker's architecture originally assumed a browser as the only client. F014 lets registered users connect an external assistant to read their own tracking data and existing public community views. It must preserve the application's existing ownership, account deactivation, and community visibility rules. [Architecture foundation](../../ARCHITECTURE.md#2-technology-decisions)

## Decision

- Expose a read-only MCP endpoint over Streamable HTTP in the existing Habit Tracker web host, locally and on Azure. Blazor continues to call Application use cases directly. A separate REST API is out of scope.
- Let active registered users issue, replace, and revoke one 30-day bearer credential through Profile. Accept that credential only on the MCP endpoint. Browser authentication continues to use the existing web sign-in. The MCP endpoint requires its bearer credential even when a browser session exists.
- Validate the credential on each MCP request, including requests in established sessions. Resolve the acting user from the credential and authorize reads through Application use cases. Revocation and deactivation cut off access on the next request. Reactivation requires a fresh credential.
- Expose only the read capabilities in F014. Reuse the existing personal and public projections and evaluation rules. Keep cryptographic verification, transport handling, and other host concerns outside the tracking domain.

## Alternatives considered

- A separately deployed MCP service would add operational and authentication coordination for the same application reads. The existing host supports the required local and Azure demonstrations with one deployment.
- An OAuth authorization server would introduce client registration and authorization flows beyond this feature's agreed scope. Profile-issued credentials provide explicit issuance, replacement, and revocation for the demonstration clients.

## Consequences

The application host has a second authenticated entry point. Integration tests must verify credential isolation from browser authentication, revocation on an established MCP session, acting-user isolation, and parity with Application reads. The plan will select the SDK, endpoint path, verifier storage, and how to enforce concurrent token replacement.
