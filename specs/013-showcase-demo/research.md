# Research: Showcase demo account

Decisions for [plan.md](plan.md). Each: Decision, Rationale, Alternatives considered.

## R-01 A new port, `IDemoShowcaseStore`, over the existing writer core

- **Decision**: a new port `IDemoShowcaseStore` with one method,
  `CreateDemoShowcaseAccountAsync(Email email, string password, DemoAccountProfile profile, PublicDisplayName publicDisplayName, IReadOnlyList<DemoPauseGoal> goals, CancellationToken)`,
  implemented by an internal `DemoShowcaseStore` over a new writer member
  `DemoAccountWriter.CreateParticipantWithExemptionsAsync`. That member composes what exists: the private generic
  `CreateAsync<TGoal>` (transaction, name check under `UPDLOCK, HOLDLOCK`, user creation with participation, habit
  lookup, leaving out non-Published habits), then per goal `WriteGoalAsync` and `WriteExemptionsAsync`.
- **Rationale**: no existing port takes both a public display name and excusals/pauses: `IDemoPauseStore` has no
  name (its writer path throws on DisplayNameTaken), `IDemoCommunityStore` has no exemptions. One port per service is
  the repo's pattern, fenced by architecture rules (R-07). The name parameter is not nullable: the showcase account
  always takes part (FR-002).
- **Alternatives**: widen `IDemoPauseStore` or `IDemoCommunityStore` with an optional parameter: changes ports whose
  services' criteria are locked (F008, F010) and their coverage entries; rejected. Two writes (account through one
  port, exemptions through another): breaks "one whole with the account" (ADR 0013); rejected.

## R-02 Types reused vs new

- **Decision**: reuse `DemoPauseGoal` (history + excusals + pauses, with its overlap and duplicate checks),
  `DemoHistoryGoal`, `DemoGoal`, `DemoRecord`, `DemoNote`, `DemoExcusal`, `DemoGoalPause`, `DemoAccountProfile`, the
  store outcome `CreateDemoCommunityAccountOutcome` and the `OperatorTexts` (no new text: "created", "already exists",
  "public display name already taken", "demo goals added", "demo records added", the two password texts). New:
  `DemoShowcaseAccountResult` (outcomes Created, AlreadyExists, DisplayNameTaken) and `DemoShowcaseLoadingResult`
  (NoPassword, PasswordRuleNotMet, Loaded with one account), shaped like the community and pause results.
- **Rationale**: every earlier task has its own result types, which the host and the architecture/public-surface
  tests list per task; the store outcome is a technical value with identical meaning, so a copy adds nothing.
- **Alternatives**: reuse `DemoCommunityAccountResult`: its name ties the showcase result to slice 9's task in logs
  and tests; rejected.

## R-03 The data class `DemoShowcase`

- **Decision**: `public static class DemoShowcase` with
  - `IReadOnlyList<DemoPauseGoal> For(DateOnly runDate)`: FR-004 to FR-009, pure; the vacation Monday
    `V = (R − 56)` moved back to its Monday; helpers copied from `DemoPauses` (`Amount`, `Note`, `Reason`, `TargetOf`,
    `SeedNameOf`) and a `FirstYogaDayOnOrAfter(R − k)`;
  - `IReadOnlyList<string> GoalNames`: the five derived names via `GoalText.TargetText` (FR-004);
  - `PublicDisplayName PublicName` = "John Doe"; `ConsistencyBand SignInBand` = "90%+";
  - `IReadOnlyList<(HabitName Habit, ConsistencyBand Band)> CommunityContributions` = [("Yoga", "90%+")]: the
    catalog habits on which the account is a guaranteed contributor, with the habit's band on the whole demo data
    (R-04);
  - text constants for every note and reason, so tests and the content-leak checks use them.
  Record values: yes/no "Yes"/"No"; count and duration amounts through `RecordValue.TryCreate`; Reduce amounts may be 0.
  Notes on per-week goals are keyed by the week's Monday (`DemoNote` keys "the day, or a week's Monday"); a note on a
  day without a record (Language practice R − 15) is allowed, as `DemoPauses` does for R − 14.
- **Rationale**: same shape as `DemoPauses` and `DemoCommunity`, so the smoke check takes its expectations from here.

## R-04 Smoke check 10 on the whole demo data

- **Decision**: only check 10's performance expectation changes (HP-004). It is built from a constant list,
  independent of the run date: each `DemoCommunity.ExpectedPerformance` row, with `Contributors + 1` and the band
  replaced by the `DemoShowcase.CommunityContributions` band for a habit listed there; other rows unchanged. A small
  pure helper, `DemoCommunityExpectations.WholeDemoDataPerformance` in `HT.Application/Operator`, does the merge, so
  the smoke check stays free of rules and a unit test can check it. Check 10's band parts stay
  `DemoCommunity.ExpectedBands`: they count only the expected names in their band rows, so John's row on the page
  does not disturb them, and John's band is check 13's (HP-004 second bullet). Check 10 stays "(8 of 8)".
  `DemoCommunity` and its tests stay unchanged (slice 9 FR-031, F010 locked).
