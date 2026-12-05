---

description: "Task list for slice 11, administration"
---

# Tasks: Administration

**Input**: Design documents from `specs/012-administration/`: [plan.md](plan.md), [spec.md](spec.md),
[research.md](research.md), [data-model.md](data-model.md), [contracts/application-api.md](contracts/application-api.md),
[contracts/host.md](contracts/host.md), [quickstart.md](quickstart.md); [ADR 0033](../../docs/adr/0033-account-administration.md),
[ADR 0034](../../docs/adr/0034-deactivated-accounts.md), [ADR 0035](../../docs/adr/0035-demo-administration-loading.md),
[ADR 0004](../../docs/adr/0004-account-model.md), [ADR 0005](../../docs/adr/0005-use-case-convention.md),
[ADR 0008](../../docs/adr/0008-partly-built-pages.md), [ADR 0013](../../docs/adr/0013-private-demo-data.md),
[ADR 0030](../../docs/adr/0030-community-reads.md), [ADR 0031](../../docs/adr/0031-habit-suggestion-sender.md),
[ADR 0032](../../docs/adr/0032-demo-suggestion-loading.md).

**Prerequisites**: `acceptance.md` and `tests/HT.AcceptanceTests/Features/F012/` are locked (2026-12-05). No task edits
them, the lock files, the run records or anything under `tests/HT.AcceptanceTests`.

**Tests**: required. The constitution (II, III, V) and `CLAUDE.md` make unit, integration, architecture and
selective UI tests part of done, so every story phase has test tasks. xUnit v2 everywhere, hand-written fakes,
`FakeTimeProvider`, no mocking library (ADR 0006). Acceptance step definitions are not tasks here: the owner starts
`/speckit-ac-tests-write` and `/speckit-ac-tests-analyze` after `/speckit-implement` (plan, Work order 9).

**Organization**: Phase 2 holds what several stories share:

- the whole design step (plan, Work order 1);
- the whole Domain step: `AccountDeactivation`, `DeactivationReason`, `Account.Deactivation` and `HT.Domain.Feedback`,
  with their boundary tests (Work order 2);
- the one migration, `Administration`, with `HtUser`'s two columns, `FeedbackRow` and `HtDbContext` (Work order 4,
  schema part): the plan wants one migration, and both US1 and US3 need it;
- `AccountStore` filling `Account.Deactivation`, `FakeAccountStore` with a deactivation, and the internal helper
  `ActingAccountCheck` with `AccountTexts.Deactivated` (Work order 3, shared part): every story's use cases call it.

After Phase 2 no use case refuses a deactivated account yet. Each story phase then adds its services, their tests,
its components and its pages.

The story phases follow the spec's priorities, with these moves:

- US3 (P1, deactivate and reactivate) comes first and is the MVP: it holds the account administration use cases, the
  sign-in result, the deactivated refusal in every existing use case (FR-031, US3-AS5), the session end (HP-006) and
  the Accounts tab.
- US4 (P1, community suspension) comes after US3, because its tests deactivate accounts through
  `AccountAdministrationService`.
- US1 (P2, send feedback) comes next. It lands the whole `IFeedbackStore` port with its store and fake, because the
  port is one unit fenced to both feedback services; US2's review members of the store are tested in US2.
- US2 (P2, review feedback) builds `FeedbackReviewService`, the Feedback tab and the Tabs' Open count.
- US5 (P3, demo) comes last, because its smoke check reads `/admin/feedback` (US2) and `/admin/accounts` (US3) and
  signs in as a deactivated account (US3).

The plan's rule that steps 3 and 4 are verified and committed together exists so that `ValidateOnBuild` never meets
a registered service whose port has no implementation. The tasks keep that rule at a finer grain, as slices 9 and 10
did (see "Commits" below).

## Format: `[ID] [P?] [Story] Description`

- **[P]**: the task can run in parallel with the other [P] tasks of its group (they touch different files), once
  the tasks it names as dependencies are done.
- **[Story]**: the user story from spec.md (US1 to US5).
- Paths are relative to the repository root.

## Conventions for every task

- Build with `dotnet build HabitTracker.slnx`. `TreatWarningsAsErrors` is on, so a warning is a failure.
- Use the names in [contracts/application-api.md](contracts/application-api.md) and [data-model.md](data-model.md).
  Every use-case method and every port method is `async` and takes a `CancellationToken` last. The Domain functions
  (`TryCreate`) and the pure data (`FeedbackTexts`, `AdministrationTexts`, `DemoAdministration`) are synchronous.
  Services use an explicit constructor with private fields, not a primary constructor (an unread primary-constructor
  parameter is CS9113, an error here).
- The design artifacts stay the contract (constitution, Governance: "never by silent divergence"). A task that adds a
  public member, or settles a text or layout the design artifacts leave open, records it in the same task, in the
  document it names. contracts/host.md "Shared texts" lets the tasks settle the exact member names of
  `FeedbackTexts` and `AdministrationTexts`; T050 and T018 record them there.
