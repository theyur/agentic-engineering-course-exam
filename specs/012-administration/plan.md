# Implementation Plan: Administration

**Branch**: `claude/brave-grothendieck-2e12fa` | **Date**: 2026-12-05 | **Spec**: [spec.md](spec.md)

**Input**:

- the feature specification `specs/012-administration/spec.md`;
- the acceptance criteria [acceptance.md](acceptance.md) and
  `tests/HT.AcceptanceTests/Features/F012/administration.feature`, both locked (2026-12-05);
- the ADRs written with this plan: [ADR 0033](../../docs/adr/0033-account-administration.md) (D-2, D-10, D-11),
  [ADR 0034](../../docs/adr/0034-deactivated-accounts.md) (D-4, D-6) and
  [ADR 0035](../../docs/adr/0035-demo-administration-loading.md) (D-8);
- the ADRs this slice builds on: ADR 0004 (account model, session revalidation), ADR 0005 (use cases), ADR 0008 (partly
  built pages), ADR 0013 and ADR 0026 (demo data), ADR 0030 (community reads), ADR 0031 and ADR 0032 (slice 10).

## Summary

A registered user sends feedback (a topic and a message) to the administrators from "Send feedback" in the Footer and
the mobile menu. Administrators review it on a new Feedback tab: newest first, filtered Open, Resolved or All,
searched, read with an internal note, resolved and reopened. On a new Accounts tab they list the registered users with
their email, public display name, month joined, community state and status, and deactivate an account with a reason or
reactivate it. A deactivated account cannot sign in (a notice after the correct password), every use case refuses it,
its sessions end, and it leaves every community view until reactivation; its data is kept. A ninth startup task, demo
administration loading, creates `demo19@example.com` (deactivated) to `demo22@example.com` with three Open and one
Resolved feedback item.

The work splits by layer:

- **`HT.Domain`**: `Account.Deactivation` with `AccountDeactivation` and `DeactivationReason`; the new namespace
  `HT.Domain.Feedback` with `FeedbackId`, `FeedbackTopic`, `FeedbackState`, `FeedbackMessage` and `InternalNote`
  (data-model.md).
- **`HT.Application`**:
  - `HT.Application.Feedback`: `FeedbackService` (send), `FeedbackReviewService` (list, read, resolve, reopen, note,
    Open count), the port `IFeedbackStore`, views, results and `FeedbackTexts` (R-07, R-08);
  - `HT.Application.Administration`: `AccountAdministrationService` (list, deactivate, reactivate), the port
    `IAccountAdministrationStore`, views, results and `AdministrationTexts` (R-02, R-09);
  - the deactivated refusal in every use case that takes an acting user, through one internal helper
    `ActingAccountCheck`, with a `Deactivated` outcome on every result and a new constructor on four services (R-03);
  - sign-in's deactivated result (R-04);
  - demo administration loading: `DemoAdministrationService`, `DemoAdministration` and `IDemoAdministrationStore`
    (R-12).
- **`HT.Persistence`**:
  - one migration, `Administration`: two columns and a check constraint on `AspNetUsers`, the `Feedback` table and its
    indexes (data-model.md);
  - `AccountStore` reads the deactivation; internal `AccountAdministrationStore` and `FeedbackStore` with conditional
    statements that settle the races (R-02, R-07);
  - `CommunityStore`'s participants read excludes deactivated accounts (R-06);
  - internal `DemoAdministrationStore` over `DemoAccountWriter.CreateAdministrationAccountAsync`.
- **`HT.Ui`**:
  - `FeedbackLauncher` and `FeedbackDialog` in the Footer and the mobile menu;
  - `AdminTabs` with "Feedback" and "Accounts"; the pages `/admin/feedback` and `/admin/accounts`; `DeactivateDialog`;
  - the Sign-in notice; the revalidation check; the ninth startup task; smoke check 12 in `tools/HT.SmokeCheck`.

  `design/` changes first (constitution IV, ADR 0008; R-13).

## Technical Context

**Language/Version**: C# on .NET 10 (`net10.0`), with nullable reference types and implicit usings on, and warnings
as errors. Unchanged.

