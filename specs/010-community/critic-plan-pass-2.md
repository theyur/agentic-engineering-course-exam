# Critic pass 2: plan for 010-community

**Verdict**: APPROVE
**Date**: 2026-11-28
**Reviewed**: specs/010-community/plan.md, research.md, data-model.md, quickstart.md, contracts/application-api.md, contracts/host.md

## Previous notes: resolution status

| Previous note | Status (Resolved / Partly / Unresolved) | Evidence |
|---|---|---|
| MAJOR-1 (III owner scoping, no exception) | Resolved | plan.md GATE line (122) and row III (136) now say "met, with one justified exception". Complexity Tracking (396-400) records the exception with the five view use cases, why it is needed, and two rejected alternatives (per-owner reads, a stored projection). The rationale is sound: the stored projection conflicts with constitution II and ADR 0020, and the per-owner loop costs N+1 statements and loads notes. research.md R-04 (219-225) and application-api.md "Common rules" (23-24) cross-reference it. ADR 0030 is scheduled in Work order step 1. The exception's scope is narrower than the deviation (see new MINOR-2). |
| MAJOR-2 (false privacy claims about `ReadParticipantsAsync`; HP-010 aimed at the store read) | Resolved | research.md R-04 (198-207), data-model.md (127-130) and application-api.md (136-141) now say that the Domain `Goal` carries its `GoalId` and the owner's `AccountId`, plus targets and record values, and that none of these leaves `CommunityService`. This matches `Goal(GoalId id, AccountId owner, ...)` (`src/HT.Domain/Goals/Goal.cs:29,75`), `GoalRecord(RecordId, DateOnly, RecordValue)` (no note), and the nullable reasons on `Excusal` and `Pause` and the nullable note on `GoalEnding`. R-10 (508-513) adds an integration test of `CommunityService`'s views over the real `CommunityStore` against FR-016, as HP-010 asks. A small inconsistency in its reflection check remains (MINOR-4). |
| MAJOR-3 (refusal results without text) | Resolved | data-model.md "Results" (163-175) gives every result a `Message`. `ParticipationReadResult` and `CatalogHabitPerformanceResult` carry the refusal text. application-api.md (25-26, 51-52, 109-111) agrees. AC-014 row 01, AC-016 row 01, AC-049 and AC-051 can now be checked. |
| MAJOR-4 (synonyms for glossary terms) | Partly | `CommunityShare`, `CommunityWindow` and `HabitFigure` are renamed to `CommunityConsistency`, `Rolling30DayWindow` and `CatalogHabitPerformance` / `CatalogHabitPerformanceView` across all artifacts (grep finds no old name outside the history sentence in row I). Row I's new claim that "share" appears nowhere is false (MINOR-3). |
| MINOR-1 (smoke check 10 details) | Partly | contracts/host.md (140-160) and R-08 (394-400) now name the expected-value sources (`DemoCommunity.ExpectedBands`, `ExpectedPerformance`, `SignInBand`, `CommunityTexts`) and an ordered list of failure reasons that print no name or figure. data-model.md (190-198) adds the members, with a unit test that ties them to `For(R)`. Part 8's reading rule and the check's TIMING and name claims are still not right (MINOR-1). |
| MINOR-2 (bare views, not ADR 0005 results) | Resolved | application-api.md (41-45) returns `CommunityBandsResult`, `BandSummaryResult`, `CatalogHabitPerformanceListResult` and `CommunityResult`, with `CommunityViewOutcome.Found` and a null `Message`. This follows `HomePreviewResult` (`src/HT.Application/Habits/CatalogResults.cs:64-87`). |
| MINOR-3 (AC-052 equality) | Resolved | data-model.md "Equality" (156-159): every view with a list overrides `Equals(T?)` and `GetHashCode` with element-wise comparison, and a unit test covers each view (R-10 494). |
| MINOR-4 (`IAccountStore` use, access order) | Resolved | R-05 (240-256) and application-api.md (11-20) fix the order: no account id, then role, then `FindByIdAsync`, before any name check. A removed account later in the call gives `NotSignedIn`. This matches `GoalService` (role check at line 368, then `FindByIdAsync` at 373) and `ProfileService.ChangeNameAsync` (`TrySetNameAsync` false → `NotSignedIn`). R-10 (493) pins the deleted-account case with an invalid name. |
| MINOR-5 (`CreateUserAsync` maps every index violation to "email taken") | Resolved | R-07 Persistence step 2 (349-353) changes the helper to tell the indexes apart by name, and R-10 (518-520) tests both the key check and a violation at insert. Confirmed against `DemoAccountWriter.cs:161-181`. |
| MINOR-6 (no mechanism for the statement counter) | Resolved | R-10 (514-517): a `DiagnosticListener.AllListeners` subscription to `Microsoft.EntityFrameworkCore`, counting `CommandExecuted` under an `AsyncLocal` marker. It needs neither `HtDbContext` nor a change to `AddHtPersistence`, so ADR 0010 holds. The approach is feasible: `GoalStore.Read` already uses `AsSingleQuery` for goals, versions and attempts in one statement. |
| MINOR-7 (island rationale) | Resolved | R-09 (432-437) names the new parameter pattern and its serialization constraint, with a host test. The rejected alternatives (470-475) now rest on the double initialization and the second read, not on the circuit. |
| MINOR-8 (factual slips) | Resolved | plan.md Risks (379) now says 14 goals, `demo8` to `demo14`. R-09 (427-428) says `users.svg` exists (confirmed in `design/icons/`). The Technical Context (103-107) names `OperatorTexts.DemoDisplayNameTaken`. |

