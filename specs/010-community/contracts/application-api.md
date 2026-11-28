# Contract: Application API of community

The public surface this slice adds to `HT.Application` and `HT.Domain`, which the acceptance tests and the pages
call. Types are in [data-model.md](../data-model.md). The constructors, method signatures and positional records of
slices 1 to 8 are unchanged (FR-018).

## Common rules

- **Time**: `TimeProvider.GetUtcNow()`, read once per call. A goal's current date is `GoalTimeline.CurrentDate` on
  its own timeline (ADR 0016). The record read starts at `Rolling30DayWindow.RecordsFrom(UTC date of now)`.
- **Access to participation** (FR-002 steps 1 and 2, FR-005), checked first and in this order, before any name check
  or `ICommunityStore` call:
  1. no account id → `NotSignedIn`, "You are not signed in.";
  2. the acting user's role is not registered user → `NotForAdministrators`, "Community comparison is for registered
     users.";
  3. `IAccountStore.FindByIdAsync(account id)` finds no account → `NotSignedIn`, "You are not signed in." This is the
     only use of `IAccountStore` in `CommunityService`, as in `ProfileService`.

  A refusal returns no view and changes nothing. A later "no such account" from `ICommunityStore` (the account was
  removed after step 3) also gives `NotSignedIn` and changes nothing.
- **Owner**: the participation members pass only the acting user's account id to the store. No member of
  `CommunityService` takes an `AccountId`, for any role (FR-005, D-8).
- **Community views** take no acting user. They give the same content to every audience (FR-011). This is the
  constitution III exception of plan.md's Complexity Tracking and ADR 0030.
- **Results**: every member returns an ADR 0005 result type with `Outcome` and `Message`. The four view reads that
  cannot fail have `Outcome` always `CommunityViewOutcome.Found` and `Message` always null, as `HomePreviewResult`.
- **Logging**: none. No result, exception or log names a note, custom habit name or recorded value (HP-011).

## `CommunityService` (`HT.Application.Community`)

```csharp
public sealed class CommunityService
{
    public CommunityService(
        ICommunityStore community, ICatalogHabitStore catalog, IAccountStore accounts, TimeProvider clock);

    public Task<ParticipationReadResult> GetParticipationAsync(ActingUser actingUser, CancellationToken cancellationToken);
    public Task<ParticipationSaveResult> SaveParticipationAsync(
        ActingUser actingUser, bool takesPart, string? publicDisplayName, CancellationToken cancellationToken);

    public Task<CommunityBandsResult> GetBandsAsync(CancellationToken cancellationToken);
    public Task<BandSummaryResult> GetBandSummaryAsync(CancellationToken cancellationToken);
    public Task<CatalogHabitPerformanceListResult> GetCatalogHabitPerformanceListAsync(CancellationToken cancellationToken);
    public Task<CatalogHabitPerformanceResult> GetCatalogHabitPerformanceAsync(HabitId habit, CancellationToken cancellationToken);
    public Task<CommunityResult> GetCommunityAsync(CancellationToken cancellationToken);
}
```

### `GetParticipationAsync` (FR-001)

After access: `ICommunityStore.ReadParticipationAsync(owner)`; null (the account was removed after access) →
`NotSignedIn`. Otherwise `Found`, with `Message` null and this `ParticipationView`:

| Stored | `ParticipationView` |
|---|---|
| not taking part, no name | `TakesPart` false, `PublicDisplayName` null, `Band` null, `BandText` null |
| not taking part, name N | `TakesPart` false, `PublicDisplayName` N, `Band` null, `BandText` null |
| taking part as N, 10 or more counted results | `TakesPart` true, N, `Band` B, `BandText` "90%+" / "70%+" / "50%+" / "Below 50%" |
| taking part as N, fewer than 10 | `TakesPart` true, N, `Band` null, `BandText` "Not in a band yet: you need at least 10 finalized results in the last 30 days." |

The band comes from `ReadParticipantAsync(owner, recordsFrom)`, `CountedResults.Of` per goal and
`CommunityFigures.BandOf`. No other account is read. If `ReadParticipantAsync` gives null although the first read saw
participation on (it was turned off in between), the result is the view of "not taking part, name N", with the name of
the first read, as if the first read had seen it off.

