# Critic pass 4: ac for 014-mcp-integration

**Verdict**: REVISE
**Date**: 2026-12-09
**Reviewed**: specs/014-mcp-integration/acceptance.md (no golden samples: tests/HT.AcceptanceTests/Samples/F014 does not exist and acceptance.md names none)

## Previous notes: resolution status
| Previous note | Status (Resolved / Partly / Unresolved) | Evidence |
|---|---|---|
| MAJOR-1 (pass 3) Goals on catalog habits that no item arranges, shared across the database | Partly | Line 9 now puts every goal on a custom habit of its owner, with intent Build, category Other and icon `book-open`. These values are valid: F002 FR-002 gives the category list including Other (specs/002-habit-catalog/spec.md line 521), and FR-003 lists `book-open` (line 524). Custom-habit names are unique only per user, and two users may share one (F002 FR-004, lines 529-532). Each item uses its own accounts (line 8), and no owner arranges two habits with the same name in one item. So the collision and missing-arrangement points are resolved. The fourth point of that note (what a quoted name means when the goal has no name of its own) is not resolved: line 9 now states a display name that contradicts F004 and F009. See MAJOR-1 below. |
| MINOR-1 (pass 3) Reads after a later When step default to an earlier instant | Resolved | Line 11: a Then step, and every And/But step after it, checks the item's latest When step, and its reads happen at that When step's instant. AC-003's status (line 119) is now read at 2026-03-12T10:00Z, after the regeneration. AC-040's status (line 620) is read at 09:05Z. AC-010's status (line 215) is read at 12:05Z, the latest When step (line 213). Each holds. The rewrite leaves a read inside a Given step without an instant (MINOR-2). |
| MINOR-2 (pass 3) AC-019 arranges `fay`'s goal inside a When step | Resolved | AC-019 lines 304-316: `fay`'s goal is now in the Given (line 305). Each Examples row does one read by one actor and runs as its own scenario, with emails per row (line 8). Row 3 (a goal-scoped read before the start) is an empty list, and row 4 (range consistency over the same dates) is N/A. Both agree with FR-020's "successful empty result (or zero counts and N/A as appropriate)". |

Older notes: none has regressed. These pass 2 fixes are intact: the account naming rule (line 8), "Flossing" in AC-014 line 252 and AC-042 line 639, AC-043's Berlin boundary (lines 654-666), the count units, the passwords on line 7, and the time order on line 11. These pass 1 fixes are intact too: the instant list on lines 13-18, the negative tests in AC-023, the own-goals cases in AC-032, the goal-history item AC-037, and the state, scope and free-text coverage. The restarts on lines 18, 423, 509 and 530 start a later attempt from the ending date. F009 FR-012 (specs/009-goal-changes/spec.md lines 662-668) allows that, because the start date is after the ending date and within a year. I recomputed the states, progress, consistency, streaks, last dates and expiries of AC-014, 016, 018, 020, 025, 027, 032, 034, 037 and 039 under the new Time convention, and all of them hold.

## Notes

### MAJOR-1: The Goals convention says a goal without a name of its own is shown by its habit's name alone, which contradicts F004 and F009
- **Where**: acceptance.md line 9 ("created a goal on it with no name of its own, so the goal is shown as "G""). Every assertion that names a goal relies on it: AC-014 line 254 ("exactly the goals "Morning yoga" and "Weekly yoga" are returned") and lines 255-257; AC-015 line 264; AC-032 lines 513-514 and 522-523; AC-037 lines 577-581, which lists goal-history entries by name and claims the order "then by name ... as in F009"; and the not-found items, which say the result contains "no goal name".
- **Against**:
  - F004 FR-010 (specs/004-goals/spec.md lines 714-716): "A goal without a name of its own MUST be named by the habit's current name, ", " and the goal's target text", for example "Cold shower, daily".
  - F004 US5-AS2 (line 420): a daily yes/no goal on the custom habit "Cold shower" is named "Cold shower, daily".
  - F009 FR-004 (specs/009-goal-changes/spec.md lines 603-608): the same rule for goals and attempts. F009's goal history orders by "the attempt's name (FR-004)" (line 705).
  - spec.md line 56: the existing report and history semantics of F009 remain unchanged.
  - spec.md FR-023 (line 226): the reads return "the goal's own optional name, its habit name (catalog or custom) and its count unit".
