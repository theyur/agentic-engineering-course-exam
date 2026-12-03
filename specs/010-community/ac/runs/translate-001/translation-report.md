# Translation report — F010 / translate-001

## Build

success, 1 attempt, no remaining errors.

## Items

| AC id | Status (translated / issue) | Scenario name |
|---|---|---|
| AC-001 | translated | A new account does not take part and has no public display name |
| AC-002 | translated | Taking part saves the name, and a participant without goals is in no band yet |
| AC-003 | translated | The public display name is saved trimmed |
| AC-004 | translated | An empty or blank name is refused and nothing changes |
| AC-005 | translated | A name of 30 characters after trimming is saved, one of 31 is refused |
| AC-006 | translated | A name with "@" is refused, after the length check |
| AC-007 | translated | A name another account holds is taken, ignoring case and surrounding spaces |
| AC-008 | translated | A participant's own name is not taken by themselves |
| AC-009 | translated | A rename frees the old name |
| AC-010 | translated | Turning participation off keeps the name and the private history |
| AC-011 | translated | Turning participation off skips the name checks and keeps the stored name |
| AC-012 | translated | A former participant's name stays reserved |
| AC-013 | translated | A former participant takes part again with the kept name |
| AC-014 | translated | An administrator cannot read or change participation |
| AC-015 | translated | An administrator's refused attempt stores no name |
| AC-016 | translated | The anonymous visitor cannot read or change participation |
| AC-017 | translated | Ten counted results with nine Met give "90%+"; Pending results are not counted |
| AC-018 | translated | Nine counted results are not enough for a band |
| AC-019 | translated | The band limits are taken exactly |
| AC-020 | translated | No rounding before comparing with a band limit |
| AC-021 | translated | An Excused commitment is not counted |
| AC-022 | translated | The window is the 30 dates before the current date, and paused days are not counted |
| AC-023 | translated | The counted results of all goals are taken together |
| AC-024 | translated | Results of several goals are not rounded either |
| AC-025 | translated | Results of goals on custom habits are not counted |
| AC-026 | translated | An ended attempt's results count; its ending date belongs to no attempt |
| AC-027 | translated | A correction shows on the next read |
| AC-028 | translated | A participant who turns participation off leaves the bands at once |
| AC-029 | translated | Taking part again brings the participant back with the kept history |
| AC-030 | translated | Results dated before the first opt-in count at once |
| AC-031 | translated | A registered user who does not take part is in no band |
| AC-032 | translated | Names within a band are in alphabetical order, ignoring case |
| AC-033 | translated | A participant reads their own band |
| AC-034 | translated | The window moves with the read time |
| AC-035 | translated | A per-week period is placed in the window by its Sunday |
| AC-036 | translated | Each goal's window is on its own timeline |
| AC-037 | translated | The results of each attempt count; the dates between two attempts do not |
| AC-038 | translated | A rename shows in the bands on the next read |
| AC-039 | translated | Five contributors give the habit's band and count |
| AC-040 | translated | Four contributors give "Insufficient community data" |
| AC-041 | translated | One contributor gives "Insufficient community data" |
| AC-042 | translated | A registered user who does not take part is no contributor |
| AC-043 | translated | A participant in no band is no contributor |
| AC-044 | translated | A contributor needs a counted result on the habit; a Pending one is not enough |
| AC-045 | translated | A goal on a custom habit of the same name does not contribute |
| AC-046 | translated | The habit's aggregate is the mean of its contributors' community consistencies |
| AC-047 | translated | A contributor's goals on the habit are taken together |
| AC-048 | translated | A contributor who turns participation off leaves the count at once |
| AC-049 | translated | An Unpublished catalog habit has no performance, but its goals still count in the bands |
| AC-050 | translated | The list holds every Published catalog habit in name order, and below the minimum all entries are alike |
| AC-051 | translated | A Draft catalog habit and an unknown identifier have no performance |
| AC-052 | translated | Visitors, registered users and administrators read the same community views |
| AC-053 | translated | The band summary counts only participants in a band |
| AC-054 | translated | With no participant in a band, every band is empty and every habit has insufficient data |
| AC-055 | translated | No private value of a participant appears in any community view |
| AC-056 | translated | The bands carry no percentage, result count or streak of a participant |
| AC-057 | translated | A registered user reads only their own participation |
| AC-058 | translated | A participant who turns participation off is absent from bands, band counts and contributors |
| AC-059 | translated | Taking part does not change a goal's report |
| AC-060 | translated | Demo community loading creates `demo8@example.com` to `demo15@example.com` and names nothing else in its results |
| AC-061 | translated | The demo bands hold on every day of the week |
| AC-062 | translated | The demo catalog habit performance holds on every day of the week |
| AC-063 | translated | The demo participations |
| AC-064 | translated | Running demo community loading again changes nothing |
| AC-065 | translated | Without a valid demo password demo community loading creates nothing |
| AC-066 | translated | `demo1@example.com` to `demo7@example.com` do not take part |
| AC-067 | translated | A demo account whose public display name is taken is not created |
| AC-068 | translated | A goal on a catalog habit that is not Published is left out |
| AC-069 | translated | A catalog habit published again shows its performance again |
| AC-070 | translated | A public display name may equal another account's account name |
| AC-071 | translated | Each result is judged by the settings of its date |
| AC-072 | translated | An existing demo email is left unchanged and the other demo accounts are still created |

