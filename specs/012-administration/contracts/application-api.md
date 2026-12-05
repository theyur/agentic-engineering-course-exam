# Contract: Application API of slice 11

The public use cases this slice adds or changes, as the host and the AC tests call them (ADR 0003, ADR 0005). Types
are in [data-model.md](../data-model.md); the decisions in [research.md](../research.md). Every use case is async, takes
the acting user first (where it has one) and a `CancellationToken` last, and returns a result with a named `Outcome`
and the spec's literal `Message` (null on success unless stated). Expected refusals are never exceptions.

Shared texts (`AccountTexts`): `NotSignedIn` "You are not signed in."; new `Deactivated` "This account is
deactivated."; new `SignInDeactivated` "This account is deactivated. Contact the administrators.".

## `FeedbackService` (new, `HT.Application.Feedback`)

Constructor `(IFeedbackStore feedback, IAccountStore accounts, TimeProvider clock)`.

### `SendAsync(ActingUser actingUser, FeedbackTopic? topic, string? message, CancellationToken)` → `FeedbackSendResult`

| # | Check | Outcome | Message |
|---|---|---|---|
| 1 | anonymous visitor, or no stored account | `NotSignedIn` | "You are not signed in." |
| 2 | acting account deactivated | `Deactivated` | "This account is deactivated." |
| 3 | administrator | `NotRegisteredUser` | "Feedback is for registered users." |
| 4 | topic null or not a defined `FeedbackTopic` | `TopicMissing` | "Choose a topic." |
| 5 | message empty or spaces only after trimming | `MessageMissing` | "Enter a message." |
| 6 | message over 1000 characters after trimming | `MessageTooLong` | "The message can have at most 1000 characters." |
| 7 | stored: topic, trimmed message, sender, supplied time, Open | `Sent` | "Thank you, your feedback was sent." |

Reads nothing of the sender but its own account's state and role (FR-003). No use case returns a sender's own feedback
(FR-004).

## `FeedbackReviewService` (new, `HT.Application.Feedback`)

Constructor `(IFeedbackStore feedback, IAccountStore accounts, InstallationTimeZone defaultZone)`.

Every member checks first (FR-015): 1 anonymous or no stored account → `NotSignedIn`; 2 deactivated → `Deactivated`;
3 registered user → `NotAdministrator` "Only administrators can review feedback."; 4 (members with a `FeedbackId`)
unknown identifier → `NotFound` "This feedback does not exist."; then its own checks. Dates use the acting
administrator's stored zone, else the installation's default.

| Member | Own checks and success | Result |
|---|---|---|
| `ListAsync(actingUser, FeedbackFilter filter, string? search, ct)` | filter `Open` is the caller's default; newest first (sent time, then identifier, both descending); search trimmed, ignoring case, in message, topic text or sender email; spaces only ignored. `Found` with `IReadOnlyList<FeedbackItem> Items`. | `FeedbackListResult` |
| `GetAsync(actingUser, FeedbackId id, ct)` | `Found` with `FeedbackDetails`. | `FeedbackReadResult` |
| `ResolveAsync(actingUser, FeedbackId id, ct)` | already Resolved → `AlreadyResolved` "This feedback is already resolved."; else `Resolved` "Feedback resolved.". A lost race maps through the store's outcome. | `FeedbackStateResult` |
| `ReopenAsync(actingUser, FeedbackId id, ct)` | already Open → `AlreadyOpen` "This feedback is already open."; else `Reopened` "Feedback reopened.". | `FeedbackStateResult` |
| `SaveNoteAsync(actingUser, FeedbackId id, string? note, ct)` | step 4 reads the item first (`FindAsync`), so an unknown item wins over a long note (AC-026 row 05); then over 500 characters after trimming → `NoteTooLong` "The note can have at most 500 characters."; empty removes the note; else `Saved` "Note saved." (an item gone between the read and the write → `NotFound`). | `FeedbackNoteResult` |
| `CountOpenAsync(actingUser, ct)` | `Found` with `int Count`, every Open item of the database. | `FeedbackCountResult` |

## `AccountAdministrationService` (new, `HT.Application.Administration`)

Constructor `(IAccountAdministrationStore administration, IAccountStore accounts, TimeProvider clock,
InstallationTimeZone defaultZone)`.

Every member checks first (FR-025): 1 `NotSignedIn`; 2 `Deactivated`; 3 registered user → `NotAdministrator` "Only
administrators can manage accounts."; 4 (deactivate, reactivate) unknown account → `NotFound` "This account does not
exist.".

| Member | Own checks and success | Result |
|---|---|---|
| `ListAsync(actingUser, AccountStateFilter filter, string? search, ct)` | registered users only; `All` is the caller's default; email order; search trimmed, ignoring case, in the email or the shown public display name; spaces only ignored. `Found` with `IReadOnlyList<AccountListEntry> Accounts`. | `AccountListResult` |
| `DeactivateAsync(actingUser, AccountId account, string? reason, ct)` | administrator target → `AdministratorAccount` "Administrator accounts cannot be deactivated."; deactivated → `AlreadyDeactivated` "This account is already deactivated."; reason empty → `ReasonMissing` "Enter a reason."; over 500 → `ReasonTooLong` "The reason can have at most 500 characters."; else `AccountDeactivated` "Account deactivated." with the supplied time and trimmed reason. | `AccountDeactivateResult` |
| `ReactivateAsync(actingUser, AccountId account, ct)` | active (also an administrator) → `AlreadyActive` "This account is already active."; else `Reactivated` "Account reactivated.". | `AccountReactivateResult` |

