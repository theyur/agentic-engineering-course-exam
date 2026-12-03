# Data model: Community

Phase 1 of [plan.md](plan.md). Tables, Domain types and Application types this slice adds or changes, with their
validation rules and state transitions. Decisions are in [research.md](research.md). The public API is in
[contracts/application-api.md](contracts/application-api.md). The existing constructors, method signatures,
positional records and port members of slices 1 to 8 stay as they are (FR-018). This slice adds only new types, new
members, new enum members of new enums, and three columns.

## Tables (migration `Community`)

| Table | Change | Notes |
|---|---|---|
| `AspNetUsers` | + `TakesPartInCommunity` `bit` NOT NULL, default 0 | Consent (FR-001). Existing accounts do not take part. |
| `AspNetUsers` | + `PublicDisplayName` `nvarchar(30)` NULL | The kept name, trimmed, as entered (FR-002, FR-003). Null until the first opt-in. |
| `AspNetUsers` | + `PublicDisplayNameKey` `nvarchar(30)` NULL, collation `Latin1_General_100_BIN2` | `PublicDisplayName.Key`: the name upper-cased with the invariant culture. Null exactly when the name is null. |
| `AspNetUsers` | + unique index `IX_AspNetUsers_PublicDisplayNameKey` on `PublicDisplayNameKey`, filtered `WHERE [PublicDisplayNameKey] IS NOT NULL` | One account per name, ignoring case, also for a former participant (D-5, HP-010). |

- `HtUser` gains `TakesPartInCommunity`, `PublicDisplayName` and `PublicDisplayNameKey`. All three have
  `SetAfterSaveBehavior(PropertySaveBehavior.Ignore)`. They are written at insert (demo community loading) and
  afterwards only by `CommunityStore.TrySaveParticipationAsync`'s `ExecuteUpdate`, never by Identity's full-row
  update (research R-01).
- `TakesPartInCommunity` has a database default of 0, like `FailedSignInCount` and `GoalsRevision`, so the migration
  fills existing rows and Identity's insert of a new account needs no change.
- The mapping checks that the name and the key are both set or both null, and that the key is the name's key. A
  stored row that fails a check is a fault whose message names no value.
- Nothing derived is stored: no band, no counted result, no aggregate (ADR 0018, ADR 0020).

`Down` drops the index and the three columns. It loses every public display name, so it is valid only before anyone
has opted in.

## Domain: `HT.Domain.Community` (new namespace)

### `PublicDisplayName` (readonly record struct)

- `const int MaxLength = 30`.
- `string Value`: the trimmed name as entered. `string Key`: `Value.ToUpperInvariant()`.
- `static bool TryCreate(string? text, out PublicDisplayName name, out PublicDisplayNameProblem problem)`: trims;
  then, in FR-002's order, `Missing` (empty), `TooLong` (more than 30 UTF-16 code units), `ContainsAt` (contains
  '@'); otherwise `None`.
- `static string KeyOf(string text)`: `text.Trim().ToUpperInvariant()`.
- `static IComparer<PublicDisplayName> Order`: the keys with `string.CompareOrdinal` (FR-009).
- `Equals` and `GetHashCode` use the key ordinally. `ToString()` gives `Value`.

### `PublicDisplayNameProblem` (enum)

`None`, `Missing`, `TooLong`, `ContainsAt`.

### `CommunityParticipation` (sealed record)

`CommunityParticipation(bool TakesPart, PublicDisplayName? Name)`. `Name` is null only for an account that never
took part. `static None` is `new(false, null)`.

### `ConsistencyBand` (enum)

