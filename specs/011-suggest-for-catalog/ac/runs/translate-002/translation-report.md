# Translation report — F011 / translate-002

## Build

success, 1 attempt, no remaining errors.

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
| AC-008 | issue | — |
| AC-009 | translated | Another user's custom habit, a catalog habit or an unknown identifier cannot be suggested |
| AC-010 | translated | An administrator and an anonymous visitor cannot suggest |
| AC-011 | translated | Suggesting checks in the order of FR-007 |
| AC-012 | issue | — |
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
| AC-028 | issue | — |
| AC-029 | translated | Approval does not make the suggester's custom-habit goal count in the community figures |
| AC-030 | translated | Save as draft creates a Draft catalog habit outside the public catalog |
| AC-031 | translated | Reject creates no catalog habit and shows "Not accepted" with the reason |
| AC-032 | translated | The reason is trimmed, a blank one means none, and one of 501 characters is refused |
| AC-033 | translated | Approve and Save as draft refuse a name that a catalog habit in any state has, ignoring case |
| AC-034 | translated | Approve and Save as draft apply the catalog field checks, one result in their order |
| AC-035 | translated | Approve and publish keeps 5 suggested starting goals in order, with the marked one |
| AC-036 | translated | A Draft from Save as draft can be published later, and the suggestion state stays "Accepted" |
| AC-037 | issue | — |
| AC-038 | translated | Deciding a suggestion that is no longer waiting is refused and changes nothing |
| AC-039 | translated | A registered user and an anonymous visitor cannot decide, and nothing changes |
| AC-040 | translated | Deciding checks in the order of FR-016 |
| AC-041 | issue | — |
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
| AC-055 | issue | — |

## Issues

All six issues are the same kind of problem. The "Time" convention of acceptance.md says: "A Then step, and every And or But step after it, checks the outcome of the item's When step; to check it, such a step may also read (...), which changes nothing." Each item below has a step in its Then part that takes a new action that changes state, or could change it. Some of these steps also run at a time of their own. Written as a Then/And step, such a step would break that convention. Moving it into a second When would change the item's structure. Either way I would be choosing a meaning.

| AC id | Kind | Problem | Suggested fix for the acceptance criteria | Scope (item / global) |
|---|---|---|---|---|
| AC-008 | contradicts the AC conventions (Time) | The last step "And when at 2026-12-04T09:00:00Z the item's administrator rejects `Cold showerX008R<n>` with the reason "Second try.", ... lists the custom habits and ... has the suggestion state "Not accepted" with the reason "Second try."" makes a second decision after the Then step. That is a change, not a read. | Move the second rejection and its check into a separate item, for example "AC-0xx (FR-006) The latest decision gives the state". Or drop the step from AC-008. | item |
| AC-012 | contradicts the AC conventions (Time) | The last step "And `bohdan-X012@example.com` deletes the custom habit `Cold showerX012`, which gives "Goals use this custom habit, so it cannot be deleted."" runs a delete use case in the Then part. The conventions allow only reads there. If the refusal does not come, the step changes data. | Replace it with a read, for example "And `bohdan-X012@example.com` reads the goal: it is based on the custom habit `Cold showerX012`", which is already present. Or state in the conventions that a Then step may also try an action that is expected to be refused. | item |
| AC-028 | contradicts the AC conventions (Time) | The last step "And at 2026-12-03T09:00:00Z the item's administrator unpublishes `Cold showersX028` without confirming, which unpublishes it at once (no goal uses it)" runs at its own time and changes the catalog habit's state in the Then part. | Check that the habit has no goals with a read, for example "the anonymous visitor reads the details of `Cold showersX028`: it shows 0 goals". Or move the unpublish into its own item, with the unpublish as the When step. | item |
| AC-037 | contradicts the AC conventions (Time) | The last step "And when at 2026-12-03T11:00:00Z `bohdan-X037@example.com` deletes the custom habit `Cold showerX037`, the administrator's catalog list still has `Cold showersX037`" deletes a custom habit in the Then part. | Move the delete and its check into a separate item. That item can also cover the spec edge case "the administrator publishes a suggestion whose custom habit the user deletes a moment later". | item |
| AC-041 | contradicts the AC conventions (Time) | The last step "And when at 2026-12-02T11:00:00Z the item's administrator approves it with the name changed to `Cold showers twoX041`, it succeeds, and ..." makes a second, successful approval (it creates a catalog habit) in the Then part. | Split it off: either a second item whose When is the renamed approval, or drop the step and cover renaming in AC-026. | item |
| AC-055 | contradicts the AC conventions (Time and Accounts) | The step "And the administrator `admin-X055@example.com` reads each waiting suggestion of the queue and lists the history: ..." creates the administrator in the Then part. Under the Accounts convention, "the administrator `a`" means that administrator creation ran. | Move "the administrator `admin-X055@example.com`" into the Given part, for example "And the administrator `admin-X055@example.com`" after the demo suggestion loading step. Then write the check as "And `admin-X055@example.com` reads each waiting suggestion of the queue and lists the history: ...". | item |

## Interpretations

- All items: removed the leading "- " list markers from the steps. Each `### AC-NNN (refs) title` heading became a `Scenario` (or `Scenario Outline` when the item has an `Examples:` table) named after the heading's title. The id and each traceability reference in parentheses became scenario tags (`@AC-NNN @FR-... @US...-AS...`). `@F011` is on the `Feature:` line only.
- Items with `Examples:` (AC-003, AC-005, AC-009, AC-010, AC-011, AC-015, AC-017, AC-020, AC-021, AC-025, AC-031, AC-032, AC-033, AC-034, AC-038, AC-039, AC-040, AC-042, AC-045, AC-052, AC-053, AC-054): Markdown tables became Gherkin `Examples:` tables. I dropped the `|---|` separator rows and aligned the columns. Cell values are copied verbatim, quotes and backticks included (`with the message ""`, `with the message "   "`, `the name changed to "   "`).
- AC-029: the explanatory paragraph after the steps ("12 daily results ... would be in "90%+" (SPEC §7.2).") is kept verbatim as a Gherkin `#` comment, not as a step or description. It states no step of its own.
- AC-039: the explanatory paragraph after the Examples table ("The starting values are the suggestion's five fields ...") is kept verbatim as a Gherkin `#` comment inside the outline. It explains the existing term "the starting values" and adds no step.
- AC-037: not translated (issue). AC-008, AC-012, AC-028, AC-041, AC-055: not translated (issues). No golden sample is named by any item, and `tests/HT.AcceptanceTests/Samples/F011/` does not exist. No sample check was needed.
