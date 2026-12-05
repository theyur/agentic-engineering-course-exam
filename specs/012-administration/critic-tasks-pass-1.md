# Critic pass 1: tasks for 012-administration

**Verdict**: REVISE
**Date**: 2026-12-05
**Reviewed**: specs/012-administration/tasks.md (against spec.md, plan.md, research.md, data-model.md, quickstart.md, contracts/application-api.md, contracts/host.md, acceptance.md, the constitution, CLAUDE.md, ADR 0033 and 0034, specs/011-suggest-for-catalog/tasks.md and contracts/host.md, and the current code and tests)

## Notes

### MAJOR-1: Smoke check 12 cannot read the Resolved demo item from `/admin/feedback`
- **Where**: tasks.md T076 ("read `/admin/feedback` with the filter All and find the four demo items (three "Open", one "Resolved")"). The same task also updates `SmokeCheckHostTests` and adds the `feedback` coverage entry. T067 defines the page's routes as `/admin/feedback` and `?feedback={id}` only, with a `SegmentedControl` "calling `ListAsync`" and Open selected first.
- **Against**: HP-008 and SC-007 (the deployment's success check needs this step's result); tasks.md "Conventions", "Clicks are bUnit's, not the host's" (an `HttpClient` "cannot press a button on the Blazor circuit"); contracts/host.md "Routes" and "Feedback tab" (no filter query parameter); the smoke-check coverage rule in `specs/003-demo-hosting/contracts/smoke-check.md` §"Coverage rule", where every entry names the check part that verifies it.
- **Reasoning**: The smoke check is an `HttpClient` tool. It reads prerendered HTML, which is how `SmokeCheckRunner` reads its other pages. Earlier slices exposed every non-default tab it had to read as a query route: `PausedTabPath = "/goals?tab=paused"`, `EndedTabPath`, `"/profile?tab=history"` and `"/profile?tab=community"` in `tools/HT.SmokeCheck/SmokeCheckRunner.cs`. Slice 10's check 11 could read the Decided history only because `/admin/suggestions` prerenders it. For `/admin/feedback`, the Open/Resolved/All filter exists only on the interactive circuit, and the prerendered page shows the default Open list. So "Thanks, a calm and clear app." (the Resolved item) is never in the HTML the tool gets. The tool also cannot reach the item through `?feedback={id}`, because it does not know the identifier. As written, check 12 can never pass. That breaks T076's `SmokeCheckHostTests` and the coverage entry for `feedback` (the Resolved state and its note), and with them HP-008's deployment check. Neither tasks.md nor contracts/host.md gives check 12's CLI line, its failure reasons, or which part verifies the `profile` parameter (zone `Europe/Kyiv`, creation at T − 10 days). Slice 10's contracts/host.md "Smoke check 11" gave all three. T076 still asks for "exact lines" in `SmokeCheckHostTests` and a coverage table in smoke-check.md.