`NinetyPlus`, `SeventyPlus`, `FiftyPlus`, `BelowFifty`, in band order (FR-010's order).

### `ConsistencyBands` (static class)

- `static ConsistencyBand Of(int met, int counted)`: the band of `met / counted`, compared exactly with integer
  arithmetic. Throws `ArgumentOutOfRangeException` for `counted ≤ 0`, `met < 0` or `met > counted`.
- `static ConsistencyBand OfMean(IReadOnlyList<CommunityConsistency> consistencies)`: the band of the mean of
  `Met / Counted` over the community consistencies, compared exactly with `BigInteger` (research R-03). Throws for an
  empty list or an invalid community consistency.

### `CommunityConsistency` (readonly record struct)

`CommunityConsistency(int Met, int Counted)`: a community consistency as a fraction, never a percentage.

### `CommunityRules` (static class)

`WindowDays = 30`, `MinimumCountedResults = 10`, `MinimumContributors = 5`.

### `Rolling30DayWindow` (readonly record struct)

- `Rolling30DayWindow(DateOnly First, DateOnly Last)`; `static Of(DateOnly currentDate)` gives `currentDate − 30` to
  `currentDate − 1` (FR-006).
- `bool Contains(DateOnly date)`.
- `static DateOnly RecordsFrom(DateOnly utcDate)`: `utcDate − 38`, the first record date any goal's window can need
  (research R-02).

### `CountedResult` (readonly record struct)

`CountedResult(HabitId Habit, bool IsMet)`: one final result (Met, Failed or Missed) of a goal on a catalog habit, in
the window, not exempt, belonging to an attempt. It carries no date, value or goal.

### `CountedResults` (static class)

`static IReadOnlyList<CountedResult> Of(Goal goal, IReadOnlyList<GoalRecord> records, GoalExemptions exemptions,
DateTimeOffset now)`: the steps of research R-02. A goal on a custom habit, or one where nothing has begun, gives an
empty list.

### `CommunityParticipant` (sealed record)

`CommunityParticipant(PublicDisplayName Name, IReadOnlyList<CountedResult> Results)`: one account that takes part, with
the counted results of all its goals. It holds no account identifier.

### `CommunityFigures` (sealed class)

- `static CommunityFigures Of(IReadOnlyList<CommunityParticipant> participants)`.
- `IReadOnlyList<BandMembers> Bands`: always four, in band order. `BandMembers(ConsistencyBand Band,
  IReadOnlyList<PublicDisplayName> Names)`, with the names sorted by `PublicDisplayName.Order`.
- `int InABand`: the number of qualified participants (the sum of the band counts).
- `CatalogHabitPerformance PerformanceOf(HabitId habit)`: `CatalogHabitPerformance.Insufficient`, or
  `CatalogHabitPerformance.Sufficient(band, contributors)` with `contributors ≥ 5`.
- `static ConsistencyBand? BandOf(CommunityParticipant participant)`: the band of one participant, or null with fewer
  than 10 counted results (FR-001).

### `CatalogHabitPerformance` (sealed record)

`bool IsSufficient`, `ConsistencyBand? Band`, `int? Contributors`. `Band` and `Contributors` are set only when
`IsSufficient`. `static Insufficient`; `static Sufficient(ConsistencyBand band, int contributors)` throws below 5. A
value below the minimum has no field to live in (FR-015, FR-017).

## Application: `HT.Application.Community` (new namespace; research R-04 to R-06)

### `ICommunityStore` (port, public, fenced to `CommunityService`)

| Member | Gives |
|---|---|
| `Task<CommunityParticipation?> ReadParticipationAsync(AccountId owner, CancellationToken)` | The owner's participation; null when there is no such account. |
| `Task<ParticipationWriteOutcome> TrySaveParticipationAsync(AccountId owner, bool takesPart, PublicDisplayName? name, CancellationToken)` | `Saved`, `NameTaken` or `NoAccount` (research R-01). `name` is required when `takesPart` and ignored otherwise. |
| `Task<CommunityParticipantFacts?> ReadParticipantAsync(AccountId owner, DateOnly recordsFrom, CancellationToken)` | The owner's own facts while they take part; null otherwise. |
| `Task<IReadOnlyList<CommunityParticipantFacts>> ReadParticipantsAsync(DateOnly recordsFrom, CancellationToken)` | Every account that takes part, in no particular order (research R-04). |

### Facts (records, public because the port is)

- `CommunityParticipantFacts(PublicDisplayName Name, IReadOnlyList<CommunityGoalFacts> Goals)`.
- `CommunityGoalFacts(Goal Goal, IReadOnlyList<GoalRecord> Records, GoalExemptions Exemptions)`: a goal on a catalog
  habit with no own name and endings with no note, its records dated on or after `recordsFrom`, and its excusals and
  pauses with no reasons. The `Goal` carries its `GoalId` and its owner's `AccountId` (the Domain constructors require
  both), its targets and its records' values. None of these leaves `CommunityService` (research R-04).
