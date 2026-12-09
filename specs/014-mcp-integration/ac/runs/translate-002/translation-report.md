# Translation report — F014 / translate-002

## Build

success, 1 attempt, no remaining errors (0 warnings, 0 errors).

Feature file: `tests/HT.AcceptanceTests/Features/F014/mcp-integration.feature`

## Items

| AC id | Status (translated / issue) | Scenario name |
|---|---|---|
| AC-001 | translated | Generating a token issues a 30-day credential for the acting user |
| AC-002 | translated | Token status shows issuance and expiry without the secret |
| AC-003 | translated | Regenerating returns a new secret once and invalidates the previous token |
| AC-004 | translated | Revoking a token stops it authenticating |
| AC-005 | translated | Generating again while a token is valid leaves only the newest token valid |
| AC-006 | translated | A token is valid up to, but not at, its expiration instant |
| AC-007 | translated | Missing, malformed and unknown tokens authenticate nobody |
| AC-008 | translated | Deactivation invalidates the token and reactivation does not restore it |
| AC-009 | translated | Anonymous visitors, administrators and deactivated users cannot manage tokens |
| AC-010 | translated | Status and revocation without a valid token |
| AC-011 | translated | Validation returns the account the token was issued to |
| AC-012 | translated | Token management affects only the acting user's own token |
| AC-013 | translated | A password change revokes the token |
| AC-014 | translated | Current goals contain the goals that have not ended, with their schedule, target, progress and report figures |
| AC-015 | translated | A future start date or an active pause does not end a goal |
| AC-016 | translated | A goal's results in a range carry their states at the supplied time |
| AC-017 | translated | A state filter returns only results in that state |
| AC-018 | translated | A Pending result becomes Missed when its grace period ends |
| AC-019 | translated | A user without goals, or a range without results, gets successful empty results |
| AC-020 | translated | A weekly period overlapping the range is returned and evaluated whole |
| AC-021 | translated | Another user's goal and an unknown goal give the same not-found result |
| AC-022 | translated | An invalid range or state filter in a results read is a validation failure |
| AC-023 | translated | Personal reads refuse anonymous visitors, administrators and deactivated users |
| AC-024 | translated | Personal reads return no notes or reasons |
| AC-025 | translated | Goal attempts show each attempt's outcome, dates and own figures, without the ending note |
| AC-026 | translated | An attempt's results use the settings version in effect for each date |
| AC-027 | translated | Range consistency counts Met results out of final results |
| AC-028 | translated | Range consistency without final results is N/A |
| AC-029 | translated | A correction is reflected on the next read |
| AC-030 | translated | Attempt reports are not merged and streaks carry their unit |
| AC-031 | translated | Attempt reads of another user's goal or a wrong attempt are not found |
| AC-032 | translated | The own-goals read covers each goal's latest attempt plus ended attempts' Pending results |
| AC-033 | translated | A gap between attempts contains no results |
| AC-034 | translated | A goal-scoped read covers the latest attempt only |
| AC-035 | translated | An earlier attempt's range figures are read by attempt |
| AC-036 | translated | An invalid range in a range consistency request is a validation failure |
| AC-037 | translated | The goal history lists ended attempts with outcome, dates and figures, without ending notes |
| AC-038 | translated | The Excused and Paused state filters return results in those states |
| AC-039 | translated | Range consistency treats an overlapping weekly period as a whole |
| AC-040 | translated | After expiry, status is no valid token and revocation still succeeds |
| AC-041 | translated | Goal-specific reads of another user's goal give the not-found result |
| AC-042 | translated | Reads without a goal identifier return only the acting user's own data |
| AC-043 | translated | Expiry counts 30 elapsed days, also across a clock change in the account's time zone |
| AC-044 | translated | Personal reads return the goal's own name, its habit name and its unit, for catalog and custom habits |

## Issues

No issues.

## Interpretations

- All items: the leading `- ` bullet markers were removed and each line became a Gherkin step with its keyword (`Given` / `When` / `Then` / `And`). The item heading became the scenario name. The id and traceability references became tags (`AC-001 (FR-001; FR-002; US1-AS1)` → `@AC-001 @FR-001 @FR-002 @US1-AS1`). The `Feature:` line has the tag `@F014` and the spec title "Personal AI assistant integration (MCP)".
- All items: the shared conventions at the top of acceptance.md (accounts, per-item and per-row emails, goal defaults, secrets, default instants) were not copied into the feature file as steps or description. The step definitions apply them. No item's step text was changed to restate them.
- AC-006, AC-007, AC-009, AC-017, AC-018, AC-019, AC-021, AC-022, AC-023, AC-027, AC-028, AC-031, AC-032, AC-033, AC-036, AC-038, AC-039, AC-041, AC-042, AC-043: each `Examples:` table became a `Scenario Outline` with an indented `Examples:` table. The Markdown separator row `|---|` was dropped, and cell values were copied verbatim, including backticks, quotes and the words "none" and "none (a successful empty result)".
- AC-008, AC-010, AC-012, AC-013, AC-024, AC-030, AC-032, AC-040, AC-044: the item's several When/Then groups were kept in order inside one scenario.
- AC-014, AC-032: the nested goal bullets under the `Given ... has these goals:` step became a one-column data table with the header `goal`. Each row is the bullet text, verbatim.
- AC-037: the nested ended-attempt bullets under the `Then exactly three ended attempts are returned, in this order (...)` step became a one-column data table with the header `ended attempt`. The rows keep the bullet order, and the text is verbatim.
- AC-022: the `filter` value `none` was kept verbatim. The rows with `none` expect range outcomes, including "a successful result", so the only meaning that fits is "no state filter given".
- AC-029: the Given step that states the range consistency before the correction (50% (1 of 2)) was kept as a Given, verbatim. It is a precondition the item states.
- AC-043: the trailing `And` step reads token status at its own stated instant (2026-03-10T09:00:00Z), as the conventions allow ("unless it gives its own"). It was kept verbatim.
- Golden samples: no item names a golden sample. The folder `tests/HT.AcceptanceTests/Samples/F014/` does not exist, and no item needs it.
