---

description: "Task list for slice 12, showcase demo account"
---

# Tasks: Showcase demo account

**Input**: Design documents from `specs/013-showcase-demo/`: [plan.md](plan.md), [spec.md](spec.md),
[research.md](research.md), [data-model.md](data-model.md), [contracts/application-api.md](contracts/application-api.md),
[contracts/host.md](contracts/host.md), [quickstart.md](quickstart.md); [ADR 0036](../../docs/adr/0036-demo-showcase-loading.md),
[ADR 0013](../../docs/adr/0013-private-demo-data.md), [ADR 0015](../../docs/adr/0015-demo-hosting.md),
[ADR 0018](../../docs/adr/0018-evaluation-on-read-and-demo-history.md), [ADR 0022](../../docs/adr/0022-mutation-testing.md),
[ADR 0024](../../docs/adr/0024-excusal-and-pause-rules.md), [ADR 0028](../../docs/adr/0028-community-figures.md),
[ADR 0029](../../docs/adr/0029-demo-community-loading.md), [ADR 0006](../../docs/adr/0006-integration-tests.md);
[slice 3 smoke-check contract](../003-demo-hosting/contracts/smoke-check.md).

**Prerequisites**: none locked. This slice has **no acceptance criteria** by owner decision (spec OD-1, ADR 0036):
no `acceptance.md`, no `.feature` files, no AC step definitions. No task creates them, and no task reads, lists,
greps, diffs or edits anything under `tests/HT.AcceptanceTests`. The earlier features' locked AC tests are only
**run** (T001, T027) through `dotnet test` on the project file, and only their results are read (FR-011). The plan's
"Test map" replaces acceptance tests for this slice.

**Tests**: required. The constitution (II, III, V) and `CLAUDE.md` make unit, integration, architecture and
host tests part of done, and the plan's "Test map" names one test for every requirement, scenario and edge case.
xUnit v2 everywhere, hand-written fakes, `FakeTimeProvider`, no mocking library (ADR 0006).

**Conventions used by every task**:

- R is the run date in the default time zone (UTC in tests and on the hosted demo); "R − k" is `R.AddDays(-k)`.
  The unit and integration tests that vary the weekday use the seven run dates Monday 2026-12-14 to Sunday
  2026-12-20 at 10:00 UTC; the tests pinned to one date use Monday 2026-12-14, 10:00 UTC.
- Copy the shape of the nearest precedent and read it first: `DemoPauses` / `DemoPauseService` /
  `DemoPauseStore` for goals with excusals and pauses (slice 7); `DemoCommunity` / `DemoCommunityService` /
  `DemoCommunityStore` for the public display name and the outcome (slice 9); `DemoAdministrationService` and its
  host step for the newest task (slice 11).
- Every result text comes from `OperatorTexts`; no result, log line, exception message or smoke-check line may hold
  a goal name, habit name, note, reason, unit, amount, band, figure or public display name (FR-003, HP-004, HP-005).
  A content scan checks against all of these: `DemoShowcase`'s note and reason constants, `DemoShowcase.GoalNames`,
  the five bare habit names ("Yoga", "Language practice", "Saving money", "Alcohol", "Watching TV") and
  `DemoShowcase.PublicName.Value` ("John Doe").
- `TreatWarningsAsErrors` is on. The pre-commit hook runs the architecture tests (never `--no-verify`), so **each new
  type gets its architecture-test entries in the commit that creates it**, never earlier (a `PublicSurfaceTests`
  `InlineData` for a type that does not exist yet fails) and never later. Each task below names the entries its
  types need.
- Each checkpoint is a commit with the full suite green.

**Organization**: Phase 2 holds what all three stories share: the result types, the port, the writer member, the
store and the store's registration with their fences. After it, US1 adds the data and the service (the MVP: the
account exists with its history when the task runs), US2 proves the community figures, and US3 wires the host step,
changes smoke check 10, adds smoke check 13 and its coverage. Smoke check 10's new "Yoga" expectation lives in US3,
not US2: it is checked against a seeded host (US3-AS4 names "the changed community check"), and it can only pass
once the host runs the new task, so the host step, the check 10 change and their tests land in one commit (Phase 5).

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies on incomplete tasks)
- **[Story]**: Which user story this task belongs to (US1, US2, US3)

---

## Phase 1: Setup

**Purpose**: a known-good starting point and the baselines the final tasks compare against.

