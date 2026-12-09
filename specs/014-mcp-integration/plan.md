# Implementation Plan: Personal AI assistant integration (MCP)

**Branch**: `codex/014-mcp-integration` | **Date**: 2026-12-09 | **Spec**: [F014](spec.md)

## Summary

Add a read-only Streamable HTTP MCP endpoint to the existing Habit Tracker web host. Active registered users manage one 30-day credential in Profile. The endpoint validates that credential on each request, passes its acting user to owner-scoped Application reads, and exposes existing public catalog and community projections. The design uses one SQL Server credential slot per account and new Application views that exclude notes and reasons.

## Technical Context

| Area | Decision |
|---|---|
| Language and framework | C# / .NET 10, Blazor Interactive Server, ASP.NET Core Identity |
| Dependencies | Official `ModelContextProtocol.AspNetCore` 2.4.1 in `HT.Ui`, framework crypto, EF Core and SQL Server |
| Storage and concurrency | Single nullable account credential slot with a unique indexed verifier and issuance/expiry instants. Atomic replacement and revocation use a conditional account-row update. Password change and deactivation clear the slot with the account write. |
| Hosting | Stateless Streamable HTTP at `/mcp` in the existing local and Azure App Service deployment. Named bearer-only policy, trusted configured HTTPS origin, account-partitioned rate limiting and sanitized transport errors. |
| Tests | Existing xUnit unit/integration/UI projects, real SQL Server, ASP.NET Core host fixtures, ArchUnitNET, locked Application acceptance and real-client smoke checks |
| Scale and performance | Demonstration slice. Use indexed credential lookup, bounded 1–366 inclusive-date queries and existing owner-scoped projections. Limit authenticated MCP POSTs to 60 per account per minute per host instance, with no queue. Measure representative own-goals reads in the smoke run. |
| Scope | One Profile section, one Privacy page amendment, one endpoint, three client guides. Read-only tools and existing public consent thresholds. |

## Constitution Check

Pre-research and post-design checks use the existing constitution and the owner's recorded F014 amendments. “Met” denotes design conformance and leaves runtime evidence to implementation.

| Principle | Before research | After design |
|---|---|---|
| I. Ubiquitous Domain Language | Met. F014 uses established evaluation and community terms. | Met. The contract uses those terms. Update `CONTEXT.md` for acting user, MCP access token, range consistency, free text and deactivation. |
| II. Deterministic, Reproducible Evaluation | Met. Retain governing evaluation rules. | Met. Supply time explicitly, reuse versioned facts and existing evaluation, and verify boundaries, corrections and whole weekly periods. |
| III. Privacy Enforced Below the UI | Met. Token establishes identity, personal reads are owner-scoped, and public data follows existing rules. | Met. Application checks owner and role. Allowlisted personal views carry no notes or reasons. Existing public projections enforce publication, consent and thresholds. Add negative authorization and log-redaction coverage. |
| IV. Design-System Fidelity and Accessible UI | Met. Profile and Privacy are covered by existing design. | Met. Update both previews first. Reuse tokens, components and figure formatters. Verify focus, status text and clipboard controls. |
| V. Verified, Not Asserted | Met. Locked Application criteria and host checks are identified. | Met. Add boundary, concurrency, parity and architectural checks. Run the existing build and full suites before claiming the feature complete. Report each client and Azure independently. |
| VI. Demonstrable Vertical Slices | Justified HP-028 exception. | Same exception. Reuse the synthetic showcase, generate the credential interactively, and revoke it after the demo. Verify expiry with supplied time. |

The architecture and product wording changes below implement the owner's already recorded approval in [F014](spec.md#foundation-document-amendments-same-change) and [ADR 0037](../../docs/adr/0037-mcp-host-and-credential-boundary.md). [Research](research.md) records the feature-specific decisions under ARCHITECTURE §9. Existing decisions for the relevant SPEC §11 evaluation and community rules continue to apply.

## Project Structure

| Area | Files and boundaries |
|---|---|
| Planning artifacts | [Research](research.md), [data model](data-model.md), [MCP and Profile contract](contracts/mcp.md), [quickstart](quickstart.md) |
| Application | Add token lifecycle and personal read views under `src/HT.Application/Mcp/`. Reuse the acting-account check and the existing `Accounts/`, `Goals/`, `Records/`, `Reports/`, `Habits/` and `Community/` policies and queries. |
| Domain | Reuse goal timeline/evaluation, attempt logic, consistency and streak calculations in `src/HT.Domain/`. |
| Persistence | Extend `src/HT.Persistence/Identity/HtUser.cs` and `HtDbContext.cs`, add EF Core migration and credential store. Clear the slot within the existing deactivation update and a password-change transaction. Preserve browser security-stamp rotation. |
| Web host | Reference the SDK in `src/HT.Ui/HT.Ui.csproj` and register MCP in `src/HT.Ui/Program.cs`, keep endpoint, authorization and tool adapters under `src/HT.Ui/Mcp/`. Update existing Profile and Privacy pages and `design/pages/PageProfile.*` and `PagePrivacy.*` first. Use existing form/session patterns. |
| Verification | `tests/HT.UnitTests`, `tests/HT.IntegrationTests`, `tests/HT.UiTests`, `tests/HT.ArchitectureTests` and the separate user-initiated Speckit-AC workflow. |

