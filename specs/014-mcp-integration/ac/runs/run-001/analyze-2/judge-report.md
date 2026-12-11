# Judge report — F014 / run-001 / analyze-2

## Summary
| Feature/AC | Scope (current / regression) | Verdict | Confidence | One-line reason |
|---|---|---|---|---|
| F014/AC-001 | current | TEST_FAULT | high | Binding error: `ThenAccountStatusValid` has 5 parameters but its optional regex groups (`at`, `without`) do not match here, so Reqnroll supplies only 3 arguments |
| F014/AC-003 | current | TEST_FAULT | high | Same binding error in `ThenAccountStatusValid`: the optional `at` group does not match, so only 4 arguments are supplied |
| F014/AC-004 | current | TEST_FAULT | high | Binding error: `ThenAccountStatusNone(user, at)` with an optional `at` group that does not match, so only 1 argument is supplied |
| F014/AC-010 | current | TEST_FAULT | high | Same binding error in `ThenAccountStatusNone` |
| F014/AC-012 | current | TEST_FAULT | high | Same binding error in `ThenAccountStatusValid` (3 arguments supplied) |
| F014/AC-024 | current | TEST_FAULT | high | Binding error: `GivenCountRecorded` has an optional note group, and `ThenTheResultsAre` has an optional "each with ..." group; neither matches in this scenario, so the argument counts do not match the methods |
| F014/AC-040 | current | TEST_FAULT | high | Same binding error in `ThenAccountStatusNone` |

## Details (for the user)

Common root cause: in Reqnroll, an optional capture group that does not take part in a match is not passed as an argument. So a regex with N groups, some of them optional, gives fewer than N arguments whenever an optional group is absent. Reqnroll then refuses the binding with "Parameter count mismatch". Steps that fill every optional group bind correctly. For example, the AC-008 and AC-013 steps "`ana`'s token status at <T> is no valid token" give a value for `at`, and those scenarios pass. No system behavior was observed in any of these failures. Every failing step is a binding error in the test code, before any assertion runs.

