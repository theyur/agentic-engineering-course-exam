---

description: "Task list for slice 9, community"
---

# Tasks: Community

**Input**: Design documents from `specs/010-community/`: [plan.md](plan.md), [spec.md](spec.md),
[research.md](research.md), [data-model.md](data-model.md), [contracts/application-api.md](contracts/application-api.md),
[contracts/host.md](contracts/host.md), [quickstart.md](quickstart.md); [ADR 0028](../../docs/adr/0028-community-figures.md),
[ADR 0029](../../docs/adr/0029-demo-community-loading.md), [ADR 0016](../../docs/adr/0016-time-zones.md),
[ADR 0018](../../docs/adr/0018-evaluation-on-read-and-demo-history.md), [ADR 0020](../../docs/adr/0020-derived-figures-on-read.md),
[ADR 0024](../../docs/adr/0024-excusal-and-pause-rules.md), [ADR 0025](../../docs/adr/0025-goal-change-rules.md),
[ADR 0027](../../docs/adr/0027-attempts-and-per-attempt-settings-versions.md).

**Prerequisites**: `acceptance.md` and `tests/HT.AcceptanceTests/Features/F010/` are locked (2026-11-28). No task edits
them, the lock files, the run records or anything under `tests/HT.AcceptanceTests`.

**Tests**: required. The constitution (II, III, V) and `CLAUDE.md` make unit, integration, architecture and
selective UI tests part of done, so every story phase has test tasks. xUnit v2 everywhere, hand-written fakes,
`FakeTimeProvider`, no mocking library (ADR 0006). Acceptance step definitions are not tasks here: the owner starts
`/speckit-ac-tests-write` and `/speckit-ac-tests-analyze` after `/speckit-implement` (plan, Work order 9).

**Organization**: Phase 2 holds what several stories share:

- the whole design step and ADR 0030 (plan, Work order 1);
- the whole Domain step: `PublicDisplayName`, `CommunityParticipation`, the bands, the window, `CountedResults`,
  `CommunityFigures` and `CatalogHabitPerformance`, with their boundary tests (Work order 2);
- the storage every story reads or writes: the `Community` migration, `ICommunityStore` with its facts, the internal
  `CommunityStore`, `FakeCommunityStore` and the port's fences (Work order 3 and 4, store part);
- `CommunityTexts`, the views and the results, which every story's use cases return (Work order 3, shared part).

After Phase 2 nothing calls the store yet. Each story phase then adds its `CommunityService` members, their tests,
its components and its pages.

The plan's rule that steps 3 and 4 are verified and committed together exists so that `ValidateOnBuild` never meets
a registered service whose port has no implementation. The tasks keep that rule at a finer grain: `ICommunityStore`
lands in one commit with `CommunityStore`, `FakeCommunityStore` and its registration (Phase 2); `CommunityService` is
registered in US1, once its port has an implementation; `IDemoCommunityStore` lands in one commit with
`DemoCommunityStore`, `FakeDemoCommunityStore`, `DemoCommunityService` and both registrations (US6).

The story phases follow the spec's priorities, with these moves:

- US1, US2 and US5 are P1. US1 comes first: without consent nobody appears in a view. US5 (privacy) comes after US4,
  because its tests cover every use case of US1 to US4 and every page.
- US3 (P2) follows US2, whose window and qualification it builds on.
- US4 (P2) builds the Community page, the navigation and the visitor Home's section from the views of US2 and US3,
  so it follows both. The spec's independent tests of US2 and US3 are use-case reads, so neither needs the page.
- US6 (P2, demo) comes last, because its smoke check reads the Community page (US4) and the Profile's Community tab
  (US1).

## Format: `[ID] [P?] [Story] Description`

- **[P]**: the task can run in parallel with the other [P] tasks of its group (they touch different files), once
  the tasks it names as dependencies are done.
- **[Story]**: the user story from spec.md (US1 to US6).
- Paths are relative to the repository root.

## Conventions for every task

- Build with `dotnet build HabitTracker.slnx`. `TreatWarningsAsErrors` is on, so a warning is a failure.
- Use the names in [contracts/application-api.md](contracts/application-api.md) and [data-model.md](data-model.md).
  Every use-case method and every port method is `async` and takes a `CancellationToken` last. The Domain functions
  and the pure formatters (`CommunityTexts`, `DemoCommunity.For`) are synchronous. Services use an explicit
  constructor with private fields, not a primary constructor (an unread primary-constructor parameter is CS9113, an
  error here).
- The design artifacts stay the contract (constitution, Governance: "never by silent divergence"). A task that adds a
  public member, or settles a text or layout the design artifacts leave open, records it in the same task, in the
  document it names.
- Glossary names, verbatim (constitution I, plan Constitution Check I): `PublicDisplayName`, `CommunityParticipation`,
  `CommunityParticipant`, `ConsistencyBand`, `CountedResult`, `Rolling30DayWindow`, `CommunityConsistency`,
  `CatalogHabitPerformance`, contributor (`Contributors`), demo community loading. The personal figure stays
  `Consistency`; the community figure is always `CommunityConsistency` and is never shown as a percentage. The words
  "rank", "score", "leaderboard", "top", "percentile" and "share" (for a community consistency) appear in no name,
  text or comment of this slice.
- Take message texts from the constants: `CommunityTexts` (new, T033), and the existing `AccountTexts.NotSignedIn`,
  `CatalogTexts`, `OperatorTexts`. Never retype one. `CommunityTexts.CatalogHabitNotFound` is the same constant as
  `CatalogTexts.NotFound` (plan "Spec discrepancies" 1). Tests assert the literal text from spec.md, so a typo in a
  constant fails a test.
- Every band label, count text ("1 participant", "{n} participants", "{n} contributors"), "Insufficient community
  data", "fewer than 5", Notice, rule, help and card line comes from `CommunityTexts` (HP-006). No component builds a
  text, computes a band, a qualification or the 5-contributor minimum (HP-008). Numbers use the invariant culture.
- Time and culture stay out of `HT.Domain` and `HT.Application` (constitution II; `ClockReadTests`):
  - time enters only as `TimeProvider` in the services, read once per call as `_clock.GetUtcNow()`, and as an
    instant or date parameter in Domain;
  - a goal's current date is `GoalTimeline.CurrentDate` on its own timeline (ADR 0016). The record read starts at
    `Rolling30DayWindow.RecordsFrom(UTC date of now)`, computed once per call;
  - names compare by `ToUpperInvariant` and ordinal comparison, never by a culture.
- No NodaTime type appears in any public or protected signature of `HT.Domain` or `HT.Application` (ADR 0017).
- Bands compare exactly: `ConsistencyBands.Of` with integer arithmetic, `OfMean` with `BigInteger` (R-03). No
  `double`, `decimal` or rounding anywhere on the way to a band.
- Privacy (constitution III, FR-005, FR-016, FR-017):
  - the participation members check, in order, no account id, role, stored account (`IAccountStore.FindByIdAsync`,
    the only `IAccountStore` call in `CommunityService`), before any name check or `ICommunityStore` call, and pass
    only the acting user's `AccountId` to the store. No member of `CommunityService` takes an `AccountId`;
  - the view members take no acting user and give the same content to every audience (FR-011). They are the
    constitution III exception of plan.md's Complexity Tracking and ADR 0030 (T011);
  - `ReadParticipantsAsync` loads only accounts with `TakesPartInCommunity = 1` and the registered-user role, only
    goals on catalog habits, records without notes, endings without notes, excusals and pauses without reasons, and no
    email, account name or goal own name (R-04). Its facts never leave `CommunityService`: views and results carry
    only names, bands, counts, catalog habit names and the catalog habit's `HabitId`;
  - qualification and the 5-contributor minimum are applied in `CommunityFigures`; `CatalogHabitPerformance` has no
    field for a value below the minimum;
  - no note, custom habit name, recorded amount or public display name goes into a log template, an exception
    message or an error page (HP-011). `CommunityService`, `CommunityStore` and `DemoCommunityService` log nothing.
    Mapping faults name no value. A refusal carries no input value.
- Nothing derived is stored or cached (ADR 0018, ADR 0020). Bands, contributor counts and aggregates are computed on
  every read. The table holds consent and the kept name only.
- **Locked AC code** (FR-018, FR-030, plan "Constraints" and "Risks"): no existing constructor, method signature,
  positional record or port member of `HT.Domain`, `HT.Application` or `HT.Persistence` changes, and no existing port
  gains a member. Only these are added to existing types:
  - the three `HtUser` properties (T027);
  - the constant `OperatorTexts.DemoDisplayNameTaken` (T071);
  - internal members of internal `HT.Persistence` types, which the AC code cannot see, so they are compile-safe:
    `GoalMapping.ToGoal` (T028), the `HabitMapping.IsUniqueIndexViolation` overload that names the index (T028),
    `DemoAccountWriter.CreateParticipantAsync` and the internal change of `CreateUserAsync` (T073). Each keeps the
    existing members' behaviour.

  Everything else is a new type in a new namespace or a new port. A new public type that data-model.md does not list
  is recorded there by the task that creates it. If a task seems to need more, stop and ask the owner. The locked
  F001, F002, F004, F005, F007, F008 and F009 AC code must keep compiling, and nobody reads it. The smoke check tool
  (`tools/HT.SmokeCheck`) is outside that rule.
- Every earlier use case behaves as before (FR-018). A test that fails after a change is a regression to fix, unless
  this file names it as a test that changes on purpose:
  - the Profile tab lists and Community absences of T045 (`ProfilePageGoalHistoryTests`) and T046 (`ProfilePageTests`);
  - the card lists and card absences of T056 (`CatalogHabitDetailTests.cs` near lines 120, 165 and 178);
  - the section heads and Community absences of T064 (`HomeVisitorTests.cs` near lines 55 and 134);
  - the exact link lists of T060 (`SiteNavTests`);
  - the startup and smoke-check lines and coverage counts of T077 and T079.
- Test instants are UTC literals worked out by hand from the spec's local times, never computed by the code under
  test. The spec's scenarios use zone UTC unless they say otherwise. The read time is **Monday 30 November 2026,
  12:00**, `2026-11-30T12:00:00Z` (spec "What acceptance tests can reach"). For example:
  - a daily result of Friday 27 November ends at `2026-11-28T00:00:00Z` and is final from `2026-11-30T00:00:00Z`, so
    at the read time 18 to 27 November are final and 28 and 29 November are Pending (US2-AS1);
  - the window at the read time is 31 October to 29 November; at Wednesday 2 December 12:00
    (`2026-12-02T12:00:00Z`) it is 2 November to 1 December (US2-AS15);
  - a read at `2026-11-29T23:59:59Z` and at `2026-11-30T00:00:00Z` moves the window by one day and makes 27 November
    final at the second instant only;
  - a goal in Pacific/Auckland (UTC+13 in November) has the current date Tuesday 1 December at the read time
    (AC-036); a goal in a zone 10 hours behind UTC has Monday 30 November at the read time and Sunday 29 November at
    `2026-11-30T09:59:59Z`.
- Goals with past results are created at an earlier supplied time, then recorded, excused, paused, changed, ended
  and read at later ones, by moving a `FakeTimeProvider` forward. A goal's start date is never in the past (slice 4).
  Only unit tests that seed `FakeCommunityStore` with Domain `Goal`s, demo community loading, and T059's synthetic
  load (through slice 5's `IDemoHistoryStore`, the port that writes demo accounts with past goals and records, as
  `Records/DemoHistoryLoadingTests` resolves it) write past facts directly.
  - In unit tests each test owns its world and its clock.
  - In integration tests, never set or advance the fixture's shared `Clock` (`DatabaseFixture.Clock`,
    `SeedDatabaseFixture.Clock`). A test that needs another time builds its own provider with its own
    `FakeTimeProvider` over the fixture's `ConnectionString`, as `Records/RecordReadTests.BuildServices` does. On
    `HT-IT-SEED`, such a test first resets the database with `HtDatabase.ResetAsync`, as `ResetAndBuildAsync` does.