**Primary Dependencies**: unchanged. ASP.NET Core 10 (Blazor static SSR with Interactive Server pages and islands), EF
Core 10 with SQL Server, Identity's EF stores, NodaTime 3.2.x inside `HT.Domain` only (ADR 0017). No new package.

**Storage**: SQL Server, the databases of slices 1 to 10, plus one migration, `Administration`
([data-model.md](data-model.md#tables)): `DeactivatedAt` and `DeactivationReason` on `AspNetUsers` under a check
constraint, and the `Feedback` table with two indexes. Nothing derived is stored: the Open count, the list orders and
the community suspension are read on demand.

**Testing**:

- xUnit v2, ArchUnitNET and reflection rules, bUnit and `WebApplicationFactory` host tests, and `FakeTimeProvider`
  (ADR 0006).
- Stryker for the new Domain and Application code (ADR 0022).
- The acceptance tests go through the AC workflow (ADR 0003).
- Details: [research.md R-15](research.md#r-15-tests).

**Target Platform**: a browser-based web app over HTTPS. Windows developer machines, CI on Ubuntu, and the hosted demo
on Azure App Service, refreshed daily (ADR 0015, ADR 0018). Unchanged.

**Project Type**: a web application (Blazor host) over the layered .NET solution.

**Performance Goals**:

- Each list (feedback, accounts) and the Open count cost one statement, whatever their length; the search runs in
  Application over that one result (R-08, R-09).
- The deactivated refusal costs at most one primary-key read of the acting account per use case call, none extra where
  the use case already reads that account (R-03, ADR 0034).
- Each write is one short statement or transaction. No new background work.

**Constraints**:

- No clock, time-zone or culture read in Domain or Application (constitution II). Time enters as `TimeProvider`, read
  once per call. Texts are trimmed with `string.Trim()` and counted in UTF-16 code units; searches compare with
  `StringComparison.OrdinalIgnoreCase`.
- The races of the spec's edge cases (two administrators resolving one item or deactivating one account) are settled
  by conditional statements, not by a read before the write (R-02, R-07).
- What crosses to administrators is ADR 0033's list only, pinned by type and test (R-11). Feedback reaches no
  registered user, its sender included (FR-004, FR-041).
- No feedback message, internal note or deactivation reason in any log, exception or error page (HP-010, R-14).
- **Locked AC code.** The constructors, method signatures, positional records and port members the locked AC code of
  F001 to F011 may use stay as they are, so it compiles and passes unchanged (spec "Earlier requirements …"). This slice
  adds new types, ports and services, one init property (`Account.Deactivation`), enum members appended last, four
  constructor overloads with the earlier constructors kept, and constants on `AccountTexts` and `OperatorTexts`, all
  compile-safe (R-16).
- `design/` comes first, and the pages use tokens only (constitution IV).

**Scale/Scope**:

- 10 new use cases in 3 services (send 1, review 6, account administration 3), 1 operator use case
  (`DemoAdministrationService`), and the deactivated refusal added to the 58 existing use cases with an acting user in
  15 services, plus sign-in's new result.
- 3 new ports (`IFeedbackStore`, `IAccountAdministrationStore`, `IDemoAdministrationStore`), 1 table, 2 columns, 2
  check constraints, 2 indexes and 1 migration.
- 2 new pages (`/admin/feedback`, `/admin/accounts`). Changed: Admin and Admin suggestions (Tabs), Sign in, Footer,
  SiteNav (mobile menu).
- 3 new components: `FeedbackLauncher`, `FeedbackDialog`, `DeactivateDialog`; `AdminTabs` changed; 1 shared host
  helper, `DeactivatedSession`, used by every page that calls a use case with an acting user (R-17).
- 1 new startup task and 1 new smoke check; 4 demo accounts, 4 feedback items, 1 deactivation.

## Constitution Check

*GATE: checked before Phase 0 and again after Phase 1. Pass, with two justified exceptions in Complexity Tracking: the
deviation from III that ADR 0033 records, and the kept constructors that skip FR-031's check (R-03). No `[NEEDS CLARIFICATION]` marker is open: D-1 to D-11 are answered and
recorded (Clarifications; ADR 0033, ADR 0034, ADR 0035), and the spec touches no SPEC §11 question or ARCHITECTURE §9
choice (session revalidation was settled by ADR 0004). No spec discrepancy blocks planning (see "Spec
discrepancies").*

| Principle | Status | How this plan meets it |
|---|---|---|
| I. Ubiquitous Domain Language | met | **Glossary.** CONTEXT.md gains *Feedback*, *Deactivation*, *Internal note* and *Demo administration loading*, and updates *Account*, *Community participant*, *Demo account*, *Demo refresh*, *Public display name* and *Sign-in block*, in this change (spec "Earlier requirements …").<br>**Names.** Types carry the terms: `FeedbackService`, `FeedbackTopic`, `InternalNote` (never "comment"; a user's *note* stays `NoteText`), `AccountDeactivation`, `DeactivationReason`, `DemoAdministrationService`. "Deactivated" is never "blocked", "locked" or "banned": the *sign-in block* keeps its own types (`SignInBlock`).<br>**Words of the spec.** States are "Open" / "Resolved", "Active" / "Deactivated", "Taking part" / "Not taking part"; the result texts are the spec's, in `FeedbackTexts`, `AdministrationTexts` and `AccountTexts`. |
| II. Deterministic, Reproducible Evaluation | met | **Time.** The sent time and the deactivation time are the supplied `TimeProvider` instant, read once per call; demo times are `T − k days`. Dates shown use `NamedTimeZone` with the administrator's or the account's stored zone (R-08, R-09). No clock, zone or culture read: `ClockReadTests` covers the new namespaces.<br>**Derived values.** The Open count, the community suspension and the registration month are derived on read; nothing derived is stored. No evaluation rule changes; FR-032's exclusion is one filter in the participants read (R-06).<br>**Boundaries.** Unit tests at 500 and 501 characters for the reason and the note, 1000 and 1001 for the message, blank and spaces-only texts; months and dates on both sides of midnight in Kyiv and Auckland (US3-AS15, AS16). |
| III. Privacy Enforced Below the UI | met, with one justified exception (Complexity Tracking, ADR 0033) | **Exception.** The feedback review use cases and the account list read across accounts for the acting administrator by design (the sender email, ADR 0033's account values), and `DeactivateAsync` and `ReactivateAsync` take a target `AccountId`. So III's first bullet (owner scope) and its second (an administrator-negative test) do not apply to what they give. Their negatives are a registered user, an anonymous visitor and a deactivated acting user, plus tests that no other datum is returned (R-11).<br>**What crosses.** Only ADR 0033's values, in result records with no member for anything else, pinned by `AdministrationViewMemberTests`; the ports are fenced to their services and kept from every `HT.Ui` type (R-10).<br>**Sending.** `SendAsync` takes the acting user first, refuses the anonymous visitor, a deactivated account and an administrator, and reads nothing of the sender's tracking data (FR-003). No use case returns a sender's feedback (FR-004).<br>**Deactivation.** Takes effect on the next read of every community view (third bullet: R-06); every use case refuses a deactivated acting user before any read of private data (R-03), enforced by a reflection test over every registered service.<br>**Earlier use cases** keep their owner scope and negative tests; FR-042 is shown by the full suite and the locked AC.<br>**Logs.** Log capture proves HP-010 (R-14).<br>**Demo data.** Demo administration loading writes only for the accounts it creates, through a port fenced to its service (ADR 0013, ADR 0035). |
| IV. Design-System Fidelity and Accessible UI | met | **Design first.** `design/` changes first (Work order step 1), as the spec's "Design changes before build" lists.<br>**Components.** `FeedbackLauncher`, `FeedbackDialog` and `DeactivateDialog` are each one Razor component; `HtDialog`, `TextArea`, `Tag`, `Tabs`, `SegmentedControl`, `SearchField`, `DataTable`, `EmptyState` and `Notice` are reused (R-13).<br>**Texts.** All texts from the Application text classes, sentence case, buttons starting with a verb. Status is a Tag with its word, never colour alone.<br>**Accessibility.** Dialogs manage focus (first field on open, Esc and × close, focus returns to the opener); row actions have accessible names with the topic and date or the email; refusals use `aria-invalid` and `aria-describedby`; tables have `scope="col"` headers. bUnit tests check each. |
| V. Verified, Not Asserted | met | **Verification.** Build and the full suite run before any report of done; steps 3 and 4 of the Work order are verified and committed together.<br>**Architecture rules** (R-10, R-15): the three new ports fenced; the new internal stores in the internal-store rule; `DemoAdministrationService` in the operator-services rule; the new namespaces in `ClockReadTests` and `PublicSurfaceTests`; the three services in `UseCaseParameterTests` with ADR 0033's named exception; the result members pinned.<br>**Enforcing mechanism.** "Every use case refuses a deactivated acting user" is a reflection-driven integration test over every registered service, with a sample table that fails for a new parameter type (R-03); the races are conditional statements, each with a concurrency integration test.<br>**Unverified.** The hosted smoke check 12, the daily refresh and the 30-minute circuit revalidation are labelled unverified, each with a quickstart step.<br>**Gate.** The pre-commit gate stays on. |
| VI. Demonstrable Vertical Slices | met | **Slice.** Domain rules, use cases, storage, pages, tests and demo data ship together.<br>**Demo.** `demo19` (deactivated, with its notice on sign-in) and `demo20` to `demo22` with three Open and one Resolved item (FR-050, SC-007). Emails use `example.com`; texts start with "Demo" where they name a reason.<br>**Infrastructure.** Nothing beyond one startup task. |
| Decision Discipline | met | **Recorded decisions.** D-1, D-3, D-5, D-7 and D-9 are in Clarifications (dated 2026-12-05); D-2, D-10 and D-11 are ADR 0033; D-4 and D-6 are ADR 0034 (the amendment of ADR 0004 and ADR 0005 the spec asks for); D-8 is ADR 0035.<br>**This plan**, against the constitution's three tests: the per-call refusal through one helper and constructor overloads (R-03) is the implementation of ADR 0034 and is recorded there; the table and statements (R-02, R-07), the services (R-10) and the pages (R-13) apply the ADRs inside this slice and are recorded in research.md. No further ADR. |

## Project Structure

### Documentation (this feature)

```text
specs/012-administration/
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

docs/adr/0033-account-administration.md, 0034-deactivated-accounts.md, 0035-demo-administration-loading.md   # new
CONTEXT.md                                                                                                  # terms
```

### Source Code (repository root)

```text
src/
├── HT.Domain/
│   ├── Accounts/                       # Account + init Deactivation; AccountDeactivation, DeactivationReason,
│   │                                   #   DeactivationReasonProblem (new)
│   └── Feedback/                       # FeedbackId, FeedbackTopic, FeedbackState, FeedbackMessage, InternalNote,
│                                       #   FeedbackTextProblem (all new)
├── HT.Application/
│   ├── Accounts/                       # ActingAccountCheck (internal, new); AccountTexts + Deactivated,
│   │                                   #   SignInDeactivated; SignInOutcome + Deactivated; AccountService (sign-in)
│   ├── Feedback/                       # FeedbackService, FeedbackReviewService, IFeedbackStore, records, views,
│   │                                   #   results, FeedbackTexts (all new)
│   ├── Administration/                 # AccountAdministrationService, IAccountAdministrationStore, records, views,
│   │                                   #   results, AdministrationTexts (all new)
│   ├── Operator/                       # DemoAdministrationService, DemoAdministration, DemoAdministrationAccount,
│   │                                   #   DemoFeedback, DemoDeactivation, IDemoAdministrationStore, outcomes,
│   │                                   #   results (new); OperatorTexts + constants if new
│   ├── */                              # every service with an acting user: the Deactivated refusal and outcome;
│   │                                   #   CatalogService, CatalogAdministrationService, CustomHabitService,
│   │                                   #   HabitSuggestionService + a constructor with IAccountStore
│   └── ApplicationServiceCollectionExtensions.cs   # + 4 services; 4 services with their new constructors
├── HT.Persistence/
│   ├── Identity/HtUser.cs, AccountStore.cs        # + DeactivatedAt, DeactivationReason; reads fill Deactivation
│   ├── Administration/AccountAdministrationStore.cs   # internal, new
│   ├── Feedback/FeedbackRow.cs, FeedbackStore.cs  # internal, new
│   ├── Community/CommunityStore.cs                # participants read excludes deactivated accounts
│   ├── Habits/DemoAccountWriter.cs                # + CreateAdministrationAccountAsync
│   ├── Habits/DemoAdministrationStore.cs          # internal, new
│   ├── HtDbContext.cs                             # Feedback, columns, constraints, indexes
│   ├── Migrations/                                # + <timestamp>_Administration
│   └── PersistenceServiceCollectionExtensions.cs  # + the three stores
└── HT.Ui/
    ├── Account/IdentityRevalidatingAuthenticationStateProvider.cs   # deactivated is not current
    ├── Operator/StartupTasks.cs        # + Demo administration loading step
    └── Components/
        ├── Feedback/                   # FeedbackLauncher, FeedbackDialog (new)
        ├── Administration/             # DeactivateDialog (new)
        ├── Suggestions/AdminTabs.razor # + Feedback, Accounts
        ├── Account/SignInForm.razor    # deactivated Notice
        ├── Layout/Footer.razor, SiteNav.razor   # FeedbackLauncher for registered users
        └── Pages/                      # AdminFeedback, AdminAccounts (new); Admin, AdminSuggestions (Tabs)

tools/HT.SmokeCheck/                    # check 12; PageReader.ReadFeedbackRows, ReadAccountRows; coverage entries

tests/
├── HT.UnitTests/                       # Domain/Accounts, Domain/Feedback, Application/Feedback,
│                                       #   Application/Administration, Application/Accounts, Application/Operator;
│                                       #   Fakes/ (FakeFeedbackStore, FakeAccountAdministrationStore,
│                                       #   FakeDemoAdministrationStore; FakeAccountStore with Deactivation)
├── HT.ArchitectureTests/               # R-10, R-11 rules
├── HT.IntegrationTests/                # Feedback/, Administration/ (migration, races, FR-026, R-03 reflection test,
│                                       #   community suspension, fields, logs), Operator/
├── HT.UiTests/                         # components, pages, host, startup and smoke check tests
└── HT.AcceptanceTests/                 # outside the solution; written by the AC workflow

design/                                 # changed first (Work order step 1)
specs/003-demo-hosting/contracts/smoke-check.md   # coverage rows, check 12
docs/operations/hosted-demo.md, docs/roadmap.md, README.md   # demo19 to demo22, status
```

**Structure Decision**: the four production projects stay, and no project is added.

- The deactivation and the feedback values are Domain types; the account keeps one type (ADR 0004).
- The use cases live in two new Application namespaces, `Feedback` and `Administration`, each behind its own port,
  fenced to its services (R-10). The deactivated refusal is one internal helper in `HT.Application.Accounts` (R-03).
- Demo administration loading sits with the other operator capabilities; its port is public for the AC reference
  export, fenced by architecture rules (ADR 0010, ADR 0013), and implemented internally in `HT.Persistence`.

## Work order

`/speckit-tasks` should follow this order, because later steps need earlier ones:

1. **Design first** (constitution IV, ADR 0008). Make the changes in the spec's "Design changes before build" list:
   `components/DeactivateDialog` (Reactivate variant with date and reason; the Reason placeholder; the sub line's
   public name only when shown), `pages/PageAdminAccounts` (registered users only, a deactivated row's public name and
   its date and reason), `pages/PageAdmin` (Tabs on `/admin/feedback` and `/admin/accounts`; "Accounts" without a
   count), the three admin pages' footers without "Send feedback", and `components/Footer` and `MobileNav` ("Send
   feedback" only for registered users). Then `design/pages.md` (a "Slice 11" section) and `design/README.md`; copy
   any changed `design/css` file to `src/HT.Ui/wwwroot/css`.

   **Roadmap status, after each step** (docs/roadmap.md "Updating this file"):
   - `planned`: set with this plan;
   - `tasks ready` after `/speckit-tasks`;
   - `implementing` with the first code commit;
   - `AC tests green` after `/speckit-ac-tests-analyze`;
   - `shipped` in the commit right after the PR opens.
2. **Domain**: `AccountDeactivation`, `DeactivationReason`, `Account.Deactivation`; `HT.Domain.Feedback`'s types; the
   boundary unit tests. `HT.Domain.Feedback` joins `ClockReadTests` and `PublicSurfaceTests`.
3. **Application** and 4. **Persistence**, verified and committed **together**. After step 3 alone, `AddHtApplication`
   registers services whose ports have no implementation, which fails `ValidateOnBuild` in every integration and host
   test, as in slices 2 and 4 to 10.
   - Step 3:
     - `ActingAccountCheck`, the `AccountTexts` constants, and the `Deactivated` refusal and outcome in every service
       with an acting user (contracts/application-api.md "Changed"), with the four new constructors and their
       registrations; sign-in's `Deactivated` result;
     - `FeedbackService`, `FeedbackReviewService`, `IFeedbackStore`, records, views, results, `FeedbackTexts`;
     - `AccountAdministrationService`, `IAccountAdministrationStore`, records, views, results, `AdministrationTexts`;
     - `DemoAdministration`, `DemoAdministrationService`, `IDemoAdministrationStore`, results, `OperatorTexts`;
     - the fakes and the unit tests, including the refusal orders and FR-012's and FR-025's "nothing changes" for a
       refused reopen and reactivate (acceptance.md AC-025 rows 05 and 09 cannot show it; see Risks);
     - the architecture rules, in the same commit as the services (R-10, R-11).

     The bUnit page services (`tests/HT.UiTests/Components/Pages/PageServices.cs`) register the new services and fakes
     in the same commit.
   - Step 4:
     - `HtUser`'s two columns, `FeedbackRow`, `HtDbContext` (table, constraints, indexes, the cascading foreign key, `Ignore` on the two new columns) and
       the `Administration` migration;
     - `AccountStore` (reads), `AccountAdministrationStore`, `FeedbackStore` (internal); `CommunityStore`'s filter;
     - `DemoAccountWriter.CreateAdministrationAccountAsync` and `DemoAdministrationStore` (internal), with their
       registrations; the internal-store architecture rules;
     - the integration tests of R-15, including the two races, the password-change race, the R-03 reflection test,
       FR-026, the community suspension and the R-11 field test.
5. **Host**: the revalidation check (HP-006) with its unit and host tests; `DeactivatedSession.EndAsync` (R-17); the
   "Demo administration loading" startup step (HP-008), `StartupLogTests` and `StartupTasksDemoTests` updated to expect
   `demo19@example.com` to `demo22@example.com` after `demo18@example.com`, with the fault test. The deployment's
   success check is the smoke check (step 7); `tools/hosting/` does not change.
6. **Pages**:
   - `FeedbackLauncher` and `FeedbackDialog` in `Footer` and `SiteNav`'s mobile menu (HP-001);
   - `AdminTabs` with four tabs on all four admin routes (HP-002); `/admin/feedback` (HP-003); `/admin/accounts` and
     `DeactivateDialog` (HP-004, HP-005); route authorization (HP-009);
   - the Sign-in notice (HP-007);
   - every existing page and dialog that calls a use case with an acting user handles `Deactivated` through
     `DeactivatedSession.EndAsync` (R-17), with its bUnit test and the guard test;
   - SC-006's action counts as bUnit tests: a host test cannot press a button on the Blazor circuit (ADR 0006).

   The tests the spec's "Earlier requirements and tests this slice changes" names are updated in the step that
   changes their component: `FooterTests` (US5_AS6), `SiteNavTests`, `AdminTabsTests` (HP_004), `ShellTests` and
   `AdminSuggestionsHostTests`.
7. **Smoke check** (HP-008), after the pages: check 12, `PageReader.ReadFeedbackRows` and `ReadAccountRows`, the
   coverage entries; in the same change `RunnerBehaviourTests.GoodSite()`, `SmokeCheckHostTests`' exact lines and check
   list, `CoverageTests` (port list, total), and the coverage table and check 12 in
   `specs/003-demo-hosting/contracts/smoke-check.md`.
8. **Docs**: the README status line; `docs/operations/hosted-demo.md` (`demo19` to `demo22`, the startup lines, check
   12, the shared-demo note of the spec's edge cases); `CONTEXT.md` only if implementation sharpens a term. SPEC §3's
   registered-user list gains "send feedback to the administrators" in the owner's PR (D-1); the plan does not edit
   SPEC.md.
9. **AC tests**: `/speckit-ac-tests-write` and `/speckit-ac-tests-analyze`, which the owner starts after
   `/speckit-implement`.

## Gates before the next step

No gate blocks `/speckit-tasks`:

- The spec's decisions are recorded (Clarifications, ADR 0033, ADR 0034, ADR 0035), and the owner confirmed the critic
  revision's choices (2026-12-05).
- `sources` and `features` are locked (2026-12-05).
- The constitution III deviation is the owner's recorded choice (ADR 0033). Making it a rule of the constitution itself
  stays the owner's call through `/speckit-constitution`; nothing here waits on it.
- The SPEC §3 edit (D-1) is the owner's, in the PR; it changes no behaviour this plan depends on.

## Spec discrepancies

None blocks planning. Six readings are recorded so the next steps apply them the same way:

1. **FR-015 step 4 for the list and the Open count.** FR-015 lists "an unknown identifier" for every feedback review
   use case, but `ListAsync` and `CountOpenAsync` take none. They check steps 1 to 3 only, as slice 10's
   `ListQueueAsync` did (slice 10 plan, discrepancy 2). Likewise FR-025 step 4 does not apply to the account list.
2. **"Then by identifier"** (FR-010). The identifier is a `uniqueidentifier`; the tie order is SQL Server's descending
   order of it: deterministic, not meaningful. The locked AC checks only items sent at different times.
3. **FR-031's position in the catalog overloads.** `BrowseAsync(ActingUser, …)` and `GetDetailsAsync(ActingUser, …)`
   serve every audience and have "You are not signed in." only for "Only habits I track". For a signed-in account the
   deactivated check comes first in both; the anonymous visitor's results are unchanged (FR-031 "first otherwise").
4. **The administrator check in the new services** uses the role of the stored acting account read by
   `ActingAccountCheck` (R-08), not only the session's role claim, since the account is read anyway. Same result for
   every reachable case (roles never change in the app).
5. **The Open count on the Admin Tabs** (HP-002) is read by every admin page, as slice 10's pages read the catalog and
   waiting counts.
6. **Administrator creation with a deactivated user's email** (spec edge case). Unchanged code: `OperatorService`
   already returns "email belongs to a registered user" for a registered user's email whatever its state; an
   integration test pins it with a deactivated account (acceptance.md AC-070 checks it too).

## Risks

- **The locked AC code of F001 to F011 must keep compiling and passing, and it may not be read.** The plan changes only
  what is compile-safe (R-16). The four kept constructors skip the deactivated check: if locked AC code builds a service
  with one, its scenarios still pass (they use active accounts). F012's AC writer sees both constructors; if it builds a
  service directly with an old one, the deactivated scenarios fail and `/speckit-ac-tests-analyze`'s judge points at the
  test. `/speckit-ac-tests-analyze` runs all ten features with acceptance tests.
- **Every use case changes.** 58 use cases gain a check and a result outcome. The reflection test (R-03) and the
  existing suites (unit, integration, bUnit) catch an omitted or misplaced check; FR-042 is shown by the full suite and
  the locked AC of F001 to F011.
- **AC gaps named at lock time.** acceptance.md AC-025 rows 05 and 09 cannot show that a refused reopen or reactivate
  changes nothing (the refusal comes first); unit tests with the fakes cover it (Work order step 3). Three coverage rows
  of acceptance.md do not match the feature's FR tags (bookkeeping only). AC-059 checks that a taken name is not saved,
  not slice 9's refusal text.
- **Shared AC database.** The feedback and account lists cover the whole database (ADR 0003); F012's items check by
  inclusion and relative order with their own suffixes, and only the reset-database items count. The earlier features'
  demo scenarios reset the database and run only their own demo tasks, so their results never name `demo19` to
  `demo22`.
- **Concurrency.** The two races of the spec's edge cases are settled by conditional statements; the password-change
  race by the `Ignore` save behaviour on the new columns, the new `ConcurrencyStamp` and a `false` (not an exception)
  for Identity's `ConcurrencyFailure` (R-02); a deactivation racing sign-in by one re-check of the password (R-04). Each
  race has a test with two calls started together (integration) or interleaved by a fake (unit).
- **Test helpers that delete accounts.** `Sql.DeleteUserAsync`, `HostClient`, `HabitAccounts` and the demo tests'
  delete-first pattern delete `AspNetUsers` rows; the `Feedback` foreign key cascades, as the other user-owned tables do
  (R-07), so they keep working once feedback exists.
- **An open interactive page** keeps rendering until its circuit is revalidated (up to 30 minutes), but every use case
  it calls is refused (R-03). Only already rendered content stays visible, which is the account's own data.
- **Migration on populated databases.** The new columns are null (Active) for every existing account. `Down` drops the
  `Feedback` table and the columns, losing feedback and deactivations; valid only before anyone uses them.
- **The hosted demo** gains 4 accounts and 4 feedback items, well under a second at start. A reviewer can deactivate
  demo accounts or resolve demo feedback until the next refresh (spec edge case, slice 3's accepted risk).

## Complexity Tracking

Two exceptions: the deviation from constitution III recorded in
[ADR 0033](../../docs/adr/0033-account-administration.md) as the owner's choice (D-2, D-10, D-11, confirmed by the owner
on 2026-12-05), and the kept constructors that skip FR-031's check (ADR 0034, research R-03).

| Exception | Why needed | Simpler alternative rejected because |
|---|---|---|
| Constitution III, first and second bullets: `FeedbackReviewService` (all six use cases) reads every sender's feedback with the sender's email, and looks an item up by its identifier for the acting administrator; `AccountAdministrationService.ListAsync` reads every registered user's email, registration month, state, deactivation, public display name and community state; `DeactivateAsync` and `ReactivateAsync` take a target `AccountId`. They have no administrator-negative test for what they give by design. | SPEC §8: administrators review feedback from many accounts and deactivate accounts for misuse; D-1 and D-10 give them the sender email, D-2 the public display name and community state, D-11 the target identifier. Mitigations: only ADR 0033's values cross, in result types with no member for anything else, pinned by a reflection test; the ports are fenced to their services and kept from every HT.Ui type; only an active administrator passes the first three checks; negatives for a registered user, an anonymous visitor and a deactivated acting user on every one; integration tests that a seeded account name, goal, record, note, custom habit and figure appear in no result (FR-022, FR-040); the target use cases return only a result text. | **Anonymous feedback** (no sender): misuse cannot be traced and the design tells the sender the email is seen; rejected by the owner (D-1, D-10). **Accounts list without public names**: an offensive display name could not be traced to its account; rejected by the owner (D-2). **Deactivate by email**: still another account's identifier, plus a lookup by typed input (ADR 0033). |
| FR-031 ("every use case that takes an acting user MUST refuse" a deactivated one), for services built with a kept constructor: the earlier public constructors of `CatalogService` (two), `CatalogAdministrationService`, `CustomHabitService` and `HabitSuggestionService` take no `IAccountStore`, so a service built with one skips the check. The reflection test (R-03) covers only what `AddHtApplication` composes. | Compile safety for the locked AC code of F001 to F011, which may construct these services and may not be read (slices 5, 7 and 10 research). Mitigations: `AddHtApplication` registers the new constructors explicitly, so the host, the integration and UI tests and any AC code that composes the application never get an old one; each kept constructor's documentation says it skips the check; an architecture test asserts that `HT.Ui` and `tools/HT.SmokeCheck` never call them; F012's AC writer sees both constructors, and a test that uses an old one fails its deactivated scenarios visibly (Risks). | **Replace the constructors**: may break the locked AC code at compile time, which cannot be checked without reading it. **Make the old constructors throw or obsolete**: an exception breaks the same callers at run time, and `[Obsolete]` is a warning, an error under `TreatWarningsAsErrors` in the AC project. **A default account store inside the old constructors**: there is none that is not a real store, and creating one would hide persistence inside Application. |
