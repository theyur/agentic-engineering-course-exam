# Critic pass 2: tasks for 012-administration

**Verdict**: REVISE
**Date**: 2026-12-05
**Reviewed**: specs/012-administration/tasks.md (against spec.md, plan.md, research.md, data-model.md, contracts/application-api.md, contracts/host.md, the constitution, CLAUDE.md, ADR 0008, specs/003-demo-hosting/contracts/smoke-check.md, specs/011-suggest-for-catalog/contracts/host.md, and the current code and tests)

## Previous notes: resolution status
| Previous note | Status (Resolved / Partly / Unresolved) | Evidence |
|---|---|---|
| MAJOR-1 Smoke check 12 cannot read the Resolved item | Resolved | T067 adds `?filter=open\|resolved\|all` and a row anchor `?filter={current}&feedback={id}`. T076 reads `/admin/feedback?filter=all`, follows the Resolved row's anchor to the note, and gives the check's line, its three parts, five failure reasons and five coverage entries (31 → 36 matches the 31 `new(typeof…)` entries in `SmokeCheckCoverage.cs`), in the style of slice 10's "Smoke check 11". A failed sign-in renders the static SSR `SignInForm` (`SignInForm.razor`), so part 1's Notice can be read. |
| MAJOR-2 bUnit cannot give a stored administrator role | Resolved | T015 adds `FakeAccountStore.AddAt(AccountId, Email, Role)` and `PageServices.SignInStored`. T043, T069 and the "tests that change on purpose" list move the admin page tests to it. |
| MINOR-1 Guard test naming and missing `Deactivated` tests | Resolved | T046 has an explicit map with the real class names (`AdminPageTests`, `HomeSignedInTests`, `ProfilePageCommunityTests`, all present in `tests/HT.UiTests/Components/Pages/`) and placement for the five untested components. T042, T043, T060 and T069 now each test the forced navigation. The T045 list matches the 34 files the grep returns, minus `RegisterForm` and `SignInForm`. |
| MINOR-2 CS8524 claim | Resolved | The paragraph before T029 now says no compiler error occurs and names T045 and T046 as the safety net. |
| MINOR-3 `ClockReadTests` instruction | Resolved | T013 adds `HT.Domain.Feedback` to `DomainDependencyTests.RecordsAndEvaluation` (lines 37 to 39), which `ClockReadTests.RecordsAndEvaluationReadNoClockTimeZoneOrCulture` iterates. T053 adds no Application namespaces to a per-namespace list. |
| MINOR-4 `HtUser` properties outside "Locked AC code" | Resolved | They are now listed (T014). A related gap in the same rule is MINOR-2 below. |
| MINOR-5 T079 scoped run | Resolved | T079 runs `roslynator analyze HabitTracker.slnx` over the whole solution. |
| MINOR-6 T047 grep trips its stop | Resolved | T047 names `Participants(Guid? owner)` (`CommunityStore.cs:202`). Both `ReadParticipantAsync` and `ReadParticipantsAsync` go through `ReadAsync`, which calls `Participants` (line 129). |
| MINOR-7 New pages lack the Catalog and Suggestions counts | Resolved | T043 and T067 read both counts as `Admin.razor` and `AdminSuggestions.razor` do. |
| MINOR-8 `FeedbackDialog` diverges from contracts/host.md | Resolved | T057 tells the implementer to correct the "Send feedback" bullet. |
| MINOR-9 FR-010 coverage gaps | Resolved | T063 tests the topic-text match and trimming. T069 tests the Open default. T074 tests the registration month (AC-062). T025 tests the deactivated sender's suggestion being decided (AC-069). |
| MINOR-10 Dependencies and commit groups contradict | Partly | Fixed: T022 now adds `PasswordChangeOutcome.Deactivated`, T041 points to T043 and T067, the commit groups no longer overlap, and the US1 dependency names T038 and T040. Still open: "Parallel opportunities" still says "T016 beside T015", and new contradictions exist (MINOR-1 below). |

## Notes

### MAJOR-1: The deactivated check breaks many existing tests that act through an acting user no store holds, and no task acknowledges it
- **Where**:
  - tasks.md, the refusal paragraph before T029: "call `ActingAccountCheck` … right after 'You are not signed in.' … an active user's results are unchanged";
  - T032, T033 and T037 (new constructors registered in `AddHtApplication`; `SuggestionReviewService` checks with its existing constructor);
  - "Conventions", "Refusal order": "You are not signed in." (an anonymous visitor *or no stored account*);
  - "Conventions", the list of tests that change on purpose ("A test that fails after a change is a regression to fix, unless this file names it").
