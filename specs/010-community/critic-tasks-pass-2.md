# Critic pass 2: tasks for 010-community

**Verdict**: APPROVE
**Date**: 2026-11-28
**Reviewed**: specs/010-community/tasks.md (against spec.md, plan.md, research.md, data-model.md, contracts/application-api.md, contracts/host.md, acceptance.md, the constitution, CLAUDE.md, ADR 0006/0010/0029, critic-tasks-pass-1.md, and the code and tests under src/, tools/ and tests/)

## Previous notes: resolution status
| Previous note | Status (Resolved / Partly / Unresolved) | Evidence |
|---|---|---|
| MAJOR-1 (T028 vs `GoalMapping` and the closed list of additions) | Resolved | T028 (lines 263-264) now projects a `GoalReadRow` without habit, own-name and ending-note columns and adds an internal `GoalMapping.ToGoal` that `ToStoredGoal` reuses. The Conventions (lines 114-117) list it. This is feasible: `GoalRow`'s properties are all settable (`GoalRows.cs:14-36`), so a projection can leave `Name` null. `HabitOf` and `AttemptsOf` need no habit column (`GoalMapping.cs:127-172`). Only `CatalogView` needs them, and `ToGoal` skips it. |
| MINOR-1 (tests that change on purpose missing from the list) | Resolved | The Conventions (lines 123-129) now name `CatalogHabitDetailTests` near 120/165/178, `HomeVisitorTests` near 55/134, `ProfilePageTests` (T046) and the startup and coverage tests. `HomeVisitorTests.cs:72-85` (Community, participants, `.ht-bands` absent) is covered by "Community absences of T064". |
| MINOR-2 (`CoverageTests` line 98) | Resolved | T079 names slice 5's 10 near line 98, 14 near line 117, 18 near line 135 and 22 near line 153. These match `CoverageTests.cs:98, 117, 135, 153`, and 22 + 5 = 27. |
| MINOR-3 (outcome enums in the reflection check) | Resolved | T035 (line 278) lets a result add only its outcome enum and `Message`. T067 (line 409) pins view types to the list and result types to the list plus the four named enums, which match data-model.md "Results". |
| MINOR-4 (no read hook in the fake) | Resolved | T026 defines `BeforeNextParticipantRead` at the start of `ReadParticipantAsync`, and T040 uses it. T026 also lets a test remove a seeded account, which T039's `NoAccount` case needs. |
| MINOR-5 (circuit click in a host test) | Resolved | T065 now checks the prerendered markup and leaves the click to T051's bUnit test. Existing islands are prerendered (`GoalsList.razor:14`, `GoalDetailBody.razor:18`), so the prerender holds the rows. |
| MINOR-6 (T076's racing insert) | Partly | T076 now says why it does not stage the race. The reasoning holds: the key check's `UPDLOCK, HOLDLOCK` range lock blocks a concurrent insert or key update until the commit, and a trigger would clash with EF's `OUTPUT` clause. But its replacement claims are not accurate, and the narrowing is not recorded back into plan.md or research.md (MINOR-1, MINOR-2). |
| MINOR-7 (T059 seeding cost) | Partly | T059 now names a seeding approach through `IDemoHistoryStore`, which the past-facts rule allows (line 145). But that writer still saves each record separately (MINOR-3). |
| MINOR-8 (stale code pointers) | Resolved | T029 shapes `TheCommunityStoreIsInternal` like `TheRecordStoreItsMappingAndItsRowsAreInternal` (`PersistenceDependencyTests.cs:24-40`). T037 cites `GoalService`'s order, which matches `GoalService.cs:360-374`. T015 cites `EntryViews.Of`. T011 says `docs/adr/` has no index. |
| MINOR-9 (stricter Domain namespace rule) | Resolved | T024 adds `HT.Domain.Community` to `DomainDependencyTests.RecordsAndEvaluation` (`DomainDependencyTests.cs:36-37`), so `ClockReadTests.RecordsAndEvaluationReadNoClockTimeZoneOrCulture` (`ClockReadTests.cs:67`) covers it too. Nothing else uses that list. The plan's text was not updated (MINOR-2). |
| MINOR-10 (singular participants text, hidden names) | Resolved | T033 builds `ParticipantsInAlphabeticalOrder` from `Participants(int)` and records the singular form in contracts/host.md. T051 keeps the remaining names in the prerendered markup, in the `hidden` element that `aria-controls` names, and T065 and T078 rely on that. |

No note of pass 1 has regressed.

## Notes

### MINOR-1: T076 says the email-index path is still tested, but no test reaches the branch of `CreateUserAsync` that T073 changes
- **Where**: tasks.md T076 (line 437): "the earlier demo tasks' 'already exists' still comes from the email index" and "The index tell-apart that path relies on is the one `HabitMapping` overload, which T031's concurrent saves reach through `CommunityStore`". T073 (line 431): change the shared `CreateUserAsync` to tell the key index from the email index "by the violated index's name".
- **Against**: Each earlier demo service checks the email first and returns "already exists" before it calls its store: `DemoHistoryService.cs:65-67`, `DemoReportService`, `DemoPauseService.cs:67-69`, `DemoGoalChangeService.cs:67-69`, `DemoDataService.cs:81-83`. Inside the store, `UserManager.CreateAsync` rejects a stored duplicate through `DuplicateUserName` (`DemoAccountWriter.cs:189-192`). The `catch (DbUpdateException) when (HabitMapping.IsUniqueIndexViolation(...))` branch (`DemoAccountWriter.cs:179-182`) runs only when two writers race on the same email. No integration test reaches `EmailTaken` from a demo store: a grep of `tests/HT.IntegrationTests` finds it only in `AccountStoreTests` and `RegistrationTests`.
- **Continues**: MINOR-6
- **Reasoning**:
  - A second run of the earlier demo tasks never reaches the email index, so T076's sentence describes a path the test does not exercise.
  - T031 reaches the new overload only from `ExecuteUpdate`'s `SqlException`, and only for the display-name index.
  - What T073 changes is untested, both through the public ports and in T075's fakes:
    - the unwrapping of `DbUpdateException.InnerException` in `CreateUserAsync`;
    - the overload returning false for a different index, which the email branch needs;
    - which outcome each index maps to.
  - An implementation that maps every unique-index violation to `DisplayNameTaken` (or swaps the two) would pass every task's test, and that change sits in the method all five demo tasks share.
  - Unlike the display-name race, the email race can be staged through public ports: two concurrent calls with the same email to `IDemoHistoryStore` from two scopes, the `Task.WhenAll` pattern T031 already uses. The Conventions do not rule this out. So the gap is not forced by the reason T076 gives.

### MINOR-2: Two departures from plan.md and research.md stay recorded only in tasks.md
- **Where**: tasks.md T076 (line 437, "The plan (Work order 4, R-10) also asks for a name taken 'at insert'. This test does not stage that race …"). T024 (line 250, `HT.Domain.Community` added to the stricter per-namespace rules). The Conventions (lines 67-69): "The design artifacts stay the contract (constitution, Governance: 'never by silent divergence'). A task that … settles a text or layout the design artifacts leave open, records it in the same task, in the document it names."
- **Against**:
  - plan.md Work order step 4 (line 277): "demo community loading with a name taken at insert".
  - research.md R-10 (lines 521-523): "a taken 'demo ada', both found by the key check and raised by the unique index at insert".
  - plan.md Constitution Check V (line 138): "The first Domain types of `HT.Domain.Community` are covered by the existing Domain rules, which apply to the whole assembly."
- **Continues**: MINOR-6, MINOR-9
- **Reasoning**: Both changes are sound on their merits:
  - the at-insert race cannot be reached, for the reason T076 gives;
  - the stricter rule follows three slices of precedent.

  But neither task tells the implementer to correct the plan or the research. After implementation, R-10 will still state as tested a case that T076 says no test can reach. Plan Constitution Check V will still say that only the assembly-wide rules cover the namespace. The design artifacts will then say something different from the code and tests, which is what the Conventions' contract rule exists to prevent.

### MINOR-3: T059's seeding path still saves each record in its own round trip
- **Where**: tasks.md T059 (line 383): "Seed them without the use cases' write path, which would cost about 11,000 `RecordingService` calls: … create each account with its goals and 'Yes' records in one transaction through `IDemoHistoryStore.CreateDemoHistoryAccountAsync` … (100 transactions)".
- **Against**:
  - `DemoAccountWriter.cs:288-294`: `WriteRecordsAndNotesAsync` calls `SaveAsync` once per record. The class comment (lines 24-25) says "its records in list order (one save each, so the stored order is the list's)".
  - Each goal also runs its own `UPDLOCK, HOLDLOCK` habit lookup (`DemoAccountWriter.cs:200-214`).
  - The timing test on the same pattern writes 366 records (`ReportTimingTests.cs:46, 87`).
- **Continues**: MINOR-7
- **Reasoning**: The new path skips the use cases' checks and locks, but not the per-row cost. It still makes about 11,100 single-row `SaveChanges` round trips, plus 300 habit lookups and 100 Identity user creations. That is about 30 times the inserts of the existing timing test, in an integration test that runs before every commit and in CI. The task frames the seeding as avoiding the cost of about 11,000 writes, but those writes still happen. It does not acknowledge the remaining cost or bound the test's setup time.

## Summary

0 MAJOR, 3 MINOR. The pass-1 blocker is resolved:
- T028 now builds community goals through a new internal `GoalMapping.ToGoal`;
- the code supports it (settable `GoalRow` properties; `HabitOf` and `AttemptsOf` need no habit columns);
- the Conventions' closed list names the addition.

Every other pass-1 note is resolved or partly resolved. I checked these against the code:
- the four `CoverageTests` counts;
- the fake's read hook and account removal;
- the prerendered islands T065 relies on;
- the outcome enums in T035 and T067;
- the `RecordsAndEvaluation` list and its two consumers;
- the `GoalService` access order.

What remains is minor:
- T076 claims a test path that the earlier demo services' email pre-check makes unreachable, and leaves the changed email branch of the shared `CreateUserAsync` untested although a public-port race could reach it;
- two sound departures from plan.md and research.md are not recorded back;
- T059's seeding still does about 11,100 single-row saves.

None of these blocks `/speckit-implement`.
