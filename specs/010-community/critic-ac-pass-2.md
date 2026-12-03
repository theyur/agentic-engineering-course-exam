# Critic pass 2: ac for 010-community

**Verdict**: APPROVE
**Date**: 2026-11-28
**Reviewed**: specs/010-community/acceptance.md (no golden samples: `tests/HT.AcceptanceTests/Samples/F010` does not exist and acceptance.md names none)

## Previous notes: resolution status
| Previous note | Status (Resolved / Partly / Unresolved) | Evidence |
|---|---|---|
| MAJOR-1 (AC-055 exclusion check over the whole shared database) | Resolved | AC-055 line 872 now checks only "the entry of "PaulaX055" in the bands, the list entries of `YogaX055` and `ReadingX055`, and the performances of `YogaX055` and `ReadingX055`", and the catalog habit identifier is excluded. The note at lines 874-877 cites spec "Checks". None of the forbidden strings can come from another feature's data in these entries: the names are `PaulaX055`, `YogaX055` and `ReadingX055`, and the counts are 5 or none. |
| MINOR-1 (role before name not tested) | Resolved | AC-014 rows 04 (`""`) and 05 (`"admin@example.com"`), lines 397-400, and AC-016 row 04 (`""`), lines 421-423. A check of the name before the role would return "Enter a public display name." or "...cannot contain @." in these rows. |
| MINOR-2 (AC-037 does not test the date with no attempt) | Resolved | AC-037, lines 630-640: ended 2026-11-16, new attempt from 2026-11-18, so 2026-11-17 is a gap date. Checked: 12 of 17 = 70.59% ("70%+"). Counting only 2026-11-17 gives 12 of 18 = 66.67% ("50%+"), so the gap date alone changes the band. ADR 0025 allows a new attempt "from today on and after the ending date". |
| MINOR-3 (AC-055 private values on a goal that is never counted) | Resolved | The amount 777, the unit `pages`, the goal name and the note are now on the counted `YogaX055` goal (lines 856-857). The excusal reason, pause reason, ending note and "Abandoned" are on the counted `ReadingX055` goal (lines 858-862). Checked: Yoga 10 of 10, Reading 7 of 7 (2026-11-20 Excused while Due, as ADR 0024 allows; 2026-11-21 and 2026-11-22 Paused; 2026-11-28 is the ending date), Paula 17 of 17, so `YogaX055` has 5 contributors. The record amount 777 is within slice 5's 0 to 9999 limit. |
| MINOR-4 ("once" not tested for a habit with contributors) | Resolved | AC-050 line 797 (`PilatesX050` has 2 contributors, `YogaX050` has 5) and AC-062 line 959 (`Reading` has 6) now require exactly one entry each. |
| MINOR-5 (edge cases the API can reach left unchecked; FR-031's single existing email) | Partly | New items: AC-069 (published again), AC-070 (equal to an account name), AC-071 (settings change; checked: 6 of 10, with the version effective from the next date as ADR 0025 Decision gives) and AC-072 (one existing demo email). The edge-case list at lines 208-216 is updated. What remains is that AC-072 checks only part of "left unchanged" (see MINOR-2 below). |
| MINOR-6 (conventions disagree with items) | Resolved | Lines 25-31 now say refused or ignored names are never stored, so they need no suffix and may repeat. They also list the suffix exceptions of AC-067, AC-068 and AC-072. The rationale is sound. Every unsuffixed repeated name ("", "   ", "anna@example.com", "Anna @ home", "admin@example.com") fails check 2, 3 or 5, which run before the uniqueness check 6 (FR-002). So even an implementation that wrongly stored one could not make another item's result change. The edge-case list (line 210) now describes AC-068 correctly, and the titles of AC-061 and AC-062 say "every day of the week". 2026-11-30 to 2026-12-06 is Monday to Sunday. |
| MINOR-7 (AC-036 note missing a Pending date) | Resolved | Lines 623-626 now list 2026-11-29 and 2026-11-30 as Pending. Checked: the read is at 2026-12-01 01:00 NZDT, so the dates through 2026-11-28 are final: 7 Met and 2 Missed, 9 counted. With UTC dates, 2026-10-31 is added: 8 of 10 ("70%+"). |

No older note has regressed. The only earlier pass is pass 1.

## Notes

### MINOR-1: Two AC headers name an FR that the Coverage table does not list them under
- **Where**: acceptance.md, Coverage rows FR-002 (line 115) and FR-008 (line 121); headers of AC-009 (line 329, "FR-002; FR-003; US1-AS8") and AC-024 (line 505, "FR-007; FR-008").
- **Against**: Internal consistency of the Coverage table with the item headers. The acceptance-criteria rule requires every FR-NNN to map to its AC items.
- **Continues**: new
- **Reasoning**: I cross-checked every header tag against the Coverage table. Only these two pairs differ: AC-009 is missing from the FR-002 row, and AC-024 is missing from the FR-008 row. Neither FR is left uncovered, but the table and the headers disagree about which items cover them.

### MINOR-2: AC-072 checks "left unchanged" only through the participation of the existing account
- **Where**: AC-072, lines 1073-1082 (the only check on `demo9@example.com` itself is "reading the participation ... gives "not taking part" and no public display name", line 1078); Coverage row FR-031, line 133.
- **Against**: FR-031 ("An existing account of one of those emails is left unchanged (result "already exists" ...; none of its private data is read or changed, ADR 0013)"); US6-AS5 ("nothing of those accounts is read or changed").
- **Continues**: MINOR-5 (pass 1, the FR-031 part: "that account's data untouched")
- **Reasoning**: An "ensure the demo user exists" implementation could reset the existing account's password to the demo password, or add demo9's goals and records without its participation. Both are plausible wrong implementations. Either one passes AC-072: the results check covers only result texts, the bands check sees nothing of a non-participant, and the participation check passes as long as participation is untouched. No step signs in to `demo9@example.com` with its own password `walking42` after the run, and no step reads its goals. The FR-031 Coverage note does not list this partial check among the unchecked points.

## Summary
0 MAJOR, 2 MINOR. Every pass 1 note is resolved except MINOR-5, which is partly resolved. The blocking AC-055 problem is fixed: the exclusion check is now limited to the item's own entries, the identifiers are excluded, and the private values sit on goals that are counted. I recomputed the figures of every new or rewritten item: AC-014, AC-016, AC-036, AC-037, AC-050, AC-055, AC-062 and AC-069 to AC-072, plus the demo bands and aggregates of AC-061, AC-062, AC-068 and AC-072. All of them match FR-006 to FR-015, FR-031, ADR 0024 and ADR 0025. The names of AC-005, AC-006 and AC-011 have the stated lengths of 30 and 31 characters. The author's rationale for unsuffixed refused names holds, because check order keeps them from ever reaching the uniqueness check. The two remaining notes are a Coverage cross-reference slip and a partial check of FR-031's "left unchanged". Neither blocks the translation step.
