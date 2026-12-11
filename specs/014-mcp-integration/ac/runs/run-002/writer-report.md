# Writer report — F014 / run-002
## Build
success, 1 attempt, no remaining errors.

## Coverage
Step definitions are in `tests/HT.AcceptanceTests/StepDefinitions/F014/`. Shared state, the driver, the arrangement and the hooks are in `tests/HT.AcceptanceTests/Support/F014/`.

| AC tag | Scenario name | Step definition file(s) |
|---|---|---|
| AC-001 | Generating a token issues a 30-day credential for the acting user | TokenSteps.cs |
| AC-002 | Token status shows issuance and expiry without the secret | TokenSteps.cs, ReadWhenSteps.cs |
| AC-003 | Regenerating returns a new secret once and invalidates the previous token | TokenSteps.cs |
| AC-004 | Revoking a token stops it authenticating | TokenSteps.cs |
| AC-005 | Generating again while a token is valid leaves only the newest token valid | TokenSteps.cs |
| AC-006 | A token is valid up to, but not at, its expiration instant | TokenSteps.cs, ReadThenSteps.cs |
| AC-007 | Missing, malformed and unknown tokens authenticate nobody | TokenSteps.cs, ReadThenSteps.cs |
| AC-008 | Deactivation invalidates the token and reactivation does not restore it | TokenSteps.cs |
| AC-009 | Anonymous visitors, administrators and deactivated users cannot manage tokens | TokenSteps.cs, ReadWhenSteps.cs |
| AC-010 | Status and revocation without a valid token | TokenSteps.cs, ReadWhenSteps.cs |
| AC-011 | Validation returns the account the token was issued to | TokenSteps.cs |
| AC-012 | Token management affects only the acting user's own token | TokenSteps.cs, ReadWhenSteps.cs |
| AC-013 | A password change revokes the token | TokenSteps.cs |
| AC-014 | Current goals contain the goals that have not ended, with their schedule, target, progress and report figures | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-015 | A future start date or an active pause does not end a goal | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-016 | A goal's results in a range carry their states at the supplied time | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-017 | A state filter returns only results in that state | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-018 | A Pending result becomes Missed when its grace period ends | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-019 | A user without goals, or a range without results, gets successful empty results | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-020 | A weekly period overlapping the range is returned and evaluated whole | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-021 | Another user's goal and an unknown goal give the same not-found result | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-022 | An invalid range or state filter in a results read is a validation failure | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-023 | Personal reads refuse anonymous visitors, administrators and deactivated users | TokenSteps.cs, GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-024 | Personal reads return no notes or reasons | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-025 | Goal attempts show each attempt's outcome, dates and own figures, without the ending note | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-026 | An attempt's results use the settings version in effect for each date | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-027 | Range consistency counts Met results out of final results | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-028 | Range consistency without final results is N/A | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-029 | A correction is reflected on the next read | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-030 | Attempt reports are not merged and streaks carry their unit | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-031 | Attempt reads of another user's goal or a wrong attempt are not found | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-032 | The own-goals read covers each goal's latest attempt plus ended attempts' Pending results | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-033 | A gap between attempts contains no results | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-034 | A goal-scoped read covers the latest attempt only | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-035 | An earlier attempt's range figures are read by attempt | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-036 | An invalid range in a range consistency request is a validation failure | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-037 | The goal history lists ended attempts with outcome, dates and figures, without ending notes | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-038 | The Excused and Paused state filters return results in those states | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-039 | Range consistency treats an overlapping weekly period as a whole | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-040 | After expiry, status is no valid token and revocation still succeeds | TokenSteps.cs, ReadWhenSteps.cs |
| AC-041 | Goal-specific reads of another user's goal give the not-found result | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-042 | Reads without a goal identifier return only the acting user's own data | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-043 | Expiry counts 30 elapsed days, also across a clock change in the account's time zone | TokenSteps.cs |
| AC-044 | Personal reads return the goal's own name, its habit name and its unit, for catalog and custom habits | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-045 | A recorded result below its target is returned as Failed, not as Missed | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |
| AC-046 | The own-goals read returns commitments and evaluation periods together | GoalGivenSteps.cs, ReadWhenSteps.cs, ReadThenSteps.cs |

## Unexpressible steps
None.

## Cross-feature changes
None.

## Missing packages
None.

## Interpretations and assumptions
- AC-001, AC-003, AC-004, AC-010, AC-012, AC-040: "`X`'s token status is …" with no instant is read at the instant of the item's When step. That is the most literal reading, because the step follows the When step and names no other time. This is unchanged from run-001.
- AC-024: "the results are … Paused" without the names suffix checks exactly the listed results, in any order. It does not check names.
- AC-044: "…, each with its goal's own name and habit name" additionally checks every result's own goal name and habit name against the goal that was arranged.

## Feedback addressed
- 1. `TokenSteps.ThenAccountStatusValid` had optional `at` and `without` groups. It is now four bindings: plain, with `at`, with `, without Sn`, and with both. Each method has exactly the parameters of its own regex.
- 2. `TokenSteps.ThenAccountStatusNone` had an optional `at` group. It is now two bindings: `ThenAccountStatusNone` (no instant) and `ThenAccountStatusAtNone` (with `at T`).
- 3. `GoalGivenSteps.GivenCountRecorded` had an optional note group. It is now two bindings: `GivenCountRecordedWithNote` and `GivenCountRecorded` (no note). Both call one helper.
- 4. `ReadThenSteps.ThenTheResultsAre` had an optional names-suffix group. It is now two bindings: `ThenTheResultsAre` and `ThenTheResultsAreWithNames`. The plain one has a negative lookahead, so it does not also match the text with the suffix and cause an ambiguous binding.
- Further check: I searched all F014 binding regexes for other optional capture groups. The only optional groups left are non-capturing and have no capture inside them: `(?: again)?`, `(?:still )?` and `(?:, including the ended goal "Flossing")?`. They pass no argument, so they cannot cause this problem. F014 support code has no binding attributes.
