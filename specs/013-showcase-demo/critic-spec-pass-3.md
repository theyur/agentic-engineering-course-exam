# Critic pass 3: spec for 013-showcase-demo

**Verdict**: APPROVE
**Date**: 2026-12-07
**Reviewed**: specs/013-showcase-demo/spec.md, specs/013-showcase-demo/checklists/requirements.md

Scope of this pass: the material rewritten since pass 2, which is SC-002, HP-004, "Earlier requirements and tests this
slice changes" and the checklist. I also checked that no pass-1 note has come back. FR-004 to FR-012 are unchanged
in substance since pass 2, so pass 2's simulation for R = 2026-12-14 to 2026-12-20 still holds: John 68 of 75, "Yoga"
mean 0.9432 with 6 contributors, and every FR-010 state present on every weekday. I did not re-run it.

## Previous notes: resolution status
| Previous note | Status (Resolved / Partly / Unresolved) | Evidence |
|---|---|---|
| Pass 2 MAJOR-1 (SC-002 gives "Yoga" 14 bars) | Resolved | SC-002 (spec.md 288-291) now gives 12 weekly bars to "Yoga", "Saving money" and "Alcohol", and 14 to "Language practice" and "Watching TV". This matches slice 6 FR-006 (`specs/007-personal-reports/spec.md` FR-006: commitment-based yes/no goals get 12 weekly bars, commitment-based duration goals and per-day goals get 14) and `TrendBuilder.cs:17-20, 26-34`. Every goal starts on R − 104, so each one has more history than its 12 or 14 bars on every weekday. |
| Pass 2 MINOR-1 (wrong reason for not checking excused rows) | Partly | The false claim is gone. HP-004 (241-243) now gives a different reason: the rows' "position in a goal's History depends on the weekday". That holds for the Paused rows and the R − 90 excusal, but not for the R − 20 "Work trip." excusal. See MINOR-1. |
| Pass 2 MINOR-2 (list of changed tests incomplete) | Partly | `RunnerBehaviourTests`, `CoverageTests` and `StartupTasksDemoTests` are now listed (spec.md 265-270). `StartupLogTests` is still missing, and so are `CoverageTests`' per-slice count assertions. See MINOR-2. |
| Pass 2 MINOR-3 (source of the computed community expectation) | Resolved | HP-004 (234-240) now defines the source. The expectation is built from slice 9's `ExpectedPerformance` rows, unchanged, plus showcase constants that sit with this slice's data and are proven by a unit test on every weekday. That needs no run date in the tool, and `DemoCommunity` (`DemoCommunity.cs:70-77`) stays as it is. One wording issue is left: MINOR-3. |
| Pass 2 MINOR-4 (checklist "no implementation details" vs FR-010/FR-011) | Resolved | Checklist line 9 now excepts the host section and FR-010/FR-011. Lines 32-34 state the exception and why it applies (the tests stand in for acceptance tests, OD-1). |

Pass 1 notes: none has regressed. Pass 1 MAJOR-1 is now fully resolved through HP-004 and the "Earlier requirements"
section. MAJOR-2 is covered by FR-001 145-147 and US3-AS3. MAJOR-3 is covered by Clarifications 21-27. MINOR-1 to
MINOR-14 keep their pass-2 resolutions. For MINOR-4, SC-002 is now also correct.

## Notes

