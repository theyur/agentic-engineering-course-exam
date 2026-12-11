# Critic pass 5: ac for 014-mcp-integration

**Verdict**: APPROVE
**Date**: 2026-12-09
**Reviewed**: specs/014-mcp-integration/acceptance.md (no golden samples: tests/HT.AcceptanceTests/Samples/F014 does not exist and acceptance.md names none)

## Previous notes: resolution status
| Previous note | Status (Resolved / Partly / Unresolved) | Evidence |
|---|---|---|
| MAJOR-1 (pass 4) Goals convention says a goal without an own name is shown by its habit's name alone, contradicting F004 and F009 | Resolved | Line 9 now gives every goal the own name "G" on the custom habit "G", "so the goal is named "G"". F004 FR-010 (specs/004-goals/spec.md line 714) derives "habit name, target text" only for a goal *without* a name of its own, and F009 FR-004 (specs/009-goal-changes/spec.md lines 603-608) names an attempt by the goal's own name when it has one. So "Morning yoga", "Weekly yoga", "Journaling", "Walking", "Reading" and the rest are now the correct names under the locked specs. AC-037's order (lines 577-580: ending date 3/10 before 3/8, then "Journaling" before "Walking") follows F009's "then by the attempt's name". AC-027 line 438 states the same convention. |
| MINOR-1 (pass 4) No goal on a catalog habit or with its own name; FR-023's name fields not discriminated | Resolved | New AC-044 (lines 668-676): `ned`'s goal on the Published catalog habit "F14 AC044 Yoga" has the own name "Evening flow", and the read must return both "Evening flow" and the habit name "F14 AC044 Yoga" (line 674). An implementation that resolves habits only among custom habits, or that drops the own name, fails it. The count unit "laps" is asserted for the custom count goal. Coverage rows FR-012 (line 35) and FR-023 (line 46) list AC-044. I recomputed line 676 at 2026-03-11T12:00Z: 2026-03-09 (Monday, no record) is Pending until 2026-03-12T00:00Z; 2026-03-10's record of 12 laps stays Pending until 2026-03-13T00:00Z by F005 FR-012 (specs/005-recording-and-evaluation/spec.md lines 550, 563-565); 2026-03-11 is Due. All three hold. Two arrangement details of AC-044 are underspecified (MINOR-2). |
| MINOR-2 (pass 4) A read in a Given step has no instant | Resolved | AC-029 line 469 now reads at 2026-03-11T11:00:00Z. At that instant 2026-03-02 (5 min, final at 2026-03-05T00:00Z) is Met and 2026-03-03 (3 min, final at 2026-03-06T00:00Z) is Failed, so 50% (1 of 2) holds. The chosen instant departs from US3-AS5's "same supplied time" (MINOR-1). |

Older notes: none has regressed. Pass 3 MAJOR-1's collision and missing-arrangement points stay resolved: custom-habit names are unique per user only (F002 FR-004, specs/002-habit-catalog/spec.md lines 529-532), and the only catalog habit carries the item number. ADR 0003 (lines 30-33) drops the schema per run, so the catalog name's database-wide uniqueness holds within a run. F002 items that depend on every Published habit reset the database first (specs/002-habit-catalog/acceptance.md line 42), so AC-044's Published habit doesn't disturb them. The pass 1 to pass 3 fixes are intact: the account and email rules (lines 7-8), the instants (lines 11-18), "Flossing" (lines 252, 639), AC-043's Berlin boundary, AC-019's Examples, and the negative tests of AC-009, AC-023, AC-031 and AC-041. I recomputed the states, progress, consistency and streaks of AC-014, 016, 018, 020, 024, 025, 027, 028, 030, 032 to 037 and 039 again. All of them hold.

## Notes

