# Data model: Showcase demo account

No schema change. The account and its data are stored in the existing tables through the existing writer
(research R-01). This file gives the demo data as values of the existing types, and the derived figures.

## Account

| Field | Value |
|---|---|
| Email | `demo23@example.com` (`DemoShowcaseService.DemoEmail`) |
| Password | the configured demo password |
| Account name | none |
| Time zone | the installation's default (`InstallationTimeZone`, UTC on the hosted demo) |
| Community participation | on; public display name "John Doe" (`DemoShowcase.PublicName`), key "JOHN DOE" |
| Created at | the run time |

## Goals (`DemoPauseGoal` → `DemoHistoryGoal` → `DemoGoal.OnCatalogHabit(habit, [Published], target, ownName: null, start: R − 104)`)

| # | Catalog habit | Target (`GoalTargetFields`) | Kind | Derived name (`GoalNames`) |
|---|---|---|---|---|
| 1 | Yoga | Build, YesNo, FixedDays {Mon, Wed, Fri} | commitment-based | Yoga, 3 days a week |
| 2 | Language practice | Build, Duration 15 Minutes, FixedDays all seven | commitment-based | Language practice, 15 min daily |
| 3 | Saving money | Build, Count 100 "dollars", Times 1 per Week | period-based (week) | Saving money, 100 dollars, once a week |
| 4 | Alcohol | Reduce, Count 3 "drinks", Times 1 per Week | period-based (week) | Alcohol, at most 3 drinks, once a week |
| 5 | Watching TV | Reduce, Duration 60 Minutes, Times 1 per Day | period-based (day) | Watching TV, at most 60 min a day |

A goal whose catalog habit is not Published is left out with all its data (FR-004).

## Dates

- R: the run date in the default time zone; "R − k" = `R.AddDays(-k)`.
- V: `R − 56` moved back to its Monday; the vacation is V to V + 6 (within R − 62 … R − 50).
- Yoga day: Monday, Wednesday or Friday; `FirstYogaDayOnOrAfter(d)`.
- Records end at R − 2; nothing on R − 1 or R.

## Exemptions

| Goal | Excusals (`DemoExcusal`) | Pauses (`DemoGoalPause`) |
|---|---|---|
| Yoga | FirstYogaDay(R − 90) "Dentist appointment."; FirstYogaDay(R − 20) "Work trip." | V … V + 6 "Vacation." |
| Language practice | — | V … V + 6 "Vacation." |
| Saving money | — | V … V + 6 "Vacation." |
| Alcohol, Watching TV | — | — |

## Records and notes (`DemoRecord`, `DemoNote`)

| Goal | Default | Exceptions | Notes (entry → text) |
|---|---|---|---|
| Yoga | "Yes" on every Yoga day R − 104 … R − 2 | none on the two excused days, on FirstYogaDay(R − 75) and FirstYogaDay(R − 12), in the pause; "No" on FirstYogaDay(R − 35) | FirstYogaDay(R − 35) → "Back pain." |
| Language practice | 20 min Sat/Sun, 15 min otherwise, R − 104 … R − 2 | 10 min R − 80, R − 40; 12 min R − 9; none R − 70, R − 69, R − 15, in the pause | R − 80 → "Tired after work."; R − 15 → "Forgot, long day at work." |
| Saving money | 100 on the Friday of each week whose Friday ≤ R − 2 | 150 week ∋ R − 98; 60 week ∋ R − 63; 80 week ∋ R − 21; none week ∋ R − 84 and week V | Monday of week ∋ R − 98 → "Bonus month."; Monday of week ∋ R − 63 → "Car repair this week." |
| Alcohol | 2 on the Saturday of each week whose Saturday ≤ R − 2 | week V: 3 on Wednesday + 3 on Saturday; week ∋ R − 28: 4; week ∋ R − 14: 0; none week ∋ R − 77 | V → "Vacation."; Monday of week ∋ R − 28 → "Friend's birthday."; Monday of week ∋ R − 14 → "Dry week." |
| Watching TV | 40 min Mon–Fri, 60 min Sat/Sun, R − 104 … R − 2 | 0 min V … V + 6; 120 R − 95; 90 R − 66; 150 R − 18; none R − 45, R − 44, R − 6 | V → "No TV on vacation."; R − 95 → "Football final."; R − 18 → "Movie marathon." |

Only weeks from the goal's first evaluated week (the first Monday on or after R − 104) get records. Week records whose
Friday or Saturday falls in the pause are not written for paused goals (Saving money); Alcohol is not paused.

## Derived (never stored)

- Evaluation states, consistency (rounded down), streaks and trend bar counts per goal: plan "Expected figures".
- Community: John's counted results in the ADR 0028 window; "Yoga" performance on the whole demo data; both via
  `CountedResults` and `CommunityFigures`.
- `DemoCommunityExpectations.WholeDemoDataPerformance`: slice 9's expected performance merged with
  `DemoShowcase.CommunityContributions` (research R-04). Check 10's bands are not merged.

## Validation (inherited)

`DemoPauseGoal` refuses two excusals on one date and overlapping pauses; `DemoGoalPause` refuses last before first;
`DemoHistoryGoal` refuses a goal not on a catalog habit; `PublicDisplayName.TryCreate` checks "John Doe" (a failure is
a programming error, thrown as in `DemoCommunity.NameOf`); `GoalTarget.TryCreate` checks each target.
