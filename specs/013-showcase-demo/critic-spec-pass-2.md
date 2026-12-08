# Critic pass 2: spec for 013-showcase-demo

**Verdict**: REVISE
**Date**: 2026-12-07
**Reviewed**: specs/013-showcase-demo/spec.md, specs/013-showcase-demo/checklists/requirements.md

Re-verified by simulation for R = 2026-12-14 to 2026-12-20 (one run per weekday). The simulation used the rules in
`src/HT.Domain/Evaluation/Evaluator.cs` and `GracePeriod.cs`: an entry is final 48 h after its end, so dates up to
R − 3, and weeks whose Sunday is up to R − 3, are final during R. It also used `GoalTimeline.FirstWeekStart` (the
first Monday on or after the start date), `GoalExemptions.ExemptionOf` (a week is Paused when any of its dates is
paused), `CountedResults` / `Rolling30DayWindow` (window R − 30 to R − 1, a week counted by its Sunday) and
`CommunityFigures` / `ConsistencyBands`.

Results:

- V is the Monday on or before R − 56, so it falls between R − 62 and R − 56. The vacation week is always V to V + 6.
- No date of FR-006 to FR-009 collides with another, with the pause, or with R − 1 or R. Every special week lies on
  or after the goal's first evaluated week. The R − 98 bonus week is always the first evaluated week of "Saving
  money", and it has its record. The R − 63 week is always V − 7.
- R − 66 (TV, 90 min), R − 45 and R − 44 lie outside the pause on every weekday. "Saving money" has exactly one Paused
  week, and it has no record.
- Every state of FR-010 is present on every weekday: Met; Failed from a partial Build amount, from "No" and from a
  Reduce total over the limit; Missed; Excused; Paused; Pending. The Missed R − 15 is final on every weekday.
