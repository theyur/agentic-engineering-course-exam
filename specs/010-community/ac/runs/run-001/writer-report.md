# Writer report — F010 / run-001

## Build

success, 1 attempt (`dotnet build tests/HT.AcceptanceTests/HT.AcceptanceTests.csproj -p:AcRefMode=true -nologo -v q`: 0 warnings, 0 errors). No remaining errors.

## Coverage

All step definition classes are in `tests/HT.AcceptanceTests/StepDefinitions/F010/`, scoped `[Scope(Tag = "F010")]`.
Support is in `tests/HT.AcceptanceTests/Support/F010/` (F010Context, F010Driver, F010Database, F010Arrange, F010Checks,
F010Text, F010Hooks).

| AC tag | Scenario name | Step definition file(s) |
|---|---|---|
| AC-001 | A new account does not take part and has no public display name | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-002 | Taking part saves the name, and a participant without goals is in no band yet | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-003 | The public display name is saved trimmed | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-004 | An empty or blank name is refused and nothing changes | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-005 | A name of 30 characters after trimming is saved, one of 31 is refused | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-006 | A name with "@" is refused, after the length check | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-007 | A name another account holds is taken, ignoring case and surrounding spaces | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-008 | A participant's own name is not taken by themselves | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-009 | A rename frees the old name | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-010 | Turning participation off keeps the name and the private history | GivenSteps, WhenSteps, ParticipationThenSteps, GoalThenSteps |
| AC-011 | Turning participation off skips the name checks and keeps the stored name | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-012 | A former participant's name stays reserved | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-013 | A former participant takes part again with the kept name | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-014 | An administrator cannot read or change participation | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-015 | An administrator's refused attempt stores no name | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-016 | The anonymous visitor cannot read or change participation | WhenSteps, ParticipationThenSteps |
| AC-017 | Ten counted results with nine Met give "90%+"; Pending results are not counted | GivenSteps, WhenSteps, BandThenSteps |
| AC-018 | Nine counted results are not enough for a band | GivenSteps, WhenSteps, BandThenSteps, ParticipationThenSteps |
| AC-019 | The band limits are taken exactly | GivenSteps, WhenSteps, BandThenSteps |
| AC-020 | No rounding before comparing with a band limit | GivenSteps, WhenSteps, BandThenSteps |
| AC-021 | An Excused commitment is not counted | GivenSteps, WhenSteps, BandThenSteps, ParticipationThenSteps |
| AC-022 | The window is the 30 dates before the current date, and paused days are not counted | GivenSteps, WhenSteps, BandThenSteps |
| AC-023 | The counted results of all goals are taken together | GivenSteps, WhenSteps, BandThenSteps |
| AC-024 | Results of several goals are not rounded either | GivenSteps, WhenSteps, BandThenSteps |
| AC-025 | Results of goals on custom habits are not counted | GivenSteps, WhenSteps, BandThenSteps |
| AC-026 | An ended attempt's results count; its ending date belongs to no attempt | GivenSteps, WhenSteps, BandThenSteps |
| AC-027 | A correction shows on the next read | GivenSteps, WhenSteps, BandThenSteps |
| AC-028 | A participant who turns participation off leaves the bands at once | GivenSteps, WhenSteps, BandThenSteps |
| AC-029 | Taking part again brings the participant back with the kept history | GivenSteps, WhenSteps, BandThenSteps |
| AC-030 | Results dated before the first opt-in count at once | GivenSteps, WhenSteps, ParticipationThenSteps, BandThenSteps |
| AC-031 | A registered user who does not take part is in no band | GivenSteps, WhenSteps, BandThenSteps, ParticipationThenSteps |
| AC-032 | Names within a band are in alphabetical order, ignoring case | GivenSteps, WhenSteps, BandThenSteps |
| AC-033 | A participant reads their own band | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-034 | The window moves with the read time | GivenSteps, WhenSteps, BandThenSteps, ParticipationThenSteps |
| AC-035 | A per-week period is placed in the window by its Sunday | GivenSteps, WhenSteps, BandThenSteps |
| AC-036 | Each goal's window is on its own timeline | GivenSteps, WhenSteps, BandThenSteps, ParticipationThenSteps |
| AC-037 | The results of each attempt count; the dates between two attempts do not | GivenSteps, WhenSteps, BandThenSteps |
| AC-038 | A rename shows in the bands on the next read | GivenSteps, WhenSteps, BandThenSteps |
| AC-039 | Five contributors give the habit's band and count | GivenSteps, WhenSteps, PerformanceThenSteps |
| AC-040 | Four contributors give "Insufficient community data" | GivenSteps, WhenSteps, PerformanceThenSteps |
| AC-041 | One contributor gives "Insufficient community data" | GivenSteps, WhenSteps, PerformanceThenSteps |
| AC-042 | A registered user who does not take part is no contributor | GivenSteps, WhenSteps, PerformanceThenSteps |
| AC-043 | A participant in no band is no contributor | GivenSteps, WhenSteps, PerformanceThenSteps, BandThenSteps |
| AC-044 | A contributor needs a counted result on the habit; a Pending one is not enough | GivenSteps, WhenSteps, PerformanceThenSteps, BandThenSteps |
| AC-045 | A goal on a custom habit of the same name does not contribute | GivenSteps, WhenSteps, PerformanceThenSteps, BandThenSteps |
| AC-046 | The habit's aggregate is the mean of its contributors' community consistencies | GivenSteps, WhenSteps, PerformanceThenSteps |
| AC-047 | A contributor's goals on the habit are taken together | GivenSteps, WhenSteps, PerformanceThenSteps |
| AC-048 | A contributor who turns participation off leaves the count at once | GivenSteps, WhenSteps, PerformanceThenSteps |
| AC-049 | An Unpublished catalog habit has no performance, but its goals still count in the bands | GivenSteps, WhenSteps, ParticipationThenSteps, PerformanceThenSteps, BandThenSteps |
| AC-050 | The list holds every Published catalog habit in name order, and below the minimum all entries are alike | GivenSteps, WhenSteps, PerformanceThenSteps |
| AC-051 | A Draft catalog habit and an unknown identifier have no performance | GivenSteps, WhenSteps, ParticipationThenSteps, PerformanceThenSteps |
| AC-052 | Visitors, registered users and administrators read the same community views | GivenSteps, WhenSteps, BandThenSteps, PerformanceThenSteps |
| AC-053 | The band summary counts only participants in a band | GivenSteps, WhenSteps, BandThenSteps |
| AC-054 | With no participant in a band, every band is empty and every habit has insufficient data | GivenSteps, WhenSteps, BandThenSteps, PerformanceThenSteps |
| AC-055 | No private value of a participant appears in any community view | GivenSteps, WhenSteps, BandThenSteps, PerformanceThenSteps |
| AC-056 | The bands carry no percentage, result count or streak of a participant | GivenSteps, WhenSteps, BandThenSteps |
| AC-057 | A registered user reads only their own participation | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-058 | A participant who turns participation off is absent from bands, band counts and contributors | GivenSteps, WhenSteps, BandThenSteps, PerformanceThenSteps |
| AC-059 | Taking part does not change a goal's report | GivenSteps, WhenSteps, ParticipationThenSteps, GoalThenSteps |
| AC-060 | Demo community loading creates `demo8@example.com` to `demo15@example.com` and names nothing else in its results | GivenSteps, WhenSteps, DemoThenSteps |
| AC-061 | The demo bands hold on every day of the week | GivenSteps, WhenSteps, BandThenSteps |
| AC-062 | The demo catalog habit performance holds on every day of the week | GivenSteps, WhenSteps, PerformanceThenSteps |
| AC-063 | The demo participations | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-064 | Running demo community loading again changes nothing | GivenSteps, WhenSteps, DemoThenSteps, BandThenSteps |
| AC-065 | Without a valid demo password demo community loading creates nothing | GivenSteps, WhenSteps, DemoThenSteps, BandThenSteps |
| AC-066 | `demo1@example.com` to `demo7@example.com` do not take part | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-067 | A demo account whose public display name is taken is not created | GivenSteps, WhenSteps, DemoThenSteps |
| AC-068 | A goal on a catalog habit that is not Published is left out | GivenSteps, WhenSteps, DemoThenSteps, BandThenSteps, PerformanceThenSteps |
| AC-069 | A catalog habit published again shows its performance again | GivenSteps, WhenSteps, PerformanceThenSteps |
| AC-070 | A public display name may equal another account's account name | GivenSteps, WhenSteps, ParticipationThenSteps |
| AC-071 | Each result is judged by the settings of its date | GivenSteps, WhenSteps, BandThenSteps |
| AC-072 | An existing demo email is left unchanged and the other demo accounts are still created | GivenSteps, WhenSteps, DemoThenSteps, ParticipationThenSteps, BandThenSteps, PerformanceThenSteps |

