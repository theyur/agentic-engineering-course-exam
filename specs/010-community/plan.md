# Implementation Plan: Community

**Branch**: `claude/speckit-specify-slice-9-727a1a` | **Date**: 2026-11-28 | **Spec**: [spec.md](spec.md)

**Input**:

- the feature specification `specs/010-community/spec.md`;
- the acceptance criteria [acceptance.md](acceptance.md) and
  `tests/HT.AcceptanceTests/Features/F010/community.feature`, both locked (2026-11-28);
- [ADR 0028](../../docs/adr/0028-community-figures.md) (D-1, D-2, D-3, D-6, D-7) and
  [ADR 0029](../../docs/adr/0029-demo-community-loading.md) (D-4), with ADR 0016 (time zones), ADR 0018 and ADR 0020
  (evaluation and figures on read), ADR 0024 (excusals and pauses), ADR 0025 and ADR 0027 (attempts).

## Summary

A registered user can turn on community participation with a public display name, change the name, or turn
participation off, from the Profile's Community tab. Anyone, including anonymous visitors, sees:

- the four Consistency Bands, each with the names of the qualified participants in alphabetical order;
- the band summary, on the visitor Home;
- catalog habit performance for every Published catalog habit: a band and a contributor count with 5 or more
  contributors, "Insufficient community data" otherwise. It shows on the Community page and on the habit's own page.

Everything is computed on read from stored facts and the supplied time. Nothing derived is stored. A seventh startup
task, demo community loading, creates `demo8@example.com` to `demo15@example.com`, which fill every band and give
"Yoga" and "Reading" a band.

The work splits by layer:

- **`HT.Domain`**, the new namespace `HT.Domain.Community`:
  - `PublicDisplayName` (trimmed, at most 30, no "@", an invariant upper-case key) and `CommunityParticipation`
    (research R-01);
  - `CountedResults.Of(goal, records, exemptions, now)`: a goal's counted results in its rolling window, with the same
    `Evaluator`, version and exemption rules as its History (R-02);
  - `ConsistencyBand`, `ConsistencyBands` (exact integer and `BigInteger` comparisons), `CommunityFigures` and
    `CatalogHabitPerformance`, which has no field for a value below the minimum (R-03).
- **`HT.Application`**, the new namespace `HT.Application.Community`:
  - `CommunityService`: the acting user's own participation (read, save), and the bands, band summary, performance
    list, one habit's performance and the whole page from one read, which take no acting user (R-05);
  - the port `ICommunityStore`, whose `ReadParticipantsAsync` is the one read across accounts, limited to consenting
    participants' catalog-habit facts (R-04, [ADR 0030](../../docs/adr/0030-community-reads.md));
  - `CommunityTexts` (R-06);
  - demo community loading: `DemoCommunityService`, `DemoCommunity` and the port `IDemoCommunityStore` (R-07).
- **`HT.Persistence`**:
  - one migration, `Community`: three columns on `AspNetUsers` and a unique filtered index on the name key (R-01);
  - an internal `CommunityStore`: one conditional participation write, and three statements for the whole community
    read;
  - an internal `DemoCommunityStore` over a new `DemoAccountWriter.CreateParticipantAsync`.
- **`HT.Ui`**:
  - the Community page, the Profile's Community tab, the visitor Home's Community section, the habit page's community
    card and the "Community" link in TopNav and MobileNav;
  - the components `BandList` (an island), `BandSummary`, `CommunityNotice`, `HabitPerformanceCard`,
    `ParticipationForm` and `Toggle`;
  - the host's eighth startup step, and smoke check 10.

  `design/` changes first (constitution IV, ADR 0008; R-09).

## Technical Context

**Language/Version**: C# on .NET 10 (`net10.0`), with nullable reference types and implicit usings on, and
warnings as errors. Unchanged.

**Primary Dependencies**: unchanged. ASP.NET Core 10 (Blazor static SSR with Interactive Server islands), EF Core 10
with SQL Server, Identity's EF stores, and NodaTime 3.2.x inside `HT.Domain` only (ADR 0017). `System.Numerics` for
the exact mean is part of the BCL. No new package.