### MINOR-1: AC-029 reads before and after the correction at different instants, while US3-AS5 repeats the query at the same supplied time
- **Where**: acceptance.md AC-029, line 469 (read at 2026-03-11T11:00:00Z) and line 471 (read at 2026-03-11T12:00:00Z).
- **Against**: spec.md US3-AS5 (line 132): "**When** the same historical query is repeated at the same supplied time, **Then** the returned evaluation and figures reflect the correction". Also FR-019 (line 222): "A correction is reflected on the next read".
- **Continues**: new. It comes from the fix for pass 4 MINOR-2.
- **Reasoning**:
  - **The scenario isolates one cause.** US3-AS5 holds the supplied time fixed so that only the correction can change the result.
  - **AC-029 moves the time by an hour between the two reads.** No figure of 2026-03-02 to 2026-03-03 changes between 11:00Z and 12:00Z, so the expected values are still right.
  - **One wrong implementation still passes.** A read whose result is reused for the same goal, range and supplied time would return the stale 50% (1 of 2) on a repeat at the same instant. AC-029 never repeats a read at the same instant, so it can't catch that.
  - **The same instant was available.** Line 11 orders steps with the same instant in written order, so a read at 12:00Z placed before the correction was possible.

### MINOR-2: AC-044's catalog habit has no icon, and its creation and publication have no instant under the Time convention
- **Where**: acceptance.md AC-044 line 670 ("created and published the catalog habit "F14 AC044 Yoga" with the intent Build and the category Other"). Time convention line 11.
- **Against**:
  - F002 FR-001 and FR-005 (specs/002-habit-catalog/spec.md lines 518-519, 533-537): a catalog habit MUST have one icon, and no icon gives "Choose an icon.".
  - The review rule that every value is a concrete literal.
  - Line 11 itself: it lists the setup steps that run before all others without an instant: "administrator creation, registration, sign-in, creating a custom habit". Creating and publishing a catalog habit is not in that list, nor in the arranging instants of lines 13-18. F010's locked convention does list it (specs/010-community/acceptance.md lines 9-11).
- **Continues**: new (AC-044 is new).
- **Reasoning**:
  - **The arrangement as written is refused.** The Goals convention (line 9) supplies `book-open` only for custom habits. So line 670 names no icon, and creating the catalog habit fails F002's field check. The writer has to invent the value.
  - **The order is left to inference.** `ned`'s goal on the habit is created at 2026-03-01T08:00:00Z (line 13). That lookup succeeds only among Published catalog habits (F004 FR-008, specs/004-goals/spec.md lines 707-710). So the habit must be published before that instant. Line 11 gives that step no instant or position, and the writer has to infer one.
  - **The outcome is not affected.** Neither gap changes the expected results, so the note is MINOR.

### MINOR-3: Every goal now has an own name, so the absent-own-name case of FR-023 is never exercised
- **Where**: acceptance.md line 9: every goal has the own name "G", and AC-044's catalog goal has one too (line 671). No item has a goal without a name of its own.
- **Against**:
  - spec.md FR-023 (line 226): the reads return "the goal's own *optional* name, its habit name … and its count unit".
  - FR-013 (line 211): goal history "in accordance with F009". F009 FR-004 (specs/009-goal-changes/spec.md lines 603-608) names a goal or attempt without an own name by the habit's name and target text, and history orders by that name.
  - The review rule that examples must fail for a plausible wrong implementation.
- **Continues**: new. It is the converse of pass 4 MINOR-1, and a consequence of the rewritten convention.
- **Reasoning**:
  - **The read views are new.** The free-text-free read views are new Application code (spec.md line 66).
  - **Two wrong implementations pass every item.** One puts the habit name, or the derived name, in the own-name field when the goal has no own name. The other orders the new goal-history view by the own name, with empty sorting first, instead of F009's attempt name.
  - **Every goal in the items has an own name.** For such goals, the own name, the derived name and the F009 name coincide, so neither error shows.

## Summary
0 MAJOR, 3 MINOR. All three pass 4 notes are resolved, and no older note has regressed. The rewritten Goals convention gives every goal the own name "G". That makes the names that AC-014, AC-015, AC-032 and AC-037 assert correct under F004 FR-010 and F009 FR-004. New AC-044 discriminates the catalog-habit path, the own name and the count unit of FR-023. Every figure I recomputed holds, including AC-044's Pending result with 12 laps inside its grace period. Three small gaps remain:
- AC-029's two reads no longer happen at the same supplied time that US3-AS5 describes.
- AC-044's catalog habit lacks the required icon, and its setup step has no instant under line 11.
- No item has a goal without an own name, so FR-023's optional own name is never absent.

None of them blocks the translation step.
