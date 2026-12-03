# Writer report — F010 / run-002
## Build
success, 1 attempt (`dotnet build tests/HT.AcceptanceTests/HT.AcceptanceTests.csproj -p:AcRefMode=true -nologo -v q`), 0 warnings, 0 errors.

## Coverage
All step definitions are in `tests/HT.AcceptanceTests/StepDefinitions/F010/`. Every scenario uses `GivenSteps.cs` and `WhenSteps.cs`. The table lists the Then file(s) each scenario mainly uses. Support code is in `tests/HT.AcceptanceTests/Support/F010/`.

| AC tag | Scenario name | Step definition file(s) |
|---|---|---|
| AC-001 | A new account does not take part and has no public display name | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-002 | Taking part saves the name, and a participant without goals is in no band yet | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs, BandThenSteps.cs |
| AC-003 | The public display name is saved trimmed | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-004 | An empty or blank name is refused and nothing changes | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-005 | A name of 30 characters after trimming is saved, one of 31 is refused | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-006 | A name with "@" is refused, after the length check | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-007 | A name another account holds is taken, ignoring case and surrounding spaces | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-008 | A participant's own name is not taken by themselves | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-009 | A rename frees the old name | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-010 | Turning participation off keeps the name and the private history | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs, GoalThenSteps.cs |
| AC-011 | Turning participation off skips the name checks and keeps the stored name | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-012 | A former participant's name stays reserved | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-013 | A former participant takes part again with the kept name | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-014 | An administrator cannot read or change participation | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-015 | An administrator's refused attempt stores no name | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-016 | The anonymous visitor cannot read or change participation | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-017 | Ten counted results with nine Met give "90%+"; Pending results are not counted | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-018 | Nine counted results are not enough for a band | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-019 | The band limits are taken exactly | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-020 | No rounding before comparing with a band limit | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-021 | An Excused commitment is not counted | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-022 | The window is the 30 dates before the current date, and paused days are not counted | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-023 | The counted results of all goals are taken together | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-024 | Results of several goals are not rounded either | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-025 | Results of goals on custom habits are not counted | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-026 | An ended attempt's results count; its ending date belongs to no attempt | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-027 | A correction shows on the next read | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs, PerformanceThenSteps.cs |
| AC-028 | A participant who turns participation off leaves the bands at once | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-029 | Taking part again brings the participant back with the kept history | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-030 | Results dated before the first opt-in count at once | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-031 | A registered user who does not take part is in no band | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-032 | Names within a band are in alphabetical order, ignoring case | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-033 | A participant reads their own band | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-034 | The window moves with the read time | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-035 | A per-week period is placed in the window by its Sunday | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-036 | Each goal's window is on its own timeline | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-037 | The results of each attempt count; the dates between two attempts do not | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-038 | A rename shows in the bands on the next read | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-039 | Five contributors give the habit's band and count | GivenSteps.cs, WhenSteps.cs, PerformanceThenSteps.cs |
| AC-040 | Four contributors give "Insufficient community data" | GivenSteps.cs, WhenSteps.cs, PerformanceThenSteps.cs |
| AC-041 | One contributor gives "Insufficient community data" | GivenSteps.cs, WhenSteps.cs, PerformanceThenSteps.cs |
| AC-042 | A registered user who does not take part is no contributor | GivenSteps.cs, WhenSteps.cs, PerformanceThenSteps.cs |
| AC-043 | A participant in no band is no contributor | GivenSteps.cs, WhenSteps.cs, PerformanceThenSteps.cs |
| AC-044 | A contributor needs a counted result on the habit; a Pending one is not enough | GivenSteps.cs, WhenSteps.cs, PerformanceThenSteps.cs |
| AC-045 | A goal on a custom habit of the same name does not contribute | GivenSteps.cs, WhenSteps.cs, PerformanceThenSteps.cs |
| AC-046 | The habit's aggregate is the mean of its contributors' community consistencies | GivenSteps.cs, WhenSteps.cs, PerformanceThenSteps.cs |
| AC-047 | A contributor's goals on the habit are taken together | GivenSteps.cs, WhenSteps.cs, PerformanceThenSteps.cs |
| AC-048 | A contributor who turns participation off leaves the count at once | GivenSteps.cs, WhenSteps.cs, PerformanceThenSteps.cs |
| AC-049 | An Unpublished catalog habit has no performance, but its goals still count in the bands | GivenSteps.cs, WhenSteps.cs, PerformanceThenSteps.cs, BandThenSteps.cs |
| AC-050 | The list holds every Published catalog habit in name order, and below the minimum all entries are alike | GivenSteps.cs, WhenSteps.cs, PerformanceThenSteps.cs |
| AC-051 | A Draft catalog habit and an unknown identifier have no performance | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs, PerformanceThenSteps.cs |
| AC-052 | Visitors, registered users and administrators read the same community views | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs, PerformanceThenSteps.cs |
| AC-053 | The band summary counts only participants in a band | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-054 | With no participant in a band, every band is empty and every habit has insufficient data | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs, PerformanceThenSteps.cs |
| AC-055 | No private value of a participant appears in any community view | GivenSteps.cs, WhenSteps.cs, PerformanceThenSteps.cs |
| AC-056 | The bands carry no percentage, result count or streak of a participant | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-057 | A registered user reads only their own participation | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-058 | A participant who turns participation off is absent from bands, band counts and contributors | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs, PerformanceThenSteps.cs |
| AC-059 | Taking part does not change a goal's report | GivenSteps.cs, WhenSteps.cs, GoalThenSteps.cs |
| AC-060 | Demo community loading creates `demo8@example.com` to `demo15@example.com` and names nothing else in its results | GivenSteps.cs, WhenSteps.cs, DemoThenSteps.cs |
| AC-061 | The demo bands hold on every day of the week | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-062 | The demo catalog habit performance holds on every day of the week | GivenSteps.cs, WhenSteps.cs, PerformanceThenSteps.cs |
| AC-063 | The demo participations | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-064 | Running demo community loading again changes nothing | GivenSteps.cs, WhenSteps.cs, DemoThenSteps.cs |
| AC-065 | Without a valid demo password demo community loading creates nothing | GivenSteps.cs, WhenSteps.cs, DemoThenSteps.cs |
| AC-066 | `demo1@example.com` to `demo7@example.com` do not take part | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-067 | A demo account whose public display name is taken is not created | GivenSteps.cs, WhenSteps.cs, DemoThenSteps.cs |
| AC-068 | A goal on a catalog habit that is not Published is left out | GivenSteps.cs, WhenSteps.cs, DemoThenSteps.cs |
| AC-069 | A catalog habit published again shows its performance again | GivenSteps.cs, WhenSteps.cs, PerformanceThenSteps.cs |
| AC-070 | A public display name may equal another account's account name | GivenSteps.cs, WhenSteps.cs, ParticipationThenSteps.cs |
| AC-071 | Each result is judged by the settings of its date | GivenSteps.cs, WhenSteps.cs, BandThenSteps.cs |
| AC-072 | An existing demo email is left unchanged and the other demo accounts are still created | GivenSteps.cs, WhenSteps.cs, DemoThenSteps.cs |