- Pages use only `design/` tokens and `ht-` classes, and follow the structure and wording of their `design/` preview
  after the design tasks of Phase 2 (constitution IV). Parts of slices 10 and 11 stay absent (ADR 0008): the Admin
  Accounts page gets no public display name or community column (D-8).
- Static pages call use cases through the page's scope as the existing static pages do. `BandList` is the one
  Interactive Server island of this slice; it is given its `BandView`s as parameters (R-09), reads nothing itself,
  and its parameters stay JSON-serializable (strings, ints, an enum, lists). This is a new pattern beside slice 6's
  rule that islands read their own data; T051 records it in `design/pages.md`'s slice-9 section.
- Never read, print or embed a secret. That includes the `Operator:*` User Secrets values.
- No `InternalsVisibleTo` in `HT.Domain`, `HT.Application` or `HT.Persistence` (ADR 0010; `AcSurfaceTests`).
  `CommunityStore`, `DemoCommunityStore` and `DemoAccountWriter` are internal and are tested through the public use
  cases and stores, or through the DI container as the existing store tests do.
- Databases:
  - integration tests use `HT-IT` (`DatabaseFixture`), `HT-IT-SEED` (`SeedDatabaseFixture`) and the migration
    fixture (`MigrationDatabaseFixture`);
  - host tests use `HT-UI` and its derived databases;
  - no test touches `HT` or `HT-AC`.

  Tests in shared databases use account emails, public display names, habit names and goal names with their own
  prefix. Community views cover every participant and Published catalog habit of the database, so tests in a shared
  database check by inclusion, exclusion, band and relative order of their own names, never by totals. A test that
  checks totals (the band summary, an empty community, demo community loading) resets its database first.
