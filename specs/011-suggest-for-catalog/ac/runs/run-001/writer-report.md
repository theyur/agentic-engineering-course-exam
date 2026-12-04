# Writer report — F011 / run-001

## Build

success, 2 attempts (the first failed on one missing `using HT.Application.Goals;`), no remaining errors or warnings.

## Coverage

Step definition files are in `tests/HT.AcceptanceTests/StepDefinitions/F011/`: `GivenSteps.cs` (G), `WhenSteps.cs` (W),
`ResultThenSteps.cs` (R), `SuggestionThenSteps.cs` (S), `HabitThenSteps.cs` (H), `DemoThenSteps.cs` (D). The support
code is in `tests/HT.AcceptanceTests/Support/F011/`: `F011Driver`, `F011Context`, `F011Arrange`, `F011Text`,
`F011Checks`, `F011Hooks` and `F011Database`.

| AC tag | Scenario name | Step definition file(s) |
|---|---|---|
| AC-001 | Suggesting a custom habit succeeds and leaves the habit unchanged | G, W, R, H |
| AC-002 | The queue entry carries the copy, the message and the date | G, W, S |
| AC-003 | A missing, empty or blank message sends the suggestion with no message (3 rows) | G, W, R, S |
| AC-004 | The message is sent trimmed | G, W, R, S |
| AC-005 | A message of 500 characters after trimming is sent, one of 501 is refused (3 rows) | G, W, R, H, S |
| AC-006 | A custom habit with a waiting suggestion cannot be suggested again | G, W, R, S, H |
| AC-007 | A custom habit that was never suggested has no suggestion state | G, W, H |
| AC-008 | After a decision the habit can be suggested again with its current fields (3 rows) | G, W, R, H, S |
| AC-009 | Another user's custom habit, a catalog habit or an unknown identifier cannot be suggested (3 rows) | G, W, R, S, H |
| AC-010 | An administrator and an anonymous visitor cannot suggest (3 rows) | G, W, R, S, H |
| AC-011 | Suggesting checks in the order of FR-007 (4 rows) | G, W, R |
| AC-012 | A custom habit used by a goal can be suggested, and its goal stays on it | G, W, R, H |
| AC-013 | The queue lists waiting suggestions oldest first, with their fields | G, W, S |
| AC-014 | Two suggestions with the same date are listed in the order they were sent | G, W, S |
| AC-015 | Reading a waiting suggestion gives the sender's account name or email and nothing else of the account (2 rows) | G, W, S |
| AC-016 | The sender is the account name at the read | G, W, S |
| AC-017 | A decided suggestion leaves the queue and is listed in the history (3 rows) | G, W, R, S, H |
| AC-018 | Editing the custom habit does not change a suggestion already sent | G, W, S, H |
| AC-019 | Deleting the custom habit while its suggestion waits deletes the suggestion | G, W, S, H |
| AC-020 | A registered user and an anonymous visitor cannot list or read the queue (4 rows) | G, W, R |
| AC-021 | Reading an identifier that belongs to no waiting suggestion is refused (2 rows) | G, W, R |
| AC-022 | The history lists decided suggestions latest decision first, with their fields, sender, message, dates, decision and reason | G, W, S |
| AC-023 | A decided suggestion stays in the history, unchanged, when its custom habit is edited and deleted | G, W, S, H |
| AC-024 | Deleting a habit with a decided and a waiting suggestion keeps only the decided one | G, W, S |
| AC-025 | A registered user and an anonymous visitor cannot list the history (2 rows) | G, W, R |
| AC-026 | Approve and publish creates a Published catalog habit with the edited fields | G, W, R, H, S |
| AC-027 | Approval leaves the suggester's custom habit and goal unchanged and private | G, W, H |
| AC-028 | The new catalog habit shows nothing about who suggested it | G, W, H |
| AC-029 | Approval does not make the suggester's custom-habit goal count in the community figures | G, W, H |
| AC-030 | Save as draft creates a Draft catalog habit outside the public catalog | G, W, R, H, S |
| AC-031 | Reject creates no catalog habit and shows "Not accepted" with the reason (2 rows) | G, W, R, H, S |
| AC-032 | The reason is trimmed, a blank one means none, and one of 501 characters is refused (5 rows) | G, W, R, H, S |
| AC-033 | Approve and Save as draft refuse a name that a catalog habit in any state has, ignoring case (6 rows) | G, W, R, H, S |
| AC-034 | Approve and Save as draft apply the catalog field checks, one result in their order (10 rows) | G, W, R, H, S |
| AC-035 | Approve and publish keeps 5 suggested starting goals in order, with the marked one | G, W, R, H |
| AC-036 | A Draft from Save as draft can be published later, and the suggestion state stays "Accepted" | G, W, H |
| AC-037 | Later edits of the catalog habit or the custom habit do not change the other | G, W, H |
| AC-038 | Deciding a suggestion that is no longer waiting is refused and changes nothing (6 rows) | G, W, R, H, S |
| AC-039 | A registered user and an anonymous visitor cannot decide, and nothing changes (6 rows) | G, W, R, S, H |
| AC-040 | Deciding checks in the order of FR-016 (5 rows) | G, W, R |
| AC-041 | The same idea from two users: approving one makes the other meet the name refusal | G, W, R, H |
| AC-042 | A waiting or rejected suggestion is in no catalog result (2 rows) | G, W, H |
| AC-043 | Another registered user sees nothing of a suggestion | G, W, H, S |
| AC-044 | A history entry carries no private data of the sender beyond the exception | G, W, S |
| AC-045 | The custom-habit use cases still refuse an administrator for a suggested habit (4 rows) | G, W, R, H |
| AC-046 | Demo suggestion loading creates `demo16@example.com` to `demo18@example.com` and names nothing else in its results | G, W, D |
| AC-047 | The demo queue holds exactly the three waiting demo suggestions, oldest first | G, W, S |
| AC-048 | The demo history holds exactly the three decided demo suggestions, latest decision first | G, W, S |
| AC-049 | The demo catalog has "Stretch breaks" Published and "Plant care" as a Draft, and nothing of the other demo habits | G, W, H |
| AC-050 | The demo accounts' custom habits show every suggestion state | G, W, D |
| AC-051 | Running demo suggestion loading again adds and changes nothing | G, W, D, S, H |
| AC-052 | An existing demo account is left unchanged and the other two are still created (2 rows) | G, W, D, S, H |
| AC-053 | A taken catalog habit name stops that demo account entirely (3 rows) | G, W, D, S, H |
| AC-054 | A missing or weak demo password creates nothing (2 rows) | G, W, D, S, H |
| AC-055 | The earlier demo accounts have no suggestion | G, W, D, S |
| AC-056 | The latest decided suggestion gives the suggestion state | G, W, R, H |
| AC-057 | Suggesting does not free a custom habit that goals use for deletion | G, W, R, H, S |
| AC-058 | The new catalog habit has no goals: unpublishing it needs no confirmation | G, W, R, H |
| AC-059 | Deleting the custom habit after approval leaves the catalog habit | G, W, R, H |
| AC-060 | The same idea from two users: the second can be approved under another name | G, W, R, H |

