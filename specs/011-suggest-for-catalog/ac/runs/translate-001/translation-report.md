# Translation report — F011 / translate-001

## Build

success, 1 attempt, no remaining errors (`dotnet build tests/HT.AcceptanceTests/HT.AcceptanceTests.csproj -p:AcRefMode=true -nologo -v q`: 0 warnings, 0 errors).

Feature file: `tests/HT.AcceptanceTests/Features/F011/suggest-for-catalog.feature`.

## Items

| AC id | Status (translated / issue) | Scenario name |
|---|---|---|
| AC-001 | translated | Suggesting a custom habit succeeds and leaves the habit unchanged |
| AC-002 | translated | The queue entry carries the copy, the message and the date |
| AC-003 | translated | A missing, empty or blank message sends the suggestion with no message |
| AC-004 | translated | The message is sent trimmed |
| AC-005 | translated | A message of 500 characters after trimming is sent, one of 501 is refused |
| AC-006 | translated | A custom habit with a waiting suggestion cannot be suggested again |
| AC-007 | translated | A custom habit that was never suggested has no suggestion state |
| AC-008 | translated | After a decision the habit can be suggested again with its current fields, and the latest decision gives the state |
| AC-009 | translated | Another user's custom habit, a catalog habit or an unknown identifier cannot be suggested |
| AC-010 | translated | An administrator and an anonymous visitor cannot suggest |
| AC-011 | translated | Suggesting checks in the order of FR-007 |
| AC-012 | translated | A custom habit used by a goal can be suggested, and its goal stays on it |
| AC-013 | translated | The queue lists waiting suggestions oldest first, with their fields |
| AC-014 | translated | Two suggestions with the same date are listed in the order they were sent |
| AC-015 | translated | Reading a waiting suggestion gives the sender's account name or email and nothing else of the account |
| AC-016 | translated | The sender is the account name at the read |
| AC-017 | translated | A decided suggestion leaves the queue and is listed in the history |
| AC-018 | translated | Editing the custom habit does not change a suggestion already sent |
| AC-019 | translated | Deleting the custom habit while its suggestion waits deletes the suggestion |
| AC-020 | translated | A registered user and an anonymous visitor cannot list or read the queue |
| AC-021 | translated | Reading an identifier that belongs to no waiting suggestion is refused |
| AC-022 | translated | The history lists decided suggestions latest decision first, with their fields, sender, message, dates, decision and reason |
| AC-023 | translated | A decided suggestion stays in the history, unchanged, when its custom habit is edited and deleted |
| AC-024 | translated | Deleting a habit with a decided and a waiting suggestion keeps only the decided one |
| AC-025 | translated | A registered user and an anonymous visitor cannot list the history |
| AC-026 | translated | Approve and publish creates a Published catalog habit with the edited fields |
| AC-027 | translated | Approval leaves the suggester's custom habit and goal unchanged and private |
| AC-028 | translated | The new catalog habit shows nothing about who suggested it and has no goals |
| AC-029 | translated | Approval does not make the suggester's custom-habit goal count in the community figures |
| AC-030 | translated | Save as draft creates a Draft catalog habit outside the public catalog |
| AC-031 | translated | Reject creates no catalog habit and shows "Not accepted" with the reason |
| AC-032 | issue | — |
| AC-033 | translated | Approve and Save as draft refuse a name that a catalog habit in any state has, ignoring case |
| AC-034 | translated | Approve and Save as draft apply the catalog field checks, one result in their order |
| AC-035 | translated | Approve and publish keeps 5 suggested starting goals in order, with the marked one |
| AC-036 | translated | A Draft from Save as draft can be published later, and the suggestion state stays "Accepted" |
| AC-037 | translated | Later edits of the catalog habit or the custom habit do not change the other |
| AC-038 | translated | Deciding a suggestion that is no longer waiting is refused and changes nothing |
| AC-039 | translated | A registered user and an anonymous visitor cannot decide, and nothing changes |
| AC-040 | translated | Deciding checks in the order of FR-016 |
| AC-041 | translated | The same idea from two users: approving one makes the other meet the name refusal unless renamed |
| AC-042 | translated | A waiting or rejected suggestion is in no catalog result |
| AC-043 | translated | Another registered user sees nothing of a suggestion |
| AC-044 | translated | A history entry carries no private data of the sender beyond the exception |
| AC-045 | translated | The custom-habit use cases still refuse an administrator for a suggested habit |
| AC-046 | translated | Demo suggestion loading creates `demo16@example.com` to `demo18@example.com` and names nothing else in its results |
| AC-047 | translated | The demo queue holds exactly the three waiting demo suggestions, oldest first |
| AC-048 | translated | The demo history holds exactly the three decided demo suggestions, latest decision first |
| AC-049 | translated | The demo catalog has "Stretch breaks" Published and "Plant care" as a Draft, and nothing of the other demo habits |
| AC-050 | translated | The demo accounts' custom habits show every suggestion state |
| AC-051 | translated | Running demo suggestion loading again adds and changes nothing |
| AC-052 | translated | An existing demo account is left unchanged and the other two are still created |
| AC-053 | translated | A taken catalog habit name stops that demo account entirely |
| AC-054 | translated | A missing or weak demo password creates nothing |
| AC-055 | translated | The earlier demo accounts have no suggestion |

