# Critic pass 2: plan for 011-suggest-for-catalog

**Verdict**: APPROVE
**Date**: 2026-12-04
**Reviewed**: plan.md, research.md, data-model.md, quickstart.md, contracts/application-api.md, contracts/host.md

## Previous notes: resolution status

| Previous note | Status (Resolved / Partly / Unresolved) | Evidence |
|---|---|---|
| MAJOR-1 (`/admin/suggestions` refusal text instead of Not found) | Resolved | host.md line 15 now gives the Not found page (`ListQueueAsync` → `NotAdministrator` → `Navigation.NotFound()`, "The use case's text is not shown"). quickstart.md line 73 expects "the Not found page, as `/admin` shows a registered user". Both match `Admin.razor` line 132. R-11 ("refuses a registered user as `/admin` does") now agrees. |
| MAJOR-2 (startup log lines not in the earlier tasks' format) | Resolved | host.md "Startup task" lines 84-99 use `Demo account {Email}: {Result}` and `Demo custom habits {Email}: {Result}`, which match `StartupTasks.cs` lines 147-151. They add one per-email template, `Demo suggestions {Email}: {Result}`. The task's summary line, `Demo suggestion loading: {Result}`, is written only for a refusal, and "a successful load writes no summary line", as `LoadDemoCommunityAsync` does (lines 60-76). The result texts are existing `OperatorTexts` constants (`DemoAccountCreated`, `DemoAccountAlreadyExists`, `DemoCustomHabitsAdded`) plus the two new ones. |
| MINOR-1 (duplicate `SuggestOutcome`, orphan type, missing result types) | Resolved | The store's enum is now `SuggestWriteOutcome` (data-model line 143; application-api lines 31-33, 41, 137). `HabitSuggestionQueue` is gone. data-model gains "Results (ADR 0005)" with all six results and their outcome enums. R-10 now says "three review view records". The revision introduced a new mismatch in those records' members: see MINOR-1 below. |
| MINOR-2 ("latest decision" chosen in Persistence; "latest" defined two ways) | Resolved | data-model line 96 and R-02 give `Of(IReadOnlyList<HabitSuggestionFact>)`, unsorted, and the Domain picks the latest by `DecidedAt` then `DecidedOrder`. That is the history's order (application-api `ListHistoryAsync`). R-04 "Reads" now only passes the facts. The two signatures agree. |
| MINOR-3 (demo port takes the account name twice) | Partly | application-api lines 163-169, R-09 and data-model `DemoSuggesterAccount` drop the `name` parameter: the name travels only in `DemoAccountProfile`. host.md's coverage paragraph lists `email`, `password`, `profile` and `habits`. But research R-12 (line 351) still lists a coverage entry for `name` (see MINOR-4). |
| MINOR-4 (date format cites a false precedent; zone source unsettled) | Partly | The zone source and the layers are now stated: `InstallationTimeZone` goes to `SuggestionReviewService`, the views carry `SentOn` and `DecidedOn`, and a `SuggestionTexts` formatter is used (host.md lines 65-68; R-11 lines 332-336). The new design has three problems of its own: it duplicates the project's single date formatter `DateTexts` (MINOR-2), its time-zone choice is recorded only in research (MINOR-3), and it leaves open how the port's records get `SentOn` (MINOR-1). |
| MINOR-5 (success check said to read the log line) | Resolved | host.md lines 101-103: the success check is the smoke check through check 11, and "No log is read, as in slice 9". This matches ADR 0015, ADR 0032 "Results and checks" and `deploy-demo.yml`. |
| MINOR-6 (name help location stated two ways) | Resolved | host.md "Shared texts" (lines 134-136) and R-11 now agree: the name help stays the `NameForm.Help` constant (its text changes) and the Privacy lines stay in `Privacy.razor`. Nothing moves into `SuggestionTexts`. |

## Notes

### MINOR-1: The review view records' members differ between R-07 and data-model, and the port cannot fill `SentOn`
- **Where**:
  - research R-07 (lines 229-232) gives `SuggestionQueueEntry(… string? Message, DateTimeOffset SentAt)` positionally, and `DecidedSuggestion` adds `Decision`, `DecisionText`, `DecidedAt` and `Reason`. It has no `SentOn` or `DecidedOn`.
  - research R-10 (line 308): the reflection test checks that the three records "have exactly their listed members (R-07)".
  - data-model "Views" (lines 122-128) adds `DateOnly SentOn` to all three and `DateOnly DecidedOn` to `DecidedSuggestion`, "set by `SuggestionReviewService` … the store gives the instants".
  - application-api: the port's `ListWaitingAsync`, `FindWaitingAsync` and `ListDecidedAsync` return these same records.
  - In data-model, the `HabitSuggestionStatusView` row (line 129) sits after a paragraph, cut off from the Views table.
  - plan.md line 126 still says "the review result records' members pinned".
- **Against**: internal consistency of the public surface that the AC reference export and `PublicSurfaceTests` pin; constitution II (no zone conversion outside a supplied zone); CLAUDE.md "HT.Persistence … no business rules".
- **Continues**: new (arises from the MINOR-1 and MINOR-4 revisions of pass 1).
- **Reasoning**:
  - A reflection test written from R-07, as R-10 says, would reject the data-model records, and the reverse is also true.
  - The port's return types carry a `DateOnly` that the store has no zone to compute. Either Persistence converts the instant to a date in a zone, which is the business rule the plan gives the service, or the store builds the record with a placeholder that the service replaces.
  - Nothing says which of the two, or whether `SentOn` is positional or an init member. A fake store, the real store and the AC test writer, who sees these records in the reference export, could all fill it differently.

### MINOR-2: `SuggestionTexts.ShortDate` is a second date formatter beside `DateTexts`, and its name clashes with `DateTexts.ShortDate`
- **Where**: host.md "Suggestions page", Dates bullet (lines 65-68) and "Shared texts" (`ShortDate(date)`, line 134); research R-11 (lines 334-335): `SuggestionTexts.ShortDate(DateOnly)` formats "d MMM" with `CultureInfo.InvariantCulture`.
- **Against**:
  - `src/HT.Application/Accounts/DateTexts.cs` lines 5-9. It calls itself "The one formatter of dates on every page and in every text". Its month names come "from fixed English arrays, never from a culture". `DateTexts.DayMonth` already gives "29 Oct", the design's format (`design/pages/PageAdminSuggestions.html` lines 15, 17), and `DateTexts.ShortDate` gives "Tue 17 Nov".
  - The convention is applied across slices: specs/004-goals/critic-tasks-pass-1.md line 148 says "dates may come only from `DateTexts`", and smoke-check.md lines 110 and 123-124 rely on `DateTexts` in checks 8 and 9.
- **Continues**: MINOR-4 (pass 1).
- **Reasoning**:
  - The plan sets up a second, culture-API-based formatter for a format that already exists.
  - It also reuses the name `ShortDate` with a different output. A page or test that calls the wrong `ShortDate` would show "Thu 29 Oct" instead of "29 Oct".
  - Invariant culture is not the current culture, so constitution II's test is not broken. The deviation is from the project's single-formatter rule, which neither the plan nor research mentions.

### MINOR-3: The time zone of the administrator's dates is a time-zone rule that is recorded only in research, and its "no precedent" rationale is incomplete
- **Where**:
  - research R-11 (lines 332-336): the installation's default zone, because "the Admin pages show no date today, so there is no precedent, and one zone for every administrator keeps two administrators' pages identical".
  - plan.md Constitution Check header: "the spec touches no SPEC §11 question or ARCHITECTURE §9 choice".
  - plan.md "Spec discrepancies" does not list it.
- **Against**:
  - CLAUDE.md "Source of truth": time zones are deliberate unknowns, "raise it during feature planning and record the decision in the feature's spec or an ADR". ARCHITECTURE §9 lists "Timezone rules".
  - Slice 4 FR-024 ("Every account MUST have a time zone"). FR-025 gives the configured administrator one.
  - Every date the app shows today uses the reader's own zone: `ProfileService` lines 145, 165 and 184 (`ZoneOf(account.StoredTimeZone)`), `GoalService` lines 74 and 205, `ReportService` line 111.
- **Continues**: MINOR-4 (pass 1).
- **Reasoning**:
  - The plan chooses how an instant becomes a displayed date for administrators. That is a time-zone rule, and it is recorded in research, not in the spec or an ADR, while the Constitution Check says no such choice is touched.
  - The rationale looks only at Admin pages. It does not mention the app-wide convention of showing dates in the reading account's zone, and the administrator does have such a zone.
  - The two choices give the same date only while the administrator keeps the default zone. That stays true only if an administrator cannot change their zone, which the plan does not establish.
  - It affects only the display on one page, not evaluation, so it does not block tasks. But the owner has not seen the choice where CLAUDE.md asks for it.

### MINOR-4: Research R-12 still lists a coverage entry for `name`, which the port no longer has
- **Where**: research R-12 (line 351): `SmokeCheckCoverage` gains an entry for each of "`email`, `password`, `profile`, `name`, `habits`".
- **Against**:
  - application-api lines 163-169 and R-09: `CreateDemoSuggesterAsync(Email email, string password, DemoAccountProfile profile, IReadOnlyList<DemoSuggestedHabit> habits, ct)`.
  - host.md coverage paragraph (lines 123-126).
  - `tests/HT.UiTests/SmokeChecks/CoverageTests.cs` lines 53-60, `Every_coverage_entry_matches_a_data_parameter_of_its_demo_data_port`.
- **Continues**: MINOR-3 (pass 1).
- **Reasoning**: An entry for `name` matches no parameter of the port, so it would fail the existing coverage test. That test's exact total (`Assert.Equal(27, …)`, lines 64 and 178) would also be off by one if tasks take the count from R-12. host.md is correct, but research still disagrees with it.

### MINOR-5: Stale signatures and type lists left from before the revision in research R-04 and plan.md
- **Where**:
  - research R-04 (line 151): "**Decide** `TryDecideAsync(suggestion, decision, catalogHabit?, reason?, decidedAt)`".
  - plan.md Summary (line 28), Project Structure (line 155) and Work order step 2 (line 229) list the Domain types as `HabitSuggestionId`, `SuggestionMessage`, `RejectReason`, `HabitSuggestionDecision` and `HabitSuggestionStatus` with its kinds.
- **Against**:
  - application-api `IHabitSuggestionStore.TryDecideAsync(HabitSuggestionId, SuggestionDecisionCommand command, DateTimeOffset decidedAt, ct)`, and data-model `SuggestionDecisionCommand`.
  - data-model lines 102-106: the new Domain types `HabitSuggestionFact` and `HabitSuggestionState`, which `HabitSuggestionStatus.Of` takes.
- **Continues**: new.
- **Reasoning**:
  - Research and the contract give two different parameter lists for one port member.
  - plan.md's Work order is what `/speckit-tasks` follows, and it leaves out two public Domain types that the revised `Of` needs. They are also `PublicSurfaceTests` entries, so step 2's task and its surface test could miss them.

### MINOR-6: Check 11 reads no date, though HP-009 says part 3 verifies the dates and the `habits` coverage entry claims parts 1 to 3
- **Where**:
  - host.md "Smoke check 11", part 3 (lines 113-116): the waiting names "in `DemoSuggestions.ExpectedQueue` order"; following "Cold shower"'s link, the review line names "Demo Hana" and the quote is its message; `ReadTableText(html, "Decided")` lists "Night jogging", "Plant care" and "Stretch breaks" "with their decisions".
  - host.md coverage paragraph: `habits` (parts 1 to 3).
- **Against**: spec HP-009, "Part 3 is what verifies the account names, messages, dates and decisions"; slice 3 "Coverage rule" (smoke-check.md), under which each entry names the part that verifies the parameter.
- **Continues**: new.
- **Reasoning**:
  - `DemoSuggestedHabit.Suggestion` carries `SentAt` and `DecidedAt`, but no part of check 11 reads a "suggested {d MMM}", "from … · {d MMM}" or Decided-table date.
  - Part 3 asserts the queue order, which checks only the relative order of the sent dates. For the Decided table it asserts membership, not order, so the decided dates are not checked at all.
  - A demo writer that dropped or shifted the dates, for example storing every instant as T, would still pass check 11 in its current form. That contradicts HP-009's last sentence and the `habits` entry's claim.

## Summary

0 MAJOR, 6 MINOR. Both MAJOR notes of pass 1 are resolved, and the fixes check out against the code:

- The admin refusal is the shipped Not found page.
- The startup lines reuse the `StartupTasks` templates, with a summary line only for a refusal.

Four of the six pass-1 MINOR notes are resolved and two are partly resolved. No resolved point has regressed.

What remains comes mostly from the date rework of pass 1's MINOR-4:

- The review records' members differ between R-07 and data-model, and the port has no way to fill `SentOn` (MINOR-1).
- A second formatter duplicates `DateTexts` and clashes with its `ShortDate` (MINOR-2).
- The time-zone choice is not recorded where CLAUDE.md asks for it (MINOR-3).

The rest is text left from before the revision (R-12's `name` entry, R-04's `TryDecideAsync` parameters, plan.md's Domain type list) and the smoke check's missing date verification. None of these blocks `/speckit-tasks`. Settling them first would keep tasks from inheriting the contradictions, especially MINOR-1 and MINOR-4, which would fail architecture and coverage tests if implemented as research words them.
