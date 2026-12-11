# ADR 0037 — MCP host and credential boundary

**Status:** Accepted  
**Date:** 2026-12-09  
**Feature:** [F014 — Personal AI assistant integration (MCP)](../../specs/014-mcp-integration/spec.md)

## Context

Habit Tracker's architecture originally assumed a browser as the only client. F014 lets registered users connect an external assistant to read their own tracking data and existing public community views. It must preserve the application's existing ownership, account deactivation, and community visibility rules. [Architecture foundation](../../ARCHITECTURE.md#2-technology-decisions)

## Decision

- Expose a read-only MCP endpoint over Streamable HTTP in the existing Habit Tracker web host, locally and on Azure. Blazor continues to call Application use cases directly. A separate REST API is out of scope.
- Let active registered users issue, replace, and revoke one 30-day bearer credential through Profile. Generate a random secret using framework primitives and persist only its non-recoverable verifier. Accept that credential only on the MCP endpoint. Browser authentication continues to use the existing web sign-in. The MCP endpoint requires its bearer credential even when a browser session exists.
- Validate the credential on each MCP request, including requests in established sessions. Resolve the acting user from the credential and authorize reads through Application use cases. Revocation, account deactivation and a successful password change cut off access on the next request. Reactivation requires a fresh credential.
- Expose only the read capabilities in F014. Use owner-scoped Application read views that omit record notes, ending notes, excusal reasons and pause reasons. Reuse the existing evaluation rules and public catalog and community projections. Keep cryptographic verification, transport handling, and other host concerns outside the tracking domain.

## Foundation clauses amended

- `ARCHITECTURE.md` §2, API boundary and Authentication, adds the second client and the endpoint-only bearer scheme. §3 assigns the MCP endpoint to `HT.Ui`. §4 adds the read-only web entry point and framework-based token generation and verification.
- `CLAUDE.md` Stack and Security / privacy boundary describe the same host, endpoint-only bearer scheme and credential handling.
- `SPEC.md` §3 gives registered users read-only assistant access. §9 keeps app-provided AI coaching and model hosting excluded.
- `CONTEXT.md` updates Acting user, Consistency and Deactivation and defines MCP access token, Range consistency and Free text.
- The Privacy page explains the data an external assistant can read and the potential transmission to a cloud provider.

## Alternatives considered

- A separately deployed MCP service would add operational and authentication coordination for the same application reads. The existing host supports the required local and Azure demonstrations with one deployment.
- ASP.NET Core Identity provides bearer authentication tickets. Immediate cutoff on the next request, atomic replacement and one token per account would still require revocation state checked on each request. A dedicated endpoint scheme uses the account's verifier slot for those guarantees and keeps browser authentication with Identity.
- An OAuth authorization server would introduce client registration and authorization flows beyond this feature's agreed scope. Profile-issued credentials provide explicit issuance, replacement, and revocation for the demonstration clients.

## Consequences

The application host has a second authenticated entry point. Integration tests must verify credential isolation from browser authentication, revocation on an established MCP session, acting-user isolation, and parity with Application reads. The endpoint uses the official C# SDK at `/mcp`. Its account credential slot serializes issuance, replacement and account cutoffs. [F014 implementation plan](../../specs/014-mcp-integration/plan.md)
