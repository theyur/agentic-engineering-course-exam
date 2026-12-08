# Critic pass 1: plan for 013-showcase-demo

**Verdict**: REVISE
**Date**: 2026-12-08
**Reviewed**: plan.md, research.md, data-model.md, quickstart.md, contracts/application-api.md, contracts/host.md
(with docs/adr/0036-demo-showcase-loading.md and the uncommitted CONTEXT.md / docs/roadmap.md changes as context)

Verification done for this pass: every FR-005 to FR-009 rule was replayed in memory (no file written) against the
evaluation rules in `src/HT.Domain/Evaluation/Evaluator.cs`, `src/HT.Domain/Community/CountedResults.cs`,
`Rolling30DayWindow.cs` and `ConsistencyBands.cs` for R = 2026-12-14 to 2026-12-20. The plan's eligible counts, streaks,
John's community counts (68 of 75 on every weekday, `68·10 ≥ 9·75`, so "90%+") and V = 2026-10-19 all match. The five
derived goal names match `GoalText.TargetText` / `TargetTextParts.Text`. The figures below are the ones that do not.

## Notes

### MAJOR-1: Two of the recorded consistency percentages are wrong (rounded, but the app rounds down)
- **Where**: plan.md "Expected figures for R = 2026-12-14", table rows "Language practice, 15 min daily | 94% (89 of 95)"
  and "Alcohol, at most 3 drinks, once a week | 77% (10 of 13)"; quickstart.md "Expected: … `DemoShowcaseTests` confirms
  the plan's figures for R = 2026-12-14".
- **Against**: spec FR-010 ("the plan records them for R = 2026-12-14 in UTC, and a unit test pins them");
  `src/HT.Domain/Reports/Consistency.cs:24-27` (`Percentage => Successful * 100 / Counted`, "rounded down (integer
  division, FR-002)"); `src/HT.Application/Reports/ReportText.cs:25-30` (the shown text uses that `Percentage`).
- **Reasoning**: the counts are right (verified: 89 of 95 and 10 of 13), but 8900 / 95 = 93 and 1000 / 13 = 76 under
  integer division, so the app shows "93% (89 of 95)" and "76% (10 of 13)". The other three rows happen to agree
  (36/39 → 92, 9/12 → 75, 96/102 → 94). FR-010 makes these rows the plan's record of the exact figures, and
  quickstart.md says the unit test "confirms the plan's figures"; a test written from this table fails on two
  assertions. The plan's fallback ("if the real evaluation differs, the test follows the evaluation, these rows are
  corrected") does not make the recorded values correct; it only defers the discovery to implementation.

