---

description: "Task list for slice 10, suggest for catalog"
---

# Tasks: Suggest for catalog

**Input**: Design documents from `specs/011-suggest-for-catalog/`: [plan.md](plan.md), [spec.md](spec.md),
[research.md](research.md), [data-model.md](data-model.md), [contracts/application-api.md](contracts/application-api.md),
[contracts/host.md](contracts/host.md), [quickstart.md](quickstart.md); [ADR 0031](../../docs/adr/0031-habit-suggestion-sender.md),
[ADR 0032](../../docs/adr/0032-demo-suggestion-loading.md), [ADR 0005](../../docs/adr/0005-use-case-convention.md),
[ADR 0008](../../docs/adr/0008-partly-built-pages.md), [ADR 0011](../../docs/adr/0011-suggested-starting-goals.md),
[ADR 0013](../../docs/adr/0013-private-demo-data.md), [ADR 0016](../../docs/adr/0016-time-zones.md),
[ADR 0028](../../docs/adr/0028-community-figures.md), [ADR 0029](../../docs/adr/0029-demo-community-loading.md).

**Prerequisites**: `acceptance.md` and `tests/HT.AcceptanceTests/Features/F011/` are locked (2026-12-04). No task edits
them, the lock files, the run records or anything under `tests/HT.AcceptanceTests`.

**Tests**: required. The constitution (II, III, V) and `CLAUDE.md` make unit, integration, architecture and
selective UI tests part of done, so every story phase has test tasks. xUnit v2 everywhere, hand-written fakes,
`FakeTimeProvider`, no mocking library (ADR 0006). Acceptance step definitions are not tasks here: the owner starts
`/speckit-ac-tests-write` and `/speckit-ac-tests-analyze` after `/speckit-implement` (plan, Work order 9).

**Organization**: Phase 2 holds what several stories share:

- the whole design step (plan, Work order 1);
- the whole Domain step: `HabitSuggestionId`, `SuggestionMessage`, `RejectReason`, the enums, `HabitSuggestionFact`,
  `HabitSuggestionStatus` and `CustomHabit.Suggestion`, with their boundary tests (Work order 2);
- the storage every story reads or writes: the `HabitSuggestions` migration, `IHabitSuggestionStore` with its
  contract types, the internal `HabitSuggestionStore`, `CatalogHabitStore.InsertAsync`, `CustomHabitStore`'s reads and
  delete, `FakeHabitSuggestionStore` and the port's fences (Work order 3 and 4, store part);
- `SuggestionTexts`, the views and the results, which every story's use cases return (Work order 3, shared part).

After Phase 2 no use case calls the new port yet. Each story phase then adds its service members, their tests, its
components and its pages.

The plan's rule that steps 3 and 4 are verified and committed together exists so that `ValidateOnBuild` never meets
a registered service whose port has no implementation. The tasks keep that rule at a finer grain, as slice 9 did:
`IHabitSuggestionStore` lands in one commit with `HabitSuggestionStore`, `FakeHabitSuggestionStore` and its
registration (Phase 2); `HabitSuggestionService` is registered in US1 and `SuggestionReviewService` in US2, once their
port has an implementation; `IDemoSuggestionStore` lands in one commit with `DemoSuggestionStore`,
`FakeDemoSuggestionStore`, `DemoSuggestionService` and both registrations (US5).

The story phases follow the spec's priorities, with these moves:

- US1 to US4 are P1. US1 (suggest) comes first: without a suggestion there is nothing to review. US2 (queue and
  history) builds `SuggestionReviewService` and the Suggestions page; US3 (decide) adds the deciding members and the
  review form to both. US4 (privacy) comes after US3, because its tests cover every use case of US1 to US3 and every
  page.
- US2's history (US2-AS9 to AS11) needs decided suggestions. Its unit tests seed them in `FakeHabitSuggestionStore`;
  its integration tests seed them through the port's `TryDecideAsync` (Phase 2), so US2 does not wait for US3's use
  cases.
- US5 (P3, demo) comes last, because its smoke check reads "My custom habits" (US1), `/catalog` and
  `/admin/suggestions` (US2, US3).

## Format: `[ID] [P?] [Story] Description`

- **[P]**: the task can run in parallel with the other [P] tasks of its group (they touch different files), once
  the tasks it names as dependencies are done.
- **[Story]**: the user story from spec.md (US1 to US5).
- Paths are relative to the repository root.

## Conventions for every task

- Build with `dotnet build HabitTracker.slnx`. `TreatWarningsAsErrors` is on, so a warning is a failure.
- Use the names in [contracts/application-api.md](contracts/application-api.md) and [data-model.md](data-model.md).
  Every use-case method and every port method is `async` and takes a `CancellationToken` last. The Domain functions
  (`TryCreate`, `HabitSuggestionStatus.Of`) and the pure data (`SuggestionTexts`, `DemoSuggestions.For`) are
  synchronous. Services use an explicit constructor with private fields, not a primary constructor (an unread
  primary-constructor parameter is CS9113, an error here).
- The design artifacts stay the contract (constitution, Governance: "never by silent divergence"). A task that adds a
  public member, or settles a text or layout the design artifacts leave open, records it in the same task, in the
  document it names. contracts/host.md "Shared texts" lets the tasks settle `SuggestionTexts`' exact member names;
  T028 records them there.
- Glossary names, verbatim (constitution I, plan Constitution Check I): *habit suggestion* (`HabitSuggestion*`),
  "suggestion" alone only ever for a habit suggestion, *suggested starting goal* (`SuggestedStartingGoal*`) only for
  the catalog's example targets, *demo suggestion loading*. The states are "Suggested", "Published in catalog",
  "Accepted", "Not accepted"; Save as draft creates a *Draft* catalog habit, never "unpublished". The word "Withdraw"
  and the phrase "catalog suggestion" (the New goal page's text for a suggested starting goal) appear in no name,
  text or comment of this slice.
- Take message texts from the constants: `SuggestionTexts` (new, T028), and the existing `AccountTexts.NotSignedIn`,
  `CustomHabitTexts` (`NotForAdministrators`, `NotFound`), `CatalogTexts` (`NotAdministrator`, `NameTaken` and the
  field texts), `OperatorTexts`. Never retype one. Tests assert the literal text from spec.md, so a typo in a constant
  fails a test.
- Every Tag word, dialog line, privacy text, heading, button label, EmptyState, Notice and column header comes from
  `SuggestionTexts` (contracts/host.md "Shared texts"). No component builds a text, picks a suggestion state, orders a
  queue or checks a length. Dates on pages are `DateTexts.DayMonth(DateOnly)` of the view's `SentOn` / `DecidedOn`.
  Two texts stay where they are and only change: `NameForm.Help` (HP-011) and the Privacy page's lines in
  `Privacy.razor` (HP-012).
- Time and culture stay out of `HT.Domain` and `HT.Application` (constitution II; `ClockReadTests`):
  - time enters only as `TimeProvider` in the services, read once per call as `_clock.GetUtcNow()`; that instant is the
    suggestion's date sent or the decision's date decided;
  - `SentOn` and `DecidedOn` are `NamedTimeZone.DateAt(instant)` in the acting administrator's own zone, the stored
    zone or else the installation's default (`ZoneOf(account.StoredTimeZone)` as `ProfileService` does; research
    R-11). Nothing reads the machine's zone or culture;
  - texts are trimmed with `string.Trim()` and counted in UTF-16 code units, as habit fields are.