- Commit only at a checkpoint, with the full suite green (constitution V). These land in the same commit, so
  `ValidateOnBuild` and the compiler never meet an unregistered service or an unimplemented port:
  - `ICommunityStore`, its facts, `FakeCommunityStore`, the migration, `CommunityStore`, its registration and the
    port's architecture rules (Phase 2, T025 to T029);
  - `CommunityService`, its registration, its bUnit registration and its architecture rules (US1, T037, T038);
  - `DemoCommunityService`, `IDemoCommunityStore`, `FakeDemoCommunityStore`, `DemoAccountWriter.CreateParticipantAsync`,
    `DemoCommunityStore`, their two registrations and the port's fences (US6, T071 to T074).

  The bUnit services in `tests/HT.UiTests/Components/Pages/PageServices.cs` are registered by hand and are not built
  with `ValidateOnBuild`. They hold what the pages resolve: `CommunityService` and `FakeCommunityStore` join them.
  Plan Work order step 3 also names `FakeDemoCommunityStore` there; no page resolves it, and slices 6 to 8 kept every
  demo store out, so it is not added (the same reading as slice 8's tasks).
- A search for callers or tests of a type excludes the AC project:
  `grep -rnw "<Type>" tests --include=*.cs --exclude-dir=HT.AcceptanceTests`. The `--exclude-dir` is required:
  without it the search enters the AC project's off-limits folders (`CLAUDE.md`).
- The pre-commit architecture gate stays on. Never use `--no-verify`.

---

## Phase 1: Setup (shared infrastructure)

**Purpose**: the roadmap state and a baseline of the public API.

- [X] T001 Set slice 9's Status to `implementing` and `updated_at` to today in `docs/roadmap.md`, in the first code commit (plan, Work order 1, "Roadmap status"). `/speckit-tasks` set it to `tasks ready`
- [X] T002 [P] Save the public API baseline of `HabitTracker.slnx` before any code change (plan "Risks", FR-018):
  - run `dotnet restore HabitTracker.slnx`;
  - write `roslynator list-symbols HabitTracker.slnx --projects HT.Application --visibility public --depth member`, and the same for `HT.Domain` and `HT.Persistence`, into three files in the session scratchpad, never in the repo. T083 compares them.

  If T083 finds the files missing (a reboot or a later session), it regenerates them from the branch's merge base with `master` (`git merge-base HEAD master`) in a temporary `git worktree` under the scratchpad, running `dotnet restore HabitTracker.slnx` there first (Roslynator needs it, `CLAUDE.md`), and removes that worktree afterwards.

**Checkpoint**: `dotnet build HabitTracker.slnx` passes.

---

## Phase 2: Foundational (blocking prerequisites)

**Purpose**: everything several stories need: the design changes and ADR 0030; the Domain with its boundary tests;
the storage; the texts, views and results.

**⚠️ CRITICAL**: no story work starts until this phase is complete.

### Design first (constitution IV, ADR 0008; spec "Design changes before build"; research R-09)

Two kinds of edit, as in slices 1, 2 and 4 to 8:

- Texts that disagree with the spec or `CONTEXT.md` are **replaced** everywhere (for example `PageHabitDetail`'s card
  sentence, which says "consistency" for a community figure).
- A **slice-9 state** is **added** beside the full preview, as a "Slice 9 state" block after the slice-8 one. The full
  previews stay whole, because they are the design source of slices 10 and 11.

- [X] T003 [P] Add the slice-9 state to `design/pages/PageCommunity.html` and `.md` (HP-002, contracts/host.md "Community page"): the `heading-1` "Community" with "Last 30 days · only people who opted in"; the five Notice variants of US4-AS5 (in a band "You take part as Anna K. · your band now: 90%+" with "Change in Profile"; in no band, with the full "not in a band yet: …" sentence; "You do not take part." with "Take part"; "Register and opt in to appear here." with "Register"; the administrator with no Notice); the card "Consistency Bands" with "{n} participants · names in alphabetical order", n counting participants in a band; the BandList with an empty band ("No one in this band yet.") and a band with "+ N more" collapsed and expanded; the card "How bands work" with its first rule replaced by "Your band shows how many of your finalized results were met over the last 30 days, across your goals on catalog habits." [D-2]; the section "Catalog habit performance" with the sentence replaced by "Combined results of participants with goals based on each catalog habit. Shown only with 5 or more contributors.", the `DataTable` (Catalog habit, Band, Contributors, `scope="col"`) with every Published habit in name order [D-7], an "Insufficient community data" / "fewer than 5" row, and the "No catalog habits yet." state
- [X] T004 [P] Add the slice-9 state to `design/pages/PageProfile.html` and `.md` (HP-003, contracts/host.md "Profile, Community tab"): the Tabs Account · Community · Goal history · Custom habits; the left card with the Toggle "Take part in community comparison" in its form variant (T009) and the help "Off by default. When you stop, you are removed from bands and statistics; your private history stays.", the `TextField` "Public display name" with "Shown in Consistency Bands. Your email is never shown.", "Save" and "Cancel"; the two saved Notices above the form ("You take part in community comparison.", "You no longer take part. Your private history stays."); the four refusals under the field (`aria-invalid`); the right card "What others can see" with its three lines and "Your band now" followed by the band in a `.ht-num` element, plus the forms "Not in a band yet" and "You do not take part."; an administrator's Profile without Tabs
- [X] T005 [P] Add the slice-9 state to `design/pages/PageHomeVisitor.html` and `.md` (HP-004, contracts/host.md "Visitor Home"): the last section "Community" after "Popular in the catalog", with "Open Consistency Bands →" (`/community`), the BandSummary's four `.ht-band`s with "{n} participants" ("1 participant" for one), and "Last 30 days · people who opted in · names listed alphabetically, never ranked."; a second state with no participant ("0 participants" each)
- [X] T006 [P] Change `design/pages/PageHabitDetail.html` and `.md` (HP-005, contracts/host.md "Catalog habit page"): replace the community card's sentence with "Combined results of people who opted in and have goals on this habit. Shown only with 5 or more contributors." everywhere (constitution I); add the slice-9 state with the card in the right column for a visitor, a registered user and an administrator, in both forms ("90%+ band · 5 contributors" and "Insufficient community data"), and with the card shown also when the habit has no suggestions and the user no goals on it
- [X] T007 [P] Add slice-9 notes to `design/components/TopNav.html` / `.md` and `design/components/MobileNav.html` / `.md` (HP-001, contracts/host.md "Navigation"): "Community" (`/community`) after "Catalog" for visitors, registered users and administrators (before "Admin"), `aria-current="page"` on the Community page and its sub-paths, and the MobileNav icon `users` (`design/icons/users.svg` exists)
- [X] T008 [P] Change `design/components/BandList.html` / `.md` and `design/components/BandSummary.html` / `.md` (HP-002, HP-004, plan "Spec discrepancies" 3): BandList gets one slice-9 state, each band's first 6 names and a "+ N more" button with `aria-expanded` and `aria-controls` that shows the rest, replacing the two previews that disagree ("+ 6" as muted text, "+ 5 more" as a link); the empty band "No one in this band yet."; each band named in words. BandSummary gets the slice-9 note: four counts in band order, "1 participant" / "{n} participants", counting only participants in a band
- [X] T009 [P] Add the form variant to `design/components/Toggle.html` and `.md`, and its styles to `design/css/ht-components.css` (plan "Spec discrepancies" 2, R-09): a native `<input type="checkbox" role="switch" class="ht-toggle">` with a visible label, styled by `:checked` and `:focus-visible` from tokens only, posting with the form and needing no script. State in `Toggle.md` that this variant is the checkbox its own rule asks for inside a form with "Save", and that `PageProfile`'s Community tab uses it
- [X] T010 Update `design/pages.md` and `design/README.md` with the slice-9 structure of the Community page, the Profile's Community tab, the visitor Home, the catalog habit page and the navigation, and the Toggle's form variant (after T003 to T009). Copy every changed file of `design/css/` byte for byte to `src/HT.Ui/wwwroot/css/`. Run `DesignSyncTests` (`tests/HT.UiTests/DesignSyncTests.cs`)
- [X] T011 [P] Write `docs/adr/0030-community-reads.md`, "Community reads: one read of consenting participants' catalog-habit facts" (plan, Constitution Check "Decision Discipline", Complexity Tracking; R-04): the decision (one consent-scoped read, three statements, fenced to `CommunityService`); the constitution III exception (first and second bullets) for the five view use cases, with its mitigations and the tests that replace the denial tests (AC-052 and unit tests across audiences, the HP-010 views test); R-04's Carried / Not carried / Leaving the Application lists; the two rejected alternatives (per-owner reads, a stored projection) with their reasons; slice 11's deactivation as a later user of the read. Use the format of the latest ADRs (`docs/adr/0028-community-figures.md`, `0029-demo-community-loading.md`); `docs/adr/` has no index to update. Link it from plan.md where it names ADR 0030

### Domain (`src/HT.Domain/Community/`, a new namespace; research R-01 to R-03)

- [X] T012 [P] Create `PublicDisplayName.cs`, `PublicDisplayNameProblem.cs` and `CommunityParticipation.cs` in `src/HT.Domain/Community/` as data-model.md gives them, following `src/HT.Domain/Habits/HabitName.cs` (FR-002 steps 3 to 5, R-01): `MaxLength = 30`; `TryCreate(string? text, out PublicDisplayName name, out PublicDisplayNameProblem problem)` trims, then gives `Missing`, `TooLong` (more than 30 UTF-16 code units, counted as `AccountName` counts them) or `ContainsAt`, in that order; `Key` is `Value.ToUpperInvariant()`; `KeyOf(string text)`; `Order` compares keys with `string.CompareOrdinal`; equality and hash by key, ordinally; `ToString()` gives `Value`. `CommunityParticipation(bool TakesPart, PublicDisplayName? Name)` with `static None`
- [X] T013 [P] Create `ConsistencyBand.cs`, `CommunityConsistency.cs`, `CommunityRules.cs` and `ConsistencyBands.cs` in `src/HT.Domain/Community/` (FR-007, FR-010, FR-014, R-03): the enum `NinetyPlus`, `SeventyPlus`, `FiftyPlus`, `BelowFifty` in band order; `CommunityConsistency(int Met, int Counted)`; `CommunityRules.WindowDays = 30`, `MinimumCountedResults = 10`, `MinimumContributors = 5`; `ConsistencyBands.Of(int met, int counted)` with R-03's integer comparisons (`met · 10 ≥ 9 · counted`, `met · 10 ≥ 7 · counted`, `met · 2 ≥ counted`), throwing `ArgumentOutOfRangeException` for `counted ≤ 0`, `met < 0` or `met > counted`; `OfMean(IReadOnlyList<CommunityConsistency> consistencies)` over the least common multiple of the counted values as `BigInteger`, throwing for an empty list or an invalid community consistency. No message names a value
- [X] T014 [P] Create `Rolling30DayWindow.cs` and `CountedResult.cs` in `src/HT.Domain/Community/` (FR-006, R-02): `Rolling30DayWindow(DateOnly First, DateOnly Last)`, `Of(DateOnly currentDate)` giving `currentDate − 30` to `currentDate − 1`, `Contains(DateOnly date)`, `RecordsFrom(DateOnly utcDate)` giving `utcDate − 38`; `CountedResult(HabitId Habit, bool IsMet)`, which carries no date, value or goal
- [X] T015 Create `src/HT.Domain/Community/CountedResults.cs` (after T014; FR-006, FR-013, D-2, D-3, R-02): `Of(Goal goal, IReadOnlyList<GoalRecord> records, GoalExemptions exemptions, DateTimeOffset now)` with R-02's seven steps: none for a goal not on a catalog habit (`goal.Habit.Kind != HabitKind.Catalog`); `GoalTimeline.CurrentDate(goal, now)`, none when null; the window `Rolling30DayWindow.Of(current)`; `GoalTimeline.TryEntries(goal, current − 36, current − 1, out entries)` (every attempt, no date outside an attempt, ADR 0027); keep an entry only when its `LastDate` is in the window (a week by its Sunday); evaluate it exactly as the History does, with the target of `GoalTimeline.VersionOf(goal, entry.FirstDate)`, its records from `FirstDate` to `LastDate`, `exemptions.ExemptionOf(entry, kind)` and `Evaluator.Evaluate(..., now, exemption)`; keep Met, Failed and Missed only, `IsMet` for Met. Read how the History path calls `Evaluator` and `GoalExemptions` first (`EntryViews.Of` in `src/HT.Application/Records/EntryViews.cs`, which `GoalEvaluation` delegates to: the entry's target, `exemptions.ExemptionOf(entry, target.ScheduleKindOf)`, then `Evaluator.Evaluate` over the records' values) and use the same calls, so a result counts here exactly when it is final and not exempt in the goal's own report. Change no existing member
- [X] T016 Create `CommunityParticipant.cs`, `BandMembers.cs`, `CatalogHabitPerformance.cs` and `CommunityFigures.cs` in `src/HT.Domain/Community/` (after T012, T013, T015; FR-007 to FR-010, FR-014, FR-015, FR-017, R-03): `CommunityParticipant(PublicDisplayName Name, IReadOnlyList<CountedResult> Results)` with no account identifier; `BandMembers(ConsistencyBand Band, IReadOnlyList<PublicDisplayName> Names)`; `CatalogHabitPerformance` with `IsSufficient`, `Band`, `Contributors`, `static Insufficient` and `static Sufficient(ConsistencyBand band, int contributors)` throwing below `MinimumContributors`, and no other way to set `Band` or `Contributors`; `CommunityFigures.Of(participants)` giving `Bands` (always four, in band order, names sorted by `PublicDisplayName.Order`), `InABand`, `PerformanceOf(HabitId habit)` (contributors are qualified participants with at least one counted result on the habit; `Sufficient` with the band of `OfMean` over each contributor's `CommunityConsistency` on the habit, all their goals on it together, from 5 contributors; `Insufficient` below), and `static BandOf(CommunityParticipant participant)` (null below 10 counted results)

### Domain tests (constitution II, SC-002, SC-003; research R-10)

- [X] T017 [P] Write `tests/HT.UnitTests/Domain/Community/PublicDisplayNameTests.cs` (after T012; FR-002 steps 3 to 5, US1-AS3 to AS7): null, empty and blank give `Missing`; "  Anna K.  " gives "Anna K."; 30 code units after trimming accepted, 31 refused with `TooLong`, 31 with surrounding spaces that trim to 30 accepted; a surrogate pair counts as two units; "@" at the start, the middle and the end gives `ContainsAt`, "anna@example.com" and "Anna @ home" too; 31 characters with an "@" gives `TooLong` (the check order); "Anna K." and "anna k." have the same key and are equal; `Order` sorts "anna K.", "Bohdan", "Chen W." in that order; `KeyOf` trims and upper-cases; `CommunityParticipation.None` is off with no name
- [X] T018 [P] Write `tests/HT.UnitTests/Domain/Community/ConsistencyBandsTests.cs` (after T013; SC-002, US2-AS3, US2-AS4, US3-AS7): `Of` at, below and above each limit: 9/10 and 90/100 `NinetyPlus`; 89/100 and 17/19 `SeventyPlus`; 7/10 `SeventyPlus`, 69/100 `FiftyPlus`; 1/2 and 5/10 `FiftyPlus`, 49/100 `BelowFifty`; 0/10 `BelowFifty`; 10/10 `NinetyPlus`; the three throws. `OfMean` with (10/10, 10/10, 10/10, 10/10, 10/20) `NinetyPlus` (exactly 90%) and (…, 9/20) `SeventyPlus` (89%); means with denominators 3 and 7 on both sides of a limit; 100 contributors; the empty list and an invalid community consistency throw
- [X] T019 [P] Write `tests/HT.UnitTests/Domain/Community/Rolling30DayWindowTests.cs` (after T014; FR-006): `Of(2026-11-30)` is 31 October to 29 November; `Contains` on both edges and one day outside each; `RecordsFrom(2026-11-30)` is 23 October
- [X] T020 [P] Write `tests/HT.UnitTests/Domain/Community/CountedResultsTests.cs` (after T015; FR-006, FR-013, D-2, D-3, SC-002, US2-AS1, AS2, AS5, AS6, AS9, AS15): build each `Goal` through its constructors with records and `GoalExemptions`, read at `2026-11-30T12:00:00Z` unless named: daily from 18 November with Yes on 18–26 Nov gives 10 counted, 9 Met (28 and 29 Nov Pending); from 19 November with Yes on 19–27 Nov gives 9; records that reach the target on a Pending day are not counted; a commitment-based goal on all seven days with 20 November Excused gives 9; a pause from 31 October to 17 November leaves the paused days out, and 30 October is outside the window; a goal on a custom habit gives none; a goal not begun gives none; an attempt ended on Saturday 28 November keeps 18–27 Nov, one ended on Friday 27 November gives 9 (27 November belongs to no attempt); two attempts with a gap count only the dates inside an attempt; a settings change inside the window judges each date by the version of its date (AC-071); read at `2026-12-02T12:00:00Z`, 18–29 Nov give 9 of 12; read at `2026-11-29T23:59:59Z` and `2026-11-30T00:00:00Z`, 27 November is Pending, then final. Each `CountedResult` carries the goal's catalog `HabitId`
- [X] T021 [P] Write `tests/HT.UnitTests/Domain/Community/CountedResultsTimeZoneTests.cs` (after T015; FR-006, D-3, AC-036, plan "Risks"): a goal in Pacific/Auckland is placed on its own timeline (current date Tuesday 1 December at the read time, window 1 to 30 November); a goal in a zone 10 hours behind UTC (current date Sunday 29 November at `2026-11-30T09:59:59Z`, Monday 30 November at `2026-11-30T10:00:00Z`); a per-week goal (3 times a week) whose Sunday is just inside the window counts that week, one whose Sunday is just outside does not, and a week whose Monday is before the window and whose Sunday is in it counts; the records each case needs lie on or after `Rolling30DayWindow.RecordsFrom` of the UTC date
- [X] T022 [P] Write `tests/HT.UnitTests/Domain/Community/CommunityFiguresTests.cs` (after T016; FR-007 to FR-010, FR-014, FR-015, SC-002, SC-003, US2-AS3, AS7, AS8, AS13, US3-AS1 to AS8): qualification at 9 and 10 counted results; the seven participants of US2-AS3 (Met 9, 8, 7, 6, 5, 4, 0 of 10) in "90%+", "70%+", "70%+", "50%+", "50%+", "Below 50%", "Below 50%"; all goals together (22 of 29 is `SeventyPlus`, not an average of goals); names ignoring case in order ("anna K.", "Bohdan", "Chen W."); `Bands` always four in order, also with no participant; `InABand`; `PerformanceOf` with 4 contributors `Insufficient` and with 5 `Sufficient` with 5; a participant in no band who has results on the habit is no contributor; a participant whose only results on the habit are absent (Pending) is no contributor; a contributor's two goals on the habit together (10 of 20); the mean exactly 90% and 89%; `BandOf` null with 9, a band with 10
- [X] T023 [P] Write `tests/HT.UnitTests/Domain/Community/CatalogHabitPerformanceTests.cs` (after T016; FR-015, FR-017): `Insufficient` has `IsSufficient` false and null `Band` and `Contributors`; `Sufficient(band, 4)` throws, `Sufficient(band, 5)` holds both; two `Insufficient` values are equal; reflection shows no public settable member and no constructor that takes a band or count without the minimum check
- [X] T024 Add the Domain rows to `tests/HT.ArchitectureTests/PublicSurfaceTests.cs` (after T012 to T016; R-10): every new public type of `HT.Domain.Community` joins the rows that check for no NodaTime type in their signatures. Add `"HT.Domain.Community"` to `DomainDependencyTests.RecordsAndEvaluation` (and its doc comment, naming slice 9 research R-10), as slices 5 to 7 added their namespaces, so the namespace depends only on `HT.Domain` and `System` and `ClockReadTests.RecordsAndEvaluationReadNoClockTimeZoneOrCulture` forbids it the clock, time zones and culture (constitution II). If a rule fails because the namespace really needs a forbidden type, stop and ask the owner rather than widening the rule. In the same task, correct plan.md Constitution Check V ("covered by the existing Domain rules, which apply to the whole assembly") and research.md R-10's architecture list to name the stricter per-namespace rules as well

**Checkpoint (Domain)**: the full suite passes, every existing test unchanged. Commit.

### Storage (`HT.Application.Community` port, `HT.Persistence`; research R-01, R-04)

- [X] T025 Create `src/HT.Application/Community/ICommunityStore.cs`, `CommunityParticipantFacts.cs`, `CommunityGoalFacts.cs` and `ParticipationWriteOutcome.cs` (`Saved`, `NameTaken`, `NoAccount`) as contracts/application-api.md "ICommunityStore" and data-model.md give them (after T012; FR-005, R-04), each member with a doc comment stating its scope: the three owner members act only on the given owner's row; `ReadParticipantsAsync` is the consent-scoped read of ADR 0030 and its carried and not-carried lists. Lands in one commit with T026 to T029
- [X] T026 Create `tests/HT.UnitTests/Fakes/FakeCommunityStore.cs` (after T025), following `FakeGoalStore.cs`: accounts seeded with their participation (and the registered-user or administrator role) and with goal facts (`CommunityGoalFacts` built from Domain `Goal`s, records and `GoalExemptions`), so unit tests can seed past facts the use cases would refuse; `ReadParticipationAsync`, `TrySaveParticipationAsync` with the stored rules (on: name and key replaced, `NameTaken` when another account holds the key, also a former participant; off: only consent changes, the name stays; unknown owner: `NoAccount`), `ReadParticipantAsync` (null while not taking part) and `ReadParticipantsAsync` (only taking part, only registered users, only catalog-habit goals, records on or after `recordsFrom`); call counts per member (`ParticipationReads`, `ParticipationWrites`, `ParticipantReads`, `ParticipantsReads`) and the list of owners each owner member was called with, so access tests can prove a refusal made no store call and that only the acting user's id reached the store; a hook that runs once at the start of the next `ReadParticipantAsync` (for example `Action? BeforeNextParticipantRead`), so T040 can turn participation off between the two reads of `GetParticipationAsync`; and a way to remove a seeded account, so T039 can get `NoAccount` from a write after the access checks passed (`IAccountStore` still finds it)
- [X] T027 [P] Change `src/HT.Persistence/Identity/HtUser.cs` and `src/HT.Persistence/HtDbContext.cs` exactly as data-model.md "Tables" gives them (after T012; R-01): `TakesPartInCommunity` (`bit`, default 0), `PublicDisplayName` (`nvarchar(30)`, null) and `PublicDisplayNameKey` (`nvarchar(30)`, null, collation `Latin1_General_100_BIN2`), all three with `SetAfterSaveBehavior(PropertySaveBehavior.Ignore)` as `Name` and `TimeZone` have; the unique index `IX_AspNetUsers_PublicDisplayNameKey` filtered `WHERE [PublicDisplayNameKey] IS NOT NULL`. Add the migration with `dotnet ef migrations add Community --project src/HT.Persistence`. Read the generated `Up` and `Down` (`Down` drops the index, then the columns) and check that `HtDbContextModelSnapshot.cs` changed only by these columns and the index. Leave the `CA1861` hints in the migration code (`CLAUDE.md`)
- [X] T028 Create `src/HT.Persistence/Community/CommunityStore.cs`, an `internal sealed` class implementing `ICommunityStore` (after T025, T027; R-01, R-04, contracts/application-api.md "ICommunityStore"):
  - `ReadParticipationAsync`: the owner's row only; the mapping checks that name and key are both set or both null and that the key is `PublicDisplayName.KeyOf` of the name, each failure a fault naming no value;
  - `TrySaveParticipationAsync`: one `ExecuteUpdate` on the owner's row. On: all three columns; a unique-index violation on the key gives `NameTaken`. `ExecuteUpdate` throws the `SqlException` itself, not a `DbUpdateException`, so add to `src/HT.Persistence/Habits/HabitMapping.cs` an internal overload that takes a `SqlException` and an index name (2601 or 2627, and the message names that index), and have the existing `IsUniqueIndexViolation(DbUpdateException)` keep its result; T073 uses the same overload with the `DbUpdateException`'s inner exception. Off: only `TakesPartInCommunity = 0`. No row: `NoAccount`;
  - `ReadParticipantAsync(owner, recordsFrom)`: the owner's facts as `ReadParticipantsAsync` builds them, null while not taking part;
  - `ReadParticipantsAsync(recordsFrom)`: three statements, whatever the number of participants: (1) the accounts with `TakesPartInCommunity = 1` and the registered-user role, their names and their goals with `CatalogHabitId IS NOT NULL`, with every attempt, ending and settings version, in one `AsSingleQuery` statement shaped like `GoalStore`'s read but projecting a `GoalReadRow` **without** the habit's name, category and state, the goal's own name or the ending notes (those members stay null); (2) those goals' records dated on or after `recordsFrom`, without notes; (3) their excusals and pauses, without reasons. Build `Excusal`s and `Pause`s with no reason.
  - `GoalMapping.ToStoredGoal` cannot build such a row: it always builds the habit view, and `CatalogView` throws without the habit columns. So add to `src/HT.Persistence/Goals/GoalMapping.cs` an internal `ToGoal(GoalReadRow read)` that builds only the Domain `Goal` (habit kind and id from `HabitOf`, attempts through `AttemptsOf`, the own name only when the row has one), and make `ToStoredGoal` build its `Goal` through it, so the attempt, version and ending mapping exists once and `ToStoredGoal`'s results stay exactly as they are (`GoalStore`'s tests pass unchanged). `CommunityStore` calls `ToGoal`.

  Project only the columns these need: no email, account name, goal name, note, ending note, reason or habit name is selected. Read `src/HT.Persistence/Goals/GoalStore.cs`, `GoalMapping.cs` and `src/HT.Persistence/Records/RecordStore.cs` first and reuse their mapping. Faults name the SQL error number only
- [X] T029 In the same commit as T025 to T028: register `ICommunityStore` → `CommunityStore` in `src/HT.Persistence/PersistenceServiceCollectionExtensions.cs`; add `OnlyTheCommunityServiceMayDependOnTheCommunityStorePort` to `tests/HT.ArchitectureTests/ApplicationDependencyTests.cs`, as `OnlyTheDemoGoalChangeServiceMayDependOnTheDemoGoalChangeStorePort` does, letting the port's own facts and `ParticipationWriteOutcome` in its namespace through only where the rule needs them; add `NoUiTypeMayDependOnTheCommunityStorePort` to `tests/HT.ArchitectureTests/UiDependencyTests.cs`, its `Because` naming ADR 0030; add `TheCommunityStoreIsInternal` to `tests/HT.ArchitectureTests/PersistenceDependencyTests.cs`, shaped like `TheRecordStoreItsMappingAndItsRowsAreInternal`: the named type `HT.Persistence.Community.CommunityStore` must exist, and no type of `HT.Persistence.Community` is public or exported; in `tests/HT.ArchitectureTests/UseCaseParameterTests.cs`, require the owner first on `ReadParticipationAsync`, `TrySaveParticipationAsync` and `ReadParticipantAsync`, and allow `ReadParticipantsAsync` its missing owner as the named exception of ADR 0030 (plan, Constitution Check V), with that reason in the test; add the new public types to `tests/HT.ArchitectureTests/PublicSurfaceTests.cs`
- [X] T030 [P] Write `tests/HT.IntegrationTests/Community/CommunityMigrationTests.cs` on `MigrationDatabaseFixture` (after T027; R-10, plan "Risks"): migrate to the migration before `Community`, write a slice 8 account with goals, records and a demo account, then migrate: every existing account has `TakesPartInCommunity = 0` and null name and key, the filtered unique index exists with the binary collation on the key, and the accounts read back unchanged; follow `tests/HT.IntegrationTests/Goals/GoalChangesMigrationTests.cs`
- [X] T031 [P] Write `tests/HT.IntegrationTests/Community/ParticipationStoreTests.cs` on `HT-IT` (after T029; HP-010, FR-002 step 6, FR-003, D-5, US1-AS7 to AS11): `NameTaken` for "anna k." against another account's "Anna K." (prefixed names); saving one's own name again and renaming are `Saved`, and a rename frees the old name for another account; off keeps the name and its reservation (another account gets `NameTaken`) and on again keeps it; `NoAccount` for an unknown owner; two accounts saving the same name at the same moment (`Task.WhenAll` over two scopes, repeated 20 times with fresh names) leave exactly one with it and give the other `NameTaken`; a user loaded through `UserManager` before a participation change and saved afterwards by a password change (`ChangePasswordAsync`) leaves participation as it was written (R-01, plan "Risks")
- [X] T032 [P] Write `tests/HT.IntegrationTests/Community/CommunityReadStoreTests.cs` on `HT-IT` (after T029; R-04, R-10, FR-013, FR-017): seed, with prefixed names, a participant, a non-participant with the same goals, an administrator flagged as taking part directly in the table, a former participant, and a participant with a goal on a custom habit, an own goal name, notes, an ending note, excusal and pause reasons; `ReadParticipantsAsync` returns the participant and the custom-habit participant (with only their catalog-habit goal), and nobody else of the seed; the `Goal`s have no own name, the endings no note, the `Excusal`s and `Pause`s no reason, and the records no note; records before `recordsFrom` are left out; `ReadParticipantAsync` gives the owner's own facts and null while off. Count the statements of one `ReadParticipantsAsync` with a `DiagnosticListener.AllListeners` subscription to the `Microsoft.EntityFrameworkCore` listener, counting `CommandExecuted` events raised in the test's own async flow (an `AsyncLocal<bool>` marker set around the call), so it needs no change to `AddHtPersistence` or the internal `HtDbContext` (ADR 0010): exactly 3, with 1 participant and with 12

**Checkpoint (storage)**: the full suite passes; the migration applies on every test database. Commit.

### Application: texts, views and results (research R-05, R-06)

- [X] T033 [P] Create `src/HT.Application/Community/CommunityTexts.cs` (public static) with every text of contracts/application-api.md "Texts" and contracts/host.md "Shared texts", word for word, in the style of `src/HT.Application/Reports/ReportText.cs` (HP-006, R-06): the refusals, the success texts, `NotInABandYet`, `CatalogHabitNotFound` (= `CatalogTexts.NotFound`), `YourBandNow`, `BandLabel(ConsistencyBand)` (throwing for an undefined value), `Participants(int)`, `Contributors(int)`, `InsufficientCommunityData`, `FewerThanFive`, `NoOneInThisBandYet`, `MoreNames(int)` "+ {n} more", the Community page head, `ParticipantsInAlphabeticalOrder(int)` "{n} participants · names in alphabetical order", built from `Participants(int)` so one participant reads "1 participant · names in alphabetical order" (HP-002 gives only the plural form; record this singular in contracts/host.md "Shared texts"), the four Notices (`YouTakePartAs(name, band)`, `YouTakePartNotInABand(name)`, `YouDoNotTakePart`, `RegisterAndOptIn`) and their actions, the four "How bands work" rules (from T003's design), the performance sentence, "No catalog habits yet.", the Home section texts, the habit card's eyebrow, title, sentence and `HabitBandLine(band, n)` "{band} band · {n} contributors", the Profile tab's Toggle label and help, the name field's label and help, and the "What others can see" lines. Numbers use the invariant culture. Record every member name that contracts/host.md does not list there
- [X] T034 [P] Write `tests/HT.UnitTests/Application/Community/CommunityTextsTests.cs` (after T033; HP-006): every constant equals the spec's literal text; `BandLabel` for each band and the throw; `Participants(0)`, `(1)`, `(2)`; `Contributors(5)`, `(6)`; `MoreNames(3)`; `HabitBandLine(NinetyPlus, 5)` is "90%+ band · 5 contributors"; `YouTakePartAs("Anna K.", SeventyPlus)`; numbers under a non-invariant current culture stay invariant; `CatalogHabitNotFound` equals `CatalogTexts.NotFound`
- [X] T035 Create the views and results in `src/HT.Application/Community/` as data-model.md "Views" and "Results" give them (after T013, T033; R-05, ADR 0005): `ParticipationView`, `BandView`, `CommunityBandsView`, `BandCount`, `BandSummaryView`, `CatalogHabitPerformanceView`, `CommunityView`; `ParticipationReadResult`, `ParticipationSaveResult`, `CatalogHabitPerformanceResult`, `CommunityBandsResult`, `BandSummaryResult`, `CatalogHabitPerformanceListResult`, `CommunityResult`, and the outcome enums (`ParticipationReadOutcome`, `ParticipationSaveOutcome`, `CatalogHabitPerformanceOutcome` and the shared `CommunityViewOutcome` with the single value `Found`), following `HomePreviewResult` in `src/HT.Application/Habits/CatalogResults.cs` (private constructors, internal factories, `Message` on every result). Every view is a sealed record; each one with a list overrides `Equals(T?)` with element-wise comparison (`SequenceEqual`) and `GetHashCode` to match. Every member type of a view is `string`, `string?`, `int`, `int?`, `bool`, `ConsistencyBand`, `ConsistencyBand?`, `HabitId` or a list or view of these; a result adds only its outcome enum and `string?` / `string` `Message`. Record the outcome enums' names in data-model.md "Results" if they differ from what it lists
- [X] T036 [P] Write `tests/HT.UnitTests/Application/Community/CommunityViewEqualityTests.cs` (after T035; AC-052, data-model.md "Equality"): for each view, two instances built from equal but distinct lists are equal and have equal hash codes; a change in one list element, its order or its length makes them unequal; `CatalogHabitPerformanceView` of an insufficient habit with 0 and with 4 contributors are equal field by field (D-7). Add the new public Application types to `tests/HT.ArchitectureTests/PublicSurfaceTests.cs`

**Checkpoint (Phase 2)**: the full suite passes. Commit.

---

## Phase 3: User Story 1 - Take part in community comparison (Priority: P1) 🎯 MVP

**Goal**: a registered user turns participation on with a public display name, changes the name, or turns it off,
from the Profile's Community tab; the outcome and the participation read follow FR-001 to FR-005.

**Independent Test**: register an account, read its participation (off, no name), take part with a name, read it
again, turn it off, read it again. Each step's outcome and texts are checked without any community view.

### Implementation for User Story 1

- [X] T037 [US1] Create `src/HT.Application/Community/CommunityService.cs` with the constructor `CommunityService(ICommunityStore community, ICatalogHabitStore catalog, IAccountStore accounts, TimeProvider clock)` and `GetParticipationAsync` and `SaveParticipationAsync` exactly as contracts/application-api.md gives them (after T026, T029, T035; FR-001 to FR-005, R-05): the access checks first, in order (no account id; role not registered user; `IAccountStore.FindByIdAsync` finds nothing), before any name check or store call; save: off skips steps 3 to 6 and ignores the name, on runs `PublicDisplayName.TryCreate` then `TrySaveParticipationAsync`, `NameTaken` is step 6 and `NoAccount` gives "You are not signed in."; read: `ReadParticipationAsync` (null gives "You are not signed in."), then while taking part `ReadParticipantAsync(owner, Rolling30DayWindow.RecordsFrom(utcDate))`, `CountedResults.Of` per goal and `CommunityFigures.BandOf`; a null `ReadParticipantAsync` although the first read saw participation on gives the view of "not taking part, name N" with the first read's name. Follow `GoalService`'s access order (account id, role, then `FindByIdAsync`; `ProfileService.FindActingAccountAsync` has no role check) and `ProfileService.ChangeNameAsync`'s handling of a removed account. The clock is read once per call
- [X] T038 [US1] In the same commit as T037: register `CommunityService` in `src/HT.Application/ApplicationServiceCollectionExtensions.cs`; register `CommunityService` and `FakeCommunityStore` (with `TryAdd`, reaching the fake the way `PageServices` reaches `FakeGoalStore`) in `tests/HT.UiTests/Components/Pages/PageServices.cs`; in `tests/HT.ArchitectureTests/UseCaseParameterTests.cs`, require the acting user first on `CommunityService`'s participation members and forbid an `AccountId` parameter on every member of `CommunityService`; add `CommunityService` to `tests/HT.ArchitectureTests/PublicSurfaceTests.cs`

### Tests for User Story 1

- [X] T039 [P] [US1] Write `tests/HT.UnitTests/Application/Community/ParticipationSaveTests.cs` (after T037; FR-002, FR-003, US1-AS2 to AS13): "Anna K." saved with "You take part in community comparison." and read back; "  Anna K.  " saved as "Anna K."; empty and blank refused with "Enter a public display name."; 30 characters saved, 31 refused with "The public display name can have at most 30 characters."; "anna@example.com" and "Anna @ home" refused with "The public display name cannot contain @."; "anna k." against another account's "Anna K." refused with "This public display name is already taken."; saving "Anna K." again and renaming to "Anna Kovalenko" saved, after which another account takes "Anna K."; off saved with "You no longer take part. Your private history stays.", the name kept, any given name ignored (also an invalid one); a former participant's kept name refused to another account; on again without a name change; the check order (an administrator with an invalid name gets "Community comparison is for registered users."; an anonymous visitor with an invalid name "You are not signed in."; an account not stored with an invalid name "You are not signed in."; 31 characters with an "@" "can have at most 30 characters."); `NoAccount` from the store (the account removed from `FakeCommunityStore` after the access checks) gives "You are not signed in."; every refusal changes nothing (`FakeCommunityStore.ParticipationWrites` unchanged for refusals before the store) and carries no input value
- [X] T040 [P] [US1] Write `tests/HT.UnitTests/Application/Community/ParticipationReadTests.cs` (after T037; FR-001, US1-AS1, AS9, US2-AS2, US2-AS14, contracts/application-api.md "GetParticipationAsync"): a new account reads not taking part with no name; a former participant reads not taking part with the kept name, `Band` and `BandText` null; a participant with goals seeded through `FakeCommunityStore` reads "90%+" at `2026-11-30T12:00:00Z` (US2-AS1's goal) and "Not in a band yet: you need at least 10 finalized results in the last 30 days." with 9 counted (US2-AS2's goal); the record read starts at `2026-10-23`; an administrator gets "Community comparison is for registered users." and an anonymous visitor and an account not stored "You are not signed in.", with no store call; the store's null participation gives "You are not signed in."; participation turned off between the two reads (T026's `BeforeNextParticipantRead`) gives "not taking part" with the first read's name; reading one's own participation never calls `ReadParticipantsAsync`
- [X] T041 [P] [US1] Write `tests/HT.IntegrationTests/Community/ParticipationWorkflowTests.cs` on `HT-IT` (after T038; FR-001 to FR-003, FR-018): through `AccountService` registration and `CommunityService` over the real stores, with prefixed names: read, take part, rename, turn off and on again, each read back; turning off changes no goal, record, note, excusal, pause or attempt of the account (read them before and after through the existing use cases); an administrator account is refused and its row unchanged

### Pages for User Story 1 (HP-003, HP-007; contracts/host.md "Profile, Community tab")

- [X] T042 [P] [US1] Create `src/HT.Ui/Components/Shared/Toggle.razor`, the form variant of T009 (after T010): a native `<input type="checkbox" role="switch" class="ht-toggle">` bound to a `bool` for an `EditForm`, with its visible label, its help through `aria-describedby`, and the focus ring. Write `tests/HT.UiTests/Components/Shared/ToggleTests.cs`: the markup, `role="switch"`, the label's `for`, `aria-describedby`, checked and unchecked, and that it posts its value with the form (the `name` attribute)
- [X] T043 [US1] Create `src/HT.Ui/Components/Community/ParticipationForm.razor`, a static SSR `EditForm` with `FormName="community"`, following `NameForm` on the Profile (after T037, T042; HP-003, R-09): the Toggle "Take part in community comparison" with its help, the `TextField` "Public display name" with its help, pre-filled with the kept name, "Save" (primary, submit) and "Cancel" (secondary link to `/profile?tab=community`); on submit it calls `SaveParticipationAsync` with the acting user and shows the success text as a `Notice Role="status"` above the form, a name refusal under the field (`aria-invalid="true"`, the error added to `aria-describedby`), and sends a not-signed-in refusal to sign-in as `NameForm` does. Every text from `CommunityTexts`
- [X] T044 [US1] Change `src/HT.Ui/Components/Pages/Profile.razor` (after T043; HP-003, R-09): the link tab "Community" (`/profile?tab=community`) after "Account" for registered users, so the tabs read Account · Community · Goal history · Custom habits; an `else if` branch for `?tab=community` with `ParticipationForm` and the card "What others can see" (its three lines, then "Your band now" with the band in a `.ht-num` element, or "Not in a band yet", or "You do not take part." while off), read through one `GetParticipationAsync`. An administrator's Profile keeps no Tabs and ignores `?tab=community`
- [X] T045 [US1] Write `tests/HT.UiTests/Components/Community/ParticipationFormTests.cs` and `tests/HT.UiTests/Components/Pages/ProfilePageCommunityTests.cs` (bUnit; after T044; US1-AS14, HP-003, HP-007): the Toggle off and the empty field for a new account; the kept name pre-filled for a former participant; each of the four refusals under the field with `aria-invalid` and `aria-describedby`; the two Notices above the form; Cancel's link; "Your band now" in its three forms; the tab order Account · Community · Goal history · Custom habits; an administrator without Tabs. Change on purpose: the tab lists and Community absences in `tests/HT.UiTests/Components/Pages/ProfilePageGoalHistoryTests.cs`
- [X] T046 [US1] Add to `tests/HT.UiTests/Host/ProfilePageTests.cs` and write `tests/HT.UiTests/Host/CommunityProfileHostTests.cs` (after T044; HP-003, HP-010, SC-001): change on purpose the tab lists and Community absences of `ProfilePageTests`; an administrator's `/profile?tab=community` shows the Account content without Tabs; a registered user takes part in three actions (check the Toggle, enter the name, Save) and the next GET shows "Your band now"'s "Not in a band yet" and the kept name; stops in two (uncheck, Save); a taken name shows its refusal under the field and changes nothing; participation survives sign-out and sign-in (HP-010); an anonymous POST of the form goes to sign-in

**Checkpoint**: the full suite passes; a registered user can take part, rename and stop from the Profile. Commit.

---

## Phase 4: User Story 2 - Consistency Bands (Priority: P1)

**Goal**: the four Consistency Bands list qualified participants alphabetically by their community consistency over
the rolling 30-day window, and the band summary counts them.

**Independent Test**: create participants whose results give known counts at a fixed read time, read the bands, and
check in which band each name is, or that it is absent.

### Implementation for User Story 2

- [X] T047 [US2] Add `GetBandsAsync` and `GetBandSummaryAsync` to `src/HT.Application/Community/CommunityService.cs` (after T037; FR-006 to FR-011, contracts/application-api.md): one private computation reads `ReadParticipantsAsync(Rolling30DayWindow.RecordsFrom(utcDate))` once, maps every participant's goals through `CountedResults.Of` into one `CommunityParticipant` each, and builds `CommunityFigures`; `GetBandsAsync` gives four `BandView`s in band order with labels, names in order, counts and count texts, and `Participants` with its text; `GetBandSummaryAsync` four `BandCount`s. Both return `Found` with a null `Message`. US3 and US4 reuse the computation; keep it one private method

### Tests for User Story 2

- [X] T048 [P] [US2] Write `tests/HT.UnitTests/Application/Community/CommunityBandsTests.cs` (after T047; FR-006 to FR-009, SC-002, US2-AS1 to AS13): participants seeded through `FakeCommunityStore` with the spec's goals, read at `2026-11-30T12:00:00Z`: "Anna K." in "90%+"; "Bohdan" absent (9); the seven of AS3 in their bands; "Chen W." in "70%+" (17 of 19); "Dmytro" absent (Excused); "Lena M." in "90%+" (pause, 30 October outside); "Marco R." in "70%+" (22 of 29); "Olga" in "90%+" (custom habit not counted); "Priya S." in "90%+" with the ending on 28 November and absent with 27 November; a non-participant with the same goals appears nowhere; "anna K.", "Bohdan", "Chen W." in that order; each band's count and "{n} participants"; `Participants` is the sum; no view member holds a percentage, result count or streak
- [X] T049 [P] [US2] Write `tests/HT.UnitTests/Application/Community/BandSummaryTests.cs` (after T047; FR-010, US4-AS2, AC-053, AC-054): the seven participants of US2-AS3 and no one else give 1, 2, 2 and 2 in the order 90%+, 70%+, 50%+, Below 50%, with "1 participant" and "2 participants"; an unqualified participant is not counted; no participant gives four zeros with "0 participants"; the summary equals the counts of `GetBandsAsync` at the same time
- [X] T050 [P] [US2] Write `tests/HT.IntegrationTests/Community/CommunityBandsWorkflowTests.cs` on `HT-IT`, with the test's own provider and clock (after T047; FR-004, US2-AS10, AS11, AS15, D-6): a participant created through the use cases at an earlier supplied time, with prefixed names and a prefixed catalog habit published through `CatalogAdministrationService`, recorded through `RecordingService`, is in "90%+" at the read time; a correction of 19 November to "No" through `RecordingService` moves them to "70%+" on the next read; turning off removes them on the next read and turning on brings them back in "90%+"; read at `2026-12-02T12:00:00Z` with no new record, "70%+"; a per-week goal and an excusal and a pause made through `ExcusalService` and `PauseService` count as T020 and T021 say

### Pages for User Story 2 (HP-002, HP-007)

- [X] T051 [US2] Create `src/HT.Ui/Components/Community/BandList.razor`, an Interactive Server island given `IReadOnlyList<BandView>` as a parameter (after T035, T008; HP-002, R-09): one `.ht-bandlist__row` per band with its label in words, its first 6 names, and a "+ N more" `HtButton` with `aria-expanded="false"` and `aria-controls` that shows the rest and sets `aria-expanded="true"`, or "No one in this band yet."; texts from `CommunityTexts`. The rest of the names are in the markup from the first render (the prerender included), in an element with the `id` that `aria-controls` names and the `hidden` attribute until the button is pressed, so the page's HTML always holds every name (T078's `ReadBands` reads them). It reads nothing itself. Record the parameter pattern in `design/pages.md`'s slice-9 section. Write `tests/HT.UiTests/Components/Community/BandListTests.cs` (bUnit): an empty band, a band of 6 (no button), a band of 9 (6 names shown, the other 3 in the markup inside the `hidden` element that `aria-controls` names, "+ 3 more", then all 9 shown and `aria-expanded="true"` after a click), names in the given order, labels in words; and a test that `BandView` round-trips through `System.Text.Json` with the web defaults (R-09)

