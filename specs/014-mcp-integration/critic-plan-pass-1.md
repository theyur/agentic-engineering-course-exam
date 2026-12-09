# Spec Kit critic — F014 plan, pass 1

**Date** 2026-12-09  
**Verdict** **REVISE**

## Artifacts reviewed

- [Implementation plan](plan.md)
- [Research](research.md)
- [Data model](data-model.md)
- [Quickstart](quickstart.md)
- [MCP and Profile contracts](contracts/mcp.md)

Reviewed against the [feature spec](spec.md), [locked acceptance criteria](acceptance.md), [feature brief](../../docs/habit-tracker-mcp-spec.md), [constitution](../../.specify/memory/constitution.md), [SPEC](../../SPEC.md), [ARCHITECTURE](../../ARCHITECTURE.md), [CONTEXT](../../CONTEXT.md), [ADR 0037](../../docs/adr/0037-mcp-host-and-credential-boundary.md), relevant earlier slices and implementation, and the cited MCP protocol and SDK documentation.

## Findings

### MAJOR-1 — The transport design omits required tool rate limiting

- **Where** [plan.md:16](plan.md#L16), [plan.md:49–51](plan.md#L49-L51), [research.md:5–9](research.md#L5-L9), [contracts/mcp.md:3–7](contracts/mcp.md#L3-L7)
- **Against** F014 HP-001 requires standards-based MCP. The tool-security requirements in both [MCP 2025-11-25](https://modelcontextprotocol.io/specification/2025-11-25/server/tools#security-considerations) and [MCP 2026-07-28](https://modelcontextprotocol.io/specification/2026-07-28/server/tools#security-considerations) require the server to rate-limit tool invocations. The current [host pipeline](../../src/HT.Ui/Program.cs#L81-L99) supplies no such policy.
- **Reasoning** The design and verification sequence cover credential validation and bounded date windows. Those bounds apply to each query individually. The plan needs an invocation limit and a check that the server enforces it while ordinary client calls still succeed.

### MAJOR-2 — SDK-generated transport errors fall outside the planned sanitization boundary

- **Where** [research.md:7–8](research.md#L7-L8), [contracts/mcp.md:7](contracts/mcp.md#L7), [contracts/mcp.md:32](contracts/mcp.md#L32), [quickstart.md:23](quickstart.md#L23)
- **Against** F014 HP-005, HP-010 and HP-014, and the contract's requirement that error messages avoid submitted values. The pinned [SDK transport's JSON parse handling](https://github.com/modelcontextprotocol/csharp-sdk/blob/v2.4.1/src/ModelContextProtocol.AspNetCore/StreamableHttpHandler.cs#L74-L86) includes parser exception text. Its [header validation](https://github.com/modelcontextprotocol/csharp-sdk/blob/v2.4.1/src/ModelContextProtocol.AspNetCore/StreamableHttpHandler.cs#L948-L1001) includes submitted strings in some error messages before a tool handler runs.
- **Reasoning** The plan delegates malformed requests to SDK protocol errors and calls for sanitized errors generally. Tool adapters and suppressing browser error pages leave SDK-written transport responses untouched. The design needs to cover pre-dispatch errors and check both response and log output for unredacted values, while keeping protocol-required request correlation.

### MAJOR-3 — Personal view definitions omit fields required by locked scenarios

- **Where** [data-model.md:30–37](data-model.md#L30-L37), [contracts/mcp.md:13–26](contracts/mcp.md#L13-L26)
- **Against** F014 FR-012, FR-013 and FR-023, [AC-014](acceptance.md#L248-L258), [AC-025](acceptance.md#L420-L428) and [AC-044](acceptance.md#L669-L678). The existing [attempt view](../../src/HT.Application/Reports/AttemptView.cs#L20-L33) distinguishes start date, ending date and last date.
- **Reasoning** AC-014 requires the current commitment or evaluation period's date or dates and state alongside its progress. The current-goal row only names progress. AC-025 requires the attempt's last date, which the attempt row omits. The ending date cannot substitute for it, particularly for per-week attempts that end before the current week's period. AC-044 also requires separate own-goal and habit names in own-goals results. The result row's general “goal identification” leaves that response shape open. Carry these fields through the Application and wire projections so they can satisfy the locked cases without reconstructing information in the transport.

### MAJOR-4 — Day-number validation does not protect calendar generation at its upper boundary

- **Where** [data-model.md:41–46](data-model.md#L41-L46), [research.md:19](research.md#L19), [contracts/mcp.md:11](contracts/mcp.md#L11)
- **Against** F014 FR-014, FR-016, FR-020, HP-005 and HP-007. [GoalTimeline range validation](../../src/HT.Domain/Goals/GoalTimeline.cs#L85-L108) checks the date difference. Its [calendar generation](../../src/HT.Domain/Goals/GoalTimeline.cs#L619-L670) advances dates and computes next day or next week boundaries with `AddDays`.
- **Reasoning** A one-day request at the maximum representable date passes the stated range check. For an ongoing daily or weekly goal, existing helpers may then overflow while computing a boundary or advancing to the next day or week. Define how the new queries validate or safely handle ranges whose evaluation boundaries cannot be represented, and cover those cases in addition to the 1-, 366- and 367-date tests. The same risk affects range consistency if it reuses this calendar path.

### MAJOR-5 — The LM Studio procedure can miss required states and result types

- **Where** [quickstart.md:73](quickstart.md#L73), [quickstart.md:79–84](quickstart.md#L79-L84)
- **Against** F014 SC-002 requires Pending and Missed commitments and evaluation periods. HP-022 requires representative existing synthetic data, and HP-023 requires reproducible client evidence. [F004 FR-006](../004-goals/spec.md#L685-L691) prevents creating a goal whose start date is in the past. [F013 showcase data](../../src/HT.Application/Operator/DemoShowcase.cs#L110-L159) includes both daily commitments and per-day evaluation periods.
- **Reasoning** “Commitments or evaluation periods” and the combined “Pending/Missed” evidence can record a pass after exercising only one kind. Creating a goal through the live web app cannot immediately produce an elapsed evaluation that is still in grace when the demo's seed dates have aged out. Specify separate real-client checks for both states on both kinds. Name the existing fixtures and their dates relative to a fresh seed, and give a reproducible refresh or controlled fixture path for stale local data.

### MINOR-1 — Date-range wording leaves the owner's current calendar in the evaluation rule

- **Where** [data-model.md:43](data-model.md#L43), [plan.md:50](plan.md#L50)
- **Against** F014 FR-019 and SC-004, [F004 FR-011–012](../004-goals/spec.md#L720-L726), [F005 historical time-zone example](../005-recording-and-evaluation/spec.md#L316-L318), and [GoalTimeline](../../src/HT.Domain/Goals/GoalTimeline.cs#L8-L19).
- **Reasoning** “Applicable goal settings and owner calendar” leaves two possible readings. Each explicit date refers to the goal attempt's dated timeline. Its period's start, end, and grace instants come from the time zone of the settings version in effect for that entry. The current account zone supplies the product's general “today” and does not rebase historical entries. Research already calls for the applicable settings version. Clarify the model and make parity evidence explicit for a range that crosses a historical time-zone version.

### MINOR-2 — Exact wire schema and range ordering are left implicit

- **Where** [contracts/mcp.md:9–32](contracts/mcp.md#L9-L32), [data-model.md:41–46](data-model.md#L41-L46), [research.md:19](research.md#L19)
- **Against** F014 HP-006 and [planning requirements](spec.md#L287-L291), [AC-016](acceptance.md#L267-L271), [AC-026](acceptance.md#L430-L435), [AC-045](acceptance.md#L680-L686), and [public CatalogService filters](../../src/HT.Application/Habits/CatalogService.cs#L68-L75).
- **Reasoning** The contract specifies the tool names and core arguments, but leaves catalog filter keys, several structured return shapes and required or nullable members to implementation. The range results also have no explicit order, although locked goal and attempt scenarios require chronological order and the referenced web reads expose more than one history ordering. Specify the wire fields and the applicable range order, with explicit scope-dependent input checks. This will let tasks derive consistent schemas and parity assertions.

### MINOR-3 — Hosted origin configuration has no source or rollout step

- **Where** [research.md:8](research.md#L8), [contracts/mcp.md:6](contracts/mcp.md#L6), [quickstart.md:76](quickstart.md#L76)
- **Against** F014 HP-012, HP-017 and SC-007, existing [hosted app settings](../../docs/operations/hosted-demo.md#L50-L62) and the current [application host configuration](../../src/HT.Ui/appsettings.json#L8).
- **Reasoning** The plan calls for a trusted configured public HTTPS origin for validation and the copyable URL. Existing provisioning documents forwarded headers and the published Azure hostname but supplies no dedicated origin value. App host filtering currently permits any host. Choose the trusted origin source for Azure and dev, document how existing deployments obtain it, and make a host test verify that the copyable address follows the chosen public origin behind the proxy.

## Summary

**5 MAJOR, 3 MINOR.** The report is based on document, source and upstream reference inspection. Runtime behavior and real-client interoperability remain unverified.
