# Critic pass 2: plan for 013-showcase-demo

**Verdict**: APPROVE
**Date**: 2026-12-08
**Reviewed**: plan.md, research.md, data-model.md, quickstart.md, contracts/application-api.md, contracts/host.md
(with docs/adr/0036-demo-showcase-loading.md and the uncommitted CONTEXT.md / docs/roadmap.md changes as context)

Verification done for this pass: the five percentages were recomputed with integer division (36/39 → 92, 89/95 → 93,
9/12 → 75, 10/13 → 76, 96/102 → 94); the per-goal record counts for R = 2026-12-14 sum to 256 and the Sunday +1 on
Yoga was re-derived from the 103-day window; the current streaks were re-checked against `Evaluator.Evaluate`
(`src/HT.Domain/Evaluation/Evaluator.cs:62-68`: a recorded R − 2 is still Pending at R, so Language practice 6 and
Watching TV 3 are right); the trend-bar claims were checked against `TrendBuilder` (`MaxWeekBars` 12, `MaxOtherBars`
14, a bar without a record or with a mark has no value); check 10 stays 4 band + 3 performance + 1 Profile parts
(`SmokeCheckRunner.cs:683-760`), so "(8 of 8)" holds; check 13 built with `NamesPart.Of` (5) plus one band-name part (1)
gives "(6 of 6)"; `DemoAccountWriter.CreateAsync<TGoal>` (`:418-468`) and `WriteExemptionsAsync` (`:658`) support the
composed writer member; `CountedResults.Of` takes `GoalExemptions`, so the community proof can apply the pause; the
Accounts tab (`AccountAdministrationStore.cs:43`) has no paging, so check 12 is not disturbed by `demo23`; the
`HostFixture`-based community and catalog host tests use their own "Zz-Co"/"Ui-De" data and only check inclusion, so
they do not break.

## Previous notes: resolution status
| Previous note | Status (Resolved / Partly / Unresolved) | Evidence |
|---|---|---|
| MAJOR-1 percentages rounded instead of floored | Resolved | plan.md "Expected figures" now 93% (89 of 95) and 76% (10 of 13), with the sentence "Percentages are rounded down, as `Consistency.Percentage` computes them"; all five rows match integer division. |
| MINOR-1 check 13 count stated three ways | Resolved | research.md R-06, contracts/host.md "Check 13", quickstart.md "Hosted demo" and R-08 all say "(6 of 6)" (5 goal names via `NamesPart.Of` + 1 band name). |
| MINOR-2 check 10 count and smoke-check.md update list | Resolved | Check 10's bands are no longer extended, so it stays "(8 of 8)" everywhere (R-04, host.md, quickstart, R-08); host.md lists the smoke-check.md changes to check 10's row, per-check details, coverage rule and Output. |
| MINOR-3 check 10 bands widened beyond HP-004 | Resolved | R-04 Decision: "Check 10's band parts stay `DemoCommunity.ExpectedBands`"; the alternative "Also expect John in check 10's bands" is rejected with HP-004 as the reason; application-api.md drops `WholeDemoDataBands`; ADR 0036 "Smoke check": "its bands are unchanged". |
| MINOR-4 SC-002 trend bars untested | Resolved | plan.md "Expected figures" gains the "Trend bars (SC-002)" column and a paragraph on the bar-count and no-value assertions per weekday; Test map row "FR-010, US1-AS2, SC-002"; quickstart "Expected" names trend bar counts. |
| MINOR-5 record count in Scale/Scope | Resolved | plan.md Scale/Scope: 256 (Mon–Sat) / 258 (Sun) with the per-goal split 37/93/12/14/100. |
| MINOR-6 R-04's rejection reason applies to the chosen design | Resolved | R-04 Alternatives now rejects a typed "6" only for being typed apart from the data and its test; the new "Validity" paragraph states that the constant, like every smoke-check expectation, assumes all startup tasks ran. The rationale is sound. |
| MINOR-7 names and token defaults differ | Resolved | R-04, data-model.md "Derived", application-api.md and host.md all use `WholeDemoDataPerformance`; application-api.md has no `= default` and says so, matching `DemoPauseService.LoadAsync` / `IDemoPauseStore`. |
| MINOR-8 Constitution VI marked met on a reason that does not hold | Resolved | plan.md row VI is now "Justified exception (public name)" and states the email is not shown where the name is; Complexity Tracking row 2 and ADR 0036 "Public display name" agree. The spec's own sentence is left contradicting it (MINOR-3 below). |
| MINOR-9 workflow exceptions under the wrong gate, incomplete | Resolved | New "Workflow and Quality Gates" table row names both skipped steps (`/speckit-clarify`, AC flow) and the status jump past `clarified` and the AC states; Complexity Tracking row 1 and ADR 0036 "Skipped workflow steps" match. (Residue: docs/roadmap.md slice note 12 still attributes the `specified` → `planned` jump to the AC-flow skip only; not raised separately.) |
| MINOR-10 integration test scope unstated | Resolved | plan.md "Test map" maps FR-001 name taken, FR-002 rollback/HP-005, FR-004 unpublished habit, read-back, re-run (SC-004) to named integration cases, following `DemoPauseLoadingTests` / `DemoCommunityLoadingTests`. One scenario clause is still unmapped (MINOR-2 below). |

