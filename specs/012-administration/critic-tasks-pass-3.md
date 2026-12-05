# Critic pass 3: tasks for 012-administration

**Verdict**: APPROVE
**Date**: 2026-12-05
**Reviewed**: specs/012-administration/tasks.md (against spec.md, plan.md, research.md, data-model.md, contracts/application-api.md, contracts/host.md, acceptance.md, the constitution, CLAUDE.md, design/pages/PageAdminFeedback.html, and the current code and tests in src/ and tests/)

## Previous notes: resolution status
| Previous note | Status (Resolved / Partly / Unresolved) | Evidence |
|---|---|---|
| Pass-2 MAJOR-1: the deactivated check breaks tests that act through an unstored acting user | Resolved | The paragraph before T029 (tasks.md:317-326) now treats `Gone` as "behaves as today" in the existing use cases. Only a stored account with a `Deactivation` is refused. The "Refusal order" convention (tasks.md:96-101) points to that paragraph. This matches contracts/application-api.md "Changed" (lines 89-91), which adds only the `Deactivated` refusal, and FR-042. R-03 and R-15 leave the `Gone` result open, so nothing is contradicted. Effects: `CatalogAdministrationTests` (unstored administrator, claim-role check), `SuggestionDecisionTests` (`CatalogInputs.Administrator`) and `SuggestionQueueTests:279` (`NotAdministrator` for an unstored registered user) all keep their results. "No stored account → You are not signed in." is limited to T020, T052 and T062. Every service's tests gain an unstored-acting-user case. The rationale holds: deactivated accounts are never deleted, so FR-031 still covers every deactivated account. The count in the paragraph is wrong (MINOR-6). |
| Pass-2 MINOR-1: dependencies and parallelism contradict the task bodies | Partly | Fixed: T029 now says "(after T022, same files)" and is no longer [P]. "Parallel opportunities" says "T016 after T015". The US5 bullet puts T074 after US2 and US3. Still open: the US3 dependency bullet, the T024/T029 file overlap and the US2 bullets (MINOR-1). |
| Pass-2 MINOR-2: T081's allowed additions exclude new public types in existing namespaces | Partly | T081 (tasks.md:457) now accepts a new type in an existing namespace if data-model.md or contracts/ lists it. Every type it names is listed there (grep: `AccountDeactivation`, `DeactivationReasonProblem`, `DemoDeactivation`, `DemoFeedback`, `CreateDemoAdministrationAccountOutcome` in data-model.md; `DemoAdministrationLoadingResult`, `DemoAdministrationAccountResult` in contracts/application-api.md). But the "Locked AC code" convention that T081 refers to still says the opposite (MINOR-2). |
| Pass-2 MINOR-3: the `FakeAccountStore` hook cannot stage the password-change race | Resolved | T015 adds a hook that runs once at the next `ChangePasswordAsync`, deactivates the account and returns false. In `AccountService.ChangePasswordAsync` (`AccountService.cs:146-170`), the store's `ChangePasswordAsync` comes after read #1 and `CheckPasswordAsync`. So the hook lands between read #1 and T022's re-read, which is the false-then-re-read path. The before-`FindByIdAsync` hook remains for sign-in: its loop re-reads by `FindByIdAsync` after a lost save (`AccountService.cs:104-117`), which works together with the existing `LoseNextSaves`. |
| Pass-2 MINOR-4: query routes and row anchors not recorded in `design/` | Resolved | T004 records `?filter=all\|active\|deactivated` and T005 records `?filter=open\|resolved\|all` with the row anchor `?filter={current}&feedback={id}`, both in the design files (Phase 2, before the pages). `PageAdminFeedback.html:15` holds rows without links today, so T005 is a real change. Any CSS it needs is copied by T009. |
| Pass-2 MINOR-5: T069's host-test instruction is garbled and leaves the arrangement open | Partly | The arrangement is now explicit: `FeedbackService.SendAsync` as a prefixed registered user, then `SaveNoteAsync` and `ResolveAsync` as the host's administrator (`HostFixture.AdministratorEmail` is a real stored administrator). The sentence is still garbled (MINOR-4). |
| Older notes (pass 1) | No regression | Smoke check 12's query routes, parts, reasons and 31 → 36 coverage (T076); `SignInStored` and `AddAt` (T015); the guard map (T046); the CS8524 wording; `ClockReadTests` (T013, T053); the `HtUser` properties in "Locked AC code"; the whole-solution Roslynator run (T079); the T047 target; the Tabs counts (T043, T067); the `FeedbackDialog` contract correction (T057); the FR-010 tests (T063, T069, T074, T025): all still present. |