- **Continues**: pass 3 MAJOR-1, fourth reasoning bullet. Pass 3 warned that a goal without a name of its own is named "habit name + target text", so that AC-014 line 254 and AC-037's names would fail against a correct implementation. The revision chose exactly that arrangement, and it now states the opposite as a fact.
- **Reasoning**:
  - **The convention is wrong.** Under the existing rules, `fay`'s "Morning yoga" (yes/no, Monday, Wednesday and Friday) is named "Morning yoga, " plus its target text, never "Morning yoga" alone. Likewise "Journaling", "Walking" and "Reading" in AC-037 each carry ", " plus their target text.
  - **A faithful test fails against a correct implementation.** The test writer is told that the goal "is shown as "G"". So the writer will compare the goal's or attempt's name with "Morning yoga" or "Journaling". Any read that gives the existing F004/F009 name fails that comparison, the goal history (F009 FR-013/FR-015) above all.
  - **The order in AC-037 is still right, but only by chance.** The comma and target text sort the same way here.
  - **The items never say which name is meant.** spec.md FR-023 lists the own name, the habit name and the count unit as separate items. The criteria don't say whether a quoted name is matched against the habit name, the own name or the derived goal name. So the writer has to guess, which is the ambiguity pass 3 raised, now with a stated value that conflicts with the locked specs.

### MINOR-1: No item has a goal on a catalog habit or a goal with its own name, so FR-023's name fields and the catalog path are not discriminated
- **Where**: acceptance.md line 9 ("No item uses a catalog habit"; every goal has "no name of its own"). Every goal arrangement depends on it: AC-014, AC-015, AC-023 to AC-027, AC-031 to AC-033.
- **Against**:
  - spec.md FR-023 (line 226): the reads return "the goal's own optional name, its habit name (catalog or custom)".
  - FR-012 and FR-014 (lines 210-217): all of the user's goals.
  - F004 (specs/004-goals/spec.md line 11): goals are based on catalog or custom habits, the catalog being "the main path" (line 410).
  - The review rule that examples must fail for a plausible wrong implementation.
- **Continues**: new (a consequence of the rewritten Goals convention)
- **Reasoning**: The new free-text-free read views are new Application code (spec.md line 66). Two wrong implementations pass every item:
  - One that resolves the habit only among custom habits. It would leave out goals on catalog habits, or return no habit name for them.
  - One that drops the goal's own name.

  The showcase data that the demonstration relies on is mostly goals on catalog habits (HP-022; F004 line 79). AC-027 still shows that custom-habit goals are counted (US3-AS3). Nothing shows that goals on catalog habits are returned, or that a goal's own name is.

### MINOR-2: A read in a Given step has no instant after the Time rewrite
- **Where**: AC-029 line 469 ("And the range consistency from 2026-03-02 to 2026-03-03 is 50% (1 of 2)"), a Given step. Header line 11.
- **Against**: line 11 itself. It defaults only When steps (to 2026-03-11T12:00Z) and Then/And/But reads (to the latest When step's instant). It lists instants only for arranging actions (lines 13-18) and for setup without an instant. Constitution II: results are a function of the supplied time.
- **Continues**: new. The pass 3 wording ("every read happens at 2026-03-11T12:00:00Z") covered this read, and the rewrite dropped it.
- **Reasoning**:
  - **The instant matters.** The 2026-03-02 result becomes final when its grace period ends at 2026-03-05T00:00Z. The 2026-03-03 Failed result, recorded at 2026-03-03T20:00Z, becomes final at 2026-03-06T00:00Z. A read made right after the arranging records (the only time line 11's time order suggests) gives N/A, not 50% (1 of 2).
  - **The writer has to guess.** The precondition holds only if the writer picks a time on or after 2026-03-06T00:00Z, such as the When default. Line 11 doesn't say that.

## Summary
1 MAJOR, 2 MINOR. Both pass 3 MINOR notes are resolved: Then reads now follow the latest When step's instant, and AC-019 is a clean Examples table with its arrangement in the Given. The catalog-habit collision of pass 3 MAJOR-1 is gone, because custom-habit names are unique only per owner and every item uses its own accounts. No older note has regressed, and every recomputed figure holds. One blocker remains. The Goals convention says a goal with no name of its own "is shown as" its habit's name. F004 FR-010 and F009 FR-004 name such a goal "habit name, target text". So the name assertions in AC-014, AC-015, AC-032 and AC-037 would fail against a correct implementation, or the writer has to guess which name field is meant. The two MINOR notes are smaller gaps: the catalog-habit and own-name paths of FR-023 are no longer exercised, and AC-029's Given read has no instant.
