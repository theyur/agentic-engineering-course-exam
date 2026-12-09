# Spec Kit critic — F014 plan, pass 3

**Date** 2026-12-09  
**Verdict** **REVISE**

## Artifacts reviewed

- [Implementation plan](plan.md)
- [Research](research.md)
- [Data model](data-model.md)
- [Quickstart](quickstart.md)
- [MCP and Profile contracts](contracts/mcp.md)

References include the [feature spec](spec.md), [locked acceptance criteria](acceptance.md), [constitution](../../.specify/memory/constitution.md), [SPEC](../../SPEC.md), [ARCHITECTURE](../../ARCHITECTURE.md), [CONTEXT](../../CONTEXT.md), [ADR 0037](../../docs/adr/0037-mcp-host-and-credential-boundary.md), the feature brief, earlier slices and their implementation, and the cited MCP protocol and SDK documentation.

## Earlier findings

| Pass and ID | Status | Evidence |
|---|---|---|
| 1 MAJOR-1 | Resolved | Authenticated MCP POSTs are limited per account and instance before SDK dispatch. Verification covers 429, Retry-After, window renewal and account independence. [Plan](plan.md#L49), [research](research.md#L11), [contract](contracts/mcp.md#L7) |
| 1 MAJOR-2 | Resolved | The plan covers sanitization of pre-dispatch responses and sets a route-level fallback before authentication. Sentinel checks cover responses and diagnostics in Development. [Plan](plan.md#L49), [research](research.md#L13), [quickstart](quickstart.md#L25) |
| 1 MAJOR-3 | Resolved | The current result includes dates, state and progress. Attempt rows distinguish last and ending dates. Evaluation results identify the own goal and habit names separately. [Data model](data-model.md#L30-L39), [contract](contracts/mcp.md#L34-L42), [quickstart](quickstart.md#L23) |
| 1 MAJOR-4 | Resolved | The range path intersects attempts before checking complete boundaries, preserves empty success and tests daily, weekly, grace and zone-offset limits. The plan records the behavior for unrepresentable boundaries. [Data model](data-model.md#L47), [plan](plan.md#L58-L60), [quickstart](quickstart.md#L23) |
| 1 MAJOR-5 | Resolved | The fresh showcase setup supports four distinct LM Studio checks with named fixtures, kinds, dates and states. The guide calls for a fresh disposable database when Pending fixtures age out. [Quickstart setup](quickstart.md#L5-L15), [demonstration](quickstart.md#L73-L92), [showcase goals](../../src/HT.Application/Operator/DemoShowcase.cs#L110-L159) |
| 1 MINOR-1 | Resolved | Date labels use each attempt's timeline. The entry's retained settings version supplies its start, end and grace timing, and verification crosses a historical zone change. [Data model](data-model.md#L41-L47), [plan](plan.md#L50), [quickstart](quickstart.md#L23) |
| 1 MINOR-2 | Resolved | The list filters, scope-dependent arguments, chronological result order and required-nullable key rule are explicit. [Contract](contracts/mcp.md#L13-L47), [data model](data-model.md#L46) |
| 1 MINOR-3 | Resolved | The trusted origin has separate local and Azure values, a rollout path for existing deployments and a proxy verification case. [Research](research.md#L8), [HTTP test](quickstart.md#L25), [Azure verification](quickstart.md#L85) |
| 2 MAJOR-1 | Resolved | The route covers exceptions before authentication and through dispatch, with 415 for unsupported charset, generic 500 before response start and stream termination after response start. The Development tests check sanitization under faults. [Research](research.md#L13), [contract](contracts/mcp.md#L7), [quickstart](quickstart.md#L25) |
| 2 MAJOR-2 | Resolved | Ended history now exposes a nullable count unit from the last retained version, using the first version for a never-begun attempt. Verification exercises both paths, and the helper documents those semantics. [Data model](data-model.md#L33), [contract](contracts/mcp.md#L41), [quickstart](quickstart.md#L23), [timeline](../../src/HT.Domain/Goals/GoalTimeline.cs#L571-L581) |
| 2 MINOR-1 | Resolved | Listed nullable output keys are required with JSON null when unavailable. Conditional community threshold keys are omitted. The verification table checks both. [Contract](contracts/mcp.md#L28-L47), [quickstart](quickstart.md#L23) |
| 2 MINOR-2 | Resolved | The contract separates malformed envelopes and unknown tools from invalid arguments in a valid call. The latter produce `isError: true` even when a date fails host binding. Both cases have HTTP checks. [Contract](contracts/mcp.md#L53), [research](research.md#L13), [quickstart](quickstart.md#L25), [MCP tool errors](https://modelcontextprotocol.io/specification/2026-07-28/server/tools#error-handling) |

## Findings

### MAJOR-1 — Goal history omits whether an ended attempt is the latest

- **Where** [data-model.md:33](data-model.md#L33) · [contracts/mcp.md:16](contracts/mcp.md#L16) · [contracts/mcp.md:41–42](contracts/mcp.md#L41-L42)
- **Against** [F014 FR-013](spec.md#L211) inherits the F009 goal-history contract and [FR-023](spec.md#L226) removes notes and reasons. [F009 FR-015](../009-goal-changes/spec.md#L703-L707) explicitly requires each ended history item to say whether it is the goal's latest attempt. [AttemptService](../../src/HT.Application/Reports/AttemptService.cs#L166-L182) emits `IsLatestAttempt`. [AC-037](acceptance.md#L571-L583) has both ended goals and an earlier ended attempt of a restarted goal.
- **Reasoning** The history list contains only ended attempts, so the highest attempt number in that list cannot tell the caller whether the goal has restarted. Two histories can contain the same ended row while the current state of the goal differs. The separate attempts tool exposes `isLatest`, but `list_goal_history` still loses part of the inherited F009 result. Carry the flag through the Application row and the wire contract and verify it on both kinds of ended row.
- **Continues** new

### MAJOR-2 — A full-report trend cannot label historical count amounts with their own units

- **Where** [data-model.md:36](data-model.md#L36) · [contracts/mcp.md:43](contracts/mcp.md#L43) · [quickstart.md:23](quickstart.md#L23)
- **Against** [F014 FR-018–019](spec.md#L221-L222) preserve report figures and use the existing settings versions. [FR-023](spec.md#L226) and [HP-007](spec.md#L246) require applicable units. [F009 FR-001–002](../009-goal-changes/spec.md#L574-L584) allow the count unit to change within an attempt. [TrendBuilder](../../src/HT.Domain/Reports/TrendBuilder.cs#L110-L118) keeps recorded values when the measurement is unchanged and uses each entry's own target. The existing web view obtains its single count-unit label from the latest bar's settings version. [ReportService](../../src/HT.Application/Reports/ReportService.cs#L339-L356)
- **Reasoning** A commitment-based count goal can have older trend bars measured in pages and newer bars measured in chapters. The contract supplies one trend-wide `unit` and a numeric `value` and `target` per bar. A client has no version-specific unit for an older bar in the same response. Preserve the existing bar selection and amounts, carry the applicable unit with each bar or through an equivalent association in the Application and wire views, and verify a report whose trend crosses a count-unit change.
- **Continues** new

## Summary

**2 MAJOR, 0 MINOR.** All eight pass-one notes and all four pass-two notes are resolved. Both findings in this pass are new. Review evidence is from the plan artifacts, source, prior reports and upstream documentation. Runtime behavior and real-client interoperability remain unverified.
