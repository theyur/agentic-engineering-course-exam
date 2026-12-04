# Critic pass 1: plan for 011-suggest-for-catalog

**Verdict**: REVISE
**Date**: 2026-12-04
**Reviewed**: plan.md, research.md, data-model.md, quickstart.md, contracts/application-api.md, contracts/host.md

## Notes

### MAJOR-1: A registered user on `/admin/suggestions` is given a text refusal page, not the existing Not found page
- **Where**: contracts/host.md "Routes (HP-006)", row `/admin/suggestions` (line 15): "a registered user gets the existing refusal page ("Only administrators can manage the catalog.")"; quickstart.md section 3, table row `/admin/suggestions` | `demo1@example.com` | "Only administrators can manage the catalog." (line 73).
- **Against**: spec HP-006 ("a registered user on the admin address gets the existing refusal page"); slice 2 spec lines 439 and 710 ("a registered user sees the Not found page"); `src/HT.Ui/Components/Pages/Admin.razor` lines 123-133 and its header comment ("A registered user gets the Not found page"), which call `Navigation.NotFound()` on any outcome other than `Found`; `AdminCatalogHabit.razor` lines 76, 88, 135 do the same; research R-11 ("the use case refuses a registered user as `/admin` does").
- **Reasoning**: The existing admin refusal page is the Not found page. No admin page shows the use case's text. host.md and quickstart both commit to showing "Only administrators can manage the catalog." on the page. That contradicts the shipped behaviour that HP-006 points to, and it contradicts R-11 in the same plan. A host test written from host.md, or a manual check run from the quickstart, would expect a page that `/admin` does not have. `/admin` and `/admin/suggestions` would then refuse the same user in two different ways. "Spec discrepancies" does not record this as a reading of HP-006.

### MAJOR-2: The startup log lines in host.md do not follow the format the earlier demo tasks use, though HP-008 requires it
- **Where**: contracts/host.md "Startup task (HP-008)" (lines 80-94). The section says the step is "logged as demo community loading is", then gives `Demo suggestion loading: loaded`, `Demo demo16@example.com: created`, `Demo demo16@example.com: demo custom habits added` and `Demo demo16@example.com: demo suggestions added`.
- **Against**: spec HP-008 ("log its results as the earlier demo tasks' are"); ADR 0032 "Results and checks" ("Logged as demo community loading's are"); `src/HT.Ui/Operator/StartupTasks.cs` lines 60-81 and 283-313; docs/operations/hosted-demo.md lines 264-267.
  - The templates are `Demo account {Email}: {Result}`, `Demo custom habits {Email}: {Result}`, `Demo goals {Email}: {Result}` and `Demo records {Email}: {Result}`.
  - The task's own line (`Demo community loading: {Result}`) is written only for a refusal. A `Loaded` result writes no summary line, because `DemoCommunityLoadingResult.Message` is null for `Loaded`.
  - `OperatorTexts` has no "loaded" text.
- **Reasoning**: The sample lines would add a summary line that no earlier task writes. They also drop the `account` / `custom habits` words from the per-email templates. `StartupLogTests` and `StartupTasksDemoTests` compare the "Demo " lines exactly (plan Work order step 5), and the hosted-demo runbook documents the format. Implementing the contract as written would therefore break HP-008 and fix that format into the tests and the docs. The section also contradicts itself: it says "as demo community loading is" and then gives lines that demo community loading never writes.