### `SaveParticipationAsync` (FR-002, FR-003)

After access:

| Step | Check (only when `takesPart`) | Outcome, `Message` |
|---|---|---|
| 3 | `PublicDisplayName.TryCreate` gives `Missing` | `NameMissing`, "Enter a public display name." |
| 4 | gives `TooLong` | `NameTooLong`, "The public display name can have at most 30 characters." |
| 5 | gives `ContainsAt` | `NameContainsAt`, "The public display name cannot contain @." |
| 6 | `TrySaveParticipationAsync` gives `NameTaken` | `NameTaken`, "This public display name is already taken." |
| — | `TrySaveParticipationAsync` gives `NoAccount` (the account was removed after access) | `NotSignedIn`, "You are not signed in." |
| — | `Saved`, on | `Saved`, "You take part in community comparison." |
| — | `Saved`, off | `Saved`, "You no longer take part. Your private history stays." |

When `takesPart` is false, steps 3 to 6 are skipped and `publicDisplayName` is ignored. The store keeps the stored
name.

### `GetBandsAsync` (FR-006 to FR-009)

One `ReadParticipantsAsync(recordsFrom)`. Each participant's goals go through `CountedResults.Of`, and then through
`CommunityFigures.Of`. It gives four `BandView`s in band order, each with its label, its names in alphabetical order
ignoring case, its count and "{n} participants". `Participants` is the number of participants in a band. A
participant with fewer than 10 counted results, and an account that does not take part, appear nowhere.

### `GetBandSummaryAsync` (FR-010)

The same computation. Four `BandCount`s in the order 90%+, 70%+, 50%+, Below 50%. With no participant in a band, each
is 0 and "0 participants".

### `GetCatalogHabitPerformanceListAsync` (FR-012 to FR-015)

The same computation, plus `ICatalogHabitStore.ListPublishedAsync()`. `CatalogHabitPerformanceListResult.Performance`
holds one `CatalogHabitPerformanceView` per Published
catalog habit, sorted by `HabitName.Order`:

| Contributors | `IsSufficient` | `Band` | `Contributors` | `BandText` | `ContributorsText` |
|---|---|---|---|---|---|
| 5 or more | true | the band of the mean | n | the band label | "{n} contributors" |
| 0 to 4 | false | null | null | "Insufficient community data" | "fewer than 5" |

A contributor is a qualified participant with at least one counted result on goals based on the habit. Goals on a
catalog habit that is not Published still count in their owners' bands, but that habit has no entry.

### `GetCatalogHabitPerformanceAsync` (FR-012)

`ICatalogHabitStore.FindPublishedAsync(habit)`. If it finds nothing (Draft, Unpublished, custom or unknown
identifier), the result is `NotFound` with `Message` "This catalog habit does not exist." and no `Performance`.
Otherwise it is `Found`, with `Message` null and the habit's entry, exactly as in the list.

### `GetCommunityAsync` (HP-002)

Bands, summary and performance list from one `ReadParticipantsAsync` and one `ListPublishedAsync`. Each part equals
what its own use case gives at the same time. Views have value equality over their lists (data-model.md "Views"), so
two reads of the same facts at the same time are equal (AC-052).

## `ICommunityStore` (`HT.Application.Community`)

```csharp
public interface ICommunityStore
{
    Task<CommunityParticipation?> ReadParticipationAsync(AccountId owner, CancellationToken cancellationToken);
    Task<ParticipationWriteOutcome> TrySaveParticipationAsync(
        AccountId owner, bool takesPart, PublicDisplayName? name, CancellationToken cancellationToken);
    Task<CommunityParticipantFacts?> ReadParticipantAsync(
        AccountId owner, DateOnly recordsFrom, CancellationToken cancellationToken);
    Task<IReadOnlyList<CommunityParticipantFacts>> ReadParticipantsAsync(
        DateOnly recordsFrom, CancellationToken cancellationToken);
}
```