## Notes

### MINOR-1: The dependency section still lets T029 run beside T022 and T024
- **Where**:
  - tasks.md:470-471, "Dependencies & execution order", US3: "the refusal tasks (T029 to T037) can start once T017 is done, in parallel with each other";
  - tasks.md:498, "Parallel opportunities": "T029 to T037 together";
  - T024 (tasks.md:301, [P], "after T022", adds to `ChangePasswordTests.cs`) against T029 (tasks.md:334, tests in `ChangePasswordTests`);
  - tasks.md:476 and 486, the US2 bullets ("after US1 (T051, T053) and T041" / "US1's port and store; US3's Tabs change") against T068 (tasks.md:417, "after T043 and T067", edits `AdminAccounts.razor`).
- **Against**: T029's own "(after T022, same files)"; tasks.md "Format" ([P] tasks touch different files and run once their named dependencies are done).
- **Continues**: pass-2 MINOR-1 (pass-1 MINOR-10).
- **Reasoning**:
  - **T029 and T022.** The task line now orders T029 after T022, but the phase-level bullet still says T029 can start after T017. A reader planning from that section can run T029 beside T022, and both edit `AccountService.cs` and `PasswordChangeResult.cs`.
  - **T024 and T029.** Even with T022 done, T024 ([P] in its group) and T029 both add tests to `ChangePasswordTests.cs`. Nothing orders them, so two parallel edits can land on one file.
  - **US2.** The US2 bullets still do not name T043, although T068 cannot run without `AdminAccounts.razor`. US1 depends only on T038 and T040, so the stated order lets US2 start before T043 exists.

### MINOR-2: The "Locked AC code" convention still forbids what T010, T070 and the revised T081 allow
- **Where**: tasks.md:131-132, "Locked AC code": "Everything else is a new type in a new namespace or a new port. … If a task seems to need more, stop and ask the owner."
- **Against**: T081 (tasks.md:457), now "a new type that data-model.md or contracts/ lists, in a new or an existing namespace (for example `AccountDeactivation` and `DeactivationReason` in `HT.Domain.Accounts`, and the demo administration types in `HT.Application.Operator`)"; T010 (new types in `HT.Domain.Accounts`); T070 (new types in `HT.Application.Operator`).
- **Continues**: pass-2 MINOR-2.
- **Reasoning**: The fix went into T081 only. The convention that every task reads first still lists only "a new type in a new namespace or a new port". At T010 and T070 it tells the implementer to stop and ask about types those tasks order. The convention and T081 now give different rules for the same diff.

### MINOR-3: "The fake stores record no other call" cannot be checked for several existing reads, and no task extends the fakes
- **Where**: tasks.md:328-329, the instruction before T029: "a deactivated acting user gets `Deactivated` with the text and the fake stores record no other call". T032 and T033 (`CatalogAdministrationService.ListAsync`, `GetAsync`; `CustomHabitService.ListAsync`, `GetAsync`).
- **Against**:
  - `tests/HT.UnitTests/Fakes/FakeCustomHabitStore.cs`: only `WriteCount`. `ListAsync` (line 93), `FindAsync` (102) and `NameKeyExistsAsync` (202) count nothing.
  - `FakeCatalogHabitStore.cs`: `WriteCount`, `SwapCount` and `PublishedListReads` only. `ListAllAsync` (99), `FindAsync` (107) and `FindPublishedAsync` (109) count nothing.
  - FR-031 ("change nothing"); research R-03 ("before any other store call"); plan Constitution Check III ("every use case refuses a deactivated acting user before any read of private data").
