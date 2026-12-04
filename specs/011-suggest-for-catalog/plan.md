# Implementation Plan: Suggest for catalog

**Branch**: `claude/funny-leakey-ea0afc` | **Date**: 2026-12-04 | **Spec**: [spec.md](spec.md)

**Input**:

- the feature specification `specs/011-suggest-for-catalog/spec.md`;
- the acceptance criteria [acceptance.md](acceptance.md) and
  `tests/HT.AcceptanceTests/Features/F011/suggest-for-catalog.feature`, both locked (2026-12-04);
- [ADR 0031](../../docs/adr/0031-habit-suggestion-sender.md) (D-1, D-4) and
  [ADR 0032](../../docs/adr/0032-demo-suggestion-loading.md) (D-5), with ADR 0005 (use cases), ADR 0008 (partly built
  pages), ADR 0011 and ADR 0012 (catalog habits), ADR 0013 and ADR 0026 (demo data), ADR 0028 and ADR 0029 (community).

## Summary

A registered user suggests one of their custom habits for the catalog, with an optional message. The suggestion is a
copy of the habit's five fields taken when it is sent. The custom habit then shows its suggestion state: "Suggested",
and after a decision "Published in catalog", "Accepted" or "Not accepted" (with the reason). An administrator sees the
waiting suggestions oldest first on `/admin/suggestions`, with the sender's account name or email (ADR 0031), and
approves and publishes, saves as a draft or rejects each one. Approve and Save as draft create a new, independent
catalog habit with the fields the administrator edited. Decided suggestions stay in a "Decided" history. An eighth
startup task, demo suggestion loading, creates `demo16@example.com` to `demo18@example.com` with suggestions in every
state (ADR 0032).

The work splits by layer:

- **`HT.Domain`**, the new namespace `HT.Domain.Suggestions`: `HabitSuggestionId`, `SuggestionMessage`,
  `RejectReason`, `HabitSuggestionDecision`, `HabitSuggestionState`, `HabitSuggestionFact` and `HabitSuggestionStatus`
  with its rule `Of`; `CustomHabit` gains the
  init property `Suggestion` (research R-02).
- **`HT.Application`**, the new namespace `HT.Application.Suggestions`:
  - `HabitSuggestionService.SuggestAsync` for registered users;
  - `SuggestionReviewService` for administrators: the queue, one waiting suggestion, Approve and publish, Save as
    draft, Reject, the history;
  - the port `IHabitSuggestionStore`, the views and results, `SuggestionTexts` (R-03, R-06, R-07);
  - `CustomHabitView` gains the init property `Suggestion`, filled by `CustomHabitService` (R-05);
  - demo suggestion loading: `DemoSuggestionService`, `DemoSuggestions` and the port `IDemoSuggestionStore` (R-09).
- **`HT.Persistence`**:
  - one migration, `HabitSuggestions`: the table, a sequence and a filtered unique index (R-01);
  - an internal `HabitSuggestionStore` whose conditional statements settle every race (R-04);
  - `CustomHabitStore`: its reads fill the suggestion state, and its delete removes the waiting suggestion and
    clears the decided ones' habit reference in the same transaction;
  - `CatalogHabitStore.InsertAsync` (internal, shared with `CreateAsync`) for a catalog habit in a given state;
  - an internal `DemoSuggestionStore` over a new `DemoAccountWriter.CreateSuggesterAsync`.
- **`HT.Ui`**:
  - the "Suggest for catalog" action and the suggestion Tag on "My custom habits", the custom habit page and the
    Profile's "Custom habits" tab; the `SuggestDialog`;
  - the Admin page's Tabs and the new Suggestions page with the queue, the review form, the Reject dialog and the
    "Decided" table;
  - the name help (HP-011), the custom habit page's privacy line (HP-003) and the Privacy page (HP-012);
  - the host's eighth startup task and smoke check 11.

  `design/` changes first (constitution IV, ADR 0008; R-11).

## Technical Context

**Language/Version**: C# on .NET 10 (`net10.0`), with nullable reference types and implicit usings on, and
warnings as errors. Unchanged.

