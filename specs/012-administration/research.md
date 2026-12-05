# Research: Administration

Phase 0 of [plan.md](plan.md). The spec has no `[NEEDS CLARIFICATION]` marker: D-1 to D-11 are answered and dated
(spec Clarifications), and the three ADRs the spec asks for are written with this plan:
[ADR 0033](../../docs/adr/0033-account-administration.md) (D-2, D-10, D-11),
[ADR 0034](../../docs/adr/0034-deactivated-accounts.md) (D-4, D-6) and
[ADR 0035](../../docs/adr/0035-demo-administration-loading.md) (D-8). Each item below records a design choice inside
the slice, with its rationale and the alternatives considered.

## R-01 Where the deactivation is stored

**Decision.** Two nullable columns on the Identity user row (`AspNetUsers`, `HtUser`): `DeactivatedAt`
(`datetimeoffset`) and `DeactivationReason` (`nvarchar(500)`), under a check constraint that both are null or both are
set. Active means both null. In the Domain, `Account` gains the init property `Deactivation` of the new record
`AccountDeactivation(DateTimeOffset At, DeactivationReason Reason)`, null for an active account; `DeactivationReason`
is a value type that trims and checks 1 to 500 characters (UTF-16 code units, as `RejectReason` and the habit texts
count). `AccountStore.FindByIdAsync` and `FindByEmailAsync` fill it.

**Rationale.** ADR 0004: "slice 11 adds the deactivated state to the same account". A deactivation has no history in
version 1 (reactivating clears both values, FR-024), so it is two values of the account, not a table. The check
constraint makes a half-written state impossible. An init property keeps `Account`'s positional constructor, which
the locked AC code may use, unchanged.

**Alternatives considered.** *A `Deactivations` table with one row per deactivation*: keeps a history nobody reads
(no account log, spec "Design changes") and adds a join to every acting-user check. *Identity's lockout
(`LockoutEnd`)*: a lockout is time-bound and shared with Identity's own sign-in logic, which the app does not use
(ADR 0004); it has no reason, and reusing it would blur deactivation with the sign-in block that CONTEXT.md keeps
apart.

## R-02 Deactivate and reactivate statements

**Decision.** A new port `IAccountAdministrationStore` (Application, public, fenced to `AccountAdministrationService`
by an architecture rule; implemented internally in `HT.Persistence`) with:

- `ListRegisteredAsync(filter)`: the registered-user rows of R-09;
- `FindTargetAsync(AccountId)`: the target's role and state, or null when there is no such account;
- `TryDeactivateAsync(AccountId, DateTimeOffset at, DeactivationReason reason)` and `TryReactivateAsync(AccountId)`.

Each write is one conditional `UPDATE`: deactivate sets `DeactivatedAt`, `DeactivationReason`, a new `SecurityStamp`
and a new `ConcurrencyStamp` `WHERE Id = @id AND Role = RegisteredUser AND DeactivatedAt IS NULL`; reactivate clears
both values and sets a new `ConcurrencyStamp` `WHERE Id = @id AND Role = RegisteredUser AND DeactivatedAt IS NOT
NULL`. One affected row is success. Zero rows: the store reads the target again and returns `NotFound`,
`Administrator`, `AlreadyDeactivated` or `AlreadyActive`, so the service maps a lost race to FR-025's text.

**Rationale.** The spec's edge case "two administrators deactivate the same account at the same moment: the second
gets 'This account is already deactivated.'" is settled by the `WHERE`, not by a read before the write (as slice 10
R-04 settled its races). The new security stamp ends every session of the account (HP-006, ADR 0034). The new
`ConcurrencyStamp` matters because Identity's `UserManager` writes the whole row with that stamp as its concurrency
token (`ChangePasswordAsync`): a password change that loaded the row before the deactivation now fails instead of
writing `DeactivatedAt = null` back. The two new columns also get `SetAfterSaveBehavior(PropertySaveBehavior.Ignore)`,
as every column the stores own already has (`HtDbContext`: the sign-in block, the zone, the name, participation), so
Identity's full-row update never writes them at all. A racing password change therefore ends in Identity's
`ConcurrencyFailure`; `AccountStore.ChangePasswordAsync` returns false for it (as for `PasswordMismatch`) instead of
throwing, and `AccountService.ChangePasswordAsync`, on false, reads the acting account again through
`ActingAccountCheck` and returns `Deactivated` when it is deactivated, else `CurrentPasswordWrong` as today. An
integration test starts the two calls together and expects one of "Account deactivated." with the password change
refused as `Deactivated`, or the password changed first and the deactivation still applied; never an exception and
never an active account afterwards. `FR-026` follows: the statements name only these columns.

