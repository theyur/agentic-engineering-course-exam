# Research: Suggest for catalog

Phase 0 of [plan.md](plan.md). Each item records a decision, why it was chosen and the alternatives considered. The
product rules come from [spec.md](spec.md), [ADR 0031](../../docs/adr/0031-habit-suggestion-sender.md) (D-1, D-4) and
[ADR 0032](../../docs/adr/0032-demo-suggestion-loading.md) (D-5); D-2, D-3, D-6 and D-7 are in the spec's
Clarifications. Nothing here decides a product question again. No `[NEEDS CLARIFICATION]` remains.

The code facts below were read from the tree at `917fd0e` (slice 9 shipped, slice 10 spec and locked AC committed):

- **Custom habits.** `CustomHabitService(ICustomHabitStore store, IGoalStore goals)` in `HT.Application.Habits`
  lists, reads, creates, edits and deletes, with the acting user first (ADR 0005). Its view is the positional
  `CustomHabitView(HabitId Id, string Name, string? Description, Category Category, Intent Intent, string Icon)` with
  one init property, `GoalCount`. The Domain `CustomHabit(HabitId, AccountId owner, HabitDefinition)` is a sealed
  class. `CustomHabitStore` (internal) deletes in one transaction: a `SELECT … WITH (UPDLOCK, HOLDLOCK)` of the
  owner's row, then a `DELETE … WHERE NOT EXISTS (goals using it)`.
- **Catalog administration.** `CatalogAdministrationService(ICatalogHabitStore, IGoalStore)` creates a Draft through
  `ICatalogHabitStore.CreateAsync(HabitDefinition, SuggestedStartingGoals, ct)` and publishes by a compare-and-swap
  `TrySetStateAsync`. Field checks are `CatalogHabitInputCheck.TryCheck(CatalogHabitInput, out HabitDefinition, out
  SuggestedStartingGoals, out CatalogFieldProblem?)` (internal), which applies slice 2 FR-005 to FR-007 in order with
  their texts and the position. Names are unique through `IX_CatalogHabits_NameKey` on the binary-collated
  `NameKey`; a lost race maps to `NameTaken` through `HabitMapping.IsUniqueIndexViolation` (SQL errors 2601, 2627).
- **Accounts.** The optional name is `HtUser.Name` (`SetAfterSaveBehavior(Ignore)`), the email is `UserName`.
- **Demo.** Seven startup tasks; demo community loading is the seventh (ADR 0029). `DemoAccountWriter` (internal)
  writes one demo account with its facts in one transaction; `CustomHabitStore.InsertAsync` is the internal
  conditional insert that demo loading reuses for custom habits.
- **UI.** `Admin.razor` (`/admin`, `[Authorize]`, Interactive Server) has no Tabs. `CustomHabits.razor` and
  `CustomHabit.razor` are Interactive Server pages; `Profile.razor` is static SSR with `?tab=custom-habits`.
  `Tabs`, `HtDialog`, `Tag`, `DataTable`, `EmptyState`, `TextArea`, `HabitCard`, `HabitFieldsEditor` and
  `SuggestedStartingGoalEditor` exist. `NameForm.Help` is "Only you can see it. Home uses it to greet you.".

## R-01 Storage: one `HabitSuggestions` table