- [X] T001 Record the baselines on the unchanged branch (nothing is written in the repo; files go in the session scratchpad). **Recorded 2026-12-08**: build 0 warnings; Unit 4,798, Architecture 349, UI 1,586, Integration 456 passed; AC 1,794 passed; Roslynator 1,083 diagnostics (999 compiler, 84 other; the CLAUDE.md figure 1,079 is 4 compiler diagnostics lower on the same commit), `jb` 279:
  - `dotnet restore HabitTracker.slnx`, `dotnet build HabitTracker.slnx`, `dotnet test HabitTracker.slnx --nologo -v q --logger "console;verbosity=minimal"` (SQL Server `.\COLL1` or `HT_IT_CONNECTION` / `HT_UI_CONNECTION`, ADR 0006); record the per-project pass counts in this task's line;
  - the locked AC tests, which are outside the solution: `dotnet test tests/HT.AcceptanceTests/HT.AcceptanceTests.csproj --nologo -v q --logger "console;verbosity=minimal"`; record the pass count only (FR-011, SC-004);
  - the public API of the AC surface: `roslynator list-symbols HabitTracker.slnx --projects HT.Application --visibility public --depth member`, the same for `HT.Domain` and `HT.Persistence`, into three scratchpad files (T027 compares them; if they are lost, T027 regenerates them from `git merge-base HEAD master` in a temporary scratchpad worktree, as slice 11's T002 describes);
  - `roslynator analyze HabitTracker.slnx` and `jb inspectcode HabitTracker.slnx --stdout -f=Text -e=WARNING --caches-home=<scratchpad>/jbcache --no-updates`; record their totals next to the CLAUDE.md 2026-12-05 baseline (1,079 / 84 / 279), so T025 compares like with like (research R-09)

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: the port, its result types, the writer path and their fences, needed by every story.

**⚠️ CRITICAL**: No user story work can begin until this phase is complete.

- [X] T002 [P] Create the result types in `src/HT.Application/Operator/` per contracts/application-api.md "Results" (research R-02), shaped like `DemoPauseAccountResult.cs` / `DemoPauseLoadingResult.cs` and `DemoCommunityAccountResult.cs` / `DemoCommunityLoadingResult.cs`: `DemoShowcaseAccountResult.cs` (with `DemoShowcaseAccountOutcome { Created, AlreadyExists, DisplayNameTaken }`, `Email`, `Outcome`, `Message`, `Goals` (`DemoGoalsResult?`), `Records` (`DemoRecordsResult?`)) and `DemoShowcaseLoadingResult.cs` (`DemoShowcaseLoadingOutcome { NoPassword, PasswordRuleNotMet, Loaded }`, `Message`, `Accounts`). Put the enums and factory methods where the precedents put theirs. No new `OperatorTexts` constant: "created", "already exists", "public display name already taken", "demo goals added", "demo records added" and the two password texts exist
- [X] T003 [P] Create the port `src/HT.Application/Operator/IDemoShowcaseStore.cs` per contracts/application-api.md "Port" (research R-01): one method `Task<CreateDemoCommunityAccountOutcome> CreateDemoShowcaseAccountAsync(Email email, string password, DemoAccountProfile profile, PublicDisplayName publicDisplayName, IReadOnlyList<DemoPauseGoal> goals, CancellationToken cancellationToken)`, no default on the token, the name not nullable; XML docs stating the contract's semantics (one transaction; DisplayNameTaken or EmailTaken write nothing; a goal on a habit that is not Published is left out with its records, notes, excusals and pauses; a fault rolls back and throws without private content), in the tone of `IDemoPauseStore.cs` and `IDemoCommunityStore.cs`
- [X] T004 Add the member `public Task<CreateDemoCommunityAccountOutcome> CreateParticipantWithExemptionsAsync(Email email, string password, DemoAccountProfile profile, PublicDisplayName publicDisplayName, IReadOnlyList<DemoPauseGoal> goals, CancellationToken cancellationToken)` to `src/HT.Persistence/Habits/DemoAccountWriter.cs` (public like its other members; the class is `internal sealed`; after T003; research R-01, R-03). It composes what exists: the private generic `CreateAsync<TGoal>` (transaction, name check under UPDLOCK/HOLDLOCK, user with participation, Published-habit lookup) with `habitOf` = `static goal => (goal.History.Goal.CatalogHabitName, goal.History.Goal.AcceptedStates)` and a `writeGoal` that calls `WriteGoalAsync(owner, habit, goal.History, profile, ct)` and then `WriteExemptionsAsync(goalId, goal, ct)`, exactly as `CreateWithExemptionsAsync` writes a goal. Add an XML summary naming slice 12 and research R-01. Then create `src/HT.Persistence/Habits/DemoShowcaseStore.cs` (`internal sealed`, implements `IDemoShowcaseStore`) over it, in `DemoCommunityStore.cs`'s shape (its writer construction, with "Demo showcase loading" in the failure text)
- [X] T005 Register the store and fence the Phase 2 types, in one commit with T002 to T004 (and T006): register `IDemoShowcaseStore` → `DemoShowcaseStore` in `src/HT.Persistence/PersistenceServiceCollectionExtensions.cs` beside `IDemoCommunityStore`. Architecture tests (research R-07; copy the `IDemoCommunityStore` entries): `tests/HT.ArchitectureTests/ApplicationDependencyTests.cs` `OnlyTheDemoShowcaseServiceMayDependOnTheDemoShowcaseStorePort` (the service is matched by the regex `^HT\.Application\.Operator\.DemoShowcaseService([+/].*)?$`, a string, so it needs no service type yet); `tests/HT.ArchitectureTests/UiDependencyTests.cs` `NoUiTypeMayDependOnTheDemoShowcaseStorePort`; `tests/HT.ArchitectureTests/PersistenceDependencyTests.cs` `[InlineData("HT.Persistence.Habits.DemoShowcaseStore")]` in the store-is-internal theory; `tests/HT.ArchitectureTests/PublicSurfaceTests.cs` `InlineData` for `IDemoShowcaseStore`, `DemoShowcaseAccountResult`, `DemoShowcaseAccountOutcome`, `DemoShowcaseLoadingResult`, `DemoShowcaseLoadingOutcome` only. Set `docs/roadmap.md` row 12 to `implementing` and its `updated_at` in this commit (the first code commit). Run `dotnet test tests/HT.ArchitectureTests --nologo -v q`
- [X] T006 [P] Create `tests/HT.UnitTests/Fakes/FakeDemoShowcaseStore.cs` (after T003), in `FakeDemoCommunityStore.cs`'s shape: records every call's arguments, returns a settable `CreateDemoCommunityAccountOutcome` (default `Created`)

**Checkpoint**: the solution builds and every test passes; the store is registered and fenced, nothing calls it yet.
Commit.

---

## Phase 3: User Story 1 - A reviewer explores a believable personal history (Priority: P1) 🎯 MVP

**Goal**: demo showcase loading, run on its own, creates `demo23@example.com` with the five goals of FR-004 and the
records, notes, excusals and pause of FR-005 to FR-009, and the account's reports give the plan's figures.

**Independent Test**: on an empty database with the seed catalog, run demo showcase loading at Monday 2026-12-14,
10:00 UTC and read `demo23`'s goals as `demo23` through the existing use cases: five goals, the plan's
"Expected figures" (consistency, streaks, trend bars), every FR-010 state.

### Implementation for User Story 1

- [X] T007 [US1] Create `src/HT.Application/Operator/DemoShowcase.cs`, `public static class`, pure (research R-03, contracts/application-api.md "DemoShowcase", data-model.md "Goals", "Dates", "Exemptions", "Records and notes"; spec FR-004 to FR-009 word for word):
  - `IReadOnlyList<DemoPauseGoal> For(DateOnly runDate)`: the five goals in FR-004's order, each `DemoGoal.OnCatalogHabit(habitName, [CatalogHabitState.Published], target, ownName: null, startDate: R − 104)` with data-model.md's targets; V = `R − 56` moved back to its Monday; `FirstYogaDayOnOrAfter(d)` = the first Monday, Wednesday or Friday on or after d. Records: "Yoga" "Yes" on every Yoga day R − 104 … R − 2 except the two excused days, FirstYogaDay(R − 75), FirstYogaDay(R − 12) and the pause, "No" on FirstYogaDay(R − 35); "Language practice" 20 min Saturday/Sunday, 15 otherwise, R − 104 … R − 2, 10 min on R − 80 and R − 40, 12 min on R − 9, none on R − 70, R − 69, R − 15 and in the pause; "Saving money" 100 on the Friday of each evaluated week whose Friday ≤ R − 2, 150 in the week ∋ R − 98, 60 in the week ∋ R − 63, 80 in the week ∋ R − 21, none in the week ∋ R − 84 and week V; "Alcohol" 2 on the Saturday of each evaluated week whose Saturday ≤ R − 2, week V 3 on its Wednesday and 3 on its Saturday, 4 in the week ∋ R − 28, 0 in the week ∋ R − 14, none in the week ∋ R − 77; "Watching TV" 40 min Monday to Friday and 60 min Saturday/Sunday R − 104 … R − 2, 0 min V … V + 6, 120 on R − 95, 90 on R − 66, 150 on R − 18, none on R − 45, R − 44 and R − 6. Only weeks from the goal's first evaluated week (the first Monday on or after R − 104) get week records. Excusals: Yoga FirstYogaDay(R − 90) "Dentist appointment." and FirstYogaDay(R − 20) "Work trip."; pauses V … V + 6 "Vacation." on Yoga, Language practice and Saving money only. Notes (per-week notes keyed by the week's Monday, as `DemoNote` documents): Yoga FirstYogaDay(R − 35) "Back pain."; Language practice R − 80 "Tired after work.", R − 15 "Forgot, long day at work."; Saving money Monday of the week ∋ R − 98 "Bonus month.", Monday of the week ∋ R − 63 "Car repair this week."; Alcohol V "Vacation.", Monday of the week ∋ R − 28 "Friend's birthday.", Monday of the week ∋ R − 14 "Dry week."; Watching TV V "No TV on vacation.", R − 95 "Football final.", R − 18 "Movie marathon."
  - helpers copied from `DemoPauses.cs` (`Amount`, `Note`, `Reason`, `TargetOf`, and its `string`-returning `SeedNameOf` for the goals' habit names); for the `HabitName` of `CommunityContributions` use the `HabitName`-returning `SeedNameOf` of `DemoCommunity.cs` (copy it under another name, e.g. `SeedHabitNameOf`). A failure to create a value is a programming error, thrown as there;
  - `IReadOnlyList<string> GoalNames`: the five names derived through `GoalText.TargetText` in FR-004 order ("Yoga, 3 days a week", "Language practice, 15 min daily", "Saving money, 100 dollars, once a week", "Alcohol, at most 3 drinks, once a week", "Watching TV, at most 60 min a day");
  - `PublicDisplayName PublicName` = "John Doe" (created as `DemoCommunity.NameOf` does); `ConsistencyBand SignInBand` = `NinetyPlus`; `IReadOnlyList<(HabitName Habit, ConsistencyBand Band)> CommunityContributions` = `[("Yoga", NinetyPlus)]` (research R-04);
  - `public const string` for every note and reason text above, used by the tests and the content scans.
  In the same commit add `[InlineData("HT.Application.Operator", "DemoShowcase")]` to `tests/HT.ArchitectureTests/PublicSurfaceTests.cs`
- [X] T008 [US1] Create `src/HT.Application/Operator/DemoShowcaseService.cs` per contracts/application-api.md "DemoShowcaseService" (after T002, T003, T007), with an explicit constructor `(IDemoShowcaseStore demoShowcase, IAccountStore accounts, TimeProvider clock, InstallationTimeZone defaultZone)` that guards every argument with `ArgumentNullException.ThrowIfNull`, exactly as `DemoPauseService`'s does (not a primary constructor); `public const string DemoEmail = "demo23@example.com"`; `LoadAsync(string? demoPassword, CancellationToken cancellationToken)`. Flow, as `DemoPauseService.LoadAsync`: blank password → `NoPassword`; `PasswordRule` not met → `PasswordRuleNotMet`; read `now` once; R = the zone's date at `now`; email found (ignoring case) → `AlreadyExists`, nothing else read; else one store call with `new DemoAccountProfile(null, zone, now)`, `DemoShowcase.PublicName` and `DemoShowcase.For(R)`: `Created` → `Created` with goals "demo goals added" and records "demo records added" (also when goals are left out, FR-003), `EmailTaken` → `AlreadyExists`, `DisplayNameTaken` → `DisplayNameTaken` with "public display name already taken". In the same commit: register `DemoShowcaseService` in `src/HT.Application/ApplicationServiceCollectionExtensions.cs` beside `DemoCommunityService`; add `typeof(DemoShowcaseService)` to `OnlyTheHostsOperatorTypesMayDependOnTheOperatorServices` in `tests/HT.ArchitectureTests/UiDependencyTests.cs`; add `[InlineData("HT.Application.Operator", "DemoShowcaseService")]` to `PublicSurfaceTests.cs`
- [X] T009 [P] [US1] Write `tests/HT.UnitTests/Application/Operator/DemoShowcaseTests.cs` part 1, the data (after T007; FR-004 to FR-009, plan "Test map"; follow `DemoPausesTests.cs`), each `[Theory]` over the seven run dates unless pinned:
  - the five goals in order, their habits, targets, start date R − 104, `GoalNames` equal to the derived names;
  - every record, note, excusal and pause date and value of T007, per goal; one record per evaluated week on the per-week goals (two in Alcohol's week V); nothing on R − 1 or R; V is a Monday and V … V + 6 lies within R − 62 … R − 50; every record and note on or after the start; no two excusals on a date; no overlapping pauses;
  - pinned to R = 2026-12-14: V = 2026-10-19, the per-week goals' first week starts 2026-09-07, Yoga's first day 2026-09-02, and the record counts of plan "Scale/Scope" (Yoga 37, Language practice 93, Saving money 12, Alcohol 14, Watching TV 100; 256 in all), and 258 for R = 2026-12-20 (Sunday);
  - every record value passes `RecordValue.TryCreate` for its goal's measurement; every note and reason passes its value checks unchanged; the text constants equal the spec's; `For` is pure (two calls give equal data); `PublicName` passes the name checks
- [X] T010 [US1] Extend `tests/HT.UnitTests/Application/Operator/DemoShowcaseTests.cs` with part 2, the figures (after T009; FR-010, SC-002, US1-AS2, US1-AS3; plan "Expected figures"). Turn each `DemoPauseGoal` into a domain `Goal` with its `GoalExemptions` from its excusals and pauses (read how `DemoCommunityTests.ToGoal` / `Participants` and the slice 7 report tests do it) and evaluate with the real `Evaluator`, `Consistency`, the streak calculation and `TrendBuilder.Of` (the overload with exemptions) at the run time:
  - pinned to Monday 2026-12-14, 10:00 UTC: exactly the plan's table: "Yoga, 3 days a week" 92% (36 of 39), current 4 / longest 13 commitments, 12 weekly bars; "Language practice, 15 min daily" 93% (89 of 95), 6 / 24 commitments, 14 daily bars; "Saving money, 100 dollars, once a week" 75% (9 of 12), 1 / 4 weeks, 12 weekly bars; "Alcohol, at most 3 drinks, once a week" 76% (10 of 13), 2 / 3 weeks, 12 weekly bars; "Watching TV, at most 60 min a day" 94% (96 of 102), 3 / 28 days, 14 daily bars. If the real evaluation gives other values, stop: the test follows the evaluation, update plan.md's table and re-check FR-012 (T014); tell the owner if FR-012 fails (spec Assumptions);
  - each weekday: the goals' histories together contain Met; Failed from a partial Build amount, from a "No" and from a Reduce total over the limit; Missed; Missed with a note (Language practice R − 15); Excused with a reason; Paused; Pending (FR-010); every goal has a consistency with its count and both streaks; the bar counts above; a bar has no value exactly when its day or week has no record;
  - US1-AS3, each weekday: "Yoga" shows the two excused days with their reasons and week V's days Paused; "Alcohol" week V Failed with the note "Vacation."; "Watching TV" every day of V Met
- [X] T011 [P] [US1] Write `tests/HT.UnitTests/Application/Operator/DemoShowcaseLoadingTests.cs` (after T006, T008; FR-001, FR-003, US3-AS1 to AS3 service paths; follow `DemoPauseLoadingTests.cs` and `DemoCommunityLoadingTests.cs` in the unit tests): the constructor refuses each null argument (as those files' constructor tests do); null, blank and rule-breaking passwords give their outcome and message and no store call; an existing `demo23@example.com` (also in other case) gives "already exists" with no store call; a new account: one store call with `DemoEmail`, the demo password, no account name, the default zone, `now` as the creation time, "John Doe" and `DemoShowcase.For(R)` for R of `FakeTimeProvider`'s now; store `Created` → "created", "demo goals added", "demo records added"; `EmailTaken` → "already exists" without goals or records; `DisplayNameTaken` → "public display name already taken" without goals or records; no result message contains anything the Conventions' content scan lists
- [X] T012 [US1] Write `tests/HT.IntegrationTests/Operator/DemoShowcaseLoadingTests.cs` on `HT-IT-SEED` (after T004, T005, T008; follow `DemoPauseLoadingTests.cs`: `[Collection(SeedDatabaseCollection.Name)]`, `HtDatabase.ResetAsync`, a provider per test with its own `FakeTimeProvider`, `LogCapture`, names prefixed "It Ds" / "it-ds-"). Plan "Test map" rows:
  - US1-AS1, FR-002: demo showcase loading at Monday 2026-12-14 10:00 UTC on a reset database gives "created"; the account has no account name, the default zone, the run time as creation time, no custom habits, participation on as "John Doe"; read as `demo23` through the existing goal, history and report use cases: the five goals, the excusals with their reasons, week V's Paused days; US1-AS3's Alcohol and Watching TV vacation results; the plan's figures for that date (a `[Theory]` over the seven weekdays for the FR-010 states, as `DemoPauseLoadingTests.US6_AS1_AS2_SC_006…` does);
  - FR-004: with "Yoga" unpublished, the Yoga goal is left out with its records, notes, excusals and pause, the other four are written, the results are still "created", "demo goals added", "demo records added";
  - US3-AS3, FR-001: with "JOHN DOE" held by an account created in the test (any case), the result is "public display name already taken" and no `demo23` user, goal or other row exists;
  - FR-002, HP-005: a write failure in the middle of the account (inject it as `DemoPauseLoadingTests.A_write_failure_after_the_records_and_notes_rolls_the_account_back…` does) leaves no `demo23` row, and the exception and `LogCapture` hold nothing the Conventions' content scan lists;
  - SC-004, US3-AS2: a second run gives "already exists" and `demo23`'s row counts are unchanged; with `demo23@example.com` created beforehand as a plain user (and once as an administrator), the result is "already exists" and that account is unchanged

**Checkpoint**: the full suite passes; the account and its history exist when the task runs on its own (the host
does not run it yet). Commit (T007 and T008 can be separate commits, each with its fences; the tests with them or
right after).

---

## Phase 4: User Story 2 - The presenter explains community figures with John Doe (Priority: P2)

**Goal**: after all startup tasks, "John Doe" is in "90%+", "Yoga" shows "90%+" with 6 contributors, the four other
showcase habits show "Insufficient community data", and the merged expectation for smoke check 10 is proven.

**Independent Test**: run every demo task in order on an empty database at a run time from 2026-12-14 to 2026-12-20
and read the community views anonymously.

### Implementation for User Story 2

- [X] T013 [P] [US2] Create `src/HT.Application/Operator/DemoCommunityExpectations.cs` (research R-04, contracts/application-api.md): `public static class` with `WholeDemoDataPerformance` of type `IReadOnlyList<(HabitName Habit, ConsistencyBand? Band, int? Contributors)>` (the element type of `DemoCommunity.ExpectedPerformance`): each `DemoCommunity.ExpectedPerformance` row in its order, with `Contributors + 1` and the band of `DemoShowcase.CommunityContributions` for a habit listed there, other rows unchanged. No band list. `DemoCommunity` and its tests stay unchanged (F010 locked). In the same commit add `[InlineData("HT.Application.Operator", "DemoCommunityExpectations")]` to `tests/HT.ArchitectureTests/PublicSurfaceTests.cs`
- [X] T014 [US2] Extend `tests/HT.UnitTests/Application/Operator/DemoShowcaseTests.cs` with part 3, the community (after T010, T013; FR-012, US2-AS2, HP-004; follow `DemoCommunityTests.The_smoke_check_members_equal_the_computed_figures` and its `Participants` helper): for each of the seven run dates, the participants of `DemoCommunity.For(R)` plus `demo23` from `DemoShowcase.For(R)` (with its `GoalExemptions`), counted by `CountedResults.Of` in the ADR 0028 window and combined by `CommunityFigures.Of`: John qualifies (≥ 10 counted results) and is in "90%+" (pinned on 2026-12-14: 68 of 75; Yoga 10 of 11, Language practice 26 of 28, Watching TV 26 of 28, Saving money 3 of 4, Alcohol 3 of 4); every slice 9 participant keeps the band of `DemoCommunity.ExpectedBands`; "Yoga" "90%+" with 6 contributors; "Reading" and "Walking" as slice 9; "Language practice", "Saving money", "Alcohol", "Watching TV" have fewer than 5 contributors; `DemoCommunityExpectations.WholeDemoDataPerformance` equals the computed performance rows; `DemoShowcase.SignInBand` equals John's band. Also a test that `WholeDemoDataPerformance` differs from `DemoCommunity.ExpectedPerformance` only in the "Yoga" row
- [X] T015 [US2] Extend `tests/HT.IntegrationTests/Operator/DemoShowcaseLoadingTests.cs` (after T012; US2-AS1, US2-AS2, FR-012, SC-003): run the seed catalog and every demo task in startup order (as `DemoAdministrationLoadingTests` runs the earlier tasks), then demo showcase loading, as a `[Theory]` over the seven run dates; read the community views as an anonymous visitor: "John Doe" in "90%+"; "Yoga" "90%+" with "6 contributors"; the four other showcase habits "Insufficient community data"; every slice 9 participant in its band; nothing of the Conventions' content scan other than "John Doe" and the habit names where the views show them, and never `demo23@example.com`

**Checkpoint**: the full suite passes (the host and the smoke check are not changed yet). Commit.

---

## Phase 5: User Story 3 - The operator runs and checks the task (Priority: P3)

**Goal**: the host runs demo showcase loading at every start after demo administration loading and logs it like the
other demo tasks; smoke check 10 expects the whole demo data's performance and the new check 13 passes, with full
coverage of the new port.

**Independent Test**: start the host twice on the same database and read the startup log; run the smoke check
against a freshly seeded host (`SmokeCheckHostTests`).

**One commit**: T016 to T021 land together. Once the host runs the task (T016), a seeded host has 6 "Yoga"
contributors, which the old check 10 rejects; once check 10 expects 6 (T018), a host without the task fails it. So
`SmokeCheckHostTests.A_freshly_seeded_host_passes_every_check` is green only with both.

### Implementation for User Story 3

- [X] T016 [US3] Add the step to `src/HT.Ui/Operator/StartupTasks.cs` (after T008; HP-001, research R-05, contracts/host.md "Startup order", "Log lines"): `await RunStepAsync("Demo showcase loading", logger, () => LoadDemoShowcaseAsync(services, logger));` after "Demo administration loading"; `LoadDemoShowcaseAsync` in `LoadDemoCommunityAsync`'s shape: a non-`Loaded` result logs `LogDemoShowcaseLoading(logger, result.Message)`, a new `[LoggerMessage(Level = LogLevel.Information, Message = "Demo showcase loading: {Result}")]`; each account `LogHistoryAccountLines(logger, account.Email, account.Message, account.Goals, account.Records)`. A fault is logged by `RunStepAsync` as "Demo showcase loading failed; the app starts without it"
- [X] T017 [US3] Update the host startup tests (after T016; HP-001, HP-003, research R-08):
  - `tests/HT.UiTests/Operator/StartupTasksDemoTests.cs`: every `AssertDemoLines` expectation (11 call sites, an exact list of the information "Demo " lines) gains demo23's lines where the run reaches the new step: `Demo account demo23@example.com: created`, `Demo goals demo23@example.com: demo goals added`, `Demo records demo23@example.com: demo records added` after `demo22`'s on a valid password, `Demo account demo23@example.com: already exists` on a second start; this covers the fault tests of the earlier steps, the taken-catalog-name test and the taken-display-name test, not only the valid-password and second-start lists. The no-password and weak-password line lists gain `Demo showcase loading: no demo password configured` / `Demo showcase loading: demo password does not meet the password rule`. The demo administration fault test's `Assert.Equal(error, log.Last(e => e.Message.StartsWith("Demo ", …)))` (line 617) is no longer true, because demo23's lines follow it: assert instead that the error follows the last line of demo19 to demo22 and precedes demo23's, as the earlier fault tests do with `IndexOf`. `Every_demo_goals_line_holds_the_demo_email_and_the_result_text_only` (lines 226–235, an exact list of the "Demo goals " lines) gains `Demo goals demo23@example.com: demo goals added` after `DemoCommunity.Emails`; check the other exact per-kind lists of this file (for example the "Demo records " list) the same way. The records list and the no-content scan (the Conventions' full list) cover the new step; a new fault test for the new step (its port throws: the error line is logged, no demo23 row exists, the start continues, as the administration fault test does); a new test with "John Doe" held by another account gives `Demo account demo23@example.com: public display name already taken`;
  - `tests/HT.UiTests/Host/StartupLogTests.cs`: both tests that compare "Demo " lines — the 22 → 23 "Demo account" lines and the exact list after demo3 (lines 40 and 67) — gain demo23's lines and the step order
- [X] T018 [US3] Change smoke check 10 in `tools/HT.SmokeCheck/SmokeCheckRunner.cs` (after T013; HP-004, research R-04, contracts/host.md "Check 10"): the performance part reads `DemoCommunityExpectations.WholeDemoDataPerformance` instead of `DemoCommunity.ExpectedPerformance`; the band parts keep `DemoCommunity.ExpectedBands`; the sign-in part unchanged; the line stays `PASS demo community demo8@example.com (8 of 8)`. Update the check's XML docs. In `tests/HT.UiTests/SmokeChecks/RunnerBehaviourTests.cs`: `GoodSite()`'s community page serves "Yoga" with "6 contributors"; in `DemoCommunityPageFailures` the "contributors" case (lines 801–802), whose wrong value is now "Yoga" with "6 contributors", gets a wrong count that is not 6 (for example "5 contributors"), and the other cases' good "Yoga" rows say 6
- [X] T019 [US3] Add smoke check 13 to `tools/HT.SmokeCheck/SmokeCheckRunner.cs` after check 12 (after T016, T018; HP-004, research R-06, contracts/host.md "Check 13"), modelled on check 8: name `demo showcase demo23@example.com`; sign in as `DemoShowcaseService.DemoEmail` with the demo password; part 1 `GET /goals`: `NamesPart.Of(GoalsPath, status, PageReader.ReadGoalNames(html), DemoShowcase.GoalNames, "goal names")` (5 expected names); part 2 `GET /community`: `DemoShowcase.PublicName` in the row of `CommunityTexts.BandLabel(DemoShowcase.SignInBand)`, counted as check 10's band part counts a name (1 expected name); `PartsLine` gives `PASS demo showcase demo23@example.com (6 of 6)` or a FAIL whose reason holds counts, a path or a status only. Add the five entries of `IDemoShowcaseStore.CreateDemoShowcaseAccountAsync` to `tools/HT.SmokeCheck/SmokeCheckCoverage.cs` (36 → 41): `email`, `password`, `profile`, `publicDisplayName` → "13 demo showcase: …"; `goals` → "13 demo showcase: …" and "10 demo community: …" for the "Yoga" contributor count (in the wording of the existing entries); update the summary docs that list the ports
- [X] T020 [US3] Update the smoke-check tests for check 13 (after T019; research R-08):
  - `tests/HT.UiTests/SmokeChecks/RunnerBehaviourTests.cs`: `GoodSite()` accepts demo23's sign-in and serves its `/goals` page with the five names and a `/community` page with "John Doe" in the "90%+" row; the good run's lines gain `PASS demo showcase demo23@example.com (6 of 6)`; in the good run (lines 340–353) `lines.Take(14)` → 15, the timing line `lines[14]` → `lines[15]`, "RESULT PASS" `lines[15]` → `lines[16]`, `Count == 16` → 17; every failure test that reads the timing line at `lines[14]` (`FirstTiming` / `NoLaterTiming`) reads `lines[15]`, and any that reads the RESULT line at `lines[15]` reads `lines[16]`; both `Assert.Equal(7, … "GET …goals")` request counts (lines 356 and 1381) become 8; every `Assert.Single(… "GET …community")` on a run in which check 13's sign-in is accepted (the good run at line 379 and the failing Profile-tab run at line 849, among others) becomes two requests (check 10 and check 13); the administration test's `signIns[^1]` (line 418) is now demo23's sign-in (assert it, and assert the administrator's sign-in by its own position); new failure tests for check 13: sign-in refused, `/goals` not 200, a goal name missing, "John Doe" missing or in another band, each with its FAIL line, holding no name;
  - `tests/HT.UiTests/SmokeChecks/CoverageTests.cs`: `Ports` gains `typeof(IDemoShowcaseStore)`; every slice test's exclusion chain gains `&& e.Port != typeof(IDemoShowcaseStore)` (their counts 22, 27, 31 … stay); slice 11's total becomes `SmokeCheckCoverage.Entries.Count(e => e.Port != typeof(IDemoShowcaseStore))` == 36; a new slice 12 test lists the five expected entries and the total 41;
  - `tests/HT.UiTests/Host/SmokeCheckHostTests.cs`: the check names and PASS lines gain check 13 (check 10 stays "(8 of 8)"); the rule-breaking-password FAIL lines and the content list gain the showcase's (the Conventions' full list)
