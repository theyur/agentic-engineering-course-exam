# F014 MCP and Profile contracts

## Endpoint

- HTTPS `/mcp` on the existing app. Streamable HTTP and SDK negotiation, with stateless request handling and no legacy SSE endpoint.
- Every mapped transport request uses exactly one `Authorization: Bearer <token>` header. Missing or invalid credentials receive HTTP 401 with a Bearer challenge. A supplied untrusted Origin receives HTTP 403. Use the configured `Mcp:PublicOrigin` for origin validation and the Profile URL. Native clients can omit Origin. The local setting is the loopback HTTPS launch URL. Azure uses the configured public app origin. Browser cookies and URL credentials confer no MCP access.
- The transport derives the acting user and supplied UTC time from the authenticated request. A credential remains subject to validation on every call from the same configured client. Keep the developer exception page and browser status and exception re-execution off the MCP route. Install its sanitized exception boundary before authentication and dispatch, including in Development. An unsupported POST media type or non-UTF-8 charset receives fixed HTTP 415. Unexpected pre-response faults receive a generic HTTP 500. After the response starts, terminate a failed stream without diagnostic content. Preserve request cancellation. Limit authenticated POSTs to 60 per account per minute per instance before SDK dispatch, with no queue and HTTP 429 plus Retry-After on rejection. Omit request and result values from logs and telemetry.

## Tool inputs and results

Expose exactly the allowlisted read tools below with descriptions and SDK-generated or explicit JSON Schemas. Use typed ID wrappers in Application. On the wire, goal and habit IDs are opaque strings in the existing identifier format, attempt numbers are positive integers, and dates are ISO 8601 `YYYY-MM-DD`. Instants are ISO 8601 timestamps with offsets. The host rejects extra arguments, including any account identifier. The tools advertise read-only behavior.

| Tool | Arguments | Successful structured content |
|---|---|---|
| `list_current_goals` | None | `goals` array of current goal views |
| `list_goal_history` | None | `attempts` array of ended-attempt history views |
| `list_goal_attempts` | `goalId` | `attempts` array for the selected goal |
| `list_evaluation_results` | `scope` (`ownGoals`, `goal`, or `attempt`), `from`, `through`, optional `state`, and the scope IDs below | `results` array of commitments and evaluation periods |
| `get_personal_report` | `goalId`, optional `attemptNumber` | Report for the goal's latest attempt or the specified attempt |
| `get_range_consistency` | `goalId`, optional `attemptNumber`, `from`, `through` | Consistency for the selected range and attempt |
| `browse_catalog` | Optional `search` (string), `category` (Body, Mind, Health, Money, Home, Other) and `intent` (Build, Reduce) | `habits` array of public catalog summaries |
| `get_catalog_habit` | `habitId` | Public published catalog details |
| `get_consistency_bands` | None | Public bands with labels, counts and names per band |
| `get_catalog_habit_performance` | Optional `habitId` | Public performance for the named published habit, or `habits` array for the community browse view when no ID is supplied |

For `list_evaluation_results`, own goals takes neither ID, goal takes `goalId` only, and attempt takes both `goalId` and `attemptNumber`. The exact state values are Upcoming, Due, Pending, Met, Failed, Missed, Excused and Paused. Range clauses and response fields follow the [data model](../data-model.md).

### Structured output fields

Field names use lower camel case. Every listed key is required unless explicitly conditional. A nullable key is still required and contains JSON null when its value is unavailable. Dates and instants use the formats above, enums use their named values, integers stay numeric, and list wrappers always contain arrays. Additional properties are rejected in inputs. Optional input fields may be omitted. Reject a supplied null for an ID, scope, date or enum.