## Issues

| AC id | Kind | Problem | Suggested fix for the acceptance criteria | Scope (item / global) |
|---|---|---|---|---|
| AC-032 | can't be expressed as Given / When / Then without dropping or adding an assertion | The line under the Examples table, "In row 05 the queue still lists `Cold showerX032R05`.", is an extra check for row 05 only. A Scenario Outline runs the same steps for every row, so a check for one row can't be expressed. Leaving it out drops the check. Adding a queue step for every row would mean guessing what rows 01–04 expect, which the item doesn't state. | Add the step "And the item's administrator lists the queue: <queue>" and a `queue` column: rows 01–04 "it does not list `Cold showerX032R<n>`" (with the row's suffix), row 05 "it lists `Cold showerX032R05`". Then delete the line under the table. | item |

## Interpretations

- All items: removed the leading "- " from each step line, kept the step keywords (Given / When / Then / And) as written, and indented to Gherkin layout. Each item heading `AC-NNN (refs) Title` became the tags `@AC-NNN` plus one tag per reference, and its title became the scenario name. The `Feature:` line has the tag `@F011` and the title "Suggest for catalog" (spec title).
- Items with an `Examples:` table (AC-003, 005, 008, 009, 010, 011, 015, 017, 020, 021, 025, 031, 033, 034, 038, 039, 040, 042, 045, 052, 053, 054): written as `Scenario Outline` with the same `Examples` table. Placeholders and cell values are copied as written; only the column alignment changed.
- AC-008, AC-037, AC-041: the last step, which starts "And when at …" and does a further action plus its check, is kept word for word as one `And` step. It was not split into a separate When/Then.
- AC-028: the last step (unpublishing "without confirming, which unpublishes it at once (no goal uses it)") is kept word for word as one `And` step.
- AC-055: the last step ("And the administrator `admin-X055@example.com` reads each waiting suggestion … and lists the history: …") is kept word for word as one `And` step.
- AC-021, AC-042: the Examples value "nothing else happened" fills the `And <before>` Given step, as written.
- AC-029: the explanation line under the item ("12 daily results … would be in "90%+" (SPEC §7.2).") is kept as a Gherkin comment (`#`) after the steps, not as description text. It states no step or check of its own.
- AC-039: the line under the table that defines "the starting values" is kept as a Gherkin comment (`#`) under the `Scenario Outline` line. It repeats the conventions' definition of the review form's starting values and adds no step.
