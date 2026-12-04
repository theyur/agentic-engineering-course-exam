# Contract: Application API of habit suggestions

The public surface this slice adds to `HT.Application` and `HT.Domain`, which the acceptance tests and the pages
call. Types are in [data-model.md](../data-model.md). The constructors, method signatures and positional records of
slices 1 to 9 are unchanged (research R-05).

## Common rules

- **Time**: `TimeProvider.GetUtcNow()`, read once per call. It is the suggestion's date sent or the decision's date
  decided.
- **Results**: every member returns an ADR 0005 result with `Outcome` and `Message` (null on success, except where a
  success text is given). A refusal returns no data and changes nothing.
- **Access, suggesting** (FR-007 steps 1 and 2): no account id → `NotSignedIn`, "You are not signed in."; role not
  registered user → `NotForAdministrators`, "Custom habits are for registered users." (`CustomHabitTexts`).
- **Access, review** (FR-016 steps 1 and 2): no account id → `NotSignedIn`, "You are not signed in."; role not
  administrator → `NotAdministrator`, "Only administrators can manage the catalog." (`CatalogTexts`). The list and
  read members then read the acting administrator's own account (`IAccountStore.FindByIdAsync`; none →
  `NotSignedIn`, as in `ProfileService`) for its time zone, which gives the views' `SentOn` and `DecidedOn` (stored
  zone, else the installation's default; research R-11). This is the only use of `IAccountStore` here; it reads no
  sender's account.
- **Logging**: none. No result, exception or log names a custom habit, message or reason (HP-013).

## `HabitSuggestionService` (`HT.Application.Suggestions`)

```csharp
public sealed class HabitSuggestionService
{
    public HabitSuggestionService(IHabitSuggestionStore suggestions, ICustomHabitStore customHabits, TimeProvider clock);

    public Task<SuggestResult> SuggestAsync(
        ActingUser actingUser, HabitId customHabit, string? message, CancellationToken cancellationToken);
}
```

`SuggestResult` has `SuggestOutcome Outcome` and `string? Message`. `SuggestOutcome`: `NotSignedIn`,
`NotForAdministrators`, `NotFound`, `MessageTooLong`, `AlreadyWaiting`, `Sent`. (The store's own outcome is the
separate enum `SuggestWriteOutcome`.)

| Step | Check | Outcome, `Message` |
|---|---|---|
| 1, 2 | access | as above |
| 3 | `ICustomHabitStore.FindAsync(owner, customHabit)` is null (another user's, a catalog habit's or an unknown id) | `NotFound`, "This custom habit does not exist." |
| 4 | `SuggestionMessage.TryCreate` gives too long | `MessageTooLong`, "The message can have at most 500 characters." |
| 5 | `TrySuggestAsync` gives `AlreadyWaiting` | `AlreadyWaiting`, "This custom habit is already waiting for review." |
| — | `TrySuggestAsync` gives `SuggestWriteOutcome.NotFound` (deleted in between) | `NotFound`, "This custom habit does not exist." |
| — | `Sent` | `Sent`, `Message` null |

The copy is taken by the store at the insert (research R-04). The custom habit, its goals and figures are unchanged
(FR-004).

## `SuggestionReviewService` (`HT.Application.Suggestions`)

```csharp
public sealed class SuggestionReviewService
{
    public SuggestionReviewService(
        IHabitSuggestionStore suggestions, ICatalogHabitStore catalog, IAccountStore accounts,
        TimeProvider clock, InstallationTimeZone defaultZone);

    public Task<SuggestionQueueResult> ListQueueAsync(ActingUser actingUser, CancellationToken cancellationToken);
    public Task<WaitingSuggestionResult> GetWaitingAsync(
        ActingUser actingUser, HabitSuggestionId suggestion, CancellationToken cancellationToken);
    public Task<SuggestionDecisionResult> ApproveAsync(
        ActingUser actingUser, HabitSuggestionId suggestion, CatalogHabitInput input, CancellationToken cancellationToken);
    public Task<SuggestionDecisionResult> SaveAsDraftAsync(
        ActingUser actingUser, HabitSuggestionId suggestion, CatalogHabitInput input, CancellationToken cancellationToken);
    public Task<SuggestionRejectResult> RejectAsync(
        ActingUser actingUser, HabitSuggestionId suggestion, string? reason, CancellationToken cancellationToken);
    public Task<SuggestionHistoryResult> ListHistoryAsync(ActingUser actingUser, CancellationToken cancellationToken);
}
```

### `ListQueueAsync` (FR-010)

After access: `Found`, with `Entries` (`SuggestionQueueEntry`, oldest first: `SentAt`, then `SentOrder`) and `Count`.
No sender in the list (the read gives it).

### `GetWaitingAsync` (FR-010, FR-011)

After access: `FindWaitingAsync(suggestion)`; null → `NotWaiting`, "This suggestion is not waiting for review.";
otherwise `Found` with a `WaitingSuggestion`. `Sender` is the account's name at the read, or its email when it has
none (ADR 0031).

### `ApproveAsync` and `SaveAsDraftAsync` (FR-012, FR-013, FR-016)

`SuggestionDecisionOutcome`: `NotSignedIn`, `NotAdministrator`, `NotWaiting`, the field outcomes of
`CatalogHabitCreateOutcome` by the same names (`NameMissing` … `PeriodMissing`), `NameTaken`, `Published` (Approve)
or `SavedAsDraft` (Save as draft).

