# Critic pass 1: features for 012-administration

**Verdict**: APPROVE
**Date**: 2026-12-05
**Reviewed**: tests/HT.AcceptanceTests/Features/F012/administration.feature (against specs/012-administration/acceptance.md, spec.md and ac/runs/translate-001/translation-report.md)

Fidelity check, done mechanically (read-only, scratch copies outside the repo):

- All 460 Given/When/Then/And steps of acceptance.md's 71 items are in the feature file, in the same order and byte-identical.
- All 119 Examples and data-table rows are cell-for-cell identical once whitespace is trimmed. This includes AC-063's data table and every `Examples:` table, and the separator rows are the only thing removed.
- All 71 scenario names equal the item headings. All tags equal the items' ids and traceability lists.
- The only prose inside items (AC-032 and AC-051) is kept verbatim as `#` comments.
- Every `<placeholder>` in the 27 Scenario Outlines has a column, and plain Scenarios have no placeholders.
- The file is UTF-8 with LF line endings, like F001 to F011.

No meaning was changed, added or dropped. No item is missing and no scenario lacks an item, which matches the report's "No issues". The notes below are coverage gaps that the feature file inherits from the locked acceptance criteria. The coverage table of acceptance.md doesn't acknowledge them.

## Notes

### MINOR-1: No deactivated-acting-user check for five of this slice's own use cases
- **Where**: administration.feature, AC-025 (lines 294-305), which checks only "lists feedback" and "reads the Open count". AC-027 row 02 (line 332) checks only "resolves". AC-045 row 02 (line 574) checks only "deactivates". AC-034 and AC-035 (lines 397-432) are titled "every reading/changing use case" but list seven and four use cases. In acceptance.md, Coverage rows FR-015, FR-025 and FR-031 (lines 151, 157, 160) carry no note.
- **Against**: spec.md FR-031 (lines 466-471): every use case that takes an acting user refuses a deactivated one, "checked right after 'You are not signed in.'". FR-015 (lines 420-422) and FR-025 (lines 448-450) put "This account is deactivated." second for every review and account-administration use case. SC-001 (lines 605-607) asks that "100% of use cases called with that account as acting user are refused".
- **Reasoning**: No scenario calls these with a deactivated acting user: reading one feedback item, reopening, saving a note, listing accounts and reactivating. Take an implementation that leaves the deactivated check out of any of them. It would give "Only administrators can review feedback." or "Only administrators can manage accounts." for a deactivated registered user, because the administrator check still refuses it. That is the wrong text and the wrong order, and every scenario would still pass. The same holds for the earlier-slice use cases outside AC-034/035's rows, such as goal creation, pause, excuse, ending a goal, suggesting a habit and changing the time zone or account name. The two titles claim "every". Neither the titles nor the coverage notes say the rows are a sample.

### MINOR-2: Trimming of a non-blank search text is never exercised
- **Where**: administration.feature searches "PHONE-X019" and "phone-X019" (lines 221, 224), "catalog CONT" (232), "   " (243, 593), "ACC-A-x046" (586), "adm-X048" (601), "anna kx049" and "spammyx049" (620-621), and "OlekX050" and "olek-X050" (628, 630). In acceptance.md, Coverage rows FR-010 and FR-020 (lines 146, 152) carry notes on other points only.
- **Against**: spec.md FR-010 (lines 409-410) and FR-020 (lines 427-428): the search matches text "containing the trimmed text".
- **Reasoning**: Every non-blank search has no leading or trailing spaces. The only searches with spaces at the edges are all spaces, and those check the "ignored" rule, not trimming. Take an implementation that tests `Contains(search)` on the untrimmed text, with only an `IsNullOrWhiteSpace` guard. It meets every scenario but finds nothing for " phone-X019 " in either list. The coverage table doesn't list this as unchecked.

### MINOR-3: The account list's default filter is never exercised
- **Where**: acceptance.md Conventions (line 81) defines "lists accounts" as FR-020's use case "with the filter All". Every account-list step in administration.feature therefore passes All, Active or Deactivated, for example lines 341, 583-586, 593, 615 and 636. Compare AC-022 (lines 247-256), which checks the feedback list's default with "with no filter and no search". Coverage row FR-020 (acceptance.md line 152) has no note on this.
- **Against**: spec.md FR-020 (line 427): "a filter All (the default), Active or Deactivated".
- **Reasoning**: FR-010's default (Open) has its own scenario, but FR-020's default (All) has none. Take an implementation whose account list defaults to Active when no filter is given, as a copy of the feedback list's "first option" default would. It passes every scenario. The gap isn't acknowledged, although the parallel feedback rule is covered.

## Summary
0 MAJOR, 3 MINOR. The feature file is a faithful, syntax-only translation of the locked acceptance criteria. Steps, tables, names, tags and comments were verified identical item by item, and the Outlines' placeholders and columns are consistent. Nothing blocks step-definition writing. The three notes are coverage gaps that the translation inherits from acceptance.md: the deactivated refusal is checked for only some of this slice's use cases, search trimming has no example, and the account list's default filter has no example. They weaken how well the criteria tell a correct implementation from a wrong one, but they don't contradict any requirement.