- [X] T021 [US3] Update `specs/003-demo-hosting/contracts/smoke-check.md` (after T018, T019; contracts/host.md "Smoke check"): check 10's row in "Checks, in order" ("Yoga" with "90%+" and "6 contributors" on a host where all startup tasks ran; still 8 expected texts) and its per-check details (the expectation comes from `DemoCommunityExpectations.WholeDemoDataPerformance`); a check 13 row and its per-check details (its two parts and reasons); the port `IDemoShowcaseStore` in the "Coverage rule" list and its five rows in the table; the "Output" lines `PASS demo showcase demo23@example.com (6 of 6)` / `FAIL demo showcase demo23@example.com: <reason>`

**Checkpoint**: the full suite passes; the host runs demo showcase loading as the tenth startup task and the smoke
check passes against a local host with demo data (`SmokeCheckHostTests`). Commit T016 to T021 as one commit.

---

## Phase 6: Polish & Cross-Cutting Concerns

- [ ] T022 [P] Update `docs/operations/hosted-demo.md` (HP-006): the task in the startup list, `demo23@example.com` and "John Doe", the new startup lines, check 13 and check 10's "Yoga" with 6 contributors on a host where all startup tasks ran. Update `README.md` "## Status" with slice 12, in the form of the earlier slices' entries
- [ ] T023 [P] Check that `CONTEXT.md` ("Demo showcase loading", "Demo account" with `demo23` and the "John Doe" exception, "Demo refresh"), ADR 0036 and `docs/roadmap.md` row 12 and note 12 match what was built (HP-006); change them only where implementation sharpened something
- [X] T024 Run Stryker from `tests/HT.UnitTests` over the whole project (a worktree: `--since` finds nothing): `dotnet stryker --project HT.Application.csproj` (ADR 0022, research R-09). Kill every surviving mutant in `DemoShowcase`, `DemoShowcaseService`, `DemoShowcaseAccountResult`, `DemoShowcaseLoadingResult` and `DemoCommunityExpectations` with a test; a `// Stryker disable` comment only for an equivalent mutant, with its reason
- [ ] T025 Run `dotnet restore HabitTracker.slnx`, then `roslynator analyze HabitTracker.slnx` and `jb inspectcode HabitTracker.slnx --stdout -f=Text -e=WARNING --caches-home=<scratchpad>/jbcache --no-updates` over the whole solution (research R-09); compare with T001's totals; fix every new hint that is not a known false positive (CLAUDE.md: Razor phantoms, migration `CA1861`, the `jb` route paths); update the CLAUDE.md baseline paragraph with the new totals and what the rise comes from, in the style of the earlier slices' entries
- [X] T026 Ask the owner to correct spec.md's OD-5 sentence ("the account stays visibly synthetic through its `example.com` email", spec Clarifications) and confirm the constitution VI exception (plan "Spec discrepancies"); edit spec.md only on the owner's answer
- [X] T027 Final verification against T001's baselines. **Result 2026-12-08**: build 0 warnings; Unit 4,928 (+130), Architecture 360 (+11), UI 1,601 (+15), Integration 480 of 481 in the full run, where slice 10's `DecisionRaceTests.HP010_…(SaveAsDraft, Approve, "da")` failed once on its race ("A catalog habit with this name already exists" instead of "not waiting for review") and passed in 5 of 5 reruns alone: a timing flake in a test this slice does not touch; AC 1,794 passed (same as T001); public API diff: additions only, all of contracts/application-api.md, nothing removed or changed; manual walk on the non-empty dev database: step 2 (the three demo23 lines after demo22's) and step 5 (`already exists` on restart) verified; step 4: "John Doe" in "90%+", "Yoga" 6 contributors, the four other showcase habits "Insufficient community data", while "Yoga"'s band read "70%+" because the dev database holds older demo data and an extra participant (step 1's empty database is the precondition; the band on an empty database is covered by T015). Steps 1 and 3 (empty database, signing in as demo23) are unverified, left to the owner, covered by T012, T015, T017; "Hosted demo" unverified until deployment:
  - `dotnet build HabitTracker.slnx` (no warning) and `dotnet test HabitTracker.slnx --nologo -v q --logger "console;verbosity=minimal"`: every test passes; record the per-project counts next to T001's;
  - `dotnet test tests/HT.AcceptanceTests/HT.AcceptanceTests.csproj --nologo -v q --logger "console;verbosity=minimal"`: the same pass count as T001, no failure (FR-011, SC-004); on a failure report only the test name and assertion, never open the AC project's code;
  - regenerate T001's three `roslynator list-symbols` files and diff them: no removed or changed line; every added line is one of this slice's new public types or members of contracts/application-api.md (`DemoShowcase`, `DemoShowcaseService`, the two result types and their enums, `IDemoShowcaseStore`, `DemoCommunityExpectations`); record the result in the PR description draft;
  - walk quickstart.md "Manual check (local)" **as far as the session allows** (as slice 9's T085 did): the session may start the app (`dotnet run --project src/HT.Ui --launch-profile https`, `https://localhost:7194`), read the startup log (step 2, 5) and check the anonymous Community view (step 4). It never reads or types the demo password (User Secrets) and never empties the local dev database itself. Step 1 (an empty database) and step 3 (signing in as `demo23`) are the owner's: ask the owner to do them or to confirm the database may be reset; what is not done is labelled unverified, with the tests that cover it (T012, T015, T017). Note anything that differs and fix it. "Hosted demo" stays unverified until the deployment runs

---

## Dependencies & Execution Order

### Phase dependencies

- **Setup (Phase 1)**: none.
- **Foundational (Phase 2)**: after Setup; blocks every story. Self-contained: its commit holds only types it creates.
- **US1 (Phase 3)**: after Phase 2. MVP.
- **US2 (Phase 4)**: after US1 (needs `DemoShowcase` and T010's goal conversion; T015 extends T012's file).
- **US3 (Phase 5)**: after US1 (T016 needs the service) and US2 (T018 needs T013). One commit.
- **Polish (Phase 6)**: after US3.

### Task dependencies

- T003 → T004 → T005; T003 → T006; T002, T003 → T005.
- T007 → T008; T007 → T009 → T010 → T014; T013 → T014, T018.
- T006, T008 → T011; T004, T005, T008 → T012 → T015.
- T008 → T016 → T017; T016, T018 → T019 → T020; T018, T019 → T021.
- T001 → T025, T027.

### Parallel opportunities

- Phase 2: T002, T003 and (after T003) T006 are different files.
- US1: T009 (data tests) and T011 (service tests) once T007 / T008 exist; T012 can be written while T010 is in
  progress (different projects).
- US2: T013 can be written while T010 is finishing (different file); T015 (integration) once T013 and T012 exist.
- US3: T017 (host tests) and T018 (smoke check 10) touch different files once T016 exists.
- Polish: T022 and T023 (different documents), while T024 runs.

---

## Parallel Example: User Story 1

```text
After T007 and T008:
Task: "T009 Write DemoShowcaseTests part 1 in tests/HT.UnitTests/Application/Operator/DemoShowcaseTests.cs"
Task: "T011 Write DemoShowcaseLoadingTests in tests/HT.UnitTests/Application/Operator/DemoShowcaseLoadingTests.cs"
Task: "T012 Write DemoShowcaseLoadingTests in tests/HT.IntegrationTests/Operator/DemoShowcaseLoadingTests.cs"
```

## Parallel Example: User Story 2

```text
After T012 and T013:
Task: "T014 Extend DemoShowcaseTests with the community in tests/HT.UnitTests/Application/Operator/DemoShowcaseTests.cs"
Task: "T015 Extend the integration test with the community read in tests/HT.IntegrationTests/Operator/DemoShowcaseLoadingTests.cs"
```

## Parallel Example: User Story 3

```text
After T016:
Task: "T017 Update the host startup tests in tests/HT.UiTests/Operator/StartupTasksDemoTests.cs and Host/StartupLogTests.cs"
Task: "T018 Change smoke check 10 in tools/HT.SmokeCheck/SmokeCheckRunner.cs"
```

---

## Implementation Strategy

### MVP first (User Story 1)

1. Phase 1 (baselines), Phase 2 (port, writer, store, their fences).
2. Phase 3: the data, the service and their tests. Stop and validate: the account and its history exist and the
   plan's figures hold for 2026-12-14. If a figure differs, update plan.md before going on (T010).

### Incremental delivery

1. US1 → the account and its history (task not yet run by the host).
2. US2 → the community proof and the merged expectation for check 10.
3. US3 → the host step, the log lines, smoke check 10's new expectation, smoke check 13 and its coverage, in one
   commit.
4. Polish → docs, README, Stryker, analyzers, the owner's OD-5 answer, the full suite, the AC tests, the public-API
   comparison and the manual walk.

One branch, one PR (`claude/zealous-gagarin-2dbe2d` → `master`); the owner requests reviews and merges.