**Checkpoint**: the full suite passes. Commit.

---

## Phase 5: User Story 3 - Catalog habit performance (Priority: P2)

**Goal**: every Published catalog habit has an entry: the band of its contributors' mean community consistency and
the contributor count from 5 contributors, "Insufficient community data" below; the habit's page shows the same.

**Independent Test**: create participants with goals on one catalog habit at a fixed read time, read the habit's
performance with four and with five contributors, and check the band, the count and the insufficient form.

### Implementation for User Story 3

- [X] T052 [US3] Add `GetCatalogHabitPerformanceListAsync` and `GetCatalogHabitPerformanceAsync` to `src/HT.Application/Community/CommunityService.cs` (after T047; FR-012 to FR-015, D-1, D-7, contracts/application-api.md): the list from T047's computation and `ICatalogHabitStore.ListPublishedAsync()`, one `CatalogHabitPerformanceView` per Published habit sorted by `HabitName.Order`, sufficient with the band label and "{n} contributors", insufficient with "Insufficient community data", "fewer than 5" and null `Band` and `Contributors`; one habit through `ICatalogHabitStore.FindPublishedAsync(habit)`, `NotFound` with "This catalog habit does not exist." when it finds nothing, otherwise `Found` with the entry exactly as in the list

### Tests for User Story 3

