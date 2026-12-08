# Critic pass 1: spec for 013-showcase-demo

**Verdict**: REVISE
**Date**: 2026-12-07
**Reviewed**: specs/013-showcase-demo/spec.md, specs/013-showcase-demo/checklists/requirements.md

Verified by simulation for R = 2026-12-14 to 2026-12-20 (one run per weekday), using the evaluation rules in
`src/HT.Domain/Evaluation/Evaluator.cs` (a commitment, day or week is final 48 h after its end, so dates up to
R − 3 and weeks whose Sunday is up to R − 3 are final when read during R), `GoalTimeline.FirstWeekStart` (the first
Monday on or after the start date) and ADR 0024/0028. John's counted results come to 68 of 75 on every weekday
(Yoga 10/11, Language practice 26/28, Watching TV 26/28, Saving money 3/4, Alcohol 3/4), which puts him in "90%+".
The Yoga mean with 6 contributors comes to 0.9432 on every weekday, so it stays in "90%+". The five FR-006 dates never
collide with each other or with the pause, and every state of FR-010 is present on every weekday. So FR-012's
outcomes hold. The notes below cover what does not.

## Notes

### MAJOR-1: The existing smoke check 10 and its host test expect "Yoga" with 5 contributors, which this slice makes false
- **Where**: spec.md OD-5 (lines 30-33), FR-011 (lines 182-184), HP-003 (lines 202-203), HP-004 (lines 204-207), SC-005 (line 234).
- **Against**: slice 9 `specs/010-community/spec.md` HP-012 (the hosted smoke check MUST check "Yoga" with "90%+"
  and "5 contributors"); `tools/HT.SmokeCheck/SmokeCheckRunner.cs:734-756` (check 10 parts 5 to 7 compare each
  row with `DemoCommunity.ExpectedPerformance`); `src/HT.Application/Operator/DemoCommunity.cs:72-77`
  (`(Yoga, NinetyPlus, 5)`); `tests/HT.UiTests/Host/SmokeCheckHostTests.cs:38-88` (a freshly seeded host, which
  runs every startup task, must give `PASS demo community demo8@example.com (8 of 8)` and exactly the listed
  check names); `docs/operations/hosted-demo.md:258` ("Yoga" with "90%+" and "5 contributors").
- **Reasoning**: Once demo showcase loading runs after the other startup tasks, the Community page on the hosted
  demo and on `HT-UI-SMOKE` shows "6 contributors" for Yoga. Check 10's part for Yoga then fails, so the existing
  host test `A_freshly_seeded_host_passes_every_check` and every deployment or refresh fail (ADR 0015: the smoke
  check decides success). HP-004 adds a second expectation for the same row (6 contributors), and in the same run it
  contradicts the first one (5 from `DemoCommunity.ExpectedPerformance`). Changing `DemoCommunity.ExpectedPerformance`
  is no way out either: slice 9 FR-031 fixes it, and so do `DemoCommunityTests` and `DemoCommunityLoadingTests`,
  which compute it from `DemoCommunity.For` alone. FR-011 also says every earlier task stays unchanged. The spec has
  no "earlier requirements and tests this slice changes" section, unlike slice 9
  (`specs/010-community/spec.md`, "Earlier requirements and tests this slice changes"). Nothing in the spec says that
  slice 9 HP-012 is amended, that check 10 and its host test change, or that the check-name list gains an entry.
  HP-003 covers only the startup-log tests, and the operator guide is not in HP-006. SC-005 cannot be met as written.