No note of critic pass 1 has regressed.

## Notes

### MINOR-1: Check 10 claims a TIMING role the smoke-check contract denies it, breaks the check-name pattern it says it follows, and leaves part 8's reading rule open
- **Where**: contracts/host.md "Smoke check" (125-127: "It counts in the `TIMING` line's demo sign-ins"; 137-149); research.md R-08 (385, 401-402: "named `community demo8@example.com`, like the other checks that sign in a demo account, and counts in the `TIMING` line's demo sign-ins"); plan.md Work order step 7 (297), which names only `PageReader.ReadBands` and `ReadPerformance`.
- **Against**: specs/003-demo-hosting/contracts/smoke-check.md "Timings" (lines 138-142): `later` is measured "for the first demo account that signs in", and "Checks 6, 7, 8 and 9 do not measure it". `SmokeCheckRunner.cs:168-174` takes `later` only from check 5's first demo account. The same contract's check table (lines 52-62) and the runner (lines 376, 431, 499, 539, 600) name every demo-account check `demo <email>` or `demo <task> <email>`. For each part of checks 6 to 9, the contract (lines 113-132) names the reader and the exact matching rule.
- **Continues**: MINOR-1 of pass 1.
- **Reasoning**:
  - Taken literally, "counts in the TIMING line's demo sign-ins" means changing what `later` measures. That would change `RunnerBehaviourTests` and `SmokeCheckHostTests` timing expectations the plan doesn't list. Read loosely, it is simply wrong.
  - "Like the other checks" isn't accurate. Every other demo check starts with `demo`, so `community demo8@example.com` sets a new pattern without saying so.
  - Part 8 ("`/profile?tab=community` shows 'Your band now' with '90%+'") names no `PageReader` member, no element or card it reads, and no relation between the two texts (same element, order, adjacency). The tasks would have to invent the rule that `SmokeCheckHostTests`' exact lines and the coverage table in `smoke-check.md` depend on.

