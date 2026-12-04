# Critic pass 1: tasks for 011-suggest-for-catalog

**Verdict**: REVISE
**Date**: 2026-12-04
**Reviewed**: specs/011-suggest-for-catalog/tasks.md (against spec.md, plan.md, research.md, data-model.md,
quickstart.md, contracts/application-api.md, contracts/host.md, acceptance.md, the constitution, ADR 0006, ADR 0031,
ADR 0032, CLAUDE.md, and the code and tests under src/, tools/ and tests/ outside HT.AcceptanceTests)

## Notes

### MAJOR-1: SC-001, SC-002 and other interactive checks are given to host tests that cannot click in an Interactive Server page
- **Where**: tasks.md T045 (line 313): "suggest from 'My custom habits' in two actions ('Suggest for catalog', 'Send
  suggestion') and see 'Suggested' with no action … following the link opens the dialog". T060 (line 372):
  "opening the tab shows the oldest suggestion and 'Approve & publish' decides it (2 actions); Reject takes 3
  (opening the tab, 'Reject', 'Reject' in the dialog); the decided suggestion leaves the queue and appears first
  under 'Decided'". T064 (line 392): "an error page reached during a suggestion shows no habit name, message or
  reason".
- **Against**: spec SC-001 and SC-002. ADR 0006 (line 57): "no browser automation in slice 1. A later slice that
  needs it decides with a new ADR". CLAUDE.md and ARCHITECTURE §9 list UI-test libraries as deliberate unknowns.
  Code: `tests/HT.UiTests/Host/HostFixture.cs:66` gives host tests only an `HttpClient`
  (`CreateBrowser()`), and no host test connects to a Blazor circuit. `/custom-habits`
  (`CustomHabits.razor`), `/custom-habits/{id}` (`CustomHabit.razor`, `@rendermode InteractiveServer`) and the new
  `/admin/suggestions` (T051: "Interactive Server") handle these clicks on the circuit. Slice 9's critic flagged the
  same infrastructure limit (specs/010-community/critic-tasks-pass-1.md MINOR-5).
- **Reasoning**: An `HttpClient` can GET the prerendered HTML. It cannot press "Suggest for catalog", "Send
  suggestion", "Approve & publish" or the dialog's "Reject", so T045's and T060's action counts can't be written as
  specified. T064's "error page reached during a suggestion" has the same problem, because the suggestion is sent on
  the circuit. The previous slice could leave this as MINOR because a bUnit test covered the click. Here neither
  T044 nor T059 counts actions, so these host tests are the only planned check of SC-001 and SC-002. The implementer
  would either leave two success criteria unchecked or silently pick a browser-automation tool, which is a deferred
  choice. Earlier slices counted actions in bUnit (for example
  `tests/HT.UiTests/Components/Pages/GoalDetailPageTests.cs:1238`, slice 8's SC-001). The plan (Work order 6) and
  contracts/host.md ("A host test counts them") make the same mistake, and the tasks copy it.

### MINOR-1: T024 describes a separate goal check in `CustomHabitStore.DeleteAsync` that does not exist
- **Where**: tasks.md T024 (line 265): "`DeleteAsync` keeps its `UPDLOCK, HOLDLOCK` read and its goal check first,
  then, in the same transaction, `DELETE FROM HabitSuggestions …` and `UPDATE HabitSuggestions SET CustomHabitId =
  NULL …`, then the existing `DELETE`; a refused delete (`UsedByGoals`) leaves every suggestion as it is".
- **Against**: `src/HT.Persistence/Habits/CustomHabitStore.cs:96-121`. The only goal check is inside the final
  statement (`DELETE FROM [CustomHabits] … AND NOT EXISTS (SELECT 1 FROM [Goals] WITH (UPDLOCK, HOLDLOCK) …)`), and the
  transaction commits even when no row was deleted (`rows == 1 ? Deleted : UsedByGoals` after `CommitAsync`). Research
  R-04 says "The goal check moves before them", which means a new statement is needed.
- **Reasoning**: Read literally, T024 puts the two suggestion statements before the only goal check. A delete
  refused by goals would then commit a deleted waiting suggestion and cleared decided references, which breaks FR-005
  and T024's own last clause. T027's "a delete refused by goals leaves its suggestions unchanged" would catch this. The
  task still misstates the existing code, and it doesn't say that a separate goal read (or a rollback on zero rows) is
  what keeps the refusal clean.

### MINOR-2: The custom habit page's privacy card is in a component shared with the New custom habit page, and an existing test of that page is not listed as changing
- **Where**: tasks.md T043 (line 311): "Change `src/HT.Ui/Components/Pages/CustomHabit.razor` …: … the privacy card's
  `SuggestionTexts.PrivacyLine`". T044 (line 312) and Conventions (lines 132-137, "changes on purpose").
- **Against**: The privacy card is in `src/HT.Ui/Components/Habits/CustomHabitForm.razor:23-27`, not in
  `CustomHabit.razor`. `CustomHabit.razor` serves both `/custom-habits/new` and `/custom-habits/{id}` (lines 1-2) and
  renders `CustomHabitForm` on both. `tests/HT.UiTests/Components/Pages/CustomHabitPageTests.cs:114-118` (the New
  page) asserts exactly the card's two current lines. `CustomHabitsPageTests.cs:71` asserts
  `DoesNotContain("Suggest")` on My custom habits, which fails once the action appears. The task names only
  `HabitComponentTests.cs` near line 143 as "a change on purpose".
- **Reasoning**: The tasks don't say which file to change or whether the New page (where no habit, Tag or action
  exists yet) also gets the line. HP-003 names "the custom habit page", and the design preview `PageCustomHabit`
  covers both modes, so the choice decides whether the New-page test at line 117 changes on purpose. The Conventions
  treat any failing test they don't name as a regression. `CustomHabitsPageTests.cs:71` and
  `CustomHabitPageTests.cs:117` are named only loosely, as "the custom-habit page … tests of T044".