- **Continues**: new.
- **Reasoning**:
  - **What the test cannot see.** For the custom-habit and catalog-administration reads, a test with today's fakes cannot detect a store read made before the deactivated check. A misplaced check would read a deactivated owner's private custom habits first and still pass every planned unit test.
  - **Why the integration test does not catch it.** `DeactivatedActingUserTests` (T038) checks only the outcome and that nothing changed, not that nothing was read.
  - **What is missing.** Only T015 extends a fake (`FakeAccountStore`). No task adds read counters to these two fakes, so the instruction is unverifiable for these use cases as written.

### MINOR-4: T069's host-test sentence is still garbled
- **Where**: tasks.md:418, T069: "… and GET its row anchor `?filter=all&feedback={id}` and find its note in the detail card Write `tests/HT.UiTests/Host/AdminFeedbackHostTests.cs`: …".
- **Against**: the task format used everywhere else in tasks.md (create the file, then its contents).
- **Continues**: pass-2 MINOR-5.
- **Reasoning**: The content is now complete. But the host-test arrangement still comes before the instruction that creates the host test file, and no full stop separates "detail card" from "Write". This makes it easy to put the Resolved-item case in the bUnit class `AdminFeedbackPageTests`, which the task names first.

### MINOR-5: T046's guard map includes components from later phases, and no later task adds their entries
- **Where**: T046 (tasks.md:356): "The new pages and dialogs of this slice (`AdminAccounts`, `DeactivateDialog`, `AdminFeedback`, `FeedbackDialog`, `FeedbackLauncher`) are in the map with the tests T042, T043, T060 and T069 write". T057, T060, T067 and T069 do not mention `DeactivatedHandlingGuardTests`.
- **Against**: the US3 checkpoint (tasks.md:358, "the full suite passes"). T046 runs in US3, but `FeedbackDialog`, `FeedbackLauncher` (T057) and `AdminFeedback` (T067) and their test classes (T060, T069) come in US1 and US2.
- **Continues**: new.
- **Reasoning**:
  - **Entries added in T046 fail at once.** The guard fails "for a map entry whose class has no test method whose name contains `Deactivated`". Entries for `FeedbackDialogTests`, `FeedbackLauncherTests` or `AdminFeedbackPageTests` would fail at US3's checkpoint, because those classes do not exist yet.
  - **Entries added later have no task.** No later task says to add them. The guard catches the omission for `AdminFeedback` and `FeedbackDialog`, which inject services.
  - **`FeedbackLauncher` is unclear.** It may inject nothing, and T060 does not say that `FeedbackLauncherTests` holds a `Deactivated` test. So its entry cannot be planned from the text.

### MINOR-6: The paragraph before T029 miscounts the affected test files
- **Where**: tasks.md:321, "42 test files (88 call sites …)".
- **Against**: `grep -rn "ActingUser.ForAccount(new AccountId(Guid.NewGuid())" tests --include=*.cs --exclude-dir=HT.AcceptanceTests` gives 88 lines in 66 files (25 in `HT.IntegrationTests`, 13 in `HT.UiTests`, 28 in `HT.UnitTests`).
- **Continues**: new.
- **Reasoning**: The call-site count is right, but the file count is understated by a third. The figure justifies the "behaves as today" rule, and that rule does not depend on it. The count is still a factual error in a convention the implementer is told to trust.

## Summary
0 MAJOR, 6 MINOR. Previous notes: 3 Resolved, 3 Partly, 0 Unresolved; no older note has regressed.

The revision resolves the last MAJOR. Existing use cases now refuse only a stored deactivated account and let an unstored acting user behave as today. This matches the "Changed" contract and FR-042, keeps the 88 existing unstored-acting-user call sites (and any similar locked AC code) working, and still covers every deactivated account. The password-change race can now be staged, and the design files record the new query routes and row anchors before the pages are built.

What remains is cleanup:
- the phase-level dependency bullets still contradict T029's and T068's own dependencies;
- the "Locked AC code" convention still disagrees with the revised T081;
- the "no other store call" check needs read counters that two fakes lack, with no task to add them;
- T069 is still garbled, and the T046 guard map has no owner for later-phase entries;
- the paragraph before T029 miscounts the affected files.

The task list is ready for `/speckit-implement`.