## Unexpressible steps

None.

## Cross-feature changes

None.

## Missing packages

None.

## Interpretations and assumptions

- All items, time: setup that gives no time (administrator creation, registration, sign-in, creating custom and
  catalog habits, publishing them, taking part) runs at 2026-11-01T08:00:00Z. Every other step that gives no time,
  and every Then step, runs at 2026-12-04T12:00:00Z (acceptance.md "Time"). Steps that give a time run at that time,
  even when it is earlier than the step before (the fake time provider is replaced when the time goes back).
- AC-008: "`x` edits the custom habit `C` to the description …" (a Given step with no time) — editing is not in
  acceptance.md's list of setup steps, so it runs at the read time. The later When step gives its own time.
- AC-001: "reads the custom habit `C`: the same fields and …" — "the same fields" means the name, category, intent,
  icon and description the Given step gave `C`. These are the same values the step before lists.
- AC-021 row 01, AC-042 row 01: "nothing else happened" — the row arranges nothing more. To keep the step from being
  empty, it checks that the item's suggestion is still waiting: the queue still lists each of the item's custom habits.
- Decisions ("approves `C`", "saves `C` as a draft", "rejects `C` …", and the past forms in Given steps) take the
  suggestion identifier from the queue that the item's administrator reads at the time of the decision. The review
  form's starting values are that entry's five copied fields with no suggested starting goal. "that identifier" uses
  the entry taken earlier, together with its copied fields. "an unknown identifier" is a new GUID.