- **Against**:
  - `src/HT.Application/ApplicationServiceCollectionExtensions.cs:39-40`: `services.AddScoped<CatalogAdministrationService>()` and `AddScoped<CustomHabitService>()`. MS DI picks the longest constructor it can satisfy, so the container uses the new constructor even without the explicit registration T032 and T033 add.
  - 18 integration test files declare `ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator)`, an identifier no `AspNetUsers` row has. They call `CatalogAdministrationService` resolved from the container, for example `Habits/CatalogAdministrationTests.cs:13-18`, `Operator/DemoGoalsTests.cs:29, 341, 345` and `Goals/GoalReadingTests.cs:22, 84`. The other 15 are in `Community/` (5), `Goals/GoalsOnChangedCatalogHabitTests`, `Habits/` (3), `Operator/` (5 more Demo*/SeedCatalog loading tests) and `Records/DemoHistoryLoadingTests`.
  - `tests/HT.UnitTests/Application/Suggestions/SuggestionDecisionTests.cs` uses `CatalogInputs.Administrator` and `CatalogInputs.RegisteredUser` (`CatalogInputs.cs:10, 12`, never added to `_accounts`). The tests call `ApproveAsync`, `SaveAsDraftAsync` and `RejectAsync`, which today never read the acting account (`SuggestionReviewService.cs:119-177`: only `ListQueueAsync`, `GetWaitingAsync` and `ListHistoryAsync` call `ZoneOfActingAccountAsync`).
  - `SuggestionQueueTests.cs:279` expects `NotAdministrator` for an unstored registered user (lines 295 to 302, 317).
- **Continues**: new (same class as pass-1 MAJOR-2: a stored-account read meets test identities that no store holds).
- **Reasoning**:
  - **What changes.** After T032, `ActingAccountCheck` runs a real `AccountStore.FindByIdAsync` for these random identifiers, gets null (`Gone`), and returns `NotSignedIn`.
  - **Integration tests.** Every catalog habit these 18 files seed through `CreateAsync`, `PublishAsync` or `EditAsync` is refused, so the tests fail at their arrangement. That includes the demo-loading suites and the community suites that T048 says to follow.
  - **Unit tests.** After T037, the `SuggestionDecisionTests` actions return `NotSignedIn` instead of their asserted outcomes. The registered-user refusal tests in both suggestion test files now get `NotSignedIn` where they assert `NotAdministrator`, because "no stored account" comes before the role check.
  - **These are not regressions.** The refusal order the tasks prescribe makes them happen on purpose. But they are missing from the list of tests that change on purpose, and T029 to T037 claim "an active user's results are unchanged".
  - **Why the tasks' rule makes it worse.** It classifies these failures as regressions to fix in code. The only code-side "fix" is to check the claim role before the account read, and that contradicts FR-031's position and `DeactivatedActingUserTests` (T038).
  - **Locked AC code.** The same pattern is a risk there. plan "Risks" considers only locked AC code that builds a service with a *kept* constructor. It does not consider AC code that resolves the services from `AddHtApplication` and acts as an administrator identity no store holds, which is the pattern the integration suites use. The critic cannot check this (the AC step code is off-limits), and no task names it as a risk or as a reason to stop and ask.

### MINOR-1: Dependencies and parallelism still contradict the task bodies
- **Where**: tasks.md:
  - "Dependencies & execution order", US3 bullet: "the refusal tasks (T029 to T037) can start once T017 is done, in parallel with each other";
  - T022 ("append `Deactivated` to `PasswordChangeOutcome` … with a static `Deactivated` result here (T029 then adds the check …)");
  - T029 ("`ChangePasswordAsync`'s first check" in `AccountService.cs` and `PasswordChangeResult.cs`; the shared instruction "append `Deactivated` to each outcome enum");
  - "Parallel opportunities", Phase 2 ("T016 beside T015") against T016 "(after T014 and T015)";
  - the US5 bullet ("T070 to T075 after Phase 2 and T014") against T074, which lists accounts and feedback, resolves, sends and signs in through `AccountAdministrationService` (T020), `FeedbackService` (T052), `FeedbackReviewService` (T062) and the deactivated sign-in (T022);
  - the US2 bullet ("US1's port and store; US3's Tabs change") against T068, which edits `AdminAccounts.razor` (T043).
- **Against**: tasks.md "Format" ([P] tasks touch different files and run once their named dependencies are done); the T022 text itself.
- **Continues**: pass-1 MINOR-10.
- **Reasoning**:
  - **T029 and T022.** As written, T029 may start in parallel with T022. Both edit `AccountService.cs` and `PasswordChangeResult.cs`, and T029's generic instruction would append a second `Deactivated` to `PasswordChangeOutcome`.
  - **Understated dependencies.** The other bullets understate what T074 and T068 need, and the Parallel section still contradicts T016's own dependency.

### MINOR-2: T081's allowed additions exclude new public types in existing namespaces
- **Where**: tasks.md "Conventions", "Locked AC code": "Everything else is a new type in a new namespace or a new port". T081: "every added line is one of 'Locked AC code''s allowed additions or a new type in a new namespace".
- **Against**:
  - T010, which adds `AccountDeactivation`, `DeactivationReason` and `DeactivationReasonProblem` to the existing `HT.Domain.Accounts`;
  - T070 and T071, which add `DemoAdministration`, `DemoAdministrationAccount`, `DemoDeactivation`, `DemoFeedback`, `CreateDemoAdministrationAccountOutcome`, `DemoAdministrationLoadingResult`, `DemoAdministrationAccountResult` and `DemoAdministrationService` to the existing `HT.Application.Operator`;
  - data-model.md "Domain types" ("`HT.Domain.Accounts` (changed)") and "Demo data".