| Object | Fields |
|---|---|
| Goal identity (inline) | `goalId`, nullable `ownGoalName`, `habitName` |
| Target | `direction`, `measurement`, nullable integer `amount`, nullable `countUnit`, nullable `durationUnit`. Yes/no target uses `direction` and `measurement`; it has no numeric amount. |
| Schedule | `kind`, `days` (array of weekday names in calendar order), nullable integer `times`, nullable `period`. Use an empty `days` array for a period-based schedule. |
| Progress | `kind`, nullable integer `value`, integer `of`, `unit`. Keep the existing ProgressKind and amounts (duration progress in minutes, qualifying-record progress in records, yes/no commitment values 0/1). Provide the applicable count unit for count amounts. |
| Figures | `consistency` with integer `metCount`, integer `finalCount` and nullable integer `percent`; `streaks` with integer `current`, integer `longest` and `unit` (commitments, days or weeks). |
| Evaluation result | Goal identity, integer `attemptNumber`, `kind` (Commitment or EvaluationPeriod), `firstDate`, `lastDate`, `startsAt`, `endsAt`, nullable `graceEndsAt`, `target`, `progress`, `state`. For commitments the two dates match. `graceEndsAt` contains the deadline for Due or Pending results and is JSON null for all other states. |
| Current goal | Goal identity, integer `attemptNumber`, `schedule`, `target`, nullable `currentResult` (evaluation result), `figures`. Select the scheduled entry containing the latest attempt's current date whose calendar window is open at the supplied instant. Keep the entry's evaluated state, including Paused or Excused. Return JSON null when no entry is open for that date, including before the goal starts and on an unscheduled day. |
| Ended history item | Goal identity, integer `attemptNumber`, string `attemptName`, `startDate`, `lastDate`, `endingDate`, `outcome`, boolean `isLatest`, nullable `countUnit`, `figures`. `isLatest` compares this item with the goal's actual latest attempt, including an active attempt absent from ended history. Resolve the unit from the version at that attempt's last date, or its first version if it ended before its first evaluation date. |
| Goal attempt | Goal identity, integer `attemptNumber`, string `attemptName`, `startDate`, boolean `isLatest`, nullable `lastDate`, nullable `endingDate`, nullable `outcome`, `schedule`, `target`, `figures`. |
| Personal report | Goal identity, integer `attemptNumber`, `schedule`, `target`, `figures`, `recentResults` and `trend`. Recent results contain `results` (entries with `firstDate`, `lastDate`, `state`, `progress`) and integer `counts` keyed by state. Include `Pending`, `Met`, `Failed` and `Missed` keys even at zero. Include `Excused` and `Paused` only when their count in `results` is positive. Omit `Upcoming` and `Due`. Trend contains `kind`, `span`, integer `target`, nullable `targetUnit`, integer `maxBars` and `bars` (`firstDate`, `lastDate`, nullable integer `value`, integer `target`, `unit`, nullable `mark`). Each bar's `unit` labels its own amount and target, even if the value is null. For grouped yes/no commitment weeks, use records. `targetUnit` is the unit of the same bar that supplies the existing trend reference target, or null when the existing target is the zero fallback with no supplying bar. Preserve existing report ordering, selection, amounts, scope and limits. |
| Range consistency | Goal identity, integer `attemptNumber`, `from`, `through`, nullable `countUnit`, `consistency`. For a range with differing version units, leave `countUnit` null and expose each unit in the corresponding evaluation result. |
| Catalog summary and details | `habitId`, `name`, `category`, `intent`, `icon`, nullable `description`, nullable `markedSuggestedStartingGoal`. Details add `suggestedStartingGoals` in existing position order. A suggestion has integer `position`, boolean `isMarked`, `target`, `schedule`, `text` and `kind`. |
| Consistency Bands | `bands` (each with `band`, `label`, integer `count`, and `names` in existing order), integer `participants`. |
| Catalog habit performance | `habitId`, `habitName`, boolean `isSufficient`, `bandText`, `contributorsText`. Include `band` and integer `contributors` only when sufficient. |

Attempt names in both lists use the [F009 naming rule described in the data model](../data-model.md#personal-application-read-views). The same attempt has the same display name in both lists for the same input facts and time. `ownGoalName` and `habitName` remain separate fields.

### Result and error conventions

- Return structured data with explicit named fields and units. Use the typed state/outcome names and make nullable fields explicit where they convey N/A. A successful list with no matching items contains an empty array. No final results is `metCount: 0`, `finalCount: 0`, `percent: null`, displayed as “N/A”. A non-null percentage is a whole integer rounded down. Return current and longest streak values with the applicable unit for full reports.
- A below-threshold performance item returns an explicit insufficient-data outcome and the existing message “Insufficient community data”. Omit aggregate, band and exact contributor count in that case. Return a visible performance item's existing band and contributor count. Public bands carry only the existing grouped public names and counts, with no individual ranks, figures or identity keys. Public catalog details omit fields for the caller's goals or tracked counts even if the web DTO leaves them null.
- Unknown tools, unsupported methods and malformed JSON-RPC call envelopes receive sanitized protocol errors. Invalid tool arguments inside a valid call receive a sanitized tool result with `isError: true`, including wrong argument types or dates rejected by the host before Application dispatch. Cover SDK transport failures before tool dispatch, including malformed JSON and invalid version headers or metadata, as well as tool dispatch. Preserve HTTP status, JSON-RPC error code, safe request correlation and protocol-required negotiation fields. Use fixed messages and prevent raw bearer values from appearing in any reflected data. Application validation and not-found outcomes also use `isError: true`. Use “Choose a range of 1 to 366 days.” for invalid ranges, “Choose a valid evaluation state.” for an unsupported state, and the existing goal/attempt not-found messages for unknown or out-of-owner identifiers. Preserve existing safe authorization messages for Application-level refusals. No tool result or error echoes source text or arbitrary submitted values.

## Profile and Privacy

- Profile token management uses the existing signed-in website, antiforgery and registered-user authorization. Show status and, while valid, issuance and expiry. Generating or replacing returns a one-time copyable secret with a warning. Send the issuance response with `Cache-Control: no-store`; the subsequent page view returns status. Revoke returns the no-valid-token status. Keep secret values out of URLs, persistent browser state and the copyable setup examples.
- Display the current usable endpoint, placeholder-only setup for all three clients, and how to update a client after replacement. Explain one valid token, 30-day expiry, revocation and keeping the token secret. The hosted demo note explains refresh invalidation and the effect of using the same demo account.
- Profile and Privacy explain read-only access, included goal and habit names (including custom habit names), units, results, amounts and figures, excluded notes and reasons, cloud-provider transmission, and the limits of local inference as a privacy guarantee. The Privacy wording sits alongside the existing catalog-suggestion exception. Use the existing design previews and accessible feedback patterns.