- [X] T053 [P] [US3] Write `tests/HT.UnitTests/Application/Community/CatalogHabitPerformanceReadTests.cs` (after T052; FR-012 to FR-015, SC-003, US3-AS1 to AS11): five contributors with 10, 10, 9, 9, 9 of 10 give "90%+" and "5 contributors"; four give "Insufficient community data" and "fewer than 5" with no band and no count; plus a non-participant, plus a participant in no band, plus a participant with only Pending results on the habit, plus a custom habit named like it: each still insufficient; the mean exactly 90% gives "90%+" and 89% "70%+"; a contributor's two goals together; one contributor turning off gives insufficient on the next read; the list holds "Pilates" (2), "Rowing" (0) and "Yoga" (5) in name order, and the entries of "Pilates" and "Rowing" are equal apart from the habit's id and name; an unknown, a Draft and an Unpublished identifier give `NotFound` with "This catalog habit does not exist."; a goal on an Unpublished habit still counts in its owner's band
- [X] T054 [P] [US3] Write `tests/HT.IntegrationTests/Community/CatalogHabitPerformanceWorkflowTests.cs` on `HT-IT`, with the test's own provider and clock (after T052; FR-012, FR-013, D-2, US3-AS10): with prefixed habits published through `CatalogAdministrationService` and five prefixed contributors made through the use cases, the habit gives "90%+" and "5 contributors"; unpublished, it leaves the list and gives `NotFound`, while its goals still put their owners in their bands; published again, it shows again; a Draft habit and a custom habit's identifier give `NotFound`