**Alternatives considered.** *Members on `IAccountStore`*: compile-safe (the AC code composes the real stores), but
`IAccountStore` is reachable by every service, and these members act across accounts; a separate port can be fenced
to one service, as `IHabitSuggestionStore`'s review members are. *Load, change and save the `HtUser` with
`UserManager.UpdateAsync`*: a full-row write that would race with the community store's conditional statements.

## R-03 The deactivated refusal in every use case (FR-031)

**Decision.**

- One internal Application helper, `ActingAccountCheck`, in `HT.Application.Accounts`:
  `CheckAsync(IAccountStore, ActingUser, CancellationToken)` gives `Anonymous`, `Gone` (no stored account),
  `Deactivated` or `Active(Account)`, from one `FindByIdAsync` of the acting user's own identifier.
- Every service with use cases that take an acting user calls it at FR-031's position: right after the existing "You
  are not signed in." check, or first where the use case has none (the catalog overloads with an acting user, slice 4
  FR-031, FR-032), before any other store call.
- Services that already read the acting account (for its zone, its name or its existence) take the state from the
  same read, so they make no second call; the others make one more primary-key read.
- `AccountTexts.Deactivated` = "This account is deactivated.". Every result type of these use cases gains the named
  outcome `Deactivated`, appended last to its outcome enum, with a static `Deactivated` result carrying the text.
  Services with an internal `Access`/`AccessRefusal` struct gain the refusal there, so their many use cases share one
  mapping.
- Four services have no account store port today: `CatalogService`, `CatalogAdministrationService`,
  `CustomHabitService` and `HabitSuggestionService`. Each gains a constructor that also takes `IAccountStore`; the
  earlier constructors stay, documented as skipping the check (compile safety for the locked AC code, which may
  construct them; slice 10 R-05). `AddHtApplication` registers each with the new constructor explicitly, as it
  already does for `CatalogService`'s clock constructor, so the host and every test that composes the application
  use the checking one.
- Enforcing mechanism (constitution V): `DeactivatedActingUserTests` in `HT.IntegrationTests` finds, by reflection,
  every public method whose first parameter is `ActingUser` on every type `AddHtApplication` registers, calls it with
  a deactivated registered user, and asserts the outcome `Deactivated` and the text. Administrators are never
  deactivated (D-3), and the check comes before the role check, so the deactivated registered user also covers the
  administrator-only use cases. Arguments come from one sample table keyed by parameter type; a new parameter type without a sample fails the
  test, so a new use case is never skipped. A second test checks that the writes among them changed nothing.

**Rationale.** D-6 as the owner answered it and the Critic revision confirmed: every use case that takes an acting
user. A per-call read of the stored state is the only way an open page cannot keep working (ADR 0034). One helper
keeps the rule in one place; the reflection test makes "every" checkable instead of a promise.

**Alternatives considered.** *Check in the host only (`ActingUserAccessor` returns the anonymous visitor for a
deactivated account)*: use cases would answer "You are not signed in." instead of FR-031's text, and the AC surface
(the use cases, ADR 0003) would not enforce it. *A decorator around every service*: the services are sealed concrete
classes without interfaces, resolved by type; wrapping them needs a proxy library or an interface per service.
*Members on each store port that refuse a deactivated owner*: spreads one account rule across eight ports and still
needs the text at the use case. *Replacing the old constructors*: the locked AC code may call them (slice 5, 7 and 10
research); it cannot be read to check.

