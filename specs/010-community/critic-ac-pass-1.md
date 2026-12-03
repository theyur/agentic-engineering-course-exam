# Critic pass 1: ac for 010-community

**Verdict**: REVISE
**Date**: 2026-11-28
**Reviewed**: specs/010-community/acceptance.md (no golden samples: `tests/HT.AcceptanceTests/Samples/F010` does not exist and acceptance.md names none)

## Notes

### MAJOR-1: AC-055's exclusion check runs over the whole shared database and will fail on other features' data
- **Where**: acceptance.md AC-055, line 847 ("none of them contains `privacy-check-X055@example.com`, "Hidden Name", "Secret goal", "Secret habitX055", "secret note", "777" or "pages""), applied to "the catalog habit performance list" read in line 846.
- **Against**: spec.md "What acceptance tests can reach", Test data, **Checks**: the list "is checked by inclusion, exclusion, band and relative order of the scenario's own names and habits, never by totals over the whole database"; FR-012 (the list holds *every* Published catalog habit of the database); ADR 0003 (one database shared by all features in one run; the locked F001 to F009 scenarios run in the same run, acceptance.md Coverage FR-018 note); ADR 0014 line 18 (`HabitId` is a `Guid` created by `Guid.NewGuid()`).
- **Reasoning**: The check is not limited to the scenario's own names; it searches every entry of a list that contains every Published catalog habit in the shared database. Locked F002 publishes catalog habits named `A005 <n> Morning pages` (specs/002-habit-catalog/acceptance.md line 194). Whenever F002 data is still in the database when AC-055 runs, the list contains "pages" and AC-055 fails, though the implementation is correct. Only a reset scenario that happens to run first prevents this, and the order in which scenarios run is not guaranteed. "777" carries a similar risk. The item does not say whether an entry's catalog habit identifier counts as part of "them". If it does, any of the many random `Guid` identifiers in the list can contain "777". With one identifier per Published habit across F002 to F010, that is likely. So this item would fail for a correct implementation, and it cannot be fixed once locked without an unlock.

### MINOR-1: FR-002's check order is not tested for role versus name
- **Where**: AC-014 (rows 02 and 03 use the valid name "Admin NameX014R02" or no name), AC-016 (row 02 uses the valid "Visitor X016R02"), AC-006 row 03.
- **Against**: FR-002 ("The checks, in order, stopping at the first that fails": 1 not signed in, 2 administrator, then 3 to 6 on the name).
- **Reasoning**: Every refusal for an administrator or an anonymous visitor uses a name that passes checks 3 to 6. An implementation that validates the name before checking the role would still pass AC-014 and AC-016. Only the length-before-"@" order (AC-006 row 03) is tested.

### MINOR-2: AC-037's figures do not test the claim that the date with no attempt is left out
- **Where**: AC-037 title ("the date between two attempts does not [count]") and note (lines 623-624); Edge cases list, line 199 ("AC-037 (the date between two attempts)").
- **Against**: Edge Cases ("Results that belong to no attempt (the ending date of an attempt and later, the dates between attempts) are never counted"); spec ADR 0025 citation in "Decisions this slice cites".
- **Reasoning**: If 2026-11-16 were counted (Missed, no record), the participant would have 10 of 19 (52.63%), still "50%+". The item gives the same outcome either way. Its only date with no attempt is also the ending date, which AC-026 row 02 already tests. No item arranges a gap of one or more dates strictly between an ending and a later attempt's start. The edge-case mapping claims a case the figures do not test.

### MINOR-3: AC-055 attaches the note and the amount to a goal that never enters any community figure
- **Where**: AC-055, lines 840-841 (the amount 777, the unit `pages` and the note "secret note" are all on the custom-habit goal).
- **Against**: FR-016 ("No email, account name, goal name, target, record, amount, note, excusal or pause reason, ending note or custom habit name MUST appear"); US5-AS1; the acceptance-criteria rule that examples must fail for a plausible wrong implementation.
- **Reasoning**: Custom-habit goals are excluded from every community computation (FR-013). So a projection that leaked notes or amounts of the goals that *are* counted (the `YogaX055` goal) would pass this item. FR-016's target, excusal or pause reason and ending note are not checked by any item, and the Coverage row for FR-016 does not mention this partial coverage.