- Public for the AC reference export (ADR 0010). Architecture rules fence it to `CommunityService` within the
  Application and keep every HT.Ui type away from it.
- `ReadParticipantsAsync` is the one consent-scoped read across accounts (ADR 0030). It reads only accounts with
  `TakesPartInCommunity = 1` and the registered-user role, only goals on catalog habits, records without notes and
  exemptions without reasons. It carries no email, account name, goal own name, note, ending note or reason. The
  Domain `Goal` inside each `CommunityGoalFacts` carries its `GoalId` and its owner's `AccountId`, which the Domain
  constructors require, and the targets and record values the evaluation needs. None of these leaves
  `CommunityService` (research R-04).
- `TrySaveParticipationAsync` is one conditional statement on the owner's row. The unique index decides `NameTaken`
  (HP-010).

## `DemoCommunityService` (`HT.Application.Operator`, FR-031)

```csharp
public sealed class DemoCommunityService
{
    public DemoCommunityService(
        IDemoCommunityStore demoCommunity, IAccountStore accounts, TimeProvider clock, InstallationTimeZone defaultZone);

    public Task<DemoCommunityLoadingResult> LoadAsync(string? demoPassword, CancellationToken cancellationToken);
}
```

| Step | Check | Result |
|---|---|---|
| 1 | password null or blank | `NoPassword`, "no demo password configured", no accounts |
| 2 | `PasswordRule.IsMet` false | `PasswordRuleNotMet`, "demo password does not meet the password rule", no accounts |
| 3 | for each of `DemoCommunity.For(R)`, in order: `IAccountStore.FindByEmailAsync` finds it | that account: `AlreadyExists`, "already exists" |
| 4 | otherwise `CreateDemoCommunityAccountAsync` gives `Created` | `Created`, "created", "demo goals added", "demo records added" |
| 5 | gives `EmailTaken` (a lost race) | `AlreadyExists`, "already exists" |
| 6 | gives `DisplayNameTaken` | `DisplayNameTaken`, "public display name already taken"; nothing of it is stored |

R is the date of the supplied time in the installation's default zone, read once. The profile is no account name, the
default zone, and the supplied time as the creation time. Results name the email and a result text only.

## `IDemoCommunityStore` (`HT.Application.Operator`)

```csharp
public interface IDemoCommunityStore
{
    Task<CreateDemoCommunityAccountOutcome> CreateDemoCommunityAccountAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        PublicDisplayName? publicDisplayName,
        IReadOnlyList<DemoHistoryGoal> goals,
        CancellationToken cancellationToken);
}
```

In one transaction: the name key check under `UPDLOCK, HOLDLOCK` (`DisplayNameTaken`); the registered-user account
with participation on and the name when one is given, or off with no name; then each goal whose catalog habit is in an
accepted state, with attempt 1, version 1 in the profile's zone, and its records. A goal whose habit is not in an
accepted state is left out with no error. Any other failure rolls everything back, and its exception names no goal,
habit, name or value. Fenced to `DemoCommunityService`.

## Texts (`CommunityTexts`)

| Member | Text |
|---|---|
| `NotForAdministrators` | Community comparison is for registered users. |
| `NameMissing` | Enter a public display name. |
| `NameTooLong` | The public display name can have at most 30 characters. |
| `NameContainsAt` | The public display name cannot contain @. |
| `NameTaken` | This public display name is already taken. |
| `TakingPart` | You take part in community comparison. |
| `NoLongerTakingPart` | You no longer take part. Your private history stays. |
| `NotInABandYet` | Not in a band yet: you need at least 10 finalized results in the last 30 days. |
| `CatalogHabitNotFound` | This catalog habit does not exist. |
| `YourBandNow` | Your band now |
| `BandLabel(band)` | 90%+ · 70%+ · 50%+ · Below 50% |
| `Participants(n)` | 1 participant · {n} participants |
| `Contributors(n)` | {n} contributors |
| `InsufficientCommunityData` | Insufficient community data |
| `FewerThanFive` | fewer than 5 |

The page texts are in [host.md](host.md#shared-texts-hp-006).
