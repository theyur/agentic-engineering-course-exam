# Research: Community

Phase 0 of [plan.md](plan.md). Each item records a decision, why it was chosen and the alternatives considered. The
product rules come from [spec.md](spec.md), [ADR 0028](../../docs/adr/0028-community-figures.md) (D-1, D-2, D-3, D-6,
D-7) and [ADR 0029](../../docs/adr/0029-demo-community-loading.md) (D-4). D-5 and the author defaults on name
comparison are in the spec's Clarifications and Assumptions. Nothing here decides a product question again. No
`[NEEDS CLARIFICATION]` remains.

The code facts below were read from the tree at `60694ec` (slice 8 shipped, slice 9 spec committed):

- **Accounts.** `Account` (Domain) carries `StoredTimeZone`, `Name` and `CreatedAt`. The Identity row `HtUser` holds
  them, and `HtDbContext` marks `TimeZone`, `Name`, `CreatedAt` and `GoalsRevision` with
  `SetAfterSaveBehavior(Ignore)`. So they are written at insert and then only by the stores' conditional statements,
  never by Identity's full-row update (HtDbContext.cs:66-74). `IAccountStore` has no list of accounts. Nothing about
  community participation exists in `src/`.
- **Evaluation.** `Evaluator.Evaluate(target, starts, ends, records, now, exemption)` is public and pure.
  `GoalExemptions.ExemptionOf(entry, kind)` gives Excused or Paused. `Consistency.Of(states)` counts Met over
  Met + Failed + Missed and skips every other state. `GoalTimeline.CurrentDate(goal, instant)` and
  `GoalTimeline.TryEntries(goal, first, last, out entries)` cover every attempt in a range of at most 366 days and
  leave out the dates that belong to no attempt (ADR 0027). A per-week entry has `FirstDate` Monday and `LastDate`
  Sunday.
  - `GoalEvaluation` (internal to Application) evaluates one attempt. It costs one exemption read and one record and
    note read per call, all scoped to one owner.
- **Stores.** Every read of `IGoalStore` and `IRecordStore` is scoped to one owner. The one read without an owner is
  `IGoalStore.CountUsingCatalogHabitAsync`, which gives a count (ADR 0012). No read returns goals, records or
  exemptions across accounts.
- **Catalog.** `ICatalogHabitStore.ListPublishedAsync` and `FindPublishedAsync` exist. Catalog habit names compare by
  `HabitName.Key` (`ToUpperInvariant`, ordinal) and are unique through `IX_CatalogHabits_NameKey` on a `NameKey`
  column with the binary collation `Latin1_General_100_BIN2`. Callers sort names with
  `OrderBy(HabitName.KeyOf, StringComparer.Ordinal)` (four places).
- **Texts.** The public catalog read refuses a Draft, Unpublished, custom or unknown habit with "This habit is not in
  the catalog." (`CatalogTexts.NotInCatalog`). "This catalog habit does not exist." (`CatalogTexts.NotFound`) is the
  administrator's text today (see plan.md "Spec discrepancies" 1).
- **Demo.** `DemoAccountWriter` writes one account with its goals and records in one transaction for every demo task
  since slice 5. It finds a catalog habit by name key under `UPDLOCK, HOLDLOCK` and leaves a goal out when its habit
  is not in an accepted state. Demo goal-change loading is the sixth step of `StartupTasks`, and smoke check 9 its
  check.
- **UI.** `SiteNav` is the one interactive shell component. `Profile` is a static page whose forms (`NameForm`,
  `TimeZoneForm`) are static SSR `EditForm`s posting with a `FormName`. `HtIcon` has no `users` icon. There is no
  Toggle, BandList or BandSummary component. The classes `.ht-bands`, `.ht-band*`, `.ht-bandlist__row` and
  `.ht-toggle` exist in `design/css/ht-components.css` and its copy in `src/HT.Ui/wwwroot/css`.

## R-01 Participation: a Domain value for the name, three columns on the account

**Decision.**

- **Domain** (`HT.Domain.Community`, a new namespace):
  - `PublicDisplayName`, a `readonly record struct` like `HabitName`. `TryCreate(text, out name, out problem)` trims
    the text and gives, in FR-002's order, `PublicDisplayNameProblem.Missing` (empty after trimming), `TooLong` (more
    than 30 UTF-16 code units, counted as `AccountName` counts them) or `ContainsAt`. `Key` is
    `Value.ToUpperInvariant()`, and equality, hash and `Order` use the key ordinally. `ToUpperInvariant` maps each
    UTF-16 code unit to one code unit, so the key never exceeds 30 either.
  - `CommunityParticipation(bool TakesPart, PublicDisplayName? Name)`, a sealed record: the stored consent and the
    kept name.
- **Storage**, on the Identity row (`HtUser`) and its table `AspNetUsers`, migration `Community`:
  - `TakesPartInCommunity bit NOT NULL DEFAULT 0`;
  - `PublicDisplayName nvarchar(30) NULL`;
  - `PublicDisplayNameKey nvarchar(30) NULL`, with the binary collation, and the unique filtered index
    `IX_AspNetUsers_PublicDisplayNameKey` `WHERE [PublicDisplayNameKey] IS NOT NULL`.

  All three get `SetAfterSaveBehavior(Ignore)`, as `Name` and `TimeZone` have, so a stale user that Identity saves
  (a password change, a sign-in block) never rolls participation back.