### MINOR-1: The type inventory is inconsistent: `SuggestOutcome` is defined twice, one type is unused, and the result types are missing
- **Where**:
  - data-model.md "Store contract types" (line 130) defines `SuggestOutcome` as `Sent, NotFound, AlreadyWaiting`. contracts/application-api.md line 31 defines `SuggestOutcome` as `NotSignedIn, NotForAdministrators, NotFound, MessageTooLong, AlreadyWaiting, Sent`. Both are in `HT.Application.Suggestions`, and the port's `TrySuggestAsync` returns `Task<SuggestOutcome>` (application-api.md line 134).
  - data-model.md line 134 defines `HabitSuggestionQueue` (`Entries`, `Count`) as a store contract type. The port's `ListWaitingAsync` returns `IReadOnlyList<SuggestionQueueEntry>`, and the use case returns `SuggestionQueueResult`.
  - research R-10 (line 302) and R-07 refer to "the four review result records", but R-07 and data-model "Views" list three review records, plus `HabitSuggestionStatusView`, which is not a review result.
- **Against**: data-model.md's own scope ("Tables, Domain types and Application types this slice adds"); the consistency of the public port, which is part of the AC reference export.
- **Reasoning**: Two enums with the same name in one namespace cannot both exist, so the port's return type is ambiguous. One version would expose use-case outcomes such as `NotSignedIn` and `MessageTooLong` on the store. `HabitSuggestionQueue` is used by nothing. The six use-case result types and their members (`Entries`, `Count`, `Suggestion`, `Position`, `CatalogHabitId`) and the outcome enums of the queue, waiting-read and history use cases (`SuggestResult`, `SuggestionQueueResult`, `WaitingSuggestionResult`, `SuggestionDecisionResult`, `SuggestionRejectResult`, `SuggestionHistoryResult`) appear only scattered in the contract, never in the data model. It is also unclear which types the pinning reflection test covers.

### MINOR-2: The "latest decision" part of FR-006 sits in Persistence, and "latest" is defined differently from the history order
- **Where**:
  - research R-02 (lines 83-86, 92-94): `HabitSuggestionStatus.Of(waiting, latest decided)` "is a pure rule, unit-tested on its own (AC-056)".
  - data-model.md lines 96-98 give the signature `Of(bool hasWaiting, HabitSuggestionDecision? latestDecision, string? latestReason)`, with the latest chosen "by `DecidedOrder`".
  - research R-04 "Reads" (lines 158-161): the store fills the state from its own query.
  - research R-10 (line 285): a unit test of `Of` for "latest decision wins".
  - application-api.md `ListHistoryAsync` orders by `DecidedAt`, then `DecidedOrder`.
- **Against**: CLAUDE.md layer rules ("`HT.Persistence` implements contracts defined inward; no business rules or workflow decisions"); spec FR-006 and FR-017.
- **Reasoning**: With the data-model signature, the store chooses the latest decided suggestion in SQL, and Domain only maps a choice that has already been made. A unit test of `Of` therefore cannot show "latest decision wins", and Stryker over Domain never sees that selection. R-02 and data-model also give different signatures for `Of` (two values vs. three), and the reason is a `string?` rather than the plan's own `RejectReason`. "Latest" means `DecidedOrder` only for the owner's state but `DecidedAt`, then `DecidedOrder`, for the history. Because times are supplied, these can disagree: the history's first entry for a habit might not match the state shown to its owner.

### MINOR-3: The demo suggestion port takes the account name twice
- **Where**:
  - contracts/application-api.md lines 160-162 and research R-09 (line 264): `CreateDemoSuggesterAsync(Email email, string password, DemoAccountProfile profile, AccountName? name, IReadOnlyList<DemoSuggestedHabit> habits, ct)`.
  - contracts/host.md "Smoke check 11" coverage gives `profile` one entry (part 2) and `name` another (part 3).
- **Against**: `src/HT.Application/Operator/DemoAccountProfile.cs`. Its constructor already takes the account name (`DemoAccountProfile(string? name, NamedTimeZone, DateTimeOffset)`), and `DemoAccountWriter.CreateUserAsync` (lines 240-255) writes `Name = profile.Name`. The smoke-check contract's coverage rows for `IDemoDataStore` map `profile` to the account name.
- **Reasoning**: The port can receive two names that disagree, and the plan does not say which one is stored. The coverage entries then map one stored fact to two parameters, checked in different parts of check 11. Every other demo port carries the name in `profile` only.