### MINOR-4: "each Published catalog habit once" is not tested for a habit with contributors
- **Where**: AC-050 (lines 777-781, "contains"), AC-062 (lines 927-931, "contains"), AC-054 (line 834, "exactly one entry", but a habit with no contributor).
- **Against**: FR-012 ("MUST hold every Published catalog habit once").
- **Reasoning**: The only check for exactly one entry is in AC-054, where the habit has no contributor. A plausible join bug repeats an entry once per contributor or per goal. It would pass AC-050 (`YogaX050`, 5 contributors) and AC-062 (`Reading`, 6 contributors), because they check only "contains".

### MINOR-5: Edge cases and requirements that the API can reach are left unchecked without a valid reason
- **Where**: Edge cases list, line 201 ("A settings change within the window: not checked; spec.md gives no figure"), line 204 ("Published again: not checked"), lines 208-209 (public display name equal to another account's account name: "nothing in the use cases compares them"); Coverage row FR-031.
- **Against**: Edge Cases (a settings change "as in the goal's own report"; "Published again, it shows again, computed on read"; a name equal to another account's account name is "allowed"); FR-031 ("An existing account of one of those emails is left unchanged ... and the others are still created"); acceptance-criteria rule (covered, or listed as not testable through the API with a reason).
- **Reasoning**: All of these can be reached through use cases that earlier slices provide: slice 8's goal change, slice 2's publish, registration with an account name, and registering one demo email before the demo task runs. "No figure in spec.md" and "nothing compares them" are not reasons why the API cannot test them. A uniqueness check that wrongly includes account names is plausible. For FR-031, only the full re-run (AC-064) is tested. A single pre-existing demo email, with the other accounts still created and that account's data untouched, is never arranged, and the Coverage note does not list it as unchecked.

### MINOR-6: The conventions disagree with some items
- **Where**: Conventions lines 25-28 ("The names of AC-005 and AC-006 are written out in full and unique to their row"; "AC-060 to AC-068 ... only the registered user of AC-067 has a suffix"); AC-006 rows 01-02 and AC-011 row 02; AC-068 line 999; Edge cases line 204; titles of AC-061 and AC-062.
- **Against**: Internal consistency; spec.md Test data ("except to the registered user that US6-AS8 creates").
- **Reasoning**: "anna@example.com" is used in both AC-006 row 01 and AC-011 row 02, and "Anna @ home" has no suffix, so these names are not unique to their row. AC-068 uses `admin-X068@example.com`, a suffixed account, although the conventions say only AC-067's registered user has a suffix. The edge-case list maps "A catalog habit unpublished later" to AC-068, but AC-068 unpublishes `Yoga` *before* demo community loading runs. AC-061 and AC-062 are titled "on every weekday", but their rows include Saturday 2026-12-05 and Sunday 2026-12-06.

### MINOR-7: AC-036's note leaves out one Pending date in the window
- **Where**: AC-036 note, lines 609-611.
- **Against**: FR-006 (the window is the 30 dates before the goal's current date); spec "Earlier behaviour" States (a daily result becomes final 48 hours after it ends).
- **Reasoning**: At 2026-12-01 01:00 NZDT the window is 2026-11-01 to 2026-11-30. The note lists 2026-11-20 to 2026-11-28 as final and 2026-11-29 as Pending. It does not mention 2026-11-30, which is also in the window and also Pending (it ended 2026-12-01 00:00 local). The count of 9 and the outcome are still correct, but the note's list of dates in the window is incomplete.

## Summary
1 MAJOR, 7 MINOR. The arithmetic is correct throughout: every band, mean, count, weekday and character length I checked matches FR-006 to FR-015 and FR-031, including AC-019, AC-020, AC-022 to AC-026, AC-034 to AC-037, AC-046, AC-047, AC-052, AC-061, AC-062 and AC-068, and the 30/31-character names of AC-005, AC-006 and AC-011. Every FR and every acceptance scenario is mapped, and the page scenarios are listed as not testable through the API, with reasons. The blocking problem is AC-055. It checks for absent strings across the whole shared database, against the spec's own Checks rule. "pages" is already in a Published catalog habit of locked F002, and random `Guid` identifiers may contain "777", so the item would fail for a correct implementation. The minor notes are about discrimination (check order, the date with no attempt, privacy values on a goal that is never counted, duplicate list entries), cases the API can reach that are left unchecked, and wording that disagrees between the conventions and the items.