### F014/AC-001 Generating a token issues a 30-day credential for the acting user
- Failing step: `And `ana`'s token status is a valid token issued at 2026-03-10T09:00:00Z that expires at 2026-04-09T09:00:00Z`
- What the test does: `TokenSteps.ThenAccountStatusValid(string user, string at, string issuedAt, string expiresAt, string without)` is bound to `^`([^`]+)`'s token status(?: at (T))? is a valid token issued at (T) that expires at (T)(?:, without (S\d+))?$`. Neither `at` nor `without` is in the step, so only 3 arguments are supplied to a 5-parameter method.
- What the AC item / scenario / spec requires: acceptance.md line 104 has the same text as the scenario. The status read at the step's instant must be a valid token with the given issue and expiry instants.
- Verdict and reasoning: TEST_FAULT. The scenario is faithful. The step definition cannot bind.
- Suggested action: fix the step definition. Use separate bindings for each step form, or make every group always participate, e.g. `(?: at (T)|())` style or groups that match empty text.

### F014/AC-003 Regenerating returns a new secret once and invalidates the previous token
- Failing step: `And `ana`'s token status is a valid token issued at 2026-03-12T10:00:00Z that expires at 2026-04-11T10:00:00Z, without S2`
- What the test does: the same `ThenAccountStatusValid` binding. `without` is present and `at` is absent, so 4 arguments are supplied to 5 parameters.
- What the AC item / scenario / spec requires: acceptance.md line 120 has the same text as the scenario.
- Verdict and reasoning: TEST_FAULT. The earlier steps, including regeneration and validation of S1 and S2, ran without error.
- Suggested action: same fix as AC-001.

### F014/AC-004 Revoking a token stops it authenticating
- Failing step: `And `ana`'s token status is no valid token`
- What the test does: `ThenAccountStatusNone(string user, string at)` is bound to `^`([^`]+)`'s token status(?: at (T))? is no valid token$`. `at` is absent, so 1 argument is supplied to 2 parameters.
- What the AC item / scenario / spec requires: acceptance.md line 128 has the same text as the scenario.
- Verdict and reasoning: TEST_FAULT.
- Suggested action: split the binding into the form with "at" and the form without it, or make the group always participate.

### F014/AC-010 Status and revocation without a valid token
- Failing step: `And `ana`'s token status is no valid token`
- What the test does: the same `ThenAccountStatusNone` binding error.
- What the AC item / scenario / spec requires: acceptance.md line 216 has the same text as the scenario.
- Verdict and reasoning: TEST_FAULT.
- Suggested action: same as AC-004.

### F014/AC-012 Token management affects only the acting user's own token
- Failing step: `And `ben`'s token status is a valid token issued at 2026-03-10T09:30:00Z that expires at 2026-04-09T09:30:00Z`
- What the test does: the same `ThenAccountStatusValid` binding error (3 of 5 arguments).
- What the AC item / scenario / spec requires: acceptance.md line 235 has the same text as the scenario.
- Verdict and reasoning: TEST_FAULT. Because of this error, the steps after it (ana's revocation and S5 staying valid) never ran.
- Suggested action: same fix as AC-001.

### F014/AC-024 Personal reads return no notes or reasons
- Failing step: `And a count of 20 push-ups was recorded on 2026-03-06`. A second binding problem follows in `Then the results are 2026-03-02 Met with 25, ...`.
- What the test does: `GoalGivenSteps.GivenCountRecorded(string amount, string date, string note)` is bound to `^a count of (\d+) push-ups was recorded on (D)(?: with the note "([^"]*)")?$`. With no note, only 2 arguments are supplied to 3 parameters. Reqnroll reports that the Then step has no binding in scope. F014's `ReadThenSteps.ThenTheResultsAre(string list, string names)` uses `^the results are (.+?)(, each with its goal's own name and habit name)?$`, and its optional second group is also absent here. The only other candidate, F012's `OtherThenSteps.ThenTheResultsAre`, is out of scope.
- What the AC item / scenario / spec requires: acceptance.md lines 408 to 418 match the scenario (the record with the note "Felt stiff", the record without a note, then the exact results).
- Verdict and reasoning: TEST_FAULT. Both bindings rely on optional groups that do not participate.
- Suggested action: fix both bindings with separate forms or groups that always participate.

### F014/AC-040 After expiry, status is no valid token and revocation still succeeds
- Failing step: `And `ana`'s token status is no valid token`
- What the test does: the same `ThenAccountStatusNone` binding error.
- What the AC item / scenario / spec requires: acceptance.md line 621 has the same text as the scenario.
- Verdict and reasoning: TEST_FAULT.
- Suggested action: same as AC-004.

<!-- WRITER-FEEDBACK:BEGIN -->
## Feedback for the test writer

All items share one cause. With Reqnroll, an optional regex capture group that does not match is not passed as an argument, so the method's parameter count no longer matches. Give each step form its own binding, or make every capture group always participate (it may match empty text).

1. `TokenSteps.ThenAccountStatusValid` (StepDefinitions/F014/TokenSteps.cs): the regex has optional `at` and `without` groups. It must bind all of these forms: "`X`'s token status is a valid token issued at T1 that expires at T2" (AC-001, AC-012), the same text with ", without Sn" added (AC-003), and the form with "at T". Affects AC-001, AC-003 and AC-012.
2. `TokenSteps.ThenAccountStatusNone` (TokenSteps.cs): the regex has an optional `at` group. It must also bind "`X`'s token status is no valid token" with no instant. Affects AC-004, AC-010 and AC-040.
3. `GoalGivenSteps.GivenCountRecorded` (StepDefinitions/F014/GoalGivenSteps.cs): the regex has an optional note group. It must also bind "a count of 20 push-ups was recorded on 2026-03-06" with no note. Affects AC-024.
4. `ReadThenSteps.ThenTheResultsAre` (StepDefinitions/F014/ReadThenSteps.cs): the regex has an optional ", each with its goal's own name and habit name" group. It must also bind "the results are 2026-03-02 Met with 25, 2026-03-04 Excused, 2026-03-06 Met with 20, and 2026-03-09, 2026-03-11 and 2026-03-13 Paused" without that suffix. Affects AC-024.

Check the other F014 bindings that use optional groups for the same problem, for example the optional `at` in other Then steps.
<!-- WRITER-FEEDBACK:END -->