## R-04 Sign-in with a deactivated account (FR-030)

**Decision.** `SignInOutcome` gains `Deactivated` (appended); `SignInResult.Deactivated` carries "This account is
deactivated. Contact the administrators." (`AccountTexts.SignInDeactivated`), no acting user and no password version.
`SignInAsync` keeps its order and loop: unknown email, blocked or wrong password stay `Failed` with the same text and
the same failure counting. When the password is correct, the block state is reset by the same compare-and-swap save
as for a success; then, if the account read for that save is deactivated, the result is `Deactivated` instead of
`SignedIn`. A deactivation between the password check and the save renews the security stamp, so the save (bound to
the password version, which is the stamp) loses and the loop re-reads the account. When the re-read account is
deactivated, the loop checks the password once more (`CheckPasswordAsync`, giving the new version; deactivation does
not change the password) and continues with that version: a correct password resets the count with a save bound to
the new version and returns `Deactivated`; a wrong one counts a failure and returns `Failed`. When the re-read account
is still active, the loop keeps slice 1's fail-closed rule (HP-007): a changed version is never re-checked. Unit tests
with `FakeAccountStore` cover both branches.

**Rationale.** D-4: the notice only after the correct password and outside a block, and the correct password resets
the count. With no acting user in the result, the host has nothing to sign in (`AccountSession` takes the acting user
of a `SignedIn` result only).

**Alternatives considered.** *Check deactivation before the password*: reveals that the email has an account to anyone
(rejected in D-4). *Leave the count unchanged*: rejected by the owner (D-4).

## R-05 Ending sessions (HP-006)

**Decision.** No new mechanism: R-02's new security stamp and ADR 0004's validators. The cookie's security-stamp
validator runs on every request (`ValidationInterval = 0`), so the next page load of any session of the account signs
it out and the page's authorization sends it to Sign in. `IdentityRevalidatingAuthenticationStateProvider` also
returns false for an account whose `DeactivatedAt` is set (defence in depth, at no extra read: it already loads the
user). Meanwhile every use case an open page calls is refused (R-03).

**Rationale.** ADR 0004 planned it ("Slice 11 uses the same check for the deactivated state").

**Alternatives considered.** *A shorter circuit revalidation interval*: more load for every user; R-03 already closes
the window for actions.

## R-06 Community suspension (FR-032 to FR-034)

**Decision.** `CommunityStore`'s one participants read (ADR 0030: `TakesPartInCommunity = 1` and the registered-user
role) gains `DeactivatedAt IS NULL`. The bands, the band summary and catalog habit performance all use that read, so
all three exclude a deactivated account on the next read. Reactivating clears `DeactivatedAt` and touches no
participation column, so the account counts again if it takes part and qualifies (FR-033). The public display name and
its filtered unique index are untouched, so the name stays reserved (FR-034).

**Rationale.** ADR 0030: "a later slice that changes who takes part changes this read, not the views".

**Alternatives considered.** *Turn participation off on deactivation*: loses the owner's choice and contradicts D-5.

## R-07 Feedback storage and its races

**Decision.** One table, `Feedback`: `Id` (`uniqueidentifier`, the `FeedbackId`), `SenderId` (foreign key to
`AspNetUsers`, `ON DELETE CASCADE`, as every other user-owned table: the app never deletes an account, but the test
helpers do, `Sql.DeleteUserAsync`, `HostClient`, `HabitAccounts`, `DemoLoadingTests`' delete-first pattern, and a
`NO ACTION` key would make them fail once feedback exists), `Topic` (`tinyint`, the Domain enum `FeedbackTopic`),
`Message` (`nvarchar(1000)`), `SentAt` (`datetimeoffset`), `IsResolved` (`bit`, default 0) and `InternalNote`
(`nvarchar(500)`, null when none). One index `(IsResolved, SentAt DESC, Id DESC)` serves the filtered lists and the Open
count. A new port `IFeedbackStore` (fenced to the two feedback services): `AddAsync`, `ListAsync(state filter)`,
`FindAsync(id)`, `CountOpenAsync`, `TryResolveAsync(id)`, `TryReopenAsync(id)` and `SaveNoteAsync(id, note)`.