- **Writes.** One port member, `ICommunityStore.TrySaveParticipationAsync(owner, takesPart, name)`, one
  `ExecuteUpdate` on the owner's row:
  - on: sets all three columns. A unique-index violation on the key gives `ParticipationWriteOutcome.NameTaken`;
  - off: sets only `TakesPartInCommunity = 0`, so the stored name and key stay (FR-003, D-5);
  - no row: `NoAccount`.

  Saving one's own current name again updates the row with the same key, which the index allows (US1-AS8). A rename
  replaces the key, so the old name is free at once (Assumptions).

**Why.**

- The database decides uniqueness, so two accounts saving the same name at the same moment leave exactly one with it
  (HP-010, Edge Cases). A check-then-write in the use case alone could pass for both.
- The name key's rule is catalog habit names' rule, as the spec's Assumptions ask: `ToUpperInvariant`, compared
  ordinally, stored with the binary collation so SQL Server compares it as the Domain does (slice 2 research).
- Participation is one row's fact, read and written with the account. It needs no table of its own. Slice 11's
  deactivation will read it on the same row.

**Alternatives considered.**

- *A `CommunityParticipations` table keyed by account.* One more join in every community read, and a row to create
  on the first opt-in. Rejected: no fact needs it.
- *Uniqueness only in the use case (a read of the key, then the write).* Fails HP-010 under concurrency. Rejected.
  The use case still gets the clean refusal text, because the store reports `NameTaken` for the violation.
- *Store the name without a key and compare with a case-insensitive collation.* A collation is not the Domain's
  `ToUpperInvariant` rule for every character, so the database and the Domain could disagree. Rejected.
- *Clear the name when participation is turned off.* Contradicts D-5. Rejected.

## R-02 Counted results: one Domain function per goal (FR-006, FR-013, ADR 0028)

**Decision.** `CountedResults.Of(Goal goal, IReadOnlyList<GoalRecord> records, GoalExemptions exemptions,
DateTimeOffset now)` in `HT.Domain.Community` gives the goal's counted results as
`CountedResult(HabitId Habit, bool IsMet)`:

1. A goal not on a catalog habit (`goal.Habit.Kind != HabitKind.Catalog`) gives none (FR-013, D-2).
2. `current = GoalTimeline.CurrentDate(goal, now)`. Null (nothing has begun) gives none.
3. The window is `Rolling30DayWindow.Of(current)`: `First = current − 30`, `Last = current − 1` (FR-006, D-3).
4. `GoalTimeline.TryEntries(goal, current − 36, current − 1, out entries)` gives every attempt's entries that overlap
   the dates that can matter: a week whose Sunday is in the window starts at most 6 days before it. Entries that
   belong to no attempt are not in the list (ADR 0027), so the ending date and the dates between attempts never count
   (US2-AS9, AC-026, AC-037).
5. An entry counts only when its `LastDate` is in the window. For a commitment or a day that is its own date; for a
   week it is its Sunday (D-3).
6. Each entry is evaluated as the History evaluates it: the target of `GoalTimeline.VersionOf(goal, entry.FirstDate)`
   (ADR 0025: the version of its date), its records dated `FirstDate` to `LastDate`, the exemption
   `exemptions.ExemptionOf(entry, kind)`, then `Evaluator.Evaluate(..., now, exemption)`.
7. Only Met, Failed and Missed are kept, with `IsMet` for Met. Pending, Upcoming, Due, Excused and Paused never count.

The record read covers every date the function can ask for, whatever the goal's time zone:
`Rolling30DayWindow.RecordsFrom(utcDate) = utcDate − 38`, where `utcDate` is the UTC date of `now`. A goal's current date
is at most one day before the UTC date (UTC−12), so `current − 36 ≥ utcDate − 37`. The extra day is a margin.

**Why.**

- One pure function of stored facts and the supplied instant (constitution II). It uses the same `Evaluator`, version
  rule and exemption rule as the goal's History and report, so a result counts in the bands exactly when it is final
  and not exempt in the goal's own report. AC-071 (a settings change judged by the version of its date) and AC-036 (a
  Pacific/Auckland goal on its own timeline) follow without extra rules.
- It lives in Domain, where the community rules belong (constitution III: consent, qualification and the minimum in
  Domain or Application), and it can be tested without a database.

**Alternatives considered.**

- *Reuse `GoalEvaluation` per attempt.* It is internal to Application, reads its own records and exemptions per owner
  and attempt (two statements per attempt), and builds `HistoryEntry` views with notes that the community never
  needs. Rejected: N+1 reads and private data the computation does not use.
- *`TryEntries(goal, current − 30, current − 1)`.* Leaves out a week whose Monday is before the window and whose
  Sunday is in it. Rejected.
- *Count by the date the result became final.* That is ADR 0028's rejected option 3. Rejected.

## R-03 Bands and catalog habit performance: Domain figures, compared exactly (FR-007 to FR-010, FR-014, FR-015)

**Decision.** In `HT.Domain.Community`:

- `ConsistencyBand`, an enum in band order: `NinetyPlus`, `SeventyPlus`, `FiftyPlus`, `BelowFifty`.
- `ConsistencyBands.Of(int met, int counted)`: `met · 10 ≥ 9 · counted` → `NinetyPlus`; else
  `met · 10 ≥ 7 · counted` → `SeventyPlus`; else `met · 2 ≥ counted` → `FiftyPlus`; else `BelowFifty`. Integer
  arithmetic, no rounding: 17 of 19 gives 170 < 171, so it is `SeventyPlus` (US2-AS4).