- No NodaTime type appears in any public or protected signature of `HT.Domain` or `HT.Application` (ADR 0017).
- Privacy (constitution III with ADR 0031's recorded deviation, FR-020 to FR-022, HP-013):
  - `SuggestAsync` checks, in order, no account id, role, then `ICustomHabitStore.FindAsync(owner, id)` with the acting
    user's own `AccountId`, before any message check or `IHabitSuggestionStore` call. It keeps all three negative
    tests (an administrator, another user's habit, an anonymous visitor; SC-003);
  - the review members check no account id, then the administrator role, before any store call; the list and read
    members then read only the acting administrator's own account (`IAccountStore.FindByIdAsync`), and no member
    reads a sender's account. No member of `SuggestionReviewService` takes an `AccountId`. Their negatives are a
    registered user and an anonymous visitor, plus the FR-022 field tests (plan Complexity Tracking);
  - the review views have exactly data-model.md's members, and the store's reads select only those columns and the
    sender's one value `COALESCE(NULLIF(Name, ''), UserName)`. No custom habit or account identifier, goal, record,
    note, figure, community state or "goals use it" leaves `HT.Persistence` through a suggestion read;
  - the owner's suggestion state is filled only by the owner-scoped `CustomHabitStore` reads (`WHERE OwnerId =
    @owner`); no other use case returns a state, message or reason (FR-021);
  - no custom-habit name, message, reason or account name goes into a log template, an exception message or an error
    page (HP-013). `HabitSuggestionService`, `SuggestionReviewService`, `HabitSuggestionStore` and
    `DemoSuggestionService` log nothing; store faults name the SQL error number only. A refusal carries no input
    value.
- Nothing derived is stored (constitution II): the suggestion state is computed on read by `HabitSuggestionStatus.Of`
  from the stored suggestions. No catalog habit identifier is stored on a suggestion (FR-014, research R-01).
- **Locked AC code** (plan "Constraints" and "Risks", research R-05): no existing constructor, method signature,
  positional record or port member of `HT.Domain`, `HT.Application` or `HT.Persistence` changes, and no existing port
  gains a member. Only these are added to existing types:
  - the init property `CustomHabit.Suggestion` (T015) and the init property `CustomHabitView.Suggestion` (T032);
  - the constants `OperatorTexts.DemoSuggestionsAdded` and `OperatorTexts.DemoCatalogHabitNameTaken` (T066);
  - internal members of internal `HT.Persistence` types, which the AC code cannot see, so they are compile-safe:
    `CatalogHabitStore.InsertAsync` (T022), the reads and delete of `CustomHabitStore` (T024),
    `DemoAccountWriter.CreateSuggesterAsync` (T068). Each keeps the existing members' behaviour.

  Everything else is a new type in a new namespace or a new port. A new public type that data-model.md does not list
  is recorded there by the task that creates it. If a task seems to need more, stop and ask the owner. The locked
  F001, F002, F004, F005, F007, F008, F009 and F010 AC code must keep compiling, and nobody reads it. The smoke check
  tool (`tools/HT.SmokeCheck`) is outside that rule.
- Every earlier use case behaves as before. A test that fails after a change is a regression to fix, unless this file
  names it as a test that changes on purpose:
  - the custom-habit card's "no Suggest for catalog" of T044 (`tests/HT.UiTests/Components/Shared/HabitComponentTests.cs`
    near line 143), `DoesNotContain("Suggest")` on My custom habits (`CustomHabitsPageTests.cs` near line 71) and on
    the edit page, and the privacy card's lines in
    `US4_AS13_HP_007_the_new_page_has_the_form_the_slice_4_actions_and_the_privacy_card` (`CustomHabitPageTests.cs`
    near lines 114 to 118: the card gains its third line on the New page too, as `design/pages/PageCustomHabit.html`
    shows it there; its `DoesNotContain("Suggest")` near line 114 is about the action and now excludes the card's
    line), all in T044, and the Profile "Custom habits" tab tests of T045;
  - the Admin page's slice-2 test of T052 (`AdminPageTests.cs` near lines 80 to 95: `Empty(.ht-tabs)`,
    `DoesNotContain("Suggestions")` and "+ New catalog habit" in `.ht-page-head`, which moves onto the Catalog tab).
    `AdminHostTests` makes no assertion about Tabs and does not change;
  - the name help of T062 (`RegisterFormTests.cs` near line 136, `Host/ProfilePageTests.cs` near line 170) and the
    Privacy page cards of T062 (`PrivacyTests`);
  - the startup and smoke-check lines and coverage counts of T070 and T074.
- Test instants are UTC literals worked out by hand from the spec's times, never computed by the code under test.
  The spec's scenarios use zone UTC unless they say otherwise. For example:
  - US2-AS1: suggestions sent at `2026-12-01T09:00:00Z` and `2026-12-01T10:00:00Z`; the queue read at
    `2026-12-04T12:00:00Z`;
  - US2-AS9: decisions at `2026-12-02T12:00:00Z` (published), `2026-12-03T12:00:00Z` (saved as draft) and
    `2026-12-04T12:00:00Z` (rejected, "Too close to Swimming."), the history read at `2026-12-04T18:00:00Z`;
  - an administrator whose stored zone is `Pacific/Auckland` (UTC+13 in December) sees a suggestion sent at
    `2026-12-01T12:00:00Z` with `SentOn` 2 December; one without a stored zone gets the installation default's date;
  - FR-030: at a run time T of `2026-12-04T08:00:00Z`, "Cold shower" is sent at `2026-12-03T08:00:00Z` and "Stretch
    breaks" decided at `2026-11-25T08:00:00Z`.
  - In unit tests each test owns its world and its clock.
  - In integration tests, never set or advance the fixture's shared `Clock` (`DatabaseFixture.Clock`,
    `SeedDatabaseFixture.Clock`). A test that needs another time builds its own provider with its own
    `FakeTimeProvider` over the fixture's `ConnectionString`, as `Records/RecordReadTests.BuildServices` does. On
    `HT-IT-SEED`, such a test first resets the database with `HtDatabase.ResetAsync`, as `ResetAndBuildAsync` does.
- Pages use only `design/` tokens and `ht-` classes, and follow the structure and wording of their `design/` preview's
  slice-10 state after the design tasks of Phase 2 (constitution IV). Parts of slice 11 stay absent (ADR 0008): the
  Admin Tabs "Feedback" and "Accounts" and "Send feedback" (plan "Spec discrepancies" 4).
- Interactive Server pages (`/custom-habits`, `/custom-habits/{id}`, `/admin`, `/admin/suggestions`) call their use
  cases with the signed-in acting user, as the existing interactive pages do. The Profile page stays static SSR; its
  "Suggest for catalog" is a link to `/custom-habits/{id}?suggest=1` (plan "Spec discrepancies" 3, research R-11).
  Hiding a control is never the protection (contracts/host.md "Routes").
- **Clicks are bUnit's, not the host's** (critic-tasks-pass-1 MAJOR-1). Host tests have only an `HttpClient`
  (`HostFixture.CreateBrowser()`): they GET the prerendered HTML, follow redirects and post static forms, but cannot
  press a button on the Blazor circuit, and browser automation is not chosen (ADR 0006, ARCHITECTURE §9). So SC-001's
  and SC-002's action counts, the dialogs and every decision through the page are bUnit tests that count the
  actions from the first render to the stored outcome, as `GoalDetailPageTests` counts slice 8's SC-001 (T044, T059).
  plan.md Work order 6 and contracts/host.md "SC-002" say "a host test counts them"; these tasks read that as the
  selective UI test the constitution means, and the host tests check routes, authorization and prerendered content
  only. T082 records this reading in those documents.
- **Host tests in the shared HT-UI database** follow the Databases rule below too (critic-tasks-pass-2 MINOR-3): the
  host clock is fixed and the database is reset once per run, so other test classes' waiting suggestions share the
  queue. A host test finds its own suggestions by their prefixed names and checks their relative order and presence,
  opens its own suggestion with `?suggestion={id}` instead of relying on "the oldest", and never asserts a count or
  an absolute position; the Tabs' counts are checked in bUnit (T052).
- Never read, print or embed a secret. That includes the `Operator:*` User Secrets values.
- No `InternalsVisibleTo` in `HT.Domain`, `HT.Application` or `HT.Persistence` (ADR 0010; `AcSurfaceTests`).
  `HabitSuggestionStore`, `DemoSuggestionStore`, `CustomHabitStore`, `CatalogHabitStore` and `DemoAccountWriter` are
  internal and are tested through the public use cases and stores, or through the DI container as the existing store
  tests do. `CatalogHabitInputCheck` is internal and reached through `SuggestionReviewService`.
- Databases:
  - integration tests use `HT-IT` (`DatabaseFixture`), `HT-IT-SEED` (`SeedDatabaseFixture`) and the migration
    fixture (`MigrationDatabaseFixture`);
  - host tests use `HT-UI` and its derived databases;
  - no test touches `HT` or `HT-AC`.

  Tests in shared databases use account emails, custom-habit names and catalog-habit names with their own prefix. The
  queue and the history cover every suggestion of the database, so tests in a shared database check by inclusion,
  exclusion and relative order of their own suggestions, never by totals. A test that checks totals (the waiting
  count, an empty queue, demo suggestion loading) resets its database first.
- Commit only at a checkpoint, with the full suite green (constitution V). These land in the same commit, so
  `ValidateOnBuild` and the compiler never meet an unregistered service or an unimplemented port:
  - `IHabitSuggestionStore`, its contract types, `FakeHabitSuggestionStore`, the migration, `HabitSuggestionStore`,
    `CatalogHabitStore.InsertAsync`, `CustomHabitStore`'s changes, the registration and the port's architecture rules
    (Phase 2, T019 to T025);
  - `HabitSuggestionService`, its registration, its bUnit registration and its architecture rules (US1, T033, T035);
  - `SuggestionReviewService`, its registration, its bUnit registration and its architecture rules (US2, T046, T047);
  - `DemoSuggestionService`, `IDemoSuggestionStore`, `FakeDemoSuggestionStore`, `DemoAccountWriter.CreateSuggesterAsync`,
    `DemoSuggestionStore`, their two registrations and the port's fences (US5, T066 to T069).

  The bUnit services in `tests/HT.UiTests/Components/Pages/PageServices.cs` are registered by hand and are not built
  with `ValidateOnBuild`. They hold what the pages resolve: `HabitSuggestionService`, `SuggestionReviewService` and
  `FakeHabitSuggestionStore` join them. No page resolves `FakeDemoSuggestionStore`, so it is not added (as slices 8 and
  9 kept their demo stores out).
- A search for callers or tests of a type excludes the AC project:
  `grep -rnw "<Type>" tests --include=*.cs --exclude-dir=HT.AcceptanceTests`. The `--exclude-dir` is required:
  without it the search enters the AC project's off-limits folders (`CLAUDE.md`).
- The pre-commit architecture gate stays on. Never use `--no-verify`.

---

## Phase 1: Setup (shared infrastructure)

**Purpose**: the roadmap state and a baseline of the public API.

- [X] T001 Set slice 10's Status to `implementing` and `updated_at` to today in `docs/roadmap.md`, in the first code commit (plan, Work order 1, "Roadmap status"). `/speckit-tasks` set it to `tasks ready`
- [X] T002 [P] Save the public API baseline of `HabitTracker.slnx` before any code change (plan "Risks", research R-05):
  - run `dotnet restore HabitTracker.slnx`;
  - write `roslynator list-symbols HabitTracker.slnx --projects HT.Application --visibility public --depth member`, and the same for `HT.Domain` and `HT.Persistence`, into three files in the session scratchpad, never in the repo. T078 compares them.

  If T078 finds the files missing (a reboot or a later session), it regenerates them from the branch's merge base with `master` (`git merge-base HEAD master`) in a temporary `git worktree` under the scratchpad, running `dotnet restore HabitTracker.slnx` there first (Roslynator needs it, `CLAUDE.md`), and removes that worktree afterwards.

**Checkpoint**: `dotnet build HabitTracker.slnx` passes.

---

## Phase 2: Foundational (blocking prerequisites)

**Purpose**: everything several stories need: the design changes; the Domain with its boundary tests; the storage;
the texts, views and results.

**⚠️ CRITICAL**: no story work starts until this phase is complete.

### Design first (constitution IV, ADR 0008; spec "Design changes before build"; research R-11)

Two kinds of edit, as in slices 1, 2 and 4 to 9:

- Texts that disagree with the spec or `CONTEXT.md` are **replaced** everywhere (for example `SuggestDialog.md`'s "as
  a catalog suggestion", which becomes "as a habit suggestion", and `PageAdminSuggestions.md`'s "creates an
  unpublished catalog habit", which becomes "creates a Draft catalog habit").
- A **slice-10 state** is **added** beside the full preview, as a "Slice 10 state" block after the slice-9 one. The
  full previews stay whole, because they are the design source of slice 11.

- [X] T003 [P] Change `design/components/SuggestDialog.html` and `.md` (HP-002, D-1, D-3, D-6, contracts/host.md "Custom-habit surfaces"): title "Suggest for catalog", subtitle "Custom habit · {name}", the privacy text "Administrators will see this habit's name, description, category, intent and icon, your message, and your account name (or your email if you have no name). Your goals, records and notes stay private and unchanged.", the optional `TextArea` "Why is it useful for others?", primary "Send suggestion", secondary "Cancel"; a refusal under the field (`aria-invalid`, `aria-describedby`) and the "already waiting" Notice; focus to the TextArea on open, Esc and × close, focus back to the action. Replace "as a catalog suggestion" with "as a habit suggestion"; the Tags list becomes "Suggested", "Published in catalog", "Accepted", "Not accepted", with the reason under "Not accepted"
- [X] T004 [P] Add the slice-10 state to `design/components/HabitCard.html` and `.md` (HP-001): on a custom-habit card, after the "Private" Tag, the suggestion Tag with its word in each of the four states and the reason in `.ht-muted` under "Not accepted" (with and without a reason); the ghost action "Suggest for catalog" with the accessible name "Suggest {name} for catalog" when the state is none, "Published in catalog", "Accepted" or "Not accepted", and no action while "Suggested". Check `design/pages/PageCatalogSignedIn.html` and `.md` for custom-habit cards and add the same note there if they show any (roadmap "Pages across slices" names it)
- [X] T005 [P] Add the slice-10 state to `design/pages/PageCustomHabit.html` and `.md` (HP-001, HP-003): the Tag and the action beside the habit's heading as T004 gives them; the privacy card's line replaced by "If you suggest it for the catalog, administrators see only what the suggestion sends, with your account name or email. An administrator may publish an independent copy; your habit and goals stay private."; the SuggestDialog opened from the page (also by `?suggest=1`). The privacy line is on both the edit and the New page's card (the full preview's New page already has a "Suggest for catalog" line); record that in `PageCustomHabit.md`
- [X] T006 [P] Add the slice-10 state to `design/pages/PageProfile.html` and `.md` (HP-001, HP-011): the "Custom habits" tab rows with the Tag and the ghost link "Suggest for catalog" to `/custom-habits/{id}?suggest=1`, with the accessible name "Suggest {name} for catalog"; the Account tab's name help replaced by "Home uses it to greet you. Administrators see it only on habits you suggest for the catalog."
- [X] T007 [P] Replace the name help in `design/pages/PageRegister.html` and `.md` with "Home uses it to greet you. Administrators see it only on habits you suggest for the catalog." (HP-011)
- [X] T008 [P] Change `design/pages/PagePrivacy.html` and `.md` (HP-012): "What administrators can see" adds "The habits you suggest for the catalog, with your message and your account name (or email)."; the private-data card "What stays private" has one sentence for all four kinds (`PagePrivacy.html` line 17, `Privacy.razor` line 14), so its second sentence becomes "Only you can see them, unless you suggest a custom habit for the catalog." and the first, "Your goals, records, notes and custom habits are private.", stays (this settles HP-012's wording; record it in `PagePrivacy.md`). T062 builds exactly these two texts
- [X] T009 [P] Add the slice-10 state to `design/pages/PageAdmin.html` and `.md` (HP-004, plan "Spec discrepancies" 4): under the neutral privacy Notice, link Tabs "Catalog" (`/admin`, with the catalog count) and "Suggestions" (`/admin/suggestions`, with the waiting count), "Catalog" current; "+ New catalog habit" on the Catalog tab only; "Feedback" and "Accounts" stay in the full preview and are absent from the slice-10 state
- [X] T010 [P] Add the slice-10 state to `design/pages/PageAdminSuggestions.html` and `.md` (HP-005, D-1, D-4, D-6, D-7, contracts/host.md "Suggestions page"): the Tabs with "Suggestions" current; the queue "Waiting for review · oldest first" in date order (25, 28, 29 Oct, replacing the preview's newest-first order), each row "{name}" with "{category} · {intent} · suggested {d MMM}" as a link, the current one highlighted (`aria-current="true"`); "Review suggestion" with "from Bohdan · 29 Oct" and the message as `ht-quote`; the editable name, category, description, intent, the icon picker and 0 to 5 suggested starting goals with one marked for the card (as the catalog habit form, replacing the single optional field); the statement "Publishing creates a new, independent catalog habit. The person's custom habit and goals are not changed or linked."; primary "Approve & publish", secondary "Save as draft", danger "Reject"; the `Notice` "Published in catalog: {name}." / "Saved as a draft: {name}." with its link; the Reject dialog (title "Reject this suggestion?", the optional `TextArea` "Reason (optional)" with the help "The person sees it with "Not accepted".", danger "Reject", secondary "Cancel"); the "Decided" section with a `DataTable` (Habit, From, Sent, Decision, Decided, Reason; `scope="col"`), the decision as a Tag with its word; the two EmptyStates "No suggestions waiting" and "No decided suggestions". Replace "creates an unpublished catalog habit" with "creates a Draft catalog habit"
- [X] T011 Update `design/pages.md` (a "Slice 10" section) and `design/README.md` with the slice-10 structure of the custom-habit surfaces, the SuggestDialog, the Admin Tabs, the Suggestions page, the name help and the Privacy page (after T003 to T010). Copy every changed file of `design/css/` byte for byte to `src/HT.Ui/wwwroot/css/` (record "none" if none changed). Run `DesignSyncTests` (`tests/HT.UiTests/DesignSyncTests.cs`)

### Domain (`src/HT.Domain/Suggestions/`, a new namespace; research R-02)

- [X] T012 [P] Create `HabitSuggestionId.cs`, `SuggestionMessage.cs` and `RejectReason.cs` in `src/HT.Domain/Suggestions/` as data-model.md gives them (FR-002, FR-012): `HabitSuggestionId(Guid Value)` as a readonly record struct like `src/HT.Domain/Habits/HabitId.cs`; `SuggestionMessage` and `RejectReason` as readonly record structs with `MaxLength = 500`, `string Value` and `static bool TryCreate(string? text, out T? value, out bool tooLong)`, following `AccountName.TryCreate`'s shape (`src/HT.Domain/Accounts/`): `text?.Trim()`; null or empty after trimming → `true` with `value` null; more than 500 UTF-16 code units → `false` with `tooLong` true; otherwise `true` with the trimmed text, line breaks inside kept
- [X] T013 [P] Create `HabitSuggestionDecision.cs` (`Published`, `SavedAsDraft`, `Rejected`), `HabitSuggestionState.cs` (`Waiting`, `Published`, `SavedAsDraft`, `Rejected`) and `HabitSuggestionStatusKind.cs` (`Suggested`, `PublishedInCatalog`, `Accepted`, `NotAccepted`) in `src/HT.Domain/Suggestions/` (FR-006, data-model.md)
- [X] T014 Create `HabitSuggestionFact.cs` and `HabitSuggestionStatus.cs` in `src/HT.Domain/Suggestions/` (after T013; FR-006, D-3, research R-02): `HabitSuggestionFact(HabitSuggestionState State, DateTimeOffset? DecidedAt, long? DecidedOrder, string? Reason)` as a readonly record struct whose constructor throws `ArgumentException` for a decided state without `DecidedAt` and `DecidedOrder`, a `Waiting` state with either, or a reason on a state other than `Rejected`, naming no value; `HabitSuggestionStatus(HabitSuggestionStatusKind Kind, string? Reason)` as a sealed record with `static HabitSuggestionStatus? Of(IReadOnlyList<HabitSuggestionFact> suggestions)`: empty → null; any `Waiting` → `Suggested`; otherwise the latest decided fact by `DecidedAt`, then `DecidedOrder` (both largest wins), mapped `Published` → `PublishedInCatalog`, `SavedAsDraft` → `Accepted`, `Rejected` → `NotAccepted` with its reason. The order of the input list does not matter
- [X] T015 Add `public HabitSuggestionStatus? Suggestion { get; init; }` to `src/HT.Domain/Habits/CustomHabit.cs` (after T014; R-02, R-05), with a doc comment: set only by the owner-scoped reads; the constructor is unchanged

### Domain tests (constitution II; research R-10)

- [X] T016 [P] Write `tests/HT.UnitTests/Domain/Suggestions/SuggestionMessageTests.cs` and `RejectReasonTests.cs` (after T012; FR-002, FR-012, US1-AS2, AS3, US3-AS7, Edge Cases): null, empty, blank and spaces-only give no value; "  Many of my friends try this.  " gives the trimmed text; 500 code units after trimming accepted, 501 refused with `tooLong`; 501 with surrounding spaces that trim to 500 accepted; a surrogate pair counts as two units; a text with line breaks inside keeps them, trimmed at the ends only
- [X] T017 [P] Write `tests/HT.UnitTests/Domain/Suggestions/HabitSuggestionStatusTests.cs` (after T014; FR-006, D-3, AC-056): the empty list gives null; one waiting gives `Suggested`; a waiting one wins over decided ones in any list position; one each of Published, SavedAsDraft and Rejected (with and without a reason) gives `PublishedInCatalog`, `Accepted`, `NotAccepted` with the reason or null; the latest `DecidedAt` wins, given in both orders; equal `DecidedAt` decided by the larger `DecidedOrder`, in both orders; `HabitSuggestionFact`'s three throws
- [X] T018 Add the Domain rows to `tests/HT.ArchitectureTests/PublicSurfaceTests.cs` (after T012 to T015; R-10): every new public type of `HT.Domain.Suggestions` joins the rows that check for no NodaTime type in their signatures. Add `"HT.Domain.Suggestions"` to the per-namespace rules of `tests/HT.ArchitectureTests/DomainDependencyTests.cs` and `ClockReadTests.cs` that slices 5 to 9 extended (read how `"HT.Domain.Community"` was added), so the namespace depends only on `HT.Domain` and `System` and may not read the clock, a time zone or a culture (constitution II). If a rule fails because the namespace really needs a forbidden type, stop and ask the owner rather than widening the rule

**Checkpoint (Domain)**: the full suite passes, every existing test unchanged. Commit.

### Storage (`HT.Application.Suggestions` port, `HT.Persistence`; research R-01, R-04)

- [X] T019 Create `src/HT.Application/Suggestions/IHabitSuggestionStore.cs`, `HabitSuggestionRecord.cs`, `SuggestWriteOutcome.cs`, `DecideOutcome.cs`, `DecideResult.cs` and `SuggestionDecisionCommand.cs` as contracts/application-api.md "Port `IHabitSuggestionStore`" and data-model.md "Store contract types" give them (after T012 to T014; R-04), each member with a doc comment stating its scope: `TrySuggestAsync` acts only on the given owner's custom habit; `ListWaitingAsync`, `FindWaitingAsync`, `ListDecidedAsync` and `TryDecideAsync` are ADR 0031's cross-sender members, and what they carry and do not carry (R-07). `SuggestionDecisionCommand` has static factories `Publish(definition, goals)`, `SaveAsDraft(definition, goals)` and `Reject(reason)` that make an inconsistent command unwritable; record the factories in data-model.md. Lands in one commit with T020 to T025
- [X] T020 Create `tests/HT.UnitTests/Fakes/FakeHabitSuggestionStore.cs` (after T019), following `FakeCommunityStore.cs`: constructed over a `FakeCustomHabitStore`, whose habits it copies at `TrySuggestAsync` (`NotFound` for another owner's or an unknown habit, `AlreadyWaiting` while one waits); direct seeding of waiting and decided suggestions with any dates, states, senders and orders (a seeded sender per owner, for the review reads); `ListWaitingAsync` and `ListDecidedAsync` in the store's orders; `FindWaitingAsync`; `TryDecideAsync` (`NotWaiting` when decided or unknown, a configurable `NameTaken` for the next call, `Decided` with a new catalog `HabitId` for Published and SavedAsDraft, recording each command and decision instant); call counts per member and the list of owners `TrySuggestAsync` was called with, so access tests can prove a refusal made no store call; a hook that runs once at the start of the next `TrySuggestAsync` or `TryDecideAsync` (for example `Action? BeforeNextWrite`), so unit tests can stage "deleted in between" and "decided in between". Change `tests/HT.UnitTests/Fakes/FakeCustomHabitStore.cs` so that its `ListAsync` and `FindAsync` set `CustomHabit.Suggestion` with `HabitSuggestionStatus.Of` over the facts of an attached suggestion store, and its `DeleteAsync` (when not refused by goals) removes the waiting suggestion and clears the habit of the decided ones; with no suggestion store attached it behaves exactly as before
- [X] T021 [P] Create `src/HT.Persistence/Suggestions/HabitSuggestionRow.cs` (internal) and change `src/HT.Persistence/HtDbContext.cs` exactly as data-model.md "Tables" gives them (after T013; R-01): the table `HabitSuggestions` with the copy's column types taken from `CustomHabits`' configuration, enums as strings, `Id` `ValueGeneratedNever`; the sequence `HabitSuggestionOrder` (`bigint`, start 1, increment 1); `OwnerId` FK to `AspNetUsers` with cascade; `CustomHabitId` nullable FK to `CustomHabits` with `DeleteBehavior.NoAction`; the indexes `IX_HabitSuggestions_CustomHabitId_Waiting` (unique, filtered `[State] = 'Waiting'`), `IX_HabitSuggestions_State_SentOrder` and `IX_HabitSuggestions_OwnerId_CustomHabitId`. Add the migration with `dotnet ef migrations add HabitSuggestions --project src/HT.Persistence`. Read the generated `Up` and `Down` (`Down` drops the table, then the sequence) and check that `HtDbContextModelSnapshot.cs` changed only by these. Leave the `CA1861` hints in the migration code (`CLAUDE.md`)
- [X] T022 [P] Add the internal `InsertAsync(HtDbContext db, HabitId id, HabitDefinition definition, SuggestedStartingGoals goals, CatalogHabitState state, CancellationToken ct)` to `src/HT.Persistence/Habits/CatalogHabitStore.cs` (R-04, R-09): it adds the catalog habit row with its name key and its suggested starting goals in the given state, without saving or opening a transaction, and `CreateAsync` uses it with `Draft`, so its results and refusals stay exactly as they are (`CatalogHabitStoreTests` and `CatalogAdministrationTests` pass unchanged). Read `CreateAsync` and `HabitMapping` first
- [X] T023 Create `src/HT.Persistence/Suggestions/HabitSuggestionStore.cs`, an `internal sealed` class implementing `IHabitSuggestionStore` (after T019, T021, T022; R-04, contracts/application-api.md "Port"):
  - `TrySuggestAsync`: one transaction with the conditional `INSERT INTO HabitSuggestions … SELECT <the five columns> FROM CustomHabits WITH (UPDLOCK, HOLDLOCK) WHERE Id = @habit AND OwnerId = @owner`, a new `Id`, `State = 'Waiting'`, `SentOrder = NEXT VALUE FOR HabitSuggestionOrder`; 0 rows → `NotFound`; a violation of `IX_HabitSuggestions_CustomHabitId_Waiting` (through `HabitMapping`'s `SqlException` overload that names the index) → `AlreadyWaiting`;
  - `ListWaitingAsync`: one statement, `WHERE State = 'Waiting' ORDER BY SentAt, SentOrder`, `Sender` null;
  - `FindWaitingAsync` and `ListDecidedAsync` (`ORDER BY DecidedAt DESC, DecidedOrder DESC`): one statement each, joined to `AspNetUsers` on `OwnerId` for `COALESCE(NULLIF(Name, ''), UserName)` only;
  - `TryDecideAsync`: one transaction, taking its locks in the same order as the custom habit's delete (T024), custom habit row first, so a decision racing a delete waits instead of deadlocking (critic-tasks-pass-1 MINOR-4): read the suggestion's `CustomHabitId` without a lock; when it is not null, `SELECT 1 FROM CustomHabits WITH (UPDLOCK, HOLDLOCK) WHERE Id = @habit`; then `SELECT … FROM HabitSuggestions WITH (UPDLOCK, HOLDLOCK) WHERE Id = @id AND State = 'Waiting'` (none → `NotWaiting`, also when the delete removed it meanwhile; a `CustomHabitId` changed since the first read → read again from the start, at most once, else `NotWaiting`); for Published and SavedAsDraft `CatalogHabitStore.InsertAsync` with `Published` or `Draft` and save (a violation of `IX_CatalogHabits_NameKey` → `NameTaken`, rolled back); then `UPDATE … SET State, DecidedAt, DecidedOrder = NEXT VALUE FOR HabitSuggestionOrder, Reason`; commit; `Decided` with the catalog habit's id or null;
  - the mapping checks on read that `State`, `DecidedAt`, `DecidedOrder` and `Reason` agree (data-model.md), each failure a fault naming no value. Every write is wrapped as `CustomHabitStore.WriteAsync` is: a SQL fault becomes `InvalidOperationException("Saving a habit suggestion failed (SQL error N).")`. Select only the record's columns: no `OwnerId`, `CustomHabitId` or other account column leaves the store
- [X] T024 Change the internal reads and delete of `src/HT.Persistence/Habits/CustomHabitStore.cs` (after T021; FR-005, FR-006, R-04): `ListAsync` and `FindAsync` read, in one more statement scoped `WHERE OwnerId = @owner` (and the habit's id for `FindAsync`), the owner's suggestion facts (`CustomHabitId`, `State`, `DecidedAt`, `DecidedOrder`, `Reason`), and set each `CustomHabit.Suggestion` with `HabitSuggestionStatus.Of`; `DeleteAsync` today has no separate goal check: its one `DELETE FROM [CustomHabits] … AND NOT EXISTS (SELECT 1 FROM [Goals] WITH (UPDLOCK, HOLDLOCK) …)` is the check, and the transaction commits with 0 rows as `UsedByGoals` (`CustomHabitStore.cs` near lines 96 to 121). Keep its `UPDLOCK, HOLDLOCK` read of the habit row first, then add, in the same transaction: a goal check `SELECT 1 FROM [Goals] WITH (UPDLOCK, HOLDLOCK) WHERE [CustomHabitId] = @id` (a row → roll back, `UsedByGoals`, nothing changed); `DELETE FROM HabitSuggestions WHERE OwnerId = @owner AND CustomHabitId = @id AND State = 'Waiting'` and `UPDATE HabitSuggestions SET CustomHabitId = NULL WHERE OwnerId = @owner AND CustomHabitId = @id` (with `OwnerId` so both seek `IX_HabitSuggestions_OwnerId_CustomHabitId`, no scan); then the existing `DELETE` with its `NOT EXISTS` kept as the backstop. Update the method's doc comment to the new order. A refused delete (`UsedByGoals`) leaves every suggestion as it is. Every existing result stays the same (`CustomHabitStoreTests` and `CustomHabitRaceTests` pass unchanged)
- [X] T025 In the same commit as T019 to T024: register `IHabitSuggestionStore` → `HabitSuggestionStore` in `src/HT.Persistence/PersistenceServiceCollectionExtensions.cs`; add `OnlyTheSuggestionServicesMayDependOnTheHabitSuggestionStorePort` to `tests/HT.ArchitectureTests/ApplicationDependencyTests.cs`, as `OnlyTheCommunityServiceMayDependOnTheCommunityStorePort` does, naming `HabitSuggestionService` and `SuggestionReviewService` and letting the port's own contract types in its namespace through only where the rule needs them; add `NoUiTypeMayDependOnTheHabitSuggestionStorePort` to `tests/HT.ArchitectureTests/UiDependencyTests.cs`, its `Because` naming ADR 0031; add `TheHabitSuggestionStoreIsInternal` to `tests/HT.ArchitectureTests/PersistenceDependencyTests.cs`, shaped like `TheCommunityStoreIsInternal`; in `tests/HT.ArchitectureTests/UseCaseParameterTests.cs`, require the owner first on `TrySuggestAsync` and allow `ListWaitingAsync`, `FindWaitingAsync`, `ListDecidedAsync` and `TryDecideAsync` their missing owner as the named exception of ADR 0031 (plan Complexity Tracking), with that reason in the test; add the new public types to `tests/HT.ArchitectureTests/PublicSurfaceTests.cs`. Check every place with `grep -n "ICommunityStore\|CommunityStore" tests/HT.ArchitectureTests/*.cs`
- [X] T026 [P] Write `tests/HT.IntegrationTests/Suggestions/HabitSuggestionsMigrationTests.cs` on `MigrationDatabaseFixture` (after T021; R-10, plan "Risks"): migrate to the migration before `HabitSuggestions`, write a slice 9 account with custom habits, a catalog habit and a demo account, then migrate: the table, the sequence and the three indexes exist (the filtered unique one with its filter), the existing rows read back unchanged, and deleting a custom habit of the old data still works; follow `tests/HT.IntegrationTests/Community/CommunityMigrationTests.cs`
- [X] T027 [P] Write `tests/HT.IntegrationTests/Suggestions/HabitSuggestionStoreTests.cs` on `HT-IT` (after T025; FR-001, FR-005, FR-010, FR-011, FR-017, R-04, with prefixed names): `TrySuggestAsync` copies the five fields as they are at the insert, with the message and date; another owner's habit and a catalog habit's id give `NotFound`; a second while one waits gives `AlreadyWaiting`; `ListWaitingAsync` orders by `SentAt`, then the order stored (two with the same `SentAt`, in both write orders); `FindWaitingAsync` gives the sender's name, the email for an account without a name and for a name of "" stored directly, and the new name after a rename (AC-016); the three decisions set the state, dates and reason, Published and SavedAsDraft insert a catalog habit in that state with the command's suggested starting goals, Rejected none; five suggested starting goals of different kinds (yes/no, count, duration, fixed days, times per week), the third marked, read back from the catalog habit in their order with the mark on the third (AC-035); `ListDecidedAsync` orders latest decision first, equal `DecidedAt` by the later decision first; `NameTaken` on a taken name key (ignoring case) rolls back and the suggestion stays waiting; deciding a decided or unknown id gives `NotWaiting`; the owner's `CustomHabitStore` reads give the four states and none; deleting a habit with a waiting suggestion removes that row (gone from both lists), deleting one with decided suggestions keeps them in the history with the copied fields; a delete refused by goals leaves its suggestions unchanged; a habit whose suggestion was decided can be suggested again

**Checkpoint (storage)**: the full suite passes; the migration applies on every test database. Commit.

### Application: texts, views and results (research R-06, R-07)

- [X] T028 [P] Create `src/HT.Application/Suggestions/SuggestionTexts.cs` (public static) with every text of contracts/application-api.md "Texts" and contracts/host.md "Shared texts", word for word, in the style of `src/HT.Application/Community/CommunityTexts.cs` (R-06): the four refusals, the four state words (`StatusText(HabitSuggestionStatusKind)` and `DecisionText(HabitSuggestionDecision)`, each throwing for an undefined value), the action and its accessible name `SuggestActionName(name)`, the dialog's title, subtitle `DialogSubtitle(name)`, privacy text, label and buttons, the custom habit page's `PrivacyLine`, the Suggestions tab and page texts (`QueueHeading`, `SuggestedOn(DateOnly)` "suggested {d MMM}", `QueueMeta(category, intent, date)`, `ReviewHeading`, `From(sender, DateOnly)` "from {sender} · {d MMM}", `Independence`, the three action labels, `RejectTitle`, `ReasonLabel`, `ReasonHelp`, `PublishedNotice(name)`, `SavedAsDraftNotice(name)`, `NoSuggestionsWaiting`, `DecidedHeading`, `NoDecidedSuggestions`, the six Decided column headers). Dates go through `DateTexts.DayMonth`; category and intent words are the enum names, as the existing pages render them (`Category.ToString()`, `Intent.ToString()`, for example `CustomHabits.razor` near line 40; `HabitTexts` holds only field refusals, so no word text exists to reuse). Record every member name in contracts/host.md "Shared texts"
- [X] T029 [P] Write `tests/HT.UnitTests/Application/Suggestions/SuggestionTextsTests.cs` (after T028): every constant equals the spec's or contracts' literal text; `StatusText` and `DecisionText` for each value and the throw; `SuggestActionName("Cold shower")` is "Suggest Cold shower for catalog"; `From("Demo Hana", 2026-10-29)` is "from Demo Hana · 29 Oct"; `SuggestedOn` and `QueueMeta` under a non-invariant current culture stay the same
- [X] T030 Create the views and results in `src/HT.Application/Suggestions/` as data-model.md "Views" and "Results" give them (after T013, T028; R-07, ADR 0005): `SuggestionQueueEntry`, `WaitingSuggestion`, `DecidedSuggestion` (sealed records with exactly the listed members); `SuggestResult`, `SuggestionQueueResult`, `WaitingSuggestionResult`, `SuggestionDecisionResult` (with `Position` and `CatalogHabitId`), `SuggestionRejectResult`, `SuggestionHistoryResult` and their outcome enums, following `src/HT.Application/Habits/CustomHabitResults.cs` and `CatalogAdministrationResults.cs` (private constructors, internal factories, `Message` on every result, data only on success). `SuggestionDecisionOutcome` repeats `CatalogHabitCreateOutcome`'s field members by the same names, so `CatalogFieldProblem.As<SuggestionDecisionOutcome>()` maps them. Record the outcome enums' names in data-model.md "Results" if they differ from what it lists
- [X] T031 [P] Write `tests/HT.ArchitectureTests/SuggestionViewMemberTests.cs` (after T030; R-07, R-10, FR-022): by reflection, `SuggestionQueueEntry`, `WaitingSuggestion` and `DecidedSuggestion` have exactly data-model.md's public members with their types, and no member of any result type in `HT.Application.Suggestions` has a type of `AccountId`, `HabitId` (except `SuggestionDecisionResult.CatalogHabitId` and the port's `DecideResult.CatalogHabit`, both the new catalog habit's id for the administrator, never the custom habit's), a goal, record, note, figure or community type; add the new public Application types to `tests/HT.ArchitectureTests/PublicSurfaceTests.cs`
- [X] T032 Create `src/HT.Application/Habits/HabitSuggestionStatusView.cs` (`HabitSuggestionStatusKind Kind`, `string Text`, `string? Reason`) and add `public HabitSuggestionStatusView? Suggestion { get; init; }` to `CustomHabitView` (after T014, T028; FR-006, R-05), with an internal `From(HabitSuggestionStatus?)` that takes the text from `SuggestionTexts.StatusText`. Add it to `PublicSurfaceTests.cs`

**Checkpoint (Phase 2)**: the full suite passes. Commit.

---

## Phase 3: User Story 1 - Suggest a custom habit (Priority: P1) 🎯 MVP

**Goal**: a registered user suggests one of their custom habits with an optional message; the custom habit then
shows its suggestion state on "My custom habits", the custom habit page and the Profile's "Custom habits" tab
(FR-001 to FR-007, HP-001 to HP-003).

**Independent Test**: a registered user suggests one of their custom habits and reads it back with its suggestion
state "Suggested"; the custom habit itself is unchanged.

### Implementation for User Story 1

- [X] T033 [US1] Create `src/HT.Application/Suggestions/HabitSuggestionService.cs` with the constructor `HabitSuggestionService(IHabitSuggestionStore suggestions, ICustomHabitStore customHabits, TimeProvider clock)` and `SuggestAsync` exactly as contracts/application-api.md gives it (after T020, T025, T030; FR-001 to FR-007, R-06): no account id → `NotSignedIn`; role not registered user → `NotForAdministrators`; `ICustomHabitStore.FindAsync(owner, customHabit)` null → `NotFound`; `SuggestionMessage.TryCreate` too long → `MessageTooLong`; then `TrySuggestAsync(owner, customHabit, message, now)`, `NotFound` → `NotFound`, `AlreadyWaiting` → `AlreadyWaiting`, `Sent` → `Sent`. Follow `CustomHabitService`'s access order and texts. The clock is read once per call
- [X] T034 [US1] Fill `CustomHabitView.Suggestion` in `ListAsync` and `GetAsync` of `src/HT.Application/Habits/CustomHabitService.cs` from `CustomHabit.Suggestion` (after T024, T032; FR-006, R-05). The constructor and every other member stay unchanged
- [X] T035 [US1] In the same commit as T033: register `HabitSuggestionService` in `src/HT.Application/ApplicationServiceCollectionExtensions.cs`; register `HabitSuggestionService` and `FakeHabitSuggestionStore` (with `TryAdd`, attached to the page services' `FakeCustomHabitStore`, reaching the fake the way `PageServices` reaches `FakeCommunityStore`) in `tests/HT.UiTests/Components/Pages/PageServices.cs`; in `tests/HT.ArchitectureTests/UseCaseParameterTests.cs`, require the acting user first on `SuggestAsync`; add `HabitSuggestionService` to `PublicSurfaceTests.cs`

### Tests for User Story 1

- [X] T036 [P] [US1] Write `tests/HT.UnitTests/Application/Suggestions/SuggestTests.cs` (after T035; FR-001 to FR-007, US1-AS1 to AS8, SC-003, AC-011): every outcome with its literal text; the check order of FR-007, each step against the next (an administrator with an unknown id and a 501-character message gets `NotForAdministrators`; another user's habit with a 501-character message gets `NotFound`; a 501-character message on a waiting habit gets `MessageTooLong`); no store call on any refusal before step 5, and only the acting user's id reaches the stores; another user's habit, a catalog habit's id and an unknown id give `NotFound`; no message, "" and spaces only send no message; 500 sent, 501 refused; a message is stored trimmed; the date sent is the clock's instant; the habit deleted in between gives `NotFound` and decided-and-waiting-again gives `AlreadyWaiting` (the fake's hook); the custom habit's fields and `GoalCount` are unchanged after `Sent`
- [X] T037 [P] [US1] Write `tests/HT.UnitTests/Application/Habits/CustomHabitSuggestionStateTests.cs` (after T034; FR-006, US1-AS5, AS6, D-3): `ListAsync` and `GetAsync` give no state for a never-suggested habit, "Suggested" for a waiting one, "Published in catalog", "Accepted" and "Not accepted" (with "Too close to Swimming." and with no reason) for the latest decision, "Suggested" again after a new suggestion; another user's habits never carry the acting user's states; an administrator still gets "Custom habits are for registered users." from every custom-habit use case (US4-AS4)
- [X] T038 [P] [US1] Write `tests/HT.IntegrationTests/Suggestions/SuggestTests.cs` on `HT-IT` (after T035; FR-001 to FR-006, US1-AS1 to AS8, US2-AS4, US2-AS5, Edge Cases, with prefixed names): suggest "Cold shower" (Body, Build, `droplet`, its description) with "Many of my friends try this." and read it back "Suggested" with its fields unchanged; a habit used by a goal can be suggested and the goal stays on it (FR-004); editing the habit after sending leaves the queued copy as sent; deleting the habit while waiting removes it from the queue and the history; a decided suggestion is suggested again with the current fields and shows "Suggested"; an administrator and an anonymous visitor are refused; a message with line breaks inside is kept
- [X] T039 [P] [US1] Write `tests/HT.IntegrationTests/Suggestions/SuggestRaceTests.cs` on `HT-IT` (after T035; HP-010, research R-04): two `SuggestAsync` calls on the same custom habit started together from two scopes (`Task.WhenAll`), repeated 20 times with fresh habits, leave exactly one waiting suggestion and give the other "This custom habit is already waiting for review."; a suggest racing the habit's delete leaves either the habit deleted with no waiting suggestion or the suggestion waiting and the delete done after it removing it, never an orphan waiting row with a null `CustomHabitId` (checked with `Sql.cs`'s direct query)

### Pages for User Story 1 (research R-11, contracts/host.md "Custom-habit surfaces")

- [X] T040 [P] [US1] Create `src/HT.Ui/Components/Suggestions/SuggestionStateTag.razor` (after T032; HP-001): given a `HabitSuggestionStatusView?`, nothing for null, otherwise a `Tag` with its `Text` and, under "Not accepted", the reason in `.ht-muted` when there is one; never colour alone
- [X] T041 [P] [US1] Create `src/HT.Ui/Components/Suggestions/SuggestDialog.razor` over `HtDialog` and `TextArea` (after T035; HP-002, T003's design): parameters for the habit's id and name and an `OnSent` callback; it calls `HabitSuggestionService.SuggestAsync` with the signed-in acting user; `MessageTooLong` under the field (`aria-invalid`, `aria-describedby`); `AlreadyWaiting` and `NotFound` as a `Notice` in the dialog; `Sent` closes it and raises `OnSent`; focus to the TextArea on open, Esc and × close it, focus back to the opening action
- [X] T042 [US1] Change `src/HT.Ui/Components/Shared/HabitCard.razor` and `src/HT.Ui/Components/Pages/CustomHabits.razor` (after T040, T041; HP-001, SC-001): each custom-habit card shows `SuggestionStateTag` after the "Private" Tag and the ghost action "Suggest for catalog" (accessible name `SuggestionTexts.SuggestActionName(name)`) when the state is not "Suggested", which opens the `SuggestDialog`; on `Sent` the list reloads and focus goes to that habit's Tag. Add `HabitCard` parameters only as T004's design needs, keeping its other uses unchanged
- [X] T043 [US1] Change `src/HT.Ui/Components/Pages/CustomHabit.razor` (after T040, T041; HP-001, HP-003): the Tag and the action beside the heading, the dialog opened by the action and by `?suggest=1` (once, after the habit loads, only when the action is shown); on `Sent` the page reloads its habit. The privacy card is not in `CustomHabit.razor` but in `src/HT.Ui/Components/Habits/CustomHabitForm.razor` (near lines 23 to 27), which both `/custom-habits/new` and `/custom-habits/{id}` render: add `SuggestionTexts.PrivacyLine` as the card's third line on both pages, as `design/pages/PageCustomHabit.html` shows it on the New page (near line 27), so the user learns what a suggestion sends before creating the habit; T005 states that the line is on both pages. Change the Profile's "Custom habits" tab in `src/HT.Ui/Components/Pages/Profile.razor` (static SSR): each row's `SuggestionStateTag` and, when not "Suggested", the ghost link "Suggest for catalog" to `/custom-habits/{id}?suggest=1` with the same accessible name
- [X] T044 [P] [US1] Write bUnit tests (after T042, T043; HP-001 to HP-003): `tests/HT.UiTests/Components/Suggestions/SuggestionStateTagTests.cs` (the four words, the reason, null); `SuggestDialogTests.cs` (title, subtitle, privacy text, label, buttons, focus on open, Esc, ×, focus return, the refusal under the field with `aria-invalid` and `aria-describedby`, the two Notices, `OnSent`); `CustomHabitsPageTests.cs` and `CustomHabitPageTests.cs` (the Tag in each state, the action with its accessible name present except while "Suggested", the privacy line on the edit page and the New page, `?suggest=1` opening the dialog once); **SC-001**: on `CustomHabits` render, press "Suggest for catalog" on a card, press "Send suggestion", and assert the card then shows "Suggested" with no action, counting exactly 2 actions from the first render (as `GoalDetailPageTests` counts slice 8's SC-001); the same flow on the edit page; change `HabitComponentTests.cs` near line 143 (a change on purpose: the card now offers "Suggest for catalog" for a custom habit, and still none for a catalog habit), `CustomHabitsPageTests.cs` near line 71 (`DoesNotContain("Suggest")` becomes the action's presence) and `CustomHabitPageTests.cs`'s New-page test near lines 114 to 118 (the card's three lines; `DoesNotContain("Suggest")` narrowed to the absent action)
- [X] T045 [US1] Write host tests in `tests/HT.UiTests/Host/CustomHabitHostTests.cs` and `ProfilePageTests.cs` (after T043; HP-001, HP-006), by GET only (Conventions, "Clicks are bUnit's"): for a habit suggested through the use case, the prerendered `/custom-habits` and `/custom-habits/{id}` show the Tag "Suggested" and no action, and a never-suggested habit shows the action with its accessible name; the Profile "Custom habits" tab shows the Tag and the link to `/custom-habits/{id}?suggest=1` (its existing tab tests change on purpose); an anonymous visitor on `/custom-habits/{id}?suggest=1` is sent to sign in. SC-001's action count is T044's

**Checkpoint**: the full suite passes; a registered user can suggest a custom habit and see its state. Commit.

---

## Phase 4: User Story 2 - Review the suggestion queue (Priority: P1)

**Goal**: an administrator sees the waiting suggestions oldest first, reads one with its sender, and sees the
"Decided" history, on `/admin/suggestions` behind the new Admin Tabs (FR-010, FR-011, FR-017, HP-004 to HP-006).

**Independent Test**: two users suggest custom habits at different times; the administrator's queue lists both,
oldest first, each with its fields, message and date, and with no private data.

### Implementation for User Story 2

- [X] T046 [US2] Create `src/HT.Application/Suggestions/SuggestionReviewService.cs` with the constructor `SuggestionReviewService(IHabitSuggestionStore suggestions, ICatalogHabitStore catalog, IAccountStore accounts, TimeProvider clock, InstallationTimeZone defaultZone)` and `ListQueueAsync`, `GetWaitingAsync` and `ListHistoryAsync` exactly as contracts/application-api.md gives them (after T020, T025, T030; FR-010, FR-011, FR-016, FR-017, R-06, R-11): no account id → `NotSignedIn`; role not administrator → `NotAdministrator` with `CatalogTexts.NotAdministrator`; then `IAccountStore.FindByIdAsync` of the acting administrator (none → `NotSignedIn`) for its zone; map each `HabitSuggestionRecord` to its view with `SentOn` and `DecidedOn` in that zone and `DecisionText` from `SuggestionTexts`; `GetWaitingAsync` null → `NotWaiting`; `Count` is the number of entries. Follow `ProfileService`'s zone read. The clock is read once per call where a date is needed
- [X] T047 [US2] In the same commit as T046: register `SuggestionReviewService` in `src/HT.Application/ApplicationServiceCollectionExtensions.cs` and in `tests/HT.UiTests/Components/Pages/PageServices.cs`; in `UseCaseParameterTests.cs`, require the acting user first on every member of `SuggestionReviewService` and forbid an `AccountId` parameter on all of them; add it to `PublicSurfaceTests.cs`

### Tests for User Story 2

- [X] T048 [P] [US2] Write `tests/HT.UnitTests/Application/Suggestions/SuggestionQueueTests.cs` (after T047; FR-010, FR-011, FR-016, FR-017, US2-AS1 to AS3, AS6, AS7, AS9, AS11, SC-003): the queue oldest first (09:00 before 10:00 on 1 December, and two with the same `SentAt` by the order stored), with each one's fields, message (or none), `SentAt` and `Count`; `GetWaitingAsync` with the sender's name or email and `NotWaiting` for an unknown and a decided id; the history latest decision first (4, 3, 2 December, and equal `DecidedAt` by the later decision), with `DecisionText` "Published in catalog", "Accepted", "Not accepted" and the reason; `SentOn` and `DecidedOn` in the administrator's stored zone (Pacific/Auckland: 2 December for `2026-12-01T12:00:00Z`) and in the default zone without one; a registered user gets "Only administrators can manage the catalog." and an anonymous visitor "You are not signed in." from all three members with no store call; the acting administrator's account removed gives "You are not signed in."; `IAccountStore` is called only with the acting administrator's id
- [X] T049 [P] [US2] Write `tests/HT.IntegrationTests/Suggestions/SuggestionQueueTests.cs` on `HT-IT` (after T047; US2-AS1 to AS7, AS9 to AS11, D-1, D-4, with prefixed names and inclusion checks): two users' suggestions at 09:00 and 10:00 listed in that relative order; the read gives the sender's name, the email without a name, and the current name after a rename; the copy as sent after an edit; a deleted-while-waiting suggestion in neither list; decisions seeded through the port's `TryDecideAsync` at 2, 3 and 4 December listed 4, 3, 2 in the history with sender, message, both dates, decision and reason; a decided suggestion whose habit is deleted later still listed unchanged; a registered user and an anonymous visitor refused by all three members. A reset-database case on `HT-IT-SEED` checks `Count` exactly

### Pages for User Story 2 (research R-11, contracts/host.md "Admin Tabs", "Suggestions page")

- [X] T050 [P] [US2] Create `src/HT.Ui/Components/Suggestions/AdminTabs.razor` over the existing `Tabs` (after T047; HP-004): link Tabs "Catalog" (`/admin`, the catalog count) and "Suggestions" (`/admin/suggestions`, `ListQueueAsync`'s `Count`), the current one and both counts as parameters, so the component calls nothing; no "Feedback" or "Accounts". Add it to `src/HT.Ui/Components/Pages/Admin.razor` under the neutral privacy Notice, with the catalog count from its existing list call (`_total`, `CatalogAdministrationService.ListAsync`'s `Total`) and the waiting count from one `ListQueueAsync` call; "+ New catalog habit" moves from `.ht-page-head` onto the Catalog tab's panel
- [X] T051 [US2] Create `src/HT.Ui/Components/Pages/AdminSuggestions.razor` (`/admin/suggestions`, `[Authorize]`, Interactive Server) (after T050; HP-005, HP-006): `ListQueueAsync` with the signed-in acting user (`NotAdministrator` → `Navigation.NotFound()`, as `/admin` does; the use case's text is not shown); the Tabs with "Suggestions" current, the waiting count from `ListQueueAsync` and the catalog count from one `CatalogAdministrationService.ListAsync` call with no search (its `Total`). That is a fourth call: plan.md "Performance Goals" names three, for the suggestion reads; these tasks read it as three suggestion calls plus the Tabs' catalog count, which host.md "Admin Tabs" requires on both pages (critic-tasks-pass-1 MINOR-3). The queue "Waiting for review · oldest first" as `ht-select-row` links to `/admin/suggestions?suggestion={id}`, the current one `aria-current="true"` (the parameter's when it names a waiting suggestion, else the oldest); for the current entry `GetWaitingAsync`: "Review suggestion", `SuggestionTexts.From(sender, SentOn)` and the message as `ht-quote`; the EmptyState "No suggestions waiting"; below, "Decided" with a `DataTable` from `ListHistoryAsync` (headers with `scope="col"`, the decision as a `Tag` with its word, the reason in its row) or the EmptyState "No decided suggestions". The review form's fields and actions are US3's (T058)
- [X] T052 [P] [US2] Write bUnit tests (after T051; HP-004, HP-005): `tests/HT.UiTests/Components/Suggestions/AdminTabsTests.cs` (two tabs, links, counts, current tab); `tests/HT.UiTests/Components/Pages/AdminSuggestionsPageTests.cs` (queue order, row texts with `DateTexts.DayMonth`, the highlighted entry with and without the parameter and for a parameter naming no waiting suggestion, the review heading, sender line and quote, the Decided table with its headers, Tags and reasons, both EmptyStates, the Catalog tab's count); change `AdminPageTests.cs`'s `US3_AS20_the_Admin_page_follows_the_slice_2_preview` near lines 80 to 95 (a change on purpose): `Empty(.ht-tabs)` becomes the two tabs, `DoesNotContain("Suggestions")` becomes the Suggestions tab with its count, and "+ New catalog habit" is found on the Catalog tab instead of `.ht-page-head`
- [X] T053 [US2] Write host tests in `tests/HT.UiTests/Host/AdminSuggestionsHostTests.cs` (after T051; HP-004, HP-006), by GET: the administrator's prerendered `/admin` and `/admin/suggestions` show the Tabs "Catalog" and "Suggestions" (their counts are T052's, since the shared database's totals are not the test's own); a registered user on `/admin/suggestions` gets the Not found page that `/admin` shows; an anonymous visitor is sent to sign in; `?suggestion={id}` picks the current entry. `AdminHostTests` makes no assertion about Tabs and does not change

**Checkpoint**: the full suite passes; an administrator can list and read the queue and the history. Commit.

---

## Phase 5: User Story 3 - Approve, save as draft or reject (Priority: P1)

**Goal**: the administrator edits the suggested fields, adds 0 to 5 suggested starting goals, and approves and
publishes, saves as a Draft, or rejects with an optional reason; the new catalog habit is independent of the
suggester (FR-012 to FR-016, HP-005, HP-010).

**Independent Test**: the administrator approves a suggestion with an edited name; a new Published catalog habit with
that name appears in the catalog with no goals, the suggester's custom habit and goal are unchanged, and the
suggestion leaves the queue.

### Implementation for User Story 3

- [X] T054 [US3] Add `ApproveAsync`, `SaveAsDraftAsync` and `RejectAsync` to `src/HT.Application/Suggestions/SuggestionReviewService.cs` exactly as contracts/application-api.md gives them (after T046; FR-012, FR-013, FR-016, R-06): access first; `FindWaitingAsync` null → `NotWaiting`; Approve and Save as draft: `CatalogHabitInputCheck.TryCheck(input, …)` (its outcome through `CatalogFieldProblem.As<SuggestionDecisionOutcome>()`, its text and position), then `ICatalogHabitStore.NameKeyExistsAsync(key, null)` → `NameTaken`; Reject: `RejectReason.TryCreate` too long → `ReasonTooLong`; then `TryDecideAsync` with `SuggestionDecisionCommand.Publish`, `SaveAsDraft` or `Reject` and the clock's instant: `NotWaiting` and `NameTaken` (a lost race) map as steps 3 and 4, `Decided` → `Published` / `SavedAsDraft` with `CatalogHabitId`, or `Rejected`. Read `CatalogAdministrationService.CreateAsync` first and follow it

### Tests for User Story 3

- [X] T055 [P] [US3] Write `tests/HT.UnitTests/Application/Suggestions/SuggestionDecisionTests.cs` (after T054; FR-012, FR-013, FR-016, US3-AS1, AS5 to AS11, AC-040): each of slice 2's field outcomes with its text and, for a suggested starting goal, its position from 1 (an empty name, a 61-character name, a 501-character description, more than 5 suggested starting goals, two and none marked, a yes/no goal with an amount); `NameTaken` ignoring case, before and from the store (a lost race); `NotWaiting` for decided and unknown ids and from the store (decided in between); the reason: none, "" and spaces give no reason, 500 accepted, 501 `ReasonTooLong`; the check order of FR-016 (a registered user with a decided id and a bad field gets `NotAdministrator`; a decided id with a bad field or a 501-character reason gets `NotWaiting`); no `TryDecideAsync` call on any refusal; the command carries the checked definition, the goals (one "once a day" marked) and the state for Approve and Save as draft and only the reason for Reject; the decision instant is the clock's; `CatalogHabitId` set for both and absent for Reject
- [X] T056 [P] [US3] Write `tests/HT.IntegrationTests/Suggestions/SuggestionDecisionTests.cs` on `HT-IT` (after T054; FR-012 to FR-015, US3-AS1 to AS11, SC-004, SC-005, Edge Cases, with prefixed names): approve "Cold shower" as "Cold showers" with one suggested starting goal (Build, yes/no, 1 time per day, marked; text "once a day"): a Published catalog habit with those fields is in the catalog and its details, with no sender and goal count 0; the queue no longer holds it and the history does; the suggester's custom habit reads "Published in catalog" and is unchanged, still private, and their goal on it is unchanged and still on the custom habit; the community figures (bands and the new habit's performance) are the same before and after (ADR 0028); save as draft gives a Draft catalog habit not in the public catalog and "Accepted"; reject with "Too close to Swimming." gives no catalog habit and "Not accepted" with the reason, and without a reason "Not accepted" alone; a taken name (any state, ignoring case) and a failing field leave nothing created and the suggestion waiting; a decided or deleted suggestion gives "This suggestion is not waiting for review."; renaming the custom habit after approval leaves the catalog habit's name, and editing the catalog habit leaves the custom habit (FR-014); deleting the custom habit right after approval keeps the catalog habit and the history row; approving with five suggested starting goals, the third marked, gives the catalog habit those five in order with the mark on the third (AC-035); a Draft made by Save as draft and then published through `CatalogAdministrationService` leaves the suggester's state "Accepted", and a Published one unpublished there leaves "Published in catalog" (FR-006's last sentence, AC-036, AC-037)
- [X] T057 [P] [US3] Write `tests/HT.IntegrationTests/Suggestions/DecisionRaceTests.cs` on `HT-IT` (after T054; HP-010, R-04): two decisions on the same waiting suggestion started together from two scopes (`Task.WhenAll`), repeated 20 times with fresh suggestions and names, for Approve with Approve, Approve with Reject and Save as draft with Approve: exactly one decision is stored, at most one catalog habit with that name exists, and the other call gets "This suggestion is not waiting for review."; a decision racing the custom habit's delete, 20 times, leaves either a decided row with a null `CustomHabitId` or no row and no catalog habit, never a waiting row, and neither call throws: a deadlock (SQL error 1205, surfacing as T023's `InvalidOperationException`) is a failure, which T023's lock order prevents

### Pages for User Story 3

- [X] T058 [US3] Add the review form to `src/HT.Ui/Components/Pages/AdminSuggestions.razor` and create `src/HT.Ui/Components/Suggestions/RejectDialog.razor` (after T051, T054; HP-005, US3-AS12, T010's design): `HabitFieldsEditor` with the icon picker and `SuggestedStartingGoalEditor` with 0 to 5 entries, as `CatalogHabitForm` uses them, starting from the current suggestion's five fields and no suggested starting goal; the independence statement; "Approve & publish", "Save as draft" and danger "Reject"; a field refusal under its field (with the suggested starting goal's position), `NameTaken` under the name; `NotWaiting` as a Notice and the queue reloaded; on `Published` or `SavedAsDraft` a `Notice Role="status"` with `PublishedNotice` / `SavedAsDraftNotice` and a link to `/admin/catalog/{id}`, the queue and history reloaded. `RejectDialog` over `HtDialog` and `TextArea`: title, "Reason (optional)" with its help, danger "Reject", secondary "Cancel"; `ReasonTooLong` under the field; focus to the TextArea on open, Esc and × close it, focus back to "Reject"
- [X] T059 [P] [US3] Write bUnit tests (after T058; HP-005): `tests/HT.UiTests/Components/Suggestions/RejectDialogTests.cs` (texts, focus, Esc, ×, the refusal under the field); in `AdminSuggestionsPageTests.cs` the form's starting values, the independence statement, the three actions, a field refusal with its position, the `NotWaiting` Notice, the success Notices and their links; **SC-002**: rendering the page shows the oldest suggestion as current, and pressing "Approve & publish" with the starting values decides it (2 actions: opening the tab, the button); pressing "Reject" and then "Reject" in the dialog decides another (3 actions); after each the decided suggestion is gone from the queue and first under "Decided" (Conventions, "Clicks are bUnit's")
- [X] T060 [US3] Write host tests in `tests/HT.UiTests/Host/AdminSuggestionsHostTests.cs` (after T058; HP-005), by GET: for two prefixed suggestions of the test's own, after one is decided through the use case, the administrator's prerendered `/admin/suggestions` no longer lists it in the queue and lists it under "Decided" with its Tag, ahead of the test's earlier decided one; `/admin/suggestions?suggestion={id}` of the other shows the form's starting values (its five fields) and the independence statement. No assertion depends on other tests' suggestions (Conventions, "Host tests in the shared HT-UI database"). SC-002's action count is T059's

**Checkpoint**: the full suite passes; the three decisions work through the use cases and the page. Commit.

---

## Phase 6: User Story 4 - Privacy of suggestions (Priority: P1)

**Goal**: only what the dialog lists reaches administrators, nothing reaches the public before a decision creates a
catalog habit, and no other user or visitor sees a suggestion, its state, message or reason (FR-020 to FR-022,
HP-011 to HP-013).

**Independent Test**: the negative tests of SC-003 pass, and no catalog result ever contains a waiting or rejected
suggestion.

### Tests and pages for User Story 4

- [X] T061 [P] [US4] Write `tests/HT.IntegrationTests/Suggestions/SuggestionPrivacyTests.cs` on `HT-IT` (after T054; FR-020 to FR-022, US4-AS1 to AS4, SC-003, SC-005, with prefixed names): a waiting and a rejected suggestion appear in no catalog result (browse, search, details by every id the test knows, Home preview, the administrator's catalog list); user B's custom habits and every use case B can call give nothing of user A's suggestion, state, message or reason; for a sender with a goal on the habit, records with notes, an ending note, a pause reason, community participation with a public display name and an account name, the serialized results of all six review members contain none of the goal's own name, the notes, the reason texts other than the reject reason, the public display name, the custom habit's id or the account's id, and contain the sender's account name only as `Sender`; an administrator calling every custom-habit use case with the suggested habit's id gets "Custom habits are for registered users."
- [X] T062 [P] [US4] Change the name help and the Privacy page (HP-011, HP-012, T006 to T008's design): `NameForm.Help` in `src/HT.Ui/Components/Account/NameForm.razor` becomes "Home uses it to greet you. Administrators see it only on habits you suggest for the catalog."; `src/HT.Ui/Components/Pages/Privacy.razor` adds "The habits you suggest for the catalog, with your message and your account name (or email)." to "What administrators can see", and the "What stays private" sentence "Only you can see them." becomes "Only you can see them, unless you suggest a custom habit for the catalog." (T008's wording); the custom-habit empty state "Only you can see it." stays. Update `RegisterFormTests.cs` near line 136, `Host/ProfilePageTests.cs` near line 170 and `PrivacyTests` (changes on purpose)
- [X] T063 [P] [US4] Write `tests/HT.IntegrationTests/Suggestions/SuggestionLogTests.cs` with `LogCapture` (after T054; HP-013): suggesting, every review member, the store's refusals (`AlreadyWaiting`, `NotWaiting`, `NameTaken`) and a store fault (a suggestion row made inconsistent directly in the table, then read) log no custom-habit name, message, reason or account name, and the fault's exception message names none; follow the existing `LogCapture` tests
- [X] T064 [US4] Write `tests/HT.UiTests/Host/SuggestionPrivacyHostTests.cs` (after T058, T062; HP-006, HP-013, FR-021): user B's `/custom-habits` and `/profile?tab=custom-habits` show nothing of user A's suggestion; an administrator on `/custom-habits` and `/custom-habits/{id}?suggest=1` gets the existing refusal; `/admin/suggestions`' prerendered markup holds no goal name, note or public display name of the sender, all by GET. A fault on the circuit cannot be reached with an `HttpClient` (Conventions, "Clicks are bUnit's"); HP-013's error-page part rests on T063 (no exception message names a value) and the existing `ErrorPagesTests`, which show the error page renders no exception text

**Checkpoint**: the full suite passes; privacy holds across every suggestion use case and page. Commit.

---

## Phase 7: User Story 5 - Demo suggestions (Priority: P3)

**Goal**: an eighth startup step creates `demo16@example.com` to `demo18@example.com` with custom habits in all four
suggestion states, three waiting and three decided suggestions, and the catalog habits "Stretch breaks" (Published)
and "Plant care" (Draft); the smoke check finds them on the hosted demo (FR-030, HP-008, HP-009, ADR 0032).

**Independent Test**: after demo suggestion loading on a reset database, the queue and the history hold exactly
FR-030's demo suggestions, the catalog includes "Stretch breaks" next to the seed catalog, and `demo16` to `demo18`'s
custom habits show all four suggestion states.

### Implementation for User Story 5 (data and port)

- [X] T065 [P] [US5] Create `src/HT.Application/Operator/DemoSuggestions.cs`, `DemoSuggesterAccount.cs`, `DemoSuggestedHabit.cs` and `DemoSuggestion.cs` as data-model.md gives them (after Phase 2, which holds T012, T013 and `SuggestionTexts`, T028; FR-030, R-09): `FirstEmail`, `Emails` in order, `For(DateTimeOffset runTime)` building FR-030's table exactly (names, categories, intents, icons, descriptions, messages, the reason, `runTime.AddDays(-k)` for every date, the account names "Demo Hana", none and "Demo Ivo"); the smoke-check members `ExpectedTags` (per email: habit name → state word and reason, words from `SuggestionTexts`), `ExpectedQueue` ("No phone in bed", "Gratitude notes", "Cold shower") and `ExpectedDecided` ("Night jogging", "Plant care", "Stretch breaks" with their decision words). Read `src/HT.Application/Operator/DemoCommunity.cs` and `DemoParticipantAccount.cs` first and follow them
- [X] T066 [US5] Create `src/HT.Application/Operator/IDemoSuggestionStore.cs`, `CreateDemoSuggesterOutcome.cs`, `DemoSuggestionLoadingResult.cs` (with `DemoSuggestionLoadingOutcome`), `DemoSuggestionAccountResult.cs` (with its outcome) and `DemoSuggestionService.cs`, and add `DemoSuggestionsAdded = "demo suggestions added"` and `DemoCatalogHabitNameTaken = "catalog habit name already taken"` to `src/HT.Application/Operator/OperatorTexts.cs` (after T065; FR-030, contracts/application-api.md "Demo suggestion loading"): follow `DemoCommunityService.cs` and its results; the password checks; for each account in `DemoSuggestions.Emails` order, `IAccountStore.FindByEmailAsync` (ignoring case, either role) gives "already exists" with no read of the existing account (ADR 0013), else the store with a `DemoAccountProfile` of the account's name, the default zone and the run time: `Created` gives "created", "demo custom habits added" and "demo suggestions added", `EmailTaken` "already exists" and `CatalogHabitNameTaken` "catalog habit name already taken"; one account's result does not stop the others; results name only the email and a result text
- [X] T067 [P] [US5] Create `tests/HT.UnitTests/Fakes/FakeDemoSuggestionStore.cs` (after T066), following `FakeDemoCommunityStore.cs`, with a way to make one email give `CatalogHabitNameTaken` or `EmailTaken`
- [X] T068 [US5] Add the internal `CreateSuggesterAsync` to `src/HT.Persistence/Habits/DemoAccountWriter.cs` and create `src/HT.Persistence/Habits/DemoSuggestionStore.cs`, an `internal sealed` class implementing `IDemoSuggestionStore` over it, following `DemoCommunityStore.cs` (after T022, T024, T066; R-09): in one transaction, the user with the profile's name and zone; its custom habits through `CustomHabitStore.InsertAsync`; for each Published or SavedAsDraft suggestion its catalog habit's name key checked under `UPDLOCK, HOLDLOCK` (taken → `CatalogHabitNameTaken`, all rolled back), then `CatalogHabitStore.InsertAsync` in `Published` or `Draft` with no suggested starting goal (an index violation also → `CatalogHabitNameTaken`); the suggestion rows written directly with their given states, dates, messages and reason, `SentOrder` and `DecidedOrder` from the sequence in date order; commit. The existing demo entries' behaviour stays the same. Any other failure rolls back and its exception names no habit, message, reason or name
- [X] T069 [US5] In the same commit as T066 to T068: register `DemoSuggestionService` in `src/HT.Application/ApplicationServiceCollectionExtensions.cs` and `IDemoSuggestionStore` in `src/HT.Persistence/PersistenceServiceCollectionExtensions.cs`; add `OnlyTheDemoSuggestionServiceMayDependOnTheDemoSuggestionStorePort` to `ApplicationDependencyTests.cs`, as the `IDemoCommunityStore` rule does; add `DemoSuggestionStore` to the demo-store internal rule of `PersistenceDependencyTests.cs`, renaming it and its doc comment to name the `DemoAccountWriter` and the five demo stores it then lists (`DemoReportStore`, `DemoPauseStore`, `DemoGoalChangeStore`, `DemoCommunityStore`, `DemoSuggestionStore`; `PersistenceDependencyTests.cs` near lines 68 to 73); in `UiDependencyTests.cs`, add `NoUiTypeMayDependOnTheDemoSuggestionStorePort` and add `DemoSuggestionService` to `OnlyTheHostsOperatorTypesMayDependOnTheOperatorServices`; add the new public types to `PublicSurfaceTests.cs`. Check every place with `grep -n "IDemoCommunityStore\|DemoCommunityService" tests/HT.ArchitectureTests/*.cs`

### Tests and host for User Story 5

- [X] T070 [US5] Add the step "Demo suggestion loading" after "Demo community loading" to `src/HT.Ui/Operator/StartupTasks.cs` through `RunStepAsync`, with a new `LoggerMessage` "Demo suggestions {Email}: {Result}" beside the existing account and custom-habit templates, the line "Demo suggestion loading: {Result}" only for a missing or weak password, and the fault line through `LogStepFailed`, with no secret or value (after T069; HP-008, contracts/host.md "Startup task"). Update `tests/HT.UiTests/Host/StartupLogTests.cs` and `tests/HT.UiTests/Operator/StartupTasksDemoTests.cs`, whose exact "Demo " lines now expect `demo16@example.com` to `demo18@example.com` after `demo15@example.com` (a change on purpose), and add the missing-password, weak-password, "already exists", "catalog habit name already taken" and fault cases (the fault does not stop the start)
- [X] T071 [P] [US5] Write `tests/HT.UnitTests/Application/Operator/DemoSuggestionsTests.cs` and `DemoSuggestionLoadingTests.cs` (after T067; FR-030, US5-AS1, AS6 to AS9): `DemoSuggestions.For(T)` gives exactly FR-030's accounts, names, habits, messages, reason, states and dates at `2026-12-04T08:00:00Z` and at an instant across a month end; every habit passes `HabitDefinition`'s checks, every message and the reason `TryCreate`; built into `HabitSuggestionFact`s, each habit's `HabitSuggestionStatus.Of` equals `ExpectedTags`; loading with no, blank and weak passwords gives its result and creates nothing; "created", "demo custom habits added", "demo suggestions added" for each email; "already exists" for an existing account in any case and either role and for `EmailTaken`; "catalog habit name already taken" with the other accounts still created; no result names a habit, message, reason or account name; follow `DemoCommunityLoadingTests.cs`
- [X] T072 [P] [US5] Write `tests/HT.IntegrationTests/Operator/DemoSuggestionLoadingTests.cs` on `HT-IT-SEED` (after T069, T054; FR-030, US5-AS1 to AS10): after a reset, the seed catalog and the six earlier demo tasks, with the test's own provider at a run time T: the results; the queue holds exactly "No phone in bed" (T − 3 days), "Gratitude notes" (T − 2 days) and "Cold shower" (T − 1 day, its message) with senders "Demo Ivo", `demo17@example.com` and "Demo Hana"; the history exactly "Night jogging" (T − 5 days, "Too close to Walking."), "Plant care" (T − 7 days) and "Stretch breaks" (T − 9 days) with their decisions and sent dates; the catalog includes "Stretch breaks" (Body, Build, `person-standing`, no suggested starting goal), the administrator's list has the Draft "Plant care", and no catalog habit "Night jogging", "Cold shower", "Gratitude notes" or "No phone in bed" exists; the three accounts' custom habits show FR-030's states; `demo1` to `demo15` have no suggestion and their custom habits no state; a second run gives "already exists" three times and changes nothing; an existing `demo17@example.com` gives "already exists" with nothing of it read or changed and the other two created; a catalog habit "Plant care" created first makes `demo17@example.com` "catalog habit name already taken" with nothing of it stored and the other two created; a fault in the middle of one account's write leaves no row of it
- [X] T073 [US5] Add `ReadSuggestionTags(html)` (from "My custom habits": each card's habit name, its suggestion Tag word or null, and the reason under "Not accepted" or null) and `ReadSuggestionQueue(html)` (from `/admin/suggestions`: each queue row's name, its "suggested {d MMM}" date and its link) to `tools/HT.SmokeCheck/PageReader.cs`, with their cases in `tests/HT.UiTests/SmokeChecks/PageReaderTests.cs`, over markup copied from the pages of T042 and T051 (after T042, T058; HP-009, contracts/host.md "Smoke check 11"); the Decided table is read with the existing `ReadTableText(html, "Decided")`
- [X] T074 [US5] Add check 11 `demo suggestions demo16@example.com` after check 10 to `tools/HT.SmokeCheck/SmokeCheckRunner.cs` and the `SmokeCheckCoverage` entries for every data parameter of `IDemoSuggestionStore.CreateDemoSuggesterAsync` (`email` part 2, `password` part 2, `profile` parts 2 and 3, `habits` parts 1 to 3) to `tools/HT.SmokeCheck/SmokeCheckCoverage.cs` (after T070, T073; HP-009, contracts/host.md "Smoke check 11", research R-12): part 1 anonymous on `/catalog`; part 2 signed in as each of `demo16` to `demo18` as check 10 signs in, on `/custom-habits`; part 3 signed in as the configured administrator as check 4 does, on `/admin/suggestions` and the "Cold shower" link; expected names, words and order from `DemoSuggestions`' smoke-check members and `SuggestionTexts`, so no text is typed in the tool; the dates checked as relative dates (queue one day apart; each Decided row one day after its Sent date; rows two days apart; a step across New Year counted one year forward); "PASS demo suggestions demo16@example.com (3 of 3)", where the count is the three parts of HP-009 (as the earlier checks count their parts, for example check 10's "(8 of 8)", which smoke-check.md near line 275 counts as parts that hold; record this in `specs/003-demo-hosting/contracts/smoke-check.md`'s check 11), or the FAIL line with the first failing reason in contracts/host.md's order, never a habit, message, reason or account name; no `TIMING` change. In the same change: `RunnerBehaviourTests.GoodSite()` and the tests that index lines by position; `SmokeCheckHostTests`' exact lines, its check list and its forbidden texts; `CoverageTests` (`IDemoSuggestionStore` joins `Ports` and the class's doc comment; the total goes from 27 to 31; each earlier slice's count keeps its number by excluding `IDemoSuggestionStore`, as slice 9 did for `IDemoCommunityStore`; a new slice-10 test checks the port's four entries and the new total); and the coverage table and check 11 in `specs/003-demo-hosting/contracts/smoke-check.md`

**Checkpoint**: the full suite passes; the host runs demo suggestion loading as startup step 8, after demo community
loading, and the smoke check has check 11. Commit.

---

## Phase 8: Polish & cross-cutting concerns

- [X] T075 [P] Update `docs/operations/hosted-demo.md` (`demo16@example.com` to `demo18@example.com`, the new startup step and its lines, check 11) and the Status section of `README.md` (slice 10's line, as slice 9's reads) (plan, Work order 8)
- [X] T076 [P] Update `CONTEXT.md` only if implementation sharpened a term; the spec's entries ("Habit suggestion", "Demo suggestion loading", and "Account name", "Custom habit", "Demo account", "Demo refresh") are already there. Record "no change" in the task's note otherwise. Note: no change; implementation sharpened no term.
- [X] T077 Run Stryker from `tests/HT.UnitTests`: `dotnet stryker --project HT.Domain.csproj` and `dotnet stryker --project HT.Application.csproj`, the whole project (in a worktree `--since` finds nothing; ADR 0022). Fix every surviving mutant in the new code (`HT.Domain.Suggestions`, `HabitSuggestionService`, `SuggestionReviewService`, `SuggestionTexts`, `HabitSuggestionStatusView`, `DemoSuggestions`, `DemoSuggestionService`) with a test; a `// Stryker disable` comment only for an equivalent mutant, with its reason. Report the scores
- [X] T078 Compare the public API of `HabitTracker.slnx` with T002's baseline (research R-05): run the three `roslynator list-symbols` commands again and diff them. Only additions are allowed, and only those listed in data-model.md and the Conventions; a changed or removed public member is a failure to fix, not to accept
- [X] T079 [P] Run `roslynator analyze HabitTracker.slnx` and `jb inspectcode HabitTracker.slnx --stdout -f=Text -e=WARNING --caches-home=<scratchpad>/jbcache --no-updates` and compare with the `CLAUDE.md` baseline (894 diagnostics, 77 not from the compiler; 270 `jb` warnings, 2026-12-02). Fix every new finding in this slice's code that is not one of the known false positives; update the baseline numbers and date in `CLAUDE.md`, saying where the change comes from
- [X] T080 Run `dotnet build HabitTracker.slnx` and `dotnet test HabitTracker.slnx --nologo -v q --logger "console;verbosity=minimal"`: no warning, every test passes. Then walk quickstart.md section 3 against the running app as far as the session allows (sign-ins as demo accounts use the demo password from User Secrets, which is never read or printed; if it cannot be typed by the owner, label that part unverified). The hosted steps of quickstart.md section 4 stay unverified until the deployment (constitution V) (2026-12-04: build clean; unit 4482, architecture 271, integration 412, UI 1369 pass. The quickstart walk against the running app is unverified: it needs the demo and administrator sign-ins from User Secrets.)
- [X] T081 Keep slice 10's Status in `docs/roadmap.md` at `implementing` and set its `updated_at` to today, as slice 9 did at this point. The next status, `AC tests green`, is set after `/speckit-ac-tests-analyze`, which the owner starts
- [X] T082 [P] Record in the design artifacts the readings these tasks made of them (constitution, Governance: "never by silent divergence"; critic-tasks-pass-2 MINOR-1), as slice 9's T024 corrected its plan in the task that found the difference:
  - plan.md Work order 6 ("SC-001 and SC-002's action counts as host tests") and contracts/host.md "SC-002" ("A host test counts them"): the action counts are bUnit tests (T044, T059), because host tests cannot press a button on the Blazor circuit (ADR 0006); host tests check routes, authorization and prerendered content;
  - plan.md "Performance Goals" ("renders from three calls"): the three suggestion calls, plus the Admin Tabs' catalog count from `CatalogAdministrationService.ListAsync` on `/admin/suggestions` (T051);
  - contracts/host.md "Name help and Privacy page" ("the private-data card's custom-habit line ends …"): the card has one sentence for all four kinds, whose second part becomes "Only you can see them, unless you suggest a custom habit for the catalog." (T008, T062);
  - contracts/host.md "Custom-habit surfaces": the privacy line is on the New page's card too (T005, T043).

---

## Dependencies & execution order

### Phase dependencies

- **Setup (Phase 1)**: no dependency.
- **Foundational (Phase 2)**: after Setup. Blocks every story. Inside it: design (T003 to T011) and Domain (T012 to
  T018) can run side by side; the storage (T019 to T027) needs T012 to T014; the texts (T028, T029) need T013; the
  views and results (T030 to T032) need T014 and T028.
- **US1 (Phase 3)**: after Phase 2.
- **US2 (Phase 4)**: after Phase 2. Its pages (T050 to T053) can follow US1's or run beside them; they touch other
  files.
- **US3 (Phase 5)**: after US2 (`SuggestionReviewService` and the Suggestions page exist, T046, T051).
- **US4 (Phase 6)**: after US1 to US3 (its tests cover every use case and page). T062 needs only Phase 2's design.
- **US5 (Phase 7)**: T065 to T069 and T071 after Phase 2; T070 after T069; T072 after T069 and US3 (the deciding
  reads); T073 and T074 after US1 and US3 (the pages they read).
- **Polish (Phase 8)**: after every story.

### User story dependencies

- **US1 (P1)**: Phase 2 only. MVP.
- **US2 (P1)**: Phase 2 only; its history is seeded through the port (Phase 2).
- **US3 (P1)**: needs US2's service and page.
- **US4 (P1)**: needs US1 to US3.
- **US5 (P3)**: the data, port, store and service need Phase 2 only; the integration figures need US3; the smoke
  check needs US1 and US3.

### Within each story

Application first, then its tests (which name the task they follow), then the components, then the page, then the
host tests. Tests written before their implementation task fail first, then pass.

## Parallel opportunities

- Phase 2: T003 to T010 (eight design files); T012 and T013 side by side; T016 and T017 once their tasks are done;
  T021 and T022 beside T019 and T020; T026 and T027 side by side; T028 beside the storage tasks.
- US1: T036 to T039 once T035 is done; T040 and T041 beside them.
- US2: T048 and T049 once T047 is done; T050 beside them; T052 once T051 is done.
- US3: T055 to T057 once T054 is done; T059 once T058 is done.
- US4: T061 to T063 side by side.
- US5: T065 beside US1 to US4, once Phase 2 is done; T067 once T066 is done; T071 once T067 is done; T072 once T069 and US3 are
  done.

### Parallel example: User Story 1

```text
After T035 (HabitSuggestionService registered):
  T036 SuggestTests (unit)          T037 CustomHabitSuggestionStateTests (unit)
  T038 SuggestTests (integration)   T039 SuggestRaceTests (integration)
  T040 SuggestionStateTag           T041 SuggestDialog
Then T042 (My custom habits) and T043 (custom habit page, Profile), then T044 (bUnit) and T045 (host).
```

### Parallel example: User Story 3

```text
After T054 (Approve, Save as draft, Reject):
  T055 SuggestionDecisionTests (unit)   T056 SuggestionDecisionTests (integration)
  T057 DecisionRaceTests (integration)
Then T058 (review form, RejectDialog), then T059 (bUnit) and T060 (host).
```

## Implementation strategy

### MVP first (User Story 1)

1. Phase 1 and Phase 2: the design, the Domain rules, the migration and store, the texts, views and results.
2. Phase 3 (US1): suggesting from "My custom habits", the custom habit page and the Profile tab.
3. **Stop and validate**: suggest a custom habit, read it back "Suggested", suggest again and get "already waiting".

### Incremental delivery

1. US1: suggesting and the suggestion state.
2. US2: the queue, the history, the Admin Tabs and the Suggestions page.
3. US3: Approve and publish, Save as draft, Reject, and the review form.
4. US4: privacy across every use case and page, the name help and the Privacy page.
5. US5: the demo accounts, the startup step and check 11.
6. Polish: Stryker, the API comparison, the analyzers, the docs and the full run.

Each checkpoint leaves the full suite green and is committed. The acceptance tests of all nine features with
acceptance tests (F001, F002, F004, F005, F007, F008, F009, F010, F011) run after `/speckit-implement`, when the owner
starts `/speckit-ac-tests-write` and `/speckit-ac-tests-analyze`.