**Decision.** Migration `HabitSuggestions` adds one table (columns in [data-model.md](data-model.md#tables)):

- the copy: `Name`, `Description`, `Category`, `Intent`, `Icon`, stored as the custom habit's columns are;
- `Message nvarchar(500) NULL`, `SentAt datetimeoffset`, `SentOrder bigint` from the new database sequence
  `HabitSuggestionOrder`;
- `OwnerId` (FK to `AspNetUsers`, cascade, as `CustomHabits`), `CustomHabitId uniqueidentifier NULL` (FK to
  `CustomHabits`, `NO ACTION`);
- `State varchar(16)` (`Waiting`, `Published`, `SavedAsDraft`, `Rejected`), `DecidedAt datetimeoffset NULL`,
  `DecidedOrder bigint NULL` from the same sequence, `Reason nvarchar(500) NULL`;
- the unique filtered index `IX_HabitSuggestions_CustomHabitId_Waiting` on `CustomHabitId`
  `WHERE [State] = 'Waiting'`; the indexes `IX_HabitSuggestions_State_SentOrder` (queue) and
  `IX_HabitSuggestions_OwnerId_CustomHabitId` (the owner's states).

A decided suggestion whose custom habit is deleted keeps its row with `CustomHabitId` set to null (FR-005, FR-017).
No catalog habit identifier is stored (FR-014).

**Why.**

- The database settles HP-010's "one waiting suggestion per habit" through the filtered unique index, not a read
  before the write.
- `SentOrder` and `DecidedOrder` give FR-010's and FR-017's "then by the order stored": `SentAt` and `DecidedAt` are
  supplied times and can be equal. One sequence serves both, so every write gets a strictly larger number.
- The decided rows must outlive their custom habit (ADR 0031), so the reference to the custom habit is nullable and
  the store clears it. `NO ACTION` instead of `SET NULL`: SQL Server refuses a second cascade path from
  `AspNetUsers` (via `CustomHabits` and directly), and the store deletes the waiting row and clears the decided ones
  explicitly, in the custom habit's delete transaction (R-04).
- Not storing the catalog habit's identifier is the simplest way to keep FR-014's "no link". The suggester's state
  comes from the suggestion's own `State` (FR-006: "a later edit, publish or unpublish of the catalog habit does not
  change this state"), so nothing needs the link.

**Alternatives considered.**

- *Two tables, a queue and a history.* A decision would move a row between tables; the owner's state read would join
  both. Rejected: one row with a state is simpler and keeps the identifier stable for "not waiting" refusals.
- *Columns on `CustomHabits`.* Fails D-2 (several suggestions over time, decided ones kept after deletion). Rejected.
- *An identity column for the order.* It numbers inserts only; the history needs the order of decisions too.
  Rejected in favour of the sequence.
- *Store `CatalogHabitId`.* Not needed by any read, and a stored link is what FR-014 forbids to expose. Rejected.

## R-02 Domain: the suggestion's values and its state

**Decision.** A new namespace `HT.Domain.Suggestions`:

- `HabitSuggestionId(Guid Value)`, a readonly record struct like `HabitId`; acceptance tests can create one that
  belongs to no suggestion (AC conventions "an unknown identifier").
- `SuggestionMessage` and `RejectReason`, readonly record structs with `MaxLength = 500` and
  `TryCreate(string? text, out T? value, out bool tooLong)`: trimmed at the ends only (line breaks inside kept, Edge
  Cases), empty after trimming means none, more than 500 UTF-16 code units is too long. They follow
  `AccountName.TryCreate`'s shape.
- `HabitSuggestionDecision` enum: `Published`, `SavedAsDraft`, `Rejected`.
- `HabitSuggestionStatus`, a sealed record `(HabitSuggestionStatusKind Kind, string? Reason)` with the kinds
  `Suggested`, `PublishedInCatalog`, `Accepted`, `NotAccepted` (FR-006). `HabitSuggestionStatus.Of(facts)` takes
  every suggestion of one custom habit as a `HabitSuggestionFact` (state, date decided, decision order, reason), in
  any order, and gives `Suggested` when a waiting one exists, otherwise the latest decided one's kind, otherwise
  null. "Latest" is the history's order (`DecidedAt`, then `DecidedOrder`), so the owner's state and the history's
  first entry for that habit always agree. The Domain picks it; the store only passes the facts, so the unit test
  of "latest decision wins" tests the real rule.
- `CustomHabit` gains the init property `HabitSuggestionStatus? Suggestion`. The constructor is unchanged.

**Why.**

- The texts and lengths are Domain rules shared by the use case and demo loading. Trimming at the ends only keeps the
  Edge Case's line breaks.
- FR-006's "latest decision gives the state" and "a waiting one wins" is a pure rule, unit-tested on its own
  (AC-056).
- The state rides on `CustomHabit`, so `ICustomHabitStore` and `CustomHabitService`'s constructor keep their members
  (see R-05, locked AC code).

**Alternatives considered.** *A Domain aggregate `HabitSuggestion` with transition methods.* The only transition is
Waiting → decided, settled in one conditional statement in the store (R-04); an aggregate would add a load-and-save
round trip that HP-010 would then have to guard anyway. Rejected; the store's statement is the transition, and the
Application maps its outcome.

## R-03 Application: two services

**Decision.** A new namespace `HT.Application.Suggestions`
([contracts/application-api.md](contracts/application-api.md)):

- `HabitSuggestionService(IHabitSuggestionStore suggestions, ICustomHabitStore customHabits, TimeProvider clock)`
  with `SuggestAsync(ActingUser, HabitId, string? message, ct)` for registered users (FR-001 to FR-007).
- `SuggestionReviewService(IHabitSuggestionStore suggestions, ICatalogHabitStore catalog, IAccountStore accounts,
  TimeProvider clock, InstallationTimeZone defaultZone)` for
  administrators: `ListQueueAsync`, `GetWaitingAsync`, `ApproveAsync`, `SaveAsDraftAsync`, `RejectAsync`,
  `ListHistoryAsync` (FR-010 to FR-017).
- The port `IHabitSuggestionStore` (public for the AC reference export, fenced to the two services) and
  `SuggestionTexts`.
- `CatalogHabitInputCheck` stays internal and is reused by `SuggestionReviewService`, so Approve and Save as draft
  give exactly slice 2's outcomes, texts and positions (FR-013). The decide outcome enums repeat
  `CatalogHabitCreateOutcome`'s field members by name, and the existing `CatalogFieldProblem.As<TOutcome>()`
  maps them, as it does for create and edit.
- Time: `TimeProvider.GetUtcNow()` once per call; the suggestion's date and the decision's date are that instant.

**Why.** The two audiences have disjoint check orders (FR-007 vs FR-016) and disjoint refusal texts. One service per
audience keeps `UseCaseParameterTests`' acting-user-first rule simple and the port fence exact.

**Alternatives considered.**

- *Add `SuggestAsync` to `CustomHabitService`.* Its constructor would gain the suggestion store and a clock. The
  locked F002 and F004 AC code may construct `CustomHabitService` (it cannot be read), so its constructor stays.
  Rejected.
- *Add the decisions to `CatalogAdministrationService`.* Same constructor risk for F002; and the deciding use cases'
  identifier check (FR-016 step 3) is unrelated to catalog habits. Rejected.

## R-04 Store: conditional statements that settle every race

**Decision.** `HabitSuggestionStore` (internal, `HT.Persistence.Suggestions`) implements `IHabitSuggestionStore`:

- **Suggest** `TrySuggestAsync(owner, customHabit, message, sentAt)`: one transaction. An
  `INSERT INTO HabitSuggestions … SELECT <the custom habit's five columns> FROM CustomHabits WITH (UPDLOCK, HOLDLOCK)
  WHERE Id = @habit AND OwnerId = @owner`, with `NEXT VALUE FOR HabitSuggestionOrder`. The copy is taken by the
  database at the instant of the insert, so a concurrent edit is either fully before or fully after it (FR-001,
  FR-005). Zero rows → `NotFound`; the filtered unique index's violation → `AlreadyWaiting` (HP-010).
- **Delete with the custom habit**: `CustomHabitStore.DeleteAsync` (existing, internal) adds two statements after its
  goal check and before its `DELETE`, in the same transaction and under the same `UPDLOCK, HOLDLOCK` on the custom
  habit: `DELETE FROM HabitSuggestions WHERE CustomHabitId = @id AND State = 'Waiting'` and `UPDATE HabitSuggestions
  SET CustomHabitId = NULL WHERE CustomHabitId = @id`. The goal check moves before them, so a refused delete
  (`UsedByGoals`) leaves the suggestions as they are. A suggest racing a delete serializes on the custom habit row's
  update lock.
- **Decide** `TryDecideAsync(suggestion, command, decidedAt)` (`SuggestionDecisionCommand`: the decision, the definition and suggested starting goals for Published and SavedAsDraft, the reason for Rejected): one transaction.
  1. `SELECT … FROM HabitSuggestions WITH (UPDLOCK, HOLDLOCK) WHERE Id = @id AND State = 'Waiting'`; none →
     `NotWaiting` (rollback).
  2. For Published or SavedAsDraft: insert the catalog habit with its suggested starting goals and the state
     `Published` or `Draft`, through a new internal `CatalogHabitStore.InsertAsync(db, id, definition, goals, state,
     ct)` shared with `CatalogHabitStore.CreateAsync`. A unique-index violation → `NameTaken` (rollback).
  3. `UPDATE HabitSuggestions SET State, DecidedAt, DecidedOrder = NEXT VALUE FOR …, Reason WHERE Id = @id`.
  4. Commit; `Decided`.

  Two decisions at the same moment: the second waits on step 1's update lock and then finds the row decided →
  `NotWaiting`, with no catalog habit (HP-010).
- **Reads** `ListWaitingAsync(ct)`, `FindWaitingAsync(id, ct)` (with the sender) and `ListDecidedAsync(ct)` (with
  the sender). The owner's suggestion states need no port member: `CustomHabitStore.ListAsync` and `FindAsync`
  (internal) fill `CustomHabit.Suggestion` with `HabitSuggestionStatus.Of(facts)` (R-02) from a second query over
  the owner's own suggestions
  (`WHERE OwnerId = @owner`), scoped to the owner like the first.
- **Sender** (FR-010, ADR 0031): `COALESCE(NULLIF(AspNetUsers.Name, ''), AspNetUsers.UserName)` joined on `OwnerId`
  at the read, so a name changed after sending shows the current name (AC-016). The join selects only that one
  value.
- Every write is wrapped like `CustomHabitStore.WriteAsync`: a SQL fault becomes `InvalidOperationException("Saving a
  habit suggestion failed (SQL error N).")`, naming no value (HP-013).

**Why.** Each race of HP-010 is settled by a lock or an index in one transaction; the use case's earlier read only
gives the clean refusal text in the right check order (FR-007, FR-016). That earlier read and the use case's name check
are two separate reads, so a rival decision can store its catalog habit and decide the suggestion between them. When the
name check finds the name taken, the use case therefore reads the suggestion again and reports `NotWaiting` if it is no
longer waiting, `NameTaken` only if it still is (fix of 2026-12-08; the integration race test failed about once in 25
runs before it). The insert-select copies the fields without
the Application ever holding a stale copy.

**Alternatives considered.**

- *Copy the fields in the Application and insert them.* An edit between the read and the insert would send the old
  fields with the new name check passing; and a delete between them would leave an orphan waiting suggestion.
  Rejected.
- *Optimistic concurrency with a rowversion on the suggestion.* Works for decide, but the catalog habit insert must
  still be rolled back on a lost race, so the transaction and lock are needed anyway. Rejected as two mechanisms.
- *A `SuggestionStatus` column on `CustomHabits`.* Duplicates `HabitSuggestions.State` and must be kept in step on
  every decision. Rejected.

## R-05 Locked AC code of F001 to F010 stays compiling

**Decision.** Only compile-safe changes to existing public types:

- `CustomHabit` gains the init property `Suggestion`; `CustomHabitView` gains the init property
  `HabitSuggestionStatusView? Suggestion` (Kind and the texts "Suggested", "Published in catalog", "Accepted", "Not
  accepted", and `Reason`). `CustomHabitService` fills it in `ListAsync` and `GetAsync`.
- No existing port gains a member, no existing constructor or method signature changes, no positional record gains
  a parameter.
- `ICatalogHabitStore` stays as it is: the catalog habit insert of a decision runs inside `HabitSuggestionStore`'s
  transaction through the internal `CatalogHabitStore.InsertAsync`.

**Why.** The locked AC code may construct services and implement ports; it may not be read (CLAUDE.md). Slice 9
followed the same rule.

**Alternatives considered.** *A new member `ICustomHabitStore.ListSuggestionStatesAsync`.* Breaks any implementer
in the locked AC code or the shared fakes. Rejected.

## R-06 Check order and outcomes

**Decision.** As FR-007 and FR-016, before any write:

- `SuggestAsync`: signed in → registered user (`CustomHabitTexts.NotForAdministrators`) →
  `ICustomHabitStore.FindAsync(owner, id)` (`CustomHabitTexts.NotFound`) → `SuggestionMessage.TryCreate`
  (`SuggestionTexts.MessageTooLong`) → `TrySuggestAsync` (`NotFound` if the habit vanished in between;
  `AlreadyWaiting` → `SuggestionTexts.AlreadyWaiting`).
- Review use cases: signed in → administrator (`CatalogTexts.NotAdministrator`) → `FindWaitingAsync(id)`
  (`SuggestionTexts.NotWaiting`) → Reject: `RejectReason.TryCreate` (`SuggestionTexts.ReasonTooLong`); Approve and
  Save as draft: `CatalogHabitInputCheck.TryCheck`, then `ICatalogHabitStore.NameKeyExistsAsync(key, null)`
  (`CatalogTexts.NameTaken`) → `TryDecideAsync` (`NotWaiting` or `NameTaken` again for a lost race).
- `ListQueueAsync` and `ListHistoryAsync` check steps 1 and 2 only.

A refusal changes nothing and returns no data.

**Why.** The spec fixes the order; AC-011 and AC-040 discriminate it.

**Alternatives considered.** None: the order is a requirement.

## R-07 Privacy: what the review use cases return

**Decision.**

- `SuggestionQueueEntry(HabitSuggestionId Id, string Name, string? Description, Category Category, Intent Intent,
  string Icon, string? Message, DateTimeOffset SentAt, DateOnly SentOn)`; `WaitingSuggestion` is the same plus
  `string Sender`; `DecidedSuggestion` is `WaitingSuggestion`'s members plus `HabitSuggestionDecision Decision`,
  `string DecisionText`, `DateTimeOffset DecidedAt`, `DateOnly DecidedOn` and `string? Reason` (data-model.md is
  the member list the reflection test pins). The store returns `HabitSuggestionRecord`s with the instants only;
  `SuggestionReviewService` maps them and sets `SentOn` and `DecidedOn` (R-11). None has a member for the custom habit's or the account's identifier, a goal, record, note,
  figure, community state or "goals use it" (FR-001, FR-010, FR-022, ADR 0031).
- The store's reads select only these columns; the custom habit and the account are reached only through the
  sender's one value.
- The new catalog habit is an ordinary `CatalogHabit`; no catalog read changes (FR-014, FR-020). A waiting or
  rejected suggestion never becomes a `CatalogHabits` row, so no catalog result can contain it.
- `HabitSuggestionStatusView` is only on the owner's own `CustomHabitView`; no other use case returns a state,
  message or reason (FR-021).

**Why.** ADR 0031's exception is exactly these values; types without the members make a leak impossible to write by
accident, and a reflection test pins their members (R-10).

## R-08 Constitution III deviation (ADR 0031)

**Decision.** The six review use cases read across senders and look a suggestion up by its identifier for the acting
administrator. Their negative tests are a registered user and an anonymous visitor (FR-016, FR-017) plus tests that
no other private datum is returned (FR-022); they have no administrator-negative test for the exception, by design.
`SuggestAsync` keeps all three negatives (administrator, another user's habit, anonymous; SC-003). The port's
cross-owner reads (`ListWaitingAsync`, `FindWaitingAsync`, `ListDecidedAsync`, `TryDecideAsync`) are allowed their
missing owner in `UseCaseParameterTests` as the named exception of ADR 0031, as `ReadParticipantsAsync` is for
ADR 0030. Recorded in plan.md's Constitution Check and Complexity Tracking.

**Why.** The owner's D-1 and D-4 answers; ADR 0031 records the scope and asks the plan to list it.

## R-09 Demo suggestion loading (ADR 0032, FR-030)

**Decision.**

- `DemoSuggestions` (static, `HT.Application.Operator`): `FirstEmail = "demo16@example.com"`, `Emails`, and
  `For(DateTimeOffset runTime)` giving three `DemoSuggesterAccount(string Email, string? Name,
  IReadOnlyList<DemoSuggestedHabit> Habits)`; the name reaches the store only inside the account's
  `DemoAccountProfile`, as for slice 4's demo accounts, each habit a `HabitDefinition` with a `DemoSuggestion(sentAt,
  SuggestionMessage?, HabitSuggestionDecision? decision, DateTimeOffset? decidedAt, RejectReason? reason)`, from
  FR-030's table; "T − k days" is `runTime.AddDays(-k)`. Smoke-check members give the expected Tags, senders and
  decisions (HP-009).
- `DemoSuggestionService(IDemoSuggestionStore, IAccountStore, TimeProvider, InstallationTimeZone)` with
  `LoadAsync(string? demoPassword, ct)`, the same contract as `DemoCommunityService`: password checks first;
  `FindByEmailAsync` → "already exists" (nothing read); otherwise the store.
- `IDemoSuggestionStore.CreateDemoSuggesterAsync(Email, string password, DemoAccountProfile profile,
  IReadOnlyList<DemoSuggestedHabit> habits, ct)` → `CreateDemoSuggesterOutcome {Created, EmailTaken,
  CatalogHabitNameTaken}`. `DemoSuggestionStore` (internal) over a new `DemoAccountWriter.CreateSuggesterAsync`: one
  transaction with the account, its custom habits (`CustomHabitStore.InsertAsync`), the catalog habits of its
  Published and SavedAsDraft suggestions (each name key checked under `UPDLOCK, HOLDLOCK`, then
  `CatalogHabitStore.InsertAsync`; a taken name or the index violation rolls everything back →
  `CatalogHabitNameTaken`) and its suggestion rows, written directly with the given dates and states.
- Results: "created", "demo custom habits added", "demo suggestions added" (new
  `OperatorTexts.DemoSuggestionsAdded`) for each created account; "already exists"; "catalog habit name already
  taken" (new `OperatorTexts.DemoCatalogHabitNameTaken`). They name the email and a text only.

**Why.** ADR 0032 and ADR 0013: the task creates its accounts and their private data as one unit and reads nothing.
The demo dates are relative to the run time, so the daily refresh keeps them fresh.

**Alternatives considered.** *Go through `HabitSuggestionService` and `SuggestionReviewService`.* Needs a signed-in
demo user and an administrator, and the dates would all be "now". Rejected; facts are stored directly, as every demo
task does.

## R-10 Tests

- **Unit** (`HT.UnitTests`): `SuggestionMessage` and `RejectReason` at 500 and 501 code units, blank, trimmed, line
  breaks kept; `HabitSuggestionStatus.Of` (none, waiting wins, latest decision wins, reason only for Rejected);
  `HabitSuggestionService` and `SuggestionReviewService` over `FakeHabitSuggestionStore`, `FakeCustomHabitStore` and
  `FakeCatalogHabitStore`: every outcome, the check orders of FR-007 and FR-016, the field outcomes and positions
  reused from slice 2; `DemoSuggestions.For` and `DemoSuggestionService` outcomes. Stryker over the new Domain and
  Application code (ADR 0022).
- **Integration** (`HT.IntegrationTests/Suggestions`, SQL Server): migration on a slice 9 database with demo data;
  suggest, queue order with equal `SentAt`, the sender after a rename and without a name, history order with equal
  `DecidedAt`; edit after sending; delete while waiting (row gone), delete after a decision (row kept, habit
  reference cleared), delete refused by goals (suggestions unchanged); the three decisions with the catalog habit's
  state; FR-014 (the goal stays on the custom habit, community figures unchanged); HP-010's two races, each with two
  calls started together on separate contexts; the result types' columns against FR-022 (a seeded goal, record,
  note and community name appear in no result); log capture for HP-013; demo suggestion loading (fresh, again, an
  existing account, a taken catalog name).
- **Architecture**: `IHabitSuggestionStore` fenced to the two services and kept from every HT.Ui type;
  `IDemoSuggestionStore` fenced to `DemoSuggestionService`; `DemoSuggestionService` in the operator-services rule;
  `HabitSuggestionStore` and `DemoSuggestionStore` in the internal-store rule; the new public types in
  `PublicSurfaceTests`; `HabitSuggestionService` and `SuggestionReviewService` in `UseCaseParameterTests`; the new
  namespaces under `ClockReadTests`; a reflection test that the three review view records
  (`SuggestionQueueEntry`, `WaitingSuggestion`, `DecidedSuggestion`) have exactly their listed members (R-07).
- **UI** (bUnit, host): the SuggestDialog (focus, Esc, ×, refusal under the field), the Tags on the three custom-habit
  surfaces, the Admin Tabs, `/admin/suggestions` (queue order, highlighted entry, review form, Reject dialog,
  Decided table, both empty states), authorization of the routes, `NameForm.Help`, the Privacy page cards, SC-001
  and SC-002 action counts, the startup lines and smoke check 11.
- **Acceptance**: F011's 60 scenarios through the AC workflow (ADR 0003).

## R-11 Pages

**Decision.**

- The SuggestDialog is one `SuggestDialog.razor` (Components/Suggestions) over `HtDialog` and `TextArea`, used by the
  Interactive Server pages `/custom-habits` and `/custom-habits/{id}`. The Profile's static "Custom habits" tab shows
  the Tag and a "Suggest for catalog" link to `/custom-habits/{id}?suggest=1`, which opens the dialog on the edit
  page; the static page gets no island of its own.
- `SuggestionStateTag.razor` renders the Tag with its word and the reason under "Not accepted" (HP-001).
- `Admin.razor` gains `AdminTabs.razor` (link Tabs "Catalog" with the catalog count, "Suggestions" with the waiting
  count). `AdminSuggestions.razor` (`/admin/suggestions`, Interactive Server, `[Authorize]`, the use case refuses a
  registered user as `/admin` does) holds the queue (`ht-select-row`), the review form (`HabitFieldsEditor` with the
  icon picker and `SuggestedStartingGoalEditor` with 0 to 5 entries, as `CatalogHabitForm`), the independence
  statement, the three actions, `RejectDialog.razor`, and the "Decided" `DataTable`.
- Texts come from `SuggestionTexts` (pages build none). The name help stays where it is, the existing UI constant
  `NameForm.Help`, which changes its text (HP-011); the Privacy page's lines stay in the page, as its other lines are.
- Dates on the Suggestions page follow the rule every date of the app already follows: the reading account's own
  time zone (slice 4 FR-024 and FR-025: every account, the configured administrator included, has a zone;
  ADR 0016; `ProfileService`, `GoalService` and `ReportService` use `ZoneOf(account.StoredTimeZone)`, the stored
  zone or the installation's default). `SuggestionReviewService` reads the acting administrator's own account
  through `IAccountStore` and sets the views' `SentOn` and `DecidedOn` with `NamedTimeZone.DateAt(instant)`. The page
  shows them with the existing `DateTexts.DayMonth(DateOnly)` ("29 Oct"), the app's one date formatter. No new
  time-zone rule is made, so nothing goes to the spec or an ADR; the AC compare the instants, not the shown dates.

**Why.** Reuses the slice 2 editors so the review form has exactly the catalog form's rules (D-7), and keeps the
Profile page static as slice 9 left it.

**Alternatives considered.** *An interactive island for the dialog on the Profile tab.* A second copy of the dialog's
host logic for one link. Rejected; the link to the edit page is one action more but the Profile is not one of SC-001's
surfaces ("from My custom habits").

## R-12 Smoke check 11

**Decision.** Check 11 `demo suggestions demo16@example.com`, in three parts as HP-009 lists. A new
`PageReader.ReadSuggestionTags(html)` reads `(habit name, Tag word, reason)` from "My custom habits", and
`ReadSuggestionQueue` and `ReadTableText(html, "Decided")` read `/admin/suggestions`. The dates are checked as
relative dates, because the tool does not know the run time T: the queue's "suggested" dates are one day apart in
order, and each Decided row's Decided date is one day after its Sent date, with the rows two days apart (FR-030's
T − 6/5, T − 8/7, T − 10/9). Dates are parsed from `DateTexts.DayMonth`'s form; a step across New Year is counted
as one year forward. Expected values come from
`DemoSuggestions`' smoke-check members and `SuggestionTexts`. `SmokeCheckCoverage` gains an entry per data parameter
of `IDemoSuggestionStore.CreateDemoSuggesterAsync` (`email`, `password`, `profile`, `habits`; the account name is inside `profile`), and
`CoverageTests.Ports` gains the port. Failure reasons name no habit, message, reason or account name.
