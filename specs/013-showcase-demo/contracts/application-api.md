# Contract: Application API (HT.Application/Operator)

Public surface added by this slice. Only the host's operator code calls the service (architecture rules, research
R-07). Shapes follow demo pause loading and demo community loading.

## `DemoShowcase` (static, pure)

```csharp
public static class DemoShowcase
{
    public static PublicDisplayName PublicName { get; }                // "John Doe"
    public static ConsistencyBand SignInBand { get; }                  // NinetyPlus
    public static IReadOnlyList<string> GoalNames { get; }             // the five derived names, FR-004 order
    public static IReadOnlyList<(HabitName Habit, ConsistencyBand Band)> CommunityContributions { get; } // [("Yoga", NinetyPlus)]
    public static IReadOnlyList<DemoPauseGoal> For(DateOnly runDate);  // FR-004 .. FR-009
    // public const string note and reason texts (e.g. VacationReason, BackPainNote, …)
}
```

## `DemoCommunityExpectations` (static, pure)

```csharp
public static class DemoCommunityExpectations
{
    // DemoCommunity.ExpectedPerformance merged with DemoShowcase.CommunityContributions (smoke check 10, HP-004)
    public static IReadOnlyList<(HabitName Habit, ConsistencyBand? Band, int? Contributors)> WholeDemoDataPerformance { get; }
}
```

The element type is `DemoCommunity.ExpectedPerformance`'s. No band list: check 10's bands stay
`DemoCommunity.ExpectedBands` (research R-04).

## `DemoShowcaseService`

```csharp
public sealed class DemoShowcaseService
{
    public DemoShowcaseService(IDemoShowcaseStore demoShowcase, IAccountStore accounts, TimeProvider clock, InstallationTimeZone defaultZone);
    // each argument guarded by ArgumentNullException.ThrowIfNull, as DemoPauseService's constructor
    public const string DemoEmail = "demo23@example.com";
    public Task<DemoShowcaseLoadingResult> LoadAsync(string? demoPassword, CancellationToken cancellationToken);
}
```

Flow (as `DemoPauseService`): blank password → NoPassword; `PasswordRule` not met → PasswordRuleNotMet; read `now`
once; `R = zone.DateAt(now)`; email found → AlreadyExists (nothing else read); else
`CreateDemoShowcaseAccountAsync(email, password, new DemoAccountProfile(null, zone, now), DemoShowcase.PublicName, DemoShowcase.For(R))`:
Created → Created (with goals and records "added"), EmailTaken → AlreadyExists, DisplayNameTaken → DisplayNameTaken.

## Results

```csharp
public enum DemoShowcaseAccountOutcome { Created, AlreadyExists, DisplayNameTaken }
public sealed class DemoShowcaseAccountResult  { string Email; DemoShowcaseAccountOutcome Outcome; string Message; DemoGoalsResult? Goals; DemoRecordsResult? Records; }
public enum DemoShowcaseLoadingOutcome { NoPassword, PasswordRuleNotMet, Loaded }
public sealed class DemoShowcaseLoadingResult  { DemoShowcaseLoadingOutcome Outcome; string? Message; IReadOnlyList<DemoShowcaseAccountResult> Accounts; }
```

Messages from `OperatorTexts` only; never a goal, habit, note, reason, unit, amount, band or display name (FR-003).

## Port `IDemoShowcaseStore`

```csharp
public interface IDemoShowcaseStore
{
    Task<CreateDemoCommunityAccountOutcome> CreateDemoShowcaseAccountAsync(
        Email email, string password, DemoAccountProfile profile, PublicDisplayName publicDisplayName,
        IReadOnlyList<DemoPauseGoal> goals, CancellationToken cancellationToken);
}
```

No token has a default value, as in `DemoPauseService.LoadAsync` and `IDemoPauseStore`.

Semantics: one transaction; DisplayNameTaken or EmailTaken write nothing; a goal on a habit that is not Published is
left out with its records, notes, excusals and pauses; any fault rolls back and throws without private content.
