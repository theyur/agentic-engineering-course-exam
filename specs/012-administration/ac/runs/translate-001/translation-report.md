# Translation report — F012 / translate-001

## Build

success, 1 attempt, no remaining errors (`dotnet build tests/HT.AcceptanceTests/HT.AcceptanceTests.csproj -p:AcRefMode=true -nologo -v q`: 0 warnings, 0 errors).

Feature file: `tests/HT.AcceptanceTests/Features/F012/administration.feature`.

## Items

| AC id | Status (translated / issue) | Scenario name |
|---|---|---|
| AC-001 | translated | Sent feedback is listed for an administrator with its time in the administrator's time zone |
| AC-002 | translated | Each of the four topics can be sent |
| AC-003 | translated | Feedback without a topic or with a topic not in the list is refused |
| AC-004 | translated | An empty message or one of only spaces is refused |
| AC-005 | translated | A message of 1000 characters after trimming is sent, one of 1001 is refused |
| AC-006 | translated | The message is stored trimmed |
| AC-007 | translated | The anonymous visitor cannot send feedback |
| AC-008 | translated | An administrator cannot send feedback |
| AC-009 | translated | The topic is checked before the message |
| AC-010 | translated | Feedback carries nothing of the sender's private data |
| AC-011 | translated | The sender cannot list or read their own feedback |
| AC-012 | translated | Open feedback is listed newest first |
| AC-013 | translated | A resolved item leaves the Open list and is in Resolved and All |
| AC-014 | translated | A reopened item is back in the Open list |
| AC-015 | translated | Resolving a resolved item or reopening an open one changes nothing |
| AC-016 | translated | A saved note is read with the full message, also by another administrator |
| AC-017 | translated | Saving an empty note removes it |
| AC-018 | translated | A note of 500 characters after trimming is saved, one of 501 is refused |
| AC-019 | translated | The search matches the message and the sender email, ignoring case |
| AC-020 | translated | The search matches the topic |
| AC-021 | translated | A search of only spaces is ignored |
| AC-022 | translated | The filter is Open when none is given |
| AC-023 | translated | A registered user cannot review feedback |
| AC-024 | translated | The anonymous visitor cannot review feedback |
| AC-025 | translated | A deactivated registered user gets the deactivated refusal before the administrator check |
| AC-026 | translated | An unknown feedback identifier is refused |
| AC-027 | translated | The signed-in, deactivated and administrator checks come before the unknown identifier |
| AC-028 | translated | Deactivating an account stores the date and the trimmed reason |
| AC-029 | translated | The correct password of a deactivated account gives the deactivated notice |
| AC-030 | translated | A wrong password of a deactivated account gives the usual text |
| AC-031 | translated | During a sign-in block the correct password of a deactivated account gives the usual text |
| AC-032 | translated | The correct password of a deactivated account resets the failure count |
| AC-033 | translated | After reactivation the account signs in with the same password |
| AC-034 | translated | A deactivated acting user is refused by every reading use case |
| AC-035 | translated | A deactivated acting user is refused by every changing use case, and nothing changes |
| AC-036 | translated | The deactivated refusal comes right after the signed-in check |
| AC-037 | translated | Reactivating restores the account with all its data unchanged |
| AC-038 | translated | The reason must have 1 to 500 characters after trimming |
| AC-039 | translated | Deactivating a deactivated account or reactivating an active one changes nothing |
| AC-040 | translated | An administrator account cannot be deactivated |
| AC-041 | translated | The administrator and state checks come before the reason checks |
| AC-042 | translated | A registered user cannot manage accounts |
| AC-043 | translated | The anonymous visitor cannot manage accounts |
| AC-044 | translated | An unknown account identifier is refused |
| AC-045 | translated | The signed-in, deactivated and administrator checks come before the unknown account |
| AC-046 | translated | Accounts are listed in email order and filtered by state; the search ignores case |
| AC-047 | translated | A search of only spaces is ignored and the filter alone applies |
| AC-048 | translated | Administrators are never listed |
| AC-049 | translated | A row gives the public display name and community state, and nothing private |
| AC-050 | translated | The search on the public display name matches only the names the list shows |
| AC-051 | translated | The registration month is taken in the account's own time zone |
| AC-052 | translated | The deactivation date is taken in the administrator's time zone |
| AC-053 | translated | Reactivating clears the deactivation date and reason |
| AC-054 | translated | A deactivated account's waiting suggestion and feedback stay with the administrators |
| AC-055 | translated | Active accounts work as before while another account is deactivated |
| AC-056 | translated | A deactivated participant leaves the bands and the band summary on the next read |
| AC-057 | translated | A deactivated contributor no longer counts towards a catalog habit's minimum |
| AC-058 | translated | A reactivated participant is back in its band, with participation still on |
| AC-059 | translated | A deactivated account's public display name stays reserved |
| AC-060 | translated | A deactivated participant is in no band even though its participation stays on |
| AC-061 | translated | Demo administration loading creates the four demo accounts |
| AC-062 | translated | The demo accounts are listed with their state, month and community state |
| AC-063 | translated | The demo feedback is exactly the four items of FR-050 |
| AC-064 | translated | Running demo administration loading again changes nothing |
| AC-065 | translated | The Open count follows resolving and sending |
| AC-066 | translated | The deactivated demo account gets the deactivated notice |
| AC-067 | translated | The demo administration accounts take no part in the community views |
| AC-068 | translated | A reactivated contributor counts towards a catalog habit's performance again |
| AC-069 | translated | A deactivated sender's waiting suggestion can still be decided and stays in the history |
| AC-070 | translated | Administrator creation with a deactivated registered user's email changes nothing |
| AC-071 | translated | The active demo administration accounts have the demo time zone and no name, goals or custom habits |

## Issues

No issues.

## Interpretations

- All items: the leading `- ` list markers became Gherkin steps with the same keyword (`Given` / `And` / `When` / `Then`), indented under the scenario; step text, backticks, double quotes, `×N` notation and the minus sign `−` are copied verbatim. The item heading text (after id and traceability) became the scenario name; the id and each traceability reference became scenario tags (`AC-001 (FR-001; FR-010; US1-AS1)` → `@AC-001 @FR-001 @FR-010 @US1-AS1`). The feature is titled "Administration" (spec title) and tagged `@F012`.
- Items with an `Examples:` table (AC-002 to AC-005, AC-007, AC-008, AC-011, AC-015, AC-018, AC-023 to AC-027, AC-029, AC-034, AC-035, AC-038 to AC-045, AC-065, AC-071): written as `Scenario Outline` with an indented `Examples:` block; the Markdown separator row `|---|---|` was removed (Gherkin would read it as a data row). The column `n` is kept in every table, also where no step uses `<n>` (AC-007).
- AC-063: the Markdown table after the `Then` step became a Gherkin data table attached to that `Then` step (separator row removed); the two following `And` steps stay after it.
- AC-032: the explanatory sentence after the steps ("Without the reset, ...") is kept verbatim as a `#` comment, so it is not read as a step or description.
- AC-051: the explanatory sentence after the steps ("At 2026-10-31T12:30:00Z it is ...") is kept verbatim as a `#` comment.
- Golden samples: no item names a golden sample, so none were checked (the folder `tests/HT.AcceptanceTests/Samples/F012/` does not exist).