**Storage**: SQL Server, the databases of slices 1 to 8, plus one migration, `Community`
([data-model.md](data-model.md#tables-migration-community)): `AspNetUsers` gains `TakesPartInCommunity`,
`PublicDisplayName` and `PublicDisplayNameKey`, with a unique filtered index on the key. Only facts are stored, never a
band or an aggregate (ADR 0020).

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

- Every community view costs one `ReadParticipantsAsync` (three statements, whatever the number of participants) and
  one catalog list read. The evaluation runs in memory over at most 37 days per goal.
- The Community page renders from one `GetCommunityAsync` call, plus the acting user's own participation.
- SC-007, the Community page within 2 seconds on the hosted demo: an integration timing test reads it with the demo
  data and with 100 synthetic participants of 3 goals each (R-10).
- Reading one's own participation reads only one's own facts.

**Constraints**:

- No clock, time-zone or culture read in Domain or Application (constitution II). Time enters as `TimeProvider`, read
  once per call. Names compare by `ToUpperInvariant` and ordinal comparison.
- Nothing derived is stored (ADR 0018, ADR 0020).
- Consent is applied in the store read, and qualification and the minimum in the Domain (constitution III, FR-017).
  The views carry only names, bands, counts and catalog habit names (FR-016).
- No member of `CommunityService` takes another account's identifier (FR-005).
- No note, custom habit name or recorded amount in any log, exception or error page (HP-011).
- **Locked AC code.** The constructors, method signatures, positional records and port members of slices 1 to 8 stay
  as they are, so the locked AC code of F001 to F009 compiles and passes unchanged (FR-018, FR-030). This slice adds
  new types, new port interfaces, three `HtUser` properties and one constant on an existing public class
  (`OperatorTexts.DemoDisplayNameTaken`), all compile-safe. No existing port gains a member and no existing public
  signature changes, so no existing implementer or test double breaks.
- `design/` comes first, and the pages use tokens only (constitution IV).

**Scale/Scope**:

- 7 new use cases in 1 service, and 1 operator use case (`DemoCommunityService`).
- 2 new ports (`ICommunityStore`, `IDemoCommunityStore`), 3 new columns, 1 index and 1 migration.
- 1 new page (Community). 3 changed pages: Profile, Home and the catalog habit page. The shell `SiteNav` changes too.
- 6 new components: `BandList`, `BandSummary`, `CommunityNotice`, `HabitPerformanceCard`, `ParticipationForm` and
  `Toggle`. `HtIcon` gains `users`.
- 1 new startup task and 1 new smoke check.
- 8 demo accounts, 16 demo goals.

## Constitution Check

*GATE: checked before Phase 0 and again after Phase 1. Pass, with one justified exception to III in Complexity Tracking. No `[NEEDS CLARIFICATION]` marker is open:*

- *SPEC §11.5 and §11.6 are decided as D-1 and D-2, with D-3, D-6 and D-7, in ADR 0028. D-4 is in ADR 0029. D-5 is in
  the spec's Clarifications.*
- *D-8 is deferred to slice 11, which builds the Admin Accounts page. This slice gives administrators no use case for
  another account's participation, so nothing here depends on it.*
- *The tension between SPEC §7.3's exact counts and constitution III, raised with the owner in D-7, doesn't change this
  slice's acceptance criteria or design (FR-015). It is recorded under "Gates before the next step".*
- *No spec discrepancy blocks planning (see "Spec discrepancies").*

| Principle | Status | How this plan meets it |
|---|---|---|
| I. Ubiquitous Domain Language | met | **Names.** Each Domain type that stands for a glossary term carries the term itself (`CONTEXT.md`, added with the spec): `PublicDisplayName`, `CommunityParticipation` and `CommunityParticipant` (community participant), `ConsistencyBand`, `CountedResult`, `Rolling30DayWindow` (rolling 30-day window), `CommunityConsistency` (community consistency), `CatalogHabitPerformance` (catalog habit performance), contributor in member names (`Contributors`), and `DemoCommunityService` (demo community loading). Application types add a role suffix to the term (`CatalogHabitPerformanceView`, `ParticipationView`), as slices 1 to 8 do. The words "rank", "score", "leaderboard", "top", "percentile" and "share" (for a community consistency) appear nowhere.<br>**Homonym.** The personal figure stays `Consistency` (slice 6). The community figure is always `CommunityConsistency`, the glossary's own term, and is never shown as a percentage.<br>**Glossary.** The `CONTEXT.md` entries were added with the spec on 2026-11-28. Critic pass 1 (plan) found three synonyms (`CommunityShare`, `CommunityWindow`, `HabitFigure`). They are renamed to the terms above. |
| II. Deterministic, Reproducible Evaluation | met | **One function.** Counted results are a pure function of the goal, its records, its exemptions and the supplied instant (`CountedResults.Of`). They are evaluated by the same `Evaluator`, version rule and exemption rule as the goal's History (R-02). So a correction, a settings change or a pause gives the same figures as if it had been there from the start.<br>**Exact comparison.** Bands use integer and `BigInteger` arithmetic with no rounding (R-03).<br>**Nothing stored.** Bands and aggregates are derived on every read (ADR 0020).<br>**Boundaries.** Unit tests cover both sides of each boundary (SC-002): 9 and 10 counted results; each band limit at, just below and just above it; a week whose Sunday is just inside and just outside the window; the ending date of an attempt; Pending on the last two days; a read at 23:59:59 and 00:00; contributors at 4 and 5; a mean of exactly 90% and 89% (R-10).<br>**Clock rule.** `ClockReadTests` covers every Domain and Application type, the new ones included. |
| III. Privacy Enforced Below the UI | met, with one justified exception (Complexity Tracking) | **Exception.** The community views read consenting participants' private facts (goals, records, exemptions) without an acting user. They can't be scoped to one owner, because their whole purpose is to combine several. So III's first bullet (owner scope) and, following from it, its second (denial tests for another user, an administrator and an anonymous visitor) don't apply to them: FR-011 and AC-052 require the same content for all three. The exception, the tests that replace the denial tests, the simpler alternatives and why they fail are in Complexity Tracking and in [ADR 0030](../../docs/adr/0030-community-reads.md). The participation use cases meet both bullets, and III's other bullets hold for every use case.<br>**Access.** `GetParticipationAsync` and `SaveParticipationAsync` take the acting user first and refuse the anonymous visitor and administrators before any store call. They act only on the acting user's own account. No member takes another account's identifier (FR-005).<br>**Projection.** Community views are built from names, bands, counts and catalog habit names only (FR-016). The projection the constitution names is `CommunityFigures` and the view types built from it. The raw facts never leave `CommunityService`. Consent is applied in the one cross-account store read. It loads only participants' catalog-habit goals, records without notes and exemptions without reasons. The Domain `Goal` it builds carries its owner's `AccountId` and its `GoalId`, which the Domain invariants require, but no view or result carries either (R-04, [ADR 0030](../../docs/adr/0030-community-reads.md)). Qualification and the 5-contributor minimum are applied in `CommunityFigures`, and `CatalogHabitPerformance` has no field for a value below the minimum (R-03, FR-017).<br>**Next read.** Withdrawal and corrections show on the next read, because nothing is stored (FR-004).<br>**Tests.** Negative tests for an administrator and an anonymous visitor on both participation use cases (SC-005). Integration tests against SQL Server run `CommunityService` over the real `CommunityStore` and show that the community views hold only the fields of FR-016. The seeded email, account name, goal name, note, reasons, ending note, custom habit name and recorded amounts appear in no view (HP-010). A store-level test shows the read loads no non-participant, administrator, custom-habit goal, note or reason.<br>**Logs.** Log capture proves HP-011.<br>**Demo data.** Demo community loading writes only for the accounts it creates, through a port fenced to its service (ADR 0013). |
| IV. Design-System Fidelity and Accessible UI | met | **Design first.** `design/` changes first (Work order step 1), including the Toggle's form variant and BandList's one "+ N more" state (R-09).<br>**Components.** BandList, BandSummary, CommunityNotice, HabitPerformanceCard, ParticipationForm and Toggle are each one Razor component. Notice, HtCard, DataTable, Tabs, TextField and HtButton are reused as they are.<br>**Texts.** All texts come from `CommunityTexts` (HP-006). Bands are always named in words.<br>**Accessibility.** The Toggle is a labelled native checkbox with `role="switch"`, the name field uses `aria-invalid` and `aria-describedby`, table headers have `scope="col"`, and "+ N more" has `aria-expanded`. bUnit tests check each (HP-007, SC-008). |
| V. Verified, Not Asserted | met | **Verification.** Build and the full suite run before any report of done. Steps 3 and 4 of the Work order are verified and committed together.<br>**Architecture rules** (R-10):<br>• `ICommunityStore` is fenced to `CommunityService` and `IDemoCommunityStore` to `DemoCommunityService`, both kept away from every HT.Ui type;<br>• `DemoCommunityService` joins the operator-services rule;<br>• `CommunityStore` and `DemoCommunityStore` join the internal-store rules;<br>• the new public types join `PublicSurfaceTests`;<br>• `UseCaseParameterTests` covers the new members. It allows `ReadParticipantsAsync` its missing owner as the named exception of [ADR 0030](../../docs/adr/0030-community-reads.md), not by analogy with `CountUsingCatalogHabitAsync`, which returns only a count.<br>**Enforcing mechanism.** Name uniqueness is enforced by a unique index, not only by a check in the use case (R-01). The first Domain types of `HT.Domain.Community` are covered by the existing Domain rules, which apply to the whole assembly, and also by the stricter per-namespace rules: `HT.Domain.Community` joins `DomainDependencyTests.RecordsAndEvaluation`, so it depends only on `HT.Domain` and `System` and `ClockReadTests.RecordsAndEvaluationReadNoClockTimeZoneOrCulture` forbids it the clock, time zones (NodaTime, `HT.Domain.Time`) and culture (T024).<br>**Unverified.** The hosted smoke check, SC-007 on the hosted demo and the daily refresh are labelled unverified, each with a quickstart step.<br>**Gate.** The pre-commit gate stays on. |
| VI. Demonstrable Vertical Slices | met | **Slice.** Domain rules, use cases, storage, pages, tests and demo data ship together.<br>**Demo.** `demo8` to `demo15` show, on every day: a name in every band, "Yoga" with "90%+" and 5 contributors, "Reading" with "50%+" and 6, "Walking" and every other habit with "Insufficient community data", a participant in no band, and an account that does not take part (FR-031, SC-006). The names start with "Demo", so they are visibly synthetic, and they obey the same consent rules as real data.<br>**Infrastructure.** Nothing beyond one startup task. The daily refresh re-creates the accounts. |
| Decision Discipline | met | **Recorded decisions.** SPEC §11.5 is D-1 and SPEC §11.6 is D-2. Both are in ADR 0028 with D-3, D-6 and D-7, and D-4 is in ADR 0029, all dated in `## Clarifications`. D-5 is in Clarifications. D-8 is a recorded deferral with a roadmap row.<br>**This plan**, against the constitution's three tests (spans features, hard to reverse, rejects real alternatives):<br>• The consent-scoped community read (R-04) meets all three. It is the first read that returns private facts of several owners, slice 11's deactivation will suspend participation through it, and it rejects storing derived figures and per-owner reads. So it becomes **[ADR 0030](../../docs/adr/0030-community-reads.md), "Community reads: one read of consenting participants' catalog-habit facts"**, written in Work order step 1, before any code. It records R-04's decision and alternatives, the constitution III exception (Complexity Tracking), the fields the read may and may not carry (R-04's list), and the fence on its port.<br>• Storing participation on the account row with a unique key (R-01) applies D-5 with the established name-key rule of slice 2. It is easy to change and needs no ADR.<br>• The other choices (R-02, R-03, R-05 to R-11) apply ADR 0028 and ADR 0029 inside this slice and are recorded in research.md. |

## Project Structure

### Documentation (this feature)

```text
specs/010-community/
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
│   └── Community/                      # PublicDisplayName, PublicDisplayNameProblem, CommunityParticipation,
│                                       #   ConsistencyBand, ConsistencyBands, CommunityConsistency, CommunityRules,
│                                       #   Rolling30DayWindow, CountedResult, CountedResults, CommunityParticipant,
│                                       #   CommunityFigures, BandMembers, CatalogHabitPerformance (all new)
├── HT.Application/
│   ├── Community/                      # CommunityService, ICommunityStore, CommunityParticipantFacts,
│   │                                   #   CommunityGoalFacts, ParticipationWriteOutcome, views, results,
│   │                                   #   CommunityTexts (all new)
│   ├── Operator/                       # DemoCommunityService, DemoCommunity, DemoParticipantAccount,
│   │                                   #   IDemoCommunityStore, CreateDemoCommunityAccountOutcome,
│   │                                   #   DemoCommunityLoadingResult, DemoCommunityAccountResult (new);
│   │                                   #   OperatorTexts.DemoDisplayNameTaken
│   └── ApplicationServiceCollectionExtensions.cs   # + CommunityService, DemoCommunityService
├── HT.Persistence/
│   ├── Identity/HtUser.cs              # + TakesPartInCommunity, PublicDisplayName, PublicDisplayNameKey
│   ├── Community/CommunityStore.cs     # ICommunityStore (internal, new)
│   ├── Goals/GoalMapping.cs            # reused for the community read's goals (no own name)
│   ├── Habits/DemoAccountWriter.cs     # + CreateParticipantAsync
│   ├── Habits/DemoCommunityStore.cs    # IDemoCommunityStore over DemoAccountWriter (internal, new)
│   ├── HtDbContext.cs                  # the three columns, their save behaviour, the filtered unique index
│   ├── Migrations/                     # + <timestamp>_Community
│   └── PersistenceServiceCollectionExtensions.cs   # + ICommunityStore, IDemoCommunityStore
└── HT.Ui/
    ├── Operator/StartupTasks.cs        # + Demo community loading step
    └── Components/
        ├── Community/                  # BandList (island), BandSummary, CommunityNotice, HabitPerformanceCard,
        │                               #   ParticipationForm (new)
        ├── Shared/                     # Toggle (new); HtIcon (+ users)
        ├── Layout/SiteNav.razor        # Community link, wide and mobile
        └── Pages/                      # Community (new); Profile (?tab=community); Home (visitor section);
                                        #   CatalogHabitDetail (community card)

tools/HT.SmokeCheck/                    # check 10 demo community; PageReader.ReadBands, ReadPerformance, ReadBandNow; coverage entries

tests/
├── HT.UnitTests/                       # Domain/Community, Application/Community, Application/Operator;
│                                       #   Fakes/ (FakeCommunityStore, FakeDemoCommunityStore)
├── HT.ArchitectureTests/               # R-10 rules
├── HT.IntegrationTests/                # Community/ (migration, uniqueness, read, logs, timing), Operator/
├── HT.UiTests/                         # components, pages, startup and smoke check tests
└── HT.AcceptanceTests/                 # outside the solution; written by the AC workflow

design/                                 # changed first (Work order step 1)
docs/adr/0030-community-reads.md        # new (Work order step 1)
specs/003-demo-hosting/contracts/smoke-check.md   # coverage table rows, check 10
docs/operations/hosted-demo.md, docs/roadmap.md, README.md   # demo8 to demo15, status
```

**Structure Decision**: the four production projects stay, and no project is added.

- The community rules are Domain rules in a namespace of their own, `HT.Domain.Community`. They use the goal
  timeline, the evaluator and the exemptions, and change none of them.
- The use cases live in `HT.Application.Community`, behind the one port `ICommunityStore`, fenced to
  `CommunityService` (R-04, R-05).
- Participation lives on the account row (R-01). Its store is a new internal `CommunityStore`, so `IAccountStore`, a
  port the locked AC code implements against, gains no member.
- Demo community loading sits with the other operator capabilities. Its port is public for the AC reference export
  and fenced by architecture rules (ADR 0010, ADR 0013), and it is implemented internally in `HT.Persistence`.

## Work order

`/speckit-tasks` should follow this order, because later steps need earlier ones:

1. **Design first** (constitution IV, ADR 0008). Make the changes in the spec's "Design changes before build" list:
   - `PageCommunity`, `PageProfile`, `PageHomeVisitor` and `PageHabitDetail` (slice-9 states);
   - `TopNav`, `MobileNav` (with the `users` icon), `BandList` (one "+ N more" state) and `BandSummary`;
   - `Toggle` (the form variant, a native checkbox with `role="switch"` styled by `:checked`);
   - `design/pages.md` (a "Slice 9" section) and `design/README.md`.

   Then copy any changed `design/css` file to `src/HT.Ui/wwwroot/css`. In the same step, write **[ADR 0030](../../docs/adr/0030-community-reads.md)**,
   "Community reads: one read of consenting participants' catalog-habit facts" (Constitution Check, Decision
   Discipline).

   **Roadmap status, after each step** (docs/roadmap.md "Updating this file"):
   - `planned`: set with this plan. The row went from `clarified` straight to `planned`, skipping `acceptance locked`
     and `features locked`; this change covers those two as well;
   - `tasks ready` after `/speckit-tasks`;
   - `implementing` with the first code commit;
   - `AC tests green` after `/speckit-ac-tests-analyze`;
   - `shipped` in the commit right after the PR opens.
2. **Domain**:
   - `PublicDisplayName`, `PublicDisplayNameProblem`, `CommunityParticipation`;
   - `ConsistencyBand`, `ConsistencyBands`, `CommunityConsistency`, `CommunityRules`, `Rolling30DayWindow`;
   - `CountedResult`, `CountedResults`;
   - `CommunityParticipant`, `CommunityFigures`, `BandMembers`, `CatalogHabitPerformance`;
   - the boundary unit tests (R-10).

   The Domain architecture rules already cover the whole assembly. `HT.Domain.Community` also joins the stricter
   per-namespace rules of `DomainDependencyTests.RecordsAndEvaluation` and `ClockReadTests`, and its public types join
   `PublicSurfaceTests` (T024).
3. **Application** and 4. **Persistence**, verified and committed **together**. After step 3 alone,
   `AddHtApplication` registers `CommunityService` and `DemoCommunityService`, whose ports have no implementation.
   That fails `ValidateOnBuild` in every integration and host test, as in slices 2 and 4 to 8.
   - Step 3:
     - `CommunityService`, `ICommunityStore`, the facts, views, results and `CommunityTexts`;
     - `DemoCommunity`, `DemoParticipantAccount`, `DemoCommunityService`, `IDemoCommunityStore` and their results,
       and `OperatorTexts.DemoDisplayNameTaken`;
     - the fakes `FakeCommunityStore` and `FakeDemoCommunityStore`, and the unit tests;
     - the architecture rules, in the same commit as the services (R-10): the two port fences in the Application and
       HT.Ui, `DemoCommunityService` in the operator-services rule, the new public types in `PublicSurfaceTests`,
       `UseCaseParameterTests`.

     The bUnit page services (`tests/HT.UiTests/Components/Pages/PageServices.cs`) register `CommunityService` and
     the two fakes in the same commit.
   - Step 4:
     - `HtUser`'s three properties, `HtDbContext` (save behaviour, collation, filtered unique index) and the
       `Community` migration;
     - `CommunityStore` (internal), with the participation write and the three-statement community read;
     - `DemoAccountWriter.CreateParticipantAsync` and `DemoCommunityStore` (internal), with their registrations;
     - the internal-store architecture rules for `CommunityStore` and `DemoCommunityStore`;
     - the integration tests: migration, concurrent names, kept and freed names, a password change that does not roll
       participation back, participation across sign-in, the store read's fields and statement count (a
       `DiagnosticListener` subscription, R-10), the community views against FR-016 over the real store (HP-010),
       demo community loading with a name taken by the key check, log capture and the SC-007 timing test. (Corrected
       in tasks T076, 2026-12-02: the name is taken by the key check under its `UPDLOCK, HOLDLOCK` range lock, so a
       concurrent writer waits for it and never reaches the unique index; the at-insert path is defensive and not
       staged, because staging it needs a seam inside the internal writer that ADR 0010 rules out. See research R-10.)