### Pages for User Story 3 (HP-005, HP-007)

- [X] T055 [US3] Create `src/HT.Ui/Components/Community/HabitPerformanceCard.razor` (static) and change `src/HT.Ui/Components/Pages/CatalogHabitDetail.razor` (after T052, T006; HP-005, US3-AS12, R-09): after the details are found, `GetCatalogHabitPerformanceAsync(habit)`, and the card in the right column for every audience: the eyebrow "Community · last 30 days", the title "Catalog habit performance", `HabitBandLine(band, n)` or "Insufficient community data", and the sentence; the right column shows whenever the card does, also with no suggestions and no goals of the user. The page still refuses a habit that is not Published before the card is read (plan "Spec discrepancies" 1)
- [X] T056 [US3] Write `tests/HT.UiTests/Components/Community/HabitPerformanceCardTests.cs` (bUnit) and add to `tests/HT.UiTests/Components/Pages/CatalogHabitDetailTests.cs` and `tests/HT.UiTests/Host/CatalogHabitDetailHostTests.cs` (after T055; HP-005, HP-007): both forms of the card; the card for a visitor, a registered user and an administrator; the card with no suggestions and no goals; texts from `CommunityTexts`. Change on purpose the Community absences in `CatalogHabitDetailTests`

**Checkpoint**: the full suite passes. Commit.

---

## Phase 6: User Story 4 - Community views for everyone (Priority: P2)

**Goal**: everyone reaches the Community page from the navigation; it shows the audience's Notice, the bands and the
performance table from one read; the visitor Home shows the band summary.

**Independent Test**: read the band summary and the bands as an anonymous visitor, a registered user and an
administrator and compare; then open the pages in each audience.

### Implementation for User Story 4

- [X] T057 [US4] Add `GetCommunityAsync` to `src/HT.Application/Community/CommunityService.cs` (after T052; HP-002, FR-011, AC-052): bands, summary and performance list from one `ReadParticipantsAsync` and one `ListPublishedAsync`, each part equal to what its own use case gives at the same time

### Tests for User Story 4

- [X] T058 [P] [US4] Write `tests/HT.UnitTests/Application/Community/CommunityReadTests.cs` (after T057; FR-011, US4-AS1, AC-052): `GetCommunityAsync`'s parts equal `GetBandsAsync`, `GetBandSummaryAsync` and `GetCatalogHabitPerformanceListAsync` at the same instant; it calls `ReadParticipantsAsync` and `ListPublishedAsync` once each; two reads of the same facts at the same instant give equal results; the services built for an anonymous visitor, a registered user and an administrator page (the same service, no acting user) give equal views
- [X] T059 [P] [US4] Write `tests/HT.IntegrationTests/Community/CommunityTimingTests.cs` on `HT-IT-SEED` (after T057; SC-007, plan "Performance Goals"): after a reset, with the test's own provider, `GetCommunityAsync` reads in under 2 seconds with 100 synthetic participants of 3 catalog-habit goals each over 37 days of records (T076 adds the same bound with the demo data). Seed them past-dated, which the use cases cannot do (a start date cannot be in the past): publish three prefixed catalog habits through `CatalogAdministrationService`, create each account with its goals and "Yes" records in one transaction through `IDemoHistoryStore.CreateDemoHistoryAccountAsync` (resolved from the test provider, as `Records/DemoHistoryLoadingTests` does; 100 transactions), then opt each in through `CommunityService.SaveParticipationAsync`. This skips the use cases' checks and locks but not the per-row cost: `DemoAccountWriter` saves each record on its own (`WriteRecordsAndNotesAsync`), so the setup still makes about 11,100 single-row saves, 300 habit lookups under lock and 100 Identity user creations, about 30 times the writes of `ReportTimingTests`. Measure the setup's duration on the developer machine and write it into this task's note; if it exceeds 60 seconds, stop and ask the owner (for example about fewer records per goal that still give 37 days of window, or a timing test that runs outside the pre-commit gate) rather than choosing alone. Time only the read; follow `tests/HT.IntegrationTests/Reports/ReportTimingTests.cs`
  - Note (measured 2026-12-02 on the developer machine, `.\COLL1`): the setup (reset excluded: 3 habits published, 100 accounts with 3 goals and 37 "Yes" records each, 100 opt-ins) took 8.8 s; the `GetCommunityAsync` read took 203 ms. Well under the 60-second stop line, so the test runs as written in the full suite.

### Pages for User Story 4 (HP-001, HP-002, HP-004, HP-007, HP-008)

- [X] T060 [P] [US4] Change `src/HT.Ui/Components/Layout/SiteNav.razor` and `src/HT.Ui/Components/Shared/HtIcon.razor` (after T007, T010; HP-001, contracts/host.md "Navigation"): "Community" (`/community`) after "Catalog" for every audience, before "Admin", in the wide nav and the MobileNav, with `aria-current="page"` on `/community` and its sub-paths (`CommunityCurrent => IsIn("community")`); the MobileNav icon `users` drawn from `design/icons/users.svg`. Change on purpose `tests/HT.UiTests/Components/Layout/SiteNavTests.cs` (`LaterLinks`, the exact link lists) and add the Community cases for each audience, wide and narrow; add `users` to `tests/HT.UiTests/Components/Shared/HtIconDrawingTests.cs`
- [X] T061 [P] [US4] Create `src/HT.Ui/Components/Community/CommunityNotice.razor` and `src/HT.Ui/Components/Community/BandSummary.razor` (static; after T035, T008; HP-002, HP-004, US4-AS5, US4-AS6): the Notice for the audience from the participation view and the role (in a band, in no band, not taking part, anonymous visitor, administrator with none) with its action link; `.ht-bands` with the four `.ht-band`s, each label in words and its count text, and the Home sentence. Write `tests/HT.UiTests/Components/Community/CommunityNoticeTests.cs` and `BandSummaryTests.cs` (bUnit): each Notice variant and its link, no Notice for an administrator; four bands in order, "1 participant", "0 participants"
- [X] T062 [US4] Create `src/HT.Ui/Components/Pages/Community.razor` (`/community`, static, any audience; after T051, T057, T061; HP-002, contracts/host.md "Community page"): one `GetCommunityAsync` per render, plus `GetParticipationAsync` for a registered user; the head; `CommunityNotice`; the card "Consistency Bands" with `ParticipantsInAlphabeticalOrder(n)` and `BandList` given the four `BandView`s; the card "How bands work"; the section "Catalog habit performance" with its sentence and a `DataTable` (Catalog habit, Band, Contributors, `scope="col"`), or "No catalog habits yet."
- [X] T063 [US4] Change the visitor branch of `src/HT.Ui/Components/Pages/Home.razor` (after T061; HP-004, US4-AS6): the last section "Community" after "Popular in the catalog", with "Open Consistency Bands →" (`/community`) and `BandSummary` from `GetBandSummaryAsync`, also with no participant
- [X] T064 [US4] Write `tests/HT.UiTests/Components/Pages/CommunityPageTests.cs` (bUnit) and add to `tests/HT.UiTests/Components/Pages/HomeVisitorTests.cs` (after T062, T063; HP-002, HP-004, HP-007, US4-AS4 to AS6): the head, each audience's Notice, the bands with "+ N more", an empty band, "How bands work"'s first rule, the table in name order with an insufficient row, "No catalog habits yet.", `scope="col"`; the Home section with counts and with no participant. Change on purpose the Community absences in `HomeVisitorTests`
- [X] T065 [US4] Write `tests/HT.UiTests/Host/CommunityHostTests.cs` (after T060, T062, T063; HP-001, HP-002, HP-004, HP-007, FR-011, SC-001): `/community` for an anonymous visitor, a registered user and an administrator gives 200 with the same bands and table; the Community link with `aria-current="page"`; the prerendered HTML holds the BandList island's rows with every name (the rest inside its `hidden` element) and the "+ N more" button with `aria-expanded="false"` and `aria-controls` (the click is T051's bUnit test: host tests use `WebApplicationFactory` and drive no circuit, and ADR 0006 adds no browser automation); a registered user who takes part on the Profile sees "You take part as {name} · not in a band yet: …" on the next GET of `/community`, and after stopping "You do not take part."; the visitor Home shows the Community section

**Checkpoint**: the full suite passes; every audience reaches the Community page. Commit.

---

## Phase 7: User Story 5 - Privacy of community data (Priority: P1)

**Goal**: community views show only public display names, bands, catalog habit bands and contributor counts of
people who opted in; participation is the acting user's own, administrators included.