- **Continues**: new (same rule as pass-1 MINOR-4).
- **Reasoning**: These types appear as added lines in T002's `roslynator list-symbols` baseline diff. They are not on the allowed list, they are not in a new namespace, and only `IDemoAdministrationStore` counts as "a new port". Read literally, T081 reports them as failures, and the convention then says "stop and ask the owner" about types that T010 and T070 themselves order.

### MINOR-3: The planned `FakeAccountStore` hook cannot stage the password-change race that T024 tests
- **Where**: tasks.md T015 ("a hook can run once before the next `FindByIdAsync` (to stage 'deactivated in between')"). T024: "the password change returns `Deactivated` when the store returns false and the re-read account is deactivated".
- **Against**: `AccountService.ChangePasswordAsync` (`AccountService.cs:146-170`), which after T029 reads the acting account with `FindByIdAsync` first. T022 adds a second `FindByIdAsync` after the store returns false.
- **Reasoning**:
  - **The sequence.** The flow is read #1 (must be active), then the password check, then the store's `ChangePasswordAsync` (false), then read #2 (must be deactivated).
  - **Sign-in works.** Its first read is `FindByEmailAsync`, so "before the next `FindByIdAsync`" lands on the re-read.
  - **Password change does not.** A hook that runs before the next `FindByIdAsync` fires before read #1. T029's first check then returns `Deactivated` directly, and the false-then-re-read path T024 names is never reached.
  - **What is missing.** The planned fake has no point to deactivate between read #1 and read #2. For example, after the next password check, as the existing `ChangePasswordAfterNextCheck` does for passwords.

### MINOR-4: The new query routes and row anchors are not recorded in `design/`
- **Where**:
  - T067 ("each row's selection an anchor to `?filter={current}&feedback={id}`"; the filter "taken from and written to the query parameter"; record "in contracts/host.md 'Routes' and 'Feedback tab'");
  - T043 (`?filter=all|active|deactivated`, recorded in contracts/host.md "Routes");
  - T004 and T005, whose design changes mention neither.
- **Against**:
  - constitution IV ("`design/` is the source of truth for the UI … A needed visual change MUST be made in `design/` first"; "Pages MUST follow the structure … of their previews");
  - `design/pages/PageAdminSuggestions.md:15, 19`, where slice 10 recorded its `?suggestion={id}` route and `a.ht-select-row` link rows in the design page itself;
  - `design/pages/PageAdminFeedback.html`, whose table rows hold no link (only a highlighted `<tr>` and an action button).
- **Reasoning**:
  - **The decision is recorded only in the contract.** Making a table row's selection an anchor is a structural and possibly visual decision. `a.ht-select-row` styles list rows, not table rows, so a table-cell link may need a CSS rule that does not exist yet.
  - **Design and code drift.** The tasks record the decision only in contracts/host.md, after the design tasks (T003 to T009) have run. The previews of PageAdminFeedback and PageAdminAccounts therefore no longer describe what the pages render.

### MINOR-5: T069's host-test instruction is garbled and leaves the Resolved item's arrangement open
- **Where**: tasks.md T069: "In the host test, also GET `/admin/feedback?filter=all` and find a prefixed Resolved item, and follow its row anchor to its detail card with the note Write `tests/HT.UiTests/Host/AdminFeedbackHostTests.cs`: …".
- **Against**: tasks.md "Conventions", "Clicks are bUnit's, not the host's" (host tests cannot press a button).
- **Reasoning**: The sentence about "the host test" comes before the instruction that creates the file, and there is no full stop between the two. Neither part says that the Resolved item and its note must be arranged through the host's services (`ResolveAsync`, `SaveNoteAsync`), the only way a host test can produce them. The later clause mentions only "a prefixed item sent through the host's services".

## Summary
1 MAJOR, 5 MINOR. The revision resolves both pass-1 MAJOR notes and eight of the ten MINOR notes. Smoke check 12 now has readable query routes, parts, reasons and coverage. The bUnit harness can arrange a stored administrator, and the architecture-rule and tooling instructions match the code. One problem stops it short of ready: the deactivated refusal makes every use case read the acting account. Many existing integration and unit tests act as an administrator (or registered user) that no store holds, mainly the catalog seeding in 18 integration suites and the suggestion-review unit tests. These will fail on purpose under the prescribed refusal order, yet the tasks call any unnamed failure a regression. The same pattern is an unexamined risk for the locked AC code. The MINOR notes are leftover ordering contradictions, a too-narrow API-diff rule, a fake hook that cannot stage one tested race, design artifacts that miss the new query routes, and one garbled test instruction.