| Step | Check | Outcome, `Message`, `Position` |
|---|---|---|
| 1, 2 | access | as above |
| 3 | `FindWaitingAsync` is null | `NotWaiting`, "This suggestion is not waiting for review." |
| 4 | `CatalogHabitInputCheck.TryCheck(input)` | slice 2's field outcome, its text, and for a suggested starting goal its position from 1 |
| 4 | `ICatalogHabitStore.NameKeyExistsAsync(name key, null)` | `NameTaken`, "A catalog habit with this name already exists." |
| — | `TryDecideAsync` gives `NotWaiting` / `NameTaken` (a lost race) | as steps 3 / 4 |
| — | `Decided` | `Published` or `SavedAsDraft`, `Message` null, `CatalogHabitId` the new habit's id |

The input's starting values on the review form are the suggestion's five fields and no suggested starting goal; the
use case takes whatever the administrator sends. Approve creates a `Published`, Save as draft a `Draft` catalog
habit, with no link to the suggester (FR-014). `CatalogHabitId` is given to the administrator only, so the page can
link to the new catalog habit.

### `RejectAsync` (FR-012, FR-016)

`SuggestionRejectOutcome`: `NotSignedIn`, `NotAdministrator`, `NotWaiting`, `ReasonTooLong`, `Rejected`.

| Step | Check | Outcome, `Message` |
|---|---|---|
| 1, 2 | access | as above |
| 3 | `FindWaitingAsync` is null | `NotWaiting`, "This suggestion is not waiting for review." |
| 4 | `RejectReason.TryCreate` gives too long | `ReasonTooLong`, "The reason can have at most 500 characters." |
| — | `TryDecideAsync` gives `NotWaiting` | `NotWaiting` |
| — | `Decided` | `Rejected`, `Message` null |

### `ListHistoryAsync` (FR-017)

After access: `Found`, with `Entries` (`DecidedSuggestion`, latest decision first: `DecidedAt`, then `DecidedOrder`,
both descending). `DecisionText` is "Published in catalog", "Accepted" or "Not accepted".

## `CustomHabitService` (existing, `HT.Application.Habits`)

Unchanged signatures. `ListAsync` and `GetAsync` now fill `CustomHabitView.Suggestion` (FR-006):

| Stored for the habit | `Suggestion` |
|---|---|
| no suggestion | null |
| a waiting one | `Suggested`, "Suggested", reason null |
| no waiting one; latest decided Published | `PublishedInCatalog`, "Published in catalog" |
| … SavedAsDraft | `Accepted`, "Accepted" |
| … Rejected | `NotAccepted`, "Not accepted", the reason or null |

The other custom-habit use cases are unchanged and still refuse administrators (US4-AS4).

## Port `IHabitSuggestionStore` (`HT.Application.Suggestions`)

Public for the AC reference export; fenced to the two services and kept from every HT.Ui type.

```csharp
public interface IHabitSuggestionStore
{
    Task<SuggestWriteOutcome> TrySuggestAsync(
        AccountId owner, HabitId customHabit, SuggestionMessage? message, DateTimeOffset sentAt, CancellationToken ct);
    Task<IReadOnlyList<HabitSuggestionRecord>> ListWaitingAsync(CancellationToken ct);
    Task<HabitSuggestionRecord?> FindWaitingAsync(HabitSuggestionId suggestion, CancellationToken ct);
    Task<DecideResult> TryDecideAsync(
        HabitSuggestionId suggestion, SuggestionDecisionCommand command, DateTimeOffset decidedAt, CancellationToken ct);
    Task<IReadOnlyList<HabitSuggestionRecord>> ListDecidedAsync(CancellationToken ct);
}
```

`DecideResult(DecideOutcome Outcome, HabitId? CatalogHabit)`. The four members without an owner are ADR 0031's named
exception in `UseCaseParameterTests` (plan.md Complexity Tracking).

## Demo suggestion loading (`HT.Application.Operator`)

```csharp
public sealed class DemoSuggestionService
{
    public DemoSuggestionService(
        IDemoSuggestionStore store, IAccountStore accounts, TimeProvider clock, InstallationTimeZone defaultZone);

    public Task<DemoSuggestionLoadingResult> LoadAsync(string? demoPassword, CancellationToken cancellationToken);
}

public interface IDemoSuggestionStore
{
    Task<CreateDemoSuggesterOutcome> CreateDemoSuggesterAsync(
        Email email, string password, DemoAccountProfile profile,
        IReadOnlyList<DemoSuggestedHabit> habits, CancellationToken ct);
}
```

The account name travels only in `DemoAccountProfile` (its `name`, as slice 4's demo accounts carry theirs):
`DemoSuggestionService` builds one profile per account from `DemoSuggesterAccount.Name`, the installation zone and
the run time.

| Case | Result |
|---|---|
| no password | `NoPassword`, "no demo password configured", nothing created |
| password fails the rule | `PasswordRuleNotMet`, "demo password does not meet the password rule", nothing created |
| per account, `FindByEmailAsync` finds one (ignoring case) | "already exists"; nothing read or changed |
| per account, store `EmailTaken` | "already exists" |
| per account, store `CatalogHabitNameTaken` | "catalog habit name already taken"; nothing of it stored |
| per account, store `Created` | "created", "demo custom habits added", "demo suggestions added" |

The accounts are processed in `DemoSuggestions.Emails` order; one account's result does not stop the others. Results
name the email and a text only (FR-030).

## Texts (`SuggestionTexts`)

| Member | Text |
|---|---|
| `MessageTooLong` | The message can have at most 500 characters. |
| `AlreadyWaiting` | This custom habit is already waiting for review. |
| `NotWaiting` | This suggestion is not waiting for review. |
| `ReasonTooLong` | The reason can have at most 500 characters. |
| `Suggested` | Suggested |
| `PublishedInCatalog` | Published in catalog |
| `Accepted` | Accepted |
| `NotAccepted` | Not accepted |

The page texts are in [host.md](host.md#shared-texts).