**Independent Test**: seed a participant with private data that has recognisable values, read every community view
in every audience, and check that none of the values appears; try every participation use case in the wrong role.

### Tests for User Story 5

- [X] T066 [P] [US5] Write `tests/HT.UnitTests/Application/Community/ParticipationPrivacyTests.cs` (after T037; FR-005, SC-005, US5-AS4, AS5): for `GetParticipationAsync` and `SaveParticipationAsync`, an administrator and an anonymous visitor are refused with their texts and no store call (`FakeCommunityStore` counts unchanged); a registered user's calls reach the store only with their own `AccountId` (the fake's owner lists), also when another participant exists; user B's read never contains user A's name or band; a reflection check that no public member of `CommunityService` takes an `AccountId` (beside T038's architecture rule)
- [X] T067 [P] [US5] Write `tests/HT.IntegrationTests/Community/CommunityViewPrivacyTests.cs` on `HT-IT-SEED`, with the test's own provider after a reset (after T057; FR-016, FR-017, HP-010, SC-004, US5-AS1 to AS3, AC-055): seed through the use cases participants with the email "privacy-check-{prefix}@example.com", the account name "Hidden Name", the goal name "Secret goal", the note "secret note", an excusal reason, a pause reason, an ending note, the custom habit "Secret habit" with a goal and the recorded amount 777, plus a non-participant and a habit with 3 contributors; read `GetCommunityAsync` through `CommunityService` over the real `CommunityStore` and catalog store; walk every string and number in the views by reflection: every string is a participant's name, a band label, a count text, "Insufficient community data", "fewer than 5", a Published catalog habit name or a fixed `CommunityTexts` text, and every number a participant or contributor count; none of the seeded private texts, the email or 777 appears; the non-participant's name appears nowhere; the 3-contributor habit has no band and no count. Then a reflection check pins every member type of the view types to `string`, `string?`, `int`, `int?`, `bool`, `ConsistencyBand`, `ConsistencyBand?`, `HabitId` and lists or views of these (R-10), and of the result types to those plus their own outcome enum (`ParticipationReadOutcome`, `ParticipationSaveOutcome`, `CatalogHabitPerformanceOutcome`, `CommunityViewOutcome`)
- [X] T068 [P] [US5] Write `tests/HT.IntegrationTests/Community/CommunityLogTests.cs` with `LogCapture` (after T057; HP-011): run every `CommunityService` member and a corrupted participation row (a key that is not the name's key, written directly) with a note, a custom habit name, an amount and a public display name made of unique markers; no log line or exception message contains any marker; follow `tests/HT.IntegrationTests/Goals/GoalChangeLogTests.cs`
- [X] T069 [P] [US5] Write `tests/HT.UiTests/Host/CommunityPrivacyHostTests.cs` (after T046, T056, T065; HP-003, HP-005, HP-011, US5-AS1): with a participant whose goal name, note, custom habit name and amount are unique markers, `/community`, `/`, `/catalog/{id}` and `/profile?tab=community` contain none of them for any audience, and the administrator's `/profile?tab=community` shows nothing of any participation; with log capture over these requests and the Profile form's posts, no log line or error page contains a marker; follow `tests/HT.UiTests/Host/GoalPrivacyHostTests.cs`

**Checkpoint**: the full suite passes. Commit.

---

## Phase 8: User Story 6 - Demo community (Priority: P2)

**Goal**: an eighth startup step creates `demo8@example.com` to `demo15@example.com`, which fill every band and give
"Yoga" and "Reading" a band; the smoke check finds them on the hosted demo.

**Independent Test**: run demo community loading on a reset database at a fixed run time and read the community
views at that time: "90%+" Demo Ada, Demo Ben; "70%+" Demo Cleo, Demo Dan; "50%+" Demo Eva; "Below 50%" Demo Finn;
"Yoga" "90%+" with 5 contributors, "Reading" "50%+" with 6, "Walking" insufficient.

### Implementation for User Story 6 (data and port)

- [X] T070 [P] [US6] Create `src/HT.Application/Operator/DemoParticipantAccount.cs` and `DemoCommunity.cs` as data-model.md gives them (after T016; FR-031, R-07): `FirstEmail`, `Emails`, `For(DateOnly runDate)` building FR-031's eight accounts in order, each goal a `DemoHistoryGoal` over a `DemoGoal` on the named seed catalog habit with `Published` as its only accepted state, a Build yes/no target on fixed days with all seven days, start date R − 30 (R − 10 for `demo14@example.com`), "Yes" on the first n dates and no notes, `demo15@example.com` with no public display name; the smoke-check members `ExpectedBands`, `ExpectedPerformance` (habit names from `SeedCatalog`) and `SignInBand`. Read `src/HT.Application/Operator/DemoGoalChanges.cs` and `DemoHistoryGoal.cs` first and follow them
- [X] T071 [US6] Create `src/HT.Application/Operator/IDemoCommunityStore.cs`, `CreateDemoCommunityAccountOutcome.cs`, `DemoCommunityLoadingResult.cs` (with `DemoCommunityLoadingOutcome`), `DemoCommunityAccountResult.cs` (with `DemoCommunityAccountOutcome`) and `DemoCommunityService.cs`, and add `DemoDisplayNameTaken = "public display name already taken"` to `src/HT.Application/Operator/OperatorTexts.cs` (after T070; FR-031, contracts/application-api.md "DemoCommunityService"): follow `DemoGoalChangeService.cs` and its results; R is `defaultZone.DateAt(now)`; the password checks; for each account in order, `IAccountStore.FindByEmailAsync` (ignoring case, either role) gives "already exists" with no read of the existing account (ADR 0013), else the store's `Created` gives "created", "demo goals added" and "demo records added", `EmailTaken` "already exists" and `DisplayNameTaken` "public display name already taken"; the profile is no account name, the default zone and the supplied time; results name only the email and a result text
- [X] T072 [P] [US6] Create `tests/HT.UnitTests/Fakes/FakeDemoCommunityStore.cs` (after T071), following `FakeDemoGoalChangeStore.cs`, with a way to make one email give `DisplayNameTaken` or `EmailTaken`
- [X] T073 [US6] Add the internal `CreateParticipantAsync` to `src/HT.Persistence/Habits/DemoAccountWriter.cs` and create `src/HT.Persistence/Habits/DemoCommunityStore.cs`, an `internal sealed` class implementing `IDemoCommunityStore` over it, following `DemoGoalChangeStore.cs` (after T027, T071; R-07, contracts/application-api.md "IDemoCommunityStore"): in one transaction, with a name, the key check under `UPDLOCK, HOLDLOCK` (`DisplayNameTaken`); the user with participation and name (or off with no name); then the goals through the existing generic path (Published habits only, attempt 1, version 1 in the profile's zone) and their records; commit. Change the shared `CreateUserAsync` to tell a violation of `IX_AspNetUsers_PublicDisplayNameKey` (`DisplayNameTaken`) from the email index (`EmailTaken`) by the violated index's name, through T028's `HabitMapping` overload on the `DbUpdateException`'s inner `SqlException`; the existing demo entries never set a name, so their results stay the same. A name refusal rolls the whole account back; any other failure rolls back and its exception names no goal, habit, name or value
- [X] T074 [US6] In the same commit as T071 to T073: register `DemoCommunityService` in `src/HT.Application/ApplicationServiceCollectionExtensions.cs` and `IDemoCommunityStore` in `src/HT.Persistence/PersistenceServiceCollectionExtensions.cs`; add `OnlyTheDemoCommunityServiceMayDependOnTheDemoCommunityStorePort` to `tests/HT.ArchitectureTests/ApplicationDependencyTests.cs`, as the `IDemoGoalChangeStore` rule does; in `PersistenceDependencyTests.cs`, add `[InlineData("HT.Persistence.Habits.DemoCommunityStore")]` to `TheDemoAccountWriterTheDemoReportStoreTheDemoPauseStoreAndTheDemoGoalChangeStoreAreInternal`, renaming it and its doc comment to name all five demo stores; in `UiDependencyTests.cs`, add `NoUiTypeMayDependOnTheDemoCommunityStorePort` and add `DemoCommunityService` to `OnlyTheHostsOperatorTypesMayDependOnTheOperatorServices`; add the new public types to `PublicSurfaceTests.cs`. Check every place with `grep -n "IDemoGoalChangeStore\|DemoGoalChangeService" tests/HT.ArchitectureTests/*.cs`

### Tests for User Story 6

- [X] T075 [P] [US6] Write `tests/HT.UnitTests/Application/Operator/DemoCommunityTests.cs` and `DemoCommunityLoadingTests.cs` (after T072; FR-031, US6-AS1, AS4 to AS6, AS8, R-07, R-08): `DemoCommunity.For(R)` gives exactly FR-031's accounts, names, goals, start dates and record dates for R on each of the seven weekdays; every goal passes the `Goal` constructor's invariants; every name passes `PublicDisplayName.TryCreate`; built into Domain `Goal`s and read at the run time on each weekday through `CountedResults` and `CommunityFigures`, the figures equal FR-031's (Ada 56 of 56, Ben 52 of 56, Cleo 44 of 56, Dan 60 of 84, Eva 34 of 56, Finn 20 of 56, Gia 8; Yoga 5 contributors "90%+", Reading 6 "50%+", Walking insufficient) and `ExpectedBands`, `ExpectedPerformance` and `SignInBand`; loading with no, blank and weak passwords gives its result and creates nothing; "created", "demo goals added", "demo records added" for each email, also with some or all habits not Published; "already exists" for an existing account in any case and either role, and for the store's `EmailTaken`; "public display name already taken" for `DisplayNameTaken`, with the other accounts still created; no result names a goal, habit, record, band or public display name; follow `DemoGoalChangeLoadingTests.cs`
- [X] T076 [P] [US6] Write `tests/HT.IntegrationTests/Operator/DemoCommunityLoadingTests.cs` on `HT-IT-SEED` (after T074, T057; FR-030, FR-031, US6-AS1 to AS8): after a reset, the seed catalog and the five earlier demo tasks, with the test's own provider at a run time on each of the seven weekdays: the results; `GetBandsAsync`, `GetBandSummaryAsync` (2, 2, 1, 1) and `GetCatalogHabitPerformanceListAsync` at the run time give FR-031's figures; `demo14@example.com` reads "Demo Gia" not in a band and `demo15@example.com` does not take part; `demo1` to `demo7` do not take part and their figures are unchanged; a second run gives "already exists" and changes nothing; a registered user taking part as "demo ada" makes `demo8@example.com` "public display name already taken" and absent, with `demo9` to `demo15` created (the key check); an existing `demo9@example.com` gives "already exists"; a fault in the middle of one account's write leaves no row of it. The email branch that T073 changes in the shared `CreateUserAsync` is reached only when two writers race on one email (every demo service checks the email first, and `UserManager.CreateAsync` rejects a stored duplicate before any insert), and that race can be staged through the public ports: run, 20 times with fresh prefixed emails, two concurrent `IDemoCommunityStore.CreateDemoCommunityAccountAsync` calls from two scopes (`Task.WhenAll`, as T031) with the same email and two different free names, and two concurrent `IDemoHistoryStore.CreateDemoHistoryAccountAsync` calls with the same email; each pair gives exactly one `Created` and one `EmailTaken`, never `DisplayNameTaken` and never an exception, so a mapping that swaps the two indexes or maps every violation to one of them fails. Two concurrent `CreateDemoCommunityAccountAsync` calls with different emails and the same name give one `Created` and one `DisplayNameTaken` (the key check under its lock). The plan (Work order 4, R-10) also asks for a name taken "at insert". This test does not stage that race: the key check holds an `UPDLOCK, HOLDLOCK` range lock until the commit, so another session's insert of the same key waits for it and the insert path cannot be reached by a concurrent writer, and staging it would need a seam inside the internal writer that the Conventions rule out (no `InternalsVisibleTo`, no change to `AddHtPersistence`; a test trigger on `AspNetUsers` would conflict with the `OUTPUT` clause EF uses to read back the database-default columns on insert). The index tell-apart that path relies on is the one `HabitMapping` overload, which T031's concurrent saves reach through `CommunityStore` (the display-name index) and the email races above reach through `CreateUserAsync` (the other index). In the same task, correct research.md R-10's demo community loading bullet and plan.md Work order step 4 ("a name taken at insert") to say the name is taken by the key check, the at-insert path is defensive and not staged, and why (constitution, Governance: no silent divergence). After the first run, `GetCommunityAsync` at the run time reads in under 2 seconds (SC-007, with T059's bound)
- [X] T077 [US6] Add the step "Demo community loading" after "Demo goal-change loading" to `src/HT.Ui/Operator/StartupTasks.cs` through `RunStepAsync`, with a `LoggerMessage` "Demo community loading: {Result}" for a missing or weak password, the account lines through `LogHistoryAccountLines` ("Demo account {email}: created" with the goals and records lines, "already exists" or "public display name already taken" with no further line), and the fault line "Demo community loading failed; the app starts without it" through `LogStepFailed`, with no secret or value (after T074; HP-009, contracts/host.md "Operator log"). Update `tests/HT.UiTests/Host/StartupLogTests.cs` and `tests/HT.UiTests/Operator/StartupTasksDemoTests.cs`, whose exact "Demo " lines now expect `demo8@example.com` to `demo15@example.com` after `demo7@example.com` (a change on purpose), and add the missing-password, weak-password, taken-name and fault cases (the fault does not stop the start)
- [X] T078 [US6] Add `ReadBands(html)` (band label → names, from each `.ht-bandlist__row`, the names hidden behind "+ N more" included), `ReadPerformance(html)` (catalog habit → band cell, contributors cell, from the "Catalog habit performance" table's rows by their first cell) and `ReadBandNow(html)` (in the card titled "What others can see", found as `ReadCardText` finds a card, the text of the first `.ht-num` element after the element whose text is "Your band now", or null) to `tools/HT.SmokeCheck/PageReader.cs`, with their cases in `tests/HT.UiTests/SmokeChecks/PageReaderTests.cs`, over markup copied from the pages of T062 and T044 (after T044, T062; HP-012, contracts/host.md "Smoke check")
- [X] T079 [US6] Add check 10 `demo community demo8@example.com` after check 9 to `tools/HT.SmokeCheck/SmokeCheckRunner.cs` and the `SmokeCheckCoverage` entries for every data parameter of `IDemoCommunityStore.CreateDemoCommunityAccountAsync` (`email`, `password`, `profile`, `publicDisplayName`, `goals`) to `tools/HT.SmokeCheck/SmokeCheckCoverage.cs` (after T077, T078; HP-012, contracts/host.md "Smoke check"): parts 1 to 7 as an anonymous visitor on `/community`, part 8 signed in as `demo8@example.com` on `/profile?tab=community`; expected names, bands, habits and figures from `DemoCommunity.ExpectedBands`, `ExpectedPerformance` and `SignInBand`, and every text from `CommunityTexts`, so no text is typed in the tool; every expected text matched whole and ordinally; "PASS demo community demo8@example.com (8 of 8)" or the FAIL line with the first failing reason in contracts/host.md's order, never a display name, habit, band, count or page content; no `TIMING` change (`later` stays check 5's). In the same change: `RunnerBehaviourTests.GoodSite()` and the tests that index lines by position; `SmokeCheckHostTests`' exact lines, its check list and its forbidden texts (the demo accounts' goals); `CoverageTests` (`IDemoCommunityStore` joins `Ports` and the class's doc comment; 22 to 27 entries; each earlier slice's count keeps its number by excluding `IDemoCommunityStore`: slice 5's 10 near line 98, slice 6's 14 near line 117 and slice 7's 18 near line 135 add it to their filters, and slice 8's total of 22 near line 153 becomes a count that excludes it; a new slice-9 test checks the port's five entries and the new total of 27); and the coverage table and check 10 in `specs/003-demo-hosting/contracts/smoke-check.md`

**Checkpoint**: the full suite passes; the host runs demo community loading as startup step 8, after demo goal-change
loading, and the smoke check has check 10. Commit.

---

## Phase 9: Polish & cross-cutting concerns

- [X] T080 [P] Update `docs/operations/hosted-demo.md` (`demo8@example.com` to `demo15@example.com`, the new startup step and its lines, check 10) and the Status section of `README.md` (slice 9's line, as slice 8's reads) (plan, Work order 8)
- [X] T081 [P] Update `CONTEXT.md` only if implementation sharpened a term; the spec's entries are already there. Record "no change" in the task's note otherwise
  - Note: no change; the slice-9 entries (Public display name, Community participant, Consistency Band, Counted result, Rolling 30-day window, Community consistency, Catalog habit performance, Contributor, Demo community loading, and Demo account and Demo refresh with demo8 to demo15) match the glossary names and what `HT.Domain.Community` and `DemoCommunity` built.
- [X] T082 Run Stryker from `tests/HT.UnitTests`: `dotnet stryker --project HT.Domain.csproj` and `dotnet stryker --project HT.Application.csproj`, the whole project (in a worktree `--since` finds nothing; ADR 0022). Fix every surviving mutant in the new code (`HT.Domain.Community`, `CommunityService`, `CommunityTexts`, the views' equality, `DemoCommunity`, `DemoCommunityService`) with a test; a `// Stryker disable` comment only for an equivalent mutant, with its reason. Report the scores
- [X] T083 Compare the public API of `HabitTracker.slnx` with T002's baseline (FR-018): run the three `roslynator list-symbols` commands again and diff them. Only additions are allowed, and only those listed in data-model.md and the Conventions; a changed or removed public member is a failure to fix, not to accept
- [X] T084 [P] Run `roslynator analyze HabitTracker.slnx` and `jb inspectcode HabitTracker.slnx --stdout -f=Text -e=WARNING --caches-home=<scratchpad>/jbcache --no-updates` and compare with the `CLAUDE.md` baseline (815 diagnostics, 65 not from the compiler; 254 `jb` warnings, 2026-11-22). Fix every new finding in this slice's code that is not one of the known false positives; update the baseline numbers and date in `CLAUDE.md`, saying where the change comes from
- [X] T085 Run `dotnet build HabitTracker.slnx` and `dotnet test HabitTracker.slnx --nologo -v q --logger "console;verbosity=minimal"`: no warning, every test passes. Then walk quickstart.md section 3 against the running app as far as the session allows (sign-ins as demo accounts use the demo password from User Secrets, which is never read or printed; if it cannot be typed by the owner, label that part unverified). The hosted steps of quickstart.md section 4 stay unverified until the deployment (constitution V)
  - Note (2026-12-02): build 0 warnings; full suite PASS (Unit 4256, Architecture 207, UI 1237, Integration 344). Quickstart section 3 walked on the local dev database right after startup step 8 created demo8 to demo15: the visitor Home (2, 2, 1, 1 participants, "Open Consistency Bands →"), `/community` as a visitor (Notice "Register and opt in to appear here.", "6 participants · names in alphabetical order", the six names in their bands, no Demo Gia, Yoga 90%+ / 5 contributors, Reading 50%+ / 6 contributors, every other habit "Insufficient community data" / "fewer than 5") and the Yoga and Walking cards match. Unverified by hand: the signed-in rows (demo14, demo1, administrator) and the new-user steps 1 to 5, which need the demo password or a new account; their behaviour is covered by `CommunityProfileHostTests`, `CommunityHostTests` and `CommunityPrivacyHostTests`. No band has more than 6 names in the demo, so "+ N more" was not seen in the app (covered by `BandListTests`). Quickstart section 4 stays unverified until the deployment.
- [X] T086 Keep slice 9's Status in `docs/roadmap.md` at `implementing` and set its `updated_at` to today, as slice 8 did at this point. The next status, `AC tests green`, is set after `/speckit-ac-tests-analyze`, which the owner starts

---

## Dependencies & execution order

### Phase dependencies

- **Setup (Phase 1)**: no dependency.
- **Foundational (Phase 2)**: after Setup. Blocks every story. Inside it: design (T003 to T011) and Domain (T012 to
  T024) can run side by side; the storage (T025 to T032) needs T012; the texts (T033, T034) need T013; the views and
  results (T035, T036) need T013 and T033.
- **US1 (Phase 3)**: after Phase 2.
- **US2 (Phase 4)**: after US1 (`CommunityService` exists and is registered, T037, T038).
- **US3 (Phase 5)**: after US2 (T047's shared computation).
- **US4 (Phase 6)**: after US2 and US3 (`GetCommunityAsync` combines both; the page shows the BandList and the
  table).
- **US5 (Phase 7)**: after US1 to US4 (its tests cover every use case and every page).
- **US6 (Phase 8)**: after Phase 2 for T070 to T074 and T075; T076 after US4 (`GetCommunityAsync` and the views);
  T077 after T074; T078 and T079 after US1 and US4 (the Profile's Community tab and the Community page).
- **Polish (Phase 9)**: after every story.

### User story dependencies

- **US1 (P1)**: Phase 2 only. MVP.
- **US2 (P1)**: needs US1's service and registration.
- **US3 (P2)**: needs US2's computation.
- **US4 (P2)**: needs US2 and US3.
- **US5 (P1)**: needs US1 to US4.
- **US6 (P2)**: the data, port, store and service need Phase 2 only; the integration figures need US2 to US4; the
  smoke check needs US1 and US4.

### Within each story

Application first, then its tests (which name the task they follow), then the components, then the page, then the
host tests. Tests written before their implementation task fail first, then pass.

## Parallel opportunities

- Phase 2: T003 to T009 and T011 (eight design and ADR files); T012 to T014 side by side; T017 to T023 (seven test
  files) once their tasks are done; T027 beside T025 and T026; T030 to T032 side by side; T033 beside the storage
  tasks.
- US1: T039 to T041 once T038 is done; T042 beside them.
- US2: T048 to T050 once T047 is done.
- US3: T053 and T054 once T052 is done.
- US4: T058 and T059 once T057 is done; T060 and T061 beside them.
- US5: T066 to T069 side by side.
- US6: T070 beside the earlier phases; T072 once T071 is done; T075 once T072 is done; T076 once T074 and US4 are
  done.

### Parallel example: Phase 2 Domain tests

```text
After T012 to T016:
  T017 PublicDisplayNameTests      T018 ConsistencyBandsTests      T019 Rolling30DayWindowTests
  T020 CountedResultsTests         T021 CountedResultsTimeZoneTests
  T022 CommunityFiguresTests       T023 CatalogHabitPerformanceTests
Then T024 (PublicSurfaceTests).
```

### Parallel example: User Story 4

```text
After T057 (GetCommunityAsync):
  T058 CommunityReadTests.cs       T059 CommunityTimingTests.cs (integration)
  T060 SiteNav + HtIcon            T061 CommunityNotice + BandSummary
Then T062 (Community page) and T063 (Home), then T064 (bUnit) and T065 (host).
```

## Implementation strategy

### MVP first (User Story 1)

1. Phase 1 and Phase 2: the design, ADR 0030, the Domain rules, the migration and store, the texts, views and
   results.
2. Phase 3 (US1): taking part from the Profile's Community tab.
3. **Stop and validate**: take part, rename, stop; read the participation and its band now at the read time.

### Incremental delivery

1. US1: consent and the public display name.
2. US2: the bands and the band summary as use cases, and the BandList.
3. US3: catalog habit performance and the habit page's card.
4. US4: the Community page, the navigation and the visitor Home's section.
5. US5: privacy across every use case and page.
6. US6: the demo accounts, the startup step and check 10.
7. Polish: Stryker, the API comparison, the analyzers, the docs and the full run.

Each checkpoint leaves the full suite green and is committed. The acceptance tests of all eight features with
acceptance tests (F001, F002, F004, F005, F007, F008, F009, F010) run after `/speckit-implement`, when the owner
starts `/speckit-ac-tests-write` and `/speckit-ac-tests-analyze`.