## Issues

No issues.

## Interpretations

- All items: the leading "- " list markers were dropped and each line starts with its Gherkin keyword (Given / When / Then / And), indented under its scenario. The step text after the keyword is copied verbatim, backticks and double quotes included (for example `` `anna-X002@example.com` `` and "Anna K.X002").
- All items: the item's heading `AC-NNN (refs) Title` became the tags `@AC-NNN` plus one tag for each traceability reference, and `Title` became the scenario name. The feature is tagged `@F010` and its title is "Community", the spec's feature name.
- AC-004, AC-005, AC-006, AC-007, AC-008, AC-011, AC-014, AC-016, AC-019, AC-020, AC-026, AC-046, AC-047, AC-051, AC-061, AC-062, AC-065: the item's `Examples:` table made it a `Scenario Outline`. The Markdown separator row `|---|` was dropped and the cells were padded for alignment. Every column and cell value was kept verbatim, including columns that no step uses (for example "Met of 10 counted", "counted", "mean", "Eva on the habit"). Placeholders such as `<first yes>`, `<last yes>`, `<end time>` and `<second start>` match their column headers exactly.
- AC-004, AC-005, AC-007, AC-011, AC-014, AC-016: quoted cell values with spaces inside the quotes (`"   "`, `"  X005R03…  "`, `"  anna k.x007r03  "`, `takes part as ""`) were kept as they are. Gherkin trims only the whitespace outside the quotes. A Grep check confirmed the written-out lengths: AC-005 rows 01/02/03 have 30/31/30 characters (row 03 inside two spaces on each side), AC-006 row 03 has 31 with "@" eighth, and AC-011 row 03 has 31.
- AC-014, AC-016, AC-026: a whole action or check sits in one Examples column (`<action>`, `<placement>`) because the item puts it in its table. The step is `When ... <action>` / `Then <placement>`, as the item writes it.
- AC-016: the item has no Given step, so the scenario has none (the When and Then are present).
- AC-019 row 08: substituting `<records>` gives "... started 2026-11-18 and no record". That is the item's own wording and was not changed.
- AC-005, AC-006, AC-011, AC-014, AC-016, AC-017, AC-020, AC-022 to AC-025, AC-034 to AC-037, AC-046, AC-047, AC-052, AC-055, AC-058, AC-061, AC-062, AC-068, AC-071, AC-072: the item's explanatory paragraph under its steps or table was kept as `#` comment lines (after the steps, or just before `Examples:`), not as description text, so no step is lost or added. In the comments of AC-035 and AC-061 the en dash "–" and the minus sign in "R − 30" were written as ASCII "-". The comments are not steps; the step texts keep their original characters (AC-058's "C − 1" uses the original minus sign).
- AC-069, AC-072: the parenthetical references "(slice 2)" and "(slice 6's overview use case)" are part of the step text as the item writes it, so they were kept verbatim.
- Golden samples: no item names a golden sample, so none was checked. The folder `tests/HT.AcceptanceTests/Samples/F010/` does not exist.