No older note has regressed.

## Notes

### MINOR-1: R-08 understates the `RunnerBehaviourTests` changes; several existing assertions break that it does not name
- **Where**: research.md R-08 (`RunnerBehaviourTests`: "`GoodSite` serves demo23's pages and the 6-contributor Yoga
  row; check 10's PASS line stays "(8 of 8)"; … `lines.Take(14)` → 15, `Count == 16` → 17, request counts; new failure
  tests for check 13"); plan.md Test map row "HP-002, HP-004, US3-AS4".
- **Against**: `tests/HT.UiTests/SmokeChecks/RunnerBehaviourTests.cs`:
  - `:418` `Assert.Equal(AdministratorEmail, signIns[^1].Email)` — check 13 signs in as `demo23` after check 12's
    administrator sign-in, so the last sign-in is no longer the administrator;
  - `:492, :742, :768, :902, :1009, :1105, :1248` `Assert.Matches(FirstTiming, lines[14])` and `:1449`
    `Assert.Matches(NoLaterTiming, lines[14])` — with check 13 after check 12, `lines[14]` is check 13's line in every
    failure test, not only in the good-site test R-08 names;
  - `:775-807` `DemoCommunityPageFailures`: the "contributors" and "band and rows" cases use Yoga "6 contributors" as
    the *wrong* value, and "insufficient shown with a band" / "habit missing" keep Yoga at "5 contributors". With the
    new expectation, "contributors" no longer fails on Yoga, and the other two cases fail on one more row ("1 of 3"
    instead of "2 of 3"), so the theory's data and expected reasons change, not just `GoodSite`;
  - `:379, :770, :849` `Assert.Single(… "GET " + Https + "community")` — check 13 reads `/community` a second time.
- **Continues**: new
- **Reasoning**: the spec's "Earlier requirements and tests this slice changes" says the runner tests' "expected output
  lines and the request counts change", and R-08 is where the plan turns that into a concrete list for the tasks step.
  The list names only the good-site test's index changes; the eight failure tests' timing index, the last-sign-in
  assertion and the inverted meaning of the community failure theory's "6 contributors" case are not acknowledged. The
  last one matters most: a mechanical "5 → 6" edit would turn a failure case into a passing one.

### MINOR-2: US1-AS3's Reduce-goal clauses have no test in the Test map
- **Where**: plan.md "Test map", row "FR-002, US1-AS1, US1-AS3, US2-AS1 read back" ("the goals, excusals with reasons
  and Paused dates read back"); rows for `DemoShowcaseTests` (data, figures, "every FR-010 state present").
- **Against**: spec US1-AS3 ("… **and** 'Alcohol, at most 3 drinks, once a week' shows the vacation week as Failed with
  its note, and 'Watching TV, at most 60 min a day' shows the vacation days as Met"); spec Clarifications OD-1 (unit and
  integration tests replace the AC flow for FR-001 to FR-012 and the scenarios).
- **Reasoning**: the row that cites US1-AS3 checks only the Yoga half (excusals, Paused). FR-010's "every state
  present" is satisfied by other entries (e.g. Alcohol's R − 28 week is also a Reduce Failed), so neither the figure
  test nor the read-back test, as described, would catch the vacation week of "Alcohol" not being Failed with
  "Vacation." or the "Watching TV" vacation days not being Met. With no acceptance tests, the Test map is the only
  place this scenario's second half could be pinned.

### MINOR-3: The plan now contradicts the spec's stated reason for OD-5, and the spec is not amended
- **Where**: plan.md Constitution Check row VI and Complexity Tracking row 2 ("The public pages show no email, so the
  `example.com` address does not mark it as synthetic there"); ADR 0036 "Public display name".
- **Against**: spec.md Clarifications OD-5 ("… and the account stays visibly synthetic through its `example.com`
  email"); constitution "Governance" (conflicts resolved by amending the right document, never by silent divergence).
- **Reasoning**: the plan correctly drops the `example.com` argument (pass-1 MINOR-8), but the spec, which is the
  feature's source of truth, still gives it as the justification, and neither the plan nor the ADR records that the
  spec's sentence is superseded. Readers of the spec alone get the rationale the plan rejects.

### MINOR-4: The analyzer step does not cover the projects where most of this slice's new code lives
- **Where**: research.md R-09 ("Roslynator over `HT.Application` and `HT.Persistence`, `jb inspectcode` for
  `HT.UiTests`; compare with the CLAUDE.md baseline").
- **Against**: plan.md Source Code (new `tests/HT.UnitTests/.../DemoShowcaseTests.cs`, `DemoShowcaseLoadingTests.cs`,
  `FakeDemoShowcaseStore.cs`, `tests/HT.IntegrationTests/Operator/DemoShowcaseLoadingTests.cs`, changes to
  `tools/HT.SmokeCheck/SmokeCheckRunner.cs` and `SmokeCheckCoverage.cs`); CLAUDE.md "C# code analysis" (the baseline
  of 1,079 / 84 / 279 is a solution-wide run, and each earlier slice fixed new non-phantom hints in its unit and
  integration tests, e.g. `CA1861`, `CA1859`, redundant casts).
- **Reasoning**: a run scoped to `HT.Application` and `HT.Persistence` cannot be compared with a solution-wide baseline,
  and it never sees `HT.UnitTests`, `HT.IntegrationTests` or `HT.SmokeCheck`, where the slice's largest files are. The
  kinds of hints the baseline history shows being fixed per slice would go unchecked.

## Summary
0 MAJOR, 4 MINOR. All eleven pass-1 notes are resolved: the figures are now floored and match the evaluation code, the
smoke-check counts are consistent across every artifact ("(8 of 8)" for check 10, "(6 of 6)" for check 13), the
`WholeDemoDataPerformance` name and token signatures agree with the code's conventions, and the Constitution Check
files both exceptions under the right principle and gate. The design is feasible against the writer, evaluator,
trend builder and smoke-check runner as they exist. What remains is precision: R-08 does not list several runner-test
assertions that will break (one of which inverts the meaning of a failure case), the Test map leaves the Reduce half
of US1-AS3 unmapped, the spec's OD-5 rationale contradicts the plan, and the analyzer scope misses the test and tool
projects. None of these blocks `/speckit-tasks`.