### MAJOR-2: No outcome when the public display name "John Doe" is already taken
- **Where**: spec.md FR-001 (lines 118-123), FR-002 (lines 124-127), FR-003 (lines 128-130), US3 (lines 90-95).
- **Against**: slice 9 D-5 and FR-002 step 6 (public display names are unique across all accounts, ignoring case,
  and stay reserved); slice 9 FR-031 (`specs/010-community/spec.md:609-612`: the demo account is then "not created
  at all", result "public display name already taken"); `src/HT.Application/Operator/OperatorTexts.cs:23`
  (`DemoDisplayNameTaken`); `DemoCommunityService.cs:85-91` (outcome `DisplayNameTaken`); ADR 0013 (private demo
  data only as one whole with the account).
- **Reasoning**: FR-003 lists only "created", "demo goals added" and "demo records added", and FR-001 adds "already
  exists" and the two password results. FR-002 requires participation under "John Doe" as part of one whole. The
  database enforces the uniqueness, so on any installation where another account holds "John Doe" (a local
  database, or a registered user on the hosted demo before a refresh) the task can neither create that whole nor
  give a defined result. It can only fault (HP-001), or create the account without its participation, which
  breaks FR-002 and ADR 0013. The precedent task specifies this case explicitly. Here it is left open, and it
  changes the result set, the log lines (HP-001/HP-003) and the deployment check (HP-002).

### MAJOR-3: OD-1's reason for skipping the AC flow contradicts ADR 0003 and the roadmap rule it cites
- **Where**: spec.md OD-1 (lines 16-19), HP-006 (lines 210-212, "the roadmap gets the slice row (OD-1)"); checklist Notes (line 37).
- **Against**: `docs/roadmap.md:49-52` (only "a slice whose spec finds no behavior on the AC surface (ADR 0003)"
  skips the three AC states); ADR 0003 Decision ("AC surface: `HT.Application`: its use cases are what the AC tests
  call"); `.workflow/config.json` `acSurfaceProjects` (HT.Application, HT.Domain, HT.Persistence); spec.md OD-2
  (lines 20-21: every existing demo account is fixed by locked acceptance criteria); the locked F010, F011 and F012
  `.feature` files ("When demo community loading runs …", "When demo suggestion loading runs …", "When demo
  administration loading runs …").
- **Reasoning**: Demo showcase loading is an `HT.Application` operator capability with observable results ("created",
  "already exists", the two password refusals: US3-AS1 and AS2, FR-001 and FR-003). Every earlier demo loading task
  of the same shape is on the AC surface and covered by locked scenarios, as OD-2 itself says. So "a slice with
  nothing on the AC surface of its own" is not true, and the roadmap rule OD-1 relies on does not apply. The
  owner's decision to skip the AC flow stands, but the spec presents it as compliance with the rule, not as an
  exception to it. HP-006 would then record the roadmap row under a rule whose condition is not met, and nothing
  records the exception (no ADR 0003 amendment, no roadmap note).

### MINOR-1: Notes on per-week goals are placed on days, but a note belongs to the whole week
- **Where**: spec.md FR-008 (lines 158-163), FR-009 "Alcohol" (lines 165-168: "with the note 'Vacation.' on the Wednesday", "4 drinks on its Saturday with the note …", "0 drinks on its Saturday with the note …").
- **Against**: slice 5 FR-007 and D-9 (`specs/005-recording-and-evaluation/spec.md:520`, `:840`: a commitment or
  evaluation period has at most one note, and the note belongs to the period, not to a record);
  `src/HT.Application/Operator/DemoNote.cs` (the note is keyed by "the day, or a week's Monday").
- **Reasoning**: For "Alcohol" and "Saving money" the entry is the Monday-to-Sunday week. A note "on the Wednesday"
  or "on its Saturday" cannot be stored or shown on that day. The wording describes a data shape the model does not
  have, and the plan has to reinterpret it.

### MINOR-2: The "Vacation." alcohol week does not line up with the vacation on every weekday
- **Where**: spec.md OD-4 (lines 28-29), US1-AS3 (lines 57-58, "the Reduce goals show the vacation week as counted"), FR-009 (lines 165-167).
- **Against**: FR-005 (pause R − 56 to R − 50); simulation over the seven weekdays of R.
- **Reasoning**: The week containing R − 53 falls differently around the pause depending on the weekday of R. When
  R is a Thursday, its Wednesday (R − 57, with the note "Vacation.") is the day before the pause starts. When R is
  a Friday or Saturday, its Saturday with 3 drinks (R − 48 or R − 49) is after the pause ends. On 6 of 7 weekdays
  the 7-day pause spans two Monday-to-Sunday weeks, so "the vacation week" in US1-AS3 and OD-4 does not name one
  week. The edge case at line 99-101 says the data is well formed on every weekday. It is valid, but on some weekdays
  the narrative the spec states (a vacation note inside the vacation, the vacation's cost on Alcohol) does not hold.

### MINOR-3: The partial-pause edge case treats a decided rule as open, and "evaluated week" is ambiguous for paused weeks
- **Where**: spec.md Edge Cases (lines 104-105), FR-005 (line 146), FR-008 (line 158, "each evaluated week … nothing in the pause"), US1-AS3 (line 58, "the vacation week as Paused").
- **Against**: ADR 0024 Decision (a per-week period is Paused as a whole, whatever its records, while at least one
  of its dates is paused).
- **Reasoning**: ADR 0024 decides the case, so "the data does not depend on which way that falls" suggests an open
  question that does not exist. The concrete effect is not stated either. On 6 of 7 weekdays (every R except a
  Monday) "Saving money" has two Paused weeks, and for one of them the Friday is outside the pause dates. Whether that
  Friday gets its 100-dollar record depends on whether a Paused week counts as an "evaluated week" in FR-008. The
  spec does not say, and the singular "the vacation week as Paused" in US1-AS3 is wrong for "Saving money" on those
  weekdays.

### MINOR-4: "Filled" trend and the 2026-09-01 start are imprecise for per-week goals
- **Where**: spec.md SC-002 (line 229), US1-AS2 (line 55, "a filled trend"), SC-001 (lines 226-228, "from 2026-09-01 on all five goals").
- **Against**: slice 6 FR-006 (`specs/007-personal-reports/spec.md:521-548`: last 12 weekly bars; a bar whose week
  has no record has no value); `GoalTimeline.FirstWeekStart` (first Monday on or after the start date).
- **Reasoning**: Within the last 12 weekly bars, "Saving money" always has the paused week without a record (8 weeks
  back), and "Alcohol" has the R − 77 week without a record (11 weeks back, the oldest bar). On most weekdays the
  current week also has no record yet. If "filled" means every bar has a value, SC-002 is false by construction. If
  it means the full number of bars (slice 6's usage), it should say so. Also, the history of the per-week goals
  starts on 2026-09-07, not 2026-09-01, for R = 2026-12-14.

### MINOR-5: FR-010's "Missed-adjacent context" is undefined and cannot be tested
- **Where**: spec.md FR-010 (lines 178-179).
- **Against**: FR-006 to FR-009 (no Missed result has a note: the Yoga misses, Language practice R − 70, R − 69 and
  R − 15, Watching TV R − 45, R − 44 and R − 6, Alcohol R − 77, Saving money R − 84); SPEC §5.2 ("context for missed
  or partial results").
- **Reasoning**: FR-010 says a unit test checks FR-010, but "Missed-adjacent" names no checkable condition, and
  none of the data's notes is on a Missed result. The requirement can be neither confirmed nor refuted.

### MINOR-6: The goal names are ambiguous
- **Where**: spec.md FR-004 (lines 134-141: "these five goals … 'Yoga' … names and target texts follow slice 4"), US1-AS3 (line 57, "the goal 'Yoga'"), HP-004 (line 204, "find the five goals of FR-004").
- **Against**: slice 4 FR-010 (`specs/004-goals/spec.md:714-716`: a goal without a name of its own is named
  "{habit}, {target text}"); slice 4 "Target text and kind" (lines 192-198); `DemoPauses.GoalNames` (the precedent
  derives "Meditation, 10 min daily").
- **Reasoning**: The quoted labels read like names of the goals' own, but "names follow slice 4" implies the derived
  names: "Yoga, 3 days a week", "Language practice, 15 min daily", "Saving money, 100 dollars, once a week",
  "Alcohol, at most 3 drinks, once a week" and "Watching TV, at most 60 min a day". The spec gives only one of the
  five target texts. HP-004's smoke check, and FR-003/HP-005's ban on goal names in output, depend on which names
  are meant.

### MINOR-7: "John Doe" departs from the demo naming rule without saying so
- **Where**: spec.md OD-5 (line 30), Assumptions (lines 243-244, "meets the 'visibly synthetic' rule").
- **Against**: slice 9 FR-031 (`specs/010-community/spec.md:638-639`: "Public display names start with 'Demo' so
  that they are visibly synthetic"); `CONTEXT.md:50` ("Demo account … NOT a real person's account (it carries no
  real name …)"); constitution VI ("visibly synthetic (no real people …)").
- **Reasoning**: The owner chose the name, but the spec asserts compliance and does not acknowledge the earlier
  rule. "John Doe" does not start with "Demo", and it has the form of a real person's name, which the CONTEXT.md
  NOT-boundary excludes. HP-006 updates "Demo account" only to add the email, not this boundary.

### MINOR-8: SC-004 is stated too broadly, because the shared community figures change
- **Where**: spec.md SC-004 (lines 232-233), FR-012 (line 193).
- **Against**: slice 9 FR-031 (`specs/010-community/spec.md:628-635`: band summary "2, 2, 1 and 1", Yoga 5
  contributors, mean 95%); simulation (John in "90%+").
- **Reasoning**: Each earlier account's own figures stay the same, but the Community page's band summary becomes
  3, 2, 1, 1, the visitor Home's BandSummary changes with it, and Yoga's mean and count change. Those are earlier
  demo figures that slice 9 states for "any day". SC-004 and FR-012 ("the bands of the other demo participants do
  not change") do not acknowledge this.

### MINOR-9: Decisions bypass the constitution's Clarifications section and skip /speckit-clarify, without saying so
- **Where**: spec.md "Owner decisions (2026-12-07)" (line 14); checklist Notes (line 37, "the next step is the critic review, then `/speckit-plan`").
- **Against**: constitution "Decision Discipline" (the answer is "recorded in the spec's `## Clarifications` section
  with its date"); constitution "Workflow and Quality Gates" (specify → clarify → plan → …).
- **Reasoning**: The spec has no `## Clarifications` section, and the checklist plans to skip clarify. Neither is
  marked as an exception, so `/speckit-plan`'s Constitution Check has nothing to cite.

### MINOR-10: OD-2's list of locked features is incomplete
- **Where**: spec.md OD-2 (lines 20-21).
- **Against**: `tests/HT.AcceptanceTests/Features/F009/goal-changes.feature` (11 lines on "demo goal-change
  loading", demo7); `Features/F002/habit-catalog.feature` (demo loading lines); slice 9 FR-030 (lists F009 among
  the locked features).
- **Reasoning**: F009, which fixes `demo7@example.com`, and F002 are missing from "F001, F004, F005, F007, F008,
  F010, F011, F012". This weakens the factual basis of OD-2 and of the ADR 0036 it feeds.

### MINOR-11: The new smoke check's output has no privacy requirement
- **Where**: spec.md HP-004 (lines 204-207), HP-005 (lines 208-209), FR-003 (lines 129-130).
- **Against**: slice 9 HP-012 and `SmokeCheckHostTests` (lines 13-25: the smoke check output never contains a demo
  goal name, note, amount, public display name, catalog habit, band or figure); `SmokeCheckRunner` check 10
  remarks ("the reason … holds counts, a path or a status only").
- **Reasoning**: FR-003 covers task results and logs, and HP-005 covers logs, exception messages and error pages.
  Nothing requires the new check's output to leave out `demo23`'s goal names, "John Doe", the band or the figures,
  which every earlier slice required explicitly.

### MINOR-12: "skipped" appears in a note next to Excused data
- **Where**: spec.md FR-006 (line 151, note "Back pain, skipped." on a "No" result).
- **Against**: constitution I ("Synonyms for defined terms MUST NOT appear (e.g. … 'skipped' for Excused …)" in
  spec text).
- **Reasoning**: The result is Failed, not Excused, but it sits beside two Excused Yoga commitments. "Skipped" is
  exactly the synonym the constitution names, so the note invites the confusion the principle exists to prevent.

### MINOR-13: The assumption lets the plan change the FRs, and the checklist overstates the spec
- **Where**: spec.md Assumptions (lines 245-246, "adjusts FR-006 to FR-009 only if FR-012 fails"); checklist lines 9-11, 17, 30.
- **Against**: CLAUDE.md "Source of truth" (stop and ask; don't silently diverge); MINOR-4 to MINOR-6 above; FR-010
  ("a unit test pins them"), HP-004 ("the new port", `SmokeCheckCoverage`).
- **Reasoning**: A plan that rewrites the data requirements would change the spec without the owner. FR-012 does in
  fact hold (68/75, mean 0.9432), so the clause is unnecessary. The checklist marks "testable and unambiguous" and
  "no implementation details" as met, but the spec contains undefined terms and test or port details inside the FRs.

### MINOR-14: "Planned gaps" from the input is not traced
- **Where**: spec.md Input (lines 9-12), FR-005 to FR-009.
- **Against**: the user description ("missed records, incomplete execution, planned gaps, excuses and one week-long vacation").
- **Reasoning**: Missed records, partial results, excusals and the vacation each map to a rule. "Planned gaps" maps
  to none, and the spec does not say whether it is covered by the excusals, the unrecorded days or something else.
  The reader cannot confirm the input is fully covered.

## Summary
3 MAJOR, 14 MINOR. The data itself is sound. The simulation over all seven weekdays confirms that the FR-006 dates
never collide, every state of FR-010 is present, John qualifies in "90%+" with 68 of 75, and Yoga stays in "90%+"
with 6 contributors (mean 0.9432). What blocks the spec is how the slice fits what already exists. The shipped
smoke check 10, its host test and slice 9 HP-012 hard-require Yoga with 5 contributors, and the spec neither amends
them nor reconciles them with HP-004's 6 (MAJOR-1). The closed result set ignores the known "public display name
already taken" case (MAJOR-2). The reason given for skipping the AC flow is factually wrong under ADR 0003 and the
roadmap rule (MAJOR-3). The minor notes are wording and model mismatches (notes on days of per-week goals, the
vacation week by weekday, "filled", "Missed-adjacent", goal names) and unacknowledged convention departures.
