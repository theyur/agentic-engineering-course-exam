# Critic pass 1: tasks for 010-community

**Verdict**: REVISE
**Date**: 2026-11-28
**Reviewed**: specs/010-community/tasks.md (against spec.md, plan.md, research.md, data-model.md, quickstart.md, contracts/application-api.md, contracts/host.md, acceptance.md, the constitution, CLAUDE.md, ADR 0006/0010/0029, and the code and tests under src/, tools/ and tests/)

## Notes

### MAJOR-1: T028 tells `CommunityStore` to build goals through `GoalMapping` without a habit name, which the mapping cannot do, and the Conventions forbid the addition that would make it possible
- **Where**: tasks.md T028 (line 255: "Build each `Goal` through `GoalMapping` with no own name … Project only the columns these need: no … goal name, note, ending note, reason or habit name is selected. Read … `GoalStore.cs`, `GoalMapping.cs` … first and reuse their mapping; change none of their behaviour", and "(1) … in one query as `GoalStore` reads them (`AsSingleQuery`)"). Conventions "Locked AC code" (lines 109-119: "Only these are added to existing types: …", then "If a task seems to need more, stop and ask the owner"). plan.md Project Structure (line 182: "`Goals/GoalMapping.cs` # reused for the community read's goals (no own name)").
- **Against**: `src/HT.Persistence/Goals/GoalMapping.cs`. The only member that builds a `Goal` is `ToStoredGoal(GoalReadRow)` (lines 65-96). It always builds the habit view, and `CatalogView` (lines 174-177) throws "A stored goal's catalog habit is missing." unless `CatalogHabitName`, `CatalogHabitCategory` and `CatalogHabitState` are all set. `AttemptsOf`, `HabitOf`, `ToVersion` and `EndingOf` are `private`. `GoalStore`'s read (`GoalStore.cs:566-577`) selects `g.CatalogHabit!.Name` and the other habit columns for exactly this reason.
- **Reasoning**: T028 gives three instructions that cannot all hold:
  - reuse `GoalMapping`, changing none of its behaviour;
  - select no habit name, which R-04 lists under "Not carried";
  - add nothing to an existing type outside the Conventions' closed list. `GoalMapping` is an existing `HT.Persistence` type and is not on the list.

  Building a `Goal` with no habit columns needs one of three things. A new internal entry point on `GoalMapping` is forbidden by the list. A copy of the attempt, version and ending mapping contradicts "reuse their mapping". Fabricated constant habit values in the projection, discarded afterwards, are a workaround that no artifact describes. "In one query as `GoalStore` reads them" points the implementer at the very projection that selects the habit name. Under the Conventions' own rule, the implementer has to stop at the core store task of the storage commit (T025 to T029), and every later phase depends on that commit.

### MINOR-1: Existing tests that fail on purpose are missing from the "changes on purpose" list, which classes them as regressions
- **Where**: tasks.md Conventions (lines 120-122: "A test that fails after a change is a regression to fix, unless this file names it as a test that changes on purpose (the Community absences and tab lists of T045, T056, T064 and T060, …)"). T056 (line 351: "Change on purpose the Community absences in `CatalogHabitDetailTests`"). T064 (line 380: "the Community absences in `HomeVisitorTests`"). T046 (line 299).
- **Against**: HP-004 and HP-005 (the card for every audience, also with no suggestions and no goals; the Home section also with no participant). Assertions that HP-004 and HP-005 break and that are not absence checks:
  - `tests/HT.UiTests/Components/Pages/CatalogHabitDetailTests.cs:120`: card titles exactly "Suggested starting goals", "Your goals on this habit";
  - `CatalogHabitDetailTests.cs:165`: `Assert.Empty(cut.FindAll(".ht-card"))` for a habit without suggestions;
  - `CatalogHabitDetailTests.cs:178`: card titles exactly "Your goals on this habit";
  - `tests/HT.UiTests/Components/Pages/HomeVisitorTests.cs:55`: `Assert.Single` on `.ht-section__head h2`;
  - `HomeVisitorTests.cs:134`: section heads exactly "How it works", "Popular in the catalog".
- **Reasoning**: All five assertions must change once the community card and the Home section are always rendered. None of them asserts that a "Community" text is absent, so read literally they are not "Community absences". The Conventions' rule then makes each of them a regression to fix. The list also leaves out T046's change on purpose to `Host/ProfilePageTests.cs`, which T046 itself announces.

### MINOR-2: T079 updates three of the four slice counts in `CoverageTests` and misses the one at line 98
- **Where**: tasks.md T079 (line 429: "each count near lines 117, 135 and 153 either gains the new port's five entries or leaves them out with an added 'excluding' filter").
- **Against**: `tests/HT.UiTests/SmokeChecks/CoverageTests.cs:98-99`. Slice 5's test asserts `Assert.Equal(10, …Count(e => e.Port != typeof(IDemoReportStore) && e.Port != typeof(IDemoPauseStore) && e.Port != typeof(IDemoGoalChangeStore)))`.
- **Reasoning**: That filter does not exclude `IDemoCommunityStore`. With its five entries the count becomes 15, and `Slice_5_adds_the_demo_history_port_with_check_6` fails, but T079 does not name this assertion.

