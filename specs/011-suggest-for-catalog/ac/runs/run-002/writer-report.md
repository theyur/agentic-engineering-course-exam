# Writer report — F011 / run-002

## Build
success, 1 attempt (`dotnet build tests/HT.AcceptanceTests/HT.AcceptanceTests.csproj -p:AcRefMode=true -nologo -v q`), 0 warnings, 0 errors.

## Coverage
All step definitions are in `tests/HT.AcceptanceTests/StepDefinitions/F011/`. Every scenario uses `GivenSteps.cs` and `WhenSteps.cs`. The column below names the Then-step files each scenario mainly uses. Support code is in `tests/HT.AcceptanceTests/Support/F011/`.

| AC tag | Scenario name | Step definition file(s) |
|---|---|---|
| AC-001 | Suggesting a custom habit succeeds and leaves the habit unchanged | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs, HabitThenSteps.cs |
| AC-002 | The queue entry carries the copy, the message and the date | GivenSteps.cs, WhenSteps.cs, SuggestionThenSteps.cs |
| AC-003 | A missing, empty or blank message sends the suggestion with no message | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs, SuggestionThenSteps.cs |
| AC-004 | The message is sent trimmed | GivenSteps.cs, WhenSteps.cs, SuggestionThenSteps.cs |
| AC-005 | A message of 500 characters after trimming is sent, one of 501 is refused | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs |
| AC-006 | A custom habit with a waiting suggestion cannot be suggested again | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs |
| AC-007 | A custom habit that was never suggested has no suggestion state | GivenSteps.cs, WhenSteps.cs, HabitThenSteps.cs |
| AC-008 | After a decision the habit can be suggested again with its current fields | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs, SuggestionThenSteps.cs |
| AC-009 | Another user's custom habit, a catalog habit or an unknown identifier cannot be suggested | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs |
| AC-010 | An administrator and an anonymous visitor cannot suggest | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs |
| AC-011 | Suggesting checks in the order of FR-007 | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs |
| AC-012 | A custom habit used by a goal can be suggested, and its goal stays on it | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs, HabitThenSteps.cs |
| AC-013 | The queue lists waiting suggestions oldest first, with their fields | GivenSteps.cs, WhenSteps.cs, SuggestionThenSteps.cs |
| AC-014 | Two suggestions with the same date are listed in the order they were sent | GivenSteps.cs, WhenSteps.cs, SuggestionThenSteps.cs |
| AC-015 | Reading a waiting suggestion gives the sender's account name or email and nothing else of the account | GivenSteps.cs, WhenSteps.cs, SuggestionThenSteps.cs |
| AC-016 | The sender is the account name at the read | GivenSteps.cs, WhenSteps.cs, SuggestionThenSteps.cs |
| AC-017 | A decided suggestion leaves the queue and is listed in the history | GivenSteps.cs, WhenSteps.cs, SuggestionThenSteps.cs |
| AC-018 | Editing the custom habit does not change a suggestion already sent | GivenSteps.cs, WhenSteps.cs, SuggestionThenSteps.cs |
| AC-019 | Deleting the custom habit while its suggestion waits deletes the suggestion | GivenSteps.cs, WhenSteps.cs, SuggestionThenSteps.cs |
| AC-020 | A registered user and an anonymous visitor cannot list or read the queue | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs |
| AC-021 | Reading an identifier that belongs to no waiting suggestion is refused | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs |
| AC-022 | The history lists decided suggestions latest decision first, with their fields, sender, message, dates, decision and reason | GivenSteps.cs, WhenSteps.cs, SuggestionThenSteps.cs |
| AC-023 | A decided suggestion stays in the history, unchanged, when its custom habit is edited and deleted | GivenSteps.cs, WhenSteps.cs, SuggestionThenSteps.cs |
| AC-024 | Deleting a habit with a decided and a waiting suggestion keeps only the decided one | GivenSteps.cs, WhenSteps.cs, SuggestionThenSteps.cs |
| AC-025 | A registered user and an anonymous visitor cannot list the history | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs |
| AC-026 | Approve and publish creates a Published catalog habit with the edited fields | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs, HabitThenSteps.cs |
| AC-027 | Approval leaves the suggester's custom habit and goal unchanged and private | GivenSteps.cs, WhenSteps.cs, HabitThenSteps.cs |
| AC-028 | The new catalog habit shows nothing about who suggested it | GivenSteps.cs, WhenSteps.cs, HabitThenSteps.cs |
| AC-029 | Approval does not make the suggester's custom-habit goal count in the community figures | GivenSteps.cs, WhenSteps.cs, HabitThenSteps.cs |
| AC-030 | Save as draft creates a Draft catalog habit outside the public catalog | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs, HabitThenSteps.cs |
| AC-031 | Reject creates no catalog habit and shows "Not accepted" with the reason | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs, HabitThenSteps.cs |
| AC-032 | The reason is trimmed, a blank one means none, and one of 501 characters is refused | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs, SuggestionThenSteps.cs |
| AC-033 | Approve and Save as draft refuse a name that a catalog habit in any state has, ignoring case | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs |
| AC-034 | Approve and Save as draft apply the catalog field checks, one result in their order | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs |
| AC-035 | Approve and publish keeps 5 suggested starting goals in order, with the marked one | GivenSteps.cs, WhenSteps.cs, HabitThenSteps.cs |
| AC-036 | A Draft from Save as draft can be published later, and the suggestion state stays "Accepted" | GivenSteps.cs, WhenSteps.cs, HabitThenSteps.cs |
| AC-037 | Later edits of the catalog habit or the custom habit do not change the other | GivenSteps.cs, WhenSteps.cs, HabitThenSteps.cs |
| AC-038 | Deciding a suggestion that is no longer waiting is refused and changes nothing | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs, SuggestionThenSteps.cs |
| AC-039 | A registered user and an anonymous visitor cannot decide, and nothing changes | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs, SuggestionThenSteps.cs |
| AC-040 | Deciding checks in the order of FR-016 | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs |
| AC-041 | The same idea from two users: approving one makes the other meet the name refusal | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs |
| AC-042 | A waiting or rejected suggestion is in no catalog result | GivenSteps.cs, WhenSteps.cs, HabitThenSteps.cs |
| AC-043 | Another registered user sees nothing of a suggestion | GivenSteps.cs, WhenSteps.cs, HabitThenSteps.cs, ResultThenSteps.cs |
| AC-044 | A history entry carries no private data of the sender beyond the exception | GivenSteps.cs, WhenSteps.cs, SuggestionThenSteps.cs |
| AC-045 | The custom-habit use cases still refuse an administrator for a suggested habit | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs |
| AC-046 | Demo suggestion loading creates `demo16@example.com` to `demo18@example.com` and names nothing else in its results | GivenSteps.cs, WhenSteps.cs, DemoThenSteps.cs |
| AC-047 | The demo queue holds exactly the three waiting demo suggestions, oldest first | GivenSteps.cs, WhenSteps.cs, SuggestionThenSteps.cs, DemoThenSteps.cs |
| AC-048 | The demo history holds exactly the three decided demo suggestions, latest decision first | GivenSteps.cs, WhenSteps.cs, SuggestionThenSteps.cs, DemoThenSteps.cs |
| AC-049 | The demo catalog has "Stretch breaks" Published and "Plant care" as a Draft, and nothing of the other demo habits | GivenSteps.cs, WhenSteps.cs, HabitThenSteps.cs, DemoThenSteps.cs |
| AC-050 | The demo accounts' custom habits show every suggestion state | GivenSteps.cs, WhenSteps.cs, HabitThenSteps.cs, DemoThenSteps.cs |
| AC-051 | Running demo suggestion loading again adds and changes nothing | GivenSteps.cs, WhenSteps.cs, DemoThenSteps.cs |
| AC-052 | An existing demo account is left unchanged and the other two are still created | GivenSteps.cs, WhenSteps.cs, DemoThenSteps.cs |
| AC-053 | A taken catalog habit name stops that demo account entirely | GivenSteps.cs, WhenSteps.cs, DemoThenSteps.cs |
| AC-054 | A missing or weak demo password creates nothing | GivenSteps.cs, WhenSteps.cs, DemoThenSteps.cs |
| AC-055 | The earlier demo accounts have no suggestion | GivenSteps.cs, WhenSteps.cs, SuggestionThenSteps.cs, DemoThenSteps.cs |
| AC-056 | The latest decided suggestion gives the suggestion state | GivenSteps.cs, WhenSteps.cs, HabitThenSteps.cs |
| AC-057 | Suggesting does not free a custom habit that goals use for deletion | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs |
| AC-058 | The new catalog habit has no goals: unpublishing it needs no confirmation | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs, HabitThenSteps.cs |
| AC-059 | Deleting the custom habit after approval leaves the catalog habit | GivenSteps.cs, WhenSteps.cs, HabitThenSteps.cs |
| AC-060 | The same idea from two users: the second can be approved under another name | GivenSteps.cs, WhenSteps.cs, ResultThenSteps.cs, HabitThenSteps.cs |