- A note on a commitment without a record is allowed: slice 5 Clarifications D-9 ("for any commitment or period that
  has begun"), and the 2026-11-20 amendment ("a row without a record has 'Add note' or 'Edit note'"). So "Missed with
  a note" is a real state.
- John's counted results come to 68 of 75 on every weekday: Yoga 10/11, Language practice 26/28, Watching TV 26/28,
  Saving money 3/4, Alcohol 3/4. That puts him in "90%+".
- With 6 contributors, the "Yoga" mean is 0.9432, which is "90%+".
- So FR-012's outcomes hold. The moved vacation and the moved TV day lie outside the window, so they do not change
  the window figures.
- The derived goal names of FR-004 match `GoalText.TargetText` / `TargetTextParts`.

## Previous notes: resolution status
| Previous note | Status (Resolved / Partly / Unresolved) | Evidence |
|---|---|---|
| MAJOR-1 (smoke check 10 / host test expect 5 contributors) | Partly | "Earlier requirements and tests this slice changes" (spec.md 254-264) now amends slice 9 HP-012 and the host test `A_freshly_seeded_host_passes_every_check`. HP-004 (233-245) redefines the community expectation, and HP-006 (252) updates the operator guide. The core contradiction is gone. The list of changed tests is still incomplete (MINOR-2), and how the new expectation is computed is underspecified (MINOR-3). |
| MAJOR-2 ("John Doe" already taken) | Resolved | FR-001 (145-146) gives the result "public display name already taken", with the account not created at all, as slice 9 FR-031 does. US3-AS3 (108-110) covers it. |
| MAJOR-3 (AC-skip presented as rule compliance) | Resolved | Clarifications (21-27) now calls it an owner exception to ADR 0003, states that the task is on the AC surface, and names ADR 0036 and the roadmap note. HP-006 (250-251) restates this. |
| MINOR-1 (notes on days of per-week goals) | Resolved | FR-008 and FR-009 now say "the week's note". A new edge case (128-129) states the slice 5 FR-007 rule. |
| MINOR-2 (vacation not aligned by weekday) | Resolved | The vacation is anchored to Monday V as a whole Mon–Sun week (169-172, 116-119). The simulation confirms that the Alcohol "Vacation." week is V and that its Wednesday and Saturday lie inside the pause on all seven weekdays. |
| MINOR-3 (partial-pause edge case, "evaluated week") | Resolved | The edge case (123-125) cites ADR 0024 as decided, and FR-008 (185-186) names the one paused week explicitly. |
| MINOR-4 ("filled" trend, per-week start date) | Partly | SC-001 (278-280) gives 2026-09-07 for the per-week goals, and SC-002 now says "full number of bars". But the rewritten SC-002 introduces a wrong bar count (MAJOR-1). |
| MINOR-5 ("Missed-adjacent") | Resolved | FR-010 (207) now says "Missed with a note (FR-007, R − 15)". The state is real (see above). |
| MINOR-6 (ambiguous goal names) | Resolved | FR-004 (158-167) gives the five derived names. They match `GoalText`. |
| MINOR-7 ("John Doe" vs the "Demo" naming rule) | Resolved | Clarifications OD-5 (41-43), HP-006 (249) and "Earlier requirements" (264) state the exception. |
| MINOR-8 (SC-004 too broad) | Resolved | FR-012 (221-222) and SC-004 (285-287) name the changed shared figures. |
| MINOR-9 (no Clarifications section, clarify skipped silently) | Resolved | The `## Clarifications` / `### Session 2026-12-07` section (14-45) states the skip. The checklist Notes (39-40) repeat it. |
| MINOR-10 (OD-2 locked feature list incomplete) | Resolved | Line 29-30 now lists F001, F002, F004, F005, F007 to F012. This matches every `Features/F*` folder that mentions demo loading. |
| MINOR-11 (no output-privacy rule for the new smoke check) | Resolved | The HP-004 closing paragraph (243-245) adds it. |
| MINOR-12 ("skipped" in a note) | Resolved | FR-006 (178) uses "Back pain.". |
| MINOR-13 (assumption lets the plan rewrite FRs; checklist overstates) | Partly | The Assumptions (298-301) now say the plan stops and asks. The checklist still claims that no implementation details are in the FRs (MINOR-4). |
| MINOR-14 ("planned gaps" not traced) | Resolved | The Clarifications Q at line 44-45 maps it to the excused Yoga days. |

No older note has regressed.

## Notes

### MAJOR-1: SC-002 gives "Yoga" 14 trend bars, but a commitment-based yes/no goal has 12 weekly bars
- **Where**: spec.md SC-002 (lines 281-282: "12 weekly bars for a per-week goal, 14 for a per-day or commitment-based goal").
- **Against**: slice 6 FR-006 (`specs/007-personal-reports/spec.md:523-531`): "a commitment-based yes/no goal: one bar
  per Monday-to-Sunday week that contains at least one of its commitments, the last 12"; only "a
  commitment-based count or duration goal" has "one bar per commitment, the last 14".
  `src/HT.Domain/Reports/TrendBuilder.cs:17-33` (`MaxWeekBars = 12` for per-week periods and commitment-based
  yes/no goals, `MaxOtherBars = 14` for the others). FR-004 item 1 ("Yoga, 3 days a week": Build, yes/no, fixed days,
  commitment-based).
- **Continues**: MINOR-4 (the rewrite of SC-002 introduced this).
- **Reasoning**: Of the five goals, "Language practice" (a commitment-based duration goal) and "Watching TV" (a per-day
  goal) have 14 bars, and "Saving money" and "Alcohol" have 12. "Yoga" is commitment-based but yes/no, so it has 12
  weekly bars, never 14. Measured as written, SC-002 fails for "Yoga" on every weekday. A test written from SC-002
  would fail, or would push the trend rule away from slice 6. US1-AS2 ("a trend with its full number of bars")
  relies on the same numbers.

### MINOR-1: HP-004's reason for not checking the excused rows is factually wrong
- **Where**: spec.md HP-004 (lines 239-241: "The excused and paused rows lie further back than a goal page's first
  History page, so the smoke check does not look for them").
- **Against**: FR-006 (line 175: excused "the first [Yoga day] on or after R − 20", reason "Work trip.");
  `src/HT.Ui/Components/Records/HistoryCard.razor:10, 139, 244` (begun entries newest first, Upcoming not listed,
  the first 10 rows rendered before "Show all N →").
- **Continues**: new.
- **Reasoning**: R − 20 to R are 21 days, three whole weeks, so they hold exactly 9 Yoga days. The excused commitment
  is the first of them, which makes it the 9th row newest first on every weekday of R. The "Work trip." excusal is
  therefore always on the first History page of "Yoga, 3 days a week". Only the Paused rows (V ≤ R − 56) and the
  R − 90 excusal lie further back. The stated reason does not hold, and it is the basis on which the spec excludes
  an Excused check from the new showcase check. The earlier demo pause check, check 8, does look for "Excused" on a
  goal page (`SmokeCheckRunner.cs:141, 605-621`).

### MINOR-2: "Earlier requirements and tests this slice changes" leaves out smoke-check and startup tests that will change
- **Where**: spec.md "Earlier requirements and tests this slice changes" (lines 254-264), HP-003 (lines 231-232).
- **Against**:
  - `tests/HT.UiTests/SmokeChecks/RunnerBehaviourTests.cs`. Its good site scripts "Yoga", "90%+", "5 contributors"
    (lines 154-160). `A_good_site_passes_every_check_and_exits_with_0` compares the 14 check lines exactly, then
    asserts 16 lines in total and exact request counts such as 7 `GET /goals` (lines 309-356).
  - `tests/HT.UiTests/SmokeChecks/CoverageTests.cs:23-25, 101-103`: a fixed port list and per-port exclusion counts.
  - `tests/HT.UiTests/Operator/StartupTasksDemoTests.cs:245-290`: the exact line lists of the no-password and
    weak-password runs, which end with "Demo administration loading: …".
  - Precedent: slice 9 lists "smoke-check tests that compare 'Demo ' lines, check names, coverage counts and the
    coverage test's port list" (`specs/010-community/spec.md:696-698`).
- **Continues**: MAJOR-1 (the remaining part).
- **Reasoning**: Several existing tests will change, and the section names none of them:
  - HP-004 changes check 10's "Yoga" expectation to 6 contributors and adds a showcase check that reads `/goals`.
    The scripted runner test then fails on its Yoga row, its line count and its request counts.
  - A new demo port has to join the coverage test's port list.
  - The no-password and weak-password tests gain a "Demo showcase loading: …" line. HP-003 covers only "demo23's
    lines after demo22's", not those password lines.

  None of this blocks the slice. But the section claims to list the earlier tests the slice changes, and SC-005
  ("pass with the changes … list") depends on that list being complete.

### MINOR-3: How the community check "computes" its expectation is underspecified
- **Where**: spec.md HP-004 (lines 234-237: "The expectation is computed from the demo data definitions (slice 9's
  and this slice's), not typed twice"); "Earlier requirements" (lines 257-260: slice 9 FR-031 and the
  `DemoCommunity` tests "stay as they are").
- **Against**:
  - `src/HT.Application/Operator/DemoCommunity.cs:70-77`: `ExpectedPerformance` holds `(Yoga, NinetyPlus, 5)` as
    typed constants, which a unit test confirms from `For(runDate)`. Both are FR-031 artifacts that the spec keeps.
  - `DemoCommunity.For(DateOnly runDate)`: the definitions are functions of the run date.
  - `tools/HT.SmokeCheck/SmokeCheckRunner.cs:734-756`: check 10 compares the page with those constants.
  - The smoke check's own remark (check 11) that "the tool does not know the run time".
- **Continues**: new.
- **Reasoning**: Slice 9 avoided typing text twice with typed constants that a unit test pins against `For`. FR-031
  keeps its "Yoga … 5" constant. So the combined expectation (Yoga 6) cannot come from that constant, and it has no
  defined source. Two readings are possible:
  - The smoke check evaluates `DemoCommunity.For` and the showcase definitions at run time. That needs a run date
    the tool does not have, and community evaluation inside the tool.
  - A second set of combined constants is pinned by a unit test. Its Yoga row is then typed beside FR-031's.

  The spec does not say which is meant, and "not typed twice" fits neither cleanly. The plan has to decide without
  guidance.

### MINOR-4: The checklist says no implementation details leak into the FRs, but FR-010 and FR-011 contain test and plan details
- **Where**: checklists/requirements.md lines 9 and 31; spec.md FR-010 (lines 208-210: "the plan records them for
  R = 2026-12-14 in UTC, and a unit test pins them … for each weekday"), FR-011 (lines 211-212: "the locked AC
  scenarios, which call named tasks").
- **Against**: checklist Notes (lines 35-37), which accept repo artifacts only "in the host section".
- **Continues**: MINOR-13 (the checklist part).
- **Reasoning**: The checklist limits its exception to the host requirements. FR-010 prescribes a unit test and a
  plan artifact, and FR-011 names the test suite's mechanics. Those items are marked as met without the exception
  covering them.

## Summary
1 MAJOR, 4 MINOR. The revision resolves 13 of the 17 pass-1 notes fully and 3 in part (MAJOR-1, MINOR-4, MINOR-13).
All three pass-1 MAJORs are fixed at their core. The re-run simulation confirms the moved vacation:
- no date collides with another, with the pause, with R − 1 or R, or with a first evaluated week, on any weekday;
- every FR-010 state is present, including a real "Missed with a note";
- John is in "90%+" with 68 of 75, and "Yoga" is in "90%+" with 6 contributors (mean 0.9432).

What remains blocking is one factual error in a success criterion: SC-002 gives "Yoga" 14 trend bars, but slice 6
and `TrendBuilder` give a commitment-based yes/no goal 12 weekly bars. The minor notes are:
- HP-004's false claim about where the excused row lies;
- an incomplete list of the earlier tests that change;
- an undefined source for the "computed" community expectation;
- a checklist claim that is broader than its stated exception.