### MINOR-3: The reflection check of T067 (and the type rule of T035) leaves out the results' `Outcome` enums
- **Where**: tasks.md T067 (line 398: "a reflection check pins every member type of the view and result types to `string`, `string?`, `int`, `int?`, `bool`, `ConsistencyBand`, `ConsistencyBand?`, `HabitId` and lists or views of these"). T035 (line 267: "Every member type is …", the same list, in the task that creates the results).
- **Against**: data-model.md "Results" (lines 164-176). Every result has an outcome: `ParticipationReadOutcome`, `ParticipationSaveOutcome`, `CatalogHabitPerformanceOutcome` or `CommunityViewOutcome`. `HomePreviewResult`, which T035 follows, exposes `Outcome` as a public property (`src/HT.Application/Habits/CatalogResults.cs:75`).
- **Reasoning**: A check written as T067 states it fails against the planned result types, because each result's `Outcome` property has a type outside the list. Someone has to weaken the check or narrow it to views, and the task does not say which.

### MINOR-4: T040 asks the fake to change participation between two reads, but T026's fake only has a write hook
- **Where**: tasks.md T040 (line 290: "participation turned off between the two reads (`BeforeNextWrite` or a fake switch)"). T026 (line 249: "a hook that runs once inside the next write (for example `Action? BeforeNextWrite`) to simulate a race").
- **Against**: contracts/application-api.md `GetParticipationAsync` (lines 51-64): two reads (`ReadParticipationAsync`, then `ReadParticipantAsync`) and no write.
- **Reasoning**: `GetParticipationAsync` never writes, so `BeforeNextWrite` never runs in that test. T026 defines no read hook or "switch", so T040's case has no seam in the fake that T026 specifies. Meanwhile no test of T039 to T041 uses the write hook that T026 does define.

### MINOR-5: T065 asks a host test to prove that "+ N more" works on the circuit, which the test infrastructure cannot do
- **Where**: tasks.md T065 (line 381: "the BandList island renders its rows from the prerender and its '+ N more' works on the circuit").
- **Against**: ADR 0006 (lines 27-28 and 57). Selective UI tests are bUnit plus `WebApplicationFactory` host tests, "no browser automation in slice 1", and "A later slice that needs it decides with a new ADR". No host test under `tests/HT.UiTests/Host/` connects to a Blazor circuit. `ShellTests.cs` only checks script tags. CLAUDE.md: UI-test libraries are a deliberate unknown (ARCHITECTURE §9).
- **Reasoning**: An `HttpClient` host test cannot click a button in an Interactive Server island. Doing so would need browser automation, which no ADR or plan item introduces. The click is already covered by T051's bUnit test, so the circuit part of T065 is either infeasible or a silent tooling choice.

### MINOR-6: T076's "racing insert" names no mechanism, and the planned lock prevents the race it describes
- **Where**: tasks.md T076 (line 426: "the same when the name is inserted between the key check and the insert (a racing insert, so the unique index decides), which proves `CreateUserAsync`'s index tell-apart"). T073 (line 420: "the key check under `UPDLOCK, HOLDLOCK`").
- **Against**: tasks.md Conventions (line 152: no `InternalsVisibleTo`; line 259 in T032: no change to `AddHtPersistence`). `DemoAccountWriter` is internal (`src/HT.Persistence/Habits/DemoAccountWriter.cs:31`). No existing demo loading test simulates a race (`tests/HT.IntegrationTests/Operator/`). The existing rollback test only induces a fault through its data (`DemoGoalChangeLoadingTests.cs:240-300`).
- **Reasoning**: `UPDLOCK, HOLDLOCK` on the key holds a range lock until the commit, so an insert from another session waits rather than landing between the check and the insert. Reaching the index path therefore needs a seam inside the internal writer, such as an interceptor, a trigger or a hook. T076 names none, and the Conventions rule out the usual ones. The plan (Work order step 4) and R-10 also require this test, so it cannot simply be dropped.

### MINOR-7: T059's synthetic load goes through the use cases at a scale the tasks do not acknowledge
- **Where**: tasks.md T059 (line 372: "100 synthetic participants of 3 catalog-habit goals each over 37 days of records"). Conventions (lines 135-138: goals with past results are created at an earlier time and recorded by moving the clock; "Only unit tests that seed `FakeCommunityStore` … and demo community loading, write past facts directly").
- **Against**: `tests/HT.IntegrationTests/Reports/ReportTimingTests.cs` (lines 81-90): the existing timing test writes 366 records through `RecordingService`. `IDemoCommunityStore` only arrives in US6 (T071 to T074), after T059.
- **Reasoning**: Under these rules T059 needs about 11,100 `RecordingService` calls, 300 goal creations, and 100 registrations and opt-ins. That is roughly 30 times the writes of the existing timing test, in a database test that runs on every commit (pre-commit) and in CI. The tasks name no seeding approach and do not acknowledge the cost.

