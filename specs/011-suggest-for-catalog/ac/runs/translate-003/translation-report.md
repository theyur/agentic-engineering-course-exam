# Translation report — F011 / translate-003

## Build

success, 1 attempt, no remaining errors.

Feature file: `tests/HT.AcceptanceTests/Features/F011/suggest-for-catalog.feature`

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
| AC-008 | translated | After a decision the habit can be suggested again with its current fields |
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
| AC-028 | translated | The new catalog habit shows nothing about who suggested it |
| AC-029 | translated | Approval does not make the suggester's custom-habit goal count in the community figures |
| AC-030 | translated | Save as draft creates a Draft catalog habit outside the public catalog |
| AC-031 | translated | Reject creates no catalog habit and shows "Not accepted" with the reason |
| AC-032 | translated | The reason is trimmed, a blank one means none, and one of 501 characters is refused |
| AC-033 | translated | Approve and Save as draft refuse a name that a catalog habit in any state has, ignoring case |
| AC-034 | translated | Approve and Save as draft apply the catalog field checks, one result in their order |
| AC-035 | translated | Approve and publish keeps 5 suggested starting goals in order, with the marked one |
| AC-036 | translated | A Draft from Save as draft can be published later, and the suggestion state stays "Accepted" |
| AC-037 | translated | Later edits of the catalog habit or the custom habit do not change the other |
| AC-038 | translated | Deciding a suggestion that is no longer waiting is refused and changes nothing |
| AC-039 | translated | A registered user and an anonymous visitor cannot decide, and nothing changes |
| AC-040 | translated | Deciding checks in the order of FR-016 |
| AC-041 | translated | The same idea from two users: approving one makes the other meet the name refusal |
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
| AC-056 | translated | The latest decided suggestion gives the suggestion state |
| AC-057 | translated | Suggesting does not free a custom habit that goals use for deletion |
| AC-058 | translated | The new catalog habit has no goals: unpublishing it needs no confirmation |
| AC-059 | translated | Deleting the custom habit after approval leaves the catalog habit |
| AC-060 | translated | The same idea from two users: the second can be approved under another name |

## Issues

No issues.

## Interpretations

- All items: the bullet list markers `- Given` / `- And` / `- When` / `- Then` became the Gherkin keywords `Given` / `And` / `When` / `Then`, indented under the scenario; the step texts, the backtick and double-quote marks and every value were copied verbatim. The item heading text after the id and traceability became the scenario name. The id and each traceability reference became scenario tags (e.g. `AC-019 (FR-005; FR-011; US2-AS5; US2-AS10)` → `@AC-019 @FR-005 @FR-011 @US2-AS5 @US2-AS10`). The `Feature:` line carries `@F011` and the spec title "Suggest for catalog".
- AC-003, AC-005, AC-008 to AC-011, AC-015, AC-017, AC-020, AC-021, AC-025, AC-031 to AC-034, AC-038 to AC-040, AC-042, AC-045, AC-052 to AC-054: the item with an `Examples:` table became a `Scenario Outline` with an indented `Examples:` table; placeholders `<n>`, `<message>` etc. and cell values were kept verbatim (only column padding changed). Cells such as `with the message ""` and `with the message "   "` keep their inner quotes and spaces.
- AC-021, AC-042: the `<before>` value "nothing else happened" stays a row value; the step `And <before>` was kept as written.
- AC-029: the explanatory paragraph after the steps ("12 daily results … (SPEC §7.2).") is kept verbatim as a Gherkin comment (`#`) after the last step, so it is neither a step nor scenario description text.
- AC-039: the note after the Examples table defining the starting values is kept verbatim as a Gherkin comment after the last step; the conventions already define "with the starting values" the same way.
- AC-037: the second action, written "- And at 2026-12-03T10:00:00Z …" between the When and Then, stays an `And` step after `When` (part of the When).
- AC-041, AC-060: Given steps that contain a check on the queue or on the sender were kept verbatim as `And` steps of the Given part, as the item writes them.
- AC-058: the parenthetical "(no goal uses it)" in the Then step is kept verbatim inside the step text.
- Golden samples: no item names a golden sample. The folder `tests/HT.AcceptanceTests/Samples/F011/` does not exist, which affects no item.
- Note (no change made): in AC-008 the step "edits the custom habit … to the description "Second text."" gives no time, so by the conventions it runs at the read time (2026-12-04T12:00:00Z), after which the When runs at 2026-12-03T09:00:00Z. The conventions say steps run in the written order, so the meaning is unambiguous; the step was kept as written.