### MINOR-1: Check 13's PASS count is stated three different ways
- **Where**: contracts/host.md "Check 13" ("PASS "(2 of 2)""); quickstart.md "Hosted demo" ("`PASS demo showcase
  demo23@example.com (2 of 2)`"); research.md R-06 ("PASS demo showcase demo23@example.com (n of n)").
- **Against**: `tools/HT.SmokeCheck/SmokeCheckRunner.cs:1327-1337` (`PartsLine` sums `Found`/`Expected` of all parts) and
  `:1482-1495` (`NamesPart.Of` counts each expected name, `expected.Count`); check 5 uses `NamesPart.Of` with a goal
  name list (`:447`).
- **Reasoning**: R-06 says check 13's Goals part "lists the five `DemoShowcase.GoalNames`". If it is built the way the
  runner checks goal names everywhere else (`NamesPart.Of`), the line is "(6 of 6)" (5 names + 1 band name), not
  "(2 of 2)". "(2 of 2)" needs the goal names collapsed into one 1-of-1 part, which no artifact says. The runner tests
  (`RunnerBehaviourTests`) and the smoke-check contract's "Output" will pin one exact string, so the artifacts must
  agree on which.

### MINOR-2: Check 10's new part count is mis-stated, and its smoke-check contract text is not in the update list
- **Where**: contracts/host.md "Check 10" ("Parts: 9 bands/performance parts + sign-in (one more band part for "John
  Doe")"); contracts/host.md last smoke-check bullet and plan.md Summary (smoke-check.md updates limited to "check 13 and
  the port" / "check list and coverage rule"); research.md R-08 (`RunnerBehaviourTests` changes).
- **Against**: `SmokeCheckRunner.cs:683-709, 714-759` (check 10 = band names + performance rows + 1 Profile part);
  `specs/003-demo-hosting/contracts/smoke-check.md:69` ("Yoga" with "5 contributors" … ": 8 expected texts") and `:336`
  (`PASS demo community demo8@example.com (8 of 8)`); `tests/HT.UiTests/SmokeChecks/RunnerBehaviourTests.cs` good-run
  line "PASS demo community demo8@example.com (8 of 8)".
- **Reasoning**: with John added to the bands, check 10 is 5 band names + 3 performance rows + 1 sign-in = 9 texts,
  i.e. "(9 of 9)"; "9 bands/performance parts + sign-in" reads as 10. Separately, the slice 3 contract's check 10 row
  ("5 contributors", "8 expected texts") and its Output line "(8 of 8)" become false, but host.md lists only check 13 and
  the port as smoke-check.md changes, and R-08 does not name the changed "(8 of 8)" PASS line. The contract would be
  left contradicting the tool.

### MINOR-3: Check 10's bands are extended beyond what HP-004 asks, duplicating check 13
- **Where**: research.md R-04 ("bands: `DemoCommunity.ExpectedBands` plus `(DemoShowcase.PublicName,
  DemoShowcase.SignInBand)`"); contracts/application-api.md `WholeDemoDataBands`; contracts/host.md coverage
  ("publicDisplayName also "10 demo community"").
- **Against**: spec HP-004 first bullet (check 10 changes only to "expect the catalog habit performance of the whole
  demo data"), second bullet (check 13 finds "John Doe" in "90%+"); spec "Earlier requirements and tests this slice
  changes" (slice 9 HP-012 is amended for the "Yoga" contributor count only).
- **Reasoning**: the plan also amends check 10's band expectation, which the spec does not list as a changed earlier
  requirement, and both check 10 and check 13 then assert the same fact (John in "90%+" on `/community`). The change
  is not harmful, but it is an unrecorded widening of slice 9 HP-012 and the reason for the 8 → 9 count change in
  MINOR-2.

### MINOR-4: SC-002 / US1-AS2 trend bars have no figure and no test in the plan
- **Where**: data-model.md "Derived (never stored)" ("Evaluation states, consistency, streaks and trends per goal: plan
  "Expected figures""); plan.md "Expected figures" (columns: consistency, current and longest streak only); research.md
  R-04/R-08 and quickstart.md (no trend assertion).
- **Against**: spec SC-002 (12 weekly bars for "Yoga", "Saving money", "Alcohol"; 14 daily bars for "Language practice"
  and "Watching TV"; no value for a bar without a record); US1-AS2 ("a trend with its full number of bars").
- **Reasoning**: data-model.md points to the plan for trends, but the plan records none, and no test in the plan is
  said to check the bar counts or the empty bars. With the AC flow skipped (OD-1), the spec relies on "unit and
  integration tests" for every scenario, so this success criterion is currently untested by design.

### MINOR-5: The record count in Scale/Scope does not match the data
- **Where**: plan.md Technical Context "Scale/Scope" ("about 265 records").
- **Against**: spec FR-005 to FR-009; data-model.md "Records and notes".
- **Reasoning**: replaying the rules gives 256 records on Monday to Saturday runs (Yoga 37, Language practice 93,
  Saving money 12, Alcohol 14, Watching TV 100) and 258 on a Sunday run. "About 265" is off by about 9 in the
  direction that suggests a miscount rather than rounding; the notes (11), excusals (2) and pause rows (3) are right.

### MINOR-6: R-04's reason for rejecting a typed "6" applies equally to the chosen design
- **Where**: research.md R-04 "Alternatives" ("type "6" into the smoke check: typed twice and wrong when the showcase
  task finds its email taken; rejected").
- **Against**: research.md R-04 Decision and contracts/application-api.md `DemoCommunityExpectations` (constant
  `Contributors + 1` from `DemoShowcase.CommunityContributions`, independent of the run).
- **Reasoning**: the merged expectation is also a constant 6 for "Yoga"; it is equally wrong when demo23 is not created
  (email or name taken). Only "typed twice" distinguishes the alternatives; the second half of the rationale is not a
  real difference.

### MINOR-7: Names and signatures differ between research, data model and contract
- **Where**: research.md R-04 and data-model.md "Derived" (`DemoCommunityExpectations.WholeDemoData`, one member);
  contracts/application-api.md (`WholeDemoDataPerformance` and `WholeDemoDataBands`, two members);
  contracts/application-api.md `LoadAsync(…, CancellationToken cancellationToken = default)` and
  `CreateDemoShowcaseAccountAsync(…, CancellationToken cancellationToken = default)`.
- **Against**: `src/HT.Application/Operator/DemoPauseService.cs` and `DemoCommunityService.cs` (`LoadAsync(string?
  demoPassword, CancellationToken cancellationToken)`, no default); `IDemoPauseStore.cs`, `IDemoCommunityStore.cs`
  (no default); no `CancellationToken cancellationToken = default` anywhere in `src/HT.Application` (grep).
- **Reasoning**: the member name the smoke check and the unit test will use is given two ways, and the contract
  introduces optional tokens that no other demo service or port has, although research says the shapes "follow demo
  pause loading and demo community loading".

### MINOR-8: Constitution VI is marked "met for content" on a justification that does not hold where the name is shown
- **Where**: plan.md Constitution Check row VI ("demo data visibly synthetic (`example.com`)") and Complexity Tracking
  row 2 ("the account stays synthetic by its `example.com` email").
- **Against**: constitution VI ("Demo data MUST be visibly synthetic"); spec US2-AS1 (no email of `demo23` appears on
  the community pages); slice 9 FR-031's "Demo …" naming rule.
- **Reasoning**: "John Doe" appears only on the public Community page and catalog habit pages, where the email is
  deliberately never shown, so the `example.com` argument gives anonymous visitors nothing. The plan lists the name as a
  violation in Complexity Tracking yet marks VI's content side as "Met"; the status and its stated reason should
  agree. (The owner's choice itself, OD-5, is recorded; this note is about the check's accuracy.)

### MINOR-9: The workflow exceptions are filed under the wrong gate and are incomplete
- **Where**: plan.md Constitution Check row VI ("Justified exception for the workflow … The AC flow is skipped");
  docs/roadmap.md slice note 12 (status "from `specified` to `planned`").
- **Against**: constitution "Workflow and Quality Gates" (sequence specify → clarify → plan …); CLAUDE.md "Acceptance
  tests" and ADR 0003 (the AC flow is a CLAUDE.md/ADR rule, not part of principle VI); roadmap "Status values"
  (`clarified` is not one of the three AC states).
- **Reasoning**: principle VI is about vertical slices and demo data, not the AC workflow, so the exception is mapped to
  a principle it does not belong to. The spec also skips `/speckit-clarify` (spec Clarifications), so the roadmap status
  skips `clarified` as well, which neither the Constitution Check nor the roadmap note names as part of the exception.

### MINOR-10: The integration test that replaces the AC flow has no stated scope
- **Where**: plan.md Source Code (`tests/HT.IntegrationTests/Operator/DemoShowcaseLoadingTests.cs # new, real SQL
  Server`); research.md R-08 (lists only changed tests).
- **Against**: spec Clarifications OD-1 ("Its behaviour (FR-001 to FR-012) is covered by unit and integration tests
  instead"); US3-AS2/AS3; FR-001 ("not created at all"); FR-004 (goal left out when its habit is not Published); FR-002
  (one whole with the account); HP-005 (no content in exception messages).
- **Reasoning**: since the slice has no acceptance tests by owner decision, the plan is the only place that maps each
  requirement and scenario to a test. It does so for the unit test (data, figures, community) and the host tests, but
  the real-SQL-Server test is named only. Which of "display name taken writes nothing", "unpublished habit left out with
  its excusals and pause", "rollback on fault without content" and "excusals and pause read back through the use
  cases" it covers is left to the tasks step.

## Summary
1 MAJOR, 10 MINOR. The design is sound and feasible: it reuses the demo writer core, the `DemoPauseGoal` type and the
community outcome exactly as the code allows, the startup order and log lines match `StartupTasks.cs`, the test
changes listed match the actual assertions (22 → 23 lines, `Take(14)`/`Count == 16`, coverage chains), and the data
reproduces every claimed count, streak and community figure on all seven weekdays. The one blocking problem is that two
of the consistency percentages FR-010 asks the plan to record are rounded instead of floored, so the pinned test the
quickstart promises would fail. The minor notes are mostly smoke-check text/count inconsistencies (check 10 and 13),
untested trend bars (SC-002), and the accuracy of the Constitution Check's exception entries.