### MINOR-8: Pointers to existing code that do not match the code
- **Where and against**:
  - T029 (line 256): "add `HT.Persistence.Community.CommunityStore` to the internal-store rule of `PersistenceDependencyTests.cs`". No such general rule exists. The two candidates are `TheRecordStoreItsMappingAndItsRowsAreInternal`, which filters on `HT.Persistence.Records` (`PersistenceDependencyTests.cs:25-40`), and the theory named for the demo writer and demo stores (lines 50-61). Neither fits a store in `HT.Persistence.Community`.
  - T037 (line 284): "Follow `ProfileService`'s access order (`FindActingAccountAsync`)". `FindActingAccountAsync` goes from the account id straight to `FindByIdAsync`, with no role check (`ProfileService.cs:179-180`). The order T037 itself states (id, then role, then `FindByIdAsync`) is `GoalService`'s, as critic-plan pass 2 recorded.
  - T015 (line 230): "Read how the History path (`GoalEvaluation` …) calls `Evaluator` and `GoalExemptions`". Those calls are in `src/HT.Application/Records/EntryViews.cs:38-41` (with the target's `ScheduleKindOf` as the kind), which `GoalEvaluation` delegates to.
  - T011 (line 223): "Link it from `docs/adr/` as the other ADRs are". `docs/adr/` holds only the numbered ADR files, with no index to link from.
- **Reasoning**: None of these breaks a requirement, but each sends the implementer looking for something that is not where the task says. The T029 one leaves the internal-store rule for `CommunityStore` undefined.

### MINOR-9: The new Domain namespace skips the stricter per-namespace rule that slices 5 to 7 added, and the tasks do not say so
- **Where**: tasks.md T024 (line 242: "`DomainDependencyTests` and `ClockReadTests` need no change; run them").
- **Against**: `tests/HT.ArchitectureTests/DomainDependencyTests.cs:30-37`. `RecordsAndEvaluation` lists each new Domain namespace of slices 5, 6 and 7 (Records, Evaluation, Reports, Exemptions). Each must depend only on `HT.Domain` and `System`. `ClockReadTests.cs:66-84` additionally forbids `HT.Domain.Time`, `TimeProvider`, `TimeZoneInfo` and `CultureInfo` for that list. Constitution II: an architecture test SHOULD enforce the no-clock and no-culture rule.
- **Reasoning**: `HT.Domain.Community` gets its time only as a parameter and compares names with `ToUpperInvariant` and ordinal comparison (Conventions, lines 83-88), which is exactly what the stricter rule pins. Leaving it off the list is a choice, perhaps a sound one, but it departs from three slices of precedent without saying why. Only the assembly-wide rules then guard the slice's most rule-heavy namespace.

### MINOR-10: Two text and markup details left open between tasks
- **Where and against**:
  - T033 (line 265) and T062 (line 378): `ParticipantsInAlphabeticalOrder(int)` "{n} participants · names in alphabetical order" has no singular form. `Participants(int)` does ("1 participant"), and CONTEXT and brand-book call for plain English. With one participant in a band, the card reads "1 participants · …". HP-002 gives only the "{n}" form.
  - T051 (line 325) and T078 (line 428): `ReadBands` must return "the names hidden behind '+ N more'", from the HTML the smoke check reads over HTTP. T051 only says the button "shows the rest", not that the rest is in the prerendered markup (for example hidden, which `aria-controls` also implies). If BandList renders the rest only after the click, `ReadBands` cannot meet its own description.
- **Reasoning**: Each is a point where the implementer would have to guess, and each guess is checked by a test (CommunityTextsTests, PageReaderTests) that the tasks describe from the other side.

## Summary

1 MAJOR, 10 MINOR. Coverage of the spec is thorough:
- every FR, HP and SC maps to at least one task;
- the user stories' acceptance scenarios and the edge cases are exercised by unit, integration or host tasks, or left to the locked AC;
- the counts and instants I checked by hand hold: the windows, the `RecordsFrom` of 23 October, the time-zone current dates, the demo figures 56/52/44/60/34/20/8, the 22-to-27 coverage entries, and the 7 existing startup steps.

The commit groupings respect `ValidateOnBuild`. The architecture-rule edits match the existing rule shapes, and every referenced test file exists. The one blocking issue is T028: its instruction to reuse `GoalMapping` without selecting habit columns conflicts with the mapping's code and with the Conventions' closed list of additions, so the core store task cannot be done as written without stopping to ask. The minor notes are:
- tests that change on purpose but are not named;
- one missed coverage count;
- a reflection rule that its own result types would fail;
- three test seams or mechanisms that are missing or infeasible (the T040 read hook, T065's circuit, T076's race);
- a heavy seeding path left unacknowledged;
- stale code pointers;
- a skipped namespace rule;
- two small text and markup gaps.