- **Proof**: `DemoShowcaseTests` computes `CommunityFigures` over `DemoCommunity.For(R)` and `DemoShowcase.For(R)`
  together (with each showcase goal's `GoalExemptions` from its excusals and pauses) for R on each of seven weekdays
  and asserts `WholeDemoDataPerformance` equals the computed performance: "Yoga" 90%+ with 6, "Reading" and
  "Walking" as before. The same test checks John in 90%+, every slice 9 participant in its band and the four other
  showcase habits below 5 contributors (FR-012).
- **Validity**: like every demo expectation of the smoke check, the constant holds on a host where all startup tasks
  ran (spec "Earlier requirements", slice 9 HP-012). When `demo23` is not created (email or name taken), check 10's
  "Yoga" row can show 5 and check 13 fails too; the smoke check is run against a freshly seeded host.
- **Alternatives**: type "6" into the smoke check: the figure would be typed a second time, apart from the data and
  the test that proves it; rejected. Give the smoke check a run date: it has none by design (check 11's remark);
  rejected. Also expect John in check 10's bands: HP-004 changes only check 10's performance, and check 13 already
  checks John's band; rejected.

## R-05 Host step and logs

- **Decision**: `RunStepAsync("Demo showcase loading", logger, () => LoadDemoShowcaseAsync(services, logger))` after
  demo administration loading. Not loaded → `LogDemoShowcaseLoading(logger, result.Message)` ("Demo showcase loading:
  {Result}"). Loaded → `LogHistoryAccountLines(logger, email, message, goals, records)` ("Demo account …", and for
  "created" "Demo goals …" and "Demo records …"). A fault is caught by `RunStepAsync` as for every step.
- **HP-002**: `tools/hosting` matches no operator-log text; the deployment's success is the smoke check (ADR 0015,
  workflow step 12.1). So HP-002 is met by check 13 and the changed check 10; `tools/hosting` is not changed.

## R-06 Smoke check 13, "demo showcase demo23@example.com"

- **Decision**: modelled on check 8: sign in as `DemoShowcaseService.DemoEmail` with the demo password; two parts,
  counted by `PartsLine` as every check is:
  - `GET /goals`: `NamesPart.Of(GoalsPath, …, DemoShowcase.GoalNames, "goal names")`, 5 expected names;
  - `GET /community`: `DemoShowcase.PublicName` in the row of `CommunityTexts.BandLabel(DemoShowcase.SignInBand)`,
    counted as check 10's band parts count a name, 1 expected name.
  Output "PASS demo showcase demo23@example.com (6 of 6)" or a FAIL whose reason holds counts, a path or a status
  only. Runs after check 12.
- `SmokeCheckCoverage`: entries for `email`, `password`, `profile`, `publicDisplayName`, `goals` of
  `IDemoShowcaseStore.CreateDemoShowcaseAccountAsync`, each naming check 13; `goals` also names check 10, whose
  "Yoga" contributor count depends on them.

## R-07 Architecture rules

- `ApplicationDependencyTests`: `OnlyDemoShowcaseServiceMayDependOnIDemoShowcaseStore`.
- `UiDependencyTests`: `NoUiTypeMayDependOnIDemoShowcaseStore`; add `DemoShowcaseService` to
  `OnlyTheHostsOperatorTypesMayDependOnTheOperatorServices`.
- `PersistenceDependencyTests`: `DemoShowcaseStore` in the store-is-internal theory.
- `PublicSurfaceTests`: the new public Operator types in the NodaTime-free signature list.

## R-08 Tests that change (spec "Earlier requirements and tests this slice changes")

`StartupTasksDemoTests` (created lines, second start, records list, no-content, no/weak password lists, a fault test
and a display-name-taken test for the new step), `StartupLogTests` (22 → 23 "Demo account" lines, order),
`SmokeCheckHostTests` (check names and PASS lines, rule-breaking-password FAIL lines, content list),
`RunnerBehaviourTests` (`GoodSite` serves demo23's pages and the 6-contributor Yoga row; check 10's PASS line stays
"(8 of 8)"; a new "PASS demo showcase demo23@example.com (6 of 6)"; `lines.Take(14)` → 15, `Count == 16` → 17;
every failure test that reads the timing line at `lines[14]` (`FirstTiming` / `NoLaterTiming`) moves to `lines[15]`;
`signIns[^1]` is demo23's sign-in, no longer the administrator's (the administration test's last assertion); the
`Assert.Single(… "GET …community")` request checks become two requests on a good run, since check 13 also reads
`/community`; `DemoCommunityPageFailures`: the "contributors" case, whose wrong value is "Yoga" with "6 contributors",
now gets a wrong count that is not the expected one (e.g. 5), and the good rows give "Yoga" 6; new failure tests for
check 13), `CoverageTests` (ports list and every slice
test's exclusion chain). Integration tests of earlier tasks are unchanged; `DemoAdministrationLoadingTests`'
"earlier tasks" list is unaffected because the new task runs after it.

## R-09 Mutation testing and analyzers

- Stryker on `HT.Application` for `DemoShowcase`, `DemoShowcaseService`, the result types and
  `DemoCommunityExpectations`; surviving mutants fixed with tests (ADR 0022). In a worktree run the whole project.
- Roslynator and `jb inspectcode` over the whole solution (`HabitTracker.slnx`, after `dotnet restore`), so the
  new code in `HT.Application`, `HT.Persistence`, `HT.Ui`, `tools/HT.SmokeCheck` and the unit, integration, UI and
  architecture test projects is all inspected; compare the counts with the solution-wide CLAUDE.md baseline and fix
  every new hint that is not a known false positive (Razor phantoms, migration `CA1861`).