- `ConsistencyBands.OfMean(IReadOnlyList<CommunityConsistency> consistencies)`, where `CommunityConsistency(int Met, int Counted)` is one
  contributor's community consistency on the habit, compares the mean of the fractions exactly. With `L` the least common multiple of the counted values (as `BigInteger`), the sum is
  `S = Σ met_i · (L / counted_i)` over `k · L`. The band is the first limit `p/q` with `S · q ≥ p · k · L`. A mean of
  exactly 90% (100, 100, 100, 100, 50) is `NinetyPlus`, and 89% is `SeventyPlus` (US3-AS7, AC-046).
- `CommunityRules`: `WindowDays = 30`, `MinimumCountedResults = 10`, `MinimumContributors = 5`.
- `CommunityFigures.Of(IReadOnlyList<CommunityParticipant> participants)`, where
  `CommunityParticipant(PublicDisplayName Name, IReadOnlyList<CountedResult> Results)` is a participant who takes part.
  A participant with at least 10 counted results is qualified, and their band comes from all their results together
  (FR-007, FR-008). It gives:
  - `Bands`: for each band in order, the qualified participants' names, sorted by `PublicDisplayName.Order` (the key,
    ordinally; keys are unique, so there is no tie, FR-009). Each band's count is its number of names (FR-010);
  - `InABand`: the number of qualified participants;
  - `PerformanceOf(HabitId)`: a `CatalogHabitPerformance`. The contributors are the qualified participants with at
    least one counted result on the habit. With at least 5 of them it is `Sufficient(band, contributors)`, the band of `OfMean` over
    each contributor's `CommunityConsistency` on that habit (FR-014, FR-015). Below 5 it is `Insufficient`, which has no
    field for a band or a count.
- `CommunityFigures.BandOf(CommunityParticipant participant)`: the same rule for one participant, for FR-001's "your
  band now".

**Why.**

- Exact fractions are what the spec requires ("compared exactly, as fractions, without rounding"). A `double` mean of
  `0.9` can fall just below `0.9`. A `decimal` cannot hold 1/3 exactly.
- `BigInteger` keeps the common denominator exact for any number of contributors. At demo scale it costs nothing.
- Below-minimum values are never computed into the result. `PerformanceOf` returns no band and no count below 5, so no
  caller can leak them (constitution III, FR-017).

**Alternatives considered.**

- *Percentages rounded down, as `Consistency.Percentage` gives them.* 89.47% would become 89, and a mean of 89.99%
  would become 89 even where the exact value is 90 in another order of operations. It also mixes the personal figure
  with the community figure (constitution I). Rejected.
- *Pool the results of all contributors.* That is ADR 0028's rejected option 2. Rejected.

## R-04 Reading the community: one store read limited to consenting participants

**Decision.** A new port `ICommunityStore` (`HT.Application.Community`), implemented by an internal
`CommunityStore` in `HT.Persistence`:

- `ReadParticipationAsync(AccountId owner)`: the owner's `CommunityParticipation`, or null for no row.
- `TrySaveParticipationAsync(AccountId owner, bool takesPart, PublicDisplayName? name)` (R-01).
- `ReadParticipantAsync(AccountId owner, DateOnly recordsFrom)`: the owner's own facts, as one
  `CommunityParticipantFacts`, or null when the owner does not take part. Used only for the owner's own band.
- `ReadParticipantsAsync(DateOnly recordsFrom)`: the facts of every account that takes part, as a list of
  `CommunityParticipantFacts(PublicDisplayName Name, IReadOnlyList<CommunityGoalFacts> Goals)`, where
  `CommunityGoalFacts(Goal Goal, IReadOnlyList<GoalRecord> Records, GoalExemptions Exemptions)`.

`ReadParticipantsAsync` is three statements, whatever the number of participants:

1. the accounts with `TakesPartInCommunity = 1` and `Role = RegisteredUser`, their public display names, and their
   goals with `CatalogHabitId IS NOT NULL`, with all attempts, endings and settings versions (the goal store's
   existing projection, without the goal's own name, the ending note or any habit name);
2. the records of those goals dated on or after `recordsFrom`, without notes;
3. the excusals and pauses of those goals, without their reasons.

What it carries is the least the Domain evaluation needs, and it stays inside `CommunityService`:

- **Carried.** Each participant's public display name; each catalog-habit goal as a Domain `Goal`, with its attempts,
  endings (outcome and date) and settings versions, so its targets too; the records' dates and values; the excusals'
  commitments and the pauses' intervals. The Domain `Goal` constructors require the goal's `GoalId` and its owner's
  `AccountId`, so both are carried inside the `Goal`. `CommunityParticipantFacts` itself has no account identifier.
- **Not carried.** No email, account name, role, goal own name, note, ending note, excusal or pause reason, habit name,
  or goal on a custom habit. The `Goal` is built with no own name, each `GoalEnding` with no note, and each `Excusal`
  and `Pause` with no reason.
- **Leaving the Application.** Only the projection: `CommunityFigures` and the view types built from it (names, bands,
  counts, catalog habit names). No identifier, target, date or value of the facts reaches a view or result, which the
  HP-010 integration test checks over the real store (R-10).

**Why.**

- Constitution III: consent is applied in the read itself. A non-participant's facts are never loaded. Custom-habit
  goals never leave the database for a community read (FR-013, SPEC §11.6's warning).
- Three statements for the whole community keeps the Community page within SC-007's 2 seconds at demo scale. A loop
  over owner-scoped reads would cost two statements per goal per attempt, and would also need a list of accounts that
  no port has.
- Nothing derived is stored (ADR 0018, ADR 0020). Consent withdrawal and corrections show on the next read
  (FR-004, constitution III).

This is the first read in the solution that returns private facts (records, exemptions) of several owners, and the
view use cases that call it take no acting user. That is an exception to constitution III's first bullet ("scope its
queries to that owner"), recorded in plan.md's Complexity Tracking. It spans features (slice 11's deactivation
suspends participation through it), and it rejects real alternatives. So it becomes **ADR 0030, "Community reads: one
read of consenting participants' catalog-habit facts"**, written in Work order step 1, before any code (Constitution
Check, Decision Discipline). The ADR records the exception, the carried and not-carried lists above, and the port's
fence.