- Glossary names, verbatim (constitution I, plan Constitution Check I): *feedback* (`Feedback*`), *internal note*
  (`InternalNote`, never "comment"; a user's *note* stays `NoteText`), *deactivation* / *deactivated*
  (`AccountDeactivation`, `DeactivationReason`, `Deactivated`), never "blocked", "locked", "banned" or "suspended
  account" (the *sign-in block* keeps `SignInBlock`; "suspended" is used only for community participation), *demo
  administration loading*. The states are "Open" / "Resolved", "Active" / "Deactivated", "Taking part" / "Not
  taking part".
- Take message texts from the constants: `AccountTexts` (`NotSignedIn`, new `Deactivated` and `SignInDeactivated`),
  `FeedbackTexts` (new, T050), `AdministrationTexts` (new, T018), `OperatorTexts`. Never retype one. Tests assert the
  literal text from spec.md, so a typo in a constant fails a test.
- Every Tag word, dialog line, heading, button label, EmptyState, Notice, column header and closing line comes from
  those text classes (contracts/host.md "Shared texts"). No component builds a text, picks a state, orders a list,
  filters by a search or checks a length. Pages show a result's `Message` as given (ADR 0005).
- Time and culture stay out of `HT.Domain` and `HT.Application` (constitution II; `ClockReadTests`):
  - time enters only as `TimeProvider` in the services, read once per call as `_clock.GetUtcNow()`; that instant is
    the feedback's time of sending or the deactivation's time;
  - dates shown to an administrator (`SentOn`, `SentAtTime`, `DeactivatedOn`) are `NamedTimeZone.DateAt` / `TimeAt`
    in the acting administrator's stored zone, else the installation's default (as `SuggestionReviewService` does);
    the registration month uses the listed account's own stored zone, else the default (as slice 4's "member
    since"); nothing reads the machine's zone or culture;
  - texts are trimmed with `string.Trim()` and counted in UTF-16 code units; searches use
    `StringComparison.OrdinalIgnoreCase`.
- No NodaTime type appears in any public or protected signature of `HT.Domain` or `HT.Application` (ADR 0017).
- **Refusal order** (FR-002, FR-015, FR-025, FR-031, contracts/application-api.md): "You are not signed in." (an
  anonymous visitor or no stored account), then "This account is deactivated.", then the role check, then the unknown
  identifier, then the use case's own checks. `ActingAccountCheck` gives the first two and the stored account, whose
  role the new services use (plan "Spec discrepancies" 4). Nothing else is read or written before these checks pass.
  In the existing use cases an acting user with no stored account is not refused: it behaves as today (see the
  paragraph before T029).
- Privacy (constitution III with ADR 0033's recorded deviation, FR-022, FR-040, FR-041, HP-010):
  - only ADR 0033's values cross to administrators, in result records with exactly data-model.md's members, pinned by
    `AdministrationViewMemberTests`; the stores select only those columns;
  - no use case returns feedback to a registered user, its sender included (FR-004, FR-041); `IFeedbackStore` has no
    owner-scoped read;
  - `DeactivateAsync` and `ReactivateAsync` are the only use cases that take a target `AccountId` (ADR 0033's named
    exception) and return no data of the target;
  - no feedback message, internal note or deactivation reason goes into a log template, an exception message or an
    error page (HP-010, R-14). The new services and stores log nothing; store faults name the SQL error number only.
    A refusal carries no input value.
- Nothing derived is stored (constitution II): the Open count, the list orders, the community suspension and the
  registration month are read on demand.
- **Locked AC code** (plan "Constraints" and "Risks", research R-16): no existing constructor, method signature,
  positional record or port member of `HT.Domain`, `HT.Application` or `HT.Persistence` changes, and no existing port
  gains a member. Only these are added to existing types:
  - the init property `Account.Deactivation` (T013);
  - the enum member `Deactivated`, appended last, on `SignInOutcome` and on every outcome enum of a use case with an
    acting user (T022, T029 to T037), with a static `Deactivated` result on each result type;
  - the constants `AccountTexts.Deactivated` and `AccountTexts.SignInDeactivated` (T017), and `OperatorTexts`
    constants if demo administration loading needs new texts (T070);
  - one new constructor each on `CatalogService`, `CatalogAdministrationService`, `CustomHabitService` and
    `HabitSuggestionService` that also takes `IAccountStore`, the earlier constructors kept unchanged and documented
    as skipping the deactivated check (T031, T032, T033, T037; plan Complexity Tracking);
  - the static text function `DateTexts.ShortMonthYear` in `HT.Application.Accounts` (T040);
  - the properties `HtUser.DeactivatedAt` and `HtUser.DeactivationReason` on the public Identity user type of
    `HT.Persistence` (T014): new properties, so compile-safe, and the AC code composes the real stores (R-16);
  - internal members of internal `HT.Persistence` types, which the AC code cannot see:
    `DemoAccountWriter.CreateAdministrationAccountAsync` (T072) and `CommunityStore`'s read (T047).

  Everything else is a new type that data-model.md or contracts/ lists, in a new or an existing namespace (for
  example `AccountDeactivation` in `HT.Domain.Accounts`, the demo administration types in `HT.Application.Operator`), or
  a new port. A new public type that data-model.md does not list
  is recorded there by the task that creates it. If a task seems to need more, stop and ask the owner. The locked
  F001, F002, F004, F005, F007, F008, F009, F010 and F011 AC code must keep compiling, and nobody reads it. The smoke
  check tool (`tools/HT.SmokeCheck`) is outside that rule.
- Every earlier use case behaves as before for active accounts (FR-042). A test that fails after a change is a
  regression to fix, unless this file names it as a test that changes on purpose:
  - `FooterTests` (US5_AS6, "no Send feedback") and `SiteNavTests` (no "Send feedback" in the mobile menu), in T058
    and T059;
  - `ShellTests` (the Footer of every page), in T059;
  - `AdminTabsTests` (HP_004, two tabs) and `AdminPageTests`' Tabs assertions, in T041 and T069;
  - the sign-in of `AdminPageTests` and `AdminSuggestionsPageTests`, which move to a stored administrator (T015's
    `SignInStored`) once their page calls a service that checks the stored role (T068; critic-tasks-pass-1 MAJOR-2);
    `AdminSuggestionsHostTests`' Tabs assertions, in T041;
  - the sign-in tests that list every `SignInOutcome` value, in T022;
  - the startup and smoke-check lines and coverage counts, in T075 and T076.
- Test instants are UTC literals worked out by hand from the spec's times, never computed by the code under test.
  For example:
  - US2-AS1: feedback sent at `2026-12-04T10:00:00Z` and `2026-12-04T11:00:00Z`;
  - US3-AS15: an account in `Pacific/Auckland` created at `2026-10-31T12:30:00Z` has the registration month November
    2026 ("November 2026"; first day `2026-11-01`), listed by an administrator in `Europe/Kyiv`;
  - US3-AS16: deactivated at `2026-12-04T22:30:00Z`, `DeactivatedOn` is 5 December 2026 for an administrator in
    `Europe/Kyiv` (UTC+2 in December);
  - FR-050: at a run time T of `2026-12-05T08:00:00Z`, `demo19` is deactivated at `2026-12-04T08:00:00Z`, `demo20`'s
    Resolved item is sent at `2026-11-27T08:00:00Z`, and the accounts are created at `2026-11-25T08:00:00Z`.
  - In unit tests each test owns its world and its clock.
  - In integration tests, never set or advance the fixture's shared `Clock` (`DatabaseFixture.Clock`,
    `SeedDatabaseFixture.Clock`). A test that needs another time builds its own provider with its own
    `FakeTimeProvider` over the fixture's `ConnectionString`, as `Records/RecordReadTests.BuildServices` does. On
    `HT-IT-SEED`, such a test first resets the database with `HtDatabase.ResetAsync`.
- Pages use only `design/` tokens and `ht-` classes, and follow the structure and wording of their `design/` preview
  after the design tasks of Phase 2 (constitution IV).
- Interactive Server pages (`/admin`, `/admin/suggestions`, `/admin/feedback`, `/admin/accounts`, and the
  `FeedbackLauncher` island) call their use cases with the signed-in acting user, as the existing interactive pages
  do (`ActingUserAccessor`, `UseCaseScope`). Hiding a control is never the protection (contracts/host.md "Routes").
- **Clicks are bUnit's, not the host's** (slice 10's critic-tasks-pass-1 MAJOR-1). Host tests have only an
  `HttpClient` (`HostFixture.CreateBrowser()`): they GET the prerendered HTML, follow redirects and post static forms,
  but cannot press a button on the Blazor circuit (ADR 0006). So SC-006's action counts, the dialogs and every action
  through a page are bUnit tests; host tests check routes, authorization, sign-in and session ends, and prerendered
  content only (plan Work order 6).
- **Host tests in the shared HT-UI database** follow the Databases rule below: the host clock is fixed and the
  database is reset once per run, so other test classes' feedback and accounts share the lists. A host test finds its
  own rows by their prefixed emails and messages, checks presence and relative order, and never asserts a count or an
  absolute position; the Tabs' counts are checked in bUnit.
- Never read, print or embed a secret. That includes the `Operator:*` User Secrets values.
- No `InternalsVisibleTo` in `HT.Domain`, `HT.Application` or `HT.Persistence` (ADR 0010; `AcSurfaceTests`).
  `ActingAccountCheck` is internal and tested through the services; `AccountAdministrationStore`, `FeedbackStore`,
  `DemoAdministrationStore`, `CommunityStore` and `DemoAccountWriter` are internal and tested through the public use
  cases and ports, or through the DI container as the existing store tests do.
- Databases:
  - integration tests use `HT-IT` (`DatabaseFixture`), `HT-IT-SEED` (`SeedDatabaseFixture`) and the migration
    fixture (`MigrationDatabaseFixture`);
  - host tests use `HT-UI` and its derived databases;
  - no test touches `HT` or `HT-AC`.

  Tests in shared databases use account emails and feedback messages with their own prefix. The feedback list, the
  Open count and the account list cover the whole database, so tests in a shared database check by inclusion,
  exclusion and relative order of their own rows, never by totals. A test that checks totals (the Open count, demo
  administration loading, the bands' counts) resets its database first or compares a before and an after read in one
  test.
- **Commits.** Commit at every checkpoint, and also after any task or group this list names, always with the full
  suite green (constitution V). These land in the same commit,
  so `ValidateOnBuild` and the compiler never meet an unregistered service or an unimplemented port:
  - `HtUser`'s columns, `FeedbackRow`, `HtDbContext`, the migration, `AccountStore`'s reads and `FakeAccountStore`
    (Phase 2, T014 to T016; `ActingAccountCheck`, T017, may land with them);
  - `IAccountAdministrationStore` and its records, `AccountAdministrationStore`, `FakeAccountAdministrationStore`,
    `AccountAdministrationService`, the two registrations, the bUnit registration and the port's architecture rules
    (US3, T018 to T021, after the Phase 2 commit);
  - each service's deactivated refusal with its unit tests (US3, T029 to T037, one commit per task or a few together);
    the four new constructors land with their registrations in `AddHtApplication` (T031, T032, T033, T037);
  - `IFeedbackStore` and its records, `FeedbackStore`, `FakeFeedbackStore`, `FeedbackService`, the registrations, the
    bUnit registration and the port's architecture rules (US1, T051 to T053);
  - `FeedbackReviewService`, its registration, its bUnit registration and its rules (US2, T061, T062);
  - `DemoAdministrationService`, `IDemoAdministrationStore`, `FakeDemoAdministrationStore`,
    `DemoAccountWriter.CreateAdministrationAccountAsync`, `DemoAdministrationStore`, their two registrations and the
    port's fences (US5, T070 to T072).

  The bUnit services in `tests/HT.UiTests/Components/Pages/PageServices.cs` are registered by hand and are not built
  with `ValidateOnBuild`. They hold what the pages resolve: `AccountAdministrationService`, `FeedbackService`,
  `FeedbackReviewService`, `FakeAccountAdministrationStore` and `FakeFeedbackStore` join them, and the four services
  with new constructors are registered with them. No page resolves `FakeDemoAdministrationStore`, so it is not added.
- A search for callers or tests of a type excludes the AC project:
  `grep -rnw "<Type>" tests --include=*.cs --exclude-dir=HT.AcceptanceTests`. The `--exclude-dir` is required:
  without it the search enters the AC project's off-limits folders (`CLAUDE.md`). Never point Roslynator or `jb` at
  `tests/HT.AcceptanceTests`.
- The pre-commit architecture gate stays on. Never use `--no-verify`.

---

## Phase 1: Setup (shared infrastructure)

**Purpose**: the roadmap state and a baseline of the public API.

- [X] T001 Set slice 11's Status to `implementing` and `updated_at` to today in `docs/roadmap.md`, in the first code commit (plan, Work order 1, "Roadmap status"). `/speckit-tasks` set it to `tasks ready`
- [X] T002 [P] Save the public API baseline of `HabitTracker.slnx` before any code change (plan "Risks", research R-16):
  - run `dotnet restore HabitTracker.slnx`;
  - write `roslynator list-symbols HabitTracker.slnx --projects HT.Application --visibility public --depth member`, and the same for `HT.Domain` and `HT.Persistence`, into three files in the session scratchpad, never in the repo. T081 compares them.

  If T081 finds the files missing (a reboot or a later session), it regenerates them from the branch's merge base with `master` (`git merge-base HEAD master`) in a temporary `git worktree` under the scratchpad, running `dotnet restore HabitTracker.slnx` there first, and removes that worktree afterwards.

**Checkpoint**: `dotnet build HabitTracker.slnx` passes.

---

## Phase 2: Foundational (blocking prerequisites)

**Purpose**: everything several stories need: the design changes; the Domain with its boundary tests; the schema;
the account's deactivation read and the shared acting-account check.

**⚠️ CRITICAL**: no story work starts until this phase is complete.

### Design first (constitution IV, ADR 0008; spec "Design changes before build"; research R-13)

The full previews of slice 11 already exist (`design/pages/PageAdminFeedback`, `PageAdminAccounts`,
`design/components/FeedbackDialog`, `DeactivateDialog`). Texts that disagree with the spec or `CONTEXT.md` are
**replaced**; sections recorded as "absent until slice 11" (the "Slice 10 state" of `PageAdmin.md`, "No Send
feedback yet" of `MobileNav.md`) become present.

- [X] T003 [P] Change `design/components/DeactivateDialog.html` and `.md` (HP-005, D-7, spec "Design changes"): the Deactivate variant's sub line is the email and, only when the account list shows one, " · " and the public display name; the Reason `TextArea` placeholder becomes "Required. Shown to administrators only." (no account log); add the Reactivate variant: title "Reactivate account?", the email, the deactivation date and reason, primary "Reactivate", secondary "Cancel"; focus on the Reason field (Deactivate) or the primary button (Reactivate) at open, Esc and × close, focus back to the row's action; `ReasonMissing` and `ReasonTooLong` under the field (`aria-invalid`, `aria-describedby`), other refusals as a Notice
- [X] T004 [P] Change `design/pages/PageAdminAccounts.html` and `.md` (HP-004, D-2, D-3, D-7): state that only registered users are listed (never administrators); the columns stay (Account, Public name, Joined in the short form "Nov 2026", Community, Status, action); a Deactivated row keeps its public name while participation is on, shows no community state ("—"), and shows the deactivation date and reason in `.ht-muted` under its "Deactivated" Tag; actions "Deactivate" (danger) and "Reactivate" (secondary) with accessible names that include the email; the closing line "Accounts show only sign-in and community data. Goals, records, notes and reports of a person are never shown here."; the footer without "Send feedback"; the filter's query parameter `?filter=all|active|deactivated` (default All), which T043 builds
- [X] T005 [P] Change `design/pages/PageAdminFeedback.html` and `.md` (HP-003): SegmentedControl Open · Resolved · All (Open first), SearchField, the DataTable columns Date, Topic, From, Message (one line, cut with …), Status Tag "Open" / "Resolved", the action "Mark resolved" or "Reopen" with an accessible name that includes the topic and the date; the selected row highlighted and the detail card (topic, sender email, date and time, full message, `TextArea` "Internal note (admins only)", "Save note", "Mark resolved" or "Reopen"); EmptyState for an empty list; the footer without "Send feedback". Replace any text that calls the internal note a "comment"; the filter's query parameter `?filter=open|resolved|all` (default Open) and each row's selection as an anchor to `?filter={current}&feedback={id}`, which T067 builds (critic-tasks-pass-2 MINOR-4)
- [X] T006 [P] Change `design/pages/PageAdmin.html` and `.md` (HP-002): the Tabs "Catalog", "Suggestions", "Feedback" (with the Open count) and "Accounts" (no count) on `/admin`, `/admin/suggestions`, `/admin/feedback` and `/admin/accounts`, under the neutral privacy Notice; the "Slice 10 state" block's "Feedback and Accounts absent" becomes "present from slice 11"; the footer without "Send feedback"
- [X] T007 [P] Change `design/components/Footer.html` and `.md`, and `design/components/MobileNav.html` and `.md` (HP-001, D-1): "Send feedback" only for a signed-in registered user (not a visitor, not an administrator), opening the FeedbackDialog; in `MobileNav.md`, "Slice 9: No Send feedback yet" becomes the slice-11 rule (choosing it closes the menu and opens the dialog; on close focus returns to the mobile menu button, research R-13)
- [X] T008 [P] Check `design/components/FeedbackDialog.html` and `.md` against HP-001 and contracts/host.md "Send feedback": title "Send feedback", sub line "Admins read every message", Topic select with the four topics in FR-001's order and none preselected, Message `TextArea` with the placeholder "What happened, or what would help you?" and the help "Do not paste private notes. Admins see your account email with the message.", primary "Send", secondary "Cancel"; field errors under Topic and Message; the thank-you Notice "Thank you, your feedback was sent."; focus on Topic at open. Replace every text that differs
- [X] T009 Update `design/pages.md` (a "Slice 11" section) and `design/README.md` with the slice-11 structure of the Footer and mobile menu, the FeedbackDialog, the Admin Tabs, the Feedback and Accounts tabs, the DeactivateDialog and the Sign-in notice (after T003 to T008). Add the Sign-in notice "This account is deactivated. Contact the administrators." to `design/pages/PageSignIn.md` if it is missing (HP-007). Copy every changed file of `design/css/` byte for byte to `src/HT.Ui/wwwroot/css/` (record "none" if none changed). Run `DesignSyncTests` (`tests/HT.UiTests/DesignSyncTests.cs`)

### Domain (research R-01; data-model.md "Domain types")

- [X] T010 [P] Create `src/HT.Domain/Accounts/DeactivationReason.cs`, `DeactivationReasonProblem.cs` (`Missing`, `TooLong`) and `AccountDeactivation.cs` (sealed record `DateTimeOffset At`, `DeactivationReason Reason`) as data-model.md gives them (FR-023): `DeactivationReason` a readonly record struct with `MaxLength = 500`, `string Value` and `static bool TryCreate(string? text, out DeactivationReason value, out DeactivationReasonProblem? problem)`: `text?.Trim()`; null or empty after trimming → `Missing`; more than 500 UTF-16 code units → `TooLong`; otherwise the trimmed text. Follow `RejectReason` (`src/HT.Domain/Suggestions/`) for shape, but here an empty reason is a refusal
- [X] T011 [P] Create `src/HT.Domain/Feedback/` (a new namespace) with `FeedbackId.cs` (`readonly record struct FeedbackId(Guid Value)` as `HabitSuggestionId`), `FeedbackTopic.cs` (`SomethingDoesNotWork`, `IdeaForTheApp`, `CatalogContent`, `Other`, in FR-001's order), `FeedbackState.cs` (`Open`, `Resolved`), `FeedbackTextProblem.cs` (`Missing`, `TooLong`), `FeedbackMessage.cs` (`MaxLength = 1000`; empty or spaces only → `Missing`; over 1000 → `TooLong`) and `InternalNote.cs` (`MaxLength = 500`; empty → valid with a null note; over 500 → `TooLong`), each `TryCreate` trimming first (FR-001, FR-013)
- [X] T012 [P] Write `tests/HT.UnitTests/Domain/Accounts/DeactivationReasonTests.cs` and `tests/HT.UnitTests/Domain/Feedback/FeedbackMessageTests.cs` and `InternalNoteTests.cs` (after T010, T011; constitution II, FR-001, FR-013, FR-023, US1-AS2, AS3, AS7, US2-AS4, US3-AS7): null, empty, blank and spaces-only; text with surrounding spaces gives the trimmed text; 500 (or 1000) code units after trimming accepted, 501 (or 1001) refused with `TooLong`; 501 with surrounding spaces that trim to 500 accepted; a surrogate pair counts as two units; line breaks inside kept
- [X] T013 Add `public AccountDeactivation? Deactivation { get; init; }` to `src/HT.Domain/Accounts/Account.cs` (after T010; R-01, R-16), with a doc comment: null while Active; set only by the account reads; the positional members are unchanged. Add the new public Domain types to `tests/HT.ArchitectureTests/PublicSurfaceTests.cs`, and add `"HT.Domain.Feedback"` to `DomainDependencyTests.RecordsAndEvaluation` in `tests/HT.ArchitectureTests/DomainDependencyTests.cs`, the list that `ClockReadTests.RecordsAndEvaluationReadNoClockTimeZoneOrCulture` iterates (as `"HT.Domain.Suggestions"` was added); `ClockReadTests`' assembly-wide rule already covers the new types. `HT.Domain.Accounts` gets no per-namespace entry, as before. If a rule fails because the namespace really needs a forbidden type, stop and ask the owner

**Checkpoint (Domain)**: the full suite passes, every existing test unchanged. Commit.

### Schema and the account's deactivation (research R-01, R-02, R-07; data-model.md "Tables")

- [X] T014 Add `DeactivatedAt` (`DateTimeOffset?`) and `DeactivationReason` (`string?`) to `src/HT.Persistence/Identity/HtUser.cs`; create `src/HT.Persistence/Feedback/FeedbackRow.cs` (internal); change `src/HT.Persistence/HtDbContext.cs` exactly as data-model.md "Tables" gives them (after T011): `datetimeoffset NULL` and `nvarchar(500) NULL` with `SetAfterSaveBehavior(PropertySaveBehavior.Ignore)` on both (as the sign-in block and participation columns have), the check constraint `CK_AspNetUsers_Deactivation`; the table `Feedback` (`Id` `ValueGeneratedNever`, `SenderId` FK to `AspNetUsers` with `DeleteBehavior.Cascade`, `Topic` `tinyint` with `CK_Feedback_Topic` `Topic BETWEEN 0 AND 3`, `Message nvarchar(1000)`, `SentAt`, `IsResolved bit` default 0, `InternalNote nvarchar(500) NULL`), the indexes `IX_Feedback_IsResolved_SentAt_Id` on `(IsResolved, SentAt DESC, Id DESC)` and `IX_Feedback_SenderId`. Add the migration with `dotnet ef migrations add Administration --project src/HT.Persistence`. Read the generated `Up` and `Down` (`Down` drops the table, then the constraint and the two columns) and check that `HtDbContextModelSnapshot.cs` changed only by these. Leave the `CA1861` hints in the migration code (`CLAUDE.md`)
- [X] T015 Change `src/HT.Persistence/Identity/AccountStore.cs` so that `FindByIdAsync` and `FindByEmailAsync` fill `Account.Deactivation` from the two columns (after T013, T014; R-01), checking on read that both are null or both set (a fault naming no value otherwise). Change `AccountStore.ChangePasswordAsync` to return false, not throw, for Identity's `ConcurrencyFailure` (R-02); every existing result stays the same (`AccountStoreTests`, `PasswordChangeTests` pass unchanged). Change `tests/HT.UnitTests/Fakes/FakeAccountStore.cs` so that a test can deactivate a stored account (set `Deactivation`) and reactivate it, and so a hook can run once before the next `FindByIdAsync` (to stage "deactivated in between"), and a hook that runs once at the next `ChangePasswordAsync`, deactivating the account and making that call return false, so T024 can stage the password change that loses to a deactivation (the false-then-re-read path of R-02). Also give the fake a way to store an account under a given `AccountId` with a given role (for example `AddAt(AccountId, Email, Role)`; `Add` generates its own identifier today), and add to `tests/HT.UiTests/Components/Pages/PageServices.cs` a helper `SignInStored(role, email)` that signs in as `SignIn` does and stores that account under the claim's identifier in the page services' `FakeAccountStore`, so an administrator signed in through it has a stored administrator role (critic-tasks-pass-1 MAJOR-2: `KnowsEverySignedInUser` synthesizes every unknown identifier as a registered user, and the new services check the stored role, plan "Spec discrepancies" 4). Every bUnit test of a page that calls `AccountAdministrationService` or `FeedbackReviewService` signs in its administrator with `SignInStored`. Write a test of the helper in `tests/HT.UiTests/Components/Pages/` (the stored role is Administrator; the existing `SignIn` behaves as before)
- [X] T016 Write `tests/HT.IntegrationTests/Accounts/AdministrationMigrationTests.cs` on `MigrationDatabaseFixture` (after T014 and T015; plan "Risks"): migrate to the migration before `Administration`, write a slice 10 account with goals, a custom habit, participation and a waiting habit suggestion, then migrate: the columns, both check constraints, the table and both indexes exist; the existing account reads back Active (`Deactivation` null) and unchanged; inserting a half-set deactivation and a topic of 4 each fail on their constraint; deleting the account with `Sql.DeleteUserAsync` after a feedback row exists cascades. Follow `tests/HT.IntegrationTests/Community/CommunityMigrationTests.cs`. Also add to `tests/HT.IntegrationTests/Accounts/AccountStoreTests.cs`: a deactivation written directly in SQL reads back through both finds with its time and reason
- [X] T017 Create `src/HT.Application/Accounts/ActingAccountCheck.cs` (internal static) with `CheckAsync(IAccountStore accounts, ActingUser actingUser, CancellationToken ct)` returning a small internal result: `Anonymous` (no account id), `Gone` (no stored account), `Deactivated`, or `Active(Account account)`, from one `FindByIdAsync` of the acting user's own `AccountId` (R-03); add `AccountTexts.Deactivated` = "This account is deactivated." and `AccountTexts.SignInDeactivated` = "This account is deactivated. Contact the administrators." to `src/HT.Application/Accounts/AccountTexts.cs`. Its tests come through the services (T023 onwards); it is internal and `HT.Application` grants no `InternalsVisibleTo`

**Checkpoint (Phase 2)**: the full suite passes; the migration applies on every test database. Commit.

---

## Phase 3: User Story 3 - Deactivate and reactivate accounts (Priority: P1) 🎯 MVP

**Goal**: an administrator lists registered users, deactivates one with a reason and reactivates it; a deactivated
account cannot sign in, every use case refuses it, its sessions end, and its data is kept (FR-020 to FR-026, FR-030,
FR-031, HP-004 to HP-007, HP-009).

**Independent Test**: as an administrator, deactivate a registered user; sign-in with the correct password gives the
deactivated notice, a use case called with that account gives "This account is deactivated.", and after reactivation
the owner signs in and finds every goal, record, note, custom habit and suggestion unchanged.

### Account administration (research R-02, R-09, R-10, R-11)

- [X] T018 [P] [US3] Create `src/HT.Application/Administration/AdministrationTexts.cs` (public static) with every account-administration text of contracts/application-api.md and contracts/host.md "Accounts tab" and "Shared texts", word for word, in the style of `src/HT.Application/Suggestions/SuggestionTexts.cs`: the results ("Only administrators can manage accounts.", "This account does not exist.", "Administrator accounts cannot be deactivated.", "This account is already deactivated.", "This account is already active.", "Enter a reason.", "The reason can have at most 500 characters.", "Account deactivated.", "Account reactivated."), the state words "Active" / "Deactivated", "Taking part" / "Not taking part", the tab label "Accounts", the column headers, the closing line, the DeactivateDialog's titles, explanation, Reason label and placeholder, button labels, and the accessible names `DeactivateActionName(email)` / `ReactivateActionName(email)`. Record every member name in contracts/host.md "Shared texts"
- [X] T019 [US3] Create `src/HT.Application/Administration/IAccountAdministrationStore.cs`, `RegisteredAccountRecord.cs`, `AccountTarget.cs`, `AccountStateChangeOutcome.cs` and `AccountStateFilter.cs`, and the views and results `AccountListEntry.cs`, `AccountState.cs`, `AccountListResult`, `AccountDeactivateResult`, `AccountReactivateResult` with their outcome enums, as data-model.md "Ports", "Store records" and "Views" and contracts/application-api.md "`AccountAdministrationService`" give them (after T010, T017, T018; ADR 0005): private constructors, internal factories, `Message` on every result, data only on success; `AccountDeactivateOutcome` has both `Deactivated` (the acting user, step 2) and `AccountDeactivated` (the success). Each port member's doc comment states that it acts across accounts for an administrator only (ADR 0033)
- [X] T020 [US3] Create `src/HT.Application/Administration/AccountAdministrationService.cs` (after T019; FR-020 to FR-025, R-09) with the constructor `(IAccountAdministrationStore administration, IAccountStore accounts, TimeProvider clock, InstallationTimeZone defaultZone)`:
  - every member: `ActingAccountCheck` (`NotSignedIn`, `Deactivated`), then the stored role (`NotAdministrator`), before any administration store call;
  - `ListAsync(actingUser, AccountStateFilter filter, string? search, ct)`: `ListRegisteredAsync(filter)`, then the search (trimmed, `OrdinalIgnoreCase`, in the email or the public display name only while participation is on; spaces only ignored), then each row mapped to `AccountListEntry`: `RegisteredMonth` (first day of the month of `CreatedAt` in the account's own stored zone, else the default; null without `CreatedAt`), `RegisteredMonthText` ("November 2026", the existing "member since" text), `State` and `StateText`, `DeactivatedOn` in the acting administrator's zone, `DeactivationReason`, `PublicDisplayName` only while participation is on, `CommunityStateText` only while active; email order as the store gives it;
  - `DeactivateAsync(actingUser, AccountId account, string? reason, ct)`: `FindTargetAsync` (null → `NotFound`; administrator → `AdministratorAccount`; deactivated → `AlreadyDeactivated`), then `DeactivationReason.TryCreate` (`ReasonMissing`, `ReasonTooLong`), then `TryDeactivateAsync` with `_clock.GetUtcNow()`; a non-`Changed` outcome maps to the same refusals (a lost race);
  - `ReactivateAsync(actingUser, AccountId account, ct)`: `FindTargetAsync` (null → `NotFound`; active or administrator → `AlreadyActive`), then `TryReactivateAsync`, mapped the same way
- [X] T021 [US3] Create `src/HT.Persistence/Administration/AccountAdministrationStore.cs` (`internal sealed`, after T014, T019; R-02, R-09): `ListRegisteredAsync` in one statement over `AspNetUsers` with the registered-user role and the state filter, ordered by the normalized email, selecting only the record's columns; `FindTargetAsync` by primary key; `TryDeactivateAsync` one conditional `UPDATE … SET DeactivatedAt, DeactivationReason, SecurityStamp = <new>, ConcurrencyStamp = <new> WHERE Id = @id AND <registered-user role> AND DeactivatedAt IS NULL`; `TryReactivateAsync` `SET DeactivatedAt = NULL, DeactivationReason = NULL, ConcurrencyStamp = <new> WHERE … AND DeactivatedAt IS NOT NULL`; zero rows → read the target again and return `NotFound`, `Administrator`, `AlreadyDeactivated` or `AlreadyActive`. Faults become `InvalidOperationException("Saving an account state failed (SQL error N).")` with no value. Create `tests/HT.UnitTests/Fakes/FakeAccountAdministrationStore.cs` over a `FakeAccountStore` (its rows are that store's accounts), with call counts per member and a hook that runs once before the next write (to stage a lost race). In the same commit: register `AccountAdministrationService` in `src/HT.Application/ApplicationServiceCollectionExtensions.cs` and `IAccountAdministrationStore` → `AccountAdministrationStore` in `src/HT.Persistence/PersistenceServiceCollectionExtensions.cs`; add `AccountAdministrationService` and `FakeAccountAdministrationStore` to `tests/HT.UiTests/Components/Pages/PageServices.cs`; add to `tests/HT.ArchitectureTests/ApplicationDependencyTests.cs` `OnlyTheAccountAdministrationServiceMayDependOnTheAccountAdministrationStorePort` (as `OnlyTheSuggestionServicesMayDependOnTheHabitSuggestionStorePort`), to `UiDependencyTests.cs` `NoUiTypeMayDependOnTheAccountAdministrationStorePort` (its `Because` naming ADR 0033), to `PersistenceDependencyTests.cs` `TheAccountAdministrationStoreIsInternal`; in `UseCaseParameterTests.cs` add `AccountAdministrationService` to `SignedInServices` with `DeactivateAsync` and `ReactivateAsync` as ADR 0033's named exception (plan Complexity Tracking), that reason in the test; add the new public types to `PublicSurfaceTests.cs`
- [X] T022 [US3] Change `AccountService.SignInAsync` in `src/HT.Application/Accounts/AccountService.cs` and `SignInResult` in `SignInResult.cs` (FR-030, R-04): append `Deactivated` to `SignInOutcome`; add `SignInResult.Deactivated` with `AccountTexts.SignInDeactivated`, no `ActingUser`, no `PasswordVersion`; keep the order and loop (unknown email, blocked, wrong password → `Failed` with the same counting); a correct password resets the count by the same compare-and-swap save, then a deactivated account gives `Deactivated`; when that save loses and the re-read account is deactivated, check the password once more with the new version (correct → reset and `Deactivated`; wrong → count and `Failed`); a re-read active account keeps slice 1's fail-closed rule. Change `AccountService.ChangePasswordAsync` (R-02): append `Deactivated` to `PasswordChangeOutcome` in `PasswordChangeResult.cs` with a static `Deactivated` result here (T029 then adds the check at the start of the use case); on a false from the store, read the acting account again through `ActingAccountCheck` and return `Deactivated` when it is deactivated, else `CurrentPasswordWrong`. Update every existing sign-in test that enumerates `SignInOutcome`

### Tests for account administration and sign-in

- [X] T023 [P] [US3] Write `tests/HT.UnitTests/Application/Administration/AccountAdministrationServiceTests.cs` (after T021; FR-020 to FR-025, US3-AS1, AS7 to AS16, SC-005): every refusal of each member in FR-025's order (anonymous visitor, no stored account, a deactivated acting administrator, a registered user, an unknown target, then the own checks), each proving no administration store call before its check passes (call counts); deactivate's reason at 0, spaces only, 500 and 501 after trimming; a refused deactivate or reactivate changes nothing (acceptance.md AC-025 rows 05 and 09 cannot show it; plan "Risks"); a lost race on each write maps to "This account is already deactivated." / "This account is already active."; the list's filters, email order, search in the email and in a shown public name ("anna k1"), a public name not searched while participation is off, spaces-only search ignored; the registration month in Auckland (US3-AS15) and the deactivation date in Kyiv (US3-AS16) with the instants of "Conventions"; an account without a creation time gives `RegisteredMonth` and `RegisteredMonthText` null (FR-021 "none"); a deactivated account with participation on shows its name and no community state; an administrator is never in the list (the fake returns registered users only, and the service never asks for administrators)
- [X] T024 [US3] (after T022; before T029, which edits the same test file) Add to `tests/HT.UnitTests/Application/Accounts/SignInTests.cs` and `ChangePasswordTests.cs` (after T022; FR-030, US3-AS2 to AS4, R-02, R-04): a deactivated account with the correct password gives `Deactivated` with the text, no acting user and the failure count reset; a wrong password gives `Failed` and counts; during a block the correct password gives `Failed`; a deactivation staged between the password check and the save (the fake's hook) gives `Deactivated` with a correct password and `Failed` with a wrong one; a version change on an active account keeps `Failed`; the password change returns `Deactivated` when the store returns false and the re-read account is deactivated, `CurrentPasswordWrong` otherwise
- [X] T025 [P] [US3] Write `tests/HT.IntegrationTests/Administration/AccountAdministrationWorkflowTests.cs` on `HT-IT` with prefixed emails (after T021, T022; FR-020 to FR-026, US3-AS1 to AS16, SC-001, SC-004): deactivate and reactivate through the use cases with the results and list states; sign-in after deactivation (`Deactivated` with the correct password, `Failed` with a wrong one); FR-026: an account with an account name, time zone, goals, records, notes, a pause, an excusal, an ended attempt, a custom habit, a habit suggestion and participation reads back every value unchanged through its owner's use cases after deactivate and reactivate, and the same password signs in; the security stamp changes on deactivate (read with `UserManager`); the administrator target and its "already active"; the list holds no administrator (search the administrator's prefix); a deactivated account's waiting habit suggestion stays in the queue and an administrator approves it, and it is in the history after reactivation (spec Edge Cases, AC-069; `SuggestionReviewService` changed in T037); the R-11 field test: no `AccountListEntry` of the result contains the seeded account name, zone, goal name, note text, custom habit name or a figure (serialize each entry's values and search)
- [X] T026 [P] [US3] Write `tests/HT.IntegrationTests/Administration/AccountStateRaceTests.cs` on `HT-IT` (after T021, T022; spec Edge Cases, R-02): two `DeactivateAsync` calls for one account started together on separate scopes: one "Account deactivated.", one "This account is already deactivated."; two reactivations likewise; a `ChangePasswordAsync` by the owner started together with a deactivation: never an exception, never an active account afterwards, and either the password change is refused as `Deactivated` or it applied first and the deactivation still applied. Repeat each race 20 times in the test
- [X] T027 [P] [US3] Write `tests/HT.IntegrationTests/Administration/AdministrationLogTests.cs` with `LogCapture` (after T021; HP-010, R-14): deactivate with the reason "Spam display name x7" and reactivate; no captured log line contains the reason. Add `OperatorService`'s administrator creation with a deactivated registered user's email to `tests/HT.IntegrationTests/Operator/AdministratorCreationTests.cs`: the result is "email belongs to a registered user" and nothing changes (plan "Spec discrepancies" 6)
- [X] T028 [P] [US3] Write `tests/HT.ArchitectureTests/AdministrationViewMemberTests.cs` (after T019; R-11, FR-022): by reflection, `AccountListEntry` has exactly data-model.md's public members with their types, and no member of a result type in `HT.Application.Administration` has a type of `Account`, a goal, record, note, custom habit, figure, band or community view type, and no `AccountId` member except `AccountListEntry.Id`. (US2 adds the feedback views, T066)

**Checkpoint**: the full suite passes; an administrator can list, deactivate and reactivate through the use cases, and sign-in refuses a deactivated account. Commit.

### The deactivated refusal in every existing use case (FR-031, US3-AS5, research R-03; contracts/application-api.md "Changed")

For each service below: call `ActingAccountCheck` at FR-031's position (right after "You are not signed in.", or
first where the use case has none, before any other store call), take the stored account from that one read where the
service already reads the acting account (no second read), append `Deactivated` to each outcome enum, add a static
`Deactivated` result with `AccountTexts.Deactivated`, and map it through the service's internal access struct where it
has one.

**An acting user with no stored account behaves as today** in these existing use cases (critic-tasks-pass-2 MAJOR-1).
`ActingAccountCheck`'s `Gone` is not a refusal here. Only a stored account with a `Deactivation` is refused, and an
`Active` or `Gone` result continues exactly as the use case does today. That is FR-042 ("every earlier use case MUST
behave as before for active accounts") and contracts/application-api.md "Changed", which adds only the `Deactivated`
refusal. It is needed because 66 test files (88 call sites, for example the catalog seeding with
`ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator)` through `CatalogAdministrationService`,
`SuggestionDecisionTests`, `SuggestionQueueTests`) and possibly the locked AC code use acting users that no store
holds. A deactivated account is never deleted, so the refusal still covers every deactivated account. The "no stored
account → You are not signed in." rule of FR-002, FR-015 and FR-025 applies to the three new services only (T020,
T052, T062). Each service's tests add a case with an unstored acting user whose result is unchanged.

Then add to the service's unit test file a test per use case: a deactivated acting user gets `Deactivated`
with the text and the fake stores record no other call; an active user's results are unchanged. Appending `Deactivated` causes no compiler error: every switch over these outcomes in
`HT.Ui` already has a discard arm or is a statement (critic-tasks-pass-1 MINOR-2), so nothing finds them for you;
the safety net is T045 with T046's guard. A page's handling of `Deactivated` comes in T045 and T046; until then a page treats it
as it treats an unknown outcome.

- [X] T029 [US3] (after T022, same files) `AccountService` (`GetAccountDetailsAsync`; `ChangePasswordAsync`'s first check) and `ProfileService` (`GetTimeZoneAsync`, `ChangeTimeZoneAsync`, `ChangeNameAsync`, `GetProfileAsync`, `GetHomeHeadingAsync`) in `src/HT.Application/Accounts/`, with `AccountDetailsResult.cs`, `PasswordChangeResult.cs` and `ProfileResults.cs`; tests in `tests/HT.UnitTests/Application/Accounts/` (`AccountDetailsTests`, `ChangePasswordTests`, `TimeZoneTests`, `ProfileNameTests`, `HomeHeadingTests`)
- [X] T030 [P] [US3] `CommunityService.GetParticipationAsync` and `SaveParticipationAsync` in `src/HT.Application/Community/` with `CommunityResults.cs` (the public views take no acting user and are unchanged); tests in `tests/HT.UnitTests/Application/Community/`
- [X] T031 [P] [US3] `CatalogService`: add the constructor `(ICatalogHabitStore, IGoalStore, TimeProvider, IAccountStore)` in `src/HT.Application/Habits/CatalogService.cs`, keep both earlier constructors with a doc comment that they skip the deactivated check (plan Complexity Tracking); `BrowseAsync(ActingUser, …)` and `GetDetailsAsync(ActingUser, …)` check a signed-in account's state first and leave the anonymous visitor's results and the overloads without an acting user unchanged (plan "Spec discrepancies" 3); `CatalogResults.cs`; register the new constructor explicitly in `src/HT.Application/ApplicationServiceCollectionExtensions.cs` and in `PageServices.cs`; tests in `tests/HT.UnitTests/Application/Habits/` (a deactivated account browsing with "Only habits I track" off and on, an anonymous visitor unchanged). Add read counters to `tests/HT.UnitTests/Fakes/FakeCatalogHabitStore.cs` (`ListAll`, `Find`, `FindPublished` count no reads today; `WriteCount` and `SwapCount` exist) so the deactivated tests can prove no catalog read came first (critic-tasks-pass-3 MINOR-3); T032 uses them too
- [X] T032 [P] [US3] `CatalogAdministrationService` (`ListAsync`, `GetAsync`, `CreateAsync`, `EditAsync`, `PublishAsync`, both `UnpublishAsync`): add the constructor `(ICatalogHabitStore, IGoalStore, IAccountStore)`, keep the earlier one documented; `CatalogAdministrationResults.cs`; register the new constructor in `AddHtApplication` and `PageServices.cs`; tests in `tests/HT.UnitTests/Application/Habits/`
- [X] T033 [P] [US3] `CustomHabitService` (`ListAsync`, `GetAsync`, `CreateAsync`, `EditAsync`, `DeleteAsync`): add the constructor `(ICustomHabitStore, IGoalStore, IAccountStore)`, keep the earlier one documented; `CustomHabitResults.cs`; register the new constructor in `AddHtApplication` and `PageServices.cs`; tests in `tests/HT.UnitTests/Application/Habits/`. Add read counters to `tests/HT.UnitTests/Fakes/FakeCustomHabitStore.cs` (`ListAsync`, `FindAsync` count no reads today; only `WriteCount` exists), so the deactivated tests prove no custom habit of a deactivated owner was read before the check; T037 uses them too
- [X] T034 [P] [US3] `GoalService` (`StartNewGoalAsync`, `CreateAsync`, `ListAsync`, `GetAsync`, `GetCalendarAsync`) and `GoalChangeService` (`ChangeSettingsAsync`, `EndAsync`, `GetNewAttemptValuesAsync`, `StartAttemptAsync`) in `src/HT.Application/Goals/` with `GoalResults.cs` and `GoalChangeResults.cs`; tests in `tests/HT.UnitTests/Application/Goals/`
- [X] T035 [P] [US3] `RecordingService` (`RecordAsync`, `ChangeRecordAsync`, `DeleteRecordAsync`, `SaveNoteAsync`, `GetRecentNotesAsync`, `GetHistoryAsync`, `GetRecordableAsync`) in `src/HT.Application/Records/` with `RecordingResults.cs`, and `ExcusalService` (`ExcuseAsync`, `RemoveExcusalAsync`) and `PauseService` (`PauseAsync`, `ResumeAsync`, `CancelPauseAsync`, `GetPausesAsync`) in `src/HT.Application/Exemptions/` with `ExcusalResults.cs` and `PauseResults.cs`; tests in `tests/HT.UnitTests/Application/Records/` and `Exemptions/`
- [X] T036 [P] [US3] `ReportService` (`GetGoalReportAsync`, `GetGoalsOverviewAsync`, `GetDashboardAsync`) and `AttemptService` (`GetAttemptsAsync`, `GetAttemptAsync`, `GetGoalHistoryAsync`) in `src/HT.Application/Reports/` with `ReportResults.cs` and `AttemptResults.cs`; tests in `tests/HT.UnitTests/Application/Reports/`
- [X] T037 [P] [US3] `HabitSuggestionService.SuggestAsync` (add the constructor `(IHabitSuggestionStore, ICustomHabitStore, TimeProvider, IAccountStore)`, keep the earlier one documented, register the new one in `AddHtApplication` and `PageServices.cs`) and `SuggestionReviewService` (`ListQueueAsync`, `GetWaitingAsync`, `ApproveAsync`, `SaveAsDraftAsync`, `RejectAsync`, `ListHistoryAsync`) in `src/HT.Application/Suggestions/`; tests in `tests/HT.UnitTests/Application/Suggestions/`
- [X] T038 [US3] Write `tests/HT.IntegrationTests/Administration/DeactivatedActingUserTests.cs` (after T029 to T037 and T020; FR-031, R-03, constitution V): build the application with `AddHtApplication` and `AddHtPersistence` over `HT-IT`; by reflection, every public method whose first parameter is `ActingUser` on every type `AddHtApplication` registers (feedback services included once US1 and US2 add them, automatically); call each with a deactivated registered user (prefixed email) and assert `Outcome` is the enum member named `Deactivated` and `Message` is "This account is deactivated."; arguments from one sample table keyed by parameter type (an unknown parameter type fails the test with its type name, so a new use case is never skipped); a second test seeds the deactivated account's goal, record, note, custom habit and participation before the calls and checks after them that nothing changed. Add an architecture test to `tests/HT.ArchitectureTests/UiDependencyTests.cs` and `SmokeCheckDependencyTests.cs` that `HT.Ui` and `tools/HT.SmokeCheck` never call the four kept constructors (plan Complexity Tracking)

**Checkpoint**: the full suite passes; every use case with an acting user refuses a deactivated account. Commit.

### Sessions and pages (HP-004 to HP-007, HP-009, research R-05, R-13, R-17)

- [X] T039 [US3] Change `src/HT.Ui/Account/IdentityRevalidatingAuthenticationStateProvider.cs` so that `IsSecurityStampCurrentAsync` also returns false when the loaded user's `DeactivatedAt` is set (HP-006, R-05), with no extra read. Add to `tests/HT.UiTests/Account/RevalidationProviderTests.cs`: false for a deactivated account whose stamp claim is current; true for the same account after reactivation. Add `tests/HT.UiTests/Host/DeactivatedSessionHostTests.cs` (HP-006, US3-AS17, SC-002): two clients signed in as one prefixed account; after `DeactivateAsync` through the host's services, each client's next GET of `/goals` is redirected to Sign in; a sign-in post with the correct password shows the deactivated Notice and issues no session cookie
- [X] T040 [US3] Create `src/HT.Ui/Account/DeactivatedSession.cs` with `EndAsync(NavigationManager)`: `NavigateTo(navigation.Uri, forceLoad: true)` (R-17), and a test in `tests/HT.UiTests/Account/DeactivatedSessionTests.cs` with bUnit's `FakeNavigationManager` (the forced navigation to the current address). Add `DateTexts.ShortMonthYear(DateOnly)` ("Nov 2026", invariant culture) to `src/HT.Application/Accounts/DateTexts.cs` with cases in `tests/HT.UnitTests/Application/Accounts/DateTextsTests.cs` (every month, under a non-invariant current culture)
- [X] T041 [US3] Change `src/HT.Ui/Components/Suggestions/AdminTabs.razor` to the four tabs of HP-002 in order, "Catalog", "Suggestions", "Feedback", "Accounts", with "Accounts" uncounted and "Feedback" taking a count parameter that US2 fills (T068); until T068 the pages pass no Feedback count and the tab shows none (ADR 0008). Pass the tabs on `Admin.razor` and `AdminSuggestions.razor`; T043 and T067 pass them on the new pages. Update `tests/HT.UiTests/Components/Suggestions/AdminTabsTests.cs` (HP_004: four tabs, current tab, "Accounts" with no count), the Tabs assertions of `tests/HT.UiTests/Components/Pages/AdminPageTests.cs` and `AdminSuggestionsPageTests.cs`, and of `tests/HT.UiTests/Host/AdminSuggestionsHostTests.cs`
- [X] T042 [US3] Create `src/HT.Ui/Components/Administration/DeactivateDialog.razor` (`HtDialog`, after T009, T018; HP-005): the Deactivate variant (title, sub line with the email and " · {public name}" only when shown, explanation, required Reason `TextArea` with the placeholder, danger "Deactivate", "Cancel"; `ReasonMissing` and `ReasonTooLong` under the field with `aria-invalid` and `aria-describedby`; other refusals as a Notice) and the Reactivate variant (title, email, deactivation date and reason, primary "Reactivate", "Cancel"); focus on Reason or the primary button at open, Esc and × close, focus returns to the opener; `Deactivated` from the acting administrator's own refusal → `DeactivatedSession.EndAsync`. Write `tests/HT.UiTests/Components/Administration/DeactivateDialogTests.cs`: both variants' texts, the sub line with and without a name, field errors, focus at open and return, Esc and ×, and the forced navigation for a deactivated acting administrator
- [X] T043 [US3] Create `src/HT.Ui/Components/Pages/AdminAccounts.razor` at `/admin/accounts` (`@rendermode InteractiveServer`, the administrator authorization of `/admin`, after T020, T041, T042; HP-004, HP-009): the Tabs with "Accounts" current and the catalog and waiting-suggestion counts the Tabs need, read as `Admin.razor` and `AdminSuggestions.razor` read them (`CatalogCount`, `SuggestionCount` are `[EditorRequired]`; contracts/host.md "Admin Tabs": each admin page reads the counts it shows); `SegmentedControl` All · Active · Deactivated (All first) and `SearchField`, both calling `ListAsync`, the filter also taken from and written to the query parameter `?filter=all|active|deactivated` (default All), so a prerendered request can ask for it (record the parameter in contracts/host.md "Routes"); `NotAdministrator` → `Navigation.NotFound()`; `Deactivated` → `DeactivatedSession.EndAsync`; the `DataTable` (`scope="col"`) with Account, Public name ("—"), Joined (`DateTexts.ShortMonthYear(RegisteredMonth)`, "—"), Community (`CommunityStateText`, "—"), Status (`Tag` with `StateText`, and under "Deactivated" the date `DateTexts.DayMonthYear` or the format the design gives, and the reason in `.ht-muted`), the action with its accessible name; `EmptyState` for an empty list; the closing line; after a dialog success the list is read again and the result text shows as a Notice. Write `tests/HT.UiTests/Components/Pages/AdminAccountsPageTests.cs` (bUnit, `FakeAccountAdministrationStore`): columns and dashes, the Tag word, the deactivated row's date and reason, filters and search call the use case, a deactivation through the dialog with its action count, a reactivation, the closing line, `?filter=deactivated` preselects the filter, a registered user gets Not found, a deactivated acting administrator gets the forced navigation (R-17). The administrator signs in with `SignInStored` (T015). Write `tests/HT.UiTests/Host/AdminAccountsHostTests.cs`: a visitor is redirected to sign in, a registered user gets the Not found page, the administrator's prerendered page has the Tabs and its prefixed account row
- [X] T044 [US3] Change `src/HT.Ui/Components/Account/SignInForm.razor` (HP-007): `SignInOutcome.Deactivated` shows the Notice with the result's `Message`; `Failed` keeps "Email or password is not correct."; no session is issued. Add to the SignInForm bUnit tests and `tests/HT.UiTests/Host/SignInPageTests.cs`: the Notice for a deactivated account, the unchanged text for a wrong password
- [X] T045 [US3] Handle `Deactivated` in every existing page and dialog that calls a use case with an acting user, through `DeactivatedSession.EndAsync`, checked before the page's other outcome handling (R-17): the pages `Admin`, `AdminCatalogHabit`, `AdminSuggestions`, `AttemptDetail`, `Catalog`, `CatalogHabitDetail`, `Community` (participation part), `CustomHabit`, `CustomHabits`, `EditGoalSettings`, `GoalDetail`, `Goals`, `Home`, `NewAttempt`, `NewGoal`, `Profile` in `src/HT.Ui/Components/Pages/`; the components `Account/ChangePasswordForm`, `NameForm`, `TimeZoneForm`, `Community/ParticipationForm`, `Exemptions/ExcuseDialog`, `PauseDialog`, `Goals/EndGoalDialog`, `HabitChooser`, `Records/AttemptDetailBody`, `GoalDetailBody`, `NoteDialog`, `RecordDialog`, `Reports/GoalsList`, `TodayPanel`, `Suggestions/RejectDialog`, `SuggestDialog`. Static SSR pages (`Profile`, `Home` and the forms posted from them) redirect with `forceLoad` the same way. Start with `grep -rlE "@inject (UseCaseScope|ActingUserAccessor|[A-Za-z]+Service) " src/HT.Ui/Components --include=*.razor` and confirm the list
- [X] T046 [US3] Write the `Deactivated` bUnit tests of R-17 (after T045): one test per page and per dialog family in its existing test file under `tests/HT.UiTests/Components/` (render with a deactivated acting user in the page services' `FakeAccountStore`, act once where the use case is called on an action, assert the forced navigation to the current address), and `tests/HT.UiTests/Components/DeactivatedHandlingGuardTests.cs`: it lists every `.razor` file under `src/HT.Ui/Components` that injects `UseCaseScope`, `ActingUserAccessor` or an Application service, minus a named list of files that call no use case with an acting user (`RegisterForm`, `SignInForm`, with the reason), and holds an explicit map from each listed file to the test class that holds its `Deactivated` test (test class names do not follow the component names: `Admin.razor` → `AdminPageTests`, `Home.razor` → `HomeSignedInTests`, `Profile.razor` → `ProfilePageCommunityTests`; one dialog family's class may serve several files, such as `ExcuseDialog` and `PauseDialog`). It fails for a listed file with no map entry, and for a map entry whose class has no test method whose name contains `Deactivated` (found by reflection over `HT.UiTests`). Components without a test class today (`NameForm`, `TimeZoneForm`, `HabitChooser`, `AttemptDetailBody`, `GoalDetailBody`) get their `Deactivated` test either in a new class named after them or in the test class of the page that hosts them, and the map says which. The new pages and dialogs of this slice (`AdminAccounts`, `DeactivateDialog`, `AdminFeedback`, `FeedbackDialog`, `FeedbackLauncher`) join the map in the task that writes their `Deactivated` test: `AdminAccounts` and `DeactivateDialog` here (T042, T043); `FeedbackDialog` and `FeedbackLauncher` in T060 (`FeedbackLauncher` maps to `FeedbackLauncherTests`, whose test covers the dialog opened from it); `AdminFeedback` in T069. Each of those tasks adds its entries in the same commit, so the guard passes at every checkpoint

**Checkpoint**: the full suite passes; US3 works end to end on the pages (quickstart step 3, rows of `/admin/accounts` and `/sign-in`). Commit.

---

## Phase 4: User Story 4 - Deactivation suspends community participation (Priority: P1)

**Goal**: a deactivated participant leaves the bands, the band summary and catalog habit performance on the next
read, keeps its consent and name, and is back after reactivation (FR-032 to FR-034).

**Independent Test**: with a qualified participant in a band, deactivate it, read the bands and a catalog habit's
performance, then reactivate and read again.

- [X] T047 [US4] Add `AND DeactivatedAt IS NULL` (or the EF equivalent) to the one participants read of `src/HT.Persistence/Community/CommunityStore.cs` (ADR 0030, R-06); touch no other read or write. The participants read is the private `Participants(Guid? owner)` (near line 202: `TakesPartInCommunity && u.Role == Role.RegisteredUser`); the other hits of `TakesPartInCommunity` in that file are the owner's own participation read, the two participation writes and a doc comment, which do not change. Check that every community view (bands, band summary, performance) reads through `Participants`; if one does not, stop and ask the owner
- [X] T048 [P] [US4] Write `tests/HT.IntegrationTests/Community/CommunitySuspensionTests.cs` on `HT-IT-SEED` with a reset database (after T047, T020; FR-032 to FR-034, US4-AS1 to AS4, SC-003): a qualified participant "Spammy1" in band 70%+ is listed, then deactivated through `AccountAdministrationService`: the next bands read does not list it and the 70%+ count is one lower; a catalog habit with exactly 5 contributors, one of them the deactivated account, gives "Insufficient community data" and no value; after reactivation the next read lists "Spammy1" in its band again, with participation still on; while deactivated, another user saving the name "spammy1" is refused as taken. Follow `CommunityBandsWorkflowTests` and `CatalogHabitPerformanceWorkflowTests` for the seeding
- [X] T049 [P] [US4] Add a host test to `tests/HT.UiTests/Host/CommunityHostTests.cs` (after T047): a prefixed qualified participant deactivated through the host's services is absent from the prerendered `/community` page and present again after reactivation

**Checkpoint**: the full suite passes; community views exclude deactivated accounts. Commit.

---

## Phase 5: User Story 1 - Send feedback (Priority: P2)

**Goal**: a registered user sends feedback with a topic and a message from the Footer or the mobile menu (FR-001 to
FR-004, HP-001).

**Independent Test**: sign in as a registered user, send feedback, then find it stored with its time, topic, sender
and message (through `IFeedbackStore` until US2 adds the review use cases).

- [X] T050 [P] [US1] Create `src/HT.Application/Feedback/FeedbackTexts.cs` (public static) with every feedback text of contracts/application-api.md and contracts/host.md "Send feedback", "Feedback tab" and "Shared texts", word for word: `TopicText(FeedbackTopic)` ("Something does not work", "Idea for the app", "Catalog content", "Other"; throwing for an undefined value), `StateText(FeedbackState)` ("Open", "Resolved"), the send results ("Feedback is for registered users.", "Choose a topic.", "Enter a message.", "The message can have at most 1000 characters.", "Thank you, your feedback was sent."), the review results (US2), the dialog's title, sub line, labels, placeholder, help and buttons, "Send feedback", the tab label "Feedback", the column headers, "Internal note (admins only)", "Save note", "Mark resolved", "Reopen", the EmptyState texts, and the accessible names `ResolveActionName(topic, date)` / `ReopenActionName(topic, date)`. Write `tests/HT.UnitTests/Application/Feedback/FeedbackTextsTests.cs`: every constant equals the spec's literal, `TopicText` and `StateText` for each value and the throw. Record the member names in contracts/host.md "Shared texts"
- [X] T051 [US1] Create `src/HT.Application/Feedback/IFeedbackStore.cs`, `FeedbackRecord.cs`, `FeedbackFilter.cs` and `FeedbackStateChangeOutcome.cs` as data-model.md "Ports" and "Store records" give them, and `FeedbackSendResult` with `FeedbackSendOutcome` (after T011, T050): the port's doc comments state that no member reads by sender (FR-004) and that the review members act across senders for administrators (ADR 0033)
- [X] T052 [US1] Create `src/HT.Application/Feedback/FeedbackService.cs` with the constructor `(IFeedbackStore feedback, IAccountStore accounts, TimeProvider clock)` and `SendAsync(actingUser, FeedbackTopic? topic, string? message, ct)` in FR-002's order (after T051; contracts/application-api.md "`FeedbackService`"): `ActingAccountCheck`, then the stored role (administrator → `NotRegisteredUser`), then the topic (null or `!Enum.IsDefined`), then `FeedbackMessage.TryCreate`, then `AddAsync(account id, topic, message, _clock.GetUtcNow())`; it reads nothing else of the sender (FR-003)
- [X] T053 [US1] Create `src/HT.Persistence/Feedback/FeedbackStore.cs` (`internal sealed`, after T014, T051; R-07) implementing every member of `IFeedbackStore`: `AddAsync` (a new `Id`, `IsResolved = 0`, no note); `ListAsync(filter)` in one statement joined to `AspNetUsers` for the sender's email only, ordered `SentAt DESC, Id DESC`; `FindAsync`; `CountOpenAsync` (`COUNT(*) WHERE IsResolved = 0`); `TryResolveAsync` / `TryReopenAsync` each one conditional `UPDATE … WHERE Id = @id AND IsResolved = 0` (or `= 1`), zero rows → read again for `NotFound`, `AlreadyResolved` or `AlreadyOpen`; `TrySaveNoteAsync` an `UPDATE` by identifier (zero rows → false). Select only the record's columns: no `SenderId` leaves the store. Faults become `InvalidOperationException("Saving feedback failed (SQL error N).")` with no value. Create `tests/HT.UnitTests/Fakes/FakeFeedbackStore.cs` (seedable items with any dates, senders and states; the store's orders; call counts; a hook before the next write to stage a lost race or a deleted item). In the same commit: register `FeedbackService` in `AddHtApplication` and `IFeedbackStore` → `FeedbackStore` in `AddHtPersistence`; add `FeedbackService` and `FakeFeedbackStore` to `PageServices.cs`; add `OnlyTheFeedbackServicesMayDependOnTheFeedbackStorePort` (naming `FeedbackService` and `FeedbackReviewService`) to `ApplicationDependencyTests.cs`, `NoUiTypeMayDependOnTheFeedbackStorePort` to `UiDependencyTests.cs`, `TheFeedbackStoreIsInternal` to `PersistenceDependencyTests.cs`; add `FeedbackService` to `UseCaseParameterTests.SignedInServices`; add sample values for its new parameter types (`FeedbackTopic?`) to the sample table of `DeactivatedActingUserTests` (T038), which now calls `SendAsync` too; add the new public types to `PublicSurfaceTests.cs`. `ClockReadTests.DomainAndApplicationMustNotReadTheClockOrTheCurrentCulture` covers the new Application namespaces as a whole assembly; do not add them to the per-namespace list, which forbids `TimeProvider` (critic-tasks-pass-1 MINOR-3)
- [X] T054 [P] [US1] Write `tests/HT.UnitTests/Application/Feedback/FeedbackServiceTests.cs` (after T053; FR-001 to FR-003, US1-AS1 to AS7, SC-005): each refusal in FR-002's order (anonymous visitor, no stored account, deactivated, administrator, no topic, an undefined topic `(FeedbackTopic)9`, empty, spaces only, 1001 after trimming) with no `AddAsync` call; 1000 characters sent; surrounding spaces stored trimmed; the stored sender is the acting account, the time the clock's instant, the state Open; each of the four topics stored
- [X] T055 [P] [US1] Write `tests/HT.IntegrationTests/Feedback/FeedbackStoreTests.cs` on `HT-IT` with prefixed messages (after T053; R-07): `AddAsync` then `FindAsync` gives every column with the sender's email; `ListAsync` per filter in `SentAt DESC, Id DESC` order (two items of one prefix sent at 10:00 and 11:00); `CountOpenAsync` changes by one after an add and a resolve (before and after in one test); resolve, reopen, already resolved, already open, unknown; the note saved, replaced and removed (null); `TrySaveNoteAsync` on an unknown id gives false; a sender account deleted with `Sql.DeleteUserAsync` takes its feedback with it
- [X] T056 [P] [US1] Write `tests/HT.IntegrationTests/Feedback/FeedbackSendWorkflowTests.cs` on `HT-IT` (after T053; US1-AS1, FR-003, HP-010): a prefixed registered user sends "Could the week start on Sunday?" with "Idea for the app" and the store holds it with the supplied time; the sender's goals, records and notes are not read (send for an account with none and with many: same result; no read by sender exists on the port); `LogCapture` holds no line with the message text
- [X] T057 [US1] Create `src/HT.Ui/Components/Feedback/FeedbackDialog.razor` (`HtDialog`, after T009, T050, T052; HP-001, contracts/host.md "Send feedback"): title, sub line, Topic select with the four topics from `FeedbackTexts.TopicText` and none preselected, Message `TextArea` with placeholder and help, primary "Send", secondary "Cancel"; focus on Topic at open; Esc and × close and stop Esc's propagation; `TopicMissing` under Topic, `MessageMissing` and `MessageTooLong` under Message (`aria-invalid`, `aria-describedby`); `NotSignedIn` as a Notice; `Deactivated` → `DeactivatedSession.EndAsync` (R-17 and contracts/host.md "Sessions"; correct the "Send feedback" bullet of contracts/host.md, which says a Notice, in this task, critic-tasks-pass-1 MINOR-8); `Sent` shows the Notice "Thank you, your feedback was sent." and clears the form; an `OnClosed` callback for the opener to restore focus. Create `src/HT.Ui/Components/Feedback/FeedbackLauncher.razor` (`@rendermode InteractiveServer`): the "Send feedback" button and its dialog, focus back to the button on close
- [X] T058 [US1] Change `src/HT.Ui/Components/Layout/Footer.razor` (after T057; HP-001): `FeedbackLauncher` only for a signed-in user with the role claim `RegisteredUser`; remove the slice 1 comment "comes with its slice". Update `tests/HT.UiTests/Components/Layout/FooterTests.cs` (US5_AS6: a registered user sees "Send feedback"; a visitor and an administrator do not)
- [X] T059 [US1] Change `src/HT.Ui/Components/Layout/SiteNav.razor` (after T057; HP-001, R-13): a "Send feedback" menu item in the mobile menu for a registered user only; choosing it closes the menu without moving focus and opens a `FeedbackDialog` rendered outside the `@if (_open == Menu.Mobile)` block; on close focus returns to the mobile menu button. Update `tests/HT.UiTests/Components/Layout/SiteNavTests.cs` (the item for a registered user only, the dialog stays open after the menu closes, Esc closes the dialog and not the menu handler, focus return) and `tests/HT.UiTests/Host/ShellTests.cs` (the prerendered Footer of a registered user's page has "Send feedback"; a visitor's and the administrator's do not)
- [X] T060 [P] [US1] Write `tests/HT.UiTests/Components/Feedback/FeedbackDialogTests.cs` and `FeedbackLauncherTests.cs` (after T057; US1-AS8, SC-006): the texts, focus on Topic at open and back to the launcher on close, Esc and ×, each field error under its field with `aria-invalid` and `aria-describedby`, the thank-you Notice and a cleared form, the deactivated forced navigation; SC-006's action count from opening the dialog to the stored item (open, pick a topic, type, send: four actions), with `FakeFeedbackStore` showing the stored item; add the `FeedbackDialog` and `FeedbackLauncher` entries to T046's guard map

**Checkpoint**: the full suite passes; a registered user can send feedback from the Footer and the mobile menu. Commit.

---

## Phase 6: User Story 2 - Review feedback (Priority: P2)

**Goal**: an administrator lists feedback newest first with a filter and a search, reads an item with its internal
note, saves the note, resolves and reopens, and sees the Open count on the Tabs (FR-010 to FR-015, HP-002, HP-003).

**Independent Test**: with several feedback items sent at different times, list them as an administrator, check
order and filters, add a note, resolve one and reopen it.

- [X] T061 [US2] Create the views and results in `src/HT.Application/Feedback/` as data-model.md "Views" and contracts/application-api.md "`FeedbackReviewService`" give them (after T051): `FeedbackItem`, `FeedbackDetails`, `FeedbackListResult`, `FeedbackReadResult`, `FeedbackStateResult`, `FeedbackNoteResult`, `FeedbackCountResult` with their outcome enums; add the review texts to `FeedbackTexts` if T050 left any out ("Only administrators can review feedback.", "This feedback does not exist.", "This feedback is already resolved.", "This feedback is already open.", "Feedback resolved.", "Feedback reopened.", "The note can have at most 500 characters.", "Note saved.")
- [X] T062 [US2] Create `src/HT.Application/Feedback/FeedbackReviewService.cs` with the constructor `(IFeedbackStore feedback, IAccountStore accounts, InstallationTimeZone defaultZone)` (after T061; FR-010 to FR-015, R-08): every member checks `ActingAccountCheck`, then the stored role (`NotAdministrator`), then, with a `FeedbackId`, `FindAsync` (`NotFound`), before its own checks; `ListAsync(actingUser, FeedbackFilter filter, string? search, ct)` with the search (trimmed, `OrdinalIgnoreCase`, in the message, the topic text or the sender email; spaces only ignored) over the store's order; `SentOn` and `SentAtTime` in the acting administrator's zone; `GetAsync`; `ResolveAsync` / `ReopenAsync` mapping the store's outcome (a lost race too); `SaveNoteAsync` (unknown item first, then `InternalNote.TryCreate`, then `TrySaveNoteAsync`, false → `NotFound`); `CountOpenAsync` (steps 1 to 3 only, plan "Spec discrepancies" 1). In the same commit: register it in `AddHtApplication` and `PageServices.cs`; add it to `UseCaseParameterTests.SignedInServices` (no member takes an account identifier) and to the feedback port's rule of T053; add sample values for `FeedbackFilter` and `FeedbackId` to the sample table of `DeactivatedActingUserTests` (T038)
- [X] T063 [P] [US2] Write `tests/HT.UnitTests/Application/Feedback/FeedbackReviewServiceTests.cs` (after T062; FR-010 to FR-015, US2-AS1 to AS8, SC-005): every refusal of each member in FR-015's order with no store call before it passes; `ListAsync` and `CountOpenAsync` have no step 4; the list order (11:00 before 10:00; equal times by identifier descending); filters; search "PHONE-K1" matching a message and a sender email but not the third item, and nothing in Resolved; a search "catalog content" matching an item by its topic text only; a search "  phone-k1  " trimmed to the same result; spaces-only search ignored; `SentOn` and `SentAtTime` for an administrator in `Pacific/Auckland` and one without a stored zone; resolve, reopen, already resolved, already open, and a refused reopen changes nothing (plan "Risks"); a lost race on resolve gives "This feedback is already resolved."; the note at 500 and 501 after trimming, empty removes it, an unknown item with a 501-character note gives "This feedback does not exist." (AC-026 row 05); an item gone between the read and the write gives `NotFound`
- [X] T064 [P] [US2] Write `tests/HT.IntegrationTests/Feedback/FeedbackReviewWorkflowTests.cs` on `HT-IT` with prefixed messages (after T062; US1-AS1, US2-AS1 to AS8, FR-040, FR-041): send as registered users, review as the administrator: inclusion and relative order, filters, search, note, resolve, reopen; the R-11 field test: no `FeedbackItem` or `FeedbackDetails` value contains the sender's account name, goal name, note text or custom habit name; feedback of an account later deactivated stays listed with its email (spec Edge Cases); a registered user (the sender included) gets `NotAdministrator` from every member (FR-041); `LogCapture` holds no line with a message or a note text (HP-010)
- [X] T065 [P] [US2] Write `tests/HT.IntegrationTests/Feedback/FeedbackRaceTests.cs` on `HT-IT` (after T062; spec Edge Cases, R-07): two `ResolveAsync` calls for one item started together: one "Feedback resolved.", one "This feedback is already resolved."; two reopens likewise; repeat 20 times
- [X] T066 [US2] Add the feedback views to `tests/HT.ArchitectureTests/AdministrationViewMemberTests.cs` (after T061, T028; R-11): `FeedbackItem` and `FeedbackDetails` have exactly data-model.md's members, and no result type in `HT.Application.Feedback` has an `AccountId` member or a goal, record, note, custom habit, figure or community type; add the new public types to `PublicSurfaceTests.cs`
- [X] T067 [US2] Create `src/HT.Ui/Components/Pages/AdminFeedback.razor` at `/admin/feedback` and `?feedback={id}` (`@rendermode InteractiveServer`, the administrator authorization of `/admin`, after T041, T062; HP-003, HP-009): the Tabs with "Feedback" current and the catalog and waiting-suggestion counts read as on the other admin pages; `SegmentedControl` Open · Resolved · All (Open first) and `SearchField`, both calling `ListAsync`; the filter also taken from and written to the query parameter `?filter=open|resolved|all` (default Open), and each row's selection an anchor to `?filter={current}&feedback={id}`, so a prerendered request (the smoke check, T076) can read the All list and an item's detail card (critic-tasks-pass-1 MAJOR-1; record the parameter and the anchor in contracts/host.md "Routes" and "Feedback tab"); `NotAdministrator` → `Navigation.NotFound()`; `Deactivated` → `DeactivatedSession.EndAsync`; the `DataTable` (`scope="col"`) Date (`DateTexts.DayMonth(SentOn)` or the design's format), Topic, From, Message (one line, cut with … by CSS), Status `Tag`, the row action with its accessible name; `EmptyState`; selecting a row highlights it (`aria-current="true"`) and shows the detail card from `GetAsync` (topic, sender email, date and time, full message, the note `TextArea`, "Save note", "Mark resolved" or "Reopen"), each action's result text as a Notice, `NoteTooLong` under the note field; after an action the list, the selected item and the Open count are read again
- [X] T068 [US2] Fill the "Feedback" tab's Open count (HP-002, plan "Spec discrepancies" 5): `Admin.razor`, `AdminSuggestions.razor`, `AdminFeedback.razor` and `AdminAccounts.razor` each read `CountOpenAsync` and pass it to `AdminTabs` (after T043 and T067); the component calls nothing
- [X] T069 [P] [US2] Write `tests/HT.UiTests/Components/Pages/AdminFeedbackPageTests.cs` (bUnit, `FakeFeedbackStore`; after T067, T068; US2-AS9, SC-006): columns, Tags, accessible names, the selected row and its detail card, `?feedback={id}` selects a row, `?filter=all` preselects All, the Open filter is the page's default (FR-010), the forced navigation for a deactivated acting administrator, save note, resolve and reopen with their Notices and the Open count read again, filters and search call the use case, `EmptyState`; SC-006's action count from the page to a resolved item with a note (select the row, type the note, save, resolve: four actions); add to `AdminTabsTests.cs` and `AdminPageTests.cs` the "Feedback {count}" tab. The administrator signs in with `SignInStored` (T015), here and in `AdminPageTests` and `AdminSuggestionsPageTests` once T068 makes their pages call `CountOpenAsync`. In the host test, arrange a prefixed item through the host's services (`FeedbackService.SendAsync` as a prefixed registered user, then `SaveNoteAsync` and `ResolveAsync` as the host's administrator, as T039 calls `DeactivateAsync`), then GET `/admin/feedback?filter=all` and find it as Resolved, and GET its row anchor `?filter=all&feedback={id}` and find its note in the detail card. Also write in `tests/HT.UiTests/Host/AdminFeedbackHostTests.cs`: a visitor is redirected to sign in, a registered user gets the Not found page, the administrator's prerendered page has the Tabs and a prefixed item sent through the host's services. Add the `AdminFeedback` entry to T046's guard map

**Checkpoint**: the full suite passes; feedback can be sent and reviewed end to end. Commit.

---

## Phase 7: User Story 5 - Demo administration data (Priority: P3)

**Goal**: the ninth startup task creates `demo19@example.com` (deactivated) to `demo22@example.com` with three Open
and one Resolved feedback item; the smoke check verifies them (FR-050, HP-008, ADR 0035).

**Independent Test**: reset the database, run every demo task in order, list feedback and accounts as administrator.

- [X] T070 [P] [US5] Create in `src/HT.Application/Operator/` the data and types of data-model.md "Demo data" (R-12): `DemoAdministration.cs` (the four accounts with FR-050's values and day offsets, word for word), `DemoAdministrationAccount.cs`, `DemoDeactivation.cs`, `DemoFeedback.cs`, `IDemoAdministrationStore.cs`, `CreateDemoAdministrationAccountOutcome.cs` (`Created`, `AlreadyExists`), `DemoAdministrationLoadingResult.cs` and `DemoAdministrationAccountResult.cs`, following `DemoSuggestions.cs`, `IDemoSuggestionStore.cs` and the slice 10 results; add `OperatorTexts` constants only if no existing one fits ("created" and "already exists" exist; record new ones in data-model.md)
- [X] T071 [US5] Create `src/HT.Application/Operator/DemoAdministrationService.cs` with `LoadAsync(string? demoPassword, CancellationToken)` (after T070; FR-050): slice 1 FR-016's password checks and texts as `DemoSuggestionService` does, then for each account in order the absolute times as `_clock.GetUtcNow()` minus whole days, `DeactivationReason`, `FeedbackMessage` and `InternalNote` created from the data (a failure is a programming error, thrown), and one port call; `Loaded` with one `DemoAdministrationAccountResult` per account. Create `tests/HT.UnitTests/Fakes/FakeDemoAdministrationStore.cs`
- [X] T072 [US5] Add the internal `CreateAdministrationAccountAsync` to `src/HT.Persistence/Habits/DemoAccountWriter.cs` (after T014, T070; ADR 0013, R-12): in one transaction, nothing when the email exists (`AlreadyExists`); otherwise the registered-user account with the demo password, no name, the zone, the creation time and participation off (as `CreateSuggesterAsync` creates its account), its `DeactivatedAt` and `DeactivationReason` when given, and its feedback rows; read `CreateSuggesterAsync` first. Create `src/HT.Persistence/Habits/DemoAdministrationStore.cs` (`internal sealed`) over it. In the same commit as T070, T071: register `DemoAdministrationService` and `IDemoAdministrationStore` → `DemoAdministrationStore`; add `DemoAdministrationService` to the operator-services rule and `IDemoAdministrationStore` to the demo-port fences of `ApplicationDependencyTests.cs` and `UiDependencyTests.cs` (read how `IDemoSuggestionStore` is fenced), `TheDemoAdministrationStoreIsInternal` to `PersistenceDependencyTests.cs`, and the public types to `PublicSurfaceTests.cs`
- [X] T073 [P] [US5] Write `tests/HT.UnitTests/Application/Operator/DemoAdministrationServiceTests.cs` (after T071; FR-050): the password refusals; at T = `2026-12-05T08:00:00Z` the port receives exactly FR-050's values with the instants of "Conventions", in order `demo19` to `demo22`; "already exists" passed through; `DemoAdministration`'s texts equal the spec's
- [X] T074 [P] [US5] Write `tests/HT.IntegrationTests/Operator/DemoAdministrationLoadingTests.cs` on `HT-IT-SEED` with a reset database (after T072; US5-AS1 to AS5, FR-050, HP-010): run the earlier demo tasks, then demo administration loading: each account "created"; the feedback list All holds exactly the four items with their senders, topics, messages, states and dates, the Resolved item's note; the account list shows `demo19` Deactivated with its date and reason and `demo20` to `demo22` Active and "Not taking part", each with the registration month of T − 10 days in `Europe/Kyiv` (AC-062); a second run gives "already exists" and changes nothing; the community views equal those after demo suggestion loading; the Open count is 3, 2 after a resolve, 3 after a registered user sends one; `demo19` with the demo password gives the deactivated sign-in result; `LogCapture` holds no feedback message, note or reason. Follow `DemoSuggestionLoadingTests`
- [X] T075 [US5] Add the step "Demo administration loading" to `src/HT.Ui/Operator/StartupTasks.cs` after "Demo suggestion loading" (after T072; HP-008): `DemoAdministrationService.LoadAsync(configuration[DemoPasswordKey])` with the earlier demo tasks' log lines (a non-`Loaded` result logs its message; each account its email and result text; no message, note or reason), a fault logged without secrets and the start continuing (ADR 0007). Update `tests/HT.UiTests/Operator/StartupTasksDemoTests.cs` and `tests/HT.UiTests/Host/StartupLogTests.cs` to expect `demo19@example.com` to `demo22@example.com` after `demo18@example.com`, and the fault test to cover the new step
- [X] T076 [US5] Add smoke check 12, "Administration demo data", to `tools/HT.SmokeCheck/SmokeCheckRunner.cs` (after T043, T067, T075; HP-008, contracts/host.md "Smoke check 12"). The tool reads prerendered HTML only (critic-tasks-pass-1 MAJOR-1), so it uses the query routes of T043 and T067, as earlier checks use `?tab=`. Its line, after check 11: `demo administration demo19@example.com`. Its parts:
  1. A sign-in post as `demo19@example.com` with the demo password: the response shows the Notice "This account is deactivated. Contact the administrators." and sets no session cookie.
  2. Signed in as the configured administrator, as check 4 does: `GET /admin/feedback?filter=all`; `PageReader.ReadFeedbackRows(html)` gives the four demo items by their messages (`DemoAdministration`'s texts) with their topic, sender email and status (three "Open", one "Resolved"), the three Open ones newest first in the order `demo20`, `demo21`, `demo22` and their dates one day apart (the tool does not know T, as in check 11); following the Resolved row's anchor, the detail card shows the note "No action needed.".
  3. `GET /admin/accounts`; `PageReader.ReadAccountRows(html)` gives `demo19@example.com` "Deactivated" with the reason "Demo: misuse of the community display name." under its Tag, and `demo20` to `demo22` "Active" and "Not taking part", all four with the same Joined month.

  Failure reasons, in order: "deactivated demo account is not refused at sign-in", "feedback does not hold the demo items", "feedback dates do not match the demo items", "resolved demo item has no note", "accounts do not show the demo states". None names a message, note, reason or account name (HP-010). Add `PageReader.ReadFeedbackRows` and `ReadAccountRows` to `tools/HT.SmokeCheck/PageReader.cs`; keep signing in only with active demo accounts (`DemoDataService.DemoEmails`); `demo19` appears only in part 1's refused sign-in. Add the five coverage entries of `IDemoAdministrationStore.CreateDemoAdministrationAccountAsync` to `tools/HT.SmokeCheck/SmokeCheckCoverage.cs` (31 → 36): `email` (parts 1 to 3), `password` (part 1: the deactivated result needs the correct password), `profile` (part 3: listed as a registered user, "Not taking part", a Joined month), `deactivation` (parts 1 and 3), `feedback` (part 2); `CoverageTests.Ports` gains `IDemoAdministrationStore`. Record the line, the parts, the reasons and the coverage in contracts/host.md "Smoke check 12". In the same change update `tests/HT.UiTests/SmokeChecks/RunnerBehaviourTests.cs` (`GoodSite()`), `PageReaderTests.cs` (the two readers), `CoverageTests.cs` (port list, total 36), `tests/HT.UiTests/Host/SmokeCheckHostTests.cs` (exact lines and check list), and the coverage table and check 12 in `specs/003-demo-hosting/contracts/smoke-check.md`

**Checkpoint**: the full suite passes; the host runs demo administration loading as startup step 9 and the smoke
check passes against a local host with demo data (`SmokeCheckHostTests`). Commit.

---

## Phase 8: Polish & cross-cutting concerns

**Purpose**: docs, the analysis tools, mutation testing, the public API comparison and the quickstart run.

- [X] T077 [P] Update `README.md` (status line: slice 11), `docs/operations/hosted-demo.md` (`demo19` to `demo22`, the startup lines, check 12, the shared-demo note of the spec's edge cases: a reviewer can deactivate demo accounts or resolve demo feedback until the next refresh), and `CONTEXT.md` only if implementation sharpened a term. Do not edit `SPEC.md` (D-1's SPEC §3 line is the owner's, in the PR)
- [X] T078 [P] Check that every text class member name and every public type added outside data-model.md and contracts/ is recorded there (Conventions); record what is missing
- [X] T079 Run `dotnet restore HabitTracker.slnx`, then `roslynator analyze HabitTracker.slnx` (the whole solution, as the baseline was taken; slice 10's T079 ran it so) and `jb inspectcode HabitTracker.slnx --stdout -f=Text -e=WARNING --caches-home=<scratchpad>/jbcache --no-updates`; compare with the `CLAUDE.md` baseline (996 / 82 and 277). Fix every new hint that is not a known false positive; update the baseline paragraph of `CLAUDE.md` with the new counts and what remains, as slices 8 to 10 did
- [X] T080 Run Stryker from `tests/HT.UnitTests` over the whole projects (a worktree: `--since` finds nothing): `dotnet stryker --project HT.Domain.csproj` and `dotnet stryker --project HT.Application.csproj` (ADR 0022). Kill every surviving mutant in the new code (`HT.Domain.Accounts` deactivation types, `HT.Domain.Feedback`, `HT.Application.Feedback`, `HT.Application.Administration`, `ActingAccountCheck`, `DemoAdministrationService`, the changed sign-in) with a test; a `// Stryker disable` comment only for an equivalent mutant, with its reason
- [X] T081 Compare the public API with T002's baseline (research R-16): regenerate the three `roslynator list-symbols` files and diff them; every removed or changed line is a failure to fix; every added line is one of "Locked AC code"'s allowed additions, or a new type that data-model.md or contracts/ lists, in a new or an existing namespace (for example `AccountDeactivation` and `DeactivationReason` in `HT.Domain.Accounts`, and the demo administration types in `HT.Application.Operator`). Record the result in the PR description draft
- [X] T082 Run `dotnet build HabitTracker.slnx` and `dotnet test HabitTracker.slnx --nologo -v q --logger "console;verbosity=minimal"`: no warning, every test passes. Then walk quickstart.md section 3 against a fresh local database (`dotnet run --project src/HT.Ui --launch-profile https`), including the keyboard checks of step 5; note anything that differs and fix it. Section 4 stays unverified until the hosted demo runs. Done 2026-12-05 on f1c7dbc: build without warnings; Unit 4798, Architecture 349, UI 1586, Integration 456 passed; the owner walked section 3 on a fresh local database (every table row and steps 1 to 5, keyboard checks included) with no difference. Section 4 is still unverified
- [X] T083 Set slice 11's Status in `docs/roadmap.md` as its "Updating this file" section says for the state reached (after `/speckit-implement`: `implementing` stays until `/speckit-ac-tests-analyze`, which the owner starts)

---

## Dependencies & execution order

### Phase dependencies

- **Setup (Phase 1)**: no dependencies.
- **Foundational (Phase 2)**: after Setup; blocks every story. Inside it: design (T003 to T009) and Domain (T010 to
  T013) can run side by side; the schema (T014 to T016) needs T011 and T013; `ActingAccountCheck` (T017) needs T013.
- **US3 (Phase 3)**: after Phase 2. Account administration (T018 to T028) first; the refusal tasks (T029 to T037) can
  start once T017 is done, in parallel with each other, except T029, which runs after T022 and T024 (the same
  `AccountService`, `PasswordChangeResult.cs` and `ChangePasswordTests.cs`); T038 after all of them; the pages (T039 to T046) after T020
  and T029 to T037.
- **US4 (Phase 4)**: after T020 (its tests deactivate through the use case). T047 alone needs only Phase 2.
- **US1 (Phase 5)**: after Phase 2 and US3's T038 (T053 adds sample values to `DeactivatedActingUserTests`, which then
  calls `SendAsync` automatically) and T040 (`DeactivatedSession`). Independent of US4.
- **US2 (Phase 6)**: after US1 (T051, T053: the port and store), T041 (Tabs) and T043 (T068 changes `AdminAccounts.razor`).
- **US5 (Phase 7)**: T070 to T073 and T075 after Phase 2; T074 after US2 and US3 (it reads through
  `FeedbackReviewService`, `AccountAdministrationService` and sign-in); the smoke check (T076) after T043 and T067.
- **Polish (Phase 8)**: after every story.

### User story dependencies

- **US3 (P1)**: none beyond Phase 2. The MVP.
- **US4 (P1)**: US3's `AccountAdministrationService` (tests only).
- **US1 (P2)**: Phase 2, T038 and T040 of US3.
- **US2 (P2)**: US1's port and store; US3's Tabs change and Accounts page.
- **US5 (P3)**: the services of US1 to US3 for T074, and the pages of US2 and US3 for its smoke check.

### Within each story

- Texts, records and ports before services; a service, its port's store and fake, and their registrations in one
  commit; tests with or right after their code; pages after their use cases.
- The commit groups of "Conventions, Commits" are never split.

## Parallel opportunities

- Phase 2: T003 to T008 together; T010 and T011 together, then T012; T016 after T015.
- US3: T018 first, then T019 to T022 in order; T023 and T025 to T028 together after T021 and T022, T024 after T022; T030 to T037 together, T029 after T024 (each its own
  service and test files; they share only `ApplicationServiceCollectionExtensions.cs` and `PageServices.cs` lines, for
  T031 to T033 and T037: merge those lines by hand).
- US4: T048 and T049 together.
- US1: T050 at once; T054 to T056 together after T053; T060 after T057.
- US2: T063 to T065 together after T062.
- US5: T070 at once; T073 and T074 together.
- Polish: T077 and T078 together.

### Parallel example: User Story 3, the refusal

```text
T029 AccountService + ProfileService       T033 CustomHabitService
T030 CommunityService                      T034 GoalService + GoalChangeService
T031 CatalogService                        T035 RecordingService + ExcusalService + PauseService
T032 CatalogAdministrationService          T036 ReportService + AttemptService
                                           T037 HabitSuggestionService + SuggestionReviewService
then T038 DeactivatedActingUserTests over all of them
```

### Parallel example: User Story 1

```text
T050 FeedbackTexts
T051 → T052 → T053 (one commit: port, service, store, fake, registrations, rules)
then together: T054 FeedbackServiceTests, T055 FeedbackStoreTests, T056 FeedbackSendWorkflowTests
```

## Implementation strategy

### MVP first (User Story 3)

1. Phase 1 and Phase 2.
2. Phase 3 (US3): account administration, sign-in, the refusal in every use case, sessions, the Accounts tab.
3. Stop and validate: deactivate an account, check sign-in, a use case and a session; reactivate and check the data
   (quickstart step 3 and 4).

### Incremental delivery

1. US3 → the lever against misuse works and is enforced below the UI.
2. US4 → community views exclude deactivated accounts.
3. US1 → registered users send feedback.
4. US2 → administrators review it; the Tabs show the Open count.
5. US5 → demo data and smoke check 12.
6. Polish → docs, analysis, Stryker, API comparison, quickstart.

Each checkpoint is a commit with the full suite green. The owner then starts `/speckit-ac-tests-write` and
`/speckit-ac-tests-analyze`.