### MINOR-2: The constitution III exception covers only the first bullet, but the view use cases also depart from the second
- **Where**: plan.md Complexity Tracking (400: "Constitution III, first bullet: the community view use cases ... read private facts ... of several owners"); row III (136: "Everything else in III holds").
- **Against**: constitution.md III, second bullet: "Each such use case MUST have negative tests: another registered user, an administrator, and an anonymous visitor are all denied". "Such" refers back to the first bullet's "use case that reads or changes private data". The Workflow and Quality Gates section says each exception goes in Complexity Tracking.
- **Continues**: new (follows from the resolution of pass 1 MAJOR-1).
- **Reasoning**: The plan now classes the five view use cases as use cases that read private data. By the constitution's own wording, each of them then needs denial tests for the three audiences. FR-011 requires the opposite: the same content for everyone, which AC-052 asserts. The departure follows unavoidably from the recorded exception, but the plan names only the first bullet and says the rest of III holds. `/speckit-analyze` checks principles literally (Governance: violations are CRITICAL), so the narrower wording could be flagged as an unacknowledged deviation from the second bullet.

### MINOR-3: Row I says "share" appears nowhere, but the planned Domain signature uses it for a community consistency
- **Where**: plan.md row I (134: 'The words ... "share" (for a community consistency) appear nowhere'); data-model.md (61-62: `OfMean(IReadOnlyList<CommunityConsistency> shares)`, "over the shares", "an invalid share"); research.md R-03 (141).
- **Against**: constitution I, first bullet: names "MUST use the vocabulary ... verbatim", and its second bullet: "Synonyms for defined terms MUST NOT appear". CONTEXT.md line 42 defines "Community consistency".
- **Continues**: MAJOR-4 of pass 1 (the residue after the type renames).
- **Reasoning**: The parameter of a public Domain member, and the data model's description of it, call community consistencies "shares". Row I marks principle I as met on exactly the claim that this word is gone. The impact is small: one parameter name. But it is the same class of finding as pass 1 MAJOR-4, and the "met" status rests on a statement the artifacts contradict.

### MINOR-4: Small inconsistencies that would surface in tasks
- **Where and against**:
  - research.md R-10 (511-513): the FR-016 integration test requires that "every string and number" in the views be a name, band label, count or count text, or catalog habit name. A reflection check then "pins the view types' members to that list". The planned views also hold `CatalogHabitPerformanceView.Habit` (`HabitId`), `Band` (`ConsistencyBand?`) and `IsSufficient` (`bool`), and `BandView` / `BandCount` hold `Band` (data-model.md 140-150). None of these is on the list, so a reflection check written as described fails against the planned types. The alternative is to drop the habit identifier that AC-055 explicitly allows ("apart from the identifier of the catalog habit an entry names").
  - application-api.md `GetParticipationAsync` (51-62) reads `ReadParticipationAsync` and then, while taking part, `ReadParticipantAsync`. That second read returns null "when the owner does not take part" (data-model.md 121). The case where participation is turned off between the two reads has no stated outcome. The removed-account case does have one (R-05 254-256).
  - application-api.md "Texts" (203-209): after a blank line, the `BandLabel` to `FewerThanFive` rows follow without a header or separator row. In Markdown they don't render as a table, so this part of the text contract is hard to read.
- **Continues**: new.
- **Reasoning**: None of these breaks a requirement. Each is a point where the implementer or the test writer would have to guess.

## Summary

0 MAJOR, 4 MINOR. All four MAJOR notes of pass 1 are addressed:
- The constitution III deviation is recorded with alternatives and a planned ADR 0030.
- The privacy statements now match the Domain types, and HP-010's field check is aimed at the views over the real store.
- Every result carries its text, so the locked AC-014, AC-016, AC-049 and AC-051 can be written against the API.
- The glossary renames are done.

I checked the following against code and data:
- the access order (against `GoalService` and `ProfileService`);
- the result convention (against `HomePreviewResult`);
- the statement-counter approach;
- the demo counts (14 participating goals, 16 goals, 330 records);
- the existence of every test file the plan says it changes.

All hold. What remains: the smoke check 10 contract (TIMING claim, name pattern, part 8 reader), the scope wording of the III exception, one leftover "shares" parameter, and three small gaps in test and contract detail. The plan is ready for `/speckit-tasks` once the author settles these minor points.
