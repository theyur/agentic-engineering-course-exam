# Spec Kit critic — F014 plan, pass 4

**Date** 2026-12-09  
**Verdict** **REVISE**

## Artifacts reviewed

- [Implementation plan](plan.md)
- [Research](research.md)
- [Data model](data-model.md)
- [Quickstart](quickstart.md)
- [MCP and Profile contracts](contracts/mcp.md)

References include the [feature specification](spec.md), [locked acceptance criteria](acceptance.md), [constitution](../../.specify/memory/constitution.md), [SPEC](../../SPEC.md), [ARCHITECTURE](../../ARCHITECTURE.md), [CONTEXT](../../CONTEXT.md), [ADR 0037](../../docs/adr/0037-mcp-host-and-credential-boundary.md), the feature brief in the main checkout, earlier slices and their source code, and MCP and client documentation.

## Earlier findings

| Pass and ID | Status | Evidence |
|---|---|---|
| 1 MAJOR-1 | Resolved | The limiter covers authenticated POSTs before SDK dispatch, with 429 and Retry-After. The plan calls for window renewal and account independence checks. [Plan](plan.md#L49), [research](research.md#L11), [contract](contracts/mcp.md#L7) |
| 1 MAJOR-2 | Resolved | The route sanitizes SDK errors before tool dispatch, guards protocol echoes, and excludes raw input from diagnostics. Development sentinel cases check responses and diagnostics. [Research](research.md#L13), [contract](contracts/mcp.md#L53), [quickstart](quickstart.md#L25) |
| 1 MAJOR-3 | Resolved | The current result carries dates, state and progress. Attempt rows preserve distinct last and ending dates, and result rows carry own-goal and habit names separately. [Data model](data-model.md#L30-L39), [contract](contracts/mcp.md#L34-L42), [quickstart](quickstart.md#L23) |
| 1 MAJOR-4 | Resolved | The range path intersects applicable attempts, checks complete calendar and UTC boundaries, and preserves empty success. Daily, weekly, zone-offset and grace limits are in verification scope. [Data model](data-model.md#L41-L47), [plan](plan.md#L50), [range interpretation](plan.md#L58-L60), [quickstart](quickstart.md#L23) |
| 1 MAJOR-5 | Resolved | The LM Studio guide specifies the four independent state-and-kind checks and a fresh database path if the Pending fixtures age out. The existing named daily fixtures and intentional missed dates support the guide. [Setup](quickstart.md#L5-L15), [smoke checks](quickstart.md#L73-L92), [F013 fixtures](../013-showcase-demo/data-model.md#L20-L53) |
| 1 MINOR-1 | Resolved | Dates are attempt-timeline labels and the applicable stored version supplies the start, end and grace instants. Verification crosses a historical zone change. [Data model](data-model.md#L43), [plan](plan.md#L50), [quickstart](quickstart.md#L23) |
| 1 MINOR-2 | Resolved | Catalog filters, scope-dependent arguments, named fields, deterministic chronological ordering, and the required-nullable rule remain explicit. The new recent-results count issue concerns the keys inside a specific dictionary. [Contract](contracts/mcp.md#L11-L47), [data model](data-model.md#L46) |
| 1 MINOR-3 | Resolved | The local and Azure public origins are distinct configuration values. The guide covers existing-deployment rollout and the host check uses a different incoming Host. [Research](research.md#L8), [quickstart HTTP check](quickstart.md#L25), [Azure check](quickstart.md#L85) |
| 2 MAJOR-1 | Resolved | The boundary covers authentication and dispatch. The guide states the 415, generic pre-response 500 and failed stream outcomes, with Development redaction checks. [Research](research.md#L13), [contract](contracts/mcp.md#L7), [quickstart](quickstart.md#L25) |
| 2 MAJOR-2 | Resolved | History exposes the count unit from the last retained version, or the first for an attempt that ended before its first evaluation date. Verification exercises both. [Data model](data-model.md#L33), [contract](contracts/mcp.md#L41), [quickstart](quickstart.md#L23) |
| 2 MINOR-1 | Resolved | Listed nullable fields are present with JSON null. Conditional below-threshold band and contributor count fields are omitted. [Contract](contracts/mcp.md#L28-L47), [quickstart](quickstart.md#L23) |
| 2 MINOR-2 | Resolved | Unknown tools and malformed call envelopes use protocol errors. Invalid tool arguments in valid calls use a sanitized tool error even when binding fails. The HTTP checks distinguish both. [Research](research.md#L13), [contract](contracts/mcp.md#L53), [quickstart](quickstart.md#L25), [MCP error handling](https://modelcontextprotocol.io/specification/2026-07-28/server/tools#error-handling) |
| 3 MAJOR-1 | Resolved | Ended-history rows carry an explicit latest-attempt flag compared with the goal's actual latest attempt. The plan and quickstart check both values, including an earlier row of a restarted goal. [Data model](data-model.md#L33), [contract](contracts/mcp.md#L41), [plan](plan.md#L50), [quickstart](quickstart.md#L23) |
| 3 MAJOR-2 | Resolved | Each bar carries its own unit, including when only its target is present. The reference target takes its unit from its supplying bar and uses null when no bar supplies the target. The pages-to-chapters check verifies the projection and the fallback. [Research](research.md#L23), [data model](data-model.md#L36), [contract](contracts/mcp.md#L43), [quickstart](quickstart.md#L23) |

## Findings

### MAJOR-1 — Goal history and attempt lists omit the established attempt name

- **Where** [Plan](plan.md#L62), [data model](data-model.md#L33-L34), [wire contract](contracts/mcp.md#L41-L42).
- **Against** [F014 FR-013 and FR-023](spec.md#L208-L226) inherit the F009 history and attempt information and exclude notes and reasons. [F009 FR-014 and FR-015](../009-goal-changes/spec.md#L684-L707) explicitly require an attempt name in both lists. [F009 FR-004](../009-goal-changes/spec.md#L603-L609) and [GoalText](../../src/HT.Domain/Goals/GoalText.cs#L65-L92) define the name from the goal's own name or the habit and applicable target. Existing [attempt rows](../../src/HT.Application/Reports/AttemptView.cs#L12-L18) and [ended-history rows](../../src/HT.Application/Reports/AttemptService.cs#L166-L182) expose it.
- **Reasoning** The plan keeps the name internal for sorting. The returned rows carry the optional own-goal name and habit name. For a goal with no own name, two attempts share the same habit name even if their targets or schedules differ. An ended-history row lacks the target and schedule needed to derive the existing label. Return the established attempt name through both Application and wire lists alongside the separate identifying fields. Verify an unnamed goal whose earlier and later attempts have different targets.
- **Continues** new

### MINOR-1 — Recent-result counts leave state-key presence unspecified

- **Where** [Output presence rule](contracts/mcp.md#L30), [personal report row](contracts/mcp.md#L43).
- **Against** [F014 planning requirements](spec.md#L287-L290) call for exact schemas. [F007 FR-005](../007-personal-reports/spec.md#L518-L520) and [F008 FR-015](../008-excusals-and-pauses/spec.md#L535-L537) define the recent-result counts. The [existing report](../../src/HT.Application/Reports/ReportService.cs#L30-L35) always includes Pending, Met, Failed and Missed, and [adds Excused and Paused only when present](../../src/HT.Application/Reports/ReportService.cs#L320-L336).
- **Reasoning** The wire contract says the dictionary is keyed by state. A client cannot tell which zero counts are explicit or which keys may be absent. A dictionary containing only states present in the result list and one containing all eight state keys both fit the wording. State the existing key-presence rule so schema, serialization and parity checks agree.
- **Continues** new

## Summary

**1 MAJOR, 1 MINOR.** All 14 prior findings are resolved. Both findings in this pass are new. Findings are based on artifact and source inspection. Builds, tests and live client checks were outside this review.
