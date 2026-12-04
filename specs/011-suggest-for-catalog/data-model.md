# Data model: Suggest for catalog

Phase 1 of [plan.md](plan.md). Tables, Domain types and Application types this slice adds or changes, with their
validation rules and state transitions. Decisions are in [research.md](research.md). The public API is in
[contracts/application-api.md](contracts/application-api.md). The existing constructors, method signatures,
positional records and port members of slices 1 to 9 stay as they are (research R-05). This slice adds new types,
two init properties and one table.

## Tables

Migration `HabitSuggestions`.

### Sequence `HabitSuggestionOrder`

`bigint`, start 1, increment 1. Gives `SentOrder` at insert and `DecidedOrder` at the decision, so every stored
suggestion and every stored decision has a strictly larger number than the ones before (research R-01).

### Table `HabitSuggestions`

| Column | Type | Notes |
|---|---|---|
| `Id` | `uniqueidentifier` PK, `ValueGeneratedNever` | `HabitSuggestionId`. |
| `OwnerId` | `uniqueidentifier` NOT NULL, FK → `AspNetUsers.Id`, cascade | The sender. Read only for the owner's states and the sender's one value. |
| `CustomHabitId` | `uniqueidentifier` NULL, FK → `CustomHabits.Id`, `NO ACTION` | Set at insert; cleared by the custom habit's delete for decided rows (FR-005). Never returned by a review use case. |
| `Name` | `nvarchar(60)` NOT NULL | Copied (FR-001), as `CustomHabits.Name`. |
| `Description` | `nvarchar(500)` NULL | Copied. |
| `Category` | `varchar(16)` NOT NULL | Copied, enum as string. |
| `Intent` | `varchar(16)` NOT NULL | Copied. |
| `Icon` | `varchar(32)` NOT NULL | Copied, as `CustomHabits.Icon`. |
| `Message` | `nvarchar(500)` NULL | Trimmed; null for none (FR-002). |
| `SentAt` | `datetimeoffset` NOT NULL | The supplied time of sending. |
| `SentOrder` | `bigint` NOT NULL | `NEXT VALUE FOR HabitSuggestionOrder`. |
| `State` | `varchar(16)` NOT NULL | `Waiting`, `Published`, `SavedAsDraft`, `Rejected`. |
| `DecidedAt` | `datetimeoffset` NULL | Set exactly when `State` is not `Waiting`. |
| `DecidedOrder` | `bigint` NULL | Set with `DecidedAt`. |
| `Reason` | `nvarchar(500)` NULL | Trimmed; only for `Rejected` (FR-012). |

Indexes:

- `IX_HabitSuggestions_CustomHabitId_Waiting`: unique on `CustomHabitId`, filtered `WHERE [State] = 'Waiting'` (FR-003,
  HP-010).