Resolve and reopen are each one conditional `UPDATE` (`WHERE Id = @id AND IsResolved = 0`, or `= 1`); zero rows means
the store reads the item again and returns `NotFound`, `AlreadyResolved` or `AlreadyOpen`. Saving the note
(`TrySaveNoteAsync(id, note)` → bool) is an `UPDATE` by identifier; zero rows (an item that is gone) is `NotFound`.
FR-015 puts the unknown identifier before the note length, so `SaveNoteAsync` first reads the item (`FindAsync`), then
checks the length, then writes (locked AC-026 row 05: an unknown item with a 501-character note gives "This feedback
does not exist.").

**Rationale.** The spec's edge case "two administrators resolve the same item at the same moment: the first wins; the
second gets 'This feedback is already resolved.'" is settled by the `WHERE`. "Newest first (by time of sending, then
by identifier)" (FR-010) is the index order, both descending. Feedback is not private tracking data and has no owner
read (FR-004), so no owner-scoped member exists.

**Alternatives considered.** *A sequence for the tie order, as slice 10's `HabitSuggestionOrder`*: FR-010 names the
identifier as the tie-breaker, so the identifier is used. *A state enum column*: two states only; a `bit` is enough
and maps to `FeedbackState` in the store.

## R-08 Feedback use cases, search and dates

**Decision.**

- `FeedbackService.SendAsync(actingUser, FeedbackTopic? topic, string? message, ct)` for registered users, FR-002's
  order. A topic that is null or not a defined enum value gives "Choose a topic." (as `Category?` is checked).
  It reads nothing of the sender but the acting account's state (FR-003).
- `FeedbackReviewService` for administrators: `ListAsync(actingUser, FeedbackFilter filter, string? search)`,
  `GetAsync(actingUser, FeedbackId)`, `ResolveAsync`, `ReopenAsync`, `SaveNoteAsync(actingUser, id, string? note)`
  and `CountOpenAsync(actingUser)`. FR-015's order: not signed in, deactivated, not an administrator, unknown
  identifier, then the use case's own checks. The administrator check uses the stored role of the acting account
  (from the R-03 read), not only the claim.
- The search runs in Application over the rows of the filter: the trimmed text, ignoring case
  (`StringComparison.OrdinalIgnoreCase`), contained in the message, the topic's text or the sender email; a search of
  only spaces is ignored.
- Each item's date and time of sending is given in the acting administrator's zone (its stored zone, else the
  installation's default, as `SuggestionReviewService` does): `NamedTimeZone.DateAt` and `TimeAt`.
- The note is trimmed; empty removes it; more than 500 characters gives FR-013's text (`InternalNote` value type).

**Rationale.** Searching in Application keeps "ignoring case" independent of the database collation and needs no
escaping of `%` and `_` in a `LIKE`; the list is the administrator's working set at demo scale (constitution VI: no
infrastructure for hypothetical scale). Ordinal ignore-case reads no culture (constitution II).

**Alternatives considered.** *A `LIKE` search in SQL*: depends on the collation for case, and needs escaping; worth it
only for lists far larger than v1's. *The topic as a string*: the four topics are fixed (spec Assumptions); an enum
gives the page and the store one list.

## R-09 The account list read

**Decision.** `IAccountAdministrationStore.ListRegisteredAsync(AccountStateFilter)` returns, in one statement, for
each registered-user account in the state filter, ordered by the normalized email (the stored email is already the
lower-case normal form, slice 1 FR-003, so "email order, ignoring case" is that order): identifier, email, creation
time, stored time zone, deactivation time and reason, the participation flag and the public display name. The service
then:

- filters by the search (trimmed, ignoring case, `OrdinalIgnoreCase`) against the email and against the public display
  name only while participation is on (FR-021's last sentence);
- maps each row to `AccountListEntry` (data-model.md): the registration month in the account's own zone (its stored
  zone, else the installation's default, as slice 4's "member since"; none without a creation time); the deactivation
  date in the acting administrator's zone; the public display name only while participation is on; the community state
  only while active. The account's own zone is used only for the month and is not in the result (FR-022).

**Rationale.** FR-020 to FR-022 and D-2, D-7. One statement, whatever the length; the stored zone leaves the store only
to compute one month.

**Alternatives considered.** *The month computed in SQL*: needs the time-zone rules in the database; NodaTime lives in
`HT.Domain` only (ADR 0017).

## R-10 Services, ports and the use-case parameter rule

**Decision.** Three new services in two new namespaces:

- `HT.Application.Feedback`: `FeedbackService` (send), `FeedbackReviewService` (review), the port `IFeedbackStore`, the
  views, results and `FeedbackTexts`;
- `HT.Application.Administration`: `AccountAdministrationService` (list, deactivate, reactivate), the port
  `IAccountAdministrationStore`, the views, results and `AdministrationTexts`.

`UseCaseParameterTests.SignedInServices` gains the three services. `DeactivateAsync` and `ReactivateAsync` are named as
ADR 0033's exception (they take an `AccountId` after the acting user); every other method of the three takes no
account identifier. Architecture rules fence `IFeedbackStore` to the two feedback services and
`IAccountAdministrationStore` to `AccountAdministrationService`, and keep both from every `HT.Ui` type.

**Rationale.** ADR 0005: services by area; a new area gets a new service. Separate send and review services mirror slice
10's `HabitSuggestionService` and `SuggestionReviewService`, so the review port's cross-account members are reachable
from administrator use cases only.

**Alternatives considered.** *Account administration in `AccountService`*: would give the sign-in and password service
access to cross-account members, and change a constructor the locked AC code may call.

## R-11 What crosses to administrators (FR-022, FR-040, ADR 0033)

**Decision.** The result records carry only ADR 0033's values:

- `FeedbackItem`: identifier, sent date and time, topic and its text, sender email, message, state; `FeedbackDetails`
  adds the internal note. No sender identifier.
- `AccountListEntry`: identifier, email, registration month, state, deactivation date and reason, public display name,
  community state. No account name, time zone, goal, record, note, custom habit, figure, band or count.

`AdministrationViewMemberTests` (architecture tests, as `SuggestionViewMemberTests`) pins the member names and types of
these records, so a new member fails a test before review. Integration tests seed an account name, goals, records,
notes, a custom habit and community figures, and check that no result of the three services contains any of them.

**Rationale.** Constitution III's mitigation for the recorded deviation (Complexity Tracking): what crosses is fixed by
type and test, not by review alone.

## R-12 Demo administration loading (FR-050, ADR 0035)

**Decision.** As slice 10's demo suggestion loading: `DemoAdministrationService.LoadAsync(demoPassword, ct)` in
`HT.Application.Operator`, the data `DemoAdministration` (the four accounts, their feedback and `demo19`'s
deactivation, with day offsets), the port `IDemoAdministrationStore` (public for the AC export, fenced to the service),
results `DemoAdministrationLoadingResult` and `DemoAdministrationAccountResult`, and two `OperatorTexts` constants if
the texts are new. The port's one member follows the earlier demo ports' shape:
`CreateDemoAdministrationAccountAsync(Email email, string password, DemoAccountProfile profile, DemoDeactivation?
deactivation, IReadOnlyList<DemoFeedback> feedback, ct)`, with absolute times the service computes as the run time
minus whole days (FR-050). In `HT.Persistence`, an internal `DemoAdministrationStore` over a new
`DemoAccountWriter.CreateAdministrationAccountAsync`, which inserts the account, its feedback and its deactivation in
one transaction, or nothing when the email exists. The host runs it
as the ninth startup task, "Demo administration loading", after demo suggestion loading.

**Rationale.** ADR 0013 (one unit with the account), ADR 0026 (a new task rather than changing locked criteria), and
the same contract as the eight earlier tasks, so `StartupTasks`' logging and the deployment check extend unchanged.

## R-13 Pages and components

**Decision.**

- **Send feedback.** One `FeedbackDialog` component, opened from two places, only for a signed-in registered user
  (HP-001):
  - in the Footer, a new interactive island `FeedbackLauncher` (`@rendermode InteractiveServer`) holds the "Send
    feedback" button and its dialog; focus returns to that button;
  - in the mobile menu (`MobileNav` in the design), "Send feedback" is a menu item of `SiteNav` (already interactive).
    Choosing it closes the menu without moving focus and opens a `FeedbackDialog` that `SiteNav` renders outside its
    `@if (_open == Menu.Mobile)` block, so closing the menu never unmounts the dialog. The dialog stops Esc's
    propagation, so `SiteNav`'s own Esc handler does not run. On close, focus returns to the mobile menu button, the
    control that opened the menu, since the menu item no longer exists (constitution IV's "focus returns to the
    opener" applied to a closed menu, as `CloseAsync` already does).
  The dialog uses `HtDialog` (focus on Topic at open, Esc and × close), a select for the topic, `TextArea`, `Notice` for the thank-you text, and
  field errors under their fields with `aria-invalid` and `aria-describedby`.
- **Admin Tabs.** `AdminTabs` gains "Feedback" with the Open count (`CountOpenAsync`) and "Accounts" with no count
  (`design/pages/PageAdmin`), on `/admin`, `/admin/suggestions`, `/admin/feedback` and `/admin/accounts`.
- **Feedback tab** (`/admin/feedback`, new page `AdminFeedback`, interactive): `SegmentedControl` Open · Resolved · All,
  `SearchField`, `DataTable` with the row action, and the detail card of the selected row (HP-003).
- **Accounts tab** (`/admin/accounts`, new page `AdminAccounts`, interactive): `SegmentedControl` All · Active ·
  Deactivated, `SearchField`, `DataTable` (Joined in the design's short form "Nov 2026", from `RegisteredMonth` through a
  new shared `DateTexts.ShortMonthYear`; the result's `RegisteredMonthText` keeps the long form "November 2026" that
  slice 4's "member since" and locked AC-049 and AC-051 use), a Status `Tag` with the date and reason under "Deactivated", the row action
  and the closing line (HP-004); the new `DeactivateDialog` in its two variants (HP-005).
- **Sign in.** `SignInForm` shows the `Notice` "This account is deactivated. Contact the administrators." for the
  `Deactivated` outcome (HP-007).
- **Routes.** Both new pages take the administrator authorization of `/admin`: a registered user gets Not found, an
  anonymous visitor is sent to sign in (HP-009).
- All texts come from `FeedbackTexts`, `AdministrationTexts` and `AccountTexts`; `design/` changes first (spec "Design
  changes before build").

**Rationale.** The Footer and the layout are static SSR; an interactive island is the way to open a dialog on every
page without making every page interactive. Slice 10's Profile used a link to another page instead, which here would
lose the "from any page" of US1 and SC-006.

**Alternatives considered.** *A `/feedback` page*: a page change for a one-field form, not the design's dialog.
*Making the layout interactive*: changes every page's render mode for one link.

## R-14 Logs (HP-010)

**Decision.** No use case, store or startup task logs a feedback message, an internal note or a deactivation reason;
the startup log of demo administration loading names emails and result texts only. Store exceptions are rethrown
without parameter values (as `CommunityStore.RunAsync` does). Log-capture integration tests send feedback, save a
note, deactivate with a reason and run demo administration loading, and assert that none of the texts appears in any
log line.

## R-15 Tests

**Decision.** Per layer, as slices 9 and 10 (ADR 0006):

- **Unit** (`HT.UnitTests`): `DeactivationReason`, `FeedbackMessage` and `InternalNote` at 0, 1, 500 or 1000, and 501 or
  1001 characters after trimming, spaces only; `ActingAccountCheck` through the services only (it is internal, and
  HT.Application grants no `InternalsVisibleTo`, `AcSurfaceTests`): each service's anonymous, gone, deactivated and
  active cases; sign-in's two race branches (R-04); every refusal order of the three new services and
  of sign-in (FR-002, FR-015, FR-025, FR-030), with `FakeAccountStore` (gaining the deactivation), new
  `FakeFeedbackStore` and `FakeAccountAdministrationStore`; the registration month and deactivation date across zones
  (US3-AS15, AS16); the account without a registration date (FR-021 "none", not reachable through use cases); the search
  rules. Stryker over the new Domain and Application code (ADR 0022).
- **Architecture**: R-10's fences and parameter rule, R-11's member pins, the new namespaces in `ClockReadTests` and
  `PublicSurfaceTests`, the two new internal stores in the internal-store rule, `DemoAdministrationService` in the
  operator-services rule.
- **Integration** (`HT.IntegrationTests`, real SQL Server): the migration; R-02's and R-07's races with two calls
  started together on separate `DbContext`s; a password change racing a deactivation (R-02); R-03's reflection test;
  FR-026 (every listed private datum unchanged after deactivate and reactivate); R-06 on bands, summary and performance;
  R-11's field test; R-14's log capture; demo administration loading and its second run.
- **UI** (`HT.UiTests`, bUnit and host): `FeedbackLauncher` shown only to registered users, the dialog's focus and
  errors, the Admin Tabs, both admin pages and the dialog variants, the Sign-in notice, route authorization, a
  deactivated session signed out at its next request (HP-006, host test with two clients),
  `IsSecurityStampCurrentAsync` false for a deactivated account with a current stamp (HP-006's circuit path, a unit test
  in `HT.UiTests`), every page's `Deactivated` handling (R-17), the ninth startup task, and
  the tests the spec's "Earlier requirements and tests this slice changes" names. SC-006's action counts as bUnit
  tests (a host test cannot press a button on the circuit, ADR 0006).
- **Acceptance**: F012 through the AC workflow (ADR 0003); `/speckit-ac-tests-analyze` runs every feature.

## R-16 Locked AC code of F001 to F011

**Decision.** Only compile-safe changes to public members the locked AC code may use:

- new namespaces, types, ports and services;
- init properties (`Account.Deactivation`);
- enum members appended last (`Deactivated` on every outcome enum of R-03, on `SignInOutcome`): compile-safe because an
  exhaustive switch expression without a discard arm already fails today (slice 7 research R-01);
- new constructor overloads, the old ones kept (R-03);
- new members on `IAccountStore` only if needed (none planned: the state comes from `FindByIdAsync`); new port members
  break only implementers outside the solution, and the AC code composes the real stores (ADR 0003);
- new constants on `AccountTexts` and `OperatorTexts`.

At run time F001 to F011 never deactivate an account, so the refusal never fires there; the extra account read changes
no result. `/speckit-ac-tests-analyze` runs all features with acceptance tests to confirm it.

## R-17 How existing pages handle the `Deactivated` outcome (HP-006)

**Decision.** Every page and dialog that calls a use case with an acting user handles `Deactivated` the same way,
through one shared host helper, `DeactivatedSession.EndAsync(NavigationManager)`: a forced reload of the current
address (`NavigateTo(Uri, forceLoad: true)`). Deactivation renewed the security stamp (R-02), so that request is signed
out by the cookie validator and the page's authorization sends it to Sign in, which shows nothing about the reason. The
pages that today map "any other outcome" to Not found (for example `Goals.razor`) or switch on named outcomes (for
example `EditGoalSettings.razor`, `NewAttempt.razor`) check `Deactivated` first. A bUnit test per page or dialog family
renders it with a deactivated acting user (the bUnit page services' `FakeAccountStore`) and asserts the forced
navigation; a reflection-free guard test lists every `.razor` file that injects an Application service and fails when
one has no `Deactivated` handling test.

**Rationale.** D-6 says an open page "cannot keep working". A Notice on each page would show a refusal on a page the
person can no longer use; the forced reload ends the session the way every later page load would (HP-006), in one
place.

**Alternatives considered.** *The Not found page*: wrong message, and the session stays until the next load. *A
per-page Notice with "This account is deactivated."*: about 20 places to word and test, and the page stays open.