### MAJOR-2: The bUnit page services cannot give an administrator a stored administrator role, and the new services check the stored role
- **Where**: tasks.md "Refusal order" ("`ActingAccountCheck` gives the first two and the stored account, whose role the new services use (plan "Spec discrepancies" 4)"); T015 (the only planned `FakeAccountStore` change: deactivate, reactivate, a hook); T043 and T069 (bUnit admin page tests through `AccountAdministrationService` and `FeedbackReviewService`); T068 (`Admin.razor` and `AdminSuggestions.razor` call `CountOpenAsync`); and the list of tests that change on purpose, which names only the Tabs assertions of `AdminPageTests` and `AdminSuggestionsPageTests`.
- **Against**: `tests/HT.UiTests/Components/Pages/PageServices.cs`, which registers `new FakeAccountStore { KnowsEverySignedInUser = true }`, and `PageServices.SignIn`, which creates a fresh `Guid` for the claim; `tests/HT.UnitTests/Fakes/FakeAccountStore.FindById`, where an unknown identifier "gives a new registered user" (`Role.RegisteredUser`). `FakeAccountStore.Add` always generates its own `AccountId`. Also tasks.md: "A test that fails after a change is a regression to fix, unless this file names it".
- **Reasoning**: Every existing admin bUnit test signs in with `SignIn("Administrator", …)` under a fresh identifier (`AdminPageTests.cs:31`, `AdminSuggestionsPageTests.cs:55`). That works today because the existing admin services check the claim role (`CatalogAdministrationService.cs:238 actingUser.Role == Role.Administrator`, and `SuggestionReviewService`'s `Refusal(actingUser)` before its account read). The new services check the role of the stored account instead. In bUnit, that account is the synthesized registered user. `ListAsync`, `GetAsync`, `CountOpenAsync` and every other member of `AccountAdministrationService` and `FeedbackReviewService` therefore return `NotAdministrator`, and the page turns that into Not found. The consequences:
  - T043's and T069's page tests cannot reach the lists, the dialogs or SC-006's action counts.
  - After T068, the existing `AdminPageTests` and `AdminSuggestionsPageTests` get `NotAdministrator` from `CountOpenAsync`, so the "Feedback {count}" assertion T069 adds cannot pass.

  No task arranges a stored administrator under the signed-in identifier, through either the fake or the test setup. The tasks' own rule tells the implementer to treat these failures as regressions, which pushes toward changing the page or the service rather than the harness. That would silently undo plan discrepancy 4.

### MINOR-1: The guard test's rule does not fit the existing test classes, and the new pages get no `Deactivated` test
- **Where**: tasks.md T046 (the guard "fails for a file without a test whose name contains `Deactivated` in the test class named after it"; "one test per page and per dialog family in its existing test file"); T042, T043 and T069, whose test lists have no `Deactivated` case, although T042, T043 and T067 implement that handling.
- **Against**: research R-17 (a test per page or dialog family; a guard over every `.razor` file that injects an Application service); the actual test classes in `tests/HT.UiTests/Components/`.
- **Reasoning**: The names do not match the components:
  - `Admin.razor` is tested by `AdminPageTests`, `Home.razor` by `HomeSignedInTests` and `HomeVisitorTests`, and `Profile.razor` by `ProfilePageCommunityTests` and `ProfilePageGoalHistoryTests`.
  - `NameForm`, `TimeZoneForm`, `HabitChooser`, `AttemptDetailBody` and `GoalDetailBody` all inject a use-case scope (grep of `@inject`), but none has a test class, so "its existing test file" does not exist.
  - "Per dialog family" (for example `ExcuseDialog` and `PauseDialog`) conflicts with "the test class named after it" for each file.

  `AdminAccounts`, `DeactivateDialog` and `AdminFeedback` inject services, but their tasked tests have no `Deactivated` case. So the guard fails at the US3 checkpoint (and again at US2) unless the implementer adds untasked tests.

### MINOR-2: "The compiler finds them (CS8524)" is wrong for this codebase
- **Where**: tasks.md, the paragraph before T029 ("Update every switch over these outcomes in `HT.Ui` in the same task (the compiler finds them: an exhaustive switch expression without a discard arm fails with CS8524)").
- **Against**: research R-16 ("an exhaustive switch expression without a discard arm already fails today"); `Directory.Build.props` (`TreatWarningsAsErrors`, no `NoWarn`); the switches in `HT.Ui`, for example `PauseDialog.razor:196`, `EndGoalDialog.razor:170` and the `switch (result.Outcome)` statements in `EditGoalSettings.razor` and `NewAttempt.razor`.
- **Reasoning**: CS8524 is already an error under warnings-as-errors. So every existing switch expression has a discard arm, and switch statements never warn. Appending `Deactivated` therefore produces no compiler error, and nothing finds the switches. The real safety net is T045 together with T046's guard, which makes the stated mechanism misleading.

### MINOR-3: The `ClockReadTests` instruction does not match the test's structure
- **Where**: tasks.md T053 ("add `"HT.Application.Feedback"` and `"HT.Application.Administration"` to `ClockReadTests.cs`"). T013 adds `"HT.Domain.Feedback"` to "the per-namespace rules of … `ClockReadTests.cs`".
- **Against**: `tests/HT.ArchitectureTests/ClockReadTests.cs`. `DomainAndApplicationMustNotReadTheClockOrTheCurrentCulture` covers the whole Domain and Application assemblies. The only per-namespace rule, `RecordsAndEvaluationReadNoClockTimeZoneOrCulture`, iterates `DomainDependencyTests.RecordsAndEvaluation` and forbids `System.TimeProvider` and `HT.Domain.Time`.
- **Reasoning**: `ClockReadTests` has no list of Application namespaces. If T053 is applied to the only per-namespace list there is, the build fails, because `FeedbackService` and `AccountAdministrationService` take a `TimeProvider` and use `NamedTimeZone`. Otherwise the step does nothing. The task also adds `HT.Application.Administration` in US1, although US3 creates that namespace.

### MINOR-4: `HtUser`'s new public properties are outside the "Locked AC code" list, which T081 enforces
- **Where**: tasks.md T014 (adds `DeactivatedAt` and `DeactivationReason` to `src/HT.Persistence/Identity/HtUser.cs`); "Conventions", "Locked AC code" ("no existing … of `HT.Persistence` changes … Only these are added to existing types: …"); T081 ("every added line is one of 'Locked AC code''s allowed additions or a new type in a new namespace").
- **Against**: `HtUser` is `public sealed class HtUser : IdentityUser<Guid>`, so it appears in the `roslynator list-symbols … --projects HT.Persistence --visibility public` output that T002 saves and T081 diffs.
- **Reasoning**: The two new public properties are compile-safe, but they are not in the allowed list. As written, T081 flags them as a failure, and the convention says to "stop and ask the owner" about a change that T014 itself orders.

### MINOR-5: T079 compares a run over three projects with a solution-wide baseline
- **Where**: tasks.md T079 (`roslynator analyze HabitTracker.slnx --projects HT.Domain HT.Application HT.Persistence`; "compare with the `CLAUDE.md` baseline (996 / 82 and 277)").
- **Against**: CLAUDE.md "Baseline 2026-12-04". The 996 and 82 come from the solution run, and most of the 914 compiler diagnostics are Razor phantoms in `HT.UiTests`. Slice 10's T079 ran `roslynator analyze HabitTracker.slnx` unscoped.
- **Reasoning**: A three-project count cannot be compared with 996 and 82, and updating the CLAUDE.md baseline from it would break the series of baselines. The scoped run also skips the test projects, where earlier slices fixed new hints such as `CA1861` and `CA1822`.

### MINOR-6: The T047 check trips its own stop condition
- **Where**: tasks.md T047 ("Check with `grep -n "TakesPartInCommunity" src/HT.Persistence/Community/CommunityStore.cs` that there is exactly one participants read; if there are more, stop and ask the owner").
- **Against**: That grep returns six lines today: the doc comment (18), the owner's participation read (40, 43), the two writes (71, 80) and `Participants(...)` (204).
- **Reasoning**: Read literally, the check reports "more than one" and halts the task. The one participants read is `Participants(Guid? owner)`, and the grep cannot tell it apart from the other hits.

### MINOR-7: The new admin pages do not read the Catalog and Suggestions tab counts
- **Where**: tasks.md T043 and T067 (the new pages show "the Tabs with … current"); T068 (only the Open count is added to each page).
- **Against**: HP-002 and contracts/host.md "Admin Tabs" ("Each admin page reads the counts it shows and passes them"); `src/HT.Ui/Components/Suggestions/AdminTabs.razor`, where `CatalogCount` and `SuggestionCount` are `[EditorRequired]`; `design/pages/PageAdmin.md` "Slice 10 state" (each tab carries its count).
- **Reasoning**: `/admin/feedback` and `/admin/accounts` have to pass a catalog count and a waiting-suggestion count to `AdminTabs`. No task has them read those counts (the catalog list and `ListQueueAsync`), so the new tabs would show wrong counts (such as 0) or get them some untasked way.

### MINOR-8: `FeedbackDialog`'s `Deactivated` handling departs from contracts/host.md without recording it
- **Where**: tasks.md T057 ("`NotSignedIn` as a Notice; `Deactivated` → `DeactivatedSession.EndAsync`").
- **Against**: contracts/host.md "Send feedback" ("`Deactivated` and `NotSignedIn` as a Notice in the dialog"); tasks.md "Conventions" (a task that settles what the design artifacts leave open records it in the document it names; constitution Governance: "never by silent divergence").
- **Reasoning**: contracts/host.md contradicts itself here: its "Sessions" section prescribes `DeactivatedSession.EndAsync`. T057 picks one reading but does not tell the implementer to correct the "Send feedback" bullet, so the contract stays inconsistent with the code.

### MINOR-9: Unit-level coverage of FR-010's search and filter rules is incomplete
- **Where**: tasks.md T063 (the search tests cover "PHONE-K1" in a message and a sender email, nothing in Resolved, and a spaces-only search); T023 (account search); T074 (demo account list).
- **Against**: FR-010 (the search also matches the topic text, and the search text is trimmed; Open is the default filter); acceptance.md AC-020, AC-022 and AC-062 (the demo accounts' registration month); the spec Edge Case and AC-069 (a deactivated sender's waiting suggestion can still be decided).
- **Reasoning**: No unit or integration task tests:
  - the topic-text match, the trimming of a search text, or Open as the default filter (all of which T062 implements);
  - the demo accounts' month in T074;
  - that `SuggestionReviewService`, which T037 changes, still decides a deactivated sender's suggestion.

  Only the AC run, which comes after `/speckit-implement`, would catch a regression in these. Stryker (T080) may not.

### MINOR-10: Dependencies and commit groups contradict each other
- **Where**:
  - T016 says "after T014" and is "[P] beside T015", yet it adds an `AccountStoreTests` case that needs T015's reads.
  - T022 returns `Deactivated` from `ChangePasswordAsync`, and T024 tests it, but T029 is where `PasswordChangeOutcome.Deactivated` is added (`PasswordChangeResult.cs` has no such member today).
  - T041 passes the Tabs on "the new `/admin/accounts`", which T043 creates later.
  - The "Commits" group "(US3, T017 to T021)" includes T017, which the Phase 2 checkpoint already commits.
  - "Commit only at a checkpoint" conflicts with "one commit per task" for T029 to T037.
  - "US1: none beyond Phase 2 and T040" ignores T053's edits to `DeactivatedActingUserTests` (T038, US3) and its use of the `HT.Application.Administration` namespace (US3).
- **Against**: tasks.md's "Dependencies & execution order" and "Commits" sections; "Format" ([P] means independent once the named dependencies are done).
- **Reasoning**: Each of these is small, but together they make the stated order, parallelism and commit grouping unreliable for `/speckit-implement`.

## Summary

2 MAJOR and 10 MINOR notes. The task list is thorough on the use cases, the refusal order, privacy and the locked-AC constraints, and its counts check out against the code: 58 use cases with an acting user in 15 services, 31 → 36 coverage entries, and the ninth startup task. Two problems stop it short of ready:
- **Smoke check 12 cannot work as specified.** It reads a non-default filter of an interactive page through an `HttpClient`. HP-008's deployment check and `SmokeCheckHostTests` would fail, and the check's lines and coverage wording are unspecified.
- **The bUnit harness cannot satisfy the stored-role check.** The planned check of the stored administrator role does not fit the bUnit page services, which synthesize every signed-in user as a registered user. The new admin page tests and the Open-count change to the existing admin pages would fail with no task to fix the harness.

The MINOR notes are inaccurate mechanisms (CS8524, the `ClockReadTests` lists, the T047 grep), gaps in the guard test and in coverage, a contract divergence, and inconsistencies in ordering and commits.