- AC-008: in the Given step "at T the item's administrator approves … / saves … / rejects …", the present tense is
  treated like the past-tense Given decisions: the decision must succeed.
- AC-041, AC-060: "the first queue entry `C`" is the first entry of that name in queue order. ", whose sender is S"
  (AC-060) is checked by reading that waiting suggestion before approving. AC-041's Given step "lists the queue: it
  has two entries …" checks the two senders while arranging.
- AC-015, AC-044: "it gives no identifier of the custom habit `C`, no goal, no record, no note, no consistency /
  no community figure …" — checked in three ways:
  - the read (or history entry) has exactly the public properties that FR-010 / FR-017 list, and nothing else (no
    goal count, goal, record, note, consistency or figure);
  - its identifier is not the custom habit's, and no property holds the custom habit's identifier;
  - none of its texts contains the custom habit's or the goal's GUID.
- AC-015, AC-028, AC-044: "no text it gives contains X" — checked on the result's `ToString()` and on every public
  property value. For details (AC-028) the check also covers each suggested starting goal and goal entry.
- AC-017 row 03, AC-008 row 03: "the suggestion state "Not accepted"" with no reason clause — only the state text
  (and its kind) is checked, not the reason. "with no reason" and "with the reason R" do check the reason.
- Suggestion states: the status Text is checked against the word in the Gherkin, and the status Kind against the
  matching `HabitSuggestionStatusKind`. History decisions are checked through `DecisionText` and the matching
  `HabitSuggestionDecision`.
- "the administrator's catalog list has no catalog habit `C`" / "exactly one catalog habit `C`" — names are compared
  ignoring case, which is FR-004's uniqueness comparison and the stronger check. "gives `C` the state S" uses an exact
  name match, and reads the habit's administrator details for the category, intent, icon and description.
- "reads the details of `H`" takes the identifier from the anonymous visitor's browse result (acceptance.md
  "Catalog").
- AC-037: "unpublishes `H`" uses slice 2's unpublish without a confirmation argument. AC-058: "without confirming"
  passes `confirmed: false`. "it is unpublished at once, without asking to confirm (no goal uses it)" checks the
  Unpublished outcome and a goal count of none or 0.
- History and queue "lists exactly A, B and C": with "in this order" the order is compared too; without it (AC-051,
  AC-052) only the set of names is. AC-051's "… with the dates D1, D2 and D3" checks the set of names and each name's
  date, pairwise.
- AC-046: "for each of …, its results contain (email, created), … in this order" — for each email, the three texts
  appear among that email's results in that order. "its results contain no other result" then checks that the results
  are exactly those nine. The results are read as the top-level message (when there is one) plus, for each account,
  its message, custom-habits message and suggestions message.
- AC-052 row 02 (`DEMO17@example.com`): the account's results are found ignoring case, but the result must name the
  demo email exactly `demo17@example.com`, as the Gherkin writes it (spec FR-030: results name the demo email).
- AC-050: "`x` lists exactly `A` with "S" and `B` with "S2"" compares the set of names. "`A` has …; `B` …" looks the
  habits up across the three lists the When step read.
- AC-029: "records Yes for each date from D1 to D2 with no note" records each date at D 20:00 UTC (acceptance.md
  "Goals, records and community"). The goal's start date is the UTC day it was created.