## Unexpressible steps
None.

## Cross-feature changes
None.

## Missing packages
None.

## Interpretations and assumptions
- AC-015 (row 02), AC-047, AC-048 and AC-055: "the sender `e`" with an email in back-ticks. F001 FR-003 says an account keeps its email trimmed and in lower case, and treats emails that differ only in case as the same email. So an email sender is compared ignoring case (`StringComparer.OrdinalIgnoreCase`). A double-quoted sender is an account name and is compared exactly, case included.
- AC-028 and AC-044: "no text it gives contains … `e`". An email literal is searched in every text the result gives while ignoring case. All other forbidden texts (double-quoted names, notes, messages) and the GUID checks of "it gives no identifier …" are still searched exactly (ordinal).
- An "email literal" is a back-ticked value of the form `local@domain` with no spaces (`F011Text.IsEmailLiteral`).

## Feedback addressed
- AC-015 row 02: `F011Checks.Waiting` and `F011Checks.Decided`, case "sender", should compare an email sender ignoring case — `F011Text.Fields` now returns a back-ticked email sender under the new key "sender email". `Waiting` and `Decided` check it with `F011Checks.SenderEmail` (`Assert.Equal(expected, actual, StringComparer.OrdinalIgnoreCase)`). The "sender" key, used for double-quoted account names, still uses exact `Assert.Equal`. For the same reason, the AC-047 step "reading the waiting suggestion … the sender `demo17@example.com`" and the AC-055 step "no sender is other than … `demo17@example.com`" now use the same rule.
- AC-044: `NoTextContains` should ignore case for the email literal — added `F011Text.ComparedTexts`, which gives each forbidden text with its comparison: `OrdinalIgnoreCase` for a back-ticked email, `Ordinal` for everything else. Added `NoTextContains` overloads that take these compared texts, and the AC-044 step "no text it gives contains …" uses them. The AC-028 details check ("no text it gives contains "Bohdan X028", `bohdan-X028@example.com` or …") now uses the same rule. The GUID checks in `NoPrivateData` still use ordinal matching.
