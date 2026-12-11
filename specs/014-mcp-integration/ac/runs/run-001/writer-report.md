# Writer report — F014 / run-001

## Build

success, 4 attempts (`dotnet build tests/HT.AcceptanceTests/HT.AcceptanceTests.csproj -p:AcRefMode=true -nologo -v q`), 0 warnings, 0 errors. Attempts 1–3 failed on my own code only: string-concatenation escapes in step regexes, a tuple element named `Rest`, and an ambiguous `DeactivationReason` name.

## Coverage

Step definitions: `tests/HT.AcceptanceTests/StepDefinitions/F014/` — `TokenSteps.cs` (Token), `GoalGivenSteps.cs` (Given), `ReadWhenSteps.cs` (When), `ReadThenSteps.cs` (Then).
Support: `tests/HT.AcceptanceTests/Support/F014/` — `F014Driver`, `F014Context`, `F014Hooks`, `F014Arrange`, `F014Reads`, `F014Checks`, `F014Text`, `F014Database`.

| AC tag | Scenario name | Step definition file(s) |
|---|---|---|
| AC-001 | Generating a token issues a 30-day credential for the acting user | TokenSteps |
| AC-002 | Token status shows issuance and expiry without the secret | TokenSteps, ReadWhenSteps |
| AC-003 | Regenerating returns a new secret once and invalidates the previous token | TokenSteps |
| AC-004 | Revoking a token stops it authenticating | TokenSteps |
| AC-005 | Generating again while a token is valid leaves only the newest token valid | TokenSteps |
| AC-006 | A token is valid up to, but not at, its expiration instant | TokenSteps, ReadThenSteps |
| AC-007 | Missing, malformed and unknown tokens authenticate nobody | TokenSteps |
| AC-008 | Deactivation invalidates the token and reactivation does not restore it | TokenSteps |
| AC-009 | Anonymous visitors, administrators and deactivated users cannot manage tokens | TokenSteps, ReadWhenSteps |
| AC-010 | Status and revocation without a valid token | TokenSteps, ReadWhenSteps |
| AC-011 | Validation returns the account the token was issued to | TokenSteps |
| AC-012 | Token management affects only the acting user's own token | TokenSteps, ReadWhenSteps |
| AC-013 | A password change revokes the token | TokenSteps |
| AC-014 | Current goals contain the goals that have not ended, with their schedule, target, progress and report figures | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-015 | A future start date or an active pause does not end a goal | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-016 | A goal's results in a range carry their states at the supplied time | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-017 | A state filter returns only results in that state | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-018 | A Pending result becomes Missed when its grace period ends | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-019 | A user without goals, or a range without results, gets successful empty results | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-020 | A weekly period overlapping the range is returned and evaluated whole | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-021 | Another user's goal and an unknown goal give the same not-found result | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-022 | An invalid range or state filter in a results read is a validation failure | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-023 | Personal reads refuse anonymous visitors, administrators and deactivated users | GoalGivenSteps, TokenSteps, ReadWhenSteps, ReadThenSteps |
| AC-024 | Personal reads return no notes or reasons | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-025 | Goal attempts show each attempt's outcome, dates and own figures, without the ending note | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-026 | An attempt's results use the settings version in effect for each date | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-027 | Range consistency counts Met results out of final results | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-028 | Range consistency without final results is N/A | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-029 | A correction is reflected on the next read | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-030 | Attempt reports are not merged and streaks carry their unit | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-031 | Attempt reads of another user's goal or a wrong attempt are not found | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-032 | The own-goals read covers each goal's latest attempt plus ended attempts' Pending results | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-033 | A gap between attempts contains no results | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-034 | A goal-scoped read covers the latest attempt only | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-035 | An earlier attempt's range figures are read by attempt | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-036 | An invalid range in a range consistency request is a validation failure | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-037 | The goal history lists ended attempts with outcome, dates and figures, without ending notes | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-038 | The Excused and Paused state filters return results in those states | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-039 | Range consistency treats an overlapping weekly period as a whole | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-040 | After expiry, status is no valid token and revocation still succeeds | TokenSteps, ReadWhenSteps |
| AC-041 | Goal-specific reads of another user's goal give the not-found result | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-042 | Reads without a goal identifier return only the acting user's own data | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-043 | Expiry counts 30 elapsed days, also across a clock change in the account's time zone | TokenSteps, ReadThenSteps |
| AC-044 | Personal reads return the goal's own name, its habit name and its unit, for catalog and custom habits | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-045 | A recorded result below its target is returned as Failed, not as Missed | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |
| AC-046 | The own-goals read returns commitments and evaluation periods together | GoalGivenSteps, ReadWhenSteps, ReadThenSteps |

## Unexpressible steps

None.

## Cross-feature changes

None.

## Missing packages

None.

## Interpretations and assumptions