## Design and verification sequence

1. **Credential lifecycle and authenticated discovery (FR-001–011, FR-024, HP-001–003, HP-009–014).** Add account-scoped issue/status/revoke and authentication validation. Verify expiry just before and at 30 elapsed days, concurrent initial and replacement writes, revoke on an already connected client, password change, deactivation/reactivation and races between issuance and credential cut-offs. Verify a cookie-only call receives 401 and MCP bearer auth cannot open browser-only routes. After bearer authorization, use a named ASP.NET Core fixed-window limiter for MCP POSTs keyed by the validated account ID. Test the limit, 429 and Retry-After, window renewal, and another account's independent allowance. Cover invalid Origin, non-HTTPS remote transport, trusted Profile URL behind a proxy, and redaction across pre-dispatch SDK errors, tool errors, logs and telemetry. Run Development host tests for an unsupported charset, a fault during bearer validation and a fault in SDK or tool dispatch. Verify that the MCP exception fallback prevents a developer error page.
2. **Owner-scoped personal tools (FR-012–023, HP-004–008).** Use current goals, ended-attempt history, goal attempts, date-range results, full report and range consistency Application reads. Reuse attempt scopes and evaluation algorithms as described in [research](research.md#r3-personal-query-and-evaluation-reuse). Test owner isolation, all evaluation states, 1/366/367-day and reversed ranges, representable calendar boundaries and safe failures for non-representable ones, an overlapping weekly period and a range spanning a historical time-zone change, historical corrections, late grace expiry, across-goals Pending ended attempts, gaps, and exact scope rules. Verify the current result is null before a goal starts and on an unscheduled date after a Pending commitment. Verify an open scheduled Paused or Excused entry keeps its state. Assert the required `graceEndsAt` key carries the deadline for Due and Pending, then becomes null at the Pending-to-Missed cut-off. Assert note/reason values and fields are absent from each personal contract while goal/habit names and units survive. Cover an explicitly named ended count goal whose earlier settings used a different unit, an attempt ended before its first evaluation date, and opposite ended-history latest flags for an ended goal and a restarted goal. Test an unnamed goal with different targets across attempts and verify both history and attempt lists return the version-appropriate F009 attempt name. Check recent-result count keys at zero and with Excused and Paused results. Use one count attempt with recorded pages before a settings change and chapters after it. Verify the report retains both bars and the original numbers with each bar's own unit, and that the reference target draws its unit from the same bar as its amount. Cover the no-reference fallback. Compare transport results field for field against Application results at the same instant. Assert unsupported tools and mutations fail without a state change.
3. **Public tools (HP-024–026).** Call public `CatalogService` browse/details and `CommunityService` band and performance reads with no acting user after endpoint authentication. Verify field-level business parity against those reads, published-only results, four-versus-five contributor cases, consent withdrawal and deactivation, and unchanged results across different callers' participation states.
4. **Profile, Privacy, and demonstration (HP-015–023, HP-027–028, SC-001–008).** Update design previews and pages; verify accessible actions, post-issuance and revisit states, safe clipboard behavior, environment-specific URL, three placeholder-only examples, privacy wording and demo refresh caveat. Run the tests and smoke procedures in [quickstart](quickstart.md), including separate LM Studio evidence for Pending and Missed commitments and evaluation periods. Secure an actual read from each named client before claiming compatibility and record Azure after merge.

## Foundation document amendments

Include the amendments specified by F014 in the implementation PR. Update `ARCHITECTURE.md` §§2–4, the stack and privacy sections of `CLAUDE.md`, `SPEC.md` §§3 and 9, and `CONTEXT.md`. Revise ADR 0037 to name the amended clauses, describe the note-and-reason-free Application reads and the password cut-off, and document the considered Identity bearer-token alternative. Update the roadmap per its existing workflow. Set the trusted MCP public origin in local development and the existing Azure provisioning and rollout path. Keep browser authentication and hosting on the established stack.

## Specification interpretation

FR-014 and FR-016 specify an inclusive 1–366-date range. The earlier calendar implementation assumes that the selected entry's complete boundaries can be represented. A syntactically valid request can violate that assumption near the calendar limit. For the new reads, an included entry with an unrepresentable start, end or required grace instant produces the existing range validation outcome for the whole query. A range with no applicable entries remains a successful empty result. Do not clip a period or extend these changes to existing web-read contracts. [Date and scope invariants](data-model.md#date-and-scope-invariants)

Ended history preserves the F009 latest-attempt marker, attempt display name and ordering. Both attempt lists expose the established display name derived from the existing identity and target data, alongside the separate own-goal and habit names and applicable count units required by FR-023.

## Complexity Tracking

| Exception | Why needed | Simpler alternative considered |
|---|---|---|
| Constitution VI, HP-028 | The demo has no seeded MCP token states because HP-010 prohibits seeding a usable or recoverable secret. | A reviewer generates a credential through Profile using the existing synthetic showcase. Expired status is represented by the no-valid-token state and checked with supplied time. |