- `IX_HabitSuggestions_State_SentOrder` on `(State, SentOrder)` (the queue).
- `IX_HabitSuggestions_OwnerId_CustomHabitId` on `(OwnerId, CustomHabitId)` (the owner's states).

The column types of the copy match `CustomHabits` exactly (read from `HtDbContext` in the build), so a copy always
fits. The mapping checks on read that `DecidedAt`, `DecidedOrder` and `State` agree and that `Reason` is set only for
`Rejected`; a row that fails is a fault whose message names no value.

`Down` drops the table and the sequence; it loses every suggestion, so it is valid only before anyone suggests.

### Existing tables

- `CatalogHabits`: unchanged. Approve inserts a `Published` row, Save as draft a `Draft` row, with their suggested
  starting goals in `CatalogHabitSuggestedStartingGoals`, through the shared internal `CatalogHabitStore.InsertAsync`.
- `CustomHabits`: unchanged. Its delete transaction gains the two suggestion statements (research R-04).

## State transitions

```text
            Suggest (no waiting one for the habit)
 (none) ───────────────────────────────────────► Waiting
                                                   │  Approve and publish ─► Published   (+ Published catalog habit)
                                                   │  Save as draft      ─► SavedAsDraft (+ Draft catalog habit)
                                                   │  Reject             ─► Rejected
                                                   └─ custom habit deleted ─► row deleted (never in the history)
 Published / SavedAsDraft / Rejected: final. Custom habit deleted → CustomHabitId set to null, row kept.
```

A habit with no waiting suggestion may be suggested again; that inserts a new `Waiting` row (FR-003).

## Domain: `HT.Domain.Suggestions` (new namespace)

### `HabitSuggestionId` (readonly record struct)

`HabitSuggestionId(Guid Value)`. The store creates the identifier at insert, as `CustomHabitStore` does for custom
habits; acceptance tests may build one that belongs to no suggestion.

### `SuggestionMessage` and `RejectReason` (readonly record structs)

- `const int MaxLength = 500`; `string Value`.
- `static bool TryCreate(string? text, out T? value, out bool tooLong)`: `text?.Trim()`; empty or null → `true` with
  `value` null; more than 500 UTF-16 code units → `false` with `tooLong` true; otherwise `true` with the trimmed text.
  Line breaks inside the text are kept (Edge Cases).

### `HabitSuggestionDecision` (enum)

`Published`, `SavedAsDraft`, `Rejected`.

### `HabitSuggestionStatusKind` (enum)

`Suggested`, `PublishedInCatalog`, `Accepted`, `NotAccepted`.

### `HabitSuggestionStatus` (sealed record)

- `HabitSuggestionStatus(HabitSuggestionStatusKind Kind, string? Reason)`; `Reason` only for `NotAccepted`.
- `static HabitSuggestionStatus? Of(IReadOnlyList<HabitSuggestionFact> suggestions)`: all suggestions of one custom
  habit, in any order. A `Waiting` one → `Suggested`; else the latest decided one → `PublishedInCatalog`, `Accepted`
  or `NotAccepted` with its reason; an empty list → null (FR-006, AC-056). "Latest" is the same order as the
  history's: `DecidedAt`, then `DecidedOrder` (both largest wins). The Domain picks it; the store passes every fact
  unsorted.

### `HabitSuggestionFact` (readonly record struct)

`HabitSuggestionFact(HabitSuggestionState State, DateTimeOffset? DecidedAt, long? DecidedOrder, string? Reason)`.
`HabitSuggestionState` (enum): `Waiting`, `Published`, `SavedAsDraft`, `Rejected`, the stored states. The
constructor throws for a decided fact without `DecidedAt` and `DecidedOrder`, or a reason on a state other than
`Rejected`.

### `CustomHabit` (existing, `HT.Domain.Habits`)

Gains `public HabitSuggestionStatus? Suggestion { get; init; }`. The constructor is unchanged; `CustomHabitStore`'s
reads set it.

## Application: `HT.Application.Suggestions` (new namespace)

Signatures and outcomes are in [contracts/application-api.md](contracts/application-api.md).

### Views

| Type | Members |
|---|---|
| `SuggestionQueueEntry` (sealed record) | `HabitSuggestionId Id`, `string Name`, `string? Description`, `Category Category`, `Intent Intent`, `string Icon`, `string? Message`, `DateTimeOffset SentAt`, `DateOnly SentOn` |
| `WaitingSuggestion` (sealed record) | the same, plus `string Sender` |
| `DecidedSuggestion` (sealed record) | `HabitSuggestionId Id`, the five fields, `string Sender`, `string? Message`, `DateTimeOffset SentAt`, `DateOnly SentOn`, `HabitSuggestionDecision Decision`, `string DecisionText`, `DateTimeOffset DecidedAt`, `DateOnly DecidedOn`, `string? Reason` |

| `HabitSuggestionStatusView` (sealed record, `HT.Application.Habits`) | `HabitSuggestionStatusKind Kind`, `string Text` ("Suggested", "Published in catalog", "Accepted", "Not accepted"), `string? Reason` |

`SentOn` and `DecidedOn` are the dates of the instants in the acting administrator's own time zone (its stored zone,
or the installation's default), the rule every date of the app follows (slice 4 FR-024, ADR 0016; research R-11).
`SuggestionReviewService` sets them when it maps the store's `HabitSuggestionRecord`s (below), which carry only the
instants. The first three types are "the review view records" whose members the reflection test pins (research
R-07, R-10).

No view has a member for a custom habit or account identifier, a goal, record, note, figure, community state or
"goals use it" (FR-022, research R-07).

### `CustomHabitView` (existing, `HT.Application.Habits`)

Gains `public HabitSuggestionStatusView? Suggestion { get; init; }`, filled by `ListAsync` and `GetAsync` from
`CustomHabit.Suggestion` (FR-006).

### Store contract types

| Type | Members |
|---|---|
| `HabitSuggestionRecord` (sealed record) | What the port's reads return: `HabitSuggestionId Id`, `string Name`, `string? Description`, `Category Category`, `Intent Intent`, `string Icon`, `string? Message`, `DateTimeOffset SentAt`, `string? Sender` (null from `ListWaitingAsync`), `HabitSuggestionState State`, `DateTimeOffset? DecidedAt`, `string? Reason`. No identifier of a custom habit or account. |
| `SuggestWriteOutcome` (enum) | `Sent`, `NotFound`, `AlreadyWaiting` (the store's; the use case's `SuggestOutcome` is below) |
| `DecideOutcome` (enum) | `Decided`, `NotWaiting`, `NameTaken` |
| `DecideResult` (sealed record) | `DecideOutcome Outcome`, `HabitId? CatalogHabit` (set for a Published or SavedAsDraft decision) |
| `SuggestionDecisionCommand` (sealed record) | `HabitSuggestionDecision Decision`, `HabitDefinition? Definition`, `SuggestedStartingGoals? SuggestedStartingGoals`, `RejectReason? Reason` — the definition and goals for Published and SavedAsDraft only, the reason for Rejected only. A private constructor and get-only members; built only by the static factories `Publish(HabitDefinition, SuggestedStartingGoals)`, `SaveAsDraft(HabitDefinition, SuggestedStartingGoals)` and `Reject(RejectReason?)`, so an inconsistent command cannot be written (T019) |


### Results (ADR 0005)

Each is a sealed class with `Outcome` and `Message`, internal static factories, and the data only on success, as
`CustomHabitResults` are. Outcomes and texts: [contracts/application-api.md](contracts/application-api.md).

| Result | Outcome enum | Data on success |
|---|---|---|
| `SuggestResult` | `SuggestOutcome {NotSignedIn, NotForAdministrators, NotFound, MessageTooLong, AlreadyWaiting, Sent}` | none |
| `SuggestionQueueResult` | `SuggestionQueueOutcome {NotSignedIn, NotAdministrator, Found}` | `IReadOnlyList<SuggestionQueueEntry> Entries`, `int Count` |
| `WaitingSuggestionResult` | `WaitingSuggestionOutcome {NotSignedIn, NotAdministrator, NotWaiting, Found}` | `WaitingSuggestion? Suggestion` |
| `SuggestionDecisionResult` | `SuggestionDecisionOutcome {NotSignedIn, NotAdministrator, NotWaiting, <slice 2's field outcomes>, NameTaken, Published, SavedAsDraft}` | `HabitId? CatalogHabitId`; `int? Position` on a suggested starting goal refusal |
| `SuggestionRejectResult` | `SuggestionRejectOutcome {NotSignedIn, NotAdministrator, NotWaiting, ReasonTooLong, Rejected}` | none |
| `SuggestionHistoryResult` | `SuggestionHistoryOutcome {NotSignedIn, NotAdministrator, Found}` | `IReadOnlyList<DecidedSuggestion> Entries` |

The outcome enums have exactly these names (T030). `SuggestionQueueResult.Count` is `Entries.Count`; a refusal has
empty `Entries` and so 0. `SuggestionDecisionResult` has `Published(HabitId)` and `SavedAsDraft(HabitId)` factories
and a `Refused(outcome, message, position)`. The views are in `SuggestionViews.cs`, the results in
`SuggestionResults.cs`.

### `SuggestionTexts` (public static class, `HT.Application.Suggestions`)

The one source of the slice's texts (T028, research R-06). Its members and their texts are listed in
[contracts/host.md](contracts/host.md#shared-texts).

## Application: `HT.Application.Operator` (demo suggestion loading)

| Type | Members |
|---|---|
| `DemoSuggestions` (static) | `FirstEmail = "demo16@example.com"`, `Emails`, `For(DateTimeOffset runTime)` → 3 `DemoSuggesterAccount`; smoke-check members `ExpectedTags`, `ExpectedQueue`, `ExpectedDecided` |
| `DemoSuggesterAccount` (sealed record) | `string Email`, `string? Name` (put into the account's `DemoAccountProfile`, the only way it reaches the store), `IReadOnlyList<DemoSuggestedHabit> Habits` |
| `DemoSuggestedHabit` (sealed record) | `HabitDefinition Habit`, `DemoSuggestion Suggestion` |
| `DemoSuggestion` (sealed record) | `DateTimeOffset SentAt`, `SuggestionMessage? Message`, `HabitSuggestionDecision? Decision`, `DateTimeOffset? DecidedAt`, `RejectReason? Reason` |
| `CreateDemoSuggesterOutcome` (enum) | `Created`, `EmailTaken`, `CatalogHabitNameTaken` |
| `DemoSuggestionLoadingResult` | `Outcome` (`DemoSuggestionLoadingOutcome {NoPassword, PasswordRuleNotMet, Loaded}`), `Message`, `Accounts` |
| `DemoSuggestionAccountResult` | `Email`, `Outcome` (`DemoSuggestionAccountOutcome {Created, AlreadyExists, CatalogHabitNameTaken}`), `Message`, `CustomHabitsMessage`, `SuggestionsMessage` |

`DemoSuggestions.For(T)` gives FR-030's table exactly: the habits with their category, intent, icon and description;
the sent and decided instants `T.AddDays(-k)`; the messages and the reason. A Published or SavedAsDraft demo
suggestion creates its catalog habit with the custom habit's fields unchanged and no suggested starting goal.

`OperatorTexts` gains `DemoSuggestionsAdded = "demo suggestions added"` and
`DemoCatalogHabitNameTaken = "catalog habit name already taken"`.

Settled in T065 and T066 (the shapes the table leaves open):

- `DemoSuggestions.ExpectedTags`: `IReadOnlyDictionary<string, IReadOnlyList<(string Habit, string Tag, string? Reason)>>`,
  keyed by demo email, each account's habits in creation order, the Tag a word of `SuggestionTexts`.
- `DemoSuggestions.ExpectedQueue`: `IReadOnlyList<(string Habit, string Sender, string? Message)>`, oldest first; the
  sender is the account name or else the email ("Demo Ivo", `demo17@example.com`, "Demo Hana").
- `DemoSuggestions.ExpectedDecided`: `IReadOnlyList<(string Habit, string Decision, string? Reason)>`, latest decision
  first, the decision a word of `SuggestionTexts`.
- `DemoSuggestion`'s constructor throws for a decision without `DecidedAt` or the reverse, a `DecidedAt` before `SentAt`,
  and a reason on a decision other than `Rejected`; `DemoSuggestedHabit` and `DemoSuggesterAccount` refuse null parts
  and a blank email.
- `DemoSuggestionAccountResult.CustomHabitsMessage` and `SuggestionsMessage` are `string?`: "demo custom habits added"
  and "demo suggestions added" for `Created`, null otherwise.
- `DemoSuggestionStore` writes each account's `SentOrder` and `DecidedOrder` from the sequence in the order of that
  account's instants (a sending before a decision at the same instant); each account is its own transaction, in
  `DemoSuggestions.Emails` order.