- `ParticipationWriteOutcome` (enum): `Saved`, `NameTaken`, `NoAccount`.

### Views

- `ParticipationView(bool TakesPart, string? PublicDisplayName, ConsistencyBand? Band, string? BandText)`:
  - `PublicDisplayName` is the kept name, also while not taking part;
  - while taking part, `BandText` is `CommunityTexts.BandLabel(band)` or `CommunityTexts.NotInABandYet`, and `Band` is
    set only in a band;
  - while not taking part, both are null.
- `BandView(ConsistencyBand Band, string Label, IReadOnlyList<string> Names, int Count, string CountText)`: `Names`
  in alphabetical order (FR-009); `CountText` "1 participant" or "{n} participants".
- `CommunityBandsView(IReadOnlyList<BandView> Bands, int Participants, string ParticipantsText)`: four bands in
  order. `Participants` is the number in a band (HP-002).
- `BandCount(ConsistencyBand Band, string Label, int Count, string CountText)` and
  `BandSummaryView(IReadOnlyList<BandCount> Bands)`: four counts in order (FR-010).
- `CatalogHabitPerformanceView(HabitId Habit, string HabitName, bool IsSufficient, ConsistencyBand? Band, int?
  Contributors, string BandText, string ContributorsText)`:
  - sufficient: `BandText` is the band label and `ContributorsText` "{n} contributors";
  - insufficient: `BandText` is "Insufficient community data", `ContributorsText` "fewer than 5", and `Band` and
    `Contributors` are null.

  The entry of a habit with no contributor equals that of a habit with 1 to 4, field by field (D-7).
- `CommunityView(CommunityBandsView Bands, BandSummaryView Summary, IReadOnlyList<CatalogHabitPerformanceView>
  Performance)`.

**Equality.** Every view is a sealed record with value equality over its lists too: each view that holds a list
overrides `Equals(T?)` to compare the lists element by element (`SequenceEqual`, each element by its own equality) and
`GetHashCode` to match. Two reads of the same facts at the same time are therefore equal (AC-052). A unit test covers
each view.

### Results (ADR 0005)

| Result | Outcomes, in check order | Payload |
|---|---|---|
| `ParticipationReadResult` | `NotSignedIn`, `NotForAdministrators`, `Found` | `string? Message`: the refusal text, null for `Found`; `ParticipationView? Participation`, set only for `Found` |
| `ParticipationSaveResult` | `NotSignedIn`, `NotForAdministrators`, `NameMissing`, `NameTooLong`, `NameContainsAt`, `NameTaken`, `Saved` | `string Message`: the refusal text, or the success text for `Saved` |
| `CatalogHabitPerformanceResult` | `NotFound`, `Found` | `string? Message`: "This catalog habit does not exist." for `NotFound`, null for `Found`; `CatalogHabitPerformanceView? Performance`, set only for `Found` |
| `CommunityBandsResult` | `Found` (`CommunityViewOutcome`) | `string? Message`, always null; `CommunityBandsView Bands` |
| `BandSummaryResult` | `Found` | `string? Message`, always null; `BandSummaryView Summary` |
| `CatalogHabitPerformanceListResult` | `Found` | `string? Message`, always null; `IReadOnlyList<CatalogHabitPerformanceView> Performance` |
| `CommunityResult` | `Found` | `string? Message`, always null; `CommunityView Community` |

Each result has a private constructor and internal factories. A refusal changes nothing and carries no input value.
The four view results follow `HomePreviewResult`: they cannot fail, and ADR 0005 still gives them a result type.
`CommunityViewOutcome` is one enum with the single value `Found`, shared by the four. The other outcome enums are
`ParticipationReadOutcome`, `ParticipationSaveOutcome` and `CatalogHabitPerformanceOutcome`, with the values above in
check order (tasks T035).

### `CommunityTexts` (static class)

Every text of the slice (research R-06, contracts/host.md "Shared texts").

## Application: demo community loading (`HT.Application.Operator`, research R-07)

- `DemoCommunityService(IDemoCommunityStore demoCommunity, IAccountStore accounts, TimeProvider clock,
  InstallationTimeZone defaultZone)`. `LoadAsync(string? demoPassword, CancellationToken)` →
  `DemoCommunityLoadingResult`.