5. **Host**:
   - the "Demo community loading" startup step (HP-009);
   - `StartupLogTests` and `StartupTasksDemoTests` updated to expect `demo8@example.com` to `demo15@example.com`
     after `demo7@example.com`, with the new fault test.

   The smoke check waits for step 7.
6. **Pages**:
   - `Toggle`, `BandSummary`, `BandList`, `CommunityNotice`, `HabitPerformanceCard` and `ParticipationForm`;
   - `SiteNav` and `HtIcon`'s `users`;
   - the Community page;
   - the Profile's Community tab;
   - the visitor Home's section;
   - the catalog habit page's card;
   - SC-001's action counts as host tests: taking part in three actions, stopping in two.

   Each comes with bUnit and host tests. The tests the spec's "Earlier requirements and tests this slice changes"
   names are updated in the step that changes their page: `SiteNavTests`, `CatalogHabitDetailTests`,
   `HomeVisitorTests`, `ProfilePageGoalHistoryTests` and `ProfilePageTests`.
7. **Smoke check** (HP-012), after the pages:
   - check 10, `PageReader.ReadBands`, `ReadPerformance` and `ReadBandNow`, and the coverage entries. The expected names, bands,
     habits and counts come from `DemoCommunity`'s smoke-check members and the texts from `CommunityTexts`, so no text
     is typed in the tool. The failure reasons are the ordered list in contracts/host.md, and none names a display
     name, habit or figure;

   - in the same change:
     - `RunnerBehaviourTests.GoodSite()` and the tests that index lines by position;
     - `SmokeCheckHostTests`' exact lines, its check list and its forbidden texts (the demo accounts' goals);
     - `CoverageTests` (the port list, the earlier slices' "excluding" filters, the new total);
     - the coverage table and check 10 in `specs/003-demo-hosting/contracts/smoke-check.md`.
8. **Docs**:
   - the README status line (the roadmap row follows each step, step 1);
   - `docs/operations/hosted-demo.md` (`demo8` to `demo15`, the startup lines, check 10);
   - `CONTEXT.md`, only if implementation sharpens a term (the spec's entries are already in).
9. **AC tests**: `/speckit-ac-tests-write` and `/speckit-ac-tests-analyze`, which the owner starts after
   `/speckit-implement`.

## Gates before the next step

No gate blocks `/speckit-tasks`:

- The spec's decisions are recorded (ADR 0028, ADR 0029, Clarifications). D-8 is a recorded deferral to slice 11.
- `sources` and `features` are locked (2026-11-28).
- The features critic approved the translation, and the owner locked it as it is.
- **Informational, owner's call, not blocking:** D-7's note on the tension between SPEC §7.3's exact contributor
  counts and constitution III's "in any form". Someone comparing two reads over time could connect a name that leaves
  the bands to a habit whose count drops. The owner either accepts this as SPEC's consequence or amends SPEC §7.3
  (counts in ranges, for example). Either way, this slice's acceptance criteria and design stay as they are (FR-015).
  An amendment would change only `CommunityTexts.Contributors` and `CatalogHabitPerformance`.

## Spec discrepancies

None blocks planning. Five readings are recorded so the next steps apply them the same way:

1. **"This catalog habit does not exist." for the public performance read** (FR-012, "Decisions this slice cites").
   The spec cites slice 2 for a Draft, Unpublished or unknown habit giving "This catalog habit does not exist.".
   Slice 2's public read actually gives "This habit is not in the catalog." (`CatalogTexts.NotInCatalog`). "This
   catalog habit does not exist." is slice 2's administrator text. The locked AC (AC-049, AC-051) expect "This catalog
   habit does not exist." from the new performance read, so `GetCatalogHabitPerformanceAsync` gives that text
   (`CommunityTexts.CatalogHabitNotFound`, the same constant as `CatalogTexts.NotFound`). The catalog habit page keeps
   slice 2's behaviour: it refuses a habit that is not Published before the card is read, so no page shows either
   text from this slice.
2. **The Toggle inside a form with Save** (US1-AS14, HP-003). `design/components/Toggle.md` says not to use a toggle
   inside a form that needs "Save" and to use a checkbox there. `design/pages/PageProfile` shows the Toggle with
   "Save" and "Cancel". The plan reads both together: the Toggle's form variant is a native checkbox with
   `role="switch"`, styled as the Toggle. It posts with the static SSR form and keeps the spec's wording "the Toggle"
   (R-09). The design gets this variant in Work order step 1.
3. **"+ N more"** (HP-002). The design's two previews disagree: "+ 6" as muted text in `BandList`, and a link
   "+ 5 more" in `PageCommunity`. HP-002 decides it: the first 6 names and a "+ N more" button with `aria-expanded`
   that shows the rest. The design's BandList gets that one state in step 1.
4. **Smoke check coverage for the sign-in parameters** (HP-012). HP-012 asks for anonymous checks on the Community
   page, and for a `SmokeCheckCoverage` entry for every data parameter of the port. An anonymous page read can't verify
   `email`, `password` and `profile`. Check 10 therefore adds an eighth part: `demo8@example.com` signs in and its
   Profile Community tab shows "Your band now" with "90%+". This is in addition to HP-012's seven parts and changes
   none of them (R-08).
5. **"On all seven days"** (FR-031). The demo goals are read as fixed days with all seven days chosen
   (commitment-based), which is what the words say. A daily period would give the same counts, so FR-031's figures
   hold under either reading.

## Risks

- **The locked AC code of F001 to F009 must keep compiling and passing, and it may not be read.** The plan changes
  only what is compile-safe:
  - new namespaces, new types and two new port interfaces;
  - three new `HtUser` properties;
  - no member added to an existing port, so no existing implementer, and no test double that the unit, integration or
    bUnit tests share, has to change;
  - `DemoAccountWriter` is internal.

  `/speckit-ac-tests-analyze` runs all eight features with acceptance tests: F001, F002, F004, F005, F007, F008, F009
  and F010 (F003 demo hosting and F006 note editing have none).
- **Shared AC database.** Every feature's scenarios share one database (ADR 0003), so earlier features' participants
  never exist. Before this slice nobody can take part, and the F010 items use their own names and habits, checked by
  inclusion and relative order. F010's reset scenarios reset the database first. The earlier features' demo scenarios
  reset the database and run only their own demo tasks, so their results never name `demo8` to `demo15` (FR-030).
- **Identity's full-row update.** A user loaded before a participation change and saved by Identity afterwards (a
  password change, a sign-in block) could roll participation back. The three columns get `SetAfterSaveBehavior(Ignore)`,
  as `Name` and `TimeZone` have, and an integration test proves a password change keeps participation (R-01).
- **Concurrency on names.** Two saves of one name race. The unique filtered index decides, and the store maps the
  violation to `NameTaken`. An integration test runs both saves at once (HP-010). Demo community loading takes the key
  range lock before inserting, and treats the index violation as a taken name too.
- **Cost of the community read.** Each read evaluates every participant's catalog-habit goals over about 37 days. At
  demo scale that is 14 goals (`demo8` to `demo14`; `demo15` does not take part). The integration timing test also covers 100 participants with 3 goals each, about
  11,000 entries, under 2 seconds. A real deployment with thousands of participants would need a different strategy.
  That is out of scope (constitution VI: no infrastructure for hypothetical scale) and would need a superseding ADR.
- **Time zones.** A goal's current date can be a day before or after the UTC date. The record read starts 38 days
  before the UTC date, which covers the earliest Monday any window can need. Unit tests cover a Pacific/Auckland goal
  (AC-036) and a goal in a zone 10 hours behind UTC.
- **Migration on populated databases.** The hosted demo and developer databases get the three columns with
  `TakesPartInCommunity = 0` and null names, so nobody takes part until they opt in. An integration test migrates a
  slice 8 database with demo data. `Down` is valid only before anyone has opted in.
- **Demo names on a database that was not reset.** If a real account took "Demo Ada" first, that demo account is not
  created, and FR-031's figures don't hold. The spec accepts this, and it happens only on an installation that was not
  reset. The startup log names the result.
- **The hosted demo** gains 8 accounts with 16 goals and 330 records, one transaction per account, which adds
  well under a second to the start.

## Complexity Tracking

One exception, found by critic pass 1 (plan) and recorded in [ADR 0030](../../docs/adr/0030-community-reads.md).

| Exception | Why needed | Simpler alternative rejected because |
|---|---|---|
| Constitution III, first and second bullets: the community view use cases (`GetBandsAsync`, `GetBandSummaryAsync`, `GetCatalogHabitPerformanceListAsync`, `GetCatalogHabitPerformanceAsync`, `GetCommunityAsync`) read private facts (goals, records, exemptions) of several owners through `ICommunityStore.ReadParticipantsAsync`, without an acting user to scope them to. | SPEC §7 asks for views built from several people's results, readable by anonymous visitors (FR-011). No single owner's scope can give a band list or a habit's mean. The constitution's third bullet expects community views and asks for a projection, which is `CommunityFigures` and the view types. Mitigations: consent is applied in the read itself; only catalog-habit goals, records without notes and exemptions without reasons are loaded; the port is fenced to `CommunityService` and kept from every HT.Ui type; no view or result carries an identifier, value or text of the facts; integration tests check the views against FR-016 (HP-010). In place of the second bullet's denial tests, AC-052 and unit tests show that an anonymous visitor, a registered user and an administrator get equal views, and the HP-010 test shows that no view holds a private field. | **Per-owner reads.** A list of participating account ids, then the existing owner-scoped reads for each. These are lookups of private data by identifier alone, which III forbids outright, and they cost N+1 statements and load notes and goal names. **A stored projection** of bands and aggregates, updated on writes, so the views read only public values. Figures change with no write at all: a Pending result becomes Missed 48 hours after its end, and the window moves every day. So a stored projection needs a background job (deferred, ARCHITECTURE §9) and is a stored derivation against constitution II and ADR 0020. |
