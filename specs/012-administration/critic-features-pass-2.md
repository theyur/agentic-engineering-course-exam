# Critic pass 2: features for 012-administration

**Verdict**: APPROVE
**Date**: 2026-12-05
**Reviewed**: tests/HT.AcceptanceTests/Features/F012/administration.feature (translation run translate-002), against specs/012-administration/acceptance.md, spec.md and ac/runs/translate-002/translation-report.md

I checked fidelity mechanically, read-only, with scripts kept in the session scratchpad outside the repo:

- acceptance.md has 71 items and the feature file has 71 scenarios. No item lacks a scenario and no scenario lacks an item, which matches the report's "No issues".
- All 466 Given/When/Then/And steps are in the same order and identical byte for byte. All 126 Examples and data-table rows are identical cell for cell once whitespace is trimmed.
- All scenario names equal the item headings, including the five headings rewritten in this iteration: AC-020, AC-025, AC-034, AC-035 and AC-046. Every tag line equals `@<id>` followed by the item's traceability list.
- AC-032 and AC-051 keep their explanatory prose word for word as a `#` comment. The comment now sits before the steps instead of after them, which is only a syntax change, and AC-032's two-line paragraph is joined into one line.
- Every `<placeholder>` has a column, and plain Scenarios have no placeholders or Examples. In every Examples row, each `X<item>R<nn>` suffix matches its own item and the row's `n`. Outside the tables, every `X<item>` suffix matches its own item.
- `ac/sources.lock` hashes match the current acceptance.md (`5c7100a7…`) and spec.md (`9c463aea…`). The file is UTF-8 without a BOM and ends with a newline. It has CRLF line endings, as F011's `suggest-for-catalog.feature` does in this checkout.

## Previous notes: resolution status
| Previous note | Status (Resolved / Partly / Unresolved) | Evidence |
|---|---|---|
| MINOR-1 (no deactivated-acting-user check for five of this slice's use cases; "every" titles on AC-034/035) | Resolved | AC-025 (feature lines for `@AC-025`; acceptance.md lines 535-558) now has nine rows. They cover every review use case (FR-010 list, FR-014 Open count, FR-011 read, FR-012 resolve and reopen, FR-013 note) and every account use case (FR-020 list, FR-023 deactivate, FR-024 reactivate), each expecting "This account is deactivated." from a registered user, so the text also proves the check comes before the administrator check. The AC-034/035 titles no longer say "every". The Coverage row FR-031 (line 160) now says AC-025 covers every use case of this slice and AC-034/035 check "a sample of the earlier use cases". That rationale holds: SC-001 (spec.md lines 605-607) asks for 100% refusal "in every test that checks them", and US3-AS5 (lines 274-276) gives the earlier use cases only as examples. A remaining weakness in two of the new rows is MINOR-1 below. |
| MINOR-2 (trimming of a non-blank search never exercised) | Resolved | AC-020's last step searches "  Please add rowing X020  " (acceptance.md line 471), and AC-046 searches "  acc-a-X046  " (line 867). In both, the match exists only if both sides are trimmed: the message ends at "X020", and the email has "@" right after "X046". So an untrimmed `Contains`, and also a one-sided trim, finds nothing. |
| MINOR-3 (the account list's default filter never exercised) | Resolved | AC-046 (line 868) adds "listing accounts with no filter and no search lists `acc-a-X046…` and `acc-b-X046…`", where `acc-a` is deactivated and `acc-b` is active. A default of Active drops `acc-a`, and a default of Deactivated drops `acc-b`. This is the same "no filter" wording AC-022 uses for the feedback list. |

No older note has regressed. Pass 1 had no notes on fidelity, and the mechanical checks above still find no fidelity difference.

## Notes

### MINOR-1: The "nothing changed" checks of AC-025 rows 05 and 09 cannot detect a change
- **Where**: administration.feature, `@AC-025`, the Examples rows `| 05 | reopens the item from …R05… |` and `| 09 | reactivates \`fb-X025R09@example.com\` |`, together with the steps "And the item's administrator reads the item from …: it gives the state "Open" and "no note"" and "And the item's administrator lists accounts: the account row of … gives the state "Active"". These are acceptance.md lines 543-544, 554 and 558.
- **Against**: spec.md FR-031 (line 467), under which a deactivated acting user is refused "and change nothing". Compare AC-042 and AC-043 row 03 (acceptance.md lines 807, 824): they deactivate the target first, so the expected "Deactivated" state shows that a refused reactivation did not happen.
- **Continues**: new. Rows 05 and 09 were added in this iteration.
- **Reasoning**: In row 05 the item is already Open, so a reopen the implementation wrongly carried out would leave it "Open". In row 09 the target is already Active, so a reactivation it wrongly carried out would leave it "Active". In both rows the After step has the same outcome either way. The pattern exists already in AC-023 and AC-024 row 04 (reopening an Open item), but AC-042 and AC-043 show the author arranging a state that can be observed for exactly this case. The result text still proves the order of the checks, which is the claim in the title. Only FR-031's "change nothing" part goes unobserved for these two use cases, and the coverage table doesn't say so.

### MINOR-2: The feature's @FR tags and the Coverage table disagree for three requirements
- **Where**: administration.feature tags `@AC-042 @FR-020 @FR-025 @US3-AS10`, `@AC-043 @FR-020 @FR-025 @US3-AS10`, `@AC-058 @FR-033 @US4-AS3` and `@AC-060 @FR-032`. These come from acceptance.md headings at lines 792, 809, 982 and 1005.
- **Against**: the acceptance.md Coverage rows. FR-020 (line 152, rewritten in this iteration) lists AC-025, AC-046, AC-047, AC-048 and AC-050, but not AC-042 or AC-043, which carry @FR-020. FR-021 (line 153) lists AC-060, but AC-060 has no @FR-021 tag. FR-024 (line 156) lists AC-058, but AC-058 has no @FR-024 tag.
- **Continues**: new. I found it by comparing every Coverage row with the feature's tags. These are the only three mismatches.
- **Reasoning**: The tags faithfully mirror the item headings, so this is not a translation error. But the two traceability views of the same feature now differ. Filtering the scenarios by `@FR-020` returns the list refusals of AC-042/043, which the FR-020 coverage row doesn't name. Filtering by `@FR-021` or `@FR-024` leaves out AC-060's account-row check and AC-058's reactivation, although the coverage table counts both. Anyone tracing a failing scenario back to a requirement, or a requirement to its scenarios, gets different answers depending on which view they use.

## Summary
0 MAJOR, 2 MINOR. The feature file is still a syntax-only translation of the revised, locked acceptance.md. Steps, table cells, scenario names, tags, comments, placeholders and per-row suffixes all match, and the source hashes match the lock. All three notes of pass 1 are resolved. AC-025 now checks every review and account use case of this slice, AC-020 and AC-046 exercise two-sided trimming, and AC-046 pins the account list's default filter to All. The rationale that AC-034/035 are a sample of the earlier use cases is stated in the coverage table and fits SC-001's wording. The two remaining notes are small: two new AC-025 rows whose "nothing changed" check cannot fail, and three traceability mismatches between tags and the coverage table. Neither blocks writing the step definitions.