### MINOR-1: HP-004's new reason for not checking Excused rows still fails for the "Work trip." excusal
- **Where**: spec.md HP-004, second bullet (lines 241-243: "It does not look for Excused or Paused rows, whose position
  in a goal's History depends on the weekday").
- **Against**:
  - FR-006 (line 175: excused "the first [Yoga day] on or after R − 20", reason "Work trip.").
  - `src/HT.Ui/Components/Records/HistoryCard.razor`: line 10 and lines 268-271 (begun entries newest first, Upcoming
    entries not listed), line 139 (`FirstRows = 10`) and lines 79-83 (each row has a `StatusChip`).
  - `src/HT.Ui/Components/Shared/TrendChart.razor:53-54` (a Paused bar is drawn as `ht-bar--paused`).
  - ADR 0015 "Success detection" (each demo account "shows its demo data of every shipped slice").
- **Continues**: pass 2 MINOR-1.
- **Reasoning**:
  - R − 20 to R is 21 consecutive days, which always holds exactly 9 Yoga days. The "Work trip." commitment is the
    oldest of them, so it is the 9th History row, newest first, on every weekday of R. That is inside the first 10
    rows, and the row shows its "Excused" chip.
  - The Paused week is also weekday-independent in the trend. V is the Monday 8 weeks before the current week, so
    it is always bar 4 of "Yoga"'s 12 weekly bars, and that bar is marked Paused.
  - So the stated reason is right only for the Paused History rows and the R − 90 excusal. It is not a sound reason
    for leaving Excused out of the showcase check, and the precedent check 8 does look for an "Excused" chip
    (`SmokeCheckRunner.cs:605-621`).
  - The owner may still leave these checks out, because unit and integration tests cover them. But the spec
    explains the choice with a fact that does not hold.

### MINOR-2: "Earlier requirements and tests this slice changes" still leaves out tests that will fail
- **Where**: spec.md "Earlier requirements and tests this slice changes" (lines 265-270), HP-003 (lines 231-232),
  SC-005 (lines 297-298).
- **Against**:
  - `tests/HT.UiTests/Host/StartupLogTests.cs:39-61`: `Assert.Equal(22, demoLines.Count)` and the exact email list
    ending with "demo22@example.com".
  - `tests/HT.UiTests/Host/StartupLogTests.cs:63-108`: the exact list of "Demo " lines, ending with demo22's line.
  - `tests/HT.UiTests/SmokeChecks/CoverageTests.cs:101-103, 121-123, 141-142, 161, 182, 202, 226`: the slice 5 to 11
    tests count the coverage entries outside the later ports, up to the total of 36.
- **Continues**: pass 2 MINOR-2.
- **Reasoning**:
  - **StartupLogTests.** This shared-host test class runs every startup task with a demo password. After this
    slice it logs a 23rd "Demo account" line and demo23's "Demo " lines, so both tests fail. HP-003's general
    wording covers them, but the section names only `StartupTasksDemoTests` as "the host's startup tests".
  - **CoverageTests.** Each per-slice test leaves out only the ports that existed after it. A new port's entries
    are therefore counted in all seven assertions (10, 14, 18, 22, 27, 31, 36), and every one of them fails. The
    section mentions only that "the list of demo ports gains the new port".
  - SC-005 depends on this list being complete, as pass 2 noted.

### MINOR-3: HP-004 raises a contributor count by a number of goals
- **Where**: spec.md HP-004, first bullet (lines 236-237: "each catalog habit's contributor count raised by the number
  of showcase goals on it that FR-012 guarantees to count").
- **Against**:
  - SPEC §7.3 ("at least five distinct eligible consenting contributors").
  - `src/HT.Domain/Community/CommunityFigures.cs:71-74`: the contributors are the qualified participants with at
    least one counted result on the habit, and each contributor's results on it count together.
- **Continues**: new.
- **Reasoning**:
  - A contributor is a participant, not a goal. The rule gives the right number here only because John has one goal
    per habit.
  - The unit test that proves the showcase constants "from the data" would be written from this rule. Read as
    written, it counts goals. That conflicts with the domain definition the community figures use, and it would
    give a wrong expectation as soon as the data has two goals on one habit.

### MINOR-4: SC-001 dates "Yoga"'s history from 2026-09-01, but its first commitment is 2026-09-02
- **Where**: spec.md SC-001 (lines 285-287: "from 2026-09-01 for the daily and Monday-Wednesday-Friday goals");
  Clarifications OD-3 (lines 34-35: "the history begins on Tuesday 2026-09-01").
- **Against**: FR-004 item 1 (Yoga on Monday, Wednesday and Friday) and FR-006 ("Yes" on every Yoga day from R − 104).
  R − 104 for R = 2026-12-14 is Tuesday 2026-09-01, which is not a Yoga day.
- **Continues**: new. The same kind of imprecision as pass 1 MINOR-4, which fixed the per-week goals' 2026-09-07.
- **Reasoning**: The goal starts on 2026-09-01, but its first commitment and its oldest History row are on Wednesday
  2026-09-02. Measured as written, SC-001's date is right for the two daily goals ("Language practice" and "Watching
  TV") and wrong for "Yoga", the only Monday-Wednesday-Friday goal.

### MINOR-5: The checklist's success-criteria item and the revision markers are out of date
- **Where**:
  - checklists/requirements.md line 21 ("Success criteria are technology-agnostic (no implementation details)"),
    which has no exception.
  - checklists/requirements.md line 18 and spec.md line 7 ("revised after critic pass 1").
  - spec.md Assumptions (lines 307-310: the plan "re-computes" the pass-1 figures).
- **Against**:
  - SC-005 (lines 297-298) depends on the "Earlier requirements and tests this slice changes" list, which names test
    classes and the smoke check.
  - SC-004 (line 295: "every locked acceptance test").
  - Pass 2's header (`critic-spec-pass-2.md` lines 7-31), which re-ran the simulation for the revised vacation and
    confirmed 68 of 75 and 0.9432.
- **Continues**: new. It is related to pass 2 MINOR-4, which covered the FRs only.
- **Reasoning**:
  - The checklist excepts the host section and FR-010/FR-011 from "no implementation details". It then marks the
    success criteria technology-agnostic without exception, although SC-005 is measured by a list of named test
    classes.
  - Both artifacts still say "revised after critic pass 1", although they were revised again after pass 2.
  - The Assumptions still treat the window figures as something to re-compute after the vacation moved. Pass 2
    already re-computed them for the current FR-005 to FR-009.

## Summary
0 MAJOR, 5 MINOR.

The material rewritten for this pass fixes the blocking pass-2 finding. SC-002's bar counts now match slice 6 FR-006
and `TrendBuilder` for all five goals. HP-004 now gives the community check an expectation that is independent of the
run date: slice 9's constants stay as they are, and showcase constants are pinned by a unit test. That settles where
the expectation comes from.

What remains is cleanup:
- HP-004's reason for leaving Excused out of the showcase check is still factually weak. The "Work trip." excusal is
  always the 9th History row.
- The list of changed tests omits `StartupLogTests` and the seven per-slice count assertions in `CoverageTests`.
- HP-004 counts goals where the domain counts contributors.
- SC-001 dates "Yoga"'s history one day too early.
- The checklist and revision markers are out of date.

None of these blocks `/speckit-plan`.