**Alternatives considered.**

- *Store each participant's band and each habit's aggregate, updated on every write.* Against ADR 0020 and
  constitution II's "any stored derivation is invalidated by the correction". Every record, exemption, goal change,
  time-zone change and opt-out would have to update it. Rejected.
- *A list-of-participants member on `IAccountStore`, then the existing owner-scoped reads per participant.* N+1
  statements, and it would still load notes and goal names the computation does not need. Rejected.
- *A SQL view or stored procedure that computes bands.* The evaluation rules (grace period, versions, time zones,
  exemptions, attempts) would be written twice, once in SQL. Rejected.

## R-05 Application: `CommunityService` (FR-001 to FR-017)

**Decision.** One service, `CommunityService` (`HT.Application.Community`), constructed with `ICommunityStore`,
`ICatalogHabitStore`, `IAccountStore` and `TimeProvider`. The clock is read once per call. `IAccountStore` is used for
one call only: `FindByIdAsync` for the acting user's own account, as `ProfileService.FindActingAccountAsync` does.

- **Participation**, for the acting user only. The access checks come first, in this order, before any name check or
  community store call: no account id → "You are not signed in."; administrator (the acting user's role) →
  "Community comparison is for registered users."; `IAccountStore.FindByIdAsync` finds no account → "You are not signed
  in.". FR-002's "no one signed in" covers both the first and the third. Only then:
  - `GetParticipationAsync(ActingUser)`: `TakesPart`, the kept name, and while taking part either the band now or
    "Not in a band yet: you need at least 10 finalized results in the last 30 days." (FR-001). The band comes from
    `ReadParticipantAsync` and `CommunityFigures.BandOf`, so reading one's own participation never loads anyone else.
  - `SaveParticipationAsync(ActingUser, bool takesPart, string? publicDisplayName)`: off skips the name checks and
    ignores the name; on runs `PublicDisplayName.TryCreate` (checks 3 to 5), then the store write, whose `NameTaken`
    is check 6. The success texts are the outcome's `Message`: "You take part in community comparison." or "You no
    longer take part. Your private history stays.".
  - A store answer of "no such account" after the access checks (`ReadParticipationAsync` null, or `NoAccount` from the
    write) means the account was removed in between. It gives "You are not signed in." and changes nothing, as
    `ProfileService.ChangeNameAsync` does when `TrySetNameAsync` fails.

  There is no member that takes another account's identifier, for any role (FR-005, D-8).
- **Community views**, the same for every audience, so they take no acting user (FR-011), as
  `CatalogService.GetDetailsAsync(HabitId)` takes none:
  - `GetBandsAsync()`: the four bands with their names in order, and the number of participants in a band;
  - `GetBandSummaryAsync()`: the four counts (FR-010);
  - `GetCatalogHabitPerformanceListAsync()`: one entry per Published catalog habit, in name order by
    `HabitName.Order` (FR-012, D-7). A habit with 0 to 4 contributors gives the same entry: "Insufficient community
    data" and "fewer than 5", with no band and no count;
  - `GetCatalogHabitPerformanceAsync(HabitId)`: one habit's entry, or `NotFound` with "This catalog habit does not
    exist." for a Draft, Unpublished, custom or unknown identifier (FR-012);
  - `GetCommunityAsync()`: bands, summary and performance list from **one** store read, for the Community page.

  Each returns an ADR 0005 result type, as `CatalogService.GetHomePreviewAsync` returns `HomePreviewResult` although
  it cannot fail: `CommunityBandsResult`, `BandSummaryResult`, `CatalogHabitPerformanceListResult` and
  `CommunityResult`, each with `Outcome` always `CommunityViewOutcome.Found` and `Message` always null, and
  `CatalogHabitPerformanceResult` with `NotFound` or `Found` and its `Message`. The views are records with value
  equality over their lists too (data-model.md "Views"), so two reads of the same facts at the same time are equal
  (AC-052).

  Each view read calls `ReadParticipantsAsync(Rolling30DayWindow.RecordsFrom(utcDate))` once, maps every participant's
  goals through `CountedResults.Of`, and builds `CommunityFigures`. The catalog list comes from
  `ICatalogHabitStore.ListPublishedAsync`.

**Why.**

- Taking no acting user makes FR-011 a property of the signature: no audience can get different content. AC-052 reads
  the same use case for three audiences.
- The participation members follow ADR 0005 and the access order of `ProfileService` and the goal services.
- The views carry only names, bands, counts and catalog habit names (constitution III's projection, FR-016).

**Alternatives considered.**

- *Views that take an acting user and ignore it.* An unused parameter invites an audience-dependent branch later.
  Rejected.
- *Participation members on `ProfileService`.* The band needs the community store, the figures and the catalog, which
  `ProfileService` has no use for. A separate service also keeps the architecture fence on `ICommunityStore` to one
  type. Rejected.
- *Only separate reads, no `GetCommunityAsync`.* The page would read the community twice for one render. Rejected.

## R-06 Texts (HP-006)

**Decision.** `CommunityTexts` (`HT.Application.Community`, public static), one shared, unit-tested text source in
the style of `ReportText`:

- refusals: `NotForAdministrators` "Community comparison is for registered users.", `NameMissing`, `NameTooLong`,
  `NameContainsAt`, `NameTaken`; the not-signed-in text stays `AccountTexts.NotSignedIn`; `CatalogHabitNotFound`
  "This catalog habit does not exist." (the same constant as `CatalogTexts.NotFound`);
- success texts `TakingPart` and `NoLongerTakingPart`;
- `BandLabel(ConsistencyBand)` ("90%+", "70%+", "50%+", "Below 50%"), throwing for an undefined value;
- `Participants(int)` ("1 participant", "{n} participants"), `Contributors(int)` ("{n} contributors"),
  `InsufficientCommunityData`, `FewerThanFive` "fewer than 5", `NotInABandYet`, `NoOneInThisBandYet`, `MoreNames(int)`
  "+ {n} more";
- page texts: the Community page head, the four Notices (`YouTakePartAs(name, band)`, `YouTakePartNotInABand(name)`,
  `YouDoNotTakePart`, `RegisterAndOptIn`), the four "How bands work" rules, the performance sentence, the Home
  section sentence, the habit card's sentence and `HabitBandLine(band, n)` "{band} band · {n} contributors", the
  Profile tab's Toggle label and help, the name field's label and help, and the "What others can see" lines.

Numbers use the invariant culture, as `ReportText.Number` does.

**Why.** Constitution IV and HP-006: pages build no text, and every text has one tested source. Results carry the
texts the AC check, so the AC never depends on a page.

**Alternatives considered.** *Texts as constants on the Razor components* (as `NameForm.Help`). The band labels and
counts are shared by four pages and the use case results. Rejected for everything except purely visual labels.

## R-07 Demo community loading (FR-030, FR-031, HP-009, ADR 0029)

**Decision.**

- **Application** (`HT.Application.Operator`):
  - `DemoCommunity`, pure, like `DemoGoalChanges`: `IReadOnlyList<DemoParticipantAccount> For(DateOnly runDate)`, the
    eight accounts of FR-031 in order. Each has its email, its participation (`PublicDisplayName?`; null for
    `demo15@example.com`, which does not take part) and its goals as `DemoHistoryGoal`s: a Build yes/no goal on all
    seven days (fixed days, commitment-based), on the named seed catalog habit with `CatalogHabitState.Published` as
    its only accepted state, start date R − 30 (R − 10 for "Demo Gia"), and "Yes" records on the first n dates.
  - `DemoCommunityService.LoadAsync(string? demoPassword)`, with demo goal-change loading's contract: no or blank
    password → `NoPassword`; `PasswordRule` not met → `PasswordRuleNotMet`; both create nothing. Otherwise, for each
    account in order: `IAccountStore.FindByEmailAsync` finds one → "already exists" (ADR 0013, nothing read or
    changed); else the store creates it, giving "created" with "demo goals added" and "demo records added", or
    "public display name already taken". The run date is the date of the clock in the installation's default zone,
    as in every demo task.
  - `IDemoCommunityStore.CreateDemoCommunityAccountAsync(Email, string password, DemoAccountProfile,
    PublicDisplayName? publicDisplayName, IReadOnlyList<DemoHistoryGoal> goals)`, giving
    `CreateDemoCommunityAccountOutcome { Created, EmailTaken, DisplayNameTaken }`.
  - Results: `DemoCommunityLoadingResult` (outcome, message, accounts) and `DemoCommunityAccountResult` (email,
    `DemoCommunityAccountOutcome { Created, AlreadyExists, DisplayNameTaken }`, message, goals, records), with the
    new text `OperatorTexts.DemoDisplayNameTaken` "public display name already taken".
- **Persistence**: an internal `DemoCommunityStore` over a new `DemoAccountWriter` entry,
  `CreateParticipantAsync`, which:
  1. in its transaction, with a name, checks the name key under `UPDLOCK, HOLDLOCK` and gives `DisplayNameTaken` when
     any account holds it;
  2. inserts the user with `TakesPartInCommunity`, `PublicDisplayName` and the key set. A unique-index violation on
     the key also gives `DisplayNameTaken`, and an email violation `EmailTaken`. Today the shared helper
     `DemoAccountWriter.CreateUserAsync` maps every unique-index violation to "email taken" (null). It changes to tell
     the two apart by the violated index's name (`IX_AspNetUsers_PublicDisplayNameKey`). The existing demo entries
     never set a name, so their behaviour stays the same. Any other database fault of that insert now becomes an
     exception that names the SQL error number only, with no inner exception, as the writer's goal faults already do
     (tasks T073, 2026-12-02: the insert carries the name, so its fault must name no value, HP-011);
  3. writes the goals through the existing generic path (Published habits only, attempt 1, version 1 in the profile's
     zone), then commits.

  A name refusal rolls back the user, so nothing of that account is stored (FR-031, ADR 0013).

**Why.**

- ADR 0029 gives this task demo goal-change loading's contract, and the writer already gives one transaction per
  account, the habit lookup by name and the Published-only rule.
- `DemoHistoryGoal` already expresses "a goal on a named catalog habit with records" (slice 5), so no new goal type is
  needed. The fixed-days-on-all-seven-days schedule gives one commitment per date, the same counts as one time per
  day, and is what FR-031's "on all seven days" says.
- The email is checked before the name, so an existing `demo9@example.com` gives "already exists" (AC-072) and a
  taken "Demo Ada" gives "public display name already taken" (AC-067).

**Alternatives considered.**

- *Extend `IDemoHistoryStore` with participation.* Its contract and its coverage entries belong to `demo4` and `demo5`,
  and its fence is the operator namespace. A port per task is the pattern since slice 6. Rejected.
- *Set participation through `ICommunityStore` after creating the account.* Two transactions, and a name refusal
  would leave an account behind, against FR-031. Rejected.

## R-08 Host and smoke check (HP-009, HP-012)

**Decision.**

- `StartupTasks` gains the step "Demo community loading" after "Demo goal-change loading": `RunStepAsync`, a new
  scope, `DemoCommunityService.LoadAsync(configuration[DemoPasswordKey])`. A refusal logs "Demo community loading:
  {Result}". Otherwise each account logs "Demo account {Email}: {Result}" and, when created, "Demo goals {Email}: ..."
  and "Demo records {Email}: ..." (the existing `LogHistoryAccountLines`). A fault is caught by `RunStepAsync` and
  logged without secrets.
- The smoke check gains **check 10, `demo community demo8@example.com`**, after check 9:
  - as an anonymous visitor, `GET /community`, read with a new `PageReader.ReadBands` (band label → names) and
    `ReadPerformance` (catalog habit → band cell, contributors cell);
  - seven parts from HP-012: "Demo Ada" in "90%+", "Demo Cleo" in "70%+", "Demo Eva" in "50%+", "Demo Finn" in
    "Below 50%"; "Yoga" with "90%+" and "5 contributors", "Reading" with "50%+" and "6 contributors", "Walking" with
    "Insufficient community data";
  - an eighth part: `demo8@example.com` signs in with the demo password, and its Profile Community tab shows "Your
    band now" with "90%+". This is the only way the smoke check can verify the port's `email`, `password` and
    `profile` parameters, which the coverage rule requires (plan.md "Spec discrepancies" 4);
  - no text is typed in the tool, as in checks 8 and 9. The expected names and bands come from
    `DemoCommunity.ExpectedBands`, the habits and their figures from `DemoCommunity.ExpectedPerformance`, demo8's band
    from `DemoCommunity.SignInBand`, and every text from `CommunityTexts` (`BandLabel`, `Contributors`,
    `InsufficientCommunityData`, `YourBandNow`). A unit test computes FR-031's figures from `DemoCommunity.For(R)`
    through `CountedResults` and `CommunityFigures` and checks that they equal these members, on every weekday;
  - the failure reasons are an ordered list (contracts/host.md "Smoke check") that names parts by position, never a
    display name, habit name or figure, because the smoke-check contract prints no habit or account name;
  - the check is named `demo community demo8@example.com`, in the `demo <task> <email>` form of checks 6 to 9. Like
    them, it does not measure the `TIMING` line's `later`, which stays check 5's. Part 8 reads the band after "Your
    band now" with a new `PageReader.ReadBandNow` (contracts/host.md "Smoke check");
- `SmokeCheckCoverage` gains one entry per data parameter of `IDemoCommunityStore.CreateDemoCommunityAccountAsync`
  (`email`, `password`, `profile`, `publicDisplayName`, `goals`), and `CoverageTests.Ports` gains the port.
- The deployment's success check is the smoke check (ADR 0015), so a deployment succeeds only when demo community
  loading created its accounts (HP-009).

**Why.** The same mechanisms as slices 5 to 8. The anonymous read proves the Community page shows the figures without
signing in (SC-006).

**Alternatives considered.** *Grep the operator log in the deployment workflow.* The workflow does not read the log
today, and a log line proves less than the page. Rejected.

## R-09 Pages and design (HP-001 to HP-008)

**Decision.**

- **Design first** (constitution IV, ADR 0008): every item of the spec's "Design changes before build", plus:
  - `design/components/Toggle`: a form variant, a native `input type="checkbox" role="switch" class="ht-toggle"`,
    styled by `:checked` in `ht-components.css`. It posts with the form, needs no script, and meets Toggle.md's own
    rule ("use a checkbox" inside a form with Save). PageProfile's Community tab uses it (plan.md "Spec
    discrepancies" 2);
  - `design/components/BandList`: one slice-9 state, the first 6 names and a "+ N more" button with `aria-expanded`,
    replacing the two previews that disagree ("+ 6" as text, "+ 5 more" as a link);
  - `design/pages/PageHabitDetail`: the community card in the right column also when the habit has no suggestions
    and no goals of the user;
  - MobileNav's Community link with the `users` icon, which `design/icons/users.svg` already has. Only `HtIcon` in
    `src/` lacks it.

  Changed `design/css` files are copied to `src/HT.Ui/wwwroot/css`.
- **Components** (`src/HT.Ui/Components/Community/`):
  - `BandList`, an Interactive Server island given the bands as parameters (`IReadOnlyList<BandView>`). This is a new
    pattern: `GoalsList` and `TodayPanel` take no parameters and read their own data through `UseCaseScope`. Blazor
    serializes the parameters of an interactive component rendered by a static parent into the page, so `BandView`
    must stay JSON-serializable (strings, ints, an enum, lists), which a host test checks. It shows each band's first 6
    names and a "+ N more" `HtButton` with `aria-expanded` and `aria-controls` that shows the rest, or "No one in this
    band yet.".
  - `BandSummary`, static: `.ht-bands` with the four `.ht-band`s and the sentence.
  - `CommunityNotice`, static: the Notice of US4-AS5 for the audience.
  - `HabitPerformanceCard`, static: "Community · last 30 days" / "Catalog habit performance".
  - `ParticipationForm`, a static SSR `EditForm` like `NameForm` (`FormName="community"`): the Toggle, the "Public
    display name" `TextField` with `aria-invalid` and `aria-describedby`, "Save" (primary) and "Cancel" (a link to
    `/profile?tab=community`, which restores the saved values). It shows the outcome text as a Notice above the form,
    and a name refusal under the field.
  - `Toggle`, the shared component of the form variant.
- **Pages:**
  - `SiteNav`: "Community" (`/community`) after "Catalog" for every audience, before "Admin", in the wide nav and the
    MobileNav, with `CommunityCurrent => IsIn("community")`. `HtIcon` gains `users`.
  - `Community` (`/community`, new, static, any audience): `GetCommunityAsync`, plus `GetParticipationAsync` for a
    registered user. Head, Notice, the "Consistency Bands" card with "{n} participants · names in alphabetical
    order", the BandList, "How bands work", and the "Catalog habit performance" `DataTable` with `scope="col"` headers,
    or "No catalog habits yet.".
  - `Profile`: the link tab "Community" after "Account" for registered users, and an `else if` branch for
    `?tab=community` with `ParticipationForm` and the "What others can see" card. An administrator still gets no
    Tabs, and `?tab=community` is ignored for them.
  - `Home` (visitor branch): the last section "Community" after "Popular in the catalog", with `BandSummary` from
    `GetBandSummaryAsync` and "Open Consistency Bands →".
  - `CatalogHabitDetail`: `GetCatalogHabitPerformanceAsync(habit)` after the details are found, and
    `HabitPerformanceCard` in the right column. The grid shows whenever the card does.
- No page computes a band, a qualification or the minimum (HP-008). Every text comes from `CommunityTexts` (HP-006).

**Why.** The page structure is the design's. Static SSR forms keep the Profile's existing pattern, and the one island
is the only control that needs state in the browser.

**Alternatives considered.**

- *A `button role="switch"` Toggle in the form.* It cannot post its value without script in a static form. Rejected.
- *"+ N more" as a link with a query parameter.* Reloads the page and does not match HP-002's button with
  `aria-expanded`. Rejected.
- *The whole Community page interactive.* Every page already has a circuit for `SiteNav`, so the circuit is not the
  difference. An interactive page runs its initialization twice, once prerendered and once on the circuit, so the
  community would be read twice per visit unless the page also persists its state. It also breaks the site's pattern of
  static pages with interactive islands only where state is needed. Rejected.
- *`BandList` reading the bands itself through `UseCaseScope`, like `GoalsList`.* A second community read for the same
  render, next to the page's `GetCommunityAsync`. Rejected.

## R-10 Tests

**Decision.**

- **Unit, Domain** (both sides of each boundary, constitution II, SC-002, SC-003):
  - `PublicDisplayName`: empty, blank, 30 and 31 code units after trimming, "@" at the start, the middle and the
    end, the check order (31 characters with an "@" is `TooLong`), and the key for case and surrounding spaces;
  - `ConsistencyBands.Of` at, below and above each limit (9/10, 89/100 and 17/19, 7/10, 69/100, 1/2, 49/100, 0/10)
    and `OfMean` (exactly 90%, 89%, means with denominators 3 and 7, 100 contributors);
  - `CountedResults.Of`: 9 and 10 final results; Pending on the two days before the read; Excused; Paused; a custom
    habit; an ended attempt with its ending date; two attempts with a gap; a per-week goal whose Sunday is just inside
    and just outside the window; a goal in Pacific/Auckland and one in a UTC−10 zone; a settings change inside the
    window; the read at 23:59:59 and 00:00 of a day;
  - `CommunityFigures`: qualification at 9 and 10, alphabetical order ignoring case, the summary, contributors at 4
    and 5, a participant in no band who is no contributor, a contributor's two goals together, the mean.
- **Unit, Application:** every outcome and check order of `CommunityService`, with fakes of the two new ports and of
  `IAccountStore` (including a deleted account with an invalid name, which gives "You are not signed in."); the value
  equality of every view over its lists (AC-052);

  `CommunityTexts`; `DemoCommunity` figures on every day of the week (the figures of FR-031 at R on each weekday);
  `DemoCommunityService` outcomes.
- **Negative privacy tests** (SC-005): an administrator and an anonymous visitor on `GetParticipationAsync` and
  `SaveParticipationAsync`; another account's participation is never returned (the store is called only with the
  acting user's id).
- **Integration** (SQL Server, ADR 0006):
  - the migration on a slice 8 database with demo data (existing accounts do not take part and have no name);
  - two accounts saving the same name at the same moment: exactly one has it (HP-010);
  - a rename frees the old name; turning off keeps the name; a password change does not roll participation back;
  - participation survives sign-out and sign-in (HP-010);
  - `ReadParticipantsAsync` loads no non-participant, no administrator and no custom-habit goal, and the `Goal`s,
    endings, excusals and pauses it builds have no own name, note or reason (R-04's lists);
  - **the community views against FR-016** (HP-010): `CommunityService` over the real `CommunityStore` and catalog
    store, on a database seeded with participants whose email, account name, goal own names, notes, excusal and pause
    reasons, ending notes, a custom habit name and distinctive recorded amounts are known. Every string in
    `GetCommunityAsync`'s views is one of the participants' names, a band label, a count text, "Insufficient community
    data", "fewer than 5" or a Published catalog habit name; every number is a participant or contributor count. None
    of the seeded private texts or amounts appears. A reflection check also pins the view types' member types to
    `string`, `int`, `int?`, `bool` (`IsSufficient`, `TakesPart`), `ConsistencyBand` / `ConsistencyBand?`, `HabitId`
    (the identifier of a Published catalog habit, which AC-055 allows) and lists or views of these;
  - the three statements of `ReadParticipantsAsync`, counted by a `DiagnosticListener.AllListeners` subscription to
    EF Core's `Microsoft.EntityFrameworkCore` listener, counting `CommandExecuted` events raised in the test's own
    async flow (an `AsyncLocal` marker). It needs no change to `AddHtPersistence` or the internal `HtDbContext`, so
    ADR 0010 holds;
  - demo community loading on a reset database at a fixed run date: the figures of FR-031; again ("already exists");
    a taken "demo ada", found by the key check; an existing `demo9@example.com`. Corrected in tasks T076 (2026-12-02):
    a name taken "at insert" is not staged. The key check holds an `UPDLOCK, HOLDLOCK` range lock until the commit, so
    another session's insert of the same key waits for it and a concurrent writer meets the key check, never the unique
    index; the at-insert path stays as a defensive mapping. Staging it would need a seam inside the internal writer,
    which `InternalsVisibleTo` and `AddHtPersistence` rule out (ADR 0010), and a test trigger on `AspNetUsers` would
    conflict with the `OUTPUT` clause EF uses to read back database-default columns at insert. The index tell-apart is
    the one `HabitMapping` overload: the concurrent participation saves reach it through `CommunityStore` (the display
    name's index), and two concurrent demo writers of one email, through `IDemoCommunityStore` and `IDemoHistoryStore`,
    reach the shared helper's email branch (the other index); each pair gives one `Created` and one `EmailTaken`, never
    `DisplayNameTaken`. Two concurrent demo community writers of one name give one `Created` and one `DisplayNameTaken`
    (the key check under its lock);
  - a timing test: the Community page's use case with the demo data and with 100 synthetic participants of 3 goals
    each reads in under 2 seconds (SC-007);
  - log capture: no note, custom habit name or recorded amount in any log of a community read or write (HP-011).
- **UI** (bUnit and host):
  - `SiteNav` for each audience, wide and narrow, with `aria-current` on `/community`;
  - the Community page in each audience and Notice variant, an empty band, "+ N more" and its `aria-expanded`, the
    table and "No catalog habits yet.";
  - the Profile Community tab: the Toggle, the field, the four refusals under the field, the two Notices, Cancel,
    "Your band now" in its three forms, the tab order, the administrator without Tabs;
  - the visitor Home's section, also with no participant;
  - the habit page's card in both forms, for every audience, also with no suggestions and no goals;
  - SC-001's action counts as host tests: taking part in three actions, stopping in two;
  - accessibility of each page (HP-007);
  - startup lines and smoke check 10.

  Existing tests change in the step that changes their page: `SiteNavTests` (`LaterLinks`, exact link lists),
  `CatalogHabitDetailTests` (Community absences), `HomeVisitorTests` (Community absences), `ProfilePageGoalHistoryTests`
  and `ProfilePageTests` (tab lists, Community absences), `StartupLogTests` and `StartupTasksDemoTests` (exact "Demo "
  lines, `demo8` to `demo15` after `demo7`, a fault test for demo community loading), `RunnerBehaviourTests`,
  `SmokeCheckHostTests` and `CoverageTests` (check 10, line positions, totals).
- **Architecture:**
  - `ApplicationDependencyTests`: only `CommunityService` may depend on `ICommunityStore`; only `DemoCommunityService`
    on `IDemoCommunityStore`;
  - `UiDependencyTests`: no HT.Ui type depends on `ICommunityStore` or `IDemoCommunityStore`; `DemoCommunityService`
    joins the operator-services rule;
  - `PersistenceDependencyTests`: `CommunityStore` and `DemoCommunityStore` are internal;
  - `PublicSurfaceTests`: the new public Domain and Application types in the NodaTime theory;
  - `UseCaseParameterTests`: `CommunityService`'s participation members take the acting user first; no member of it
    takes an `AccountId`; the `ICommunityStore` members take the owner first, except `ReadParticipantsAsync`, which
    takes none (the consent-scoped read of ADR 0030);
  - `ClockReadTests` already covers every Domain and Application type;
  - `DomainDependencyTests.RecordsAndEvaluation` gains `HT.Domain.Community`, as slices 5 to 7 added their namespaces,
    so the namespace depends only on `HT.Domain` and `System`, and
    `ClockReadTests.RecordsAndEvaluationReadNoClockTimeZoneOrCulture` forbids it the clock, time zones (NodaTime,
    `HT.Domain.Time`) and culture (constitution II).
- **Mutation:** Stryker over `HT.Domain.Community` and `HT.Application.Community` (ADR 0022).
- **Acceptance:** F010 through the AC workflow, and every feature with acceptance tests re-run: F001, F002, F004,
  F005, F007, F008, F009 and F010.

## R-11 Privacy and logging (FR-005, FR-016, FR-017, HP-011)

**Decision.**

- Consent is applied in the store read (R-04). Qualification and the minimum are applied in `CommunityFigures`
  (R-03), so no result type can hold a below-minimum value.
- The view types hold names, bands, counts and catalog habit names only. There is no percentage, result count or
  streak of a participant (FR-009, FR-016).
- The participation members act only on the acting user's account.
- `PublicDisplayName.ToString()` gives the name, which is public while taking part. No log line of this slice names
  it, nor any note, custom habit name or record value. Mapping faults name no value.
- Demo community loading writes only for the accounts it creates, and its results name the email and a result text
  only (ADR 0013, ADR 0029).

**Why.** Constitution III, and the same mechanisms as slices 4 to 8.
