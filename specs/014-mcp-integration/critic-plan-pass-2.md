# Spec Kit critic — F014 plan, pass 2

**Date** 2026-12-09  
**Verdict** **REVISE**

## Artifacts reviewed

- [Implementation plan](plan.md)
- [Research](research.md)
- [Data model](data-model.md)
- [Quickstart](quickstart.md)
- [MCP and Profile contracts](contracts/mcp.md)

References include the [first-pass report](critic-plan-pass-1.md), [feature spec](spec.md), [locked acceptance criteria](acceptance.md), [constitution](../../.specify/memory/constitution.md), [SPEC](../../SPEC.md), [ARCHITECTURE](../../ARCHITECTURE.md), [CONTEXT](../../CONTEXT.md), [ADR 0037](../../docs/adr/0037-mcp-host-and-credential-boundary.md), the original project brief in the main checkout, the earlier slices and their implementation, and the cited protocol and framework sources.

## First-pass findings

| ID | Status | Evidence |
|---|---|---|
| MAJOR-1 | Resolved | The design limits authenticated MCP POSTs per account and instance before SDK dispatch. Verification covers rejection, Retry-After, window renewal and account independence. The pinned SDK reads one JSON-RPC message per POST. [plan.md:18](plan.md#L18), [plan.md:49](plan.md#L49), [research.md:11](research.md#L11), [SDK message reader](https://github.com/modelcontextprotocol/csharp-sdk/blob/v2.4.1/src/ModelContextProtocol.AspNetCore/StreamableHttpHandler.cs#L637-L641) |
| MAJOR-2 | Partly | SDK-written pre-dispatch JSON errors now have explicit sanitization and sentinel coverage. The fallback for exceptions that escape SDK dispatch or occur before it is unspecified. See pass 2 MAJOR-1. [research.md:13](research.md#L13), [contracts/mcp.md:53](contracts/mcp.md#L53), [quickstart.md:25](quickstart.md#L25) |
| MAJOR-3 | Resolved | Both layers now specify current-result dates, state and progress, the distinct last and ending dates, and separate own-goal and habit names. The quickstart checks those fields. [data-model.md:32–35](data-model.md#L32-L35), [contracts/mcp.md:34](contracts/mcp.md#L34), [contracts/mcp.md:39–42](contracts/mcp.md#L39-L42), [quickstart.md:23](quickstart.md#L23) |
| MAJOR-4 | Resolved | Both range operations check complete calendar and grace boundaries after attempt intersection, preserve successful empty results, and have daily, weekly and time-zone boundary coverage. The plan records the limit interpretation. [data-model.md:43–47](data-model.md#L43-L47), [plan.md:58–60](plan.md#L58-L60), [quickstart.md:23](quickstart.md#L23) |
| MAJOR-5 | Resolved | The guide requires four distinct LM Studio reads, names seeded daily fixtures and their relative dates, and supplies a disposable database reseed path. Language practice and Watching TV use daily fixed-day and daily period schedules respectively. Their records stop at R − 2, and their chosen Missed dates are seeded without records. [quickstart.md:7–14](quickstart.md#L7-L14), [quickstart.md:75–82](quickstart.md#L75-L82), [DemoShowcase.cs:110–159](../../src/HT.Application/Operator/DemoShowcase.cs#L110-L159), [DemoShowcase.cs:192–197](../../src/HT.Application/Operator/DemoShowcase.cs#L192-L197), [DemoShowcase.cs:234–245](../../src/HT.Application/Operator/DemoShowcase.cs#L234-L245), [DemoShowcase.cs:341–349](../../src/HT.Application/Operator/DemoShowcase.cs#L341-L349) |
| MINOR-1 | Resolved | Attempt date labels and versioned start, end and grace instants now expressly use the stored zone. Parity verification crosses a historical time-zone change. [data-model.md:43](data-model.md#L43), [plan.md:50](plan.md#L50), [quickstart.md:23](quickstart.md#L23) |
| MINOR-2 | Partly | Catalog filters, scope-specific argument combinations, named result fields and chronological range ordering are now stated. The output presence rule for nullable fields still conflicts with the explicit-null rule. See pass 2 MINOR-1. [contracts/mcp.md:13–47](contracts/mcp.md#L13-L47), [data-model.md:46](data-model.md#L46) |
| MINOR-3 | Resolved | `Mcp:PublicOrigin` has explicit local and Azure sources, an existing-deployment update path and a host check with a different incoming Host. [research.md:8](research.md#L8), [contracts/mcp.md:6](contracts/mcp.md#L6), [quickstart.md:25](quickstart.md#L25), [quickstart.md:85](quickstart.md#L85) |

## Findings

### MAJOR-1 — Pre-dispatch exceptions can escape the response sanitizer

- **Where** [research.md:13](research.md#L13), [contracts/mcp.md:7](contracts/mcp.md#L7), [contracts/mcp.md:53](contracts/mcp.md#L53), [quickstart.md:25](quickstart.md#L25)
- **Against** F014 [HP-005](spec.md#L244), [HP-010](spec.md#L252) and [HP-014](spec.md#L256). The pinned SDK reads the request via ASP.NET Core and catches `JsonException` around the read. ASP.NET Core's JSON reader throws `InvalidOperationException` for an unsupported charset on a JSON request and includes the submitted charset in the message. The host uses `WebApplication.CreateBuilder`, which enables the Development exception page that can expose request headers. [SDK POST handler](https://github.com/modelcontextprotocol/csharp-sdk/blob/v2.4.1/src/ModelContextProtocol.AspNetCore/StreamableHttpHandler.cs#L59-L86), [SDK JSON reader call](https://github.com/modelcontextprotocol/csharp-sdk/blob/v2.4.1/src/ModelContextProtocol.AspNetCore/StreamableHttpHandler.cs#L637-L641), [ASP.NET Core encoding lookup](https://github.com/dotnet/aspnetcore/blob/v10.0.0/src/Http/Http.Extensions/src/HttpRequestJsonExtensions.cs#L376-L392), [Program.cs:14](../../src/HT.Ui/Program.cs#L14), [ASP.NET Core error handling](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling?view=aspnetcore-10.0#developer-exception-page)
- **Reasoning** The design names an error boundary, but its specified actions and cases are rewriting SDK-written JSON and mapping tool errors. A failure that throws before writing a response needs a separate sanitized fallback. Define coverage for exceptions during MCP authentication and dispatch, including one pre-dispatch test for an unsupported charset and a Development-mode check that the Authorization header and submitted values are absent from the response, logs and telemetry.
- **Continues** Pass 1 MAJOR-2

### MAJOR-2 — Ended goal history omits the count unit

- **Where** [data-model.md:33](data-model.md#L33), [contracts/mcp.md:34–42](contracts/mcp.md#L34-L42)
- **Against** [F014 FR-023](spec.md#L226) requires count units in the personal reads, including goal history under [FR-013](spec.md#L211). [F009 FR-001–002](../009-goal-changes/spec.md#L574-L584) allow the target unit to change in a new settings version. The [legacy ended-attempt name](../../src/HT.Application/Reports/EndedAttemptView.cs#L14-L19) uses an explicit goal name when there is one, and the new contract exposes the own goal name and habit name separately.
- **Reasoning** The `list_goal_history` item carries identity, dates, outcome and figures. Its identity has no unit, and its figures only give the streak unit. For an ended count goal with an explicit name such as “Evening reading,” the client cannot recover the unit from the remaining data. Carry the applicable count unit through the Application and wire rows and specify which retained settings version supplies it, including for ended attempts with earlier versions.
- **Continues** new

### MINOR-1 — Nullable output fields have conflicting presence rules

- **Where** [contracts/mcp.md:28–44](contracts/mcp.md#L28-L44)
- **Against** [F014 HP-007](spec.md#L246) requires machine-readable unavailable values, and [planning requirements](spec.md#L287-L290) call for exact schemas. The same contract paragraph exempts nullable fields from being required while also saying they are present with JSON null. The result conventions specify an explicit null consistency percentage for N/A. [contracts/mcp.md:51](contracts/mcp.md#L51)
- **Reasoning** A serializer, a JSON Schema and a parity test can implement different rules for `ownGoalName`, `currentResult`, `lastDate` and `percent` from the current wording. Specify which keys always appear with a nullable value and reserve omission for conditional fields such as below-threshold contributor counts.
- **Continues** Pass 1 MINOR-2

### MINOR-2 — Tool arguments and JSON-RPC envelope errors are conflated

- **Where** [contracts/mcp.md:53](contracts/mcp.md#L53), [research.md:13](research.md#L13), [quickstart.md:25](quickstart.md#L25)
- **Against** [F014 HP-005](spec.md#L244) requires protocol-appropriate errors. Both protocol versions distinguish a malformed `CallToolRequest` from a valid call with invalid tool arguments, with wrongly formatted dates given as a tool execution error reported with `isError: true`. [MCP 2025-11-25 error handling](https://modelcontextprotocol.io/specification/2025-11-25/server/tools#error-handling), [MCP 2026-07-28 error handling](https://modelcontextprotocol.io/specification/2026-07-28/server/tools#error-handling)
- **Reasoning** The contract gives protocol errors to malformed “JSON-RPC/input shape” and reserves tool errors for Application validation. That leaves a valid call to `list_evaluation_results` with a date that fails host binding open to either response. Spell out that a malformed call envelope or unknown tool uses a sanitized JSON-RPC error, and invalid tool arguments in a valid call use a sanitized tool error even when validation happens before Application dispatch.
- **Continues** new

## Summary

**2 MAJOR, 2 MINOR.** Six first-pass findings are resolved and two are partly resolved. This pass verified planning artifacts, repository source and upstream references. Runtime behavior and real-client compatibility remain unverified.
