# Critic pass 1: ac for 014-mcp-integration

**Verdict**: REVISE
**Date**: 2026-12-09
**Reviewed**: specs/014-mcp-integration/acceptance.md (no golden samples: tests/HT.AcceptanceTests/Samples/F014 does not exist and acceptance.md names none)

## Notes

### MAJOR-1: Setup steps constrained by existing time rules have no supplied time, and the header default makes them impossible
- **Where**: acceptance.md line 5 (header: "Unless an item says otherwise, the supplied time is 2026-03-11T12:00:00Z"); AC-015 line 248 (pause from 2026-03-09); AC-024 line 372 (excusal of 2026-03-04); AC-026 line 397 (settings version "in effect from 2026-03-09"); AC-027 line 415 (excusal of 2026-03-05, pause 2026-03-06 to 2026-03-07); AC-014 line 238 and AC-025 lines 387-388 ("ended on", "started on" past dates); every goal "starting 2026-03-02" or "2026-02-02".
- **Against**: spec.md line 67 ("Times are explicitly supplied"); the existing rules spec.md lines 54-56 says still apply: F008 FR-002 step (8) (a commitment can be excused only while it is Due or Pending; a final one gives "This commitment is final and can no longer be excused."), F008 FR-006 step (5) ("A pause cannot start before today."), F008 line 100-101 ("A goal's start date cannot be in the past, so scenarios that need past results create the goal at an earlier supplied time"), F009 *Ending date* (the goal's current date when the user ends it) and restart start date (FR-011: not in the past), F009 line 84 (a settings version takes effect after the current date). ADR 0003 (arrange only through the use cases).
- **Reasoning**: Taken literally with the header default, these Givens are refused by the existing use cases. At 2026-03-11T12:00Z the 2026-03-04 and 2026-03-05 commitments are already final (their grace periods ended 2026-03-07T00:00Z and 2026-03-08T00:00Z), so they cannot be excused. Pauses starting on 2026-03-06 or 2026-03-09 start before today. Goals cannot be created with a start date of 2026-03-02. An ending "on 2026-02-16" or "on 2026-03-09" needs that date to be the current date. A version "in effect from 2026-03-09" has to be made on a particular earlier date. Only AC-024's pause (line 374, "at 2026-03-08T10:00:00Z") and the token items give the operation instant. Everywhere else the test writer has to work out a feasible time for each operation from F005, F008 and F009, which spec.md 014 does not restate. If they get any of them wrong, the expected values break: if the AC-027 excusal and pause are refused or ignored, 2026-03-05 to 2026-03-07 become Missed and the expected "50% (2 of 4)" no longer holds. This blocks a faithful translation and test write.

### MAJOR-2: Constitution III negative tests cover only some of the new personal reads
- **Where**: AC-023 lines 346-366 (example rows), AC-021 lines 316-328, AC-031 lines 458-471.
- **Against**: constitution III ("Each such use case MUST have negative tests: another registered user, an administrator, and an anonymous visitor are all denied"); spec.md line 314 ("each new personal read has III's negative tests (another registered user, an administrator, an anonymous visitor; FR-021, FR-022)"); FR-021, FR-022.
- **Reasoning**: Here is what the examples cover for each personal read. Commitments, own-goals scope (FR-014): no anonymous, administrator or deactivated case at all. Commitments, attempt scope: no anonymous, administrator or deactivated case. Range consistency, goal scope (FR-017): administrator only; no anonymous, deactivated or other-user case. Range consistency, attempt scope: no negative case. Goal attempts (FR-013): administrator only, plus AC-031 row 1 if that row means the attempts read. Report (FR-018): deactivated only. An implementation that looks up a goal by identifier without the owner in, for example, the range-consistency read, or that lets anonymous visitors call the own-goals read, passes every item. Both are exactly the privacy failures constitution III requires tests against.

### MAJOR-3: The own-goals scope rules are not discriminated
- **Where**: AC-032 lines 473-481; AC-019 lines 304-305 (the only other own-goals read, empty).
- **Against**: FR-014 *own goals* bullet (spec.md line 215: latest attempt of each goal that has not ended, "plus Pending results of any ended attempt (an earlier attempt of a restarted goal, or the last attempt of an ended goal) while still in grace"); US3-AS8; review rule "boundaries and edge cases are discriminated".
- **Reasoning**: AC-032 uses a single goal and a range (2026-03-09 to 2026-03-11) in which the earlier attempt has only the Pending result. Its Met results (2026-03-02 to 2026-03-08) all lie outside the range. So an implementation that returns every result of every attempt, ended goals included, still returns exactly the two expected rows, and the Pending filter row passes too. No item checks these parts of the rule: final results of an ended attempt are excluded; Pending results of the last attempt of an ended goal are included; results of an ended goal that are no longer Pending are excluded; several goals are combined. The own-goals scope is a new read capability (spec.md line 344), and its defining rule goes unverified.

### MAJOR-4: The goal history read of FR-013 has no acceptance item
- **Where**: Coverage table line 23 (FR-013 → AC-025 only); AC-025 lines 384-392.
- **Against**: FR-013 ("reads their goal history or a goal's attempts"); clarification spec.md line 24 ("Active goals, historical goals and attempts"); US3-AS1 ("requests goal history and attempts"); F009 lines 389-397 and 414 (the goal history is the list of every ended attempt across the user's goals, the Profile's Goal history tab); FR-023 (no ending note).
- **Reasoning**: AC-025 reads only the attempts of one restarted goal. No item reads the goal history, the list of ended goals and attempts. AC-014's ended goal "Flossing" is only checked for being absent from the current goals. So an implementation that offers no historical-goals read passes. So does one whose goal-history view still returns ending notes (the F009 web view carries the note: F009 FR-014 "outcome and note"). Both the history scope that FR-013 names and FR-023's guarantee for that read go unverified.

### MINOR-1: AC-016 and AC-026 use "Examples" tables as one expected result set
- **Where**: AC-016 lines 256-267 ("these results are returned ... in date order:" then "Examples:"); AC-026 lines 399-409 ("exactly these commitments are returned:" then "Examples:").
- **Against**: The item format used elsewhere, where "Examples" rows fill `<placeholder>`s (AC-006, AC-017, AC-022 and others); review rule "each item tests one behaviour".
- **Reasoning**: Neither table has a placeholder in its steps, and the assertion is about the whole set ("exactly these", "in date order"). If these are translated as outline examples, every row becomes its own scenario, and the exact-set and ordering assertions can't be expressed per row. The meaning depends on how the translator reads the table.

### MINOR-2: AC-014 asserts schedule, target and progress without literal values
- **Where**: AC-014 line 240 ("each with its schedule and target").
- **Against**: FR-012 ("with their existing schedule, target, progress and applicable personal report figures"); review rule "every value is a concrete literal".
- **Reasoning**: The Then step doesn't state the expected schedule or target values, and no item asserts the progress of a current goal. A current-goals view that leaves out or garbles the schedule, target or progress isn't caught.

### MINOR-3: AC-031 does not name which attempt read is performed
- **Where**: AC-031 line 462 ("When <actor> reads <attempt>").
- **Against**: FR-021; US3-AS7 ("an attempt-specific query"); FR-014 *attempt* scope, FR-017 attempt range consistency, FR-018 attempt report are separate reads.
- **Reasoning**: Four attempt-specific reads exist: commitments, range consistency, report, and the attempts list. The item doesn't say which one is called, so the not-found check can land on any of them, and the others stay untested (see MAJOR-2). US3-AS7 also names "an attempt identifier not belonging to the acting user's selected goal". The rows use attempt numbers of one goal, so an attempt of another goal of the same user is never tried.

### MINOR-4: Range consistency of an overlapping weekly period is untested
- **Where**: AC-020 lines 310-314 (results read only); AC-027, AC-028, AC-034, AC-035 (all commitment-based goals).
- **Against**: FR-017 ("a weekly period that overlaps the range is treated as a whole, as in FR-014").
- **Reasoning**: Every range-consistency item uses a daily or commitment-based goal. Suppose an implementation counts only periods that lie entirely inside the range. For "Weekly yoga" from 2026-03-05 to 2026-03-06 it would return N/A instead of 100% (1 of 1), and it would pass every item.

### MINOR-5: State filter and validation cover only some states and scopes
- **Where**: AC-017 lines 277-284; AC-032 line 480; AC-022 lines 338-344.
- **Against**: FR-015 (Upcoming, Due, Pending, Met, Failed, Missed, Excused or Paused); FR-016 (any personal history query, every scope).
- **Reasoning**: The Excused and Paused filters are never used, although AC-024 and AC-027 already arrange those states. They are the two states the F008 rules overlay on the base evaluation, so a filter applied before the overlay is plausible and isn't caught. Range and filter validation is tested only on the goal scope; the attempt and own-goals scopes have no validation example.

### MINOR-6: Free-text exclusion is checked on only some of the reads
- **Where**: AC-024 lines 375-379 (goal-scope commitments and current goals); AC-025 line 392 (attempts list).
- **Against**: FR-023 ("The personal reads of FR-012 to FR-018 SHALL return no free text"); HP-008.
- **Reasoning**: No item checks that the own-goals and attempt-scope commitment reads, the attempt and goal reports, or the goal history (MAJOR-4) return no note or reason. The spec treats this as an Application guarantee for each read view (spec.md line 40), so a view that reuses a note-carrying web projection would pass.

### MINOR-7: Two token edge cases are not covered
- **Where**: AC-006 lines 125-137; AC-010 lines 192-202; AC-009 lines 178-190.
- **Against**: spec Edge Cases line 177 ("has an expired token ... status remains no valid token; revocation is idempotent"); FR-004; US1-AS8.
- **Reasoning**: No item reads token status, or revokes, after expiry. A status that reports an expired token as valid isn't caught by AC-006, which checks only validation. AC-009 also has no "an anonymous visitor | token regeneration" row, although all the other actor and operation pairs are listed.

### MINOR-8: The elapsed-days expiry rule is not discriminated
- **Where**: acceptance.md line 5 ("every account's dates are read in UTC"); AC-001, AC-006.
- **Against**: spec.md line 342 ("Expiry uses elapsed days, not local calendar days"); FR-002 ("exactly 30 elapsed days"); spec.md line 67 ("use UTC unless the scenario requires another time zone").
- **Reasoning**: Every account is in UTC, so 30 elapsed days and 30 local calendar days give the same instant. An implementation that adds calendar days in the account's time zone produces the same expiry and passes. The token window used, 2026-03-10 to 2026-04-09, spans the 2026-03-29 European clock change, which is the case where the two methods give different instants.

## Summary
4 MAJOR, 8 MINOR. The token-lifecycle items (AC-001 to AC-013) are concrete, and their arithmetic checks out: expiries, the 48-hour grace boundaries, rounding down to 66%, 83% and 33%, the F005 rule that a recorded result is Pending until its grace period ends (AC-027 and AC-028), and the attempt last dates. The criteria are not ready to lock. Many setup steps have no supplied time, and the existing excusal, pause, start-date and ending rules would refuse them at the header's default time. Constitution III's negative tests are missing for most of the new personal reads. The own-goals scope is not discriminated against a plausible "all attempts" implementation. The goal history read of FR-013 is not covered at all.