**Primary Dependencies**: unchanged. ASP.NET Core 10 (Blazor static SSR with Interactive Server pages), EF Core 10
with SQL Server, Identity's EF stores, NodaTime 3.2.x inside `HT.Domain` only (ADR 0017). No new package.

**Storage**: SQL Server, the databases of slices 1 to 9, plus one migration, `HabitSuggestions`
([data-model.md](data-model.md#tables)): the table `HabitSuggestions`, the sequence `HabitSuggestionOrder`, and the
filtered unique index on the waiting suggestion of a custom habit. The catalog habits it creates are ordinary
`CatalogHabits` rows. Nothing derived is stored: the suggestion state is read from the suggestions themselves.

**Testing**:

- xUnit v2, ArchUnitNET and reflection rules, bUnit and `WebApplicationFactory` host tests, and `FakeTimeProvider`
  (ADR 0006).
- Stryker for the new Domain and Application code (ADR 0022).
- The acceptance tests go through the AC workflow (ADR 0003).
- Details: [research.md R-10](research.md#r-10-tests).

**Target Platform**: a browser-based web app over HTTPS. Windows developer machines, CI on Ubuntu, and the hosted
demo on Azure App Service, refreshed daily (ADR 0015, ADR 0018). Unchanged.

**Project Type**: a web application (Blazor host) over the layered .NET solution.

**Performance Goals**:

- The queue and the history each cost one statement, whatever their length; the Suggestions page renders from three
  suggestion calls (queue, the current waiting suggestion, history), plus the Admin Tabs' catalog count from
  `CatalogAdministrationService.ListAsync` (T051; read in T082).
- Listing one's custom habits costs one more statement, scoped to the owner.
- Each write is one short transaction. No new background work.

**Constraints**:

- No clock, time-zone or culture read in Domain or Application (constitution II). Time enters as `TimeProvider`, read
  once per call. Texts are trimmed with `string.Trim()` and counted in UTF-16 code units, as habit fields are.
- The races of HP-010 are settled by the database (a filtered unique index, an update lock in one transaction), not
  by a read before the write (R-04).
- The review results carry only ADR 0031's exception: the five copied fields, the message, the dates, the decision
  and reason, and the sender's one value (R-07). The suggester's state, message and reason reach no other user
  (FR-021).
- No custom-habit name, message or reason in any log, exception or error page (HP-013).
- **Locked AC code.** The constructors, method signatures, positional records and port members of slices 1 to 9 stay
  as they are, so the locked AC code of F001 to F010 compiles and passes unchanged (spec "Earlier requirements …").
  This slice adds new types, new port interfaces, two init properties (`CustomHabit.Suggestion`,
  `CustomHabitView.Suggestion`) and constants on existing public text classes (`OperatorTexts`), all compile-safe
  (R-05).
- `design/` comes first, and the pages use tokens only (constitution IV).

**Scale/Scope**:

- 7 new use cases in 2 services, and 1 operator use case (`DemoSuggestionService`).
- 2 new ports (`IHabitSuggestionStore`, `IDemoSuggestionStore`), 1 table, 1 sequence, 3 indexes and 1 migration.
- 1 new page (`/admin/suggestions`). Changed pages: Admin, My custom habits, the custom habit page, Profile (Custom
  habits tab and `NameForm`), Register (`NameForm`), Privacy.
- 4 new components: `SuggestDialog`, `SuggestionStateTag`, `AdminTabs`, `RejectDialog`.
- 1 new startup task and 1 new smoke check; 3 demo accounts, 6 demo custom habits, 6 suggestions, 2 catalog habits.

## Constitution Check

*GATE: checked before Phase 0 and again after Phase 1. Pass, with one justified exception to III in Complexity
Tracking, the deviation ADR 0031 records. No `[NEEDS CLARIFICATION]` marker is open: D-1 to D-7 are answered and
recorded (Clarifications, ADR 0031, ADR 0032), and the spec touches no SPEC §11 question or ARCHITECTURE §9 choice.
No spec discrepancy blocks planning (see "Spec discrepancies").*

| Principle | Status | How this plan meets it |
|---|---|---|
| I. Ubiquitous Domain Language | met | **Names.** The glossary term is *habit suggestion* (CONTEXT.md, added with the spec). Types carry it: `HabitSuggestionId`, `HabitSuggestionStatus`, `HabitSuggestionDecision`, `HabitSuggestionService`, `IHabitSuggestionStore`, `DemoSuggestionService` (*demo suggestion loading*). "Suggestion" alone in `SuggestionReviewService`, `SuggestionQueueEntry`, `SuggestionMessage` and `SuggestionTexts` always means a habit suggestion, as the spec rules; nothing named "suggestion" stands for a suggested starting goal, whose types keep `SuggestedStartingGoal*`.<br>**Words of the spec.** The states are the spec's words ("Suggested", "Published in catalog", "Accepted", "Not accepted"); Save as draft creates a *Draft* catalog habit, never "unpublished" (the design's wording is corrected, spec "Design changes"); "Withdraw" appears nowhere (D-2). |
| II. Deterministic, Reproducible Evaluation | met | **Time.** The date sent and the date decided are the supplied `TimeProvider` instant, read once per call; demo dates are `T − k days` from the run time. No clock, time zone or culture read: `ClockReadTests` covers the new namespaces.<br>**Derived values.** The suggestion state is derived on read from stored suggestions (R-02); nothing derived is stored. No evaluation rule changes; FR-014's "community figures unchanged" is shown by tests, not by new code.<br>**Boundaries.** Unit tests at 500 and 501 characters for the message and the reason, blank and spaces-only texts, equal dates in both orders (R-10). |
| III. Privacy Enforced Below the UI | met, with one justified exception (Complexity Tracking, ADR 0031) | **Exception.** The six review use cases read habit suggestions of every sender and look one up by its identifier for the acting administrator, so III's first bullet (owner scope) and, following from it, its second (an administrator-negative test) do not apply to what they give by design. Their negatives are a registered user and an anonymous visitor (FR-016, FR-017) and tests that no other private datum is returned (FR-022, R-08).<br>**Suggesting.** `SuggestAsync` takes the acting user first and refuses the anonymous visitor, an administrator and another user's or an unknown habit before any write, and the store's insert-select is scoped by `OwnerId` (R-04). It has all three negative tests (SC-003).<br>**What crosses.** Only ADR 0031's exception: the result records have no member for a custom habit or account identifier, a goal, record, note, figure or "goals use it", pinned by a reflection test (R-07). The sender is one value joined at the read.<br>**Owner's state.** The suggestion state is filled by the owner-scoped `CustomHabitStore` reads only; no other use case returns a state, message or reason (FR-021).<br>**Catalog.** A suggestion is not a catalog habit until a decision creates one; the new catalog habit has no link to the suggester (FR-014, FR-020).<br>**Custom-habit use cases.** They keep refusing administrators (US4-AS4).<br>**Logs.** Log capture proves HP-013 for the use cases, the store's refusals and demo suggestion loading.<br>**Demo data.** Demo suggestion loading writes only for the accounts it creates, through a port fenced to its service (ADR 0013, ADR 0032). |
| IV. Design-System Fidelity and Accessible UI | met | **Design first.** `design/` changes first (Work order step 1), as the spec's "Design changes before build" lists.<br>**Components.** `SuggestDialog`, `SuggestionStateTag`, `AdminTabs` and `RejectDialog` are each one Razor component; `HtDialog`, `TextArea`, `Tag`, `Tabs`, `DataTable`, `EmptyState`, `Notice`, `HabitFieldsEditor` and `SuggestedStartingGoalEditor` are reused (R-11).<br>**Texts.** All texts come from `SuggestionTexts` (and the existing catalog and custom-habit texts). States are Tags with their words, never colour alone.<br>**Accessibility.** The dialogs manage focus (first field on open, Esc and × close, focus returns to the action), "Suggest for catalog" has the habit's name in its accessible name, refusals use `aria-invalid` and `aria-describedby`, the Decided table has `scope="col"` headers. bUnit tests check each (HP-001, HP-002, HP-005). |
| V. Verified, Not Asserted | met | **Verification.** Build and the full suite run before any report of done; steps 3 and 4 of the Work order are verified and committed together.<br>**Architecture rules** (R-10): `IHabitSuggestionStore` fenced to the two services and kept from every HT.Ui type; `IDemoSuggestionStore` fenced to `DemoSuggestionService`; `DemoSuggestionService` in the operator-services rule; the two internal stores in the internal-store rule; the new public types in `PublicSurfaceTests`; both services in `UseCaseParameterTests`, with the port's cross-owner members named as ADR 0031's exception; the review result records' members pinned.<br>**Enforcing mechanism.** One waiting suggestion per habit is a filtered unique index; a decision is a conditional update under an update lock (HP-010), each with a concurrency integration test.<br>**Unverified.** The hosted smoke check 11 and the daily refresh are labelled unverified, each with a quickstart step.<br>**Gate.** The pre-commit gate stays on. |
| VI. Demonstrable Vertical Slices | met | **Slice.** Domain rules, use cases, storage, pages, tests and demo data ship together.<br>**Demo.** `demo16` to `demo18` give three waiting suggestions, three decided ones (one per decision) and custom habits in all four suggestion states; the catalog gains "Stretch breaks" (Published) and the Draft "Plant care" (FR-030, SC-006). Names start with "Demo", emails use `example.com`.<br>**Infrastructure.** Nothing beyond one startup task. |
| Decision Discipline | met | **Recorded decisions.** D-1 and D-4 are ADR 0031, D-5 is ADR 0032, D-2, D-3, D-6 and D-7 are in Clarifications, all dated 2026-12-04.<br>**This plan**, against the constitution's three tests (spans features, hard to reverse, rejects real alternatives): no choice here meets them. The table and its indexes (R-01), the store's statements (R-04), the two services (R-03) and the pages (R-11) apply ADR 0031 and ADR 0032 inside this slice and are recorded in research.md. No new ADR. |

## Project Structure

### Documentation (this feature)

```text
specs/011-suggest-for-catalog/
├── spec.md              # /speckit-specify, /speckit-clarify, critic revisions
├── acceptance.md        # /speckit-ac-translate (locked)
├── ac/                  # locks and AC run records
├── plan.md              # this file
├── research.md          # Phase 0
├── data-model.md        # Phase 1
├── quickstart.md        # Phase 1
├── contracts/
│   ├── application-api.md
│   └── host.md
└── tasks.md             # /speckit-tasks (not created here)
```

### Source Code (repository root)

```text
src/
├── HT.Domain/
│   ├── Suggestions/                    # HabitSuggestionId, SuggestionMessage, RejectReason,
│   │                                   #   HabitSuggestionDecision, HabitSuggestionState, HabitSuggestionFact,
│   │                                   #   HabitSuggestionStatus(Kind) (all new)
│   └── Habits/CustomHabit.cs           # + init Suggestion
├── HT.Application/
│   ├── Suggestions/                    # HabitSuggestionService, SuggestionReviewService, IHabitSuggestionStore,
│   │                                   #   store outcomes, views, results, SuggestionTexts (all new)
│   ├── Habits/                         # CustomHabitView + init Suggestion; CustomHabitService fills it;
│   │                                   #   CatalogHabitInputCheck reused (internal)
│   ├── Operator/                       # DemoSuggestionService, DemoSuggestions, DemoSuggesterAccount,
│   │                                   #   DemoSuggestedHabit, DemoSuggestion, IDemoSuggestionStore,
│   │                                   #   CreateDemoSuggesterOutcome, DemoSuggestionLoadingResult,
│   │                                   #   DemoSuggestionAccountResult (new); OperatorTexts + 2 constants
│   └── ApplicationServiceCollectionExtensions.cs   # + the three services
├── HT.Persistence/
│   ├── Suggestions/                    # HabitSuggestionRow, HabitSuggestionStore (internal, new)
│   ├── Habits/CustomHabitStore.cs      # reads fill the state; delete handles suggestions
│   ├── Habits/CatalogHabitStore.cs     # + internal InsertAsync(state)
│   ├── Habits/DemoAccountWriter.cs     # + CreateSuggesterAsync
│   ├── Habits/DemoSuggestionStore.cs   # IDemoSuggestionStore (internal, new)
│   ├── HtDbContext.cs                  # HabitSuggestions, the sequence, indexes
│   ├── Migrations/                     # + <timestamp>_HabitSuggestions
│   └── PersistenceServiceCollectionExtensions.cs   # + the two stores
└── HT.Ui/
    ├── Operator/StartupTasks.cs        # + Demo suggestion loading step
    └── Components/
        ├── Suggestions/                # SuggestDialog, SuggestionStateTag, AdminTabs, RejectDialog (new)
        ├── Account/NameForm.razor      # Help text (HP-011)
        └── Pages/                      # AdminSuggestions (new); Admin (Tabs); CustomHabits, CustomHabit,
                                        #   Profile (custom-habits tab), Privacy

tools/HT.SmokeCheck/                    # check 11; PageReader.ReadSuggestionTags, ReadSuggestionQueue; coverage entries

tests/
├── HT.UnitTests/                       # Domain/Suggestions, Application/Suggestions, Application/Operator;
│                                       #   Fakes/ (FakeHabitSuggestionStore, FakeDemoSuggestionStore)
├── HT.ArchitectureTests/               # R-10 rules
├── HT.IntegrationTests/                # Suggestions/ (migration, races, privacy, logs), Operator/
├── HT.UiTests/                         # components, pages, startup and smoke check tests
└── HT.AcceptanceTests/                 # outside the solution; written by the AC workflow

design/                                 # changed first (Work order step 1)
specs/003-demo-hosting/contracts/smoke-check.md   # coverage rows, check 11
docs/operations/hosted-demo.md, docs/roadmap.md, README.md   # demo16 to demo18, status
```

**Structure Decision**: the four production projects stay, and no project is added.

- The suggestion values and the state rule are Domain types in `HT.Domain.Suggestions`; the copied fields reuse
  `HabitDefinition`'s types.
- The use cases live in `HT.Application.Suggestions`, behind the one port `IHabitSuggestionStore`, fenced to the two
  services (R-03).
- The owner's suggestion state reaches `CustomHabitService` through the existing `ICustomHabitStore` reads, which
  gain no member (R-05).
- Demo suggestion loading sits with the other operator capabilities. Its port is public for the AC reference export
  and fenced by architecture rules (ADR 0010, ADR 0013), and implemented internally in `HT.Persistence`.

## Work order

`/speckit-tasks` should follow this order, because later steps need earlier ones:

1. **Design first** (constitution IV, ADR 0008). Make the changes in the spec's "Design changes before build" list:
   `SuggestDialog`, `HabitCard`, `PageCustomHabit`, `PageProfile` (Custom habits tab and name help), `PageRegister`,
   `PagePrivacy`, `PageAdmin` (Tabs with addresses; "Feedback" and "Accounts" shown in the preview's later-slice state
   only) and `PageAdminSuggestions` (oldest first, the sender line, icon picker, 0 to 5 suggested starting goals, the
   Reject dialog, the "Decided" section, "Draft"). Then `design/pages.md` (a "Slice 10" section) and
   `design/README.md`; copy any changed `design/css` file to `src/HT.Ui/wwwroot/css`.

   **Roadmap status, after each step** (docs/roadmap.md "Updating this file"):
   - `planned`: set with this plan (the row goes from `not started`; this change covers `specified`, `clarified`,
     `acceptance locked` and `features locked` too, and sets Horizon Now and the Spec link);
   - `tasks ready` after `/speckit-tasks`;
   - `implementing` with the first code commit;
   - `AC tests green` after `/speckit-ac-tests-analyze`;
   - `shipped` in the commit right after the PR opens.
2. **Domain**: `HabitSuggestionId`, `SuggestionMessage`, `RejectReason`, `HabitSuggestionDecision`,
   `HabitSuggestionState`, `HabitSuggestionFact`, `HabitSuggestionStatus` and its kinds, `CustomHabit.Suggestion`; the
   boundary unit tests. `HT.Domain.Suggestions`
   joins `ClockReadTests` and `PublicSurfaceTests`.
3. **Application** and 4. **Persistence**, verified and committed **together**. After step 3 alone,
   `AddHtApplication` registers services whose ports have no implementation, which fails `ValidateOnBuild` in every
   integration and host test, as in slices 2 and 4 to 9.
   - Step 3:
     - `HabitSuggestionService`, `SuggestionReviewService`, `IHabitSuggestionStore` and its outcomes, the views,
       results and `SuggestionTexts`; `CustomHabitView.Suggestion` and its mapping in `CustomHabitService`;
     - `DemoSuggestions`, `DemoSuggestionService`, `IDemoSuggestionStore`, the results, and the two `OperatorTexts`
       constants;
     - the fakes `FakeHabitSuggestionStore` and `FakeDemoSuggestionStore` (and `FakeCustomHabitStore` filling the
       state), and the unit tests;
     - the architecture rules, in the same commit as the services (R-10).

     The bUnit page services (`tests/HT.UiTests/Components/Pages/PageServices.cs`) register the two services and the
     fake in the same commit.
   - Step 4:
     - `HabitSuggestionRow`, `HtDbContext` (table, sequence, indexes, `NO ACTION` foreign key) and the
       `HabitSuggestions` migration;
     - `HabitSuggestionStore` (internal); `CatalogHabitStore.InsertAsync`; `CustomHabitStore`'s reads and delete;
     - `DemoAccountWriter.CreateSuggesterAsync` and `DemoSuggestionStore` (internal), with their registrations;
     - the internal-store architecture rules for the two stores;
     - the integration tests of R-10, including HP-010's two races and the FR-022 field test.
5. **Host**: the "Demo suggestion loading" startup step (HP-008), and `StartupLogTests` and `StartupTasksDemoTests`
   updated to expect `demo16@example.com` to `demo18@example.com` after `demo15@example.com`, with the fault test.
6. **Pages**:
   - `SuggestionStateTag`, `SuggestDialog`; the action and Tag on `/custom-habits`, `/custom-habits/{id}` (with
     `?suggest=1`) and the Profile's Custom habits tab; the privacy line (HP-003);
   - `AdminTabs` on `/admin`; `/admin/suggestions` with the queue, review form, `RejectDialog` and "Decided" table;
     route authorization (HP-006);
   - `NameForm.Help` (HP-011) and the Privacy page (HP-012);
   - SC-001 and SC-002's action counts as bUnit tests (T044, T059): a host test cannot press a button on the Blazor
     circuit (ADR 0006), so the host tests check the routes, authorization and prerendered content (read in T082).

   The tests the spec's "Earlier requirements and tests this slice changes" names are updated in the step that
   changes their page: the Admin page's "no Tabs" tests, the custom-habit card and page tests, the Profile "Custom
   habits" tab tests, `RegisterFormTests`, `ProfilePageTests` and `PrivacyTests`.
7. **Smoke check** (HP-009), after the pages: check 11, `PageReader.ReadSuggestionTags` and `ReadSuggestionQueue`,
   the coverage entries; in the same change `RunnerBehaviourTests.GoodSite()`, `SmokeCheckHostTests`' exact lines and
   check list, `CoverageTests` (port list, total) and the coverage table and check 11 in
   `specs/003-demo-hosting/contracts/smoke-check.md`.
8. **Docs**: the README status line; `docs/operations/hosted-demo.md` (`demo16` to `demo18`, the startup lines,
   check 11); `CONTEXT.md` only if implementation sharpens a term.
9. **AC tests**: `/speckit-ac-tests-write` and `/speckit-ac-tests-analyze`, which the owner starts after
   `/speckit-implement`.

## Gates before the next step

No gate blocks `/speckit-tasks`:

- The spec's decisions are recorded (ADR 0031, ADR 0032, Clarifications), and the owner confirmed the critic
  revision's choices (2026-12-04).
- `sources` and `features` are locked (2026-12-04).
- The constitution III deviation is the owner's recorded choice (ADR 0031). Making it a rule of the constitution
  itself stays the owner's call through `/speckit-constitution`; nothing here waits on it.

## Spec discrepancies

None blocks planning. Five readings are recorded so the next steps apply them the same way:

1. **"Then by the order stored" in the history** (FR-017). The history orders by the date decided; for equal dates
   the plan reads "the order stored" as the order in which the decisions were stored, latest first (`DecidedOrder`,
   R-01), which matches "latest decision first". The locked AC does not check this tie (acceptance.md coverage
   notes), so the reading changes no criterion.
2. **FR-016 step 3 for the queue list.** FR-016 lists "the identifier" for "every queue and deciding use case", but
   listing the queue takes no identifier. `ListQueueAsync` checks steps 1 and 2 only, as FR-017 says for the history.
3. **The Profile's "Suggest for catalog"** (HP-001). The Profile page is static SSR, so its action is a ghost link
   to `/custom-habits/{id}?suggest=1`, where the dialog opens (R-11). It keeps the accessible name with the habit's
   name; SC-001 counts from "My custom habits", where the dialog opens in place.
4. **Admin Tabs "Feedback" and "Accounts".** `design/pages/PageAdmin` shows four tabs; ADR 0008 and the spec's
   "Decisions this slice cites" keep only "Catalog" and "Suggestions" until slice 11.
5. **Reading a decided suggestion.** FR-010 gives one read, of a *waiting* suggestion. The history is a list only;
   no use case reads one decided suggestion by its identifier, so the "not waiting" refusal is the only answer for a
   decided identifier (FR-011).

## Risks

- **The locked AC code of F001 to F010 must keep compiling and passing, and it may not be read.** The plan changes
  only what is compile-safe (R-05): new namespaces, types and two port interfaces; two init properties; two constants.
  No existing port gains a member and no existing constructor changes. `/speckit-ac-tests-analyze` runs all nine
  features with acceptance tests (F001, F002, F004, F005, F007, F008, F009, F010, F011).
- **The custom habit's delete changes.** F002's locked delete criteria must still pass: a delete refused by goals
  must leave everything, and a delete of a never-suggested habit must behave as before. Integration tests cover both,
  plus the two suggestion cases.
- **Shared AC database.** The queue covers every waiting suggestion of the database (ADR 0003); F011's items check
  by inclusion and relative order with their own names, and only the reset-database items count. The earlier
  features' demo scenarios reset the database and run only their own demo tasks, so their results never name
  `demo16` to `demo18`.
- **Concurrency.** HP-010's two races are settled by the filtered unique index and by the update lock in the decide
  transaction; each has an integration test with two calls started together on separate `DbContext`s.
- **A demo catalog name taken on a database that was not reset.** If an administrator created "Stretch breaks" or
  "Plant care" first, that demo account is not created at all (ADR 0032); the startup log names the result.
- **Migration on populated databases.** The hosted demo and developer databases get an empty table. `Down` drops it
  and loses every suggestion, so it is valid only before anyone suggests.
- **The hosted demo** gains 3 accounts, 6 custom habits, 6 suggestions and 2 catalog habits, well under a second at
  start.

## Complexity Tracking

One exception, recorded in [ADR 0031](../../docs/adr/0031-habit-suggestion-sender.md) as the owner's choice (D-1,
D-4) and confirmed by the owner on 2026-12-04.

| Exception | Why needed | Simpler alternative rejected because |
|---|---|---|
| Constitution III, first and second bullets: the review use cases (`ListQueueAsync`, `GetWaitingAsync`, `ApproveAsync`, `SaveAsDraftAsync`, `RejectAsync`, `ListHistoryAsync`) read habit suggestions of every sender, with the sender's account name or email, and look a suggestion up by its identifier for the acting administrator, through `IHabitSuggestionStore`'s `ListWaitingAsync`, `FindWaitingAsync`, `ListDecidedAsync` and `TryDecideAsync`. They have no administrator-negative test for what they give by design. | SPEC §4 and §8: administrators review suggestions, which come from many accounts; D-1 gives them the sender, D-4 the history. Mitigations: only ADR 0031's exception crosses (the five copied fields, the message, the dates, the decision and reason, the sender's one value), in result types with no member for anything else, pinned by a reflection test; the port is fenced to the two services and kept from every HT.Ui type; only the administrator role passes step 2; negatives for a registered user and an anonymous visitor on every one, and integration tests that a seeded goal, record, note, figure and community name appear in no result (FR-022). | **Anonymous suggestions** (no sender): misuse cannot be traced to an account; rejected by the owner (D-1). **Owner-scoped reads per account**: an administrator would need a list of accounts and per-account lookups, which are lookups by identifier alone (forbidden outright) and expose more than one value per account. **No history** (only the waiting queue): rejected by the owner (D-4). |
