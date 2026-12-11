## Feedback for the test writer

All items share one cause. With Reqnroll, an optional regex capture group that does not match is not passed as an argument, so the method's parameter count no longer matches. Give each step form its own binding, or make every capture group always participate (it may match empty text).

1. `TokenSteps.ThenAccountStatusValid` (StepDefinitions/F014/TokenSteps.cs): the regex has optional `at` and `without` groups. It must bind all of these forms: "`X`'s token status is a valid token issued at T1 that expires at T2" (AC-001, AC-012), the same text with ", without Sn" added (AC-003), and the form with "at T". Affects AC-001, AC-003 and AC-012.
2. `TokenSteps.ThenAccountStatusNone` (TokenSteps.cs): the regex has an optional `at` group. It must also bind "`X`'s token status is no valid token" with no instant. Affects AC-004, AC-010 and AC-040.
3. `GoalGivenSteps.GivenCountRecorded` (StepDefinitions/F014/GoalGivenSteps.cs): the regex has an optional note group. It must also bind "a count of 20 push-ups was recorded on 2026-03-06" with no note. Affects AC-024.
4. `ReadThenSteps.ThenTheResultsAre` (StepDefinitions/F014/ReadThenSteps.cs): the regex has an optional ", each with its goal's own name and habit name" group. It must also bind "the results are 2026-03-02 Met with 25, 2026-03-04 Excused, 2026-03-06 Met with 20, and 2026-03-09, 2026-03-11 and 2026-03-13 Paused" without that suffix. Affects AC-024.

Check the other F014 bindings that use optional groups for the same problem, for example the optional `at` in other Then steps.
