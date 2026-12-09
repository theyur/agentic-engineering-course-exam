# F014 MCP and Profile contracts

## Endpoint

- HTTPS `/mcp` on the existing app. Streamable HTTP and SDK negotiation, with stateless request handling and no legacy SSE endpoint.
- Every mapped transport request uses exactly one `Authorization: Bearer <token>` header. Missing or invalid credentials receive HTTP 401 with a Bearer challenge. A supplied untrusted Origin receives HTTP 403. Use the configured public HTTPS origin and the development loopback HTTPS origin for origin validation. Browser cookies and URL credentials confer no MCP access.
- The transport derives the acting user and supplied UTC time from the authenticated request. A credential remains subject to validation on every call from the same configured client. Keep browser status and exception re-execution off the MCP route. Return sanitized protocol or HTTP errors and omit request and result values from logs.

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
| `browse_catalog` | Optional published catalog search, category and intent filters as in F002 | `habits` array of public catalog summaries |
| `get_catalog_habit` | `habitId` | Public published catalog details |
| `get_consistency_bands` | None | Public bands with labels, counts and names per band |
| `get_catalog_habit_performance` | Optional `habitId` | Public performance for the named published habit, or `habits` array for the community browse view when no ID is supplied |

For `list_evaluation_results`, own goals takes neither ID, goal takes `goalId` only, and attempt takes both `goalId` and `attemptNumber`. The exact state values are Upcoming, Due, Pending, Met, Failed, Missed, Excused and Paused. Range clauses and response fields follow the [data model](../data-model.md).

### Result and error conventions

- Return structured data with explicit named fields and units. Use the typed state/outcome names and make nullable fields explicit where they convey N/A. A successful list with no matching items contains an empty array. No final results is `metCount: 0`, `finalCount: 0`, `percent: null`, displayed as “N/A”. A non-null percentage is a whole integer rounded down. Return current and longest streak values with the applicable unit for full reports.
- A below-threshold performance item returns an explicit insufficient-data outcome and the existing message “Insufficient community data”. Omit aggregate, band and exact contributor count in that case. Return a visible performance item's existing band and contributor count. Public bands carry only the existing grouped public names and counts, with no individual ranks, figures or identity keys. Public catalog details omit fields for the caller's goals or tracked counts even if the web DTO leaves them null.
- Unknown tools, unsupported methods and malformed JSON-RPC/input shape receive SDK protocol errors. Application validation and not-found outcomes are tool errors (`isError: true`). Use “Choose a range of 1 to 366 days.” for invalid ranges, “Choose a valid evaluation state.” for an unsupported state, and the existing goal/attempt not-found messages for unknown or out-of-owner identifiers. Preserve existing safe authorization messages for Application-level refusals. No tool result or error echoes source text or arbitrary submitted values.

## Profile and Privacy

- Profile token management uses the existing signed-in website, antiforgery and registered-user authorization. Show status and, while valid, issuance and expiry. Generating or replacing returns a one-time copyable secret with a warning. Send the issuance response with `Cache-Control: no-store`; the subsequent page view returns status. Revoke returns the no-valid-token status. Keep secret values out of URLs, persistent browser state and the copyable setup examples.
- Display the current usable endpoint, placeholder-only setup for all three clients, and how to update a client after replacement. Explain one valid token, 30-day expiry, revocation and keeping the token secret. The hosted demo note explains refresh invalidation and the effect of using the same demo account.
- Profile and Privacy explain read-only access, included goal and habit names (including custom habit names), units, results, amounts and figures, excluded notes and reasons, cloud-provider transmission, and the limits of local inference as a privacy guarantee. The Privacy wording sits alongside the existing catalog-suggestion exception. Use the existing design previews and accessible feedback patterns.