## Unexpressible steps

None.

## Cross-feature changes

None.

## Missing packages

None.

## Interpretations and assumptions

- All items, setup time: acceptance.md runs setup that gives no time "at the earliest time the item gives". Reqnroll does
  not expose a scenario's later steps, so the setup time is the earliest time given so far, including the time of the
  step being run (a goal's creation time D 08:00, or the step's own "at T"), and the read time 2026-11-30T12:00:00Z
  when no step has given a time yet. For the six items where a later step gives an earlier time than the steps before
  it, F010Arrange holds that earliest time, read from the Gherkin: AC-035 (2026-10-19T08:00Z), AC-036
  (2026-10-30T12:00Z), AC-046 rows 01 and 02 and AC-047 row 02 (2026-11-08T08:00Z), AC-055 (2026-11-18T08:00Z).
- All items, suffix and the item's administrator: the suffix is computed from the scenario's `@AC-NNN` tag and its
  Examples column `n` (acceptance.md, "Names of their own"). The item's catalog habits (any catalog habit name ending
  with the suffix) are created and published by `admin-{suffix}@example.com`, which is created when first needed. Seed
  habits (`Yoga`, `Reading`, `Walking`) are never created; their identifiers come from the performance list entry with
  that name, or from the administrator's catalog list (AC-068's unpublish).
- AC-017 and the other band items: "N is in B" identifies band B by the `BandView.Label` text from the Gherkin
  ("90%+", …) and checks N is listed once there and in no other band. For `ConsistencyBand` fields (participation's
  band now, a habit's band) the Gherkin label is mapped to the enum value of that band (spec "Band limits").
- AC-039 and other performance items: "the band B and the contributor count N" checks `IsSufficient`, `Band` and
  `Contributors`. "\"Insufficient community data\" with no band and no contributor count" checks `IsSufficient` false,
  `Band` and `Contributors` null, and that the text "Insufficient community data" is the `BandText` or the
  `ContributorsText` of the entry (the view does not say which field carries it).
- Participation phrases: "not taking part" also checks that no band is given; "taking part … and \"Not in a band yet: …\""
  checks that no band is given and that `BandText` is that text.
- Then steps that name a view without "read at T" use the read of the item's When step when that step read the view,
  and otherwise read it at the When step's time (acceptance.md, "Time": a Then step may also read).
- AC-052: the community view use cases take no acting user (FR-011: same content for everyone), so "each audience
  reads" is the same call made once per audience after that audience is signed in (the anonymous visitor is not); the
  three reads are compared with the views' own equality.
- AC-050: "differ only in the catalog habit they name" compares every field of the two entries except `Habit` and
  `HabitName` (and checks the identifiers differ).
- AC-055: the private values are looked for, ignoring case, in Paula's band entry (her listed name), and in every text
  field of the two list entries and the two performances, leaving out the habit identifier (as the step says).
- AC-056: Ada's entry is the listed name itself; the step checks it equals "AdaX056" and contains none of the quoted
  values.
- AC-060: "its results contain no other result" means the results are exactly the 24 lines the step before named (a
  top-level message of the task, if any, counts as a result).
- AC-060, AC-067, AC-068, AC-072: "for each of … its results contain (email, A), (email, B) and (email, C), in this
  order" checks that those results occur for each email in that order; AC-064's "its results are … for each of …, and
  no other result" compares the whole list in the order the emails are written.
- AC-062: "every other entry" is every list entry other than the ones the item's earlier Then steps named (`Yoga`,
  `Reading`, `Walking`).
- AC-010: the history entries are compared by date (date, state, and the Yes/No of the single record or no record),
  without relying on the order the history returns them in.
- AC-021, AC-055: "excuses D …", "pauses …", "ends …", "starts a new attempt …", "changes the settings …" and the
  record steps must succeed (acceptance.md: "Each of these succeeds"); the steps assert their success outcome.

## Feedback addressed

None.