- `DemoCommunity` (static, pure):
  - `const string FirstEmail = "demo8@example.com"`;
  - `IReadOnlyList<string> Emails`: `demo8@example.com` to `demo15@example.com`, in order;
  - `IReadOnlyList<DemoParticipantAccount> For(DateOnly runDate)`;
  - for the smoke check (HP-012), so the tool types no text:
    - `ExpectedBands`: `IReadOnlyList<(PublicDisplayName Name, ConsistencyBand Band)>`, "Demo Ada" 90%+, "Demo Cleo"
      70%+, "Demo Eva" 50%+, "Demo Finn" Below 50%;
    - `ExpectedPerformance`: `IReadOnlyList<(HabitName Habit, ConsistencyBand? Band, int? Contributors)>`, "Yoga" 90%+
      with 5, "Reading" 50%+ with 6, "Walking" with neither (insufficient); the habit names from `SeedCatalog`;
    - `SignInBand`: `ConsistencyBand.NinetyPlus`, the band of `FirstEmail`.

    A unit test computes the figures from `For(R)` through `CountedResults` and `CommunityFigures` on every weekday
    and checks that they equal these members.

- `DemoParticipantAccount(string Email, PublicDisplayName? PublicDisplayName, IReadOnlyList<DemoHistoryGoal> Goals)`.
  Each goal is a `DemoHistoryGoal` over a `DemoGoal` with:
  - the seed catalog habit's name and the accepted state Published only;
  - a Build yes/no target on fixed days, all seven days;
  - start date R − 30 (R − 10 for `demo14@example.com`);
  - "Yes" records on the dates of FR-031, and no notes.
- `IDemoCommunityStore.CreateDemoCommunityAccountAsync(Email email, string password, DemoAccountProfile profile,
  PublicDisplayName? publicDisplayName, IReadOnlyList<DemoHistoryGoal> goals, CancellationToken)` →
  `CreateDemoCommunityAccountOutcome` (`Created`, `EmailTaken`, `DisplayNameTaken`). One transaction per account.
- `DemoCommunityLoadingResult`: `DemoCommunityLoadingOutcome` (`NoPassword`, `PasswordRuleNotMet`, `Loaded`),
  `string? Message`, `IReadOnlyList<DemoCommunityAccountResult> Accounts` (eight when loaded, none on a refusal).
- `DemoCommunityAccountResult`: `string Email`, `DemoCommunityAccountOutcome Outcome` (`Created`, `AlreadyExists`,
  `DisplayNameTaken`), `string Message` ("created", "already exists" or "public display name already taken"),
  `DemoGoalsResult? Goals` and `DemoRecordsResult? Records`, both set only for `Created`.
- `OperatorTexts.DemoDisplayNameTaken = "public display name already taken"`.

## State transitions of participation

| From | Action | To | Stored change |
|---|---|---|---|
| never took part (`false`, no name) | save on with a free name N | taking part as N | `TakesPart = 1`, name N, key of N |
| never took part | save off | never took part | `TakesPart = 0`; the name stays null |
| taking part as N | save on with N, or with M free | taking part as N, or as M | name and key replaced; N is free after a rename |
| taking part as N | save off (any name ignored) | not taking part, keeps N | `TakesPart = 0`; name and key stay, N stays reserved |
| not taking part, keeps N | save on with N | taking part as N | `TakesPart = 1` |
| not taking part, keeps N | save on with M free | taking part as M | name and key replaced; N is free |
| any | save on with a name another account holds | unchanged | none; "This public display name is already taken." |

Every change shows in every community view on the next read (FR-004). No transition touches a goal, record, note,
excusal, pause or attempt (FR-003).

## Which results count

For a participant at the read time `now` (research R-02, ADR 0028):

| A result is counted when | Rule |
|---|---|
| its goal is on a catalog habit (Published or not) | FR-013, D-2 |
| it belongs to an attempt, ended or not | ADR 0025, D-3 |
| its date (a week's Sunday) is in the 30 dates before its goal's current date | FR-006, D-3 |
| it is final (Met, Failed or Missed) at `now` | slice 5 FR-010 |
| it is neither Excused nor Paused | slice 7 |
| its owner takes part at `now`, whenever they opted in | D-6 |
