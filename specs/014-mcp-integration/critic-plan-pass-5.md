# Spec Kit critic — F014 plan, pass 5

**Date** 2026-12-09  
**Verdict** **APPROVE**

## Artifacts reviewed

- [Implementation plan](plan.md)
- [Research](research.md)
- [Data model](data-model.md)
- [Quickstart](quickstart.md)
- [MCP and Profile contracts](contracts/mcp.md)

References include the feature brief in the main checkout, the [feature specification](spec.md), [locked acceptance criteria](acceptance.md), [constitution](../../.specify/memory/constitution.md), [SPEC](../../SPEC.md), [ARCHITECTURE](../../ARCHITECTURE.md), [CONTEXT](../../CONTEXT.md), [ADR 0037](../../docs/adr/0037-mcp-host-and-credential-boundary.md), earlier feature specifications and source, and [previous plan reviews](critic-plan-pass-4.md#earlier-findings).

## Earlier findings

| Pass and ID | Status | Evidence |
|---|---|---|
| 1 MAJOR-1 | Resolved | The authenticated POST limiter partitions by account before SDK dispatch. The rejection response has HTTP 429 and Retry-After. Tests cover renewal and separate account allowances. [Plan](plan.md#L49), [research](research.md#L11), [contract](contracts/mcp.md#L7) |
| 1 MAJOR-2 | Resolved | Pre-dispatch errors receive fixed messages with guarded correlation and negotiation data. Development sentinel checks cover responses, logs and telemetry. [Research](research.md#L13), [contract](contracts/mcp.md#L55), [quickstart](quickstart.md#L25) |
| 1 MAJOR-3 | Resolved | The current-result view carries the date or dates, state and progress. Attempt rows distinguish last and ending dates, and result rows expose own-goal and habit names separately. [Data model](data-model.md#L32-L35), [contract](contracts/mcp.md#L34-L42) |
| 1 MAJOR-4 | Resolved | Queries intersect applicable attempts before validating the complete calendar, UTC and grace boundaries. The plan preserves empty success and calls for daily, weekly and time-zone boundary checks. [Data model](data-model.md#L43-L47), [plan](plan.md#L58-L60), [quickstart](quickstart.md#L23) |
| 1 MAJOR-5 | Resolved | The LM Studio smoke guide names four distinct kind-and-state checks and a fresh disposable database for the Pending cases. The two daily fixtures and their intentionally missed dates agree with the seed. [Quickstart setup](quickstart.md#L5-L15), [smoke checks](quickstart.md#L73-L92), [F013 fixtures](../013-showcase-demo/data-model.md#L20-L53) |
| 1 MINOR-1 | Resolved | Date labels follow the attempt timeline and boundaries use the applicable stored version's time zone. Verification crosses a historical zone change. [Data model](data-model.md#L43), [plan](plan.md#L50), [quickstart](quickstart.md#L23) |
| 1 MINOR-2 | Resolved | The contract names catalog filters, arguments per scope and result keys. The data model defines chronological ordering and tie-breakers. [Contract](contracts/mcp.md#L11-L49), [data model](data-model.md#L46) |
| 1 MINOR-3 | Resolved | Local development and Azure each have a trusted configured public origin. The guide includes rollout to an existing deployment and the host test varies the incoming Host. [Research](research.md#L8), [quickstart HTTP check](quickstart.md#L25), [Azure check](quickstart.md#L85) |
| 2 MAJOR-1 | Resolved | The route boundary starts before authentication and spans dispatch. Unsupported media type or charset gets 415, a fault before response start gets generic 500, and a failed stream terminates after response start. [Research](research.md#L13), [contract](contracts/mcp.md#L7), [quickstart](quickstart.md#L25) |
| 2 MAJOR-2 | Resolved | Ended history exposes the retained last-date count unit and falls back to the first version for an attempt ended before its first evaluation date. Verification covers both paths. [Data model](data-model.md#L33), [contract](contracts/mcp.md#L41), [quickstart](quickstart.md#L23) |
| 2 MINOR-1 | Resolved | Listed nullable keys remain present with JSON null and conditional below-threshold fields are omitted. [Contract](contracts/mcp.md#L30), [community result](contracts/mcp.md#L47), [quickstart](quickstart.md#L23) |
| 2 MINOR-2 | Resolved | Unknown tools and malformed envelopes use protocol errors. Validation of arguments inside a valid call uses a sanitized tool error, with host coverage for a date that fails binding. [Contract](contracts/mcp.md#L55), [quickstart](quickstart.md#L25), [MCP error handling](https://modelcontextprotocol.io/specification/2026-07-28/server/tools#error-handling) |
| 3 MAJOR-1 | Resolved | Ended rows compare their attempt number to the goal's actual latest attempt, including an active one. Tests exercise the two possible flag values. [Data model](data-model.md#L33), [contract](contracts/mcp.md#L41), [quickstart](quickstart.md#L23) |
| 3 MAJOR-2 | Resolved | Each trend bar carries its own unit even if its value is unavailable, and the reference target uses the supplying bar's unit or null for the fallback. The pages-to-chapters test covers both units and the fallback. [Research](research.md#L23), [data model](data-model.md#L36), [contract](contracts/mcp.md#L43), [quickstart](quickstart.md#L23) |
| 4 MAJOR-1 | Resolved | Both attempt lists expose `attemptName` separately from the own-goal and habit names. The data model follows the F009 latest-time and earlier-retained-version naming rules, and verification checks an unnamed goal with different attempt targets. [Plan](plan.md#L50), [data model](data-model.md#L39), [contract](contracts/mcp.md#L41-L49), [quickstart](quickstart.md#L23), [GoalText](../../src/HT.Domain/Goals/GoalText.cs#L65-L92) |
| 4 MINOR-1 | Resolved | Pending, Met, Failed and Missed are explicit even at zero. Excused and Paused are conditional on positive counts in the same slice, and Upcoming and Due are omitted. The quickstart exercises those rules. [Data model](data-model.md#L36), [contract](contracts/mcp.md#L43), [quickstart](quickstart.md#L23), [existing calculation](../../src/HT.Application/Reports/ReportService.cs#L314-L336) |

## Findings

### MINOR-1 — Current-result selection is undefined when no entry is open

- **Where** [Current-goal view](data-model.md#L32), [wire current-goal fields](contracts/mcp.md#L40), [automated evidence](quickstart.md#L23).
- **Against** AC-014 expects the commitment or period that is current at the evaluation instant. AC-015 keeps a future-start goal and a paused goal on the list. The existing evaluator distinguishes an open entry from a Pending entry whose calendar window has ended. A scheduled entry's exemption can override Due even while its calendar window is open. [AC-014 and AC-015](acceptance.md#L248-L265), [evaluator](../../src/HT.Domain/Evaluation/Evaluator.cs#L50-L68).
- **Reasoning** The model says to include the current result “when applicable.” On an unscheduled day following a Pending commitment, choosing the most recent entry and choosing the currently open entry produce different answers. Choosing only Due entries also drops a scheduled Paused or Excused entry. Define the selection against the latest attempt's applicable calendar and the supplied instant. Cover null when there is no current entry and an exempt state when one is current.
- **Continues** new

### MINOR-2 — The nullable grace deadline has no state rule

- **Where** [Evaluation-result view](data-model.md#L35), [wire evaluation-result fields](contracts/mcp.md#L39).
- **Against** The F005 history requirement and existing Application history expose the grace deadline only while the entry is Due or Pending. The lower-level evaluator computes a grace instant for each entry, including an exempt entry. F014 requires exact schemas and existing evaluation rules. [F005 FR-009](../005-recording-and-evaluation/spec.md#L540-L546), [EntryViews projection](../../src/HT.Application/Records/EntryViews.cs#L41-L55), [domain evaluator](../../src/HT.Domain/Evaluation/Evaluator.cs#L55-L68), [F014 FR-019](spec.md#L222), [F014 planning requirements](spec.md#L287-L290).
- **Reasoning** The data model calls the grace end “applicable” and the contract permits null, leaving the projection open to either the existing history rule or the raw computed instant. The two differ for Upcoming, exempt and final entries. Specify when the instant is present and when the required key is null. Check the serialized value through a Pending-to-Missed boundary.
- **Continues** new

## Summary

**0 MAJOR, 2 MINOR.** All 16 earlier findings are resolved. The two new findings concern nullable-field semantics. The verdict reflects artifact and source inspection. Builds, tests and client checks were outside this review.

