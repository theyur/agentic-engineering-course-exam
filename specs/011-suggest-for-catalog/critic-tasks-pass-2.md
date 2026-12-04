# Critic pass 2: tasks for 011-suggest-for-catalog

**Verdict**: APPROVE
**Date**: 2026-12-04
**Reviewed**: specs/011-suggest-for-catalog/tasks.md (against spec.md, plan.md, research.md, data-model.md,
quickstart.md, contracts/application-api.md, contracts/host.md, acceptance.md, the constitution, CLAUDE.md,
specs/003-demo-hosting/contracts/smoke-check.md, design/pages/PageCustomHabit and PagePrivacy, and the code and tests
under src/, tools/ and tests/ outside HT.AcceptanceTests)

## Previous notes: resolution status
| Previous note | Status (Resolved / Partly / Unresolved) | Evidence |
|---|---|---|
| MAJOR-1 (interactive checks given to host tests) | Resolved | The Conventions bullet "Clicks are bUnit's, not the host's" (lines 165-172) moves the clicks to bUnit. T044 counts SC-001's two actions from the first render of `CustomHabits`. T059 counts SC-002's 2 and 3 actions. T045, T053, T060 and T064 now use GET only. T064 bases HP-013's error-page part on T063 and `ErrorPagesTests` (`tests/HT.UiTests/Host/ErrorPagesTests.cs:23-40` asserts no technical detail). The reasoning holds: `HostFixture.CreateBrowser()` is an `HttpClient`, the pages are `@rendermode InteractiveServer`, and slice 8 counted SC-001 in bUnit (`GoalDetailPageTests.cs:1238`). Slice 9 could count in host tests only because its Profile forms are static SSR (`CommunityProfileHostTests.cs:84`). One problem is left: plan.md and host.md were not amended (MINOR-1). |
| MINOR-1 (T024 misdescribes the delete's goal check) | Resolved | T024 now describes the existing single `DELETE … NOT EXISTS` and the commit on 0 rows, matching `CustomHabitStore.cs:96-121`. It adds a separate `SELECT 1 FROM [Goals] WITH (UPDLOCK, HOLDLOCK)` with rollback before the suggestion statements, and keeps the `NOT EXISTS` as a backstop. The habit row is still locked first, which keeps the existing "in the order goal creation locks it" guarantee. |
| MINOR-2 (privacy card's location, New-page test) | Partly | T043 now names `CustomHabitForm.razor` (lines 23-27, confirmed) and decides edit mode only. The test pointer and the design record are still wrong (MINOR-2 below). |
| MINOR-3 (Catalog tab count, call budget) | Resolved | T050 takes the count from `Admin.razor`'s `_total` (`CatalogHabitListResult.Total`, "The number of all catalog habits, whatever the search", `CatalogAdministrationResults.cs:46-47`). T051 adds one `ListAsync` call with no search and states why. T052 tests the Catalog count. Reading plan.md's three-call budget as a budget for suggestion reads is sound: plan.md lists them as "queue, the current waiting suggestion, history", and host.md "Admin Tabs" needs the count on both pages. plan.md itself was not amended (MINOR-1). |
| MINOR-4 (decide and delete lock order) | Resolved | T023 now has `TryDecideAsync` take an unlocked read, then `UPDLOCK, HOLDLOCK` on the `CustomHabits` row, then on the suggestion row. Delete (T024), suggest (T023's `INSERT … SELECT … FROM CustomHabits WITH (UPDLOCK, HOLDLOCK)`) and goal creation all lock the habit row first too, so there is one order and no cycle. T024's two suggestion statements now include `OwnerId`, so they can seek `IX_HabitSuggestions_OwnerId_CustomHabitId` (data-model.md "Indexes"). T057 treats a deadlock as a failure. |
| MINOR-5 (stale pointers) | Resolved | The Conventions (line 139) say `AdminHostTests` does not change, and T052 points at `AdminPageTests.cs:80-95` (`Empty(.ht-tabs)` line 93, `DoesNotContain("Suggestions")` line 95, `.ht-page-head a.ht-btn` line 85, all confirmed). T028 uses `Category.ToString()` / `Intent.ToString()`, as `CustomHabits.razor:40-41` does. T069 lists the writer and five stores, matching `PersistenceDependencyTests.cs:68-73` plus `DemoSuggestionStore`. |
| MINOR-6 (T065's start) | Resolved | T065 says "after Phase 2, which holds … T028". The phase dependencies (line 467) and the parallel note (line 493, "once Phase 2 is done") agree. |
| MINOR-7 (Privacy sentence, "3 of 3") | Partly | T008 fixes the sentence ("Only you can see them, unless you suggest a custom habit for the catalog.") and records it in `PagePrivacy.md`. T062 builds it, which matches HP-012. T074 defines the count as HP-009's three parts and records it in smoke-check.md. Two problems are left: contracts/host.md still describes a "custom-habit line" that doesn't exist (MINOR-1), and T074's comparison with check 10 is wrong (MINOR-5). |
| MINOR-8 (AC-035, AC-036, AC-037 paths) | Resolved | T027 checks five suggested starting goals of different kinds, the third marked, read back in order through the store. T056 checks the same through `ApproveAsync`, plus Save as draft then publish ("Accepted") and Published then unpublish ("Published in catalog"). These match acceptance.md AC-035 (line 706), AC-036 (716) and AC-037 (727), and FR-006's last sentence. |

## Notes

### MINOR-1: The tasks' readings of plan.md and contracts/host.md are not recorded in those documents
- **Where**: tasks.md Conventions "Clicks are bUnit's, not the host's" (lines 165-172): "plan.md Work order 6 and
  contracts/host.md 'SC-002' say 'a host test counts them'; these tasks read that as …". T051: "That is a fourth
  call: plan.md 'Performance Goals' names three … these tasks read it as …". T008: "record it in `PagePrivacy.md`".
- **Against**: constitution Governance: a conflict is "resolved by amending the right document, never by silent
  divergence". The tasks' own Conventions (lines 71-74): a task that settles something "records it in the same task,
  in the document it names". plan.md line 263 ("SC-001 and SC-002's action counts as host tests") and lines 81-83
  ("the Suggestions page renders from three calls"). contracts/host.md "SC-002" ("A host test counts them.") and
  "Name help and Privacy page" ("the private-data card's custom-habit line ends …"). Precedent: slice 9's T024
  (specs/010-community/tasks.md line 250) corrected plan.md and research.md in the same task.
- **Continues**: MAJOR-1, MINOR-3 and MINOR-7 (what they left behind).
- **Reasoning**: The readings are sound. An `HttpClient` can't press buttons on a circuit, and the extra call only
  feeds the Tabs count. But they exist only in tasks.md. No task amends plan.md Work order 6, the plan's Performance
  Goals, host.md's SC-002 line or host.md's Privacy line. After implementation, the plan and the contract will still
  say host tests count the actions, that the Suggestions page makes three calls, and that the Privacy card has a
  custom-habit line. All three are false. The divergence is stated, so it isn't silent, but the documents that are
  the contract stay wrong for the AC step, the PR review and slice 11.

### MINOR-2: The test the tasks say "changes on purpose" for the edit page's card is the New page's test, and the edit-only choice is not recorded in the design
- **Where**: tasks.md Conventions (lines 133-135): "`DoesNotContain("Suggest")` … on the edit page, the edit page's
  privacy card lines (`CustomHabitPageTests.cs` near lines 114 to 118, for `/custom-habits/{id}` only …)". T044: "change
  … `CustomHabitPageTests.cs` near lines 114 to 118 only where they cover the edit page". T005: "the privacy card's line
  replaced by …", which names no mode. T043: "add `SuggestionTexts.PrivacyLine` to the card in edit mode only".
- **Against**: `tests/HT.UiTests/Components/Pages/CustomHabitPageTests.cs:88`
  (`US4_AS13_HP_007_the_new_page_has_the_form_the_slice_4_actions_and_the_privacy_card`). Lines 114-118 are in this
  New-page test and cover only `/custom-habits/new`, which T043 keeps unchanged. The only edit-page test,
  `Editing_shows_the_habit_with_Delete_and_Save_returns_to_My_custom_habits` (lines 185-207), asserts neither the
  privacy card nor "Suggest". The full design preview puts the Suggest line in the **New** custom habit state
  (`design/pages/PageCustomHabit.html` line 12 heading "New custom habit", line 27 "Later you can **Suggest for
  catalog** …"), and `PageCustomHabit.md` line 6 describes the card generically.
- **Continues**: MINOR-2.
- **Reasoning**: The pointer leads the implementer to the one test that must not change. Applied as written, it
  would weaken the New page's existing assertions ("for `/custom-habits/{id}` only" can't be applied to a test that
  never renders that address). No existing test checks the edit page's card, so the "change on purpose" has nothing
  to change. Separately, T043's decision to show the line in edit mode only goes against the full preview, which
  shows it on the New page. T005 doesn't say the slice-10 state shows it in edit mode only. The Conventions require a
  task that settles a layout to record it in the design artifacts, so the design and the page may end up
  disagreeing.

### MINOR-3: T060 (and T053) check an absolute queue position and totals in the shared HT-UI database
- **Where**: tasks.md T060: "the review of the new oldest suggestion shows the form's starting values and the
  independence statement". T053: "the administrator's prerendered `/admin` and `/admin/suggestions` show the Tabs with
  the catalog and waiting counts".
- **Against**: tasks.md Conventions "Databases" (lines 184-187): tests in shared databases check "by inclusion,
  exclusion and relative order of their own suggestions, never by totals", and a test that checks totals resets its
  database first. `tests/HT.UiTests/Host/HostFixture.cs:47-49,86`: one `HT-UI` reset once per run, one
  `FakeTimeProvider` fixed at the start, and one non-parallel collection for every host test class. T045 and T064
  leave waiting suggestions in that database.
- **Continues**: new.
- **Reasoning**: The host clock never moves, so every host-test suggestion has the same `SentAt`. The queue's oldest
  entry is then whichever was inserted first in the run. If `CustomHabitHostTests` (T045) or
  `SuggestionPrivacyHostTests` (T064) runs before T060's class, "the new oldest suggestion" is another test's habit,
  and T060's starting-value assertions depend on test-class order. T053's counts have the same problem unless it
  asserts only that the counts are present, and T053 doesn't say which. Neither task says it resets its database or
  uses `?suggestion={id}`, as T053's last clause does.

### MINOR-4: T031's exception list leaves out `DecideResult.CatalogHabit`
- **Where**: tasks.md T031: "no member of any result type in `HT.Application.Suggestions` has a type of `AccountId`,
  `HabitId` (except `SuggestionDecisionResult.CatalogHabitId`) …".
- **Against**: contracts/application-api.md line 152 and data-model.md "Store contract types": `DecideResult(DecideOutcome
  Outcome, HabitId? CatalogHabit)` is a public type in `HT.Application.Suggestions` (T019).
- **Continues**: new.
- **Reasoning**: "Any result type" is most naturally found by the `…Result` name in the namespace, and that includes
  the port's `DecideResult`, whose `HabitId? CatalogHabit` the rule then forbids. The implementer has two options,
  neither stated: name a second exception, or narrow "result type" to the use-case results. The FR-022 reflection
  test either fails on the contract as designed or ends up scoped differently from what the task says.

### MINOR-5: T074 misdescribes what check 10 counts
- **Where**: tasks.md T074: "the earlier checks count their own items, for example check 10's 8 expected names".
- **Against**: specs/003-demo-hosting/contracts/smoke-check.md lines 275-283: `PASS demo community demo8@example.com
  (8 of 8)` "when every part holds". The parts are four band names (parts 1 to 4), three catalog habit rows (parts 5
  to 7) and one Profile band line.
- **Continues**: MINOR-7.
- **Reasoning**: Check 10 counts eight parts, not eight names. The sentence that T074 asks to be recorded in
  smoke-check.md's check 11 would put that wrong description into the contract. Check 10 actually counts parts, as
  check 11's "3 of 3" does, so the right description supports T074's choice.

## Summary
0 MAJOR, 5 MINOR. The previous pass had 1 MAJOR and 8 MINOR: 7 are resolved, 2 partly, and none is unresolved. The
pass-1 MAJOR is fixed properly. SC-001 and SC-002 are now counted in bUnit, and the host tests are GET-only. That
reading of plan.md and host.md is technically sound and matches how slice 8 counted actions. The new lock order in
T023 and T024 is consistent across suggest, decide, delete and goal creation, so T057's "a deadlock is a failure" is
justified. The extra Tabs call is well argued. What remains is bookkeeping and test-robustness: plan.md and host.md
aren't amended to match the readings, the edit-page test pointer targets the New page's test, T060 depends on queue
position in the shared host database, T031's exclusion list leaves out the port's `DecideResult`, and T074
misdescribes check 10's count. None blocks `/speckit-implement`.