Note on names: `AccountDeactivateOutcome` has both `Deactivated` (the acting user is deactivated, FR-025 step 2) and
the success. To keep them apart, the success is `AccountDeactivated` and the step-2 refusal `Deactivated`, as in every
other result.

`DeactivateAsync` and `ReactivateAsync` are ADR 0033's named exception: they take a target `AccountId`. Their
results carry no data of the target.

## `DemoAdministrationService` (new operator capability, `HT.Application.Operator`)

`LoadAsync(string? demoPassword, CancellationToken)` → `DemoAdministrationLoadingResult`: the password checks and texts
of slice 1 FR-016 (as `DemoSuggestionService`), else `Loaded` with one `DemoAdministrationAccountResult(Email, Outcome,
Message)` per account, `demo19@example.com` to `demo22@example.com`, "created" or "already exists". No acting user.

## Changed: `AccountService.SignInAsync` (FR-030)

`SignInOutcome` gains `Deactivated` (appended). Order: unknown email, blocked, wrong password → `Failed` "Email or
password is not correct." (counting as before); correct password of a deactivated account → `Deactivated` "This
account is deactivated. Contact the administrators.", `ActingUser` and `PasswordVersion` null, failure count reset;
else `SignedIn`. A deactivation racing the sign-in is settled as research R-04 says.

## Changed: `AccountService.ChangePasswordAsync`

Besides the `Deactivated` refusal below: when the store reports that the change did not apply, the service reads the
acting account again and returns `Deactivated` if it was deactivated meanwhile, else `CurrentPasswordWrong` as today
(research R-02). `AccountStore.ChangePasswordAsync` returns false for Identity's `ConcurrencyFailure`.

## Changed: every use case that takes an acting user (FR-031, ADR 0034)

Each gains the refusal `Deactivated` "This account is deactivated.", checked right after "You are not signed in." (or
first, where it has no such check), before any other read or write. Each outcome enum gains `Deactivated`, appended.

| Service | Use cases | Constructor |
|---|---|---|
| `AccountService` | `GetAccountDetailsAsync`, `ChangePasswordAsync` | unchanged |
| `ProfileService` | `GetTimeZoneAsync`, `ChangeTimeZoneAsync`, `ChangeNameAsync`, `GetProfileAsync`, `GetHomeHeadingAsync` | unchanged |
| `CommunityService` | `GetParticipationAsync`, `SaveParticipationAsync` (the public views take no acting user and are unchanged) | unchanged |
| `CatalogService` | `BrowseAsync(ActingUser, …)`, `GetDetailsAsync(ActingUser, …)` (refused for a deactivated account; the anonymous visitor and the overloads without an acting user unchanged) | + `(ICatalogHabitStore, IGoalStore, TimeProvider, IAccountStore)`; the two earlier kept |
| `CatalogAdministrationService` | `ListAsync`, `GetAsync`, `CreateAsync`, `EditAsync`, `PublishAsync`, both `UnpublishAsync` | + `(ICatalogHabitStore, IGoalStore, IAccountStore)`; earlier kept |
| `CustomHabitService` | `ListAsync`, `GetAsync`, `CreateAsync`, `EditAsync`, `DeleteAsync` | + `(ICustomHabitStore, IGoalStore, IAccountStore)`; earlier kept |
| `GoalService` | `StartNewGoalAsync`, `CreateAsync`, `ListAsync`, `GetAsync`, `GetCalendarAsync` | unchanged |
| `GoalChangeService` | `ChangeSettingsAsync`, `EndAsync`, `GetNewAttemptValuesAsync`, `StartAttemptAsync` | unchanged |
| `RecordingService` | `RecordAsync`, `ChangeRecordAsync`, `DeleteRecordAsync`, `SaveNoteAsync`, `GetRecentNotesAsync`, `GetHistoryAsync`, `GetRecordableAsync` | unchanged |
| `ExcusalService` | `ExcuseAsync`, `RemoveExcusalAsync` | unchanged |
| `PauseService` | `PauseAsync`, `ResumeAsync`, `CancelPauseAsync`, `GetPausesAsync` | unchanged |
| `ReportService` | `GetGoalReportAsync`, `GetGoalsOverviewAsync`, `GetDashboardAsync` | unchanged |
| `AttemptService` | `GetAttemptsAsync`, `GetAttemptAsync`, `GetGoalHistoryAsync` | unchanged |
| `HabitSuggestionService` | `SuggestAsync` | + `(IHabitSuggestionStore, ICustomHabitStore, TimeProvider, IAccountStore)`; earlier kept |
| `SuggestionReviewService` | `ListQueueAsync`, `GetWaitingAsync`, `ApproveAsync`, `SaveAsDraftAsync`, `RejectAsync`, `ListHistoryAsync` | unchanged |

Overloads listed by name include every overload that takes an acting user. The list is the state at planning;
`DeactivatedActingUserTests` (research R-03) enumerates the registered services by reflection, so the test, not this
table, is the authority. `AddHtApplication` registers the four services with their new constructors.