### MINOR-4: The date format on the Suggestions page cites a precedent that does not exist and leaves the time zone unsettled
- **Where**: contracts/host.md "Suggestions page" (line 65): "Dates show as `d MMM` in the administrator's time zone (as the catalog list does)". host.md "Shared texts" lists `SuggestedOn(date)` and `From(sender, date)` in `SuggestionTexts` (Application).
- **Against**: `src/HT.Ui/Components/Pages/Admin.razor` line 78. The catalog list's columns are `Habit, Category, Intent, Status` with no date, its header comment says "no 'Updated' column", and no `d MMM` format exists anywhere in `src/HT.Ui`. Constitution II: no time-zone or culture read in Application.
- **Reasoning**: The precedent given is false, so nothing says where the administrator's zone comes from (which use case or accessor gives it to the page) or which layer formats the date. A date formatter in `SuggestionTexts` would have to take the zone and culture as parameters to comply with constitution II. The contract does not say so. HP-005, SC-002's host test and smoke check 11 part 3 all render these dates.

### MINOR-5: The contract says the deployment's success check reads the step's log line
- **Where**: contracts/host.md "Startup task (HP-008)" (lines 93-94): "The deployment's success check requires the step's result line (ADR 0015, ADR 0032)".
- **Against**:
  - ADR 0015 lines 91 and 101: the smoke check decides success.
  - specs/010-community/research.md lines 408-413: "The deployment's success check is the smoke check", and grepping the operator log was rejected.
  - `.github/workflows/deploy-demo.yml` step 12.1: the workflow runs only the smoke check and reads no log.
- **Reasoning**: Read literally, the sentence asks for a log check in the deployment workflow that does not exist and that slice 9 rejected. Work order step 7 changes only the smoke check, so either the sentence is wrong or a workflow change is missing from the plan.

### MINOR-6: Where the name help text lives is stated two ways
- **Where**:
  - contracts/host.md "Shared texts" (lines 120-125) says `SuggestionTexts` gives `NameHelp` "and the two Privacy page lines", and that pages build none.
  - contracts/host.md "Name help and Privacy page" and plan.md Work order step 6 (line 259) say `NameForm.Help` changes.
- **Against**: `src/HT.Ui/Components/Account/NameForm.razor` line 28 (`public const string Help = …`), which `RegisterForm.razor` line 15 and the tests `RegisterFormTests.cs:136` and `ProfilePageTests.cs:170` use.
- **Reasoning**: The two statements put the same text in different places: an Application suggestion-text class, or the UI component constant that exists today. The account name's help is not a habit-suggestion text, so moving it into `SuggestionTexts` would also blur constitution I's rule that "Suggestion" always means a habit suggestion. Tasks cannot tell which of these to do.

## Summary

2 MAJOR, 6 MINOR. The plan is thorough. Its code facts (constructors, port members, texts, lock patterns, test names, icons, migration and coverage mechanics) check out against the tree at `917fd0e`. Its handling of the locked-AC constraint (init properties only, no port or constructor change) and of the HP-010 races (filtered unique index, update lock in one transaction, the reordered delete) is sound. Every FR, US scenario and edge case has a home in research, the contracts or the tests.

The two MAJOR notes are host-contract errors that would encode the wrong behaviour into tests and docs:

- The `/admin/suggestions` refusal for a registered user contradicts the shipped Not found convention that HP-006 refers to.
- The startup log sample breaks HP-008's "as the earlier demo tasks' are".

The MINOR notes are inconsistencies in the type inventory (the duplicate `SuggestOutcome`, an orphan type, missing result types) and placement or precision issues: the "latest decision" rule in Persistence, the duplicated demo account name, the date and time-zone source, the success-check wording and the name help location. They should be settled before `/speckit-tasks` so that tasks do not inherit them.