### MINOR-3: The Suggestions page's "Catalog" tab count has no source, and the plan's call budget leaves it out
- **Where**: tasks.md T050 (line 339): AdminTabs "Catalog" (`/admin`, the catalog count). T051 (line 340):
  `/admin/suggestions` calls `ListQueueAsync`, `GetWaitingAsync` and `ListHistoryAsync`, with "the Tabs with
  'Suggestions' current". T053 (line 342) checks only "the waiting count".
- **Against**: contracts/host.md "Admin Tabs": the Tabs on both `/admin` and `/admin/suggestions` show "Catalog"
  with the catalog count. plan.md Performance Goals: "the Suggestions page renders from three calls (queue, the
  current waiting suggestion, history)". The catalog count comes from catalog administration's list use case
  (`Admin.razor`: "Showing @_habits.Count of @_total").
- **Reasoning**: On `/admin/suggestions` the AdminTabs need a catalog count that none of T051's three calls gives.
  An implementer has to add a fourth call, which the plan's budget doesn't allow, or leave the count out, which goes
  against host.md. No task settles this, and no test checks the Catalog count on the Suggestions page.

### MINOR-4: Decide and delete take their locks in opposite orders, and only suggest-vs-delete and decide-vs-decide were analysed
- **Where**: tasks.md T023 (line 263, `TryDecideAsync`: `SELECT … WITH (UPDLOCK, HOLDLOCK) WHERE Id = @id AND State =
  'Waiting'`, then the catalog insert, then `UPDATE … SET State …`). T024 (line 265, the delete's `DELETE FROM
  HabitSuggestions WHERE CustomHabitId = @id AND State = 'Waiting'` and `UPDATE … SET CustomHabitId = NULL WHERE
  CustomHabitId = @id`). T057 (line 366): "a decision racing the custom habit's delete leaves either a decided row
  … or no row …".
- **Against**: research R-04 settles suggest-vs-delete through the custom habit row's lock, and decide-vs-decide
  through the suggestion row's lock. data-model.md "Indexes" lists only the filtered unique index on
  `CustomHabitId` (`WHERE [State] = 'Waiting'`) and `(OwnerId, CustomHabitId)`, with no plain index on
  `CustomHabitId`. The codebase already handles deadlock victims elsewhere (`DemoDataStore.cs:156`,
  `IsDeadlockVictim`).
- **Reasoning**: Decide locks the suggestion row first, and then its `UPDATE` must remove the row's entry from the
  filtered index. The delete reaches the waiting row through that filtered index first, and then needs the row
  itself. Both are plausible plans, and together they can deadlock (SQL error 1205). T023's wrapper would turn that
  into an `InvalidOperationException`, which T057's two expected outcomes don't allow. Separately, the clearing
  `UPDATE … WHERE CustomHabitId = @id` has no index it can seek, so every custom-habit delete scans the whole table.
  No task names a lock order or a retry for this pair, so T057 may flake or fail. I couldn't run this, so it's a
  risk, not a confirmed failure.

### MINOR-5: Pointers to existing code that do not match the code
- **Where and Against**:
  - Conventions (line 134) and T053 (line 342) say `AdminHostTests` has "no Tabs" assertions that "change on
    purpose". `tests/HT.UiTests/Host/AdminHostTests.cs` asserts only redirects, 404s and headings (lines 33-72), with
    no Tabs. The "no Tabs" checks are only in `AdminPageTests.cs:93-95`, which also pins "+ New catalog habit" at
    `.ht-page-head a.ht-btn` (line 85) and `DoesNotContain("Suggestions")` (line 95). T050 moves that button onto
    the Catalog tab.
  - T028 (line 274): "category and intent words through the existing habit texts". `HabitTexts`
    (`src/HT.Application/Habits/HabitTexts.cs`) has only field-refusal texts, and the pages render categories and
    intents with `Category.ToString()` (for example `Admin.razor`, `CustomHabits.razor:40`). No such text exists to
    reuse.
  - T069 (line 414): rename the demo-store rule "to name all six demo stores". The rule
    (`PersistenceDependencyTests.cs:68-73`) names `DemoAccountWriter` and four demo stores. With
    `DemoSuggestionStore` that makes the writer plus five stores, and `DemoDataStore` and `DemoHistoryStore` are not
    in it.
- **Reasoning**: Each pointer sends the implementer to code that isn't there, or gives a count that doesn't match.
  These are the "Pointers to existing code" findings slice 9's critic also raised.

### MINOR-6: T065 depends on `SuggestionTexts` but is marked as able to run alongside the earlier phases
- **Where**: tasks.md T065 (line 410): "(after T012, T013 …) … `ExpectedTags` (per email: habit name → state word and
  reason, words from `SuggestionTexts`) … `ExpectedDecided` (… with their decision words)". Parallel opportunities
  (line 480): "US5: T065 beside the earlier phases".
- **Against**: `SuggestionTexts` is created in T028 (Phase 2). The Phase dependencies (line 454) say "T065 to T069
  and T071 after Phase 2".
- **Reasoning**: T065's own "after" list and the parallel note say it can start before T028. Its smoke-check members
  wouldn't compile until T028 exists. The three statements about T065's start disagree.

### MINOR-7: Two texts and one result line are left open with no task that settles and records them
- **Where**: tasks.md T008 (line 233) and T062 (line 390): "the private-data card's custom-habit line ends '… unless
  you suggest a custom habit for the catalog.'". T074 (line 422): "'PASS demo suggestions demo16@example.com (3 of
  3)'".
- **Against**: The card has no separate custom-habit line. Its one sentence is "Your goals, records, notes and custom
  habits are private. Only you can see them." (`design/pages/PagePrivacy.html:17`, `Privacy.razor:14`), and HP-012
  keeps "Only you can see them" for all four. contracts/host.md "Smoke check 11" gives no PASS count. Check 10's
  "(8 of 8)" counts expected names (`SmokeCheckHostTests.cs:72`). The Conventions (line 71-74) say a task that
  settles an open text records it in the design artifacts.
- **Reasoning**: The final wording of the Privacy sentence, which `PrivacyTests` will assert, isn't fixed, and
  neither is what "3 of 3" counts (accounts, parts, or something else). T008 and T074 don't say they settle these or
  where they record them, so the design preview, the page and the tests could each end up with a different wording.

### MINOR-8: No integration task covers AC-035's five ordered goals or AC-036's publish-later state
- **Where**: tasks.md T027 (line 268), T055 (line 364) and T056 (line 365) use at most one suggested starting goal
  on approval. No task publishes or unpublishes a catalog habit made from a suggestion and then reads the suggester's
  state.
- **Against**: spec FR-006: "A later edit, publish or unpublish of the catalog habit does not change this state".
  FR-012: 0 to 5 suggested starting goals. acceptance.md AC-035 (five goals kept in order with the mark) and AC-036
  (a Draft published later keeps "Accepted"). CLAUDE.md "Testing": integration tests for workflows against real SQL
  Server.
- **Reasoning**: Approving with several goals means writing `CatalogHabitSuggestedStartingGoals` in position order
  inside `TryDecideAsync`'s own transaction. That is a new write path through `CatalogHabitStore.InsertAsync`, and
  only the AC run would show a wrong order or mark. The same goes for FR-006's publish and unpublish clause: only
  AC-036 and AC-037 check it, and no unit or integration task does.

## Summary
1 MAJOR, 8 MINOR. The tasks are thorough. They trace FR-001 to FR-030, HP-001 to HP-013 and SC-001 to SC-006, they
keep the locked-AC rule, and their architecture, migration, text and demo-data steps match the code they point to
(the test names in `ApplicationDependencyTests`, `UiDependencyTests`, `PersistenceDependencyTests`,
`UseCaseParameterTests` and `ClockReadTests`, `CoverageTests`' 27 to 31, `StartupTasks`' templates, the existing text
constants, `DataTable`'s `aria-label` for `ReadTableText`, and the CLAUDE.md analyzer baseline). The one blocking
problem is MAJOR-1: SC-001, SC-002 and part of T064 are given to host tests that, with the project's chosen tooling,
can't click in Interactive Server pages, and no bUnit task takes over the action counts. The MINOR notes are about
precision: a misdescribed delete statement, the privacy card's real location, the Catalog tab count, a lock-order
risk between deciding and deleting, stale pointers, one ordering contradiction, texts left open, and two workflow
paths that only the AC run would test.