- All: API mapping. Token management uses `McpCredentialService` (Issue / GetStatus / Revoke / Validate, each given the supplied time as `now`). The personal reads use `McpCurrentGoalReads`, `McpEvaluationReads` (scopes OwnGoals / Goal / Attempt), `McpRangeConsistencyReads`, `McpAttemptReads` (attempts and goal history) and `McpReportReads`. Setup uses the existing use cases: registration, sign-in, administrator creation, deactivation and reactivation, password change, custom and catalog habits, goals, settings changes, ending, restart, recording, excusals and pauses.
- All: time. Following acceptance.md "Time", arranging steps are queued. Before the item's first When or Then step they run in instant order, and steps with the same instant run in written order. Setup without an instant (registration, sign-in, administrator creation, custom habits) runs first, at the earliest queued instant. The conventions' default instants are used: goal creation at 08:00 on the day before the start, records at 20:00, excusals and pauses at 07:00, endings at 07:00 and restarts at 07:05. A When step with no instant runs at 2026-03-11T12:00:00Z, or at "the supplied time of the reads" when one is given. A Then step reads at the latest When step's instant unless it gives its own.
- All: emails. Emails are `f14.acNNN.<x>@example.com`. In an Examples row they are `f14.acNNN.r<r>.<x>@example.com`, where r is a per-AC counter of rows run in this feature run. The `.feature` file has no row-number column, so the counter guarantees unique names, but r can differ from the row's position if rows run out of order.
- All: "the request is refused" (AC-009 and AC-023). I assert that the outcome is one of NotSignedIn, NotForAdministrators or Deactivated, not a fixed actor-to-outcome mapping. I also assert that no secret, instants or value is returned. For AC-023, the message must contain none of the item's goal or habit names and no date.
- All: not-found and "contains no goal name, date, state, amount or figure". I assert the literal message, a non-Found outcome and a null value. The message must contain none of the item's goal or habit names and no date text. For AC-042, every string in the returned (empty) list is checked against the item's goal names.
- AC-003, AC-005, AC-012: regenerate. There is no separate regeneration API, so "regenerates" calls `IssueAsync` while a token is valid (FR-005 replacement).
- AC-004, AC-010, AC-040: "no valid token". The status read succeeds (`Outcome == Read`) with `HasValidToken == false`.
- AC-007: malformed tokens. "S1 with its last character replaced by a different character" changes the last character to `A`, or to `B` if it already is `A`. The Examples have no null ("missing") token, so none is tested.
- AC-008: deactivation success. I check the message "Account deactivated.", as F012 does, because the enum has both `Deactivated` and `AccountDeactivated` and their meanings are ambiguous. A deactivated user acts with the acting user from their sign-in before deactivation.
- AC-014, AC-016: progress. "with no progress" and "(no record)" mean `Progress.Value` is null, following the F007 precedent: a commitment without a record has no recorded value. "(done)" means a Yes record exists, asserted as `Progress.Value >= 1`. "the target done" means the target's measurement is yes/no.
- AC-015: "the goals X and Y are returned" is asserted as inclusion, not "exactly". Unlike AC-014, the step does not say "exactly".
- AC-017, AC-032, AC-046: in "exactly the results … are returned" after a filtered read, each listed result must also be in the filtered state.
- AC-022: the "Overdue" state filter. The API takes `EvaluationState?`, so the unsupported state is passed as an undefined enum value `(EvaluationState)99`. "none" passes null.
- AC-024: "the results are …" is an exact set in any order. "Met with 25" asserts a progress value of 25. The note "Felt stiff" is stored as the record's note (`RecordInput.Note`). The web history check reads `HistoryEntry.Note` and `HistoryEntry.ExcusalReason`, and the pause list reads `PauseView.Reason`. "None of the following reads contains …" runs each listed read as `gus` at the When instant. It asserts each read is Found, then searches every string reachable in the result.
- AC-025: "returned as the current attempt" means `IsLatest`, with no ending date and no outcome.
- AC-026: "so that the new version is in effect from 2026-03-09" describes the existing settings-version rule and is not asserted. The change keeps the goal's own name.
- AC-029: the Given step that reads before the correction is a queued, asserting read at 2026-03-11T12:00:00Z. It runs before the When correction at the same instant. The correction uses the existing `ChangeRecordAsync` on the record of 2026-03-03, found through the web history.
- AC-031: "the attempt identifier of attempt 2 of "Running", given with the goal "Rope skipping"". Attempts are identified by number in the API, so this is the Attempt scope (Rope skipping, 2).
- AC-044, AC-045: units. "with 12 laps" and "with 5 minutes" assert the progress value plus the goal target's unit: count unit `laps`, or duration in minutes. The goal "Stretch" has no own name, asserted as `OwnGoalName == null`.
- AC-025, AC-033: no start date. A goal line without a start date ("Running", "Stretching") is created by the following "attempt 1 started on D" step. Later attempts are created through the existing restart use case with the same settings.
- AC-001: "has never generated an MCP access token" only registers the account; nothing is asserted at that point.