## Unexpressible steps
None.

## Cross-feature changes
None.

## Missing packages
None.

## Interpretations and assumptions
- All ACs: a When step with no "at T" runs at the feature's fixed read time (`F010Driver.ReadTime`), as in run-001. This run did not change it.
- AC-021 and others: "excuses D without a reason" (no "of that goal") applies to the account's only goal, "the goal", as in run-001.

## Feedback addressed
- Item 1 (the optional `^(?:at (T) )?` prefix in `WhenSteps.cs`): I split each of the 8 steps into two bindings. One is `^at (T) …$` with a `string time` parameter. The other has no time prefix and no time parameter. Both call one private method that takes a `string? time`. The steps are reads the participation, takes part as, turns participation off, turns participation off with the name, reads the bands, reads the band summary, reads the bands and the band summary, and reads the catalog habit performance list. Every pattern is anchored with `^…$`, so the two forms of a step can never match the same text.
- Item 2 (`( of that goal)?` in `GivenAtTimeExcuses`): I changed it to the always-matching group `((?: of that goal)?)`. The parameter is now a non-nullable `string`, and an empty value means "the goal".
- Item 3 (check every other F010 pattern): I reviewed every `[Given]`, `[When]` and `[Then]` pattern in `StepDefinitions/F010/`, and there are none in `Support/F010/`. No other optional or alternated capturing group can drop out of a match. The remaining optional parts are non-capturing groups inside groups that always match, or non-capturing alternations: GivenSteps lines 78, 96 and 158, ParticipationThenSteps line 19, BandThenSteps line 28, the `(?:the catalog habit )?` in the WhenSteps performance-of step, and the `(?:the catalog habit performance list|it)` in PerformanceThenSteps lines 100 and 107. The Then bindings have no such capturing group.
