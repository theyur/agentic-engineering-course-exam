# AC results

## Current feature (F010)

Total: 116 · passed: 49 · failed: 34 · pending: 33 · skipped: 0

| Feature | Scenario | Tags | Outcome | Duration |
|---|---|---|---|---|
| F010 | An Excused commitment is not counted | @F010 @AC-021 @FR-008 @US2-AS5 | failed | 00:00:00.1900605 |
| F010 | Turning participation off skips the name checks and keeps the stored name(n: "03", name: "\"X011R03nnnnnnnnnnnnnnnnnnnnnnnn\"", __pickleIndex: "20", exampleTags: []) | @F010 @AC-011 @FR-002 | failed | 00:00:00.1651131 |
| F010 | Each goal's window is on its own timeline | @F010 @AC-036 @FR-006 | pending | 00:00:00.2210319 |
| F010 | An administrator cannot read or change participation(n: "01", action: "reads the participation", __pickleIndex: "25", exampleTags: []) | @F010 @AC-014 @FR-002 @FR-005 @US1-AS12 @US5-AS4 | pending | 00:00:00.0874024 |
| F010 | A name with "@" is refused, after the length check(n: "01", name: "\"anna@example.com\"", result: "\"The public display name cannot contain @.\"", __pickleIndex: "8", exampleTags: []) | @F010 @AC-006 @FR-002 @US1-AS6 | failed | 00:00:00.0747825 |
| F010 | Without a valid demo password demo community loading creates nothing(n: "01", password: "with no demo password", result: "no demo password configured", __pickleIndex: "107", exampleTags: []) | @F010 @AC-065 @FR-031 @US6-AS6 | passed | 00:00:00.8264420 |
| F010 | Taking part does not change a goal's report | @F010 @AC-059 @FR-018 | passed | 00:00:00.2196193 |
| F010 | The demo bands hold on every day of the week(n: "07", time: "2026-12-06T10:00:00Z", __pickleIndex: "97", exampleTags: []) | @F010 @AC-061 @FR-031 @US6-AS2 | passed | 00:00:01.1020797 |
| F010 | A contributor's goals on the habit are taken together(n: "02", secondStart: "2026-11-08", evaOnTheHabit: "10 of 30 (mean 86.67%)", band: "\"70%+\"", __pickleIndex: "76", exampleTags: []) | @F010 @AC-047 @FR-014 @US3-AS8 | passed | 00:00:00.7058053 |
| F010 | The demo bands hold on every day of the week(n: "05", time: "2026-12-04T10:00:00Z", __pickleIndex: "95", exampleTags: []) | @F010 @AC-061 @FR-031 @US6-AS2 | passed | 00:00:01.1039241 |
| F010 | Running demo community loading again changes nothing | @F010 @AC-064 @FR-031 @US6-AS5 | passed | 00:00:01.0937136 |
| F010 | Turning participation off keeps the name and the private history | @F010 @AC-010 @FR-002 @FR-003 @FR-018 @US1-AS9 | failed | 00:00:00.2100341 |
| F010 | A contributor's goals on the habit are taken together(n: "01", secondStart: "2026-11-18", evaOnTheHabit: "10 of 20 (mean exactly 90%)", band: "\"90%+\"", __pickleIndex: "75", exampleTags: []) | @F010 @AC-047 @FR-014 @US3-AS8 | passed | 00:00:00.6572146 |
| F010 | A name of 30 characters after trimming is saved, one of 31 is refused(n: "01", name: "\"X005R01nnnnnnnnnnnnnnnnnnnnnnn\"", result: "\"You take part in community comparison.\"", participation: "\"taking part\" and the public display name \"X005"···, __pickleIndex: "5", exampleTags: []) | @F010 @AC-005 @FR-002 @US1-AS5 | failed | 00:00:00.0980953 |
| F010 | An administrator cannot read or change participation(n: "02", action: "takes part as \"Admin NameX014R02\"", __pickleIndex: "26", exampleTags: []) | @F010 @AC-014 @FR-002 @FR-005 @US1-AS12 @US5-AS4 | failed | 00:00:00.0958524 |
| F010 | A correction shows on the next read | @F010 @AC-027 @FR-004 @US2-AS10 | passed | 00:00:00.3859298 |
| F010 | A name another account holds is taken, ignoring case and surrounding spaces(n: "01", name: "\"anna k.X007R01\"", __pickleIndex: "11", exampleTags: []) | @F010 @AC-007 @FR-002 @US1-AS7 | failed | 00:00:00.1899186 |
| F010 | The demo participations | @F010 @AC-063 @FR-031 @US6-AS4 | passed | 00:00:01.2906462 |
| F010 | The anonymous visitor cannot read or change participation(n: "04", action: "takes part as \"\"", __pickleIndex: "34", exampleTags: []) | @F010 @AC-016 @FR-001 @FR-002 @US1-AS13 | failed | 00:00:00.0002679 |
| F010 | The habit's aggregate is the mean of its contributors' community consistencies(n: "01", lastYes: "2026-11-17", evasMetOf20: "10", mean: "exactly 90% (100, 100, 100, 100, 50)", band: "\"90%+\"", __pickleIndex: "73", exampleTags: []) | @F010 @AC-046 @FR-014 @US3-AS7 | passed | 00:00:01.1293741 |
| F010 | An ended attempt's results count; its ending date belongs to no attempt(n: "01", endTime: "2026-11-28T10:00:00Z", counted: "2026-11-18 to 2026-11-27, 9 of 10", placement: "\"Priya S.X026R01\" is in \"90%+\"", __pickleIndex: "52", exampleTags: []) | @F010 @AC-026 @FR-006 @US2-AS9 | pending | 00:00:00.2448819 |
| F010 | An administrator cannot read or change participation(n: "04", action: "takes part as \"\"", __pickleIndex: "28", exampleTags: []) | @F010 @AC-014 @FR-002 @FR-005 @US1-AS12 @US5-AS4 | failed | 00:00:00.0834322 |
| F010 | A name with "@" is refused, after the length check(n: "02", name: "\"Anna @ home\"", result: "\"The public display name cannot contain @.\"", __pickleIndex: "9", exampleTags: []) | @F010 @AC-006 @FR-002 @US1-AS6 | failed | 00:00:00.0757060 |
| F010 | Without a valid demo password demo community loading creates nothing(n: "02", password: "with the demo password `abc`", result: "demo password does not meet the password rule", __pickleIndex: "108", exampleTags: []) | @F010 @AC-065 @FR-031 @US6-AS6 | passed | 00:00:00.7606487 |
| F010 | With no participant in a band, every band is empty and every habit has insufficient data | @F010 @AC-054 @FR-008 @FR-010 @FR-015 | pending | 00:00:00.6298405 |
| F010 | The anonymous visitor cannot read or change participation(n: "01", action: "reads the participation", __pickleIndex: "31", exampleTags: []) | @F010 @AC-016 @FR-001 @FR-002 @US1-AS13 | pending | 00:00:00.0006079 |
| F010 | A former participant takes part again with the kept name | @F010 @AC-013 @FR-001 @FR-002 @US1-AS11 | failed | 00:00:00.0923275 |
| F010 | A demo account whose public display name is taken is not created | @F010 @AC-067 @FR-031 @US6-AS8 | passed | 00:00:01.1258630 |
| F010 | An Unpublished catalog habit has no performance, but its goals still count in the bands | @F010 @AC-049 @FR-012 @FR-013 @US3-AS10 | passed | 00:00:00.2939753 |
| F010 | Nine counted results are not enough for a band | @F010 @AC-018 @FR-001 @FR-008 @US2-AS2 | pending | 00:00:00.2255526 |
| F010 | The habit's aggregate is the mean of its contributors' community consistencies(n: "02", lastYes: "2026-11-16", evasMetOf20: "9", mean: "89% (100, 100, 100, 100, 45)", band: "\"70%+\"", __pickleIndex: "74", exampleTags: []) | @F010 @AC-046 @FR-014 @US3-AS7 | passed | 00:00:01.0345579 |
| F010 | A name another account holds is taken, ignoring case and surrounding spaces(n: "03", name: "\"  anna k.x007r03  \"", __pickleIndex: "13", exampleTags: []) | @F010 @AC-007 @FR-002 @US1-AS7 | failed | 00:00:00.1765249 |
| F010 | The results of each attempt count; the dates between two attempts do not | @F010 @AC-037 @FR-006 | pending | 00:00:00.2580675 |
| F010 | A former participant's name stays reserved | @F010 @AC-012 @FR-003 @US1-AS10 | failed | 00:00:00.1813053 |
| F010 | One contributor gives "Insufficient community data" | @F010 @AC-041 @FR-015 @FR-017 @US5-AS3 | passed | 00:00:00.2077630 |
| F010 | An empty or blank name is refused and nothing changes(n: "02", name: "\"   \"", __pickleIndex: "4", exampleTags: []) | @F010 @AC-004 @FR-002 @US1-AS4 | failed | 00:00:00.0735835 |
| F010 | No private value of a participant appears in any community view | @F010 @AC-055 @FR-016 @FR-017 @US5-AS1 | passed | 00:00:00.7784877 |
| F010 | A name another account holds is taken, ignoring case and surrounding spaces(n: "02", name: "\"ANNA K.X007R02\"", __pickleIndex: "12", exampleTags: []) | @F010 @AC-007 @FR-002 @US1-AS7 | failed | 00:00:00.1702180 |
| F010 | The anonymous visitor cannot read or change participation(n: "03", action: "turns participation off", __pickleIndex: "33", exampleTags: []) | @F010 @AC-016 @FR-001 @FR-002 @US1-AS13 | failed | 00:00:00.0009912 |
| F010 | An administrator cannot read or change participation(n: "03", action: "turns participation off", __pickleIndex: "27", exampleTags: []) | @F010 @AC-014 @FR-002 @FR-005 @US1-AS12 @US5-AS4 | failed | 00:00:00.0915297 |
| F010 | The demo bands hold on every day of the week(n: "06", time: "2026-12-05T10:00:00Z", __pickleIndex: "96", exampleTags: []) | @F010 @AC-061 @FR-031 @US6-AS2 | passed | 00:00:01.1168117 |
| F010 | A participant who turns participation off is absent from bands, band counts and contributors | @F010 @AC-058 @FR-004 @FR-010 @FR-017 @US5-AS6 | passed | 00:00:00.6838524 |
| F010 | Names within a band are in alphabetical order, ignoring case | @F010 @AC-032 @FR-009 @US2-AS13 | pending | 00:00:00.4164387 |
| F010 | A public display name may equal another account's account name | @F010 @AC-070 @FR-002 | failed | 00:00:00.1769284 |
| F010 | The band limits are taken exactly(n: "07", records: "Yes on 2026-11-18 to 2026-11-21", metOf10Counted: "4", band: "\"Below 50%\"", __pickleIndex: "43", exampleTags: []) | @F010 @AC-019 @FR-008 @US2-AS3 | pending | 00:00:00.2600897 |
| F010 | A new account does not take part and has no public display name | @F010 @AC-001 @FR-001 @US1-AS1 | pending | 00:00:00.0911327 |
| F010 | The public display name is saved trimmed | @F010 @AC-003 @FR-002 @US1-AS3 | failed | 00:00:00.0732894 |
| F010 | Each result is judged by the settings of its date | @F010 @AC-071 @FR-008 | pending | 00:00:00.2723599 |
| F010 | A rename shows in the bands on the next read | @F010 @AC-038 @FR-004 | passed | 00:00:00.2904883 |
| F010 | Taking part again brings the participant back with the kept history | @F010 @AC-029 @FR-004 @FR-006 @US2-AS11 | passed | 00:00:00.2226654 |
| F010 | The demo catalog habit performance holds on every day of the week(n: "02", time: "2026-12-01T10:00:00Z", __pickleIndex: "99", exampleTags: []) | @F010 @AC-062 @FR-012 @FR-031 @US6-AS3 | passed | 00:00:01.1397648 |
| F010 | The list holds every Published catalog habit in name order, and below the minimum all entries are alike | @F010 @AC-050 @FR-012 @US3-AS11 | pending | 00:00:00.7367784 |
| F010 | A participant reads their own band | @F010 @AC-033 @FR-001 @US2-AS14 | pending | 00:00:00.1904190 |
| F010 | The band limits are taken exactly(n: "01", records: "Yes on 2026-11-18 to 2026-11-27", metOf10Counted: "10", band: "\"90%+\"", __pickleIndex: "37", exampleTags: []) | @F010 @AC-019 @FR-008 @US2-AS3 | pending | 00:00:00.2234483 |
| F010 | The band limits are taken exactly(n: "06", records: "Yes on 2026-11-18 to 2026-11-22", metOf10Counted: "5", band: "\"50%+\"", __pickleIndex: "42", exampleTags: []) | @F010 @AC-019 @FR-008 @US2-AS3 | pending | 00:00:00.2608566 |
| F010 | A goal on a custom habit of the same name does not contribute | @F010 @AC-045 @FR-013 @US3-AS6 | passed | 00:00:00.7295783 |
| F010 | The demo catalog habit performance holds on every day of the week(n: "07", time: "2026-12-06T10:00:00Z", __pickleIndex: "104", exampleTags: []) | @F010 @AC-062 @FR-012 @FR-031 @US6-AS3 | passed | 00:00:01.0887435 |
| F010 | A Draft catalog habit and an unknown identifier have no performance(n: "01", habit: "`DraftX051R01`", __pickleIndex: "80", exampleTags: []) | @F010 @AC-051 @FR-012 | passed | 00:00:00.1006993 |
| F010 | A contributor needs a counted result on the habit; a Pending one is not enough | @F010 @AC-044 @FR-014 @US3-AS5 | passed | 00:00:00.6965281 |
| F010 | No rounding before comparing with a band limit(n: "02", start: "2026-11-05", firstYes: "2026-11-05", lastYes: "2026-11-20", metOfCounted: "16 of 23 (69.57%)", band: "\"50%+\"", __pickleIndex: "46", exampleTags: []) | @F010 @AC-020 @FR-008 @US2-AS4 | pending | 00:00:00.2115410 |
| F010 | The demo catalog habit performance holds on every day of the week(n: "06", time: "2026-12-05T10:00:00Z", __pickleIndex: "103", exampleTags: []) | @F010 @AC-062 @FR-012 @FR-031 @US6-AS3 | passed | 00:00:01.1214606 |
| F010 | A goal on a catalog habit that is not Published is left out | @F010 @AC-068 @FR-031 | passed | 00:00:01.1580670 |
| F010 | A participant in no band is no contributor | @F010 @AC-043 @FR-014 @US3-AS4 | passed | 00:00:00.6804133 |
| F010 | Turning participation off skips the name checks and keeps the stored name(n: "05", name: "\"Other NameX011R05\"", __pickleIndex: "22", exampleTags: []) | @F010 @AC-011 @FR-002 | failed | 00:00:00.1656671 |
| F010 | An ended attempt's results count; its ending date belongs to no attempt(n: "02", endTime: "2026-11-27T10:00:00Z", counted: "2026-11-18 to 2026-11-26, 9 of 9", placement: "\"Priya S.X026R02\" is in no band", __pickleIndex: "53", exampleTags: []) | @F010 @AC-026 @FR-006 @US2-AS9 | pending | 00:00:00.2137430 |
| F010 | Turning participation off skips the name checks and keeps the stored name(n: "01", name: "\"\"", __pickleIndex: "18", exampleTags: []) | @F010 @AC-011 @FR-002 | failed | 00:00:00.1670644 |
| F010 | The window is the 30 dates before the current date, and paused days are not counted | @F010 @AC-022 @FR-006 @US2-AS6 | pending | 00:00:00.2191776 |
| F010 | The band limits are taken exactly(n: "05", records: "Yes on 2026-11-18 to 2026-11-23", metOf10Counted: "6", band: "\"50%+\"", __pickleIndex: "41", exampleTags: []) | @F010 @AC-019 @FR-008 @US2-AS3 | pending | 00:00:00.2705926 |
| F010 | No rounding before comparing with a band limit(n: "01", start: "2026-11-09", firstYes: "2026-11-09", lastYes: "2026-11-25", metOfCounted: "17 of 19 (89.47%)", band: "\"70%+\"", __pickleIndex: "45", exampleTags: []) | @F010 @AC-020 @FR-008 @US2-AS4 | pending | 00:00:00.2249141 |
| F010 | The band limits are taken exactly(n: "08", records: "no record", metOf10Counted: "0", band: "\"Below 50%\"", __pickleIndex: "44", exampleTags: []) | @F010 @AC-019 @FR-008 @US2-AS3 | pending | 00:00:00.2067154 |
| F010 | A contributor who turns participation off leaves the count at once | @F010 @AC-048 @FR-004 @US3-AS9 | passed | 00:00:01.3524390 |
| F010 | The demo catalog habit performance holds on every day of the week(n: "05", time: "2026-12-04T10:00:00Z", __pickleIndex: "102", exampleTags: []) | @F010 @AC-062 @FR-012 @FR-031 @US6-AS3 | passed | 00:00:01.1162361 |
| F010 | Ten counted results with nine Met give "90%+"; Pending results are not counted | @F010 @AC-017 @FR-006 @FR-007 @FR-008 @US2-AS1 | pending | 00:00:00.2663610 |
| F010 | The band summary counts only participants in a band | @F010 @AC-053 @FR-010 @US4-AS2 | pending | 00:00:01.1078759 |
| F010 | A registered user who does not take part is in no band | @F010 @AC-031 @FR-008 @FR-017 @US2-AS12 | pending | 00:00:00.3185037 |
| F010 | Turning participation off skips the name checks and keeps the stored name(n: "04", name: "\"TakenX011R04\"", __pickleIndex: "21", exampleTags: []) | @F010 @AC-011 @FR-002 | failed | 00:00:00.1749197 |
| F010 | An administrator cannot read or change participation(n: "05", action: "takes part as \"admin@example.com\"", __pickleIndex: "29", exampleTags: []) | @F010 @AC-014 @FR-002 @FR-005 @US1-AS12 @US5-AS4 | failed | 00:00:00.0779997 |
| F010 | Results of goals on custom habits are not counted | @F010 @AC-025 @FR-013 @US2-AS8 | pending | 00:00:00.2384027 |
| F010 | A name with "@" is refused, after the length check(n: "03", name: "\"X006R03@nnnnnnnnnnnnnnnnnnnnnnn\"", result: "\"The public display name can have at most 30 char"···, __pickleIndex: "10", exampleTags: []) | @F010 @AC-006 @FR-002 @US1-AS6 | failed | 00:00:00.0746794 |
| F010 | A rename frees the old name | @F010 @AC-009 @FR-002 @FR-003 @US1-AS8 | failed | 00:00:00.1715902 |
| F010 | A participant who turns participation off leaves the bands at once | @F010 @AC-028 @FR-004 @FR-008 @US2-AS11 | passed | 00:00:00.2173728 |
| F010 | Taking part saves the name, and a participant without goals is in no band yet | @F010 @AC-002 @FR-001 @FR-002 @US1-AS2 | failed | 00:00:00.0770680 |
| F010 | The demo bands hold on every day of the week(n: "02", time: "2026-12-01T10:00:00Z", __pickleIndex: "92", exampleTags: []) | @F010 @AC-061 @FR-031 @US6-AS2 | passed | 00:00:01.1094575 |
| F010 | Four contributors give "Insufficient community data" | @F010 @AC-040 @FR-015 @US3-AS2 @US5-AS3 | passed | 00:00:00.5693966 |
| F010 | The demo catalog habit performance holds on every day of the week(n: "04", time: "2026-12-03T10:00:00Z", __pickleIndex: "101", exampleTags: []) | @F010 @AC-062 @FR-012 @FR-031 @US6-AS3 | passed | 00:00:01.1143201 |
| F010 | Five contributors give the habit's band and count | @F010 @AC-039 @FR-014 @FR-015 @US3-AS1 | passed | 00:00:00.6806745 |
| F010 | Demo community loading creates `demo8@example.com` to `demo15@example.com` and names nothing else in its results | @F010 @AC-060 @FR-031 @US6-AS1 | passed | 00:00:01.3940570 |
| F010 | The demo bands hold on every day of the week(n: "01", time: "2026-11-30T10:00:00Z", __pickleIndex: "91", exampleTags: []) | @F010 @AC-061 @FR-031 @US6-AS2 | passed | 00:00:01.1169304 |
| F010 | A catalog habit published again shows its performance again | @F010 @AC-069 @FR-012 | passed | 00:00:00.6797191 |
| F010 | The demo catalog habit performance holds on every day of the week(n: "03", time: "2026-12-02T10:00:00Z", __pickleIndex: "100", exampleTags: []) | @F010 @AC-062 @FR-012 @FR-031 @US6-AS3 | passed | 00:00:01.1344715 |
| F010 | The band limits are taken exactly(n: "02", records: "Yes on 2026-11-18 to 2026-11-26", metOf10Counted: "9", band: "\"90%+\"", __pickleIndex: "38", exampleTags: []) | @F010 @AC-019 @FR-008 @US2-AS3 | pending | 00:00:00.2604240 |
| F010 | The demo bands hold on every day of the week(n: "04", time: "2026-12-03T10:00:00Z", __pickleIndex: "94", exampleTags: []) | @F010 @AC-061 @FR-031 @US6-AS2 | passed | 00:00:01.0876392 |
| F010 | The bands carry no percentage, result count or streak of a participant | @F010 @AC-056 @FR-009 @FR-016 @US5-AS2 | pending | 00:00:00.1975098 |
| F010 | A registered user reads only their own participation | @F010 @AC-057 @FR-001 @FR-005 @US5-AS5 | pending | 00:00:00.1742194 |
| F010 | The demo catalog habit performance holds on every day of the week(n: "01", time: "2026-11-30T10:00:00Z", __pickleIndex: "98", exampleTags: []) | @F010 @AC-062 @FR-012 @FR-031 @US6-AS3 | passed | 00:00:01.0908699 |
| F010 | `demo1@example.com` to `demo7@example.com` do not take part | @F010 @AC-066 @FR-030 @US6-AS7 | passed | 00:00:01.3289447 |
| F010 | The counted results of all goals are taken together | @F010 @AC-023 @FR-007 @US2-AS7 | pending | 00:00:00.2411846 |
| F010 | A name of 30 characters after trimming is saved, one of 31 is refused(n: "03", name: "\"  X005R03nnnnnnnnnnnnnnnnnnnnnnn  \"", result: "\"You take part in community comparison.\"", participation: "\"taking part\" and the public display name \"X005"···, __pickleIndex: "7", exampleTags: []) | @F010 @AC-005 @FR-002 @US1-AS5 | failed | 00:00:00.0893694 |
| F010 | The demo bands hold on every day of the week(n: "03", time: "2026-12-02T10:00:00Z", __pickleIndex: "93", exampleTags: []) | @F010 @AC-061 @FR-031 @US6-AS2 | passed | 00:00:01.0908469 |
| F010 | The band limits are taken exactly(n: "03", records: "Yes on 2026-11-18 to 2026-11-25", metOf10Counted: "8", band: "\"70%+\"", __pickleIndex: "39", exampleTags: []) | @F010 @AC-019 @FR-008 @US2-AS3 | pending | 00:00:00.1936986 |
| F010 | Turning participation off skips the name checks and keeps the stored name(n: "02", name: "\"anna@example.com\"", __pickleIndex: "19", exampleTags: []) | @F010 @AC-011 @FR-002 | failed | 00:00:00.1687477 |
| F010 | Results of several goals are not rounded either | @F010 @AC-024 @FR-007 @FR-008 | pending | 00:00:00.2297740 |
| F010 | A participant's own name is not taken by themselves(n: "02", name: "\"anna k.X008R02\"", __pickleIndex: "15", exampleTags: []) | @F010 @AC-008 @FR-002 @US1-AS8 | failed | 00:00:00.0932644 |
| F010 | Results dated before the first opt-in count at once | @F010 @AC-030 @FR-006 | passed | 00:00:00.2126766 |
| F010 | An administrator's refused attempt stores no name | @F010 @AC-015 @FR-002 @FR-005 @US1-AS12 | failed | 00:00:00.1935037 |
| F010 | The band limits are taken exactly(n: "04", records: "Yes on 2026-11-18 to 2026-11-24", metOf10Counted: "7", band: "\"70%+\"", __pickleIndex: "40", exampleTags: []) | @F010 @AC-019 @FR-008 @US2-AS3 | pending | 00:00:00.2799824 |
| F010 | An existing demo email is left unchanged and the other demo accounts are still created | @F010 @AC-072 @FR-031 | passed | 00:00:01.2127459 |
| F010 | A Draft catalog habit and an unknown identifier have no performance(n: "02", habit: "an unknown identifier", __pickleIndex: "81", exampleTags: []) | @F010 @AC-051 @FR-012 | passed | 00:00:00.1065139 |
| F010 | An empty or blank name is refused and nothing changes(n: "01", name: "\"\"", __pickleIndex: "3", exampleTags: []) | @F010 @AC-004 @FR-002 @US1-AS4 | failed | 00:00:00.0787233 |
| F010 | A registered user who does not take part is no contributor | @F010 @AC-042 @FR-017 @US3-AS3 | passed | 00:00:00.6893261 |
| F010 | Visitors, registered users and administrators read the same community views | @F010 @AC-052 @FR-011 @US4-AS1 | passed | 00:00:00.7122619 |
| F010 | A participant's own name is not taken by themselves(n: "01", name: "\"Anna K.X008R01\"", __pickleIndex: "14", exampleTags: []) | @F010 @AC-008 @FR-002 @US1-AS8 | failed | 00:00:00.1137025 |
| F010 | The window moves with the read time | @F010 @AC-034 @FR-006 @US2-AS15 | passed | 00:00:00.2151104 |
| F010 | A name of 30 characters after trimming is saved, one of 31 is refused(n: "02", name: "\"X005R02nnnnnnnnnnnnnnnnnnnnnnnn\"", result: "\"The public display name can have at most 30 char"···, participation: "\"not taking part\" and no public display name", __pickleIndex: "6", exampleTags: []) | @F010 @AC-005 @FR-002 @US1-AS5 | failed | 00:00:00.0879283 |
| F010 | A per-week period is placed in the window by its Sunday | @F010 @AC-035 @FR-006 | pending | 00:00:00.2100833 |
| F010 | The anonymous visitor cannot read or change participation(n: "02", action: "takes part as \"Visitor X016R02\"", __pickleIndex: "32", exampleTags: []) | @F010 @AC-016 @FR-001 @FR-002 @US1-AS13 | failed | 00:00:00.0005622 |

### F010/AC-021 An Excused commitment is not counted — failed

Step trace:
```
Given the participant "DmytroX021" (`dmytro-X021@example.com`) with a fixed-days goal started 2026-11-18
-> done: GivenSteps.GivenTheParticipantWithAGoal("DmytroX021", "dmytro-X021@examp...", "a fixed-days goal...") (0,2s)
And at 2026-11-20T08:00:00Z `dmytro-X021@example.com` excuses 2026-11-20 without a reason
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.GivenSteps.GivenAtTimeExcuses(String, String, String, String, String)' should have 4 parameters
And at 2026-11-28T09:00:00Z `dmytro-X021@example.com` records Yes for each of 2026-11-18, 2026-11-19, 2026-11-21, 2026-11-22, 2026-11-23, 2026-11-24, 2026-11-25, 2026-11-26 and 2026-11-27
-> skipped because of previous errors
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "DmytroX021" is in no band
-> skipped because of previous errors
And reading the participation of `dmytro-X021@example.com` gives "taking part", the public display name "DmytroX021" and "Not in a band yet: you need at least 10 finalized results in the last 30 days."
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.GivenSteps.GivenAtTimeExcuses(String, String, String, String, String)' should have 4 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.AnExcusedCommitmentIsNotCounted() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 230
[non-AC frame(s) hidden]
```

### F010/AC-011 Turning participation off skips the name checks and keeps the stored name(n: "03", name: "\"X011R03nnnnnnnnnnnnnnnnnnnnnnnn\"", __pickleIndex: "20", exampleTags: []) — failed

Step trace:
```
Given the participant "Anna K.X011R03" (`anna-X011R03@example.com`)
-> done: GivenSteps.GivenTheParticipant("Anna K.X011R03", "anna-X011R03@exam...") (0,1s)
And the participant "TakenX011R03" (`taken-X011R03@example.com`)
-> done: GivenSteps.GivenTheParticipant("TakenX011R03", "taken-X011R03@exa...") (0,1s)
When `anna-X011R03@example.com` turns participation off with the name "X011R03nnnnnnnnnnnnnnnnnnnnnnnn"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTurnsParticipationOffWithTheName(String, String, String)' should have 2 parameters
Then the result is "You no longer take part. Your private history stays."
-> skipped because of previous errors
And reading the participation of `anna-X011R03@example.com` gives "not taking part" and the public display name "Anna K.X011R03"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTurnsParticipationOffWithTheName(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TurningParticipationOffSkipsTheNameChecksAndKeepsTheStoredName(String n, String name, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 118
[non-AC frame(s) hidden]
```

### F010/AC-036 Each goal's window is on its own timeline — pending

Step trace:
```
Given the registered user `kiri-X036@example.com` in `Pacific/Auckland`, who took part as "KiriX036", which gave "You take part in community comparison."
-> done: GivenSteps.GivenTheRegisteredUserInZoneWhoTookPart("kiri-X036@example...", "Pacific/Auckland", "KiriX036", "You take part in ...") (0,1s)
And `kiri-X036@example.com` has a daily goal started 2026-10-31, created at 2026-10-30T12:00:00Z
-> done: GivenSteps.GivenAccountHasAGoal("kiri-X036@example...", "a daily goal star...") (0,1s)
And at 2026-10-31T09:00:00Z `kiri-X036@example.com` records Yes for 2026-10-31
-> done: GivenSteps.GivenAtTimeRecords("2026-10-31T09:00:00Z", "kiri-X036@example...", "Yes for 2026-10-31") (0,0s)
And at 2026-10-31T09:30:00Z `kiri-X036@example.com` pauses the goal from 2026-11-01 until 2026-11-19 without a reason
-> done: GivenSteps.GivenAtTimePauses("2026-10-31T09:30:00Z", "kiri-X036@example...", "the goal", "2026-11-01", "2026-11-19", "without a reason") (0,0s)
And at 2026-11-28T09:00:00Z `kiri-X036@example.com` records Yes for each date from 2026-11-20 to 2026-11-26
-> done: GivenSteps.GivenAtTimeRecords("2026-11-28T09:00:00Z", "kiri-X036@example...", "Yes for each date...") (0,0s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "KiriX036" is in no band
-> skipped because of previous errors
And reading the participation of `kiri-X036@example.com` gives "taking part", the public display name "KiriX036" and "Not in a band yet: you need at least 10 finalized results in the last 30 days."
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.EachGoalsWindowIsOnItsOwnTimeline() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 361
[non-AC frame(s) hidden]
```

### F010/AC-014 An administrator cannot read or change participation(n: "01", action: "reads the participation", __pickleIndex: "25", exampleTags: []) — pending

Step trace:
```
Given the administrator `admin-X014R01@example.com`
-> done: GivenSteps.GivenTheAdministrator("admin-X014R01@exa...") (0,1s)
When `admin-X014R01@example.com` reads the participation
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("`admin-X{string}@example\.com` reads the participation")]
public void WhenAdmin_XExample_ComReadsTheParticipation(string p0)
{
    throw new PendingStepException();
}

Then the result is "Community comparison is for registered users."
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.AnAdministratorCannotReadOrChangeParticipation(String n, String action, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 148
[non-AC frame(s) hidden]
```

### F010/AC-006 A name with "@" is refused, after the length check(n: "01", name: "\"anna@example.com\"", result: "\"The public display name cannot contain @.\"", __pickleIndex: "8", exampleTags: []) — failed

Step trace:
```
Given the registered user `at-X006R01@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("at-X006R01@exampl...") (0,1s)
When `at-X006R01@example.com` takes part as "anna@example.com"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "The public display name cannot contain @."
-> skipped because of previous errors
And reading the participation of `at-X006R01@example.com` gives "not taking part" and no public display name
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.ANameWithIsRefusedAfterTheLengthCheck(String n, String name, String result, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 56
[non-AC frame(s) hidden]
```

### F010/AC-010 Turning participation off keeps the name and the private history — failed

Step trace:
```
Given the participant "Anna K.X010" (`anna-X010@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
-> done: GivenSteps.GivenTheParticipantWithAGoal("Anna K.X010", "anna-X010@example...", "a daily goal star...") (0,2s)
And at 2026-11-28T09:30:00Z `anna-X010@example.com` saved the note "Felt good." for 2026-11-19
-> done: GivenSteps.GivenAtTimeSavedTheNote("2026-11-28T09:30:00Z", "anna-X010@example...", "Felt good.", "2026-11-19") (0,0s)
When `anna-X010@example.com` turns participation off
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTurnsParticipationOff(String, String)' should have 1 parameters
Then the result is "You no longer take part. Your private history stays."
-> skipped because of previous errors
And reading the participation of `anna-X010@example.com` gives "not taking part" and the public display name "Anna K.X010"
-> skipped because of previous errors
And reading the history of the goal from 2026-11-18 to 2026-11-30 gives each date from 2026-11-18 to 2026-11-26 Met, record Yes; 2026-11-27 Missed, no record; 2026-11-28 Pending, no record; 2026-11-29 Pending, no record; 2026-11-30 Due, no record
-> skipped because of previous errors
And reading the recent notes of the goal gives (2026-11-19, "Felt good.", Met)
-> skipped because of previous errors
And reading the report of the goal gives the consistency "90% (9 of 10)"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTurnsParticipationOff(String, String)' should have 1 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TurningParticipationOffKeepsTheNameAndThePrivateHistory() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 110
[non-AC frame(s) hidden]
```

### F010/AC-005 A name of 30 characters after trimming is saved, one of 31 is refused(n: "01", name: "\"X005R01nnnnnnnnnnnnnnnnnnnnnnn\"", result: "\"You take part in community comparison.\"", participation: "\"taking part\" and the public display name \"X005"···, __pickleIndex: "5", exampleTags: []) — failed

Step trace:
```
Given the registered user `long-X005R01@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("long-X005R01@exam...") (0,1s)
When `long-X005R01@example.com` takes part as "X005R01nnnnnnnnnnnnnnnnnnnnnnn"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "You take part in community comparison."
-> skipped because of previous errors
And reading the participation of `long-X005R01@example.com` gives "taking part" and the public display name "X005R01nnnnnnnnnnnnnnnnnnnnnnn"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.ANameOf30CharactersAfterTrimmingIsSavedOneOf31IsRefused(String n, String name, String result, String participation, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 41
[non-AC frame(s) hidden]
```

### F010/AC-014 An administrator cannot read or change participation(n: "02", action: "takes part as \"Admin NameX014R02\"", __pickleIndex: "26", exampleTags: []) — failed

Step trace:
```
Given the administrator `admin-X014R02@example.com`
-> done: GivenSteps.GivenTheAdministrator("admin-X014R02@exa...") (0,1s)
When `admin-X014R02@example.com` takes part as "Admin NameX014R02"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "Community comparison is for registered users."
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.AnAdministratorCannotReadOrChangeParticipation(String n, String action, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 148
[non-AC frame(s) hidden]
```

### F010/AC-007 A name another account holds is taken, ignoring case and surrounding spaces(n: "01", name: "\"anna k.X007R01\"", __pickleIndex: "11", exampleTags: []) — failed

Step trace:
```
Given the participant "Anna K.X007R01" (`anna-X007R01@example.com`)
-> done: GivenSteps.GivenTheParticipant("Anna K.X007R01", "anna-X007R01@exam...") (0,1s)
And the registered user `other-X007R01@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("other-X007R01@exa...") (0,1s)
When `other-X007R01@example.com` takes part as "anna k.X007R01"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "This public display name is already taken."
-> skipped because of previous errors
And reading the participation of `other-X007R01@example.com` gives "not taking part" and no public display name
-> skipped because of previous errors
And reading the participation of `anna-X007R01@example.com` gives "taking part" and the public display name "Anna K.X007R01"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.ANameAnotherAccountHoldsIsTakenIgnoringCaseAndSurroundingSpaces(String n, String name, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 72
[non-AC frame(s) hidden]
```

### F010/AC-016 The anonymous visitor cannot read or change participation(n: "04", action: "takes part as \"\"", __pickleIndex: "34", exampleTags: []) — failed

Step trace:
```
When the anonymous visitor takes part as ""
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "You are not signed in."
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheAnonymousVisitorCannotReadOrChangeParticipation(String n, String action, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 169
[non-AC frame(s) hidden]
```

### F010/AC-026 An ended attempt's results count; its ending date belongs to no attempt(n: "01", endTime: "2026-11-28T10:00:00Z", counted: "2026-11-18 to 2026-11-27, 9 of 10", placement: "\"Priya S.X026R01\" is in \"90%+\"", __pickleIndex: "52", exampleTags: []) — pending

Step trace:
```
Given the participant "Priya S.X026R01" (`priya-X026R01@example.com`) with a daily goal started 2026-11-18
-> done: GivenSteps.GivenTheParticipantWithAGoal("Priya S.X026R01", "priya-X026R01@exa...", "a daily goal star...") (0,2s)
And at 2026-11-27T09:00:00Z `priya-X026R01@example.com` records Yes for each date from 2026-11-18 to 2026-11-26
-> done: GivenSteps.GivenAtTimeRecords("2026-11-27T09:00:00Z", "priya-X026R01@exa...", "Yes for each date...") (0,0s)
And at 2026-11-28T10:00:00Z `priya-X026R01@example.com` ends the goal with the outcome Abandoned and no note
-> done: GivenSteps.GivenAtTimeEnds("2026-11-28T10:00:00Z", "priya-X026R01@exa...", "the goal", "Abandoned", "no note") (0,0s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "Priya S.X026R01" is in "90%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.AnEndedAttemptsResultsCountItsEndingDateBelongsToNoAttempt(String n, String endTime, String counted, String placement, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 273
[non-AC frame(s) hidden]
```

### F010/AC-014 An administrator cannot read or change participation(n: "04", action: "takes part as \"\"", __pickleIndex: "28", exampleTags: []) — failed

Step trace:
```
Given the administrator `admin-X014R04@example.com`
-> done: GivenSteps.GivenTheAdministrator("admin-X014R04@exa...") (0,1s)
When `admin-X014R04@example.com` takes part as ""
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "Community comparison is for registered users."
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.AnAdministratorCannotReadOrChangeParticipation(String n, String action, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 148
[non-AC frame(s) hidden]
```

### F010/AC-006 A name with "@" is refused, after the length check(n: "02", name: "\"Anna @ home\"", result: "\"The public display name cannot contain @.\"", __pickleIndex: "9", exampleTags: []) — failed

Step trace:
```
Given the registered user `at-X006R02@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("at-X006R02@exampl...") (0,1s)
When `at-X006R02@example.com` takes part as "Anna @ home"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "The public display name cannot contain @."
-> skipped because of previous errors
And reading the participation of `at-X006R02@example.com` gives "not taking part" and no public display name
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.ANameWithIsRefusedAfterTheLengthCheck(String n, String name, String result, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 56
[non-AC frame(s) hidden]
```

### F010/AC-054 With no participant in a band, every band is empty and every habit has insufficient data — pending

Step trace:
```
Given the AC database is reset
-> done: GivenSteps.GivenTheAcDatabaseIsReset() (0,2s)
And the participant "AdaX054" (`ada-X054@example.com`) with a daily goal started 2026-11-19 and Yes on 2026-11-19 to 2026-11-27
-> done: GivenSteps.GivenTheParticipantWithAGoal("AdaX054", "ada-X054@example.com", "a daily goal star...") (0,3s)
And the registered user `ben-X054@example.com` with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
-> done: GivenSteps.GivenTheRegisteredUserWithAGoal("ben-X054@example.com", "a daily goal star...") (0,1s)
When the anonymous visitor reads the band summary
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the band summary")]
public void WhenTheAnonymousVisitorReadsTheBandSummary()
{
    throw new PendingStepException();
}

Then it gives 90%+: 0, 70%+: 0, 50%+: 0, Below 50%: 0
-> skipped because of previous errors
And the bands give four empty bands
-> skipped because of previous errors
And the catalog habit performance list contains exactly one entry, `ReadingX054` with "Insufficient community data", no band and no contributor count
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.WithNoParticipantInABandEveryBandIsEmptyAndEveryHabitHasInsufficientData() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 580
[non-AC frame(s) hidden]
```

### F010/AC-016 The anonymous visitor cannot read or change participation(n: "01", action: "reads the participation", __pickleIndex: "31", exampleTags: []) — pending

Step trace:
```
When the anonymous visitor reads the participation
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the participation")]
public void WhenTheAnonymousVisitorReadsTheParticipation()
{
    throw new PendingStepException();
}

Then the result is "You are not signed in."
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheAnonymousVisitorCannotReadOrChangeParticipation(String n, String action, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 169
[non-AC frame(s) hidden]
```

### F010/AC-013 A former participant takes part again with the kept name — failed

Step trace:
```
Given the participant "Anna K.X013" (`anna-X013@example.com`), who at 2026-11-30T10:00:00Z turned participation off, which gave "You no longer take part. Your private history stays."
-> done: GivenSteps.GivenTheParticipantWhoTurnedOff("Anna K.X013", "anna-X013@example...", "2026-11-30T10:00:00Z", "You no longer tak...") (0,1s)
When `anna-X013@example.com` takes part as "Anna K.X013"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "You take part in community comparison."
-> skipped because of previous errors
And reading the participation of `anna-X013@example.com` gives "taking part" and the public display name "Anna K.X013"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.AFormerParticipantTakesPartAgainWithTheKeptName() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 142
[non-AC frame(s) hidden]
```

### F010/AC-018 Nine counted results are not enough for a band — pending

Step trace:
```
Given the participant "BohdanX018" (`bohdan-X018@example.com`) with a daily goal started 2026-11-19 and Yes on 2026-11-19 to 2026-11-27
-> done: GivenSteps.GivenTheParticipantWithAGoal("BohdanX018", "bohdan-X018@examp...", "a daily goal star...") (0,2s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "BohdanX018" is in no band
-> skipped because of previous errors
And reading the participation of `bohdan-X018@example.com` gives "taking part", the public display name "BohdanX018" and "Not in a band yet: you need at least 10 finalized results in the last 30 days."
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.NineCountedResultsAreNotEnoughForABand() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 192
[non-AC frame(s) hidden]
```

### F010/AC-007 A name another account holds is taken, ignoring case and surrounding spaces(n: "03", name: "\"  anna k.x007r03  \"", __pickleIndex: "13", exampleTags: []) — failed

Step trace:
```
Given the participant "Anna K.X007R03" (`anna-X007R03@example.com`)
-> done: GivenSteps.GivenTheParticipant("Anna K.X007R03", "anna-X007R03@exam...") (0,1s)
And the registered user `other-X007R03@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("other-X007R03@exa...") (0,1s)
When `other-X007R03@example.com` takes part as "  anna k.x007r03  "
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "This public display name is already taken."
-> skipped because of previous errors
And reading the participation of `other-X007R03@example.com` gives "not taking part" and no public display name
-> skipped because of previous errors
And reading the participation of `anna-X007R03@example.com` gives "taking part" and the public display name "Anna K.X007R03"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.ANameAnotherAccountHoldsIsTakenIgnoringCaseAndSurroundingSpaces(String n, String name, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 72
[non-AC frame(s) hidden]
```

### F010/AC-037 The results of each attempt count; the dates between two attempts do not — pending

Step trace:
```
Given the participant "AttemptX037" (`attempt-X037@example.com`) with a daily goal started 2026-11-09
-> done: GivenSteps.GivenTheParticipantWithAGoal("AttemptX037", "attempt-X037@exam...", "a daily goal star...") (0,2s)
And at 2026-11-16T09:00:00Z `attempt-X037@example.com` records Yes for each date from 2026-11-09 to 2026-11-15
-> done: GivenSteps.GivenAtTimeRecords("2026-11-16T09:00:00Z", "attempt-X037@exam...", "Yes for each date...") (0,0s)
And at 2026-11-16T10:00:00Z `attempt-X037@example.com` ends the goal with the outcome Abandoned and no note
-> done: GivenSteps.GivenAtTimeEnds("2026-11-16T10:00:00Z", "attempt-X037@exam...", "the goal", "Abandoned", "no note") (0,0s)
And at 2026-11-18T08:00:00Z `attempt-X037@example.com` starts a new attempt with Build, yes/no, 1 time per day and the start date 2026-11-18
-> done: GivenSteps.GivenAtTimeStartsANewAttempt("2026-11-18T08:00:00Z", "attempt-X037@exam...", "Build, yes/no, 1 ...", "2026-11-18") (0,0s)
And at 2026-11-28T09:00:00Z `attempt-X037@example.com` records Yes for each date from 2026-11-18 to 2026-11-22
-> done: GivenSteps.GivenAtTimeRecords("2026-11-28T09:00:00Z", "attempt-X037@exam...", "Yes for each date...") (0,0s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "AttemptX037" is in "70%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheResultsOfEachAttemptCountTheDatesBetweenTwoAttemptsDoNot() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 375
[non-AC frame(s) hidden]
```

### F010/AC-012 A former participant's name stays reserved — failed

Step trace:
```
Given the participant "Anna K.X012" (`anna-X012@example.com`), who at 2026-11-30T10:00:00Z turned participation off, which gave "You no longer take part. Your private history stays."
-> done: GivenSteps.GivenTheParticipantWhoTurnedOff("Anna K.X012", "anna-X012@example...", "2026-11-30T10:00:00Z", "You no longer tak...") (0,1s)
And the registered user `other-X012@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("other-X012@exampl...") (0,1s)
When `other-X012@example.com` takes part as "Anna K.X012"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "This public display name is already taken."
-> skipped because of previous errors
And reading the participation of `other-X012@example.com` gives "not taking part" and no public display name
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.AFormerParticipantsNameStaysReserved() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 135
[non-AC frame(s) hidden]
```

### F010/AC-004 An empty or blank name is refused and nothing changes(n: "02", name: "\"   \"", __pickleIndex: "4", exampleTags: []) — failed

Step trace:
```
Given the registered user `blank-X004R02@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("blank-X004R02@exa...") (0,1s)
When `blank-X004R02@example.com` takes part as "   "
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "Enter a public display name."
-> skipped because of previous errors
And reading the participation of `blank-X004R02@example.com` gives "not taking part" and no public display name
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.AnEmptyOrBlankNameIsRefusedAndNothingChanges(String n, String name, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 29
[non-AC frame(s) hidden]
```

### F010/AC-007 A name another account holds is taken, ignoring case and surrounding spaces(n: "02", name: "\"ANNA K.X007R02\"", __pickleIndex: "12", exampleTags: []) — failed

Step trace:
```
Given the participant "Anna K.X007R02" (`anna-X007R02@example.com`)
-> done: GivenSteps.GivenTheParticipant("Anna K.X007R02", "anna-X007R02@exam...") (0,1s)
And the registered user `other-X007R02@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("other-X007R02@exa...") (0,1s)
When `other-X007R02@example.com` takes part as "ANNA K.X007R02"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "This public display name is already taken."
-> skipped because of previous errors
And reading the participation of `other-X007R02@example.com` gives "not taking part" and no public display name
-> skipped because of previous errors
And reading the participation of `anna-X007R02@example.com` gives "taking part" and the public display name "Anna K.X007R02"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.ANameAnotherAccountHoldsIsTakenIgnoringCaseAndSurroundingSpaces(String n, String name, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 72
[non-AC frame(s) hidden]
```

### F010/AC-016 The anonymous visitor cannot read or change participation(n: "03", action: "turns participation off", __pickleIndex: "33", exampleTags: []) — failed

Step trace:
```
When the anonymous visitor turns participation off
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTurnsParticipationOff(String, String)' should have 1 parameters
Then the result is "You are not signed in."
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTurnsParticipationOff(String, String)' should have 1 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheAnonymousVisitorCannotReadOrChangeParticipation(String n, String action, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 169
[non-AC frame(s) hidden]
```

### F010/AC-014 An administrator cannot read or change participation(n: "03", action: "turns participation off", __pickleIndex: "27", exampleTags: []) — failed

Step trace:
```
Given the administrator `admin-X014R03@example.com`
-> done: GivenSteps.GivenTheAdministrator("admin-X014R03@exa...") (0,1s)
When `admin-X014R03@example.com` turns participation off
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTurnsParticipationOff(String, String)' should have 1 parameters
Then the result is "Community comparison is for registered users."
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTurnsParticipationOff(String, String)' should have 1 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.AnAdministratorCannotReadOrChangeParticipation(String n, String action, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 148
[non-AC frame(s) hidden]
```

### F010/AC-032 Names within a band are in alphabetical order, ignoring case — pending

Step trace:
```
Given the participant "Chen W.X032" (`chen-X032@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
-> done: GivenSteps.GivenTheParticipantWithAGoal("Chen W.X032", "chen-X032@example...", "a daily goal star...") (0,2s)
And the participant "BohdanX032" (`bohdan-X032@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
-> done: GivenSteps.GivenTheParticipantWithAGoal("BohdanX032", "bohdan-X032@examp...", "a daily goal star...") (0,1s)
And the participant "anna K.X032" (`anna-X032@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
-> done: GivenSteps.GivenTheParticipantWithAGoal("anna K.X032", "anna-X032@example...", "a daily goal star...") (0,1s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "anna K.X032", "BohdanX032" and "Chen W.X032" are in "90%+"
-> skipped because of previous errors
And in "90%+", "anna K.X032" comes before "BohdanX032", which comes before "Chen W.X032"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.NamesWithinABandAreInAlphabeticalOrderIgnoringCase() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 324
[non-AC frame(s) hidden]
```

### F010/AC-070 A public display name may equal another account's account name — failed

Step trace:
```
Given the registered user `hidden-X070@example.com` with the name "Hidden PersonX070"
-> done: GivenSteps.GivenTheRegisteredUserWithTheName("hidden-X070@examp...", "Hidden PersonX070") (0,1s)
And the registered user `other-X070@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("other-X070@exampl...") (0,1s)
When `other-X070@example.com` takes part as "Hidden PersonX070"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "You take part in community comparison."
-> skipped because of previous errors
And reading the participation of `other-X070@example.com` gives "taking part" and the public display name "Hidden PersonX070"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.APublicDisplayNameMayEqualAnotherAccountsAccountName() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 775
[non-AC frame(s) hidden]
```

### F010/AC-019 The band limits are taken exactly(n: "07", records: "Yes on 2026-11-18 to 2026-11-21", metOf10Counted: "4", band: "\"Below 50%\"", __pickleIndex: "43", exampleTags: []) — pending

Step trace:
```
Given the participant "MemberX019R07" (`member-X019R07@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-21
-> done: GivenSteps.GivenTheParticipantWithAGoal("MemberX019R07", "member-X019R07@ex...", "a daily goal star...") (0,3s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "MemberX019R07" is in "Below 50%"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheBandLimitsAreTakenExactly(String n, String records, String metOf10Counted, String band, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 198
[non-AC frame(s) hidden]
```

### F010/AC-001 A new account does not take part and has no public display name — pending

Step trace:
```
Given the registered user `new-X001@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("new-X001@example.com") (0,1s)
When `new-X001@example.com` reads the participation
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("`new-X{int}@example\.com` reads the participation")]
public void WhenNew_XExample_ComReadsTheParticipation(int p0)
{
    throw new PendingStepException();
}

Then it gives "not taking part" and no public display name
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.ANewAccountDoesNotTakePartAndHasNoPublicDisplayName() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 8
[non-AC frame(s) hidden]
```

### F010/AC-003 The public display name is saved trimmed — failed

Step trace:
```
Given the registered user `anna-X003@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("anna-X003@example...") (0,1s)
When `anna-X003@example.com` takes part as "  Anna K.X003  "
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "You take part in community comparison."
-> skipped because of previous errors
And reading the participation of `anna-X003@example.com` gives "taking part" and the public display name "Anna K.X003"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.ThePublicDisplayNameIsSavedTrimmed() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 22
[non-AC frame(s) hidden]
```

### F010/AC-071 Each result is judged by the settings of its date — pending

Step trace:
```
Given the participant "SamX071" (`sam-X071@example.com`), who at 2026-11-18T08:00:00Z created a goal on the catalog habit `ReadingX071` with Build, count 10 `pages`, 1 time per day, the start date 2026-11-18 and no name
-> done: GivenSteps.GivenTheParticipantWhoCreatedAGoal("SamX071", "sam-X071@example.com", "2026-11-18T08:00:00Z", "ReadingX071", "Build, count 10 `...", "2026-11-18", "no name") (0,2s)
And at 2026-11-23T10:00:00Z `sam-X071@example.com` changes the settings of the goal to Build, count 20 `pages`, 1 time per day
-> done: GivenSteps.GivenAtTimeChangesTheSettings("2026-11-23T10:00:00Z", "sam-X071@example.com", "Build, count 20 `...") (0,1s)
And at 2026-11-28T09:00:00Z `sam-X071@example.com` records 15 for each date from 2026-11-18 to 2026-11-27
-> done: GivenSteps.GivenAtTimeRecords("2026-11-28T09:00:00Z", "sam-X071@example.com", "15 for each date ...") (0,0s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "SamX071" is in "50%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.EachResultIsJudgedByTheSettingsOfItsDate() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 783
[non-AC frame(s) hidden]
```

### F010/AC-050 The list holds every Published catalog habit in name order, and below the minimum all entries are alike — pending

Step trace:
```
Given the participant "AdaX050" (`ada-X050@example.com`) with a daily goal on `YogaX050` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
-> done: GivenSteps.GivenTheParticipantWithAGoal("AdaX050", "ada-X050@example.com", "a daily goal on `...") (0,2s)
And `ada-X050@example.com` has a daily goal on `PilatesX050` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
-> done: GivenSteps.GivenAccountHasAGoal("ada-X050@example.com", "a daily goal on `...") (0,0s)
And the participant "BenX050" (`ben-X050@example.com`) with a daily goal on `YogaX050` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
-> done: GivenSteps.GivenTheParticipantWithAGoal("BenX050", "ben-X050@example.com", "a daily goal on `...") (0,1s)
And `ben-X050@example.com` has a daily goal on `PilatesX050` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
-> done: GivenSteps.GivenAccountHasAGoal("ben-X050@example.com", "a daily goal on `...") (0,0s)
And the participant "CleoX050" (`cleo-X050@example.com`) with a daily goal on `YogaX050` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
-> done: GivenSteps.GivenTheParticipantWithAGoal("CleoX050", "cleo-X050@example...", "a daily goal on `...") (0,1s)
And the participant "DanX050" (`dan-X050@example.com`) with a daily goal on `YogaX050` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
-> done: GivenSteps.GivenTheParticipantWithAGoal("DanX050", "dan-X050@example.com", "a daily goal on `...") (0,1s)
And the participant "EvaX050" (`eva-X050@example.com`) with a daily goal on `YogaX050` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
-> done: GivenSteps.GivenTheParticipantWithAGoal("EvaX050", "eva-X050@example.com", "a daily goal on `...") (0,1s)
And the catalog habit `RowingX050`, on which no goal exists
-> done: GivenSteps.GivenTheCatalogHabitWithNoGoal("RowingX050") (0,0s)
When the anonymous visitor reads the catalog habit performance list
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the catalog habit performance list")]
public void WhenTheAnonymousVisitorReadsTheCatalogHabitPerformanceList()
{
    throw new PendingStepException();
}

Then it contains `PilatesX050` with "Insufficient community data", no band and no contributor count
-> skipped because of previous errors
And it contains `RowingX050` with "Insufficient community data", no band and no contributor count
-> skipped because of previous errors
And it contains `YogaX050` with the band "90%+" and the contributor count 5
-> skipped because of previous errors
And `PilatesX050` comes before `RowingX050`, which comes before `YogaX050`
-> skipped because of previous errors
And it holds exactly one entry for each of `PilatesX050`, `RowingX050` and `YogaX050`
-> skipped because of previous errors
And the entries of `PilatesX050` and `RowingX050` differ only in the catalog habit they name
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheListHoldsEveryPublishedCatalogHabitInNameOrderAndBelowTheMinimumAllEntriesAreAlike() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 530
[non-AC frame(s) hidden]
```

### F010/AC-033 A participant reads their own band — pending

Step trace:
```
Given the participant "Anna K.X033" (`anna-X033@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
-> done: GivenSteps.GivenTheParticipantWithAGoal("Anna K.X033", "anna-X033@example...", "a daily goal star...") (0,2s)
When `anna-X033@example.com` reads the participation
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("`anna-X{int}@example\.com` reads the participation")]
public void WhenAnna_XExample_ComReadsTheParticipation(int p0)
{
    throw new PendingStepException();
}

Then it gives "taking part", the public display name "Anna K.X033" and the band now "90%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.AParticipantReadsTheirOwnBand() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 330
[non-AC frame(s) hidden]
```

### F010/AC-019 The band limits are taken exactly(n: "01", records: "Yes on 2026-11-18 to 2026-11-27", metOf10Counted: "10", band: "\"90%+\"", __pickleIndex: "37", exampleTags: []) — pending

Step trace:
```
Given the participant "MemberX019R01" (`member-X019R01@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
-> done: GivenSteps.GivenTheParticipantWithAGoal("MemberX019R01", "member-X019R01@ex...", "a daily goal star...") (0,2s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "MemberX019R01" is in "90%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheBandLimitsAreTakenExactly(String n, String records, String metOf10Counted, String band, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 198
[non-AC frame(s) hidden]
```

### F010/AC-019 The band limits are taken exactly(n: "06", records: "Yes on 2026-11-18 to 2026-11-22", metOf10Counted: "5", band: "\"50%+\"", __pickleIndex: "42", exampleTags: []) — pending

Step trace:
```
Given the participant "MemberX019R06" (`member-X019R06@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-22
-> done: GivenSteps.GivenTheParticipantWithAGoal("MemberX019R06", "member-X019R06@ex...", "a daily goal star...") (0,3s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "MemberX019R06" is in "50%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheBandLimitsAreTakenExactly(String n, String records, String metOf10Counted, String band, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 198
[non-AC frame(s) hidden]
```

### F010/AC-020 No rounding before comparing with a band limit(n: "02", start: "2026-11-05", firstYes: "2026-11-05", lastYes: "2026-11-20", metOfCounted: "16 of 23 (69.57%)", band: "\"50%+\"", __pickleIndex: "46", exampleTags: []) — pending

Step trace:
```
Given the participant "Chen W.X020R02" (`chen-X020R02@example.com`) with a daily goal started 2026-11-05 and Yes on 2026-11-05 to 2026-11-20
-> done: GivenSteps.GivenTheParticipantWithAGoal("Chen W.X020R02", "chen-X020R02@exam...", "a daily goal star...") (0,2s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "Chen W.X020R02" is in "50%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.NoRoundingBeforeComparingWithABandLimit(String n, String start, String firstYes, String lastYes, String metOfCounted, String band, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 215
[non-AC frame(s) hidden]
```

### F010/AC-011 Turning participation off skips the name checks and keeps the stored name(n: "05", name: "\"Other NameX011R05\"", __pickleIndex: "22", exampleTags: []) — failed

Step trace:
```
Given the participant "Anna K.X011R05" (`anna-X011R05@example.com`)
-> done: GivenSteps.GivenTheParticipant("Anna K.X011R05", "anna-X011R05@exam...") (0,1s)
And the participant "TakenX011R05" (`taken-X011R05@example.com`)
-> done: GivenSteps.GivenTheParticipant("TakenX011R05", "taken-X011R05@exa...") (0,1s)
When `anna-X011R05@example.com` turns participation off with the name "Other NameX011R05"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTurnsParticipationOffWithTheName(String, String, String)' should have 2 parameters
Then the result is "You no longer take part. Your private history stays."
-> skipped because of previous errors
And reading the participation of `anna-X011R05@example.com` gives "not taking part" and the public display name "Anna K.X011R05"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTurnsParticipationOffWithTheName(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TurningParticipationOffSkipsTheNameChecksAndKeepsTheStoredName(String n, String name, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 118
[non-AC frame(s) hidden]
```

### F010/AC-026 An ended attempt's results count; its ending date belongs to no attempt(n: "02", endTime: "2026-11-27T10:00:00Z", counted: "2026-11-18 to 2026-11-26, 9 of 9", placement: "\"Priya S.X026R02\" is in no band", __pickleIndex: "53", exampleTags: []) — pending

Step trace:
```
Given the participant "Priya S.X026R02" (`priya-X026R02@example.com`) with a daily goal started 2026-11-18
-> done: GivenSteps.GivenTheParticipantWithAGoal("Priya S.X026R02", "priya-X026R02@exa...", "a daily goal star...") (0,2s)
And at 2026-11-27T09:00:00Z `priya-X026R02@example.com` records Yes for each date from 2026-11-18 to 2026-11-26
-> done: GivenSteps.GivenAtTimeRecords("2026-11-27T09:00:00Z", "priya-X026R02@exa...", "Yes for each date...") (0,0s)
And at 2026-11-27T10:00:00Z `priya-X026R02@example.com` ends the goal with the outcome Abandoned and no note
-> done: GivenSteps.GivenAtTimeEnds("2026-11-27T10:00:00Z", "priya-X026R02@exa...", "the goal", "Abandoned", "no note") (0,0s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "Priya S.X026R02" is in no band
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.AnEndedAttemptsResultsCountItsEndingDateBelongsToNoAttempt(String n, String endTime, String counted, String placement, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 273
[non-AC frame(s) hidden]
```

### F010/AC-011 Turning participation off skips the name checks and keeps the stored name(n: "01", name: "\"\"", __pickleIndex: "18", exampleTags: []) — failed

Step trace:
```
Given the participant "Anna K.X011R01" (`anna-X011R01@example.com`)
-> done: GivenSteps.GivenTheParticipant("Anna K.X011R01", "anna-X011R01@exam...") (0,1s)
And the participant "TakenX011R01" (`taken-X011R01@example.com`)
-> done: GivenSteps.GivenTheParticipant("TakenX011R01", "taken-X011R01@exa...") (0,1s)
When `anna-X011R01@example.com` turns participation off with the name ""
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTurnsParticipationOffWithTheName(String, String, String)' should have 2 parameters
Then the result is "You no longer take part. Your private history stays."
-> skipped because of previous errors
And reading the participation of `anna-X011R01@example.com` gives "not taking part" and the public display name "Anna K.X011R01"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTurnsParticipationOffWithTheName(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TurningParticipationOffSkipsTheNameChecksAndKeepsTheStoredName(String n, String name, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 118
[non-AC frame(s) hidden]
```

### F010/AC-022 The window is the 30 dates before the current date, and paused days are not counted — pending

Step trace:
```
Given the participant "Lena M.X022" (`lena-X022@example.com`) with a daily goal started 2026-10-30
-> done: GivenSteps.GivenTheParticipantWithAGoal("Lena M.X022", "lena-X022@example...", "a daily goal star...") (0,2s)
And at 2026-10-31T08:00:00Z `lena-X022@example.com` records No for 2026-10-30
-> done: GivenSteps.GivenAtTimeRecords("2026-10-31T08:00:00Z", "lena-X022@example...", "No for 2026-10-30") (0,0s)
And at 2026-10-31T09:00:00Z `lena-X022@example.com` pauses the goal from 2026-10-31 until 2026-11-17 without a reason
-> done: GivenSteps.GivenAtTimePauses("2026-10-31T09:00:00Z", "lena-X022@example...", "the goal", "2026-10-31", "2026-11-17", "without a reason") (0,0s)
And at 2026-11-28T09:00:00Z `lena-X022@example.com` records Yes for each date from 2026-11-18 to 2026-11-26
-> done: GivenSteps.GivenAtTimeRecords("2026-11-28T09:00:00Z", "lena-X022@example...", "Yes for each date...") (0,0s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "Lena M.X022" is in "90%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheWindowIsThe30DatesBeforeTheCurrentDateAndPausedDaysAreNotCounted() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 239
[non-AC frame(s) hidden]
```

### F010/AC-019 The band limits are taken exactly(n: "05", records: "Yes on 2026-11-18 to 2026-11-23", metOf10Counted: "6", band: "\"50%+\"", __pickleIndex: "41", exampleTags: []) — pending

Step trace:
```
Given the participant "MemberX019R05" (`member-X019R05@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-23
-> done: GivenSteps.GivenTheParticipantWithAGoal("MemberX019R05", "member-X019R05@ex...", "a daily goal star...") (0,3s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "MemberX019R05" is in "50%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheBandLimitsAreTakenExactly(String n, String records, String metOf10Counted, String band, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 198
[non-AC frame(s) hidden]
```

### F010/AC-020 No rounding before comparing with a band limit(n: "01", start: "2026-11-09", firstYes: "2026-11-09", lastYes: "2026-11-25", metOfCounted: "17 of 19 (89.47%)", band: "\"70%+\"", __pickleIndex: "45", exampleTags: []) — pending

Step trace:
```
Given the participant "Chen W.X020R01" (`chen-X020R01@example.com`) with a daily goal started 2026-11-09 and Yes on 2026-11-09 to 2026-11-25
-> done: GivenSteps.GivenTheParticipantWithAGoal("Chen W.X020R01", "chen-X020R01@exam...", "a daily goal star...") (0,2s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "Chen W.X020R01" is in "70%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.NoRoundingBeforeComparingWithABandLimit(String n, String start, String firstYes, String lastYes, String metOfCounted, String band, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 215
[non-AC frame(s) hidden]
```

### F010/AC-019 The band limits are taken exactly(n: "08", records: "no record", metOf10Counted: "0", band: "\"Below 50%\"", __pickleIndex: "44", exampleTags: []) — pending

Step trace:
```
Given the participant "MemberX019R08" (`member-X019R08@example.com`) with a daily goal started 2026-11-18 and no record
-> done: GivenSteps.GivenTheParticipantWithAGoal("MemberX019R08", "member-X019R08@ex...", "a daily goal star...") (0,2s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "MemberX019R08" is in "Below 50%"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheBandLimitsAreTakenExactly(String n, String records, String metOf10Counted, String band, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 198
[non-AC frame(s) hidden]
```

### F010/AC-017 Ten counted results with nine Met give "90%+"; Pending results are not counted — pending

Step trace:
```
Given the participant "Anna K.X017" (`anna-X017@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
-> done: GivenSteps.GivenTheParticipantWithAGoal("Anna K.X017", "anna-X017@example...", "a daily goal star...") (0,3s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "Anna K.X017" is in "90%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TenCountedResultsWithNineMetGive90PendingResultsAreNotCounted() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 183
[non-AC frame(s) hidden]
```

### F010/AC-053 The band summary counts only participants in a band — pending

Step trace:
```
Given the AC database is reset
-> done: GivenSteps.GivenTheAcDatabaseIsReset() (0,2s)
And the participant "AdaX053" (`ada-X053@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
-> done: GivenSteps.GivenTheParticipantWithAGoal("AdaX053", "ada-X053@example.com", "a daily goal star...") (0,3s)
And the participant "BenX053" (`ben-X053@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-25
-> done: GivenSteps.GivenTheParticipantWithAGoal("BenX053", "ben-X053@example.com", "a daily goal star...") (0,1s)
And the participant "CleoX053" (`cleo-X053@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-24
-> done: GivenSteps.GivenTheParticipantWithAGoal("CleoX053", "cleo-X053@example...", "a daily goal star...") (0,1s)
And the participant "DanX053" (`dan-X053@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-23
-> done: GivenSteps.GivenTheParticipantWithAGoal("DanX053", "dan-X053@example.com", "a daily goal star...") (0,1s)
And the participant "EvaX053" (`eva-X053@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-22
-> done: GivenSteps.GivenTheParticipantWithAGoal("EvaX053", "eva-X053@example.com", "a daily goal star...") (0,1s)
And the participant "FinnX053" (`finn-X053@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-21
-> done: GivenSteps.GivenTheParticipantWithAGoal("FinnX053", "finn-X053@example...", "a daily goal star...") (0,1s)
And the participant "GiaX053" (`gia-X053@example.com`) with a daily goal started 2026-11-18 with no record
-> done: GivenSteps.GivenTheParticipantWithAGoal("GiaX053", "gia-X053@example.com", "a daily goal star...") (0,1s)
When the anonymous visitor reads the band summary
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the band summary")]
public void WhenTheAnonymousVisitorReadsTheBandSummary()
{
    throw new PendingStepException();
}

Then it gives 90%+: 1, 70%+: 2, 50%+: 2, Below 50%: 2
-> skipped because of previous errors
And the bands give "90%+" listing exactly "AdaX053"; "70%+" exactly "BenX053", "CleoX053"; "50%+" exactly "DanX053", "EvaX053"; "Below 50%" exactly "FinnX053", "GiaX053"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheBandSummaryCountsOnlyParticipantsInABand() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 570
[non-AC frame(s) hidden]
```

### F010/AC-031 A registered user who does not take part is in no band — pending

Step trace:
```
Given the registered user `nina-X031@example.com` with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
-> done: GivenSteps.GivenTheRegisteredUserWithAGoal("nina-X031@example...", "a daily goal star...") (0,2s)
And the participant "IvanX031" (`ivan-X031@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
-> done: GivenSteps.GivenTheParticipantWithAGoal("IvanX031", "ivan-X031@example...", "a daily goal star...") (0,1s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "IvanX031" is in "90%+"
-> skipped because of previous errors
And no band lists `nina-X031@example.com` or an entry without a public display name
-> skipped because of previous errors
And reading the participation of `nina-X031@example.com` gives "not taking part" and no public display name
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.ARegisteredUserWhoDoesNotTakePartIsInNoBand() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 315
[non-AC frame(s) hidden]
```

### F010/AC-011 Turning participation off skips the name checks and keeps the stored name(n: "04", name: "\"TakenX011R04\"", __pickleIndex: "21", exampleTags: []) — failed

Step trace:
```
Given the participant "Anna K.X011R04" (`anna-X011R04@example.com`)
-> done: GivenSteps.GivenTheParticipant("Anna K.X011R04", "anna-X011R04@exam...") (0,1s)
And the participant "TakenX011R04" (`taken-X011R04@example.com`)
-> done: GivenSteps.GivenTheParticipant("TakenX011R04", "taken-X011R04@exa...") (0,1s)
When `anna-X011R04@example.com` turns participation off with the name "TakenX011R04"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTurnsParticipationOffWithTheName(String, String, String)' should have 2 parameters
Then the result is "You no longer take part. Your private history stays."
-> skipped because of previous errors
And reading the participation of `anna-X011R04@example.com` gives "not taking part" and the public display name "Anna K.X011R04"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTurnsParticipationOffWithTheName(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TurningParticipationOffSkipsTheNameChecksAndKeepsTheStoredName(String n, String name, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 118
[non-AC frame(s) hidden]
```

### F010/AC-014 An administrator cannot read or change participation(n: "05", action: "takes part as \"admin@example.com\"", __pickleIndex: "29", exampleTags: []) — failed

Step trace:
```
Given the administrator `admin-X014R05@example.com`
-> done: GivenSteps.GivenTheAdministrator("admin-X014R05@exa...") (0,1s)
When `admin-X014R05@example.com` takes part as "admin@example.com"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "Community comparison is for registered users."
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.AnAdministratorCannotReadOrChangeParticipation(String n, String action, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 148
[non-AC frame(s) hidden]
```

### F010/AC-025 Results of goals on custom habits are not counted — pending

Step trace:
```
Given the participant "OlgaX025" (`olga-X025@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
-> done: GivenSteps.GivenTheParticipantWithAGoal("OlgaX025", "olga-X025@example...", "a daily goal star...") (0,2s)
And `olga-X025@example.com` has a daily goal on the custom habit `Evening walkX025` started 2026-11-18 with no record
-> done: GivenSteps.GivenAccountHasAGoal("olga-X025@example...", "a daily goal on t...") (0,0s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "OlgaX025" is in "90%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.ResultsOfGoalsOnCustomHabitsAreNotCounted() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 264
[non-AC frame(s) hidden]
```

### F010/AC-006 A name with "@" is refused, after the length check(n: "03", name: "\"X006R03@nnnnnnnnnnnnnnnnnnnnnnn\"", result: "\"The public display name can have at most 30 char"···, __pickleIndex: "10", exampleTags: []) — failed

Step trace:
```
Given the registered user `at-X006R03@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("at-X006R03@exampl...") (0,1s)
When `at-X006R03@example.com` takes part as "X006R03@nnnnnnnnnnnnnnnnnnnnnnn"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "The public display name can have at most 30 characters."
-> skipped because of previous errors
And reading the participation of `at-X006R03@example.com` gives "not taking part" and no public display name
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.ANameWithIsRefusedAfterTheLengthCheck(String n, String name, String result, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 56
[non-AC frame(s) hidden]
```

### F010/AC-009 A rename frees the old name — failed

Step trace:
```
Given the participant "Anna K.X009" (`anna-X009@example.com`), who at 2026-11-30T10:00:00Z took part as "Anna KovalenkoX009", which gave "You take part in community comparison."
-> done: GivenSteps.GivenTheParticipantWhoTookPartAs("Anna K.X009", "anna-X009@example...", "2026-11-30T10:00:00Z", "Anna KovalenkoX009", "You take part in ...") (0,1s)
And the registered user `other-X009@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("other-X009@exampl...") (0,1s)
When `other-X009@example.com` takes part as "Anna K.X009"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "You take part in community comparison."
-> skipped because of previous errors
And reading the participation of `other-X009@example.com` gives "taking part" and the public display name "Anna K.X009"
-> skipped because of previous errors
And reading the participation of `anna-X009@example.com` gives "taking part" and the public display name "Anna KovalenkoX009"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.ARenameFreesTheOldName() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 99
[non-AC frame(s) hidden]
```

### F010/AC-002 Taking part saves the name, and a participant without goals is in no band yet — failed

Step trace:
```
Given the registered user `anna-X002@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("anna-X002@example...") (0,1s)
When `anna-X002@example.com` takes part as "Anna K.X002"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "You take part in community comparison."
-> skipped because of previous errors
And reading the participation of `anna-X002@example.com` gives "taking part", the public display name "Anna K.X002" and "Not in a band yet: you need at least 10 finalized results in the last 30 days."
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TakingPartSavesTheNameAndAParticipantWithoutGoalsIsInNoBandYet() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 15
[non-AC frame(s) hidden]
```

### F010/AC-019 The band limits are taken exactly(n: "02", records: "Yes on 2026-11-18 to 2026-11-26", metOf10Counted: "9", band: "\"90%+\"", __pickleIndex: "38", exampleTags: []) — pending

Step trace:
```
Given the participant "MemberX019R02" (`member-X019R02@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
-> done: GivenSteps.GivenTheParticipantWithAGoal("MemberX019R02", "member-X019R02@ex...", "a daily goal star...") (0,3s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "MemberX019R02" is in "90%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheBandLimitsAreTakenExactly(String n, String records, String metOf10Counted, String band, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 198
[non-AC frame(s) hidden]
```

### F010/AC-056 The bands carry no percentage, result count or streak of a participant — pending

Step trace:
```
Given the participant "AdaX056" (`ada-X056@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
-> done: GivenSteps.GivenTheParticipantWithAGoal("AdaX056", "ada-X056@example.com", "a daily goal star...") (0,2s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "AdaX056" is in "90%+"
-> skipped because of previous errors
And the entry of "AdaX056" gives its public display name and nothing else: no percentage ("90%"), no count of results ("9", "10", "9 of 10"), no streak and no rank or position
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheBandsCarryNoPercentageResultCountOrStreakOfAParticipant() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 612
[non-AC frame(s) hidden]
```

### F010/AC-057 A registered user reads only their own participation — pending

Step trace:
```
Given the participant "AnnaX057" (`anna-X057@example.com`)
-> done: GivenSteps.GivenTheParticipant("AnnaX057", "anna-X057@example...") (0,1s)
And the registered user `other-X057@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("other-X057@exampl...") (0,1s)
When `other-X057@example.com` reads the participation
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("`other-X{int}@example\.com` reads the participation")]
public void WhenOther_XExample_ComReadsTheParticipation(int p0)
{
    throw new PendingStepException();
}

Then it gives "not taking part" and no public display name
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.ARegisteredUserReadsOnlyTheirOwnParticipation() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 619
[non-AC frame(s) hidden]
```

### F010/AC-023 The counted results of all goals are taken together — pending

Step trace:
```
Given the participant "Marco R.X023" (`marco-X023@example.com`) with a daily goal on `ReadingX023` started 2026-11-09 and Yes on 2026-11-09 to 2026-11-27
-> done: GivenSteps.GivenTheParticipantWithAGoal("Marco R.X023", "marco-X023@exampl...", "a daily goal on `...") (0,2s)
And `marco-X023@example.com` has a daily goal on `WalkingX023` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-20
-> done: GivenSteps.GivenAccountHasAGoal("marco-X023@exampl...", "a daily goal on `...") (0,0s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "Marco R.X023" is in "70%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheCountedResultsOfAllGoalsAreTakenTogether() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 248
[non-AC frame(s) hidden]
```

### F010/AC-005 A name of 30 characters after trimming is saved, one of 31 is refused(n: "03", name: "\"  X005R03nnnnnnnnnnnnnnnnnnnnnnn  \"", result: "\"You take part in community comparison.\"", participation: "\"taking part\" and the public display name \"X005"···, __pickleIndex: "7", exampleTags: []) — failed

Step trace:
```
Given the registered user `long-X005R03@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("long-X005R03@exam...") (0,1s)
When `long-X005R03@example.com` takes part as "  X005R03nnnnnnnnnnnnnnnnnnnnnnn  "
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "You take part in community comparison."
-> skipped because of previous errors
And reading the participation of `long-X005R03@example.com` gives "taking part" and the public display name "X005R03nnnnnnnnnnnnnnnnnnnnnnn"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.ANameOf30CharactersAfterTrimmingIsSavedOneOf31IsRefused(String n, String name, String result, String participation, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 41
[non-AC frame(s) hidden]
```

### F010/AC-019 The band limits are taken exactly(n: "03", records: "Yes on 2026-11-18 to 2026-11-25", metOf10Counted: "8", band: "\"70%+\"", __pickleIndex: "39", exampleTags: []) — pending

Step trace:
```
Given the participant "MemberX019R03" (`member-X019R03@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-25
-> done: GivenSteps.GivenTheParticipantWithAGoal("MemberX019R03", "member-X019R03@ex...", "a daily goal star...") (0,2s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "MemberX019R03" is in "70%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheBandLimitsAreTakenExactly(String n, String records, String metOf10Counted, String band, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 198
[non-AC frame(s) hidden]
```

### F010/AC-011 Turning participation off skips the name checks and keeps the stored name(n: "02", name: "\"anna@example.com\"", __pickleIndex: "19", exampleTags: []) — failed

Step trace:
```
Given the participant "Anna K.X011R02" (`anna-X011R02@example.com`)
-> done: GivenSteps.GivenTheParticipant("Anna K.X011R02", "anna-X011R02@exam...") (0,1s)
And the participant "TakenX011R02" (`taken-X011R02@example.com`)
-> done: GivenSteps.GivenTheParticipant("TakenX011R02", "taken-X011R02@exa...") (0,1s)
When `anna-X011R02@example.com` turns participation off with the name "anna@example.com"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTurnsParticipationOffWithTheName(String, String, String)' should have 2 parameters
Then the result is "You no longer take part. Your private history stays."
-> skipped because of previous errors
And reading the participation of `anna-X011R02@example.com` gives "not taking part" and the public display name "Anna K.X011R02"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTurnsParticipationOffWithTheName(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TurningParticipationOffSkipsTheNameChecksAndKeepsTheStoredName(String n, String name, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 118
[non-AC frame(s) hidden]
```

### F010/AC-024 Results of several goals are not rounded either — pending

Step trace:
```
Given the participant "NoraX024" (`nora-X024@example.com`) with a daily goal on `ReadingX024` started 2026-11-09 and Yes on 2026-11-09 to 2026-11-27
-> done: GivenSteps.GivenTheParticipantWithAGoal("NoraX024", "nora-X024@example...", "a daily goal on `...") (0,2s)
And `nora-X024@example.com` has a daily goal on `WalkingX024` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-24
-> done: GivenSteps.GivenAccountHasAGoal("nora-X024@example...", "a daily goal on `...") (0,0s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "NoraX024" is in "70%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.ResultsOfSeveralGoalsAreNotRoundedEither() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 256
[non-AC frame(s) hidden]
```

### F010/AC-008 A participant's own name is not taken by themselves(n: "02", name: "\"anna k.X008R02\"", __pickleIndex: "15", exampleTags: []) — failed

Step trace:
```
Given the participant "Anna K.X008R02" (`anna-X008R02@example.com`)
-> done: GivenSteps.GivenTheParticipant("Anna K.X008R02", "anna-X008R02@exam...") (0,1s)
When `anna-X008R02@example.com` takes part as "anna k.X008R02"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "You take part in community comparison."
-> skipped because of previous errors
And reading the participation of `anna-X008R02@example.com` gives "taking part" and the public display name "anna k.X008R02"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.AParticipantsOwnNameIsNotTakenByThemselves(String n, String name, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 85
[non-AC frame(s) hidden]
```

### F010/AC-015 An administrator's refused attempt stores no name — failed

Step trace:
```
Given the administrator `admin-X015@example.com`, whose attempt at 2026-11-30T10:00:00Z to take part as "Admin NameX015" gave "Community comparison is for registered users."
-> done: GivenSteps.GivenTheAdministratorWhoseAttempt("admin-X015@exampl...", "2026-11-30T10:00:00Z", "Admin NameX015", "Community compari...") (0,1s)
And the registered user `other-X015@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("other-X015@exampl...") (0,1s)
When `other-X015@example.com` takes part as "Admin NameX015"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "You take part in community comparison."
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.AnAdministratorsRefusedAttemptStoresNoName() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 164
[non-AC frame(s) hidden]
```

### F010/AC-019 The band limits are taken exactly(n: "04", records: "Yes on 2026-11-18 to 2026-11-24", metOf10Counted: "7", band: "\"70%+\"", __pickleIndex: "40", exampleTags: []) — pending

Step trace:
```
Given the participant "MemberX019R04" (`member-X019R04@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-24
-> done: GivenSteps.GivenTheParticipantWithAGoal("MemberX019R04", "member-X019R04@ex...", "a daily goal star...") (0,3s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "MemberX019R04" is in "70%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheBandLimitsAreTakenExactly(String n, String records, String metOf10Counted, String band, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 198
[non-AC frame(s) hidden]
```

### F010/AC-004 An empty or blank name is refused and nothing changes(n: "01", name: "\"\"", __pickleIndex: "3", exampleTags: []) — failed

Step trace:
```
Given the registered user `blank-X004R01@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("blank-X004R01@exa...") (0,1s)
When `blank-X004R01@example.com` takes part as ""
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "Enter a public display name."
-> skipped because of previous errors
And reading the participation of `blank-X004R01@example.com` gives "not taking part" and no public display name
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.AnEmptyOrBlankNameIsRefusedAndNothingChanges(String n, String name, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 29
[non-AC frame(s) hidden]
```

### F010/AC-008 A participant's own name is not taken by themselves(n: "01", name: "\"Anna K.X008R01\"", __pickleIndex: "14", exampleTags: []) — failed

Step trace:
```
Given the participant "Anna K.X008R01" (`anna-X008R01@example.com`)
-> done: GivenSteps.GivenTheParticipant("Anna K.X008R01", "anna-X008R01@exam...") (0,1s)
When `anna-X008R01@example.com` takes part as "Anna K.X008R01"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "You take part in community comparison."
-> skipped because of previous errors
And reading the participation of `anna-X008R01@example.com` gives "taking part" and the public display name "Anna K.X008R01"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.AParticipantsOwnNameIsNotTakenByThemselves(String n, String name, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 85
[non-AC frame(s) hidden]
```

### F010/AC-005 A name of 30 characters after trimming is saved, one of 31 is refused(n: "02", name: "\"X005R02nnnnnnnnnnnnnnnnnnnnnnnn\"", result: "\"The public display name can have at most 30 char"···, participation: "\"not taking part\" and no public display name", __pickleIndex: "6", exampleTags: []) — failed

Step trace:
```
Given the registered user `long-X005R02@example.com`
-> done: GivenSteps.GivenTheRegisteredUser("long-X005R02@exam...") (0,1s)
When `long-X005R02@example.com` takes part as "X005R02nnnnnnnnnnnnnnnnnnnnnnnn"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "The public display name can have at most 30 characters."
-> skipped because of previous errors
And reading the participation of `long-X005R02@example.com` gives "not taking part" and no public display name
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.ANameOf30CharactersAfterTrimmingIsSavedOneOf31IsRefused(String n, String name, String result, String participation, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 41
[non-AC frame(s) hidden]
```

### F010/AC-035 A per-week period is placed in the window by its Sunday — pending

Step trace:
```
Given the participant "WendyX035" (`wendy-X035@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-23
-> done: GivenSteps.GivenTheParticipantWithAGoal("WendyX035", "wendy-X035@exampl...", "a daily goal star...") (0,2s)
And `wendy-X035@example.com` has a weekly goal on `WalkingX035` started 2026-10-19 and Yes on 2026-10-27, 2026-11-03, 2026-11-10 and 2026-11-17
-> done: GivenSteps.GivenAccountHasAGoal("wendy-X035@exampl...", "a weekly goal on ...") (0,0s)
When the anonymous visitor reads the bands
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: WhenSteps.WhenTheActorReads().
-> undefined: Change the scope or use the following code to create a new step definition:
        [When("the anonymous visitor reads the bands")]
public void WhenTheAnonymousVisitorReadsTheBands()
{
    throw new PendingStepException();
}

Then "WendyX035" is in "70%+"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.MissingStepDefinitionException : No matching step definition found for one or more steps.
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.APer_WeekPeriodIsPlacedInTheWindowByItsSunday() in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 346
[non-AC frame(s) hidden]
```

### F010/AC-016 The anonymous visitor cannot read or change participation(n: "02", action: "takes part as \"Visitor X016R02\"", __pickleIndex: "32", exampleTags: []) — failed

Step trace:
```
When the anonymous visitor takes part as "Visitor X016R02"
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
Then the result is "You are not signed in."
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F010.WhenSteps.WhenTakesPartAs(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F010.CommunityFeature.TheAnonymousVisitorCannotReadOrChangeParticipation(String n, String action, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\speckit-specify-slice-9-727a1a\tests\HT.AcceptanceTests\Features\F010\community.feature:line 169
[non-AC frame(s) hidden]
```

## Regression (other features)

Total: 1418 · passed: 1418 · failed: 0 · pending: 0 · skipped: 0

| Feature | Scenario | Tags | Outcome | Duration |
|---|---|---|---|---|
| F009 | The week in progress keeps its target, the next week is judged by the new one | @F009 @AC-008 @FR-002 @FR-006 @US1-AS7 | passed | 00:00:00.1262371 |
| F005 | The anonymous visitor gets "You are not signed in." from every use case of this slice(n: "05", useCase: "history", __pickleIndex: "205", exampleTags: []) | @F005 @AC-050 @FR-018 @US6-AS4 | passed | 00:00:00.1038390 |
| F004 | Every suggested starting goal of the seed catalog can be created unchanged | @F004 @AC-020 @FR-007 | passed | 00:00:00.6199788 |
| F002 | Demo loading without a valid demo password creates no catalog and no custom habit(n: "03", demoPassword: "`walk4`", result: "\"demo password does not meet the password rule\"", __pickleIndex: "243", exampleTags: []) | @F002 @AC-063 @FR-030 @FR-031 @US6-AS4 | passed | 00:00:00.3652101 |
| F007 | A user with no goals gets counts of 0 and empty lists | @F007 @AC-037 @FR-013 @US6-AS7 | passed | 00:00:00.0980801 |
| F009 | An ended goal cannot be ended again(n: "02", outcome: "no outcome", __pickleIndex: "69", exampleTags: []) | @F009 @AC-031 @FR-007 @US2-AS8 | passed | 00:00:00.1374973 |
| F004 | Goals are listed by name ignoring case, then in creation order | @F004 @AC-022 @FR-009 @FR-015 | passed | 00:00:00.1154392 |
| F007 | Every streak carries the unit of its goal, singular for 1(n: "03", settings: "Build, yes/no, 1 time per day", created: "2026-11-01T08:00:00Z", start: "2026-11-01", yes: "no date", read: "2026-11-06T10:00:00Z", streak: "\"0 days\"", number: "0", unit: "\"days\"", __pickleIndex: "25", exampleTags: []) | @F007 @AC-014 @FR-004 @US2-AS6 | passed | 00:00:00.1009768 |
| F004 | Each field refusal of goal creation, with its message(n: "15", settings: "Build, duration 15 with no duration unit, 3 times "···, message: "\"Choose minutes or hours.\"", __pickleIndex: "22", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1730979 |
| F005 | A day that has not begun on the goal's timeline cannot be recorded(n: "04", timeZone: "UTC", schedule: "fixed days on all seven days", time: "`2026-11-18T23:59:59Z`", date: "2026-11-19", result: "the result is \"You cannot record a day that has n"···, __pickleIndex: "12", exampleTags: []) | @F005 @AC-006 @FR-002 @US1-AS6 | passed | 00:00:00.0983072 |
| F004 | Editing a custom habit renames its goals but never changes their settings | @F004 @AC-050 @FR-010 @FR-035 @US5-AS5 | passed | 00:00:00.1059579 |
| F001 | Registration refuses an email that is not valid(email: "\"ana@example.\"", whyItIsNotValid: "domain has one non-empty part, before an empty one", __pickleIndex: "12", exampleTags: []) | @F001 @AC-004 @FR-003 @US1-AS5 | passed | 00:00:00.0008497 |
| F004 | A demo goal finds its catalog habit by name ignoring case, and only "Coffee" may be Unpublished | @F004 @AC-067 @FR-040 | passed | 00:00:00.6290467 |
| F005 | A note has at most 500 characters(n: "02", action: "saves the note a text of 500 characters for 2026-1"···, result: "saving the note succeeds and the history from 2026"···, __pickleIndex: "147", exampleTags: []) | @F005 @AC-038 @FR-005 @FR-007 @US4-AS4 | passed | 00:00:00.1010516 |
| F008 | A date that is not a commitment of the goal cannot be excused(n: "02", date: "2026-10-30", __pickleIndex: "19", exampleTags: []) | @F008 @AC-010 @FR-002 @US1-AS7 | passed | 00:00:00.1022512 |
| F007 | Around a clock change forward, a grace period ends at 01:00 local time and a 23-hour day counts once(n: "02", read: "2026-03-30T23:00:00Z", consistency: "\"83% (5 of 6)\"", current: "\"0 commitments\"", date: "2026-03-28", state: "Missed", __pickleIndex: "110", exampleTags: []) | @F007 @AC-061 @FR-001 @FR-003 @FR-008 | passed | 00:00:00.1510247 |
| F004 | An account name is given only to its own account; administrators have their own | @F004 @AC-090 @FR-028 @FR-029 @US11-AS7 | passed | 00:00:00.2642051 |
| F008 | A current or past pause cannot be cancelled(n: "01", last: "2026-11-22", kind: "current", __pickleIndex: "80", exampleTags: []) | @F008 @AC-049 @FR-011 @US2-AS7 | passed | 00:00:00.0985811 |
| F005 | Changing a record checks the record, the value and the note as recording does, and stores only what belongs to the measurement(n: "10", measurement: "yes/no", before: "No", change: "the record of 2026-11-18 to Yes together with the "···, result: "changing succeeds with the state Met, a correction"···, __pickleIndex: "234", exampleTags: []) | @F005 @AC-064 @FR-004 @FR-005 @FR-006 @FR-007 | passed | 00:00:00.1143786 |
| F004 | The Home greeting follows the time of day in the account's time zone(n: "05", time: "`2026-11-18T15:59:00Z` (17:59 in Kyiv)", greeting: "\"Good afternoon, Yuri\"", __pickleIndex: "282", exampleTags: []) | @F004 @AC-086 @FR-029 @US11-AS3 | passed | 00:00:00.0936294 |
| F004 | Starting from a custom habit gives only Build or Reduce from its intent(n: "01", intent: "Build", __pickleIndex: "181", exampleTags: []) | @F004 @AC-046 @FR-007 @US5-AS1 | passed | 00:00:00.0922569 |
| F005 | An ended commitment or period stays Pending during its grace period, even when its records reach the target(n: "06", settings: "yes/no, 1 time per day", value: "Yes", time: "`2026-11-20T23:59:59Z`", entry: "Pending, grace ends `2026-11-21T00:00:00Z`, progre"···, __pickleIndex: "91", exampleTags: []) | @F005 @AC-021 @FR-012 @US2-AS11 | passed | 00:00:00.1049215 |
| F004 | Each field refusal of goal creation, with its message(n: "04", settings: "Build, yes/no with the count unit `pages`, fixed d"···, message: "\"A yes/no goal has no amount or unit.\"", __pickleIndex: "11", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1892046 |
| F005 | A date that belongs to no commitment or period cannot be recorded(n: "05", schedule: "3 times per week", createdAt: "`2026-11-18T10:00:00Z`", startDate: "2026-11-18", date: "2026-11-22", why: "before the first week, and not begun: the date che"···, __pickleIndex: "8", exampleTags: []) | @F005 @AC-005 @FR-002 @US1-AS5 | passed | 00:00:00.0995994 |
| F009 | A change cannot switch the schedule kind(n: "03", goal: "`Yoga, 3 times a week`", settings: "Build, yes/no, fixed days on Monday, Wednesday and"···, current: "Build, yes/no, 3 times per week", __pickleIndex: "18", exampleTags: []) | @F009 @AC-010 @FR-001 @FR-003 @US1-AS8 | passed | 00:00:00.1036463 |
| F005 | A day that has not begun on the goal's timeline cannot be recorded(n: "07", timeZone: "Europe/Kyiv", schedule: "fixed days on all seven days", time: "`2026-11-18T22:00:00Z`", date: "2026-11-19", result: "recording succeeds with the state Due, not a corre"···, __pickleIndex: "15", exampleTags: []) | @F005 @AC-006 @FR-002 @US1-AS6 | passed | 00:00:00.1009169 |
| F005 | A commitment in the old time zone becomes final, and is corrected, at the end of its own grace period(n: "01", time: "`2026-11-19T21:59:59Z`", state: "Pending", correction: "not a correction", __pickleIndex: "119", exampleTags: []) | @F005 @AC-031 @FR-006 @FR-015 @US3-AS6 | passed | 00:00:00.1155707 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "11", second: "Reduce, count 1000 `sweets`, 1 time per day", result: "\"Enter a whole number from 0 to 999.\"", __pickleIndex: "126", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0847398 |
| F002 | Suggested starting goals keep their order and the card shows the marked one | @F002 @AC-034 @FR-006 @US3-AS14 | passed | 00:00:00.1000235 |
| F004 | A custom habit is looked up only among the acting user's custom habits(n: "05", action: "creates a goal with Build, yes/no, fixed days Mond"···, habit: "an identifier that the test creates and that belon"···, __pickleIndex: "145", exampleTags: []) | @F004 @AC-033 @FR-008 @US3-AS5 | passed | 00:00:00.2566126 |
| F009 | An ended attempt's Missed result of the current week is not counted | @F009 @AC-074 @FR-019 | passed | 00:00:00.1390243 |
| F002 | The text and kind of a suggested starting goal follow fixed rules(n: "08", fields: "Build, yes/no, fixed days Monday, Tuesday, Wednesd"···, text: "\"4 days a week\"", kind: "\"Yes/no · fixed days Mon–Wed, Sat\"", __pickleIndex: "35", exampleTags: []) | @F002 @AC-015 @FR-017 @US2-AS3 | passed | 00:00:00.2273290 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "05", settings: "Build, yes/no, 1 time per day", targetText: "\"once a day\"", __pickleIndex: "91", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.1013170 |
| F002 | A registered user cannot manage the catalog(n: "06", action: "unpublishes `A030 06 Draft`", __pickleIndex: "93", exampleTags: []) | @F002 @AC-030 @FR-014 @US3-AS11 | passed | 00:00:00.1797870 |
| F004 | Each field refusal of goal creation, with its message(n: "01", settings: "no Build or Reduce, count 20 `pages`, 3 times per "···, message: "\"Choose Build or Reduce.\"", __pickleIndex: "8", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1791945 |
| F002 | A custom habit is not a catalog habit for the administrator(n: "04", action: "unpublishes", __pickleIndex: "107", exampleTags: []) | @F002 @AC-033 @FR-013 @FR-024 @US3-AS13 | passed | 00:00:00.1546089 |
| F009 | Another registered user cannot use any use case of this slice on someone else's goal(n: "01", action: "changes the settings of the goal of `f9.ac084.01.a"···, __pickleIndex: "158", exampleTags: []) | @F009 @AC-084 @FR-022 @US5-AS1 | passed | 00:00:00.2273237 |
| F002 | Each of the six categories can be given to a catalog habit(n: "05", category: "Home", __pickleIndex: "162", exampleTags: []) | @F002 @AC-043 @FR-002 | passed | 00:00:00.0883390 |
| F002 | Browsing by intent returns only that intent(n: "01", intent: "Reduce", sugar: "contains", water: "does not contain", __pickleIndex: "5", exampleTags: []) | @F002 @AC-004 @FR-009 @US1-AS4 | passed | 00:00:00.0806936 |
| F004 | Demo loading run again gives existing demo accounts no goals | @F004 @AC-065 @FR-040 @US9-AS2 | passed | 00:00:04.9471874 |
| F004 | Reading a goal gives the version of its current date and the one later version(n: "06", schedule: "1 time per day", startDate: "2026-12-01", time: "`2026-11-18T12:00:00Z`", versions: "the time zone `America/New_York` from 2026-12-01 a"···, __pickleIndex: "248", exampleTags: []) | @F004 @AC-073 @FR-016 @FR-026 @US10-AS6 | passed | 00:00:00.1070161 |
| F009 | A change with a value that goal creation refuses is refused with its message(n: "10", settings: "Build, duration 15 minutes, no schedule", message: "\"Choose fixed days or how many times.\"", __pickleIndex: "30", exampleTags: []) | @F009 @AC-011 @FR-003 @US1-AS9 | passed | 00:00:00.1076883 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "01", second: "no Build or Reduce, yes/no, 1 time per day", result: "\"Choose Build or Reduce.\"", __pickleIndex: "116", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0824708 |
| F002 | A catalog habit's identifier and a deleted custom habit do not exist as custom habits(n: "04", action: "reads a custom habit with the identifier of `A058 "···, __pickleIndex: "234", exampleTags: []) | @F002 @AC-058 @FR-022 | passed | 00:00:00.1814352 |
| F008 | A final commitment cannot be excused(n: "02", setup: "records Yes for 2026-11-04", date: "2026-11-04", state: "Met", __pickleIndex: "8", exampleTags: []) | @F008 @AC-006 @FR-002 @US1-AS4 | passed | 00:00:00.0918810 |
| F004 | A value that is not a named time zone is refused and changes nothing(n: "04", value: "`Etc/UTC`", __pickleIndex: "252", exampleTags: []) | @F004 @AC-074 @FR-024 @FR-026 @US10-AS7 | passed | 00:00:00.1332588 |
| F009 | A change cannot switch the schedule kind(n: "02", goal: "`Reading, 15 min daily`", settings: "Build, duration 15 minutes, 1 time per day", current: "Build, duration 15 minutes, fixed days on all seve"···, __pickleIndex: "17", exampleTags: []) | @F009 @AC-010 @FR-001 @FR-003 @US1-AS8 | passed | 00:00:00.1045492 |
| F005 | Changing a record checks the record, the value and the note as recording does, and stores only what belongs to the measurement(n: "01", measurement: "count 5 `pages`", before: "5", change: "the record of 2026-11-18 to no value", result: "the result is \"Enter a whole number from 0 to 999"···, __pickleIndex: "225", exampleTags: []) | @F005 @AC-064 @FR-004 @FR-005 @FR-006 @FR-007 | passed | 00:00:00.1050763 |
| F005 | A final per-day yes/no period counts its Yes records(n: "02", settings: "Reduce, yes/no, 1 time per day", records: "Yes for 2026-11-18 and Yes for 2026-11-18", state: "Failed", progress: "progress 2 of at most 1", __pickleIndex: "80", exampleTags: []) | @F005 @AC-020 @FR-014 @US2-AS10 | passed | 00:00:00.1064422 |
| F002 | Field checks come in a fixed order(n: "04", fields: "the name `A029 04 Cat`, no category, no intent", result: "\"Choose a category.\"", __pickleIndex: "82", exampleTags: []) | @F002 @AC-029 @FR-005 @FR-016 | passed | 00:00:00.0904863 |
| F004 | Anonymous visitors and administrators get the catalog without goal information(n: "03", actingUser: "the anonymous visitor", action: "reads the details of `A4.055 03 Reading` as the an"···, result: "the details have no goal count and no goals", __pickleIndex: "197", exampleTags: []) | @F004 @AC-055 @FR-032 @US6-AS4 | passed | 00:00:00.1777116 |
| F002 | Custom habits never appear in browsing, for any audience(n: "02", actingUser: "the registered user `ac006.other.02@example.com`", __pickleIndex: "15", exampleTags: []) | @F002 @AC-006 @FR-024 @US1-AS6 | passed | 00:00:00.2401143 |
| F009 | A new attempt with a value that goal creation refuses is refused with its message(n: "06", settings: "Reduce, count 1000 `sweets`, fixed days on all sev"···, date: "2026-11-18", message: "\"Enter a whole number from 0 to 999.\"", __pickleIndex: "111", exampleTags: []) | @F009 @AC-053 @FR-012 @US3-AS6 | passed | 00:00:00.1478453 |
| F002 | The category filter counts only Published catalog habits(n: "02", actingUser: "the registered user `ac009.user.02@example.com`", __pickleIndex: "21", exampleTags: []) | @F002 @AC-009 @FR-002 @FR-009 @FR-024 @US1-AS9 | passed | 00:00:00.4336647 |
| F001 | Registration refuses an email that is not valid(email: "\"ana@.\"", whyItIsNotValid: "domain has no non-empty part", __pickleIndex: "10", exampleTags: []) | @F001 @AC-004 @FR-003 @US1-AS5 | passed | 00:00:00.0011871 |
| F008 | An administrator cannot use any use case of this slice(n: "03", action: "pauses the goal from 2026-11-28 until 2026-11-29 w"···, __pickleIndex: "116", exampleTags: []) | @F008 @AC-073 @FR-022 @US5-AS2 | passed | 00:00:00.1877179 |
| F005 | A final per-day yes/no period counts its Yes records(n: "07", settings: "Build, yes/no, 2 times per day", records: "Yes, Yes and Yes for 2026-11-18", state: "Met", progress: "progress 3 of 2 times", __pickleIndex: "85", exampleTags: []) | @F005 @AC-020 @FR-014 @US2-AS10 | passed | 00:00:00.1155423 |
| F002 | A catalog-habit name is taken in every state, ignoring case and spaces(n: "03", state: "Unpublished", action: "creates a catalog habit", __pickleIndex: "66", exampleTags: []) | @F002 @AC-026 @FR-004 @FR-005 @US3-AS9 | passed | 00:00:00.0861875 |
| F004 | A custom habit is looked up only among the acting user's custom habits(n: "02", action: "creates a goal with Build, yes/no, fixed days Mond"···, habit: "`f4.ac033.b.02@example.com`'s custom habit `Cold s"···, __pickleIndex: "142", exampleTags: []) | @F004 @AC-033 @FR-008 @US3-AS5 | passed | 00:00:00.2699135 |
| F009 | Another registered user cannot use any use case of this slice on someone else's goal(n: "03", action: "reads the starting values of a new attempt of the "···, __pickleIndex: "160", exampleTags: []) | @F009 @AC-084 @FR-022 @US5-AS1 | passed | 00:00:00.2339181 |
| F004 | Goal creation gives the first refusal in FR-006 order(n: "04", goal: "on `A4.008 04 Reading` with Build, yes/no with the"···, message: "\"A yes/no goal has no amount or unit.\"", __pickleIndex: "33", exampleTags: []) | @F004 @AC-008 @FR-006 @FR-023 | passed | 00:00:00.1661457 |
| F005 | A value that does not fit the goal's measurement is refused with its message(n: "07", measurement: "duration 20 minutes", value: "1441", message: "\"Enter a whole number of minutes from 0 to 1440.\"···, __pickleIndex: "23", exampleTags: []) | @F005 @AC-007 @FR-005 @US1-AS7 | passed | 00:00:00.1097221 |
| F009 | A start date in the past, on or before the ending date, or more than a year ahead is refused(n: "04", time: "2026-11-18T08:00:00Z", date: "the start date 2027-11-19", message: "\"Choose a start date within a year from today.\"", __pickleIndex: "99", exampleTags: []) | @F009 @AC-051 @FR-012 @US3-AS6 | passed | 00:00:00.1373213 |
| F002 | The role and the identifier are checked before the fields(n: "02", actingUser: "the anonymous visitor", action: "creates a catalog habit with the name `\"   \"`", result: "\"You are not signed in.\"", __pickleIndex: "150", exampleTags: []) | @F002 @AC-039 @FR-016 @US3-AS18 | passed | 00:00:00.1677315 |
| F004 | Starting from a catalog habit without a position gives its marked suggested starting goal(n: "01", suggestions: "1. Build, duration 15 minutes, fixed days Monday t"···, __pickleIndex: "0", exampleTags: []) | @F004 @AC-001 @FR-007 @US1-AS1 | passed | 00:00:00.1950754 |
| F002 | Field checks come in a fixed order(n: "08", fields: "the name `A029 08 List`, the category Body, the in"···, result: "\"Mark one suggested starting goal for the card.\"", __pickleIndex: "86", exampleTags: []) | @F002 @AC-029 @FR-005 @FR-016 | passed | 00:00:00.0809897 |
| F007 | "This week" follows the account's time zone, also for days of an older version(n: "02", read: "2026-11-15T22:00:00Z", missed: "0", entries: "(the goal, 2026-11-13, Pending, grace ends 2026-11"···, __pickleIndex: "123", exampleTags: []) | @F007 @AC-067 @FR-012 @US6-AS4 | passed | 00:00:00.1228248 |
| F004 | A Reduce goal with an amount has 1 time per period(n: "05", settings: "Build, count 20 `pages`, 3 times per day", result: "creating succeeds", __pickleIndex: "64", exampleTags: []) | @F004 @AC-012 @FR-004 @FR-006 | passed | 00:00:00.1779357 |
| F005 | A final per-week Build count period counts only the records that reach the amount(n: "03", records: "19 for 2026-11-16, 19 for 2026-11-17 and 19 for 20"···, state: "Failed", progress: "progress 0 of 3 times", __pickleIndex: "72", exampleTags: []) | @F005 @AC-018 @FR-014 @US2-AS8 | passed | 00:00:00.1145975 |
| F008 | The reason is trimmed, and a reason that is empty after trimming is none(n: "02", given: "\"   \"", stored: "no reason", __pickleIndex: "3", exampleTags: []) | @F008 @AC-003 @FR-001 | passed | 00:00:00.0937704 |
| F004 | Browsing gives a registered user their goal count per habit and the tracked count(n: "03", search: "`A4.052 03 Y`", result: "the result is `A4.052 03 Yoga` only, with the goal"···, __pickleIndex: "190", exampleTags: []) | @F004 @AC-052 @FR-031 @US6-AS1 | passed | 00:00:00.1999394 |
| F009 | A correction is judged by the settings of its date(n: "03", date: "2026-11-13", value: "17", state: "Failed", __pickleIndex: "7", exampleTags: []) | @F009 @AC-005 @FR-005 @FR-025 @US1-AS5 | passed | 00:00:00.1513286 |
| F004 | A goal without a name of its own is named after its habit and target(n: "01", name: "no name", goalName: "\"A4.016 01 Reading, 15 min, 5 days a week\"", own: "not its own", __pickleIndex: "82", exampleTags: []) | @F004 @AC-016 @FR-009 @FR-010 @US1-AS9 | passed | 00:00:00.1929043 |
| F002 | An administrator has no access to custom habits, whatever the fields(n: "03", action: "edits `Secret` by its identifier, with the name `S"···, __pickleIndex: "209", exampleTags: []) | @F002 @AC-054 @FR-016 @FR-025 @US4-AS8 | passed | 00:00:00.1663658 |
| F007 | A demo goal whose catalog habit is not Published is left out | @F007 @AC-055 @FR-032 | passed | 00:00:00.6670495 |
| F005 | A record belongs to the week of its date, not to the week of the instant it is saved(n: "03", time: "`2026-11-23T00:00:00Z`", date: "2026-11-23", state: "Due", firstWeek: "no record", secondWeek: "records (2026-11-23, Yes)", __pickleIndex: "132", exampleTags: []) | @F005 @AC-034 @FR-001 @FR-009 | passed | 00:00:00.0897144 |
| F004 | A custom habit is looked up only among the acting user's custom habits(n: "04", action: "creates a goal with Build, yes/no, fixed days Mond"···, habit: "the identifier of `A4.033 04 Reading`", __pickleIndex: "144", exampleTags: []) | @F004 @AC-033 @FR-008 @US3-AS5 | passed | 00:00:00.2415928 |
| F004 | A habit that is not a Published catalog habit is refused as a catalog habit(n: "08", action: "creates a goal with Build, yes/no, fixed days Mond"···, habit: "an identifier that the test creates and that belon"···, __pickleIndex: "79", exampleTags: []) | @F004 @AC-014 @FR-008 @US1-AS8 | passed | 00:00:00.1850172 |
| F005 | Any begun date of a week names that week's one note(n: "05", action: "saves the note a text of 501 characters for 2026-1"···, result: "the result is \"You cannot record a day that has n"···, __pickleIndex: "156", exampleTags: []) | @F005 @AC-039 @FR-002 @FR-007 @US4-AS5 | passed | 00:00:00.0996118 |
| F007 | A recorded 0 is 0, and a bar without a record has no value, also for Reduce | @F007 @AC-027 @FR-006 @US4-AS6 | passed | 00:00:00.1386120 |
| F008 | A Due entry whose records already exceed a Reduce limit becomes Paused and keeps its records | @F008 @AC-039 @FR-008 @FR-009 | passed | 00:00:00.1153445 |
| F004 | A fixed-days goal starting on an unscheduled day begins at its next scheduled day | @F004 @AC-045 @FR-003 @FR-013 | passed | 00:00:00.1086715 |
| F007 | The percentage is rounded down to a whole number(n: "04", nov1: "12", nov2: "none", nov3: "0", text: "\"0% (0 of 3)\"", percentage: "0", successful: "0", __pickleIndex: "7", exampleTags: []) | @F007 @AC-004 @FR-002 @US1-AS4 | passed | 00:00:00.0990742 |
| F009 | An administrator cannot use any use case of this slice(n: "05", action: "reads the attempts of the goal of `f9.ac085.05.a@e"···, __pickleIndex: "168", exampleTags: []) | @F009 @AC-085 @FR-023 @US5-AS2 | passed | 00:00:00.2299971 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "10", settings: "Build, count 10 `pages`, 1 time per day", targetText: "\"10 pages a day\"", __pickleIndex: "96", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.1004636 |
| F004 | The profile gives "member since" with the month and year of creation in the account's time zone(n: "01", time: "`2026-11-17T10:00:00Z`", browserTimeZone: "the browser time zone `Europe/Kyiv`", memberSince: "\"member since November 2026\"", __pickleIndex: "289", exampleTags: []) | @F004 @AC-089 @FR-030 @US11-AS6 | passed | 00:00:00.0997422 |
| F005 | A final per-day yes/no period counts its Yes records(n: "03", settings: "Reduce, yes/no, 1 time per day", records: "No for 2026-11-18", state: "Met", progress: "progress 0 of at most 1", __pickleIndex: "81", exampleTags: []) | @F005 @AC-020 @FR-014 @US2-AS10 | passed | 00:00:00.1006562 |
| F005 | A partial amount recorded for today is kept and the commitment is Due | @F005 @AC-001 @FR-001 @FR-004 @FR-006 @FR-009 @FR-010 @US1-AS1 | passed | 00:00:00.0986322 |
| F002 | Only the 24 habit icons are accepted(n: "01", icon: "`book-open`", result: "success", __pickleIndex: "164", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0953756 |
| F008 | A pause cannot share a date with another pause of the goal, but may touch it(n: "04", first: "2026-11-23", last: "2026-11-29", result: "\"paused\" with the first day 2026-11-23 and the l"···, __pickleIndex: "46", exampleTags: []) | @F008 @AC-026 @FR-006 @US2-AS4 | passed | 00:00:00.1146550 |
| F008 | An excused commitment stays Excused after its grace period would have ended(n: "01", time: "2026-11-14T00:00:00Z", __pickleIndex: "4", exampleTags: []) | @F008 @AC-004 @FR-003 @FR-017 @US1-AS3 | passed | 00:00:00.1082179 |
| F001 | Demo loading without a demo password creates no account(demoPassword: "absent", __pickleIndex: "84", exampleTags: []) | @F001 @AC-055 @FR-016 @US7-AS3 | passed | 00:00:00.3806366 |
| F005 | A record added to a Missed commitment is a correction that makes it Met | @F005 @AC-024 @FR-006 @US3-AS1 | passed | 00:00:00.1070048 |
| F002 | Demo loading run again leaves the demo accounts and their custom habits unchanged | @F002 @AC-065 @FR-031 @US6-AS6 | passed | 00:00:00.5288901 |
| F002 | Only the 24 habit icons are accepted(n: "23", icon: "`sparkles`", result: "success", __pickleIndex: "186", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0776051 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "19", settings: "Reduce, yes/no, fixed days Saturday and Sunday", targetText: "\"avoided on Sat, Sun\"", __pickleIndex: "105", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.0951758 |
| F005 | A note has at most 500 characters(n: "05", action: "saves the note a padded text of 500 characters for"···, result: "saving the note succeeds and the history from 2026"···, __pickleIndex: "150", exampleTags: []) | @F005 @AC-038 @FR-005 @FR-007 @US4-AS4 | passed | 00:00:00.1040719 |
| F009 | Consistency and streaks run across settings versions | @F009 @AC-004 @FR-006 @US1-AS4 | passed | 00:00:00.1499487 |
| F002 | The bounds of a suggested starting goal's fields are accepted(n: "02", fields: "Build, count 999 `pages`, 20 times per week", storedUnit: "`pages`", __pickleIndex: "139", exampleTags: []) | @F002 @AC-037 @FR-007 @US3-AS16 | passed | 00:00:00.0905037 |
| F005 | An account that already has the demo email gets no demo goals and keeps its password | @F005 @AC-058 @FR-030 @US7-AS3 | passed | 00:00:00.5270953 |
| F004 | Creating a goal with changed values keeps the changed values | @F004 @AC-006 @FR-002 @FR-010 @US1-AS6 | passed | 00:00:00.1954869 |
| F001 | The anonymous visitor cannot change a password, whatever the new password(newPassword: "\"run\"", whyItMatters: "breaks the password rule, which is checked only fo"···, __pickleIndex: "56", exampleTags: []) | @F001 @AC-036 @FR-011 @FR-013 @US6-AS5 | passed | 00:00:00.0035636 |
| F002 | A catalog-habit name is taken in every state, ignoring case and spaces(n: "02", state: "Published", action: "creates a catalog habit", __pickleIndex: "65", exampleTags: []) | @F002 @AC-026 @FR-004 @FR-005 @US3-AS9 | passed | 00:00:00.0964102 |
| F004 | The Home greeting follows the time of day in the account's time zone(n: "06", time: "`2026-11-18T16:00:00Z` (18:00 in Kyiv)", greeting: "\"Good evening, Yuri\"", __pickleIndex: "283", exampleTags: []) | @F004 @AC-086 @FR-029 @US11-AS3 | passed | 00:00:00.0960662 |
| F002 | Field checks refuse a custom habit with the same messages(n: "07", name: "`Menu icon`", description: "none", category: "Body", intent: "Build", icon: "`menu`", result: "\"Choose an icon.\"", __pickleIndex: "225", exampleTags: []) | @F002 @AC-056 @FR-005 @US4-AS10 | passed | 00:00:00.0858313 |
| F005 | A per-week note gives its week's first and last date, and a goal with fewer notes gives only those | @F005 @AC-041 @FR-008 | passed | 00:00:00.1166818 |
| F005 | A final Build duration commitment is Met at or above its target and Failed below it(n: "01", duration: "duration 20 minutes", value: "19", state: "Failed", progress: "progress 19 of 20 minutes", __pickleIndex: "48", exampleTags: []) | @F005 @AC-014 @FR-004 @FR-014 @US2-AS4 | passed | 00:00:00.1079174 |
| F007 | demo5 has one result Missed this week on every weekday(n: "04", run: "2026-11-19T10:00:00Z", date: "2026-11-16", __pickleIndex: "95", exampleTags: []) | @F007 @AC-053 @FR-032 @FR-012 @US8-AS11 | passed | 00:00:00.5860447 |
| F008 | Recent results include Excused and Paused results and count each state | @F008 @AC-055 @FR-015 @US3-AS3 | passed | 00:00:00.1730987 |
| F004 | Anonymous visitors and administrators get the catalog without goal information(n: "06", actingUser: "`f4.ac055.admin.06@example.com`", action: "browses the catalog as `f4.ac055.admin.06@example."···, result: "the result is \"Goals are for registered users.\"", __pickleIndex: "200", exampleTags: []) | @F004 @AC-055 @FR-032 @US6-AS4 | passed | 00:00:00.1905165 |
| F005 | A value that does not belong to the goal's measurement is not stored(n: "03", measurement: "duration 20 minutes", given: "the amount 12 together with No", stored: "(2026-11-18, 12), with neither Yes nor No", __pickleIndex: "32", exampleTags: []) | @F005 @AC-009 @FR-004 | passed | 00:00:00.1121416 |
| F002 | A registered user edits every field of their custom habit | @F002 @AC-049 @FR-004 @FR-020 @US4-AS3 | passed | 00:00:00.1056654 |
| F004 | A habit that is not a Published catalog habit is refused as a catalog habit(n: "03", action: "starts a new goal from", habit: "the identifier of their custom habit `Cold shower`", __pickleIndex: "74", exampleTags: []) | @F004 @AC-014 @FR-008 @US1-AS8 | passed | 00:00:00.1843574 |
| F007 | A per-week or per-day result counts only from the end of its grace period(n: "03", settings: "Build, yes/no, 1 time per week", created: "2026-11-02T08:00:00Z", start: "2026-11-02", records: "`Yes` for 2026-11-02", read: "2026-11-11T00:00:00Z", consistency: "\"100% (1 of 1)\"", current: "\"1 week\"", first: "2026-11-02 – 2026-11-08 Met", __pickleIndex: "114", exampleTags: []) | @F007 @AC-062 @FR-001 @FR-003 @FR-008 | passed | 00:00:00.1004223 |
| F009 | A custom habit used only by an ended goal is still used by goals | @F009 @AC-105 @FR-020 | passed | 00:00:00.1400088 |
| F005 | Another registered user gets "This goal does not exist." from every use case of this slice(n: "09", useCase: "history", goal: "a goal identifier that belongs to no goal", __pickleIndex: "191", exampleTags: []) | @F005 @AC-047 @FR-017 @FR-018 @US6-AS1 | passed | 00:00:00.1783225 |
| F004 | The edges of every target range are accepted(n: "03", settings: "Reduce, count 0 `cups`, 1 time per day", targetText: "\"at most 0 cups a day\"", __pickleIndex: "46", exampleTags: []) | @F004 @AC-009 @FR-002 @FR-006 | passed | 00:00:00.1766952 |
| F005 | An evaluation period takes at most 50 records, but its records can still be changed or deleted(n: "05", action: "deletes the first record of 2026-11-18 and then re"···, result: "deleting and recording both succeed with the state"···, __pickleIndex: "129", exampleTags: []) | @F005 @AC-033 @FR-003 @FR-005 | passed | 00:00:00.2345098 |
| F001 | The anonymous visitor cannot change a password, whatever the new password(newPassword: "\"running42\"", whyItMatters: "meets the password rule", __pickleIndex: "55", exampleTags: []) | @F001 @AC-036 @FR-011 @FR-013 @US6-AS5 | passed | 00:00:00.0016909 |
| F004 | Each field refusal of goal creation, with its message(n: "20", settings: "Build, yes/no, 21 times per week", message: "\"Enter a number of times from 1 to 20.\"", __pickleIndex: "27", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1811248 |
| F005 | A final Build duration commitment is Met at or above its target and Failed below it(n: "04", duration: "duration 20 minutes", value: "45", state: "Met", progress: "progress 45 of 20 minutes", __pickleIndex: "51", exampleTags: []) | @F005 @AC-014 @FR-004 @FR-014 @US2-AS4 | passed | 00:00:00.0913693 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "10", second: "Build, duration 1000 minutes, 1 time per day", result: "\"Enter a whole number from 1 to 999.\"", __pickleIndex: "125", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0914395 |
| F005 | Changing a record checks the record, the value and the note as recording does, and stores only what belongs to the measurement(n: "09", measurement: "count 5 `pages`", before: "5", change: "the record of 2026-11-18 to the amount 7 together "···, result: "changing succeeds with the state Met, a correction"···, __pickleIndex: "233", exampleTags: []) | @F005 @AC-064 @FR-004 @FR-005 @FR-006 @FR-007 | passed | 00:00:00.1219456 |
| F002 | Only the 24 habit icons are accepted(n: "03", icon: "`smartphone`", result: "success", __pickleIndex: "166", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0881377 |
| F005 | Progress is given at any state, as the goal's kind of target counts it(n: "02", settings: "Build, count 20 `pages`, 3 times per week", records: "20 for 2026-11-16, 25 for 2026-11-17 and 12 for 20"···, progress: "progress 2 of 3 times", __pickleIndex: "168", exampleTags: []) | @F005 @AC-044 @FR-014 @US5-AS2 | passed | 00:00:00.1037501 |
| F002 | The text and kind of a suggested starting goal follow fixed rules(n: "12", fields: "Build, duration 20 minutes, 1 time per day", text: "\"20 min a day\"", kind: "\"Duration · flexible\"", __pickleIndex: "39", exampleTags: []) | @F002 @AC-015 @FR-017 @US2-AS3 | passed | 00:00:00.0949340 |
| F009 | Ending without an outcome is refused | @F009 @AC-028 @FR-007 @US2-AS6 | passed | 00:00:00.1011399 |
| F004 | The edges of every target range are accepted(n: "01", settings: "Build, count 1 `pages`, 3 times per week", targetText: "\"1 pages, 3 times a week\"", __pickleIndex: "44", exampleTags: []) | @F004 @AC-009 @FR-002 @FR-006 | passed | 00:00:00.1754257 |
| F002 | Only the 24 habit icons are accepted(n: "28", icon: "`rocket`", result: "\"Choose an icon.\"", __pickleIndex: "191", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0807306 |
| F001 | Administrator creation finds an existing administrator before it checks the password rule | @F001 @AC-047 @FR-014 @US4-AS8 | passed | 00:00:00.0919764 |
| F009 | A new attempt with a value that goal creation refuses is refused with its message(n: "13", settings: "Build, duration 10 minutes, 3 times with no period", date: "2026-11-18", message: "\"Choose per day or per week.\"", __pickleIndex: "118", exampleTags: []) | @F009 @AC-053 @FR-012 @US3-AS6 | passed | 00:00:00.1396656 |
| F005 | An administrator gets "Goals are for registered users." from every use case of this slice(n: "04", useCase: "save note", __pickleIndex: "197", exampleTags: []) | @F005 @AC-049 @FR-018 @US6-AS3 | passed | 00:00:00.1774321 |
| F008 | The trend marks Excused and Paused bars, which have no value | @F008 @AC-056 @FR-016 @US3-AS4 | passed | 00:00:00.1412223 |
| F002 | An administrator has no access to custom habits, whatever the fields(n: "05", action: "creates the custom habit `Admin habit`", __pickleIndex: "211", exampleTags: []) | @F002 @AC-054 @FR-016 @FR-025 @US4-AS8 | passed | 00:00:00.1719763 |
| F004 | A goal without a name of its own is named after its habit and target(n: "03", name: "the name \"  Morning pages  \"", goalName: "\"Morning pages\"", own: "its own", __pickleIndex: "84", exampleTags: []) | @F004 @AC-016 @FR-009 @FR-010 @US1-AS9 | passed | 00:00:00.1873223 |
| F001 | Demo loading run again changes nothing | @F001 @AC-059 @FR-016 @US7-AS2 | passed | 00:00:00.8448159 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "08", settings: "Build, duration 20 minutes, 3 times per week", records: "20 for 2026-11-16, 19 for 2026-11-17 and 20 for 20"···, state: "Failed", progress: "progress 2 of 3 times", __pickleIndex: "244", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1004340 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "22", settings: "Build, duration 20 minutes, 3 times per week", records: "21 for 2026-11-16, 21 for 2026-11-17 and 21 for 20"···, state: "Met", progress: "progress 3 of 3 times", __pickleIndex: "258", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1084615 |
| F002 | Browsing returns only Published habits, with their card content, to every audience(n: "01", actingUser: "the anonymous visitor", __pickleIndex: "0", exampleTags: []) | @F002 @AC-001 @FR-008 @US1-AS1 | passed | 00:00:00.1808036 |
| F007 | Pending and Due results are not counted, also when they reach the target | @F007 @AC-002 @FR-001 @US1-AS2 | passed | 00:00:00.1696647 |
| F002 | Only the 24 habit icons are accepted(n: "14", icon: "`languages`", result: "success", __pickleIndex: "177", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0877862 |
| F005 | A Reduce commitment or period with no record is Missed, and Met only on an explicit No or an amount within the limit(n: "04", settings: "duration 30 minutes, 1 time per day", records: "nothing", state: "Missed, no record", __pickleIndex: "96", exampleTags: []) | @F005 @AC-022 @FR-013 @US2-AS12 | passed | 00:00:00.0970252 |
| F005 | A final Build duration commitment is Met at or above its target and Failed below it(n: "06", duration: "duration 1 in hours", value: "59", state: "Failed", progress: "progress 59 of 60 minutes", __pickleIndex: "53", exampleTags: []) | @F005 @AC-014 @FR-004 @FR-014 @US2-AS4 | passed | 00:00:00.1067024 |
| F001 | Registration refuses an email that already has an account, in any case and with spaces | @F001 @AC-007 @FR-003 @US1-AS2 | passed | 00:00:00.1367940 |
| F009 | A demo goal whose catalog habit is not Published is left out(n: "02", habits: "the catalog habits \"Reading\", \"Meditation\" and"···, goals: "no goal", history: "no entry", __pickleIndex: "193", exampleTags: []) | @F009 @AC-094 @FR-031 | passed | 00:00:00.7972406 |
| F005 | A final yes/no commitment is Met on Yes for Build and on No for Reduce(n: "01", intent: "Build", value: "Yes", state: "Met", __pickleIndex: "62", exampleTags: []) | @F005 @AC-016 @FR-014 @US2-AS6 | passed | 00:00:00.1109009 |
| F005 | A Reduce commitment or period with no record is Missed, and Met only on an explicit No or an amount within the limit(n: "07", settings: "yes/no, 1 time per day", records: "No for 2026-11-18", state: "Met", __pickleIndex: "99", exampleTags: []) | @F005 @AC-022 @FR-013 @US2-AS12 | passed | 00:00:00.1046615 |
| F005 | A change is a correction only from the instant its grace period ends(n: "04", before: "12 for 2026-11-18", time: "`2026-11-20T23:59:59Z`", action: "deletes the record of 2026-11-18", result: "deleting succeeds with the state Pending, not a co"···, __pickleIndex: "113", exampleTags: []) | @F005 @AC-027 @FR-006 | passed | 00:00:00.1135919 |
| F004 | Unpublishing a habit that goals use needs confirmation and gives only the number of goals(n: "01", goals: "`f4.ac057.a.01@example.com` created one goal and `"···, count: "2", text: "\"2 goals use this habit.\"", __pickleIndex: "202", exampleTags: []) | @F004 @AC-057 @FR-033 @US7-AS1 @US7-AS3 @US7-AS5 | passed | 00:00:00.2794768 |
| F002 | Names are ordered ordinally, ignoring case, not by the current culture | @F002 @AC-045 @FR-004 | passed | 00:00:00.0987952 |
| F008 | Excusing a Pending commitment with a reason | @F008 @AC-001 @FR-001 @FR-002 @FR-017 @US1-AS1 | passed | 00:00:00.0989445 |
| F002 | The text and kind of a suggested starting goal follow fixed rules(n: "03", fields: "Reduce, count 1 `sweet`, 1 time per day", text: "\"at most 1 sweet a day\"", kind: "\"Count · flexible\"", __pickleIndex: "30", exampleTags: []) | @F002 @AC-015 @FR-017 @US2-AS3 | passed | 00:00:00.0879079 |
| F005 | The anonymous visitor gets "You are not signed in." from every use case of this slice(n: "01", useCase: "record", __pickleIndex: "201", exampleTags: []) | @F005 @AC-050 @FR-018 @US6-AS4 | passed | 00:00:00.1036911 |
| F004 | A habit that no goal uses is unpublished at once(n: "01", confirmation: "without confirming", __pickleIndex: "206", exampleTags: []) | @F004 @AC-059 @FR-019 @FR-033 @US7-AS4 | passed | 00:00:00.0902701 |
| F009 | Another registered user gets "This goal does not exist." before the ended check of a restart(n: "01", action: "reads the starting values of a new attempt of the "···, __pickleIndex: "205", exampleTags: []) | @F009 @AC-104 @FR-011 @FR-012 @FR-022 | passed | 00:00:00.1819528 |
| F008 | Removing an excusal just before, at and just after the end of the grace period(n: "03", time: "2026-11-14T00:00:01Z", result: "\"This excusal can no longer be removed.\"", state: "Excused", __pickleIndex: "33", exampleTags: []) | @F008 @AC-018 @FR-004 @US1-AS8 | passed | 00:00:00.1015969 |
| F009 | An anonymous visitor cannot use any use case of this slice(n: "01", action: "changes the settings of the goal of `f9.ac086.01.a"···, __pickleIndex: "171", exampleTags: []) | @F009 @AC-086 @FR-023 @US5-AS3 | passed | 00:00:00.1351188 |
| F002 | Only the 24 habit icons are accepted(n: "18", icon: "`cigarette-off`", result: "success", __pickleIndex: "181", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0918596 |
| F002 | Only the 24 habit icons are accepted(n: "16", icon: "`salad`", result: "success", __pickleIndex: "179", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0886197 |
| F004 | The catalog suggestion text of the starting values follows the goal rules | @F004 @AC-019 @FR-007 | passed | 00:00:00.1886210 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "19", second: "Build, duration 15 minutes, fixed days with no day", result: "\"Choose at least one day.\"", __pickleIndex: "134", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0935399 |
| F004 | A value that is not a named time zone is refused and changes nothing(n: "02", value: "`FLE Standard Time`", __pickleIndex: "250", exampleTags: []) | @F004 @AC-074 @FR-024 @FR-026 @US10-AS7 | passed | 00:00:00.1070923 |
| F002 | A custom habit is not a catalog habit for the administrator(n: "01", action: "reads", __pickleIndex: "104", exampleTags: []) | @F002 @AC-033 @FR-013 @FR-024 @US3-AS13 | passed | 00:00:00.1796599 |
| F009 | A demo goal whose catalog habit is not Published is left out(n: "01", habits: "the catalog habit \"Sugar\"", goals: "`Reading, 20 min daily` and `Meditation, 5 min dai"···, history: "`Meditation, 10 min daily`, attempt 1", __pickleIndex: "192", exampleTags: []) | @F009 @AC-094 @FR-031 | passed | 00:00:00.8064762 |
| F002 | The bounds of a suggested starting goal's fields are accepted(n: "10", fields: "Build, duration 1 hours, fixed day Sunday", storedUnit: "hours", __pickleIndex: "147", exampleTags: []) | @F002 @AC-037 @FR-007 @US3-AS16 | passed | 00:00:00.0913660 |
| F005 | A change is a correction only from the instant its grace period ends(n: "05", before: "12 for 2026-11-18", time: "`2026-11-20T23:59:59Z`", action: "changes the record of 2026-11-18 to 20", result: "changing succeeds with the state Pending, not a co"···, __pickleIndex: "114", exampleTags: []) | @F005 @AC-027 @FR-006 | passed | 00:00:00.1041976 |
| F004 | Reading a goal gives the version of its current date and the one later version(n: "05", schedule: "3 times per week", startDate: "2026-11-16", time: "`2026-11-18T12:00:00Z`", versions: "the time zone `Europe/Kyiv` from 2026-11-16 and a "···, __pickleIndex: "247", exampleTags: []) | @F004 @AC-073 @FR-016 @FR-026 @US10-AS6 | passed | 00:00:00.1036407 |
| F009 | A new attempt with a value that goal creation refuses is refused with its message(n: "07", settings: "Build, count 20 with no unit, fixed days on all se"···, date: "2026-11-18", message: "\"Enter a unit, for example pages.\"", __pickleIndex: "112", exampleTags: []) | @F009 @AC-053 @FR-012 @US3-AS6 | passed | 00:00:00.1343701 |
| F008 | A yes/no week's target leaves an Excused commitment out | @F008 @AC-083 @FR-016 | passed | 00:00:00.1119418 |
| F008 | An anonymous visitor cannot use any use case of this slice(n: "02", action: "removes the excusal of 2026-11-11", __pickleIndex: "121", exampleTags: []) | @F008 @AC-074 @FR-022 @US5-AS3 | passed | 00:00:00.1138769 |
| F002 | The administrator edits the description, intent and icon of a catalog habit | @F002 @AC-071 @FR-012 | passed | 00:00:00.1334548 |
| F005 | An ended commitment or period stays Pending during its grace period, even when its records reach the target(n: "04", settings: "duration 20 minutes, fixed days on all seven days", value: "12", time: "`2026-11-20T23:59:59Z`", entry: "Pending, grace ends `2026-11-21T00:00:00Z`, progre"···, __pickleIndex: "89", exampleTags: []) | @F005 @AC-021 @FR-012 @US2-AS11 | passed | 00:00:00.1013955 |
| F009 | The same settings and name give "settings unchanged" | @F009 @AC-013 @FR-003 @US1-AS10 | passed | 00:00:00.1051256 |
| F004 | A second change replaces a version not yet begun, and follows a version already in effect(n: "03", schedule: "1 time per day", startDate: "2026-12-01", from: "2026-12-01", to: "2026-12-01", versions: "the time zone `Asia/Tokyo` from 2026-12-01 and no "···, entries: "2026-12-01 from `2026-11-30T15:00:00Z` to `2026-12"···, __pickleIndex: "270", exampleTags: []) | @F004 @AC-081 @FR-026 @US10-AS10 | passed | 00:00:00.1081692 |
| F004 | Values that do not belong to the chosen measurement or schedule are neither refused nor stored(n: "06", submitted: "Build, count 20 `\"  pages  \"`, 3 times per week", stored: "count 20 `pages`", targetText: "\"20 pages, 3 times a week\"", __pickleIndex: "71", exampleTags: []) | @F004 @AC-013 @FR-002 @FR-006 | passed | 00:00:00.1884261 |
| F009 | A new attempt with a value that goal creation refuses is refused with its message(n: "09", settings: "Build, duration 10 with no time unit, fixed days o"···, date: "2026-11-18", message: "\"Choose minutes or hours.\"", __pickleIndex: "114", exampleTags: []) | @F009 @AC-053 @FR-012 @US3-AS6 | passed | 00:00:00.1364368 |
| F008 | A current or past pause cannot be cancelled(n: "02", last: "2026-11-17", kind: "past", __pickleIndex: "81", exampleTags: []) | @F008 @AC-049 @FR-011 @US2-AS7 | passed | 00:00:00.0945553 |
| F005 | A value that does not fit the goal's measurement is refused with its message(n: "03", measurement: "count 5 `pages`", value: "-1", message: "\"Enter a whole number from 0 to 9999.\"", __pickleIndex: "19", exampleTags: []) | @F005 @AC-007 @FR-005 @US1-AS7 | passed | 00:00:00.1077362 |
| F009 | Only an ended goal can start a new attempt(n: "01", action: "starts a new attempt with Build, duration 10 minut"···, __pickleIndex: "121", exampleTags: []) | @F009 @AC-054 @FR-011 @FR-012 @US3-AS7 | passed | 00:00:00.1055454 |
| F004 | At registration, the name is checked after slice 1's checks | @F004 @AC-094 @FR-028 | passed | 00:00:00.0437935 |
| F002 | A registered user cannot manage the catalog(n: "01", action: "lists the catalog habits as an administrator", __pickleIndex: "88", exampleTags: []) | @F002 @AC-030 @FR-014 @US3-AS11 | passed | 00:00:00.2037142 |
| F005 | A final yes/no commitment is Met on Yes for Build and on No for Reduce(n: "04", intent: "Reduce", value: "Yes", state: "Failed", __pickleIndex: "65", exampleTags: []) | @F005 @AC-016 @FR-014 @US2-AS6 | passed | 00:00:00.1032357 |
| F005 | What can be recorded now is every Due and every Pending commitment or period, newest first(n: "07", schedule: "fixed days Friday", startDate: "2026-11-20", time: "`2026-11-18T10:00:00Z`", entries: "no entry", __pickleIndex: "180", exampleTags: []) | @F005 @AC-045 @FR-011 @US5-AS3 | passed | 00:00:00.1031296 |
| F002 | Unpublishing an Unpublished habit is a success that changes nothing | @F002 @AC-025 @FR-011 @US3-AS8 | passed | 00:00:00.1021476 |
| F002 | Field checks refuse a catalog habit with a message per field(n: "03", name: "a name of 61 characters with the prefix `A027 03`", description: "none", category: "Body", intent: "Build", icon: "`book-open`", result: "\"The name can have at most 60 characters.\"", __pickleIndex: "72", exampleTags: []) | @F002 @AC-027 @FR-003 @FR-005 @US3-AS10 | passed | 00:00:00.0895804 |
| F002 | Browsing with no match gives an empty result | @F002 @AC-007 @FR-008 @FR-009 @US1-AS7 | passed | 00:00:00.0897194 |
| F009 | Ending removes a waiting later version | @F009 @AC-037 @FR-005 @FR-009 @FR-011 | passed | 00:00:00.1324114 |
| F004 | The start date is today or up to 365 days later(n: "05", startDate: "no start date", result: "\"Choose a start date.\"", __pickleIndex: "56", exampleTags: []) | @F004 @AC-010 @FR-006 @FR-012 | passed | 00:00:00.1771632 |
| F004 | The Home date is today in the account's time zone, in English whatever the culture(n: "02", culture: "`uk-UA`", __pickleIndex: "287", exampleTags: []) | @F004 @AC-088 @FR-029 @US11-AS5 | passed | 00:00:00.0850569 |
| F005 | The lowest and highest amounts are accepted and kept(n: "02", measurement: "count 5 `pages`", value: "9999", __pickleIndex: "26", exampleTags: []) | @F005 @AC-008 @FR-004 @FR-005 | passed | 00:00:00.0984733 |
| F002 | Details with a custom habit's identifier give "not in the catalog"(n: "02", actingUser: "the administrator `ac017.admin.02@example.com`", __pickleIndex: "54", exampleTags: []) | @F002 @AC-017 @FR-010 @FR-024 @US2-AS5 | passed | 00:00:00.1707123 |
| F004 | A Reduce goal with an amount has 1 time per period(n: "03", settings: "Reduce, count 2 `cups`, 3 times per day", result: "\"A Reduce goal with an amount has 1 time per peri"···, __pickleIndex: "62", exampleTags: []) | @F004 @AC-012 @FR-004 @FR-006 | passed | 00:00:00.1873859 |
| F001 | A password change with a wrong current password is refused | @F001 @AC-033 @FR-013 @US6-AS2 | passed | 00:00:00.2354087 |
| F001 | Registration keeps the email in its lower-case form | @F001 @AC-006 @FR-003 @FR-006 @FR-012 | passed | 00:00:00.1000302 |
| F005 | Lowering the record of a Met commitment below its target is a correction that makes it Failed(n: "02", action: "records 12 for 2026-11-18", result: "recording", __pickleIndex: "108", exampleTags: []) | @F005 @AC-025 @FR-006 @US3-AS2 | passed | 00:00:00.1031671 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "07", settings: "Build, duration 20 minutes, 1 time per day", records: "20 for 2026-11-18", state: "Met", progress: "progress 1 of 1 times", __pickleIndex: "243", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1092020 |
| F002 | Search matches part of the name, trimmed and ignoring case(n: "06", search: "`\"   \"`", morning: "contains", evening: "contains", __pickleIndex: "13", exampleTags: []) | @F002 @AC-005 @FR-009 @US1-AS5 | passed | 00:00:00.1132767 |
| F002 | Another registered user cannot reach a custom habit(n: "03", action: "deletes", __pickleIndex: "206", exampleTags: []) | @F002 @AC-053 @FR-021 @FR-022 @US4-AS7 | passed | 00:00:00.1858625 |
| F009 | A change gives the first refusal in the order of FR-003(n: "03", settings: "Build, duration 1000 minutes, 5 times per week", name: "\"\"", message: "\"Enter a whole number from 1 to 999.\"", __pickleIndex: "37", exampleTags: []) | @F009 @AC-012 @FR-003 | passed | 00:00:00.1127930 |
| F004 | An anonymous visitor gets no goal use case(n: "04", action: "reads `f4.ac032.user.04@example.com`'s goal", __pickleIndex: "138", exampleTags: []) | @F004 @AC-032 @FR-022 @US3-AS4 | passed | 00:00:00.1856643 |
| F002 | A registered user cannot manage the catalog(n: "05", action: "publishes `A030 05 Draft`", __pickleIndex: "92", exampleTags: []) | @F002 @AC-030 @FR-014 @US3-AS11 | passed | 00:00:00.1724259 |
| F002 | Each of the six categories can be given to a catalog habit(n: "01", category: "Body", __pickleIndex: "158", exampleTags: []) | @F002 @AC-043 @FR-002 | passed | 00:00:00.0901144 |
| F007 | Every streak carries the unit of its goal, singular for 1(n: "02", settings: "Build, yes/no, 1 time per day", created: "2026-11-01T08:00:00Z", start: "2026-11-01", yes: "2026-11-02 and 2026-11-03", read: "2026-11-06T10:00:00Z", streak: "\"2 days\"", number: "2", unit: "\"days\"", __pickleIndex: "24", exampleTags: []) | @F007 @AC-014 @FR-004 @US2-AS6 | passed | 00:00:00.1063643 |
| F004 | Listing gives every goal with its summary, in name order | @F004 @AC-021 @FR-014 @FR-015 @US2-AS1 | passed | 00:00:00.1888992 |
| F005 | An administrator gets "Goals are for registered users." from every use case of this slice(n: "02", useCase: "change, with the owner's record identifier", __pickleIndex: "195", exampleTags: []) | @F005 @AC-049 @FR-018 @US6-AS3 | passed | 00:00:00.1865533 |
| F009 | A per-week goal ended on a Sunday or a Monday(n: "01", time: "2026-11-22T10:00:00Z", ending: "2026-11-22", last: "2026-11-15", consistency: "\"100% (2 of 2)\"", __pickleIndex: "198", exampleTags: []) | @F009 @AC-099 @FR-008 | passed | 00:00:00.1252053 |
| F009 | The name is trimmed, an empty name is none, and a name changes at once with the settings(n: "02", settings: "Build, duration 15 minutes, fixed days on all seve"···, given: "\"   \"", result: "\"settings unchanged\"", name: "`Reading, 15 min daily`", __pickleIndex: "44", exampleTags: []) | @F009 @AC-016 @FR-003 @FR-004 | passed | 00:00:00.0920174 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "30", settings: "Reduce, duration 60 minutes, 1 time per week", records: "30 for 2026-11-16 and 31 for 2026-11-18", state: "Failed", progress: "progress total 61 of at most 60", __pickleIndex: "266", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1068261 |
| F002 | Only the 24 habit icons are accepted(n: "21", icon: "`receipt`", result: "success", __pickleIndex: "184", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0768459 |
| F009 | Another registered user cannot use any use case of this slice on someone else's goal(n: "04", action: "starts a new attempt of the goal of `f9.ac084.04.a"···, __pickleIndex: "161", exampleTags: []) | @F009 @AC-084 @FR-022 @US5-AS1 | passed | 00:00:00.2211101 |
| F002 | Only the 24 habit icons are accepted(n: "19", icon: "`wine-off`", result: "success", __pickleIndex: "182", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0876363 |
| F008 | A date in a pause cannot be recorded | @F008 @AC-040 @FR-009 @US2-AS9 | passed | 00:00:00.1112933 |
| F005 | A change is a correction only from the instant its grace period ends(n: "06", before: "12 for 2026-11-18", time: "`2026-11-21T00:00:00Z`", action: "changes the record of 2026-11-18 to 20", result: "changing succeeds with the state Met, a correction", __pickleIndex: "115", exampleTags: []) | @F005 @AC-027 @FR-006 | passed | 00:00:00.1071739 |
| F004 | A per-day goal has one evaluation period per day | @F004 @AC-037 @FR-003 @FR-013 @US4-AS2 | passed | 00:00:00.1009461 |
| F004 | After a large move east, a version already begun is in effect, and a second change follows it | @F004 @AC-082 @FR-026 @FR-027 | passed | 00:00:00.1143240 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "06", second: "Build, count 0 `pages`, 1 time per day", result: "\"Enter a whole number from 1 to 999.\"", __pickleIndex: "121", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0956383 |
| F001 | A signed-in user changes their password | @F001 @AC-031 @FR-013 @US6-AS1 | passed | 00:00:00.2983312 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "17", settings: "Reduce, duration 1 hours, 1 time per day", targetText: "\"at most 1 h a day\"", __pickleIndex: "103", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.0917372 |
| F005 | A final Reduce count commitment is Met at or below its limit and Failed above it(n: "01", count: "count 2 `cups`", value: "0", state: "Met", __pickleIndex: "56", exampleTags: []) | @F005 @AC-015 @FR-014 @US2-AS5 | passed | 00:00:00.1113109 |
| F004 | A day or week with a clock change keeps local midnights and lasts 23 or 25 hours(n: "02", schedule: "fixed days Sunday", date: "2027-10-31", entry: "2027-10-31 from `2027-10-30T21:00:00Z` to `2027-10"···, __pickleIndex: "165", exampleTags: []) | @F004 @AC-040 @FR-012 @FR-013 @US4-AS5 | passed | 00:00:00.1089223 |
| F002 | The Home preview has fewer than four habits when fewer are Published | @F002 @AC-072 @FR-008 @US5-AS2 | passed | 00:00:00.3386237 |
| F007 | Every streak carries the unit of its goal, singular for 1(n: "07", settings: "Build, yes/no, fixed days on all seven days", created: "2026-11-01T08:00:00Z", start: "2026-11-01", yes: "2026-11-03", read: "2026-11-06T10:00:00Z", streak: "\"1 commitment\"", number: "1", unit: "\"commitment\"", __pickleIndex: "29", exampleTags: []) | @F007 @AC-014 @FR-004 @US2-AS6 | passed | 00:00:00.0962834 |
| F007 | A Reduce yes/no week counts its "Yes" records against 0, a Build duration week counts records that reach the amount | @F007 @AC-028 @FR-006 @US4-AS7 | passed | 00:00:00.1567199 |
| F009 | An administrator cannot use any use case of this slice(n: "03", action: "reads the starting values of a new attempt of the "···, __pickleIndex: "166", exampleTags: []) | @F009 @AC-085 @FR-023 @US5-AS2 | passed | 00:00:00.2111459 |
| F004 | Registration keeps a named browser time zone, and otherwise gives the default(n: "16", browserTimeZone: "the browser time zone `UTC`", timeZone: "`UTC`", __pickleIndex: "237", exampleTags: []) | @F004 @AC-070 @FR-019 @FR-024 @FR-025 @US10-AS1 @US10-AS2 | passed | 00:00:00.1000559 |
| F005 | Changing a record checks the record, the value and the note as recording does, and stores only what belongs to the measurement(n: "04", measurement: "duration 20 minutes", before: "20", change: "the record of 2026-11-18 to 1441", result: "the result is \"Enter a whole number of minutes fr"···, __pickleIndex: "228", exampleTags: []) | @F005 @AC-064 @FR-004 @FR-005 @FR-006 @FR-007 | passed | 00:00:00.1010540 |
| F008 | The dashboard expects nothing of a paused goal and does not count it | @F008 @AC-067 @FR-019 @US4-AS2 | passed | 00:00:00.1714465 |
| F009 | A new attempt can change the schedule kind | @F009 @AC-050 @FR-012 @US3-AS5 | passed | 00:00:00.1364779 |
| F004 | An administrator gets no goal use case(n: "03", action: "lists their goals", __pickleIndex: "131", exampleTags: []) | @F004 @AC-031 @FR-021 @US3-AS3 | passed | 00:00:00.1686514 |
| F002 | The text and kind of a suggested starting goal follow fixed rules(n: "07", fields: "Reduce, yes/no, 1 time per day", text: "\"at most once a day\"", kind: "\"Yes/no · flexible\"", __pickleIndex: "34", exampleTags: []) | @F002 @AC-015 @FR-017 @US2-AS3 | passed | 00:00:00.0883789 |
| F009 | An ended goal's evaluation calendar stops at the last date | @F009 @AC-096 @FR-016 | passed | 00:00:00.1407162 |
| F005 | The anonymous visitor gets "You are not signed in." from every use case of this slice(n: "03", useCase: "delete, with the owner's record identifier", __pickleIndex: "203", exampleTags: []) | @F005 @AC-050 @FR-018 @US6-AS4 | passed | 00:00:00.0986564 |
| F007 | Upcoming entries end the Today list for goals with no Due result, up to 6 days ahead | @F007 @AC-038 @FR-012 @US6-AS8 | passed | 00:00:00.1406030 |
| F004 | A habit published again is in the catalog again for goals | @F004 @AC-061 @FR-034 | passed | 00:00:00.2768866 |
| F001 | A registered user gets only their own account details | @F001 @AC-029 @FR-010 @FR-012 @US3-AS4 | passed | 00:00:00.1326939 |
| F008 | A record kept on a Paused date can be changed or deleted, and the date stays Paused(n: "02", action: "deletes the record of 2026-11-16", records: "no record", __pickleIndex: "71", exampleTags: []) | @F008 @AC-041 @FR-009 @FR-017 @US2-AS10 | passed | 00:00:00.1401926 |
| F009 | Reading an attempt that ended before it began gives an empty History | @F009 @AC-102 @FR-014 | passed | 00:00:00.1383884 |
| F005 | A note has at most 500 characters(n: "04", action: "records 20 for 2026-11-18 with the note a text of "···, result: "recording succeeds with the state Due, not a corre"···, __pickleIndex: "149", exampleTags: []) | @F005 @AC-038 @FR-005 @FR-007 @US4-AS4 | passed | 00:00:00.1073410 |
| F004 | "Only habits I track" returns the Published habits with the user's goals, with the other filters(n: "02", filter: "the category Health", result: "`A4.053 02 Sugar` only", __pickleIndex: "192", exampleTags: []) | @F004 @AC-053 @FR-031 @US6-AS2 | passed | 00:00:00.1808879 |
| F009 | A change gives the first refusal in the order of FR-003(n: "02", settings: "Build, yes/no with the amount 5, 21 times per day", name: "\"\"", message: "\"A yes/no goal has no amount or unit.\"", __pickleIndex: "36", exampleTags: []) | @F009 @AC-012 @FR-003 | passed | 00:00:00.0940064 |
| F004 | Another user's goal does not exist for them(n: "03", action: "reads the goal", goal: "an identifier that the test creates and that belon"···, __pickleIndex: "126", exampleTags: []) | @F004 @AC-029 @FR-020 @US3-AS1 | passed | 00:00:00.2725499 |
| F002 | An Unpublished habit can be published again | @F002 @AC-022 @FR-011 @US3-AS5 | passed | 00:00:00.0970392 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "03", settings: "Build, count 5 `pages`, fixed days on all seven da"···, records: "6 for 2026-11-18", state: "Met", progress: "progress 6 of 5", __pickleIndex: "239", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1083507 |
| F002 | The role and the identifier are checked before the fields(n: "01", actingUser: "the registered user `ac039.user.01@example.com`", action: "creates a catalog habit with the name `\"   \"`", result: "\"Only administrators can manage the catalog.\"", __pickleIndex: "149", exampleTags: []) | @F002 @AC-039 @FR-016 @US3-AS18 | passed | 00:00:00.1698684 |
| F004 | A named time zone is kept as given, and the same time zone changes nothing(n: "03", value: "`UTC`", later: "a later version `UTC` from 2026-11-19", __pickleIndex: "259", exampleTags: []) | @F004 @AC-075 @FR-024 @FR-026 | passed | 00:00:00.1147165 |
| F001 | Registration creates a registered user | @F001 @AC-001 @FR-001 @FR-004 @FR-009 @US1-AS1 | passed | 00:00:00.0900869 |
| F002 | An edit of a Published habit is public on the next read | @F002 @AC-020 @FR-012 @US3-AS3 | passed | 00:00:00.1034305 |
| F007 | A Pending result neither extends nor resets the streak until it is Met(n: "01", nov6: "20", read: "2026-11-08T23:59:59Z", current: "\"2 commitments\"", longest: "\"2 commitments\"", last: "2026-11-06 Pending", __pickleIndex: "19", exampleTags: []) | @F007 @AC-012 @FR-003 @US2-AS4 | passed | 00:00:00.1139127 |
| F004 | An anonymous visitor gets no goal use case(n: "03", action: "lists their goals", __pickleIndex: "137", exampleTags: []) | @F004 @AC-032 @FR-022 @US3-AS4 | passed | 00:00:00.1888066 |
| F004 | Registration keeps a named browser time zone, and otherwise gives the default(n: "17", browserTimeZone: "the browser time zone `America/New_York`", timeZone: "`America/New_York`", __pickleIndex: "238", exampleTags: []) | @F004 @AC-070 @FR-019 @FR-024 @FR-025 @US10-AS1 @US10-AS2 | passed | 00:00:00.1204143 |
| F005 | An unrecorded commitment is Pending for 48 hours after its end and then Missed by itself(n: "03", time: "`2026-11-21T00:00:00Z`", entry: "Missed, no grace end, correction", __pickleIndex: "46", exampleTags: []) | @F005 @AC-013 @FR-010 @FR-016 @US2-AS2 @US2-AS3 | passed | 00:00:00.1066423 |
| F001 | Registration accepts a password at the lower bound of the password rule(email: "\"digits.pw@example.com\"", password: "\"12345678\"", whyItMeetsTheRule: "8 characters, all digits", __pickleIndex: "6", exampleTags: []) | @F001 @AC-003 @FR-001 @FR-002 | passed | 00:00:00.0868931 |
| F009 | An earlier attempt is named by its habit's current name | @F009 @AC-103 @FR-004 @FR-015 | passed | 00:00:00.1538807 |
| F005 | A change is a correction only from the instant its grace period ends(n: "02", before: "nothing", time: "`2026-11-21T00:00:00Z`", action: "records 20 for 2026-11-18", result: "recording succeeds with the state Met, a correctio"···, __pickleIndex: "111", exampleTags: []) | @F005 @AC-027 @FR-006 | passed | 00:00:00.1065487 |
| F008 | The demo excusals, pauses, states and notes of `demo6@example.com` | @F008 @AC-078 @FR-031 @US6-AS2 | passed | 00:00:00.6729396 |
| F007 | The slice 4 goal list is unchanged, and the overview carries its entries | @F007 @AC-063 @FR-016 @FR-011 @US5-AS4 | passed | 00:00:00.1259029 |
| F009 | The next boundary just before and just after midnight and a week's end(n: "05", goal: "`Sugar, at most 1 sweet a day`", time: "2026-11-11T10:00:00Z", settings: "Reduce, count 2 `sweet`, 1 time per day", from: "2026-11-12", __pickleIndex: "15", exampleTags: []) | @F009 @AC-009 @FR-002 | passed | 00:00:00.1008293 |
| F009 | Dates between two attempts belong to none(n: "02", date: "2026-11-20", __pickleIndex: "125", exampleTags: []) | @F009 @AC-055 @FR-010 @FR-011 @FR-013 @US3-AS8 | passed | 00:00:00.1296740 |
| F008 | For a goal that has not started, a pause is current or past by the account's today(n: "02", time: "2026-11-19T10:00:00Z", kind: "past", __pickleIndex: "146", exampleTags: []) | @F008 @AC-086 @FR-012 | passed | 00:00:00.0997116 |
| F009 | The goals overview says which goal is ended, with its outcome and its latest attempt's figures | @F009 @AC-071 @FR-018 @US4-AS1 | passed | 00:00:00.2126893 |
| F009 | A change with a value that goal creation refuses is refused with its message(n: "09", settings: "Build, duration 15 with no time unit, fixed days o"···, message: "\"Choose minutes or hours.\"", __pickleIndex: "29", exampleTags: []) | @F009 @AC-011 @FR-003 @US1-AS9 | passed | 00:00:00.1117680 |
| F001 | An attempt during the block does not extend it | @F001 @AC-017 @FR-008 @US2-AS6 | passed | 00:00:00.3112610 |
| F002 | A registered user creates a custom habit | @F002 @AC-047 @FR-001 @FR-020 @US4-AS1 | passed | 00:00:00.1005661 |
| F008 | The goals overview says which goal is paused and until when | @F008 @AC-066 @FR-018 @US4-AS1 | passed | 00:00:00.1829285 |
| F001 | Four failed sign-ins in a row do not block | @F001 @AC-020 @FR-008 | passed | 00:00:00.2680852 |
| F001 | Registration refuses an email that is not valid(email: "\"ana@example..com\"", whyItIsNotValid: "empty domain part between two non-empty ones", __pickleIndex: "13", exampleTags: []) | @F001 @AC-004 @FR-003 @US1-AS5 | passed | 00:00:00.0012431 |
| F002 | The bounds of a suggested starting goal's fields are accepted(n: "09", fields: "Build, count 5 with the unit `\"  \"` followed by "···, storedUnit: "that unit of 20 characters, without the spaces", __pickleIndex: "146", exampleTags: []) | @F002 @AC-037 @FR-007 @US3-AS16 | passed | 00:00:00.0922914 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "26", settings: "Reduce, yes/no, 2 times per week", records: "Yes for 2026-11-16 and No for 2026-11-18", state: "Met", progress: "progress 1 of at most 2", __pickleIndex: "262", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1192170 |
| F008 | A pause is found only through its own goal(n: "01", actor: "f8.ac051.01.a@example.com", pause: "2026-11-23 – 2026-11-27", __pickleIndex: "84", exampleTags: []) | @F008 @AC-051 @FR-011 @FR-021 @US5-AS4 | passed | 00:00:00.1826024 |
| F008 | Resuming in the middle of a week leaves that week Paused, while the goal is not paused | @F008 @AC-045 @FR-007 @FR-010 @FR-018 | passed | 00:00:00.1239414 |
| F007 | Each commitment, day or week counts once, however many records it has(n: "03", settings: "Build, yes/no, 2 times per day", created: "2026-11-01T08:00:00Z", start: "2026-11-01", records: "`Yes` twice for 2026-11-01, `Yes` once for 2026-11"···, read: "2026-11-06T10:00:00Z", text: "\"66% (2 of 3)\"", __pickleIndex: "13", exampleTags: []) | @F007 @AC-007 @FR-001 @US1-AS6 | passed | 00:00:00.1380116 |
| F008 | An anonymous visitor cannot use any use case of this slice(n: "05", action: "cancels the pause 2026-11-23 – 2026-11-27", __pickleIndex: "124", exampleTags: []) | @F008 @AC-074 @FR-022 @US5-AS3 | passed | 00:00:00.1244335 |
| F004 | Creating a goal with the starting values unchanged | @F004 @AC-005 @FR-001 @FR-002 @FR-005 @FR-015 @US1-AS5 | passed | 00:00:00.1937999 |
| F008 | The demo figures of `demo6@example.com` hold on every weekday(n: "05", time: "2026-11-20T10:00:00Z", last: "2026-11-25", __pickleIndex: "132", exampleTags: []) | @F008 @AC-077 @FR-031 @US6-AS2 | passed | 00:00:00.6944754 |
| F004 | Unpublishing with confirmation unpublishes a habit that goals use | @F004 @AC-058 @FR-033 @US7-AS2 | passed | 00:00:00.2875656 |
| F008 | A yes/no week whose only record is on a Paused commitment has no value | @F008 @AC-063 @FR-016 | passed | 00:00:00.1048449 |
| F004 | A goal name has at most 60 characters after trimming(n: "01", name: "a text of 60 characters", result: "creating succeeds, and reading the goal gives that"···, __pickleIndex: "57", exampleTags: []) | @F004 @AC-011 @FR-006 @FR-009 | passed | 00:00:00.1649508 |
| F005 | Any begun date of a week names that week's one note(n: "01", action: "saves the note \"Week note.\" for 2026-11-18", result: "saving the note succeeds and the history from 2026"···, __pickleIndex: "152", exampleTags: []) | @F005 @AC-039 @FR-002 @FR-007 @US4-AS5 | passed | 00:00:00.1259398 |
| F004 | A confirmed unpublish acts even when goals were added after the count was given | @F004 @AC-093 @FR-033 | passed | 00:00:00.2900808 |
| F001 | A password change to a password that breaks the password rule is refused(email: "\"weak.new@example.com\"", newPassword: "\"runningfar\"", whyItBreaksTheRule: "10 characters, no digit", __pickleIndex: "52", exampleTags: []) | @F001 @AC-034 @FR-002 @FR-013 @US6-AS3 | passed | 00:00:00.1830795 |
| F007 | Another user's goal does not exist for the goal report(n: "01", goal: "the goal of `f7.ac039.owner.01@example.com`", __pickleIndex: "62", exampleTags: []) | @F007 @AC-039 @FR-014 @FR-007 @US7-AS1 | passed | 00:00:00.2031517 |
| F002 | Search matches part of the name, trimmed and ignoring case(n: "04", search: "`\"a005 04 e\"`", morning: "does not contain", evening: "contains", __pickleIndex: "11", exampleTags: []) | @F002 @AC-005 @FR-009 @US1-AS5 | passed | 00:00:00.0903587 |
| F005 | The history's range has 1 to 366 days and is checked after the goal(n: "05", actor: "`f5.ac043.other.<n>@example.com`", first: "2026-11-16", last: "2027-11-17", result: "the result is \"This goal does not exist.\"", __pickleIndex: "165", exampleTags: []) | @F005 @AC-043 @FR-009 @FR-018 @US5-AS4 | passed | 00:00:00.1931687 |
| F002 | Only the 24 habit icons are accepted(n: "17", icon: "`utensils`", result: "success", __pickleIndex: "180", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0824425 |
| F005 | A Reduce commitment or period with no record is Missed, and Met only on an explicit No or an amount within the limit(n: "08", settings: "count 1 `sweet`, 1 time per day", records: "0 for 2026-11-18", state: "Met", __pickleIndex: "100", exampleTags: []) | @F005 @AC-022 @FR-013 @US2-AS12 | passed | 00:00:00.0980588 |
| F008 | A goal without a current pause cannot be resumed(n: "02", first: "2026-11-16", last: "2026-11-16", time: "2026-11-17T10:00:00Z", kind: "past", __pickleIndex: "75", exampleTags: []) | @F008 @AC-044 @FR-010 | passed | 00:00:00.1072517 |
| F007 | demo5's reports on a Wednesday run(n: "02", goal: "\"Strength training, 2 times a week\"", consistency: "\"81% (9 of 11)\"", current: "\"3 weeks\"", longest: "\"4 weeks\"", bars: "12", __pickleIndex: "83", exampleTags: []) | @F007 @AC-048 @FR-032 @US8-AS8 | passed | 00:00:00.6042008 |
| F002 | A catalog-habit name is taken in every state, ignoring case and spaces(n: "01", state: "Draft", action: "creates a catalog habit", __pickleIndex: "64", exampleTags: []) | @F002 @AC-026 @FR-004 @FR-005 @US3-AS9 | passed | 00:00:00.0844837 |
| F001 | Registration checks the password rule before whether the email is taken | @F001 @AC-008 @FR-003 @US1-AS6 | passed | 00:00:00.0415540 |
| F002 | The text and kind of a suggested starting goal follow fixed rules(n: "05", fields: "Build, duration 1 hours, fixed days Monday, Wednes"···, text: "\"1 h, 3 days a week\"", kind: "\"Duration · fixed days Mon, Wed, Fri\"", __pickleIndex: "32", exampleTags: []) | @F002 @AC-015 @FR-017 @US2-AS3 | passed | 00:00:00.0958302 |
| F008 | A pause cannot share a date with another pause of the goal, but may touch it(n: "03", first: "2026-11-17", last: "2026-11-18", result: "\"This goal already has a pause on these dates.\"", __pickleIndex: "45", exampleTags: []) | @F008 @AC-026 @FR-006 @US2-AS4 | passed | 00:00:00.1875855 |
| F002 | Only the 24 habit icons are accepted(n: "07", icon: "`coffee`", result: "success", __pickleIndex: "170", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0957798 |
| F002 | An administrator has no access to custom habits, whatever the fields(n: "01", action: "lists custom habits", __pickleIndex: "207", exampleTags: []) | @F002 @AC-054 @FR-016 @FR-025 @US4-AS8 | passed | 00:00:00.1718183 |
| F004 | A user's list never contains another user's goals | @F004 @AC-030 @FR-020 @US3-AS2 | passed | 00:00:00.2780551 |
| F001 | Registration checks the email before the password rule | @F001 @AC-009 @FR-003 | passed | 00:00:00.0024416 |
| F005 | A record belongs to the week of its date, not to the week of the instant it is saved(n: "02", time: "`2026-11-23T00:00:00Z`", date: "2026-11-22", state: "Pending", firstWeek: "records (2026-11-22, Yes)", secondWeek: "no record", __pickleIndex: "131", exampleTags: []) | @F005 @AC-034 @FR-001 @FR-009 | passed | 00:00:00.1023648 |
| F007 | Changing a Met record to an amount below the target makes it Failed | @F007 @AC-017 @FR-008 @US3-AS2 | passed | 00:00:00.1257310 |
| F002 | Details give every suggested starting goal in order, with its text and kind | @F002 @AC-013 @FR-001 @FR-010 @FR-017 @US2-AS1 | passed | 00:00:00.1075298 |
| F002 | Each of the six categories can be given to a catalog habit(n: "06", category: "Other", __pickleIndex: "163", exampleTags: []) | @F002 @AC-043 @FR-002 | passed | 00:00:00.0925762 |
| F004 | Browsing gives a registered user their goal count per habit and the tracked count(n: "01", search: "`A4.052 01`", result: "`A4.052 01 Reading` has the goal count 2, `A4.052 "···, __pickleIndex: "188", exampleTags: []) | @F004 @AC-052 @FR-031 @US6-AS1 | passed | 00:00:00.1856867 |
| F002 | A custom habit with a name of 60 characters and a description of 500 characters is accepted | @F002 @AC-059 @FR-005 | passed | 00:00:00.0927742 |
| F001 | Registration refuses an email that is not valid(email: "\"ana@.example\"", whyItIsNotValid: "domain has one non-empty part, after an empty one", __pickleIndex: "11", exampleTags: []) | @F001 @AC-004 @FR-003 @US1-AS5 | passed | 00:00:00.0013300 |
| F005 | A value that does not fit the goal's measurement is refused with its message(n: "05", measurement: "duration 20 minutes", value: "no value", message: "\"Enter a whole number of minutes from 0 to 1440.\"···, __pickleIndex: "21", exampleTags: []) | @F005 @AC-007 @FR-005 @US1-AS7 | passed | 00:00:00.0891129 |
| F005 | Another account's record identifier does not exist on one's own goal(n: "01", action: "changes the record to 12", __pickleIndex: "192", exampleTags: []) | @F005 @AC-048 @FR-017 @US6-AS2 | passed | 00:00:00.2111863 |
| F005 | A goal whose catalog habit is Unpublished is still recorded and given its states | @F005 @AC-065 @FR-001 @FR-010 | passed | 00:00:00.2072861 |
| F009 | The demo figures of `demo7@example.com` hold on every weekday(n: "05", time: "2026-11-20T10:00:00Z", __pickleIndex: "185", exampleTags: []) | @F009 @AC-090 @FR-031 @US6-AS2 | passed | 00:00:00.7632790 |
| F007 | demo4's dashboard has Pending and Due results, no Missed one, and its notes | @F007 @AC-045 @FR-030 @FR-012 @US8-AS4 | passed | 00:00:00.6010573 |
| F008 | An Excused Due commitment is not counted or listed as Due | @F008 @AC-085 @FR-019 | passed | 00:00:00.1005316 |
| F009 | Excusals and records of an ended attempt's dates keep working(n: "01", action: "excuses 2026-11-15 without a reason", date: "2026-11-15", entry: "Excused", __pickleIndex: "81", exampleTags: []) | @F009 @AC-040 @FR-010 | passed | 00:00:00.1399287 |
| F008 | Pausing a goal from today | @F008 @AC-023 @FR-006 @FR-007 @FR-018 @US2-AS1 | passed | 00:00:00.1112801 |
| F009 | A settings change and a time zone change merge into the one later version(n: "01", first: "changed the account's time zone to `Europe/Kyiv`", second: "changes the amount to 20 minutes", __pickleIndex: "49", exampleTags: []) | @F009 @AC-018 @FR-002 @US1-AS13 | passed | 00:00:00.1203158 |
| F008 | After its record is deleted, a commitment can be excused | @F008 @AC-015 @FR-002 @US1-AS10 | passed | 00:00:00.1126390 |
| F002 | A Draft and an Unpublished habit can be edited and keep their state | @F002 @AC-069 @FR-012 | passed | 00:00:00.1157645 |
| F008 | Cancelling just before and on a pause's first day(n: "02", time: "2026-11-17T00:00:00Z", result: "\"Only a pause that has not begun can be cancelled"···, __pickleIndex: "83", exampleTags: []) | @F008 @AC-050 @FR-011 | passed | 00:00:00.0977887 |
| F008 | For a goal that has not started, "today" is the account's today(n: "02", first: "2026-11-15", result: "\"A pause cannot start before today.\"", __pickleIndex: "57", exampleTags: []) | @F008 @AC-029 @FR-006 | passed | 00:00:00.0979215 |
| F005 | Results corrected after the grace period equal the same records entered on time | @F005 @AC-029 @FR-006 @FR-015 @US3-AS5 | passed | 00:00:00.1400736 |
| F008 | A demo goal whose catalog habit is not Published is left out(n: "01", habits: "the catalog habit \"Drinking water\"", goals: "`Meditation, 10 min daily`", __pickleIndex: "139", exampleTags: []) | @F008 @AC-081 @FR-031 | passed | 00:00:00.7497080 |
| F002 | Details of a habit that is not Published give the same refusal to every audience(n: "08", actingUser: "the administrator `ac016.admin.08@example.com`", habit: "`A016 08 Old habit`", __pickleIndex: "51", exampleTags: []) | @F002 @AC-016 @FR-010 @US2-AS4 | passed | 00:00:00.1832041 |
| F002 | For custom habits the acting user and ownership come first, the name check last(n: "05", actingUser: "the registered user `ac057.a.05@example.com`", action: "edits `Secret` to the name `TAKEN` and the icon `m"···, result: "\"Choose an icon.\"", __pickleIndex: "230", exampleTags: []) | @F002 @AC-057 @FR-005 @FR-016 @US4-AS11 | passed | 00:00:00.1693301 |
| F002 | The bounds of a suggested starting goal's fields are accepted(n: "05", fields: "Build, duration 1 minutes, 1 time per week", storedUnit: "minutes", __pickleIndex: "142", exampleTags: []) | @F002 @AC-037 @FR-007 @US3-AS16 | passed | 00:00:00.0966661 |
| F007 | A per-week goal's Pending week is in the Today list | @F007 @AC-060 @FR-012 @FR-032 @US6-AS3 | passed | 00:00:00.5842581 |
| F004 | A renamed catalog habit renames the goals based on it | @F004 @AC-062 @FR-010 @FR-016 @US7-AS7 | passed | 00:00:00.1921025 |
| F002 | A name of 60 characters and a description of 500 characters are accepted | @F002 @AC-028 @FR-005 @US3-AS10 | passed | 00:00:00.0928070 |
| F004 | "Today" is the date in the user's own time zone(n: "04", timeZone: "`America/New_York`", time: "`2026-11-17T05:00:00Z`", startDate: "2026-11-17", result: "\"The start date cannot be in the past.\"", __pickleIndex: "179", exampleTags: []) | @F004 @AC-044 @FR-006 @FR-007 @FR-012 @US4-AS8 | passed | 00:00:00.1005616 |
| F009 | An ended goal has no commitment on or after its ending date(n: "02", time: "2026-11-18T12:00:00Z", date: "2026-11-17", __pickleIndex: "61", exampleTags: []) | @F009 @AC-027 @FR-010 @US2-AS5 | passed | 00:00:00.1328406 |
| F005 | A Reduce commitment or period with no record is Missed, and Met only on an explicit No or an amount within the limit(n: "09", settings: "count 0 `sweets`, fixed days on all seven days", records: "0 for 2026-11-18", state: "Met", __pickleIndex: "101", exampleTags: []) | @F005 @AC-022 @FR-013 @US2-AS12 | passed | 00:00:00.0917395 |
| F005 | A note given with a record is the note; no note leaves it unchanged(n: "06", action: "changes the record of 2026-11-16 to No with the no"···, note: "the note \"Better today.\"", __pickleIndex: "143", exampleTags: []) | @F005 @AC-037 @FR-007 @US4-AS3 | passed | 00:00:00.1120969 |
| F009 | A user's goal history contains only their own attempts | @F009 @AC-087 @FR-015 @FR-022 @US5-AS4 | passed | 00:00:00.2335995 |
| F004 | A custom habit that no goal uses is deleted | @F004 @AC-049 @FR-019 @FR-035 @US5-AS4 | passed | 00:00:00.1029553 |
| F001 | Administrator creation keeps the email in its trimmed, lower-case form | @F001 @AC-062 @FR-003 @FR-012 @FR-014 | passed | 00:00:00.1081130 |
| F007 | demo5's Strength training and Screen time goals on other weekdays(n: "01", run: "2026-11-16T10:00:00Z", strength: "\"81% (9 of 11)\"", current: "\"2 weeks\"", longest: "\"5 weeks\"", __pickleIndex: "85", exampleTags: []) | @F007 @AC-049 @FR-032 | passed | 00:00:00.6199517 |
| F007 | demo4's Reading goal reads "92% (24 of 26)" with a streak of 3 and a longest of 18 | @F007 @AC-042 @FR-030 @US8-AS1 | passed | 00:00:00.5962902 |
| F009 | The day after the ending date and a date 365 days ahead are accepted(n: "02", time: "2026-11-16T11:00:00Z", date: "2026-11-17", __pickleIndex: "104", exampleTags: []) | @F009 @AC-052 @FR-012 @US3-AS6 | passed | 00:00:00.1430769 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "05", settings: "Build, count 5 `pages`, 2 times per day", records: "5 and 4 for 2026-11-18", state: "Failed", progress: "progress 1 of 2 times", __pickleIndex: "241", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.0999488 |
| F005 | Any begun date of a week names that week's one note(n: "03", action: "saves the note \"Week note.\" for 2026-11-20", result: "the result is \"You cannot record a day that has n"···, __pickleIndex: "154", exampleTags: []) | @F005 @AC-039 @FR-002 @FR-007 @US4-AS5 | passed | 00:00:00.1080390 |
| F009 | A restarted goal is read with its new attempt, whose figures start empty | @F009 @AC-077 @FR-013 @FR-017 @US4-AS4 | passed | 00:00:00.2212175 |
| F004 | The next commitment is the first commitment that has not ended(n: "01", time: "`2026-11-16T08:00:00Z`", next: "2026-11-16", __pickleIndex: "114", exampleTags: []) | @F004 @AC-023 @FR-014 @US2-AS2 | passed | 00:00:00.0934144 |
| F008 | Pausing a commitment-based goal makes its commitments in the range Paused | @F008 @AC-031 @FR-006 @FR-007 @US2-AS11 | passed | 00:00:00.1025576 |
| F007 | The longest streak keeps the longest run of Met results | @F007 @AC-010 @FR-003 @US2-AS2 | passed | 00:00:00.1564480 |
| F009 | The demo figures of `demo7@example.com` hold on every weekday(n: "07", time: "2026-11-22T10:00:00Z", __pickleIndex: "187", exampleTags: []) | @F009 @AC-090 @FR-031 @US6-AS2 | passed | 00:00:00.7236361 |
| F005 | What can be recorded now is every Due and every Pending commitment or period, newest first(n: "04", schedule: "fixed days Monday, Wednesday and Friday", startDate: "2026-11-16", time: "`2026-11-21T10:00:00Z`", entries: "exactly one entry: 2026-11-20, Pending, grace ends"···, __pickleIndex: "177", exampleTags: []) | @F005 @AC-045 @FR-011 @US5-AS3 | passed | 00:00:00.0975415 |
| F002 | The bounds of a suggested starting goal's fields are accepted(n: "04", fields: "Reduce, duration 999 minutes, 20 times per day", storedUnit: "minutes", __pickleIndex: "141", exampleTags: []) | @F002 @AC-037 @FR-007 @US3-AS16 | passed | 00:00:00.1022523 |
| F002 | Each of the six categories can be given to a catalog habit(n: "04", category: "Money", __pickleIndex: "161", exampleTags: []) | @F002 @AC-043 @FR-002 | passed | 00:00:00.0896984 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "16", settings: "Reduce, count 2 `cups`, fixed days Monday to Frida"···, targetText: "\"at most 2 cups, 5 days a week\"", __pickleIndex: "102", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.0971911 |
| F007 | The percentage is rounded down to a whole number(n: "02", nov1: "20", nov2: "12", nov3: "none", text: "\"33% (1 of 3)\"", percentage: "33", successful: "1", __pickleIndex: "5", exampleTags: []) | @F007 @AC-004 @FR-002 @US1-AS4 | passed | 00:00:00.1079086 |
| F005 | A final yes/no commitment is Met on Yes for Build and on No for Reduce(n: "03", intent: "Reduce", value: "No", state: "Met", __pickleIndex: "64", exampleTags: []) | @F005 @AC-016 @FR-014 @US2-AS6 | passed | 00:00:00.1134710 |
| F002 | Deleted demo custom habits are not created again | @F002 @AC-066 @FR-031 @US6-AS7 | passed | 00:00:00.5628381 |
| F009 | Dates between two attempts belong to none(n: "01", date: "2026-11-17", __pickleIndex: "124", exampleTags: []) | @F009 @AC-055 @FR-010 @FR-011 @FR-013 @US3-AS8 | passed | 00:00:00.1359524 |
| F009 | An ended goal cannot be ended again(n: "01", outcome: "the outcome Achieved", __pickleIndex: "68", exampleTags: []) | @F009 @AC-031 @FR-007 @US2-AS8 | passed | 00:00:00.1320719 |
| F007 | Each commitment, day or week counts once, however many records it has(n: "02", settings: "Build, yes/no, fixed days on Monday, Wednesday and"···, created: "2026-11-02T08:00:00Z", start: "2026-11-02", records: "`Yes` for 2026-11-02, `No` for 2026-11-04 and `Yes"···, read: "2026-11-11T10:00:00Z", text: "\"33% (1 of 3)\"", __pickleIndex: "12", exampleTags: []) | @F007 @AC-007 @FR-001 @US1-AS6 | passed | 00:00:00.1167139 |
| F002 | Field checks come in a fixed order(n: "03", fields: "the name `A029 03 Long`, a description that is a t"···, result: "\"The description can have at most 500 characters."···, __pickleIndex: "81", exampleTags: []) | @F002 @AC-029 @FR-005 @FR-016 | passed | 00:00:00.0806659 |
| F007 | Around a clock change back, a grace period ends at 23:00 local time and a 25-hour day counts once(n: "02", read: "2026-10-26T22:00:00Z", consistency: "\"80% (4 of 5)\"", current: "\"0 commitments\"", date: "2026-10-24", state: "Missed", __pickleIndex: "103", exampleTags: []) | @F007 @AC-057 @FR-001 @FR-003 @FR-008 | passed | 00:00:00.1148724 |
| F004 | An anonymous visitor gets no goal use case(n: "06", action: "browses the catalog as the anonymous visitor with "···, __pickleIndex: "140", exampleTags: []) | @F004 @AC-032 @FR-022 @US3-AS4 | passed | 00:00:00.1746502 |
| F005 | What can be recorded now is every Due and every Pending commitment or period, newest first(n: "01", schedule: "fixed days on all seven days", startDate: "2026-11-16", time: "`2026-11-19T10:00:00Z`", entries: "in this order: 2026-11-19, Due, grace ends `2026-1"···, __pickleIndex: "174", exampleTags: []) | @F005 @AC-045 @FR-011 @US5-AS3 | passed | 00:00:00.1000649 |
| F008 | An upcoming pause can be cancelled | @F008 @AC-048 @FR-011 @US2-AS7 | passed | 00:00:00.1021601 |
| F007 | demo5's amounts and notes on a Wednesday run | @F007 @AC-066 @FR-032 @FR-006 @FR-012 @US8-AS8 | passed | 00:00:00.6137530 |
| F005 | Any begun date of a week names that week's one note(n: "06", action: "saves the note a text of 501 characters for 2026-1"···, result: "the result is \"Nothing is scheduled on this date."···, __pickleIndex: "157", exampleTags: []) | @F005 @AC-039 @FR-002 @FR-007 @US4-AS5 | passed | 00:00:00.1059476 |
| F007 | The recent results are the latest 30 ended results, oldest first | @F007 @AC-021 @FR-005 @US4-AS1 | passed | 00:00:00.2093612 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "02", settings: "Build, count 20 `pages`, 3 times per week", targetText: "\"20 pages, 3 times a week\"", __pickleIndex: "88", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.0917311 |
| F009 | The demo figures of `demo7@example.com` hold on every weekday(n: "03", time: "2026-11-18T10:00:00Z", __pickleIndex: "183", exampleTags: []) | @F009 @AC-090 @FR-031 @US6-AS2 | passed | 00:00:00.7536952 |
| F009 | An ending note of 500 characters is accepted, and the note is trimmed(n: "02", outcome: "No longer relevant", given: "\"  Done.  \"", stored: "the note \"Done.\"", __pickleIndex: "66", exampleTags: []) | @F009 @AC-030 @FR-007 @US2-AS7 | passed | 00:00:00.1036078 |
| F007 | A goal whose catalog habit is Unpublished keeps its reports | @F007 @AC-059 @FR-008 @FR-001 | passed | 00:00:00.2065442 |
| F001 | Registration refuses a password that breaks the password rule(email: "\"no.digit@example.com\"", password: "\"walkingfar\"", whyItBreaksTheRule: "10 characters, no digit", __pickleIndex: "3", exampleTags: []) | @F001 @AC-002 @FR-002 @US1-AS3 @US1-AS4 | passed | 00:00:00.0426335 |
| F001 | Registration refuses a password that breaks the password rule(email: "\"seven.pw@example.com\"", password: "\"walkin4\"", whyItBreaksTheRule: "7 characters, with a digit", __pickleIndex: "2", exampleTags: []) | @F001 @AC-002 @FR-002 @US1-AS3 @US1-AS4 | passed | 00:00:00.0491880 |
| F005 | Demo history loading without a demo password creates no account(n: "02", demoPassword: "`\"\"`", __pickleIndex: "221", exampleTags: []) | @F005 @AC-061 @FR-030 @US7-AS6 | passed | 00:00:00.4429554 |
| F004 | Registration keeps a named browser time zone, and otherwise gives the default(n: "14", browserTimeZone: "the browser time zone `US/Eastern`", timeZone: "`US/Eastern`", __pickleIndex: "235", exampleTags: []) | @F004 @AC-070 @FR-019 @FR-024 @FR-025 @US10-AS1 @US10-AS2 | passed | 00:00:00.0898336 |
| F004 | A per-week goal tells when its first week starts(n: "01", startDate: "2026-11-18", time: "`2026-11-18T10:00:00Z`", list: "first week starts 2026-11-23, no start date and no"···, __pickleIndex: "160", exampleTags: []) | @F004 @AC-039 @FR-014 @FR-016 @US4-AS4 | passed | 00:00:00.0974467 |
| F002 | An administrator has no access to custom habits, whatever the fields(n: "07", action: "edits `Secret` by its identifier, with the name `\"···, __pickleIndex: "213", exampleTags: []) | @F002 @AC-054 @FR-016 @FR-025 @US4-AS8 | passed | 00:00:00.1873936 |
| F002 | Search matches part of the name, trimmed and ignoring case(n: "01", search: "`\"  a005 01 morn  \"`", morning: "contains", evening: "does not contain", __pickleIndex: "8", exampleTags: []) | @F002 @AC-005 @FR-009 @US1-AS5 | passed | 00:00:00.0901434 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "06", settings: "Build, duration 20 minutes, 1 time per day", records: "19 for 2026-11-18", state: "Failed", progress: "progress 0 of 1 times", __pickleIndex: "242", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1062286 |
| F004 | Use cases check the acting user, the role, the identifier and the fields, in this order(n: "04", actingUser: "the anonymous visitor", action: "creates a goal on `A4.035 04 Draft` with no Build "···, message: "\"You are not signed in.\"", __pickleIndex: "150", exampleTags: []) | @F004 @AC-035 @FR-023 | passed | 00:00:00.1701274 |
| F004 | Values that do not belong to the chosen measurement or schedule are neither refused nor stored(n: "01", submitted: "Build, count 20 `pages` with the duration unit hou"···, stored: "count 20 `pages`, no duration unit", targetText: "\"20 pages, 3 times a week\"", __pickleIndex: "66", exampleTags: []) | @F004 @AC-013 @FR-002 @FR-006 | passed | 00:00:00.1872324 |
| F004 | Each field refusal of goal creation, with its message(n: "06", settings: "Build, count 0 `pages`, 3 times per week", message: "\"Enter a whole number from 1 to 999.\"", __pickleIndex: "13", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1764756 |
| F008 | An anonymous visitor cannot use any use case of this slice(n: "03", action: "pauses the goal from 2026-11-28 until 2026-11-29 w"···, __pickleIndex: "122", exampleTags: []) | @F008 @AC-074 @FR-022 @US5-AS3 | passed | 00:00:00.1086414 |
| F002 | A registered user cannot manage the catalog(n: "02", action: "reads `A030 02 Draft` as an administrator", __pickleIndex: "89", exampleTags: []) | @F002 @AC-030 @FR-014 @US3-AS11 | passed | 00:00:00.1651790 |
| F009 | An anonymous visitor cannot use any use case of this slice(n: "04", action: "starts a new attempt of the goal of `f9.ac086.04.a"···, __pickleIndex: "174", exampleTags: []) | @F009 @AC-086 @FR-023 @US5-AS3 | passed | 00:00:00.1351059 |
| F008 | Removing an excusal and recording the commitment late gives the figures of an on-time record | @F008 @AC-057 @FR-004 @FR-013 @FR-014 @FR-024 @US3-AS5 | passed | 00:00:00.1322178 |
| F004 | The next commitment is the first commitment that has not ended(n: "05", time: "`2026-11-21T00:00:00Z`", next: "2026-11-23", __pickleIndex: "118", exampleTags: []) | @F004 @AC-023 @FR-014 @US2-AS2 | passed | 00:00:00.1046197 |
| F004 | Goal creation gives the first refusal in FR-006 order(n: "01", goal: "with no habit, no Build or Reduce, yes/no, fixed d"···, message: "\"Choose a habit.\"", __pickleIndex: "30", exampleTags: []) | @F004 @AC-008 @FR-006 @FR-023 | passed | 00:00:00.1857317 |
| F007 | A week's bar begins with its first commitment | @F007 @AC-026 @FR-006 @US4-AS5 | passed | 00:00:00.1088091 |
| F004 | Each goal follows a time zone change from its own next day or week(n: "03", schedule: "1 time per day", startDate: "2026-12-01", from: "2026-12-01", to: "2026-12-01", entries: "2026-12-01 from `2026-12-01T05:00:00Z` to `2026-12"···, __pickleIndex: "242", exampleTags: []) | @F004 @AC-072 @FR-026 @FR-027 @US10-AS5 | passed | 00:00:00.1106706 |
| F002 | Browsing returns only Published habits, with their card content, to every audience(n: "03", actingUser: "the administrator `ac001.admin.03@example.com`", __pickleIndex: "2", exampleTags: []) | @F002 @AC-001 @FR-008 @US1-AS1 | passed | 00:00:00.2013084 |
| F005 | Demo history loading without a demo password creates no account(n: "03", demoPassword: "`\"   \"`", __pickleIndex: "222", exampleTags: []) | @F005 @AC-061 @FR-030 @US7-AS6 | passed | 00:00:00.4451275 |
| F004 | A value that is not a named time zone is refused and changes nothing(n: "06", value: "`+02:00`", __pickleIndex: "254", exampleTags: []) | @F004 @AC-074 @FR-024 @FR-026 @US10-AS7 | passed | 00:00:00.0921133 |
| F001 | Administrator creation without an email or a password configures nothing(email: "\"spaces.admin@example.com\"", password: "\"   \"", __pickleIndex: "68", exampleTags: []) | @F001 @AC-043 @FR-014 @US4-AS4 @US4-AS5 | passed | 00:00:00.0008011 |
| F004 | "Today" is the date in the user's own time zone(n: "01", timeZone: "`Europe/Kyiv`", time: "`2026-11-16T21:30:00Z`", startDate: "2026-11-16", result: "creating succeeds", __pickleIndex: "176", exampleTags: []) | @F004 @AC-044 @FR-006 @FR-007 @FR-012 @US4-AS8 | passed | 00:00:00.1017886 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "09", settings: "Build, duration 20 minutes, 3 times per week", records: "20 for 2026-11-16, 20 for 2026-11-17 and 20 for 20"···, state: "Met", progress: "progress 3 of 3 times", __pickleIndex: "245", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1044562 |
| F004 | Anonymous visitors and administrators get the catalog without goal information(n: "02", actingUser: "`f4.ac055.admin.02@example.com`", action: "browses the catalog as `f4.ac055.admin.02@example."···, result: "the result contains `A4.055 02 Reading` with no go"···, __pickleIndex: "196", exampleTags: []) | @F004 @AC-055 @FR-032 @US6-AS4 | passed | 00:00:00.1918985 |
| F009 | A change gives the first refusal in the order of FR-003(n: "04", settings: "Build, duration 15 minutes, 5 times per week", name: "`x` repeated 61 times", message: "\"A change keeps the schedule kind: fixed days, ti"···, __pickleIndex: "38", exampleTags: []) | @F009 @AC-012 @FR-003 | passed | 00:00:00.0997785 |
| F005 | A final per-day Reduce count period is Met when its total is within the limit(n: "02", records: "1 for 2026-11-18 and 1 for 2026-11-18", state: "Failed", progress: "progress total 2 of at most 1", __pickleIndex: "76", exampleTags: []) | @F005 @AC-019 @FR-014 @US2-AS9 | passed | 00:00:00.1081786 |
| F007 | A goal with no final result has the consistency "N/A"(n: "02", created: "2026-11-21T08:00:00Z", start: "2026-11-21", recorded: "2026-11-21 to 2026-11-23", note: "2026-11-21 and 2026-11-22 Pending, 2026-11-23 Due", __pickleIndex: "3", exampleTags: []) | @F007 @AC-003 @FR-002 @US1-AS3 | passed | 00:00:00.1118039 |
| F009 | An administrator cannot use any use case of this slice(n: "06", action: "reads attempt 1 of the goal of `f9.ac085.06.a@exam"···, __pickleIndex: "169", exampleTags: []) | @F009 @AC-085 @FR-023 @US5-AS2 | passed | 00:00:00.2356053 |
| F008 | The reason is trimmed, and a reason that is empty after trimming is none(n: "01", given: "\"  Ill  \"", stored: "reason \"Ill\"", __pickleIndex: "2", exampleTags: []) | @F008 @AC-003 @FR-001 | passed | 00:00:00.0971919 |
| F005 | The lowest and highest amounts are accepted and kept(n: "03", measurement: "duration 20 minutes", value: "0", __pickleIndex: "27", exampleTags: []) | @F005 @AC-008 @FR-004 @FR-005 | passed | 00:00:00.1004406 |
| F004 | Anonymous visitors and administrators get the catalog without goal information(n: "01", actingUser: "the anonymous visitor", action: "browses the catalog as the anonymous visitor with "···, result: "the result contains `A4.055 01 Reading` with no go"···, __pickleIndex: "195", exampleTags: []) | @F004 @AC-055 @FR-032 @US6-AS4 | passed | 00:00:00.1900129 |
| F002 | Demo loading adds no seed to a catalog that has a habit | @F002 @AC-062 @FR-024 @FR-030 @US6-AS3 | passed | 00:00:00.5258222 |
| F004 | The Home date is today in the account's time zone, in English whatever the culture(n: "01", culture: "the invariant culture", __pickleIndex: "286", exampleTags: []) | @F004 @AC-088 @FR-029 @US11-AS5 | passed | 00:00:00.0960377 |
| F004 | Use cases check the acting user, the role, the identifier and the fields, in this order(n: "05", actingUser: "`f4.ac035.admin.05@example.com`", action: "creates a goal on `A4.035 05 Draft` with no Build "···, message: "\"Goals are for registered users.\"", __pickleIndex: "151", exampleTags: []) | @F004 @AC-035 @FR-023 | passed | 00:00:00.1700742 |
| F004 | Each field refusal of goal creation, with its message(n: "07", settings: "Build, count 1000 `pages`, 3 times per week", message: "\"Enter a whole number from 1 to 999.\"", __pickleIndex: "14", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1771815 |
| F008 | Demo pause loading creates `demo6@example.com` and names no private data in its results | @F008 @AC-076 @FR-031 @US6-AS1 | passed | 00:00:00.6368101 |
| F008 | Demo pause loading without a valid demo password creates nothing(n: "02", password: "with the demo password `abc`", result: "demo password does not meet the password rule", __pickleIndex: "138", exampleTags: []) | @F008 @AC-080 @FR-031 @US6-AS4 | passed | 00:00:00.5397741 |
| F004 | Browsing gives a registered user their goal count per habit and the tracked count(n: "02", search: "`A4.052 02 R`", result: "the result is `A4.052 02 Reading` only, with the g"···, __pickleIndex: "189", exampleTags: []) | @F004 @AC-052 @FR-031 @US6-AS1 | passed | 00:00:00.1910216 |
| F004 | Registration keeps a named browser time zone, and otherwise gives the default(n: "03", browserTimeZone: "the browser time zone `Mars/Olympus`", timeZone: "`UTC`", __pickleIndex: "224", exampleTags: []) | @F004 @AC-070 @FR-019 @FR-024 @FR-025 @US10-AS1 @US10-AS2 | passed | 00:00:00.0912187 |
| F009 | An earlier attempt's Pending entry gives that attempt's name and Build or Reduce | @F009 @AC-080 @FR-016 @FR-019 | passed | 00:00:00.1308284 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "21", settings: "Reduce, yes/no, fixed days Monday, Tuesday, Wednes"···, targetText: "\"avoided on Mon–Wed, Sat\"", __pickleIndex: "107", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.0952877 |
| F004 | Each field refusal of goal creation, with its message(n: "18", settings: "Build, yes/no, no number of times, per week", message: "\"Enter a number of times from 1 to 20.\"", __pickleIndex: "25", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1825453 |
| F008 | Excusing just before, at and just after the end of the grace period(n: "01", time: "2026-11-13T23:59:59Z", result: "\"excused\"", state: "Excused", __pickleIndex: "10", exampleTags: []) | @F008 @AC-007 @FR-002 | passed | 00:00:00.1066248 |
| F009 | The next boundary just before and just after midnight and a week's end(n: "03", goal: "`Yoga, 3 times a week`", time: "2026-11-22T23:59:59Z", settings: "Build, yes/no, 4 times per week", from: "2026-11-23", __pickleIndex: "13", exampleTags: []) | @F009 @AC-009 @FR-002 | passed | 00:00:00.1032280 |
| F002 | A user's custom-habit name is taken, ignoring case and spaces(n: "01", action: "creates a custom habit", __pickleIndex: "201", exampleTags: []) | @F002 @AC-051 @FR-004 @FR-005 @US4-AS5 | passed | 00:00:00.0890223 |
| F007 | Without a valid demo password demo report loading creates nothing(n: "01", password: "no demo password", result: "\"no demo password configured\"", __pickleIndex: "90", exampleTags: []) | @F007 @AC-052 @FR-032 @US8-AS10 | passed | 00:00:00.4525064 |
| F002 | The list of suggested starting goals is checked for its length first, then for its mark(n: "06", count: "0", marks: "none marked", result: "success", after: "no suggested starting goal", __pickleIndex: "114", exampleTags: []) | @F002 @AC-035 @FR-006 @US3-AS15 | passed | 00:00:00.0824323 |
| F009 | A new attempt cannot start on the ending date when the account's today is a day behind(n: "01", date: "2026-11-17", message: "\"A new attempt starts after the day the goal ende"···, __pickleIndex: "133", exampleTags: []) | @F009 @AC-062 @FR-012 @US3-AS13 | passed | 00:00:00.1164907 |
| F004 | Each field refusal of goal creation, with its message(n: "08", settings: "Build, duration 0 minutes, 3 times per week", message: "\"Enter a whole number from 1 to 999.\"", __pickleIndex: "15", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1882907 |
| F002 | Search matches part of the name, trimmed and ignoring case(n: "03", search: "`\"ning pa\"`", morning: "contains", evening: "does not contain", __pickleIndex: "10", exampleTags: []) | @F002 @AC-005 @FR-009 @US1-AS5 | passed | 00:00:00.0994078 |
| F005 | An unrecorded commitment is Pending for 48 hours after its end and then Missed by itself(n: "04", time: "`2026-11-21T00:00:01Z`", entry: "Missed, no grace end, correction", __pickleIndex: "47", exampleTags: []) | @F005 @AC-013 @FR-010 @FR-016 @US2-AS2 @US2-AS3 | passed | 00:00:00.1034156 |
| F002 | A user's list holds only their own custom habits, in name order ignoring case | @F002 @AC-048 @FR-004 @FR-020 @US4-AS2 | passed | 00:00:00.2736324 |
| F001 | An administrator cannot change another account's password | @F001 @AC-038 @FR-010 @FR-013 @FR-015 @US6-AS7 | passed | 00:00:00.2678120 |
| F005 | A day that has not begun on the goal's timeline cannot be recorded(n: "05", timeZone: "UTC", schedule: "fixed days on all seven days", time: "`2026-11-19T00:00:00Z`", date: "2026-11-19", result: "recording succeeds with the state Due, not a corre"···, __pickleIndex: "13", exampleTags: []) | @F005 @AC-006 @FR-002 @US1-AS6 | passed | 00:00:00.0950058 |
| F009 | A change with a value that goal creation refuses is refused with its message(n: "14", settings: "Reduce, count 1 `sweet`, 2 times per day", message: "\"A Reduce goal with an amount has 1 time per peri"···, __pickleIndex: "34", exampleTags: []) | @F009 @AC-011 @FR-003 @US1-AS9 | passed | 00:00:00.1060919 |
| F009 | Ending cuts the current pause to the last date and removes upcoming pauses | @F009 @AC-033 @FR-009 @FR-018 @US2-AS10 | passed | 00:00:00.1844542 |
| F002 | Details of a habit that is not Published give the same refusal to every audience(n: "02", actingUser: "the anonymous visitor", habit: "`A016 02 Old habit`", __pickleIndex: "45", exampleTags: []) | @F002 @AC-016 @FR-010 @US2-AS4 | passed | 00:00:00.1747342 |
| F008 | The record checks for a pause and an excusal come after the date check, the pause first(n: "02", date: "2026-11-17", result: "\"Nothing is scheduled on this date.\"", __pickleIndex: "39", exampleTags: []) | @F008 @AC-022 @FR-005 @FR-009 | passed | 00:00:00.1065706 |
| F007 | demo4's Yoga goal reads its weeks by the weekday of the run(n: "01", run: "2026-11-18T10:00:00Z", consistency: "\"33% (1 of 3)\"", current: "\"1 week\"", longest: "\"1 week\"", __pickleIndex: "75", exampleTags: []) | @F007 @AC-044 @FR-030 @US8-AS3 | passed | 00:00:05.7294592 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "01", settings: "Build, duration 15 minutes, fixed days Monday to F"···, targetText: "\"15 min, 5 days a week\"", __pickleIndex: "87", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.0905493 |
| F001 | Administrator creation without an email or a password configures nothing(email: "absent", password: "absent", __pickleIndex: "63", exampleTags: []) | @F001 @AC-043 @FR-014 @US4-AS4 @US4-AS5 | passed | 00:00:00.0014363 |
| F001 | Administrator creation accepts a password at the lower bound of the password rule | @F001 @AC-040 @FR-002 @FR-014 | passed | 00:00:00.1017554 |
| F004 | A goal on an Unpublished habit keeps working, and no new goal can use that habit(n: "02", actingUser: "`f4.ac060.owner.02@example.com`", action: "reads the goal", result: "the result has the habit name `A4.060 02 Reading`,"···, __pickleIndex: "209", exampleTags: []) | @F004 @AC-060 @FR-016 @FR-034 @US7-AS6 | passed | 00:00:00.2602647 |
| F001 | Sign-in ignores spaces around the email | @F001 @AC-011 @FR-006 | passed | 00:00:00.0996867 |
| F008 | A pause later in the current week pauses that week, while the goal is not paused and is counted | @F008 @AC-046 @FR-007 @FR-018 @FR-019 | passed | 00:00:00.0981093 |
| F007 | 199 Met of 200 final results is "99% (199 of 200)" | @F007 @AC-005 @FR-002 @FR-003 @US1-AS4 | passed | 00:00:00.6347469 |
| F009 | The day after the ending date is accepted while the account's today is a day behind | @F009 @AC-063 @FR-012 @US3-AS13 | passed | 00:00:00.1599700 |
| F007 | "Missed this week" starts on Monday at 00:00 in the account's time zone and includes the previous Friday(n: "04", zone: "`Europe/Kyiv`", read: "2026-11-15T22:00:00Z", missed: "2026-11-13", pending: "2026-11-14", __pickleIndex: "57", exampleTags: []) | @F007 @AC-034 @FR-012 @US6-AS4 | passed | 00:00:00.1029533 |
| F005 | A day that has not begun on the goal's timeline cannot be recorded(n: "01", timeZone: "UTC", schedule: "fixed days on all seven days", time: "`2026-11-18T10:00:00Z`", date: "2026-11-19", result: "the result is \"You cannot record a day that has n"···, __pickleIndex: "9", exampleTags: []) | @F005 @AC-006 @FR-002 @US1-AS6 | passed | 00:00:00.0974229 |
| F007 | demo4's Sugar goal reads "92% (24 of 26)" with a streak of 1 day and a longest of 16 days | @F007 @AC-043 @FR-030 @US8-AS2 | passed | 00:00:00.5913116 |
| F002 | Only the 24 habit icons are accepted(n: "20", icon: "`wallet`", result: "success", __pickleIndex: "183", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0849197 |
| F005 | Any begun date of a week names that week's one note(n: "02", action: "saves the note \"Week note.\" for 2026-11-16 and t"···, result: "both succeed and the history from 2026-11-16 to 20"···, __pickleIndex: "153", exampleTags: []) | @F005 @AC-039 @FR-002 @FR-007 @US4-AS5 | passed | 00:00:00.1130919 |
| F005 | A final per-day yes/no period counts its Yes records(n: "01", settings: "Reduce, yes/no, 1 time per day", records: "Yes for 2026-11-18", state: "Met", progress: "progress 1 of at most 1", __pickleIndex: "79", exampleTags: []) | @F005 @AC-020 @FR-014 @US2-AS10 | passed | 00:00:00.1079379 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "15", settings: "Build, yes/no, fixed days Monday, Wednesday and Fr"···, targetText: "\"3 days a week\"", __pickleIndex: "101", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.0924364 |
| F001 | A password change accepts a new password at the lower bound of the password rule | @F001 @AC-032 @FR-002 @FR-013 | passed | 00:00:00.3031120 |
| F004 | Each field refusal of goal creation, with its message(n: "14", settings: "Build, count 20 with a unit of 21 characters, 3 ti"···, message: "\"The unit can have at most 20 characters.\"", __pickleIndex: "21", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1822311 |
| F005 | A value that does not fit the goal's measurement is refused with its message(n: "06", measurement: "duration 20 minutes", value: "-1", message: "\"Enter a whole number of minutes from 0 to 1440.\"···, __pickleIndex: "22", exampleTags: []) | @F005 @AC-007 @FR-005 @US1-AS7 | passed | 00:00:00.0980676 |
| F004 | Registration keeps a named browser time zone, and otherwise gives the default(n: "01", browserTimeZone: "the browser time zone `Europe/Kyiv`", timeZone: "`Europe/Kyiv`", __pickleIndex: "222", exampleTags: []) | @F004 @AC-070 @FR-019 @FR-024 @FR-025 @US10-AS1 @US10-AS2 | passed | 00:00:00.0938243 |
| F007 | Every streak carries the unit of its goal, singular for 1(n: "05", settings: "Build, yes/no, 1 time per week", created: "2026-10-26T08:00:00Z", start: "2026-10-26", yes: "2026-10-26 and 2026-11-02", read: "2026-11-11T10:00:00Z", streak: "\"2 weeks\"", number: "2", unit: "\"weeks\"", __pickleIndex: "27", exampleTags: []) | @F007 @AC-014 @FR-004 @US2-AS6 | passed | 00:00:00.1062379 |
| F004 | The next commitment is the first commitment that has not ended(n: "02", time: "`2026-11-18T00:00:00Z`", next: "2026-11-18", __pickleIndex: "115", exampleTags: []) | @F004 @AC-023 @FR-014 @US2-AS2 | passed | 00:00:00.0967713 |
| F005 | A final per-day Reduce count period is Met when its total is within the limit(n: "04", records: "2 for 2026-11-18", state: "Failed", progress: "progress total 2 of at most 1", __pickleIndex: "78", exampleTags: []) | @F005 @AC-019 @FR-014 @US2-AS9 | passed | 00:00:00.1067361 |
| F004 | Goal creation gives the first refusal in FR-006 order(n: "08", goal: "on `A4.008 08 Reading` with Build, duration 15 wit"···, message: "\"Choose minutes or hours.\"", __pickleIndex: "37", exampleTags: []) | @F004 @AC-008 @FR-006 @FR-023 | passed | 00:00:00.1721610 |
| F005 | The history's range has 1 to 366 days and is checked after the goal(n: "02", actor: "`f5.ac043.owner.<n>@example.com`", first: "2026-11-16", last: "2027-11-16", result: "it gives 364 entries, the first 2026-11-18 and the"···, __pickleIndex: "162", exampleTags: []) | @F005 @AC-043 @FR-009 @FR-018 @US5-AS4 | passed | 00:00:00.1743868 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "03", second: "Build, yes/no with the amount 5, 1 time per day", result: "\"A yes/no suggested starting goal has no amount o"···, __pickleIndex: "118", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.1005573 |
| F008 | An anonymous visitor cannot use any use case of this slice(n: "06", action: "reads the pauses of the goal", __pickleIndex: "125", exampleTags: []) | @F008 @AC-074 @FR-022 @US5-AS3 | passed | 00:00:00.1191940 |
| F009 | An anonymous visitor cannot use any use case of this slice(n: "02", action: "ends the goal of `f9.ac086.02.a@example.com` with "···, __pickleIndex: "172", exampleTags: []) | @F009 @AC-086 @FR-023 @US5-AS3 | passed | 00:00:00.1444602 |
| F008 | An administrator cannot use any use case of this slice(n: "05", action: "cancels the pause 2026-11-23 – 2026-11-27", __pickleIndex: "118", exampleTags: []) | @F008 @AC-073 @FR-022 @US5-AS2 | passed | 00:00:00.1869634 |
| F007 | The percentage is rounded down to a whole number(n: "03", nov1: "20", nov2: "20", nov3: "20", text: "\"100% (3 of 3)\"", percentage: "100", successful: "3", __pickleIndex: "6", exampleTags: []) | @F007 @AC-004 @FR-002 @US1-AS4 | passed | 00:00:00.1079837 |
| F009 | "settings unchanged" compares with the latest version, also while it waits(n: "02", settings: "Build, duration 15 minutes, fixed days on all seve"···, result: "\"settings changed\" with the date 2026-11-12", later: "Build, duration 15 minutes, fixed days on all seve"···, __pickleIndex: "201", exampleTags: []) | @F009 @AC-100 @FR-003 | passed | 00:00:00.1023020 |
| F005 | Demo history loading takes a demo password only with at least 8 characters and a digit(n: "01", demoPassword: "`exampl1`", why: "7 characters, with a digit", result: "its result is \"demo password does not meet the pa"···, __pickleIndex: "273", exampleTags: []) | @F005 @AC-069 @FR-030 @US7-AS6 | passed | 00:00:00.4573279 |
| F002 | A catalog habit's identifier and a deleted custom habit do not exist as custom habits(n: "02", action: "edits `Gone` by its identifier, with the name `Bac"···, __pickleIndex: "232", exampleTags: []) | @F002 @AC-058 @FR-022 | passed | 00:00:00.1803776 |
| F007 | demo5's Strength training and Screen time goals on other weekdays(n: "02", run: "2026-11-17T10:00:00Z", strength: "\"80% (8 of 10)\"", current: "\"2 weeks\"", longest: "\"4 weeks\"", __pickleIndex: "86", exampleTags: []) | @F007 @AC-049 @FR-032 | passed | 00:00:00.6059394 |
| F002 | Another user, and a catalog habit, may have the same name | @F002 @AC-052 @FR-004 @US4-AS6 | passed | 00:00:00.2638898 |
| F008 | A commitment that has a record cannot be excused(n: "01", reason: "\"Ill\"", __pickleIndex: "25", exampleTags: []) | @F008 @AC-014 @FR-002 @US1-AS10 | passed | 00:00:00.1108904 |
| F005 | A Reduce commitment or period with no record is Missed, and Met only on an explicit No or an amount within the limit(n: "01", settings: "yes/no, fixed days on all seven days", records: "nothing", state: "Missed, no record", __pickleIndex: "93", exampleTags: []) | @F005 @AC-022 @FR-013 @US2-AS12 | passed | 00:00:00.1033110 |
| F005 | A final per-week Build count period counts only the records that reach the amount(n: "05", records: "60 for 2026-11-16", state: "Failed", progress: "progress 1 of 3 times", __pickleIndex: "74", exampleTags: []) | @F005 @AC-018 @FR-014 @US2-AS8 | passed | 00:00:00.1151327 |
| F005 | Demo history loading takes a demo password only with at least 8 characters and a digit(n: "02", demoPassword: "`examples`", why: "8 characters, no digit", result: "its result is \"demo password does not meet the pa"···, __pickleIndex: "274", exampleTags: []) | @F005 @AC-069 @FR-030 @US7-AS6 | passed | 00:00:00.4511159 |
| F005 | Lowering the record of a Met commitment below its target is a correction that makes it Failed(n: "01", action: "changes the record of 2026-11-18 to 12", result: "changing", __pickleIndex: "107", exampleTags: []) | @F005 @AC-025 @FR-006 @US3-AS2 | passed | 00:00:00.1109993 |
| F008 | The pause checks come in their order(n: "02", days: "from 2026-11-15 until 2026-11-14", reason: "\"Away\"", result: "\"A pause cannot start before today.\"", __pickleIndex: "51", exampleTags: []) | @F008 @AC-028 @FR-006 | passed | 00:00:00.0906822 |
| F005 | The demo goals' recent notes give the demo notes with their states | @F005 @AC-056 @FR-008 @FR-030 @US7-AS2 | passed | 00:00:00.5392488 |
| F009 | An ending note of 500 characters is accepted, and the note is trimmed(n: "03", outcome: "Abandoned", given: "\"   \"", stored: "no note", __pickleIndex: "67", exampleTags: []) | @F009 @AC-030 @FR-007 @US2-AS7 | passed | 00:00:00.0942009 |
| F008 | A pause is found only through its own goal(n: "02", actor: "f8.ac051.02.b@example.com", pause: "2026-11-23 – 2026-11-27", __pickleIndex: "85", exampleTags: []) | @F008 @AC-051 @FR-011 @FR-021 @US5-AS4 | passed | 00:00:00.2018645 |
| F008 | One paused day exempts its whole week, also when its records reach the target | @F008 @AC-036 @FR-007 @FR-013 | passed | 00:00:00.1389379 |
| F008 | A pause never changes a result that was Pending or final when it was set | @F008 @AC-038 @FR-008 @US2-AS8 | passed | 00:00:00.1169623 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "13", settings: "Reduce, yes/no, 3 times per week", targetText: "\"at most 3 times a week\"", __pickleIndex: "99", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.0877250 |
| F008 | A date in a pause that is not a commitment is refused as not scheduled | @F008 @AC-084 @FR-002 | passed | 00:00:00.1032861 |
| F004 | The demo shows a goal on an Unpublished habit, a goal with its own name and an account name | @F004 @AC-069 @FR-028 @FR-034 @FR-040 @US9-AS5 | passed | 00:00:00.5543484 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "23", settings: "Reduce, yes/no, fixed days Wednesday", targetText: "\"avoided on Wed\"", __pickleIndex: "109", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.0891025 |
| F002 | The bounds of a suggested starting goal's fields are accepted(n: "06", fields: "Build, duration 999 hours, 1 time per week", storedUnit: "hours", __pickleIndex: "143", exampleTags: []) | @F002 @AC-037 @FR-007 @US3-AS16 | passed | 00:00:00.0937341 |
| F004 | Starting from a catalog habit without a position gives its marked suggested starting goal(n: "02", suggestions: "1. Build, count 20 `pages`, 3 times per week; 2. B"···, __pickleIndex: "1", exampleTags: []) | @F004 @AC-001 @FR-007 @US1-AS1 | passed | 00:00:00.1835880 |
| F004 | An anonymous visitor gets no Home heading, no name change and no profile(n: "02", action: "changes their name to \"Yuri\"", __pickleIndex: "294", exampleTags: []) | @F004 @AC-091 @FR-023 @FR-028 @FR-029 @FR-030 @US11-AS8 | passed | 00:00:00.0026599 |
| F009 | The name is trimmed, an empty name is none, and a name changes at once with the settings(n: "03", settings: "Build, duration 15 minutes, fixed days on all seve"···, given: "`x` repeated 60 times", result: "\"settings changed\" with no date", name: "`x` repeated 60 times", __pickleIndex: "45", exampleTags: []) | @F009 @AC-016 @FR-003 @FR-004 | passed | 00:00:00.1197654 |
| F002 | A catalog habit's identifier and a deleted custom habit do not exist as custom habits(n: "03", action: "deletes `Gone` by its identifier", __pickleIndex: "233", exampleTags: []) | @F002 @AC-058 @FR-022 | passed | 00:00:00.1683371 |
| F008 | Removing an excusal that does not exist(n: "02", date: "2026-11-09", state: "Missed", __pickleIndex: "35", exampleTags: []) | @F008 @AC-019 @FR-004 | passed | 00:00:00.1027201 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "27", settings: "Reduce, yes/no, 2 times per day", records: "Yes and No for 2026-11-18", state: "Met", progress: "progress 1 of at most 2", __pickleIndex: "263", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1021800 |
| F004 | Without a name the greeting has no name | @F004 @AC-087 @FR-029 @US11-AS4 | passed | 00:00:00.0977505 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "01", settings: "Build, count 5 `pages`, fixed days on all seven da"···, records: "4 for 2026-11-18", state: "Failed", progress: "progress 4 of 5", __pickleIndex: "237", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.0989788 |
| F002 | Names and descriptions are trimmed before they are checked and stored(n: "03", name: "`\"   \"` + `A070 03 ` followed by `x` up to 60 ch"···, description: "none", storedName: "the 60-character name", storedDescription: "no description", __pickleIndex: "252", exampleTags: []) | @F002 @AC-070 @FR-004 @FR-005 | passed | 00:00:00.0865385 |
| F009 | A change to a new attempt that has not begun replaces its first version | @F009 @AC-070 @FR-002 @FR-005 | passed | 00:00:00.1564150 |
| F008 | A pause needs a first and a last day(n: "01", days: "with no first day until 2026-11-22", __pickleIndex: "47", exampleTags: []) | @F008 @AC-027 @FR-006 | passed | 00:00:00.0948065 |
| F005 | An administrator gets "Goals are for registered users." from every use case of this slice(n: "03", useCase: "delete, with the owner's record identifier", __pickleIndex: "196", exampleTags: []) | @F005 @AC-049 @FR-018 @US6-AS3 | passed | 00:00:00.1994056 |
| F001 | Registration refuses an email that is not valid(email: "\"ana.example.com\"", whyItIsNotValid: "no \"@\"", __pickleIndex: "7", exampleTags: []) | @F001 @AC-004 @FR-003 @US1-AS5 | passed | 00:00:00.0008280 |
| F001 | Administrator creation refuses a password that breaks the password rule(email: "\"short.admin@example.com\"", password: "\"curat42\"", whyItBreaksTheRule: "7 characters, with a digit", __pickleIndex: "73", exampleTags: []) | @F001 @AC-046 @FR-002 @FR-014 @US4-AS7 | passed | 00:00:00.1052726 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "16", settings: "Reduce, yes/no, 2 times per week", records: "Yes for 2026-11-16, Yes for 2026-11-17 and No for "···, state: "Met", progress: "progress 2 of at most 2", __pickleIndex: "252", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1103918 |
| F004 | A day or week with a clock change keeps local midnights and lasts 23 or 25 hours(n: "06", schedule: "1 time per week", date: "2027-10-31", entry: "2027-10-25 to 2027-10-31 from `2027-10-24T21:00:00"···, __pickleIndex: "169", exampleTags: []) | @F004 @AC-040 @FR-012 @FR-013 @US4-AS5 | passed | 00:00:00.0972908 |
| F004 | "Only habits I track" returns the Published habits with the user's goals, with the other filters(n: "03", filter: "the category Body", result: "no habit", __pickleIndex: "193", exampleTags: []) | @F004 @AC-053 @FR-031 @US6-AS2 | passed | 00:00:00.2034247 |
| F008 | A pause is found only through its own goal(n: "03", actor: "f8.ac051.03.a@example.com", pause: "2026-11-16 – 2026-11-20", __pickleIndex: "86", exampleTags: []) | @F008 @AC-051 @FR-011 @FR-021 @US5-AS4 | passed | 00:00:00.2067655 |
| F004 | Catalog goal counts are the acting user's own | @F004 @AC-034 @FR-032 @US3-AS6 | passed | 00:00:00.2949115 |
| F004 | A day or week with a clock change keeps local midnights and lasts 23 or 25 hours(n: "01", schedule: "fixed days Sunday", date: "2027-03-28", entry: "2027-03-28 from `2027-03-27T22:00:00Z` to `2027-03"···, __pickleIndex: "164", exampleTags: []) | @F004 @AC-040 @FR-012 @FR-013 @US4-AS5 | passed | 00:00:00.0942513 |
| F005 | Records on the same date of a per-day period keep the order in which they were stored | @F005 @AC-004 @FR-003 @FR-009 @FR-014 @US1-AS4 | passed | 00:00:00.1125783 |
| F009 | The name is trimmed, an empty name is none, and a name changes at once with the settings(n: "05", settings: "Build, duration 20 minutes, fixed days on all seve"···, given: "\"Morning pages\"", result: "\"settings changed\" with the date 2026-11-12", name: "\"Morning pages\"", __pickleIndex: "47", exampleTags: []) | @F009 @AC-016 @FR-003 @FR-004 | passed | 00:00:00.1059699 |
| F008 | A goal whose every ended result is exempt has "N/A" and streaks of 0 | @F008 @AC-058 @FR-013 @FR-014 @US3-AS6 | passed | 00:00:00.1062607 |
| F008 | The demo figures of `demo6@example.com` hold on every weekday(n: "02", time: "2026-11-17T10:00:00Z", last: "2026-11-22", __pickleIndex: "129", exampleTags: []) | @F008 @AC-077 @FR-031 @US6-AS2 | passed | 00:00:00.6732116 |
| F005 | A value that does not fit the goal's measurement is refused with its message(n: "02", measurement: "count 5 `pages`", value: "no value", message: "\"Enter a whole number from 0 to 9999.\"", __pickleIndex: "18", exampleTags: []) | @F005 @AC-007 @FR-005 @US1-AS7 | passed | 00:00:00.1069505 |
| F005 | A date that belongs to no commitment or period cannot be recorded(n: "01", schedule: "fixed days Monday, Wednesday and Friday", createdAt: "`2026-11-16T08:00:00Z`", startDate: "2026-11-16", date: "2026-11-17", why: "a Tuesday", __pickleIndex: "4", exampleTags: []) | @F005 @AC-005 @FR-002 @US1-AS5 | passed | 00:00:00.0914157 |
| F008 | A commitment of a period-based goal cannot be excused(n: "02", goal: "`Drinking water, 8 glasses a day`", entry: "2026-11-11 Pending", __pickleIndex: "17", exampleTags: []) | @F008 @AC-009 @FR-002 @US1-AS6 | passed | 00:00:00.1060458 |
| F007 | An anonymous visitor and an administrator are refused by every use case of this slice(n: "03", actor: "the anonymous visitor", useCase: "the goals overview", result: "\"You are not signed in.\"", __pickleIndex: "67", exampleTags: []) | @F007 @AC-041 @FR-015 @FR-007 @US7-AS3 @US7-AS4 | passed | 00:00:00.1676862 |
| F009 | A new attempt with a value that goal creation refuses is refused with its message(n: "08", settings: "Build, count 20 `abcdefghijklmnopqrstu`, fixed day"···, date: "2026-11-18", message: "\"The unit can have at most 20 characters.\"", __pickleIndex: "113", exampleTags: []) | @F009 @AC-053 @FR-012 @US3-AS6 | passed | 00:00:00.1410802 |
| F002 | Field checks refuse a catalog habit with a message per field(n: "04", name: "`A027 04 Long text`", description: "a text of 501 characters", category: "Body", intent: "Build", icon: "`book-open`", result: "\"The description can have at most 500 characters."···, __pickleIndex: "73", exampleTags: []) | @F002 @AC-027 @FR-003 @FR-005 @US3-AS10 | passed | 00:00:00.0831533 |
| F005 | The demo goal "Sugar, at most 1 sweet a day" shows Met, Failed with a note, Missed, Pending and Due | @F005 @AC-053 @FR-030 @US7-AS2 | passed | 00:00:00.5311891 |
| F002 | A Draft cannot be unpublished | @F002 @AC-023 @FR-011 @US3-AS6 | passed | 00:00:00.0896522 |
| F004 | A per-week goal has one evaluation period per Monday-to-Sunday week, from its first full week(n: "02", startDate: "2026-11-18", from: "2026-11-25", to: "2026-12-01", periods: "2 periods: 2026-11-23 to 2026-11-29 from `2026-11-"···, __pickleIndex: "157", exampleTags: []) | @F004 @AC-038 @FR-013 @US4-AS3 | passed | 00:00:00.1071903 |
| F004 | A time zone is given only to its own account | @F004 @AC-080 @FR-024 @US10-AS9 | passed | 00:00:00.2640217 |
| F004 | Each field refusal of goal creation, with its message(n: "02", settings: "Build, no measurement, 3 times per week", message: "\"Choose how it is measured.\"", __pickleIndex: "9", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1738754 |
| F008 | A commitment that is already excused cannot be excused again(n: "01", time: "2026-11-12T11:00:00Z", __pickleIndex: "23", exampleTags: []) | @F008 @AC-013 @FR-002 | passed | 00:00:00.1096469 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "13", second: "Reduce, count with no amount and the unit `sweets`"···, result: "\"Enter a whole number from 0 to 999.\"", __pickleIndex: "128", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0842799 |
| F009 | A change cannot switch the schedule kind(n: "04", goal: "`Yoga, 3 times a week`", settings: "Build, yes/no, 1 time per day", current: "Build, yes/no, 3 times per week", __pickleIndex: "19", exampleTags: []) | @F009 @AC-010 @FR-001 @FR-003 @US1-AS8 | passed | 00:00:00.0983779 |
| F001 | Demo loading with a password that breaks the password rule creates no account(demoPassword: "\"examplepass\"", whyItBreaksTheRule: "11 characters, no digit", __pickleIndex: "87", exampleTags: []) | @F001 @AC-056 @FR-002 @FR-016 @US7-AS4 | passed | 00:00:00.4965139 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "11", settings: "Reduce, count 0 `cigarettes`, 1 time per day", targetText: "\"at most 0 cigarettes a day\"", __pickleIndex: "97", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.1003723 |
| F005 | A missing record added to a Failed week is a correction that makes it Met | @F005 @AC-028 @FR-006 @FR-014 @US3-AS4 | passed | 00:00:00.1062197 |
| F002 | Publish and unpublish check the acting user and the role before the identifier(n: "04", actingUser: "the anonymous visitor", action: "unpublishes", result: "\"You are not signed in.\"", __pickleIndex: "196", exampleTags: []) | @F002 @AC-046 @FR-016 | passed | 00:00:00.0903030 |
| F007 | demo5 has one result Missed this week on every weekday(n: "07", run: "2026-11-22T10:00:00Z", date: "2026-11-19", __pickleIndex: "98", exampleTags: []) | @F007 @AC-053 @FR-032 @FR-012 @US8-AS11 | passed | 00:00:00.5772458 |
| F009 | The demo figures of `demo7@example.com` hold on every weekday(n: "04", time: "2026-11-19T10:00:00Z", __pickleIndex: "184", exampleTags: []) | @F009 @AC-090 @FR-031 @US6-AS2 | passed | 00:00:00.7377732 |
| F001 | A registered user reads their own account details | @F001 @AC-027 @FR-009 @FR-012 @US3-AS2 | passed | 00:00:00.0879835 |
| F004 | The Home greeting follows the time of day in the account's time zone(n: "07", time: "`2026-11-18T21:59:59Z` (23:59:59 in Kyiv)", greeting: "\"Good evening, Yuri\"", __pickleIndex: "284", exampleTags: []) | @F004 @AC-086 @FR-029 @US11-AS3 | passed | 00:00:00.0952567 |
| F008 | A final commitment cannot be excused(n: "03", setup: "records No for 2026-11-06", date: "2026-11-06", state: "Failed", __pickleIndex: "9", exampleTags: []) | @F008 @AC-006 @FR-002 @US1-AS4 | passed | 00:00:00.1306555 |
| F005 | An evaluation period takes at most 50 records, but its records can still be changed or deleted(n: "04", action: "changes the first record of 2026-11-18 to No", result: "changing succeeds with the state Due, not a correc"···, __pickleIndex: "128", exampleTags: []) | @F005 @AC-033 @FR-003 @FR-005 | passed | 00:00:00.2498419 |
| F004 | Another user's goal does not exist for them(n: "01", action: "reads the goal", goal: "`f4.ac029.a.01@example.com`'s goal", __pickleIndex: "124", exampleTags: []) | @F004 @AC-029 @FR-020 @US3-AS1 | passed | 00:00:00.2632373 |
| F004 | A per-week goal has one evaluation period per Monday-to-Sunday week, from its first full week(n: "01", startDate: "2026-11-18", from: "2026-11-16", to: "2026-12-06", periods: "2 periods: 2026-11-23 to 2026-11-29 from `2026-11-"···, __pickleIndex: "156", exampleTags: []) | @F004 @AC-038 @FR-013 @US4-AS3 | passed | 00:00:00.1030478 |
| F004 | Reading a goal gives the version of its current date and the one later version(n: "02", schedule: "fixed days Monday, Wednesday and Friday", startDate: "2026-11-16", time: "`2026-11-19T04:59:59Z`", versions: "the time zone `Europe/Kyiv` from 2026-11-16 and a "···, __pickleIndex: "244", exampleTags: []) | @F004 @AC-073 @FR-016 @FR-026 @US10-AS6 | passed | 00:00:00.1132845 |
| F004 | A habit that is not a Published catalog habit is refused as a catalog habit(n: "05", action: "creates a goal with Build, yes/no, fixed days Mond"···, habit: "`A4.014 05 Draft`", __pickleIndex: "76", exampleTags: []) | @F004 @AC-014 @FR-008 @US1-AS8 | passed | 00:00:00.1899530 |
| F005 | An evaluation period takes at most 50 records, but its records can still be changed or deleted(n: "03", action: "records no value for 2026-11-18", result: "the result is \"Choose Yes or No.\" and the histor"···, __pickleIndex: "127", exampleTags: []) | @F005 @AC-033 @FR-003 @FR-005 | passed | 00:00:00.2263887 |
| F007 | An account that already has the demo5 email, in any case, is left unchanged | @F007 @AC-051 @FR-032 @US8-AS9 | passed | 00:00:00.5515897 |
| F005 | A note can be added to a Missed commitment and leaves it Missed | @F005 @AC-035 @FR-007 @US4-AS1 | passed | 00:00:00.1040143 |
| F001 | Demo loading without a demo password creates no account(demoPassword: "\"\"", __pickleIndex: "85", exampleTags: []) | @F001 @AC-055 @FR-016 @US7-AS3 | passed | 00:00:00.3919524 |
| F008 | The demo figures of `demo6@example.com` hold on every weekday(n: "07", time: "2026-11-22T10:00:00Z", last: "2026-11-27", __pickleIndex: "134", exampleTags: []) | @F008 @AC-077 @FR-031 @US6-AS2 | passed | 00:00:00.6707608 |
| F004 | A goal on an Unpublished habit keeps working, and no new goal can use that habit(n: "04", actingUser: "`f4.ac060.owner.04@example.com`", action: "creates a goal on `A4.060 04 Reading` with Build, "···, result: "the result is \"This habit is not in the catalog.\"···, __pickleIndex: "211", exampleTags: []) | @F004 @AC-060 @FR-016 @FR-034 @US7-AS6 | passed | 00:00:00.2418357 |
| F001 | Administrator creation creates an administrator | @F001 @AC-039 @FR-014 @US4-AS1 | passed | 00:00:00.0956169 |
| F005 | An unrecorded commitment is Pending for 48 hours after its end and then Missed by itself(n: "02", time: "`2026-11-20T23:59:59Z`", entry: "Pending, grace ends `2026-11-21T00:00:00Z`, no cor"···, __pickleIndex: "45", exampleTags: []) | @F005 @AC-013 @FR-010 @FR-016 @US2-AS2 @US2-AS3 | passed | 00:00:00.0950479 |
| F009 | Excusals and records of an ended attempt's dates keep working(n: "04", action: "deletes the record of 2026-11-13", date: "2026-11-13", entry: "Missed, no record", __pickleIndex: "84", exampleTags: []) | @F009 @AC-040 @FR-010 | passed | 00:00:00.1584530 |
| F002 | The anonymous visitor has no access to custom habits(n: "01", action: "lists custom habits", __pickleIndex: "214", exampleTags: []) | @F002 @AC-055 @FR-023 @US4-AS9 | passed | 00:00:00.0945101 |
| F004 | A goal without a name of its own is named after its habit and target(n: "04", name: "the name `\"   \"`", goalName: "\"A4.016 04 Reading, 15 min, 5 days a week\"", own: "not its own", __pickleIndex: "85", exampleTags: []) | @F004 @AC-016 @FR-009 @FR-010 @US1-AS9 | passed | 00:00:00.1690075 |
| F009 | The starting values of a new attempt copy the last settings and start after the ending date(n: "01", time: "2026-11-18T10:00:00Z", start: "2026-11-18", __pickleIndex: "88", exampleTags: []) | @F009 @AC-044 @FR-011 @US3-AS1 | passed | 00:00:00.1897388 |
| F005 | Changing a record checks the record, the value and the note as recording does, and stores only what belongs to the measurement(n: "07", measurement: "count 5 `pages`", before: "5", change: "a record identifier that belongs to no record to n"···, result: "the result is \"This record does not exist.\" (the"···, __pickleIndex: "231", exampleTags: []) | @F005 @AC-064 @FR-004 @FR-005 @FR-006 @FR-007 | passed | 00:00:00.1118130 |
| F002 | A catalog habit's identifier and a deleted custom habit do not exist as custom habits(n: "01", action: "reads `Gone` by its identifier", __pickleIndex: "231", exampleTags: []) | @F002 @AC-058 @FR-022 | passed | 00:00:00.1991842 |
| F001 | An account registered with spaces around the email has the trimmed email | @F001 @AC-061 @FR-003 @FR-012 | passed | 00:00:00.0964848 |
| F005 | A note saved on its own replaces the note, and an empty one removes it(n: "01", note: "`\"\"`", result: "no note", __pickleIndex: "134", exampleTags: []) | @F005 @AC-036 @FR-007 @US4-AS2 | passed | 00:00:00.1139273 |
| F002 | Only the 24 habit icons are accepted(n: "08", icon: "`moon`", result: "success", __pickleIndex: "171", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0830962 |
| F007 | The recent notes are the 5 with the latest dates across all goals | @F007 @AC-036 @FR-012 @US6-AS6 | passed | 00:00:00.1471170 |
| F004 | Goal creation gives the first refusal in FR-006 order(n: "11", goal: "on `A4.008 11 Reading` with Reduce, count 2 `cups`"···, message: "\"A Reduce goal with an amount has 1 time per peri"···, __pickleIndex: "40", exampleTags: []) | @F004 @AC-008 @FR-006 @FR-023 | passed | 00:00:00.2327101 |
| F004 | Goal creation gives the first refusal in FR-006 order(n: "14", goal: "on `A4.008 14 Reading` with Build, yes/no, fixed d"···, message: "\"Choose a start date within a year from today.\"", __pickleIndex: "43", exampleTags: []) | @F004 @AC-008 @FR-006 @FR-023 | passed | 00:00:00.1799601 |
| F002 | Each of the six categories can be given to a catalog habit(n: "03", category: "Health", __pickleIndex: "160", exampleTags: []) | @F002 @AC-043 @FR-002 | passed | 00:00:00.0793287 |
| F007 | A per-week goal started mid-week reports from its first full week | @F007 @AC-056 @FR-005 @FR-006 @FR-001 | passed | 00:00:00.1118292 |
| F008 | An excusal under a pause is kept and shows again when the pause is removed | @F008 @AC-037 @FR-007 @FR-010 | passed | 00:00:00.1172622 |
| F005 | A commitment is Upcoming before its start instant and Due from it(n: "01", time: "`2026-11-18T10:00:00Z`", first: "Due, grace ends `2026-11-21T00:00:00Z`", second: "from `2026-11-19T00:00:00Z` to `2026-11-20T00:00:0"···, __pickleIndex: "41", exampleTags: []) | @F005 @AC-012 @FR-010 @US2-AS1 | passed | 00:00:00.0923165 |
| F002 | An administrator has no access to custom habits, whatever the fields(n: "04", action: "deletes `Secret` by its identifier", __pickleIndex: "210", exampleTags: []) | @F002 @AC-054 @FR-016 @FR-025 @US4-AS8 | passed | 00:00:00.1738189 |
| F007 | The dashboard lists every goal with its consistency and streaks in the overview order | @F007 @AC-035 @FR-012 @US6-AS5 | passed | 00:00:00.1348382 |
| F002 | Details with a custom habit's identifier give "not in the catalog"(n: "01", actingUser: "the registered user `ac017.owner.01@example.com`", __pickleIndex: "53", exampleTags: []) | @F002 @AC-017 @FR-010 @FR-024 @US2-AS5 | passed | 00:00:00.1806099 |
| F005 | What can be recorded now is every Due and every Pending commitment or period, newest first(n: "06", schedule: "3 times per week", startDate: "2026-11-16", time: "`2026-11-25T00:00:00Z`", entries: "exactly one entry: 2026-11-23 to 2026-11-29, Due", __pickleIndex: "179", exampleTags: []) | @F005 @AC-045 @FR-011 @US5-AS3 | passed | 00:00:00.1045866 |
| F002 | Details of a habit that is not Published give the same refusal to every audience(n: "03", actingUser: "the anonymous visitor", habit: "an unknown identifier", __pickleIndex: "46", exampleTags: []) | @F002 @AC-016 @FR-010 @US2-AS4 | passed | 00:00:00.1875428 |
| F004 | A Reduce goal with an amount has 1 time per period(n: "04", settings: "Reduce, yes/no, 3 times per week", result: "creating succeeds", __pickleIndex: "63", exampleTags: []) | @F004 @AC-012 @FR-004 @FR-006 | passed | 00:00:00.1846555 |
| F008 | The pause checks come in their order(n: "06", days: "from 2026-11-17 until 2026-11-18", reason: "`x` repeated 200 times", result: "\"paused\" with the first day 2026-11-17 and the l"···, __pickleIndex: "55", exampleTags: []) | @F008 @AC-028 @FR-006 | passed | 00:00:00.0997143 |
| F002 | For custom habits the acting user and ownership come first, the name check last(n: "01", actingUser: "the anonymous visitor", action: "creates a custom habit with the name `\"   \"`", result: "\"You are not signed in.\"", __pickleIndex: "226", exampleTags: []) | @F002 @AC-057 @FR-005 @FR-016 @US4-AS11 | passed | 00:00:00.1786072 |
| F004 | Values that do not belong to the chosen measurement or schedule are neither refused nor stored(n: "03", submitted: "Build, yes/no with the count unit `\"   \"`, fixed"···, stored: "yes/no, no amount and no unit", targetText: "\"daily\"", __pickleIndex: "68", exampleTags: []) | @F004 @AC-013 @FR-002 @FR-006 | passed | 00:00:00.1943727 |
| F008 | The record checks for a pause and an excusal come after the date check, the pause first(n: "01", date: "2026-11-16", result: "\"This goal is paused on this date.\"", __pickleIndex: "38", exampleTags: []) | @F008 @AC-022 @FR-005 @FR-009 | passed | 00:00:00.0995899 |
| F004 | Demo loading gives each created demo account its demo goals | @F004 @AC-064 @FR-040 @US9-AS1 | passed | 00:00:00.5742732 |
| F007 | Reduce results count like Build results(n: "01", settings: "Reduce, count 1 `sweets`, 1 time per day", nov1: "0", nov2: "3", __pickleIndex: "9", exampleTags: []) | @F007 @AC-006 @FR-001 @US1-AS5 | passed | 00:00:00.1072615 |
| F007 | A per-week or per-day result counts only from the end of its grace period(n: "04", settings: "Reduce, count 1 `sweets`, 1 time per day", created: "2026-11-01T08:00:00Z", start: "2026-11-01", records: "0 for 2026-11-01", read: "2026-11-03T23:59:59Z", consistency: "\"N/A\"", current: "\"0 days\"", first: "2026-11-01 Pending", __pickleIndex: "115", exampleTags: []) | @F007 @AC-062 @FR-001 @FR-003 @FR-008 | passed | 00:00:00.1038261 |
| F009 | A time zone change before a new attempt begins updates its first version | @F009 @AC-083 @FR-005 @FR-021 | passed | 00:00:00.1371736 |
| F007 | demo4's Yoga goal reads its weeks by the weekday of the run(n: "02", run: "2026-11-22T10:00:00Z", consistency: "\"33% (1 of 3)\"", current: "\"1 week\"", longest: "\"1 week\"", __pickleIndex: "76", exampleTags: []) | @F007 @AC-044 @FR-030 @US8-AS3 | passed | 00:00:00.6288085 |
| F009 | Correcting an earlier attempt changes only that attempt's figures | @F009 @AC-057 @FR-014 @FR-025 @US3-AS10 | passed | 00:00:00.1677237 |
| F005 | A Reduce commitment or period with no record is Missed, and Met only on an explicit No or an amount within the limit(n: "05", settings: "count 0 `sweets`, fixed days on all seven days", records: "nothing", state: "Missed, no record", __pickleIndex: "97", exampleTags: []) | @F005 @AC-022 @FR-013 @US2-AS12 | passed | 00:00:00.1039168 |
| F004 | The calendar range has 1 to 366 days(n: "01", from: "2026-11-24", to: "2026-11-18", result: "\"Choose a range of 1 to 366 days.\"", __pickleIndex: "172", exampleTags: []) | @F004 @AC-043 @FR-013 @US4-AS7 | passed | 00:00:00.0969762 |
| F004 | Registration keeps a named browser time zone, and otherwise gives the default(n: "09", browserTimeZone: "the browser time zone `+02:00`", timeZone: "`UTC`", __pickleIndex: "230", exampleTags: []) | @F004 @AC-070 @FR-019 @FR-024 @FR-025 @US10-AS1 @US10-AS2 | passed | 00:00:00.0897537 |
| F005 | A Reduce commitment or period with no record is Missed, and Met only on an explicit No or an amount within the limit(n: "06", settings: "yes/no, fixed days on all seven days", records: "No for 2026-11-18", state: "Met", __pickleIndex: "98", exampleTags: []) | @F005 @AC-022 @FR-013 @US2-AS12 | passed | 00:00:00.1028804 |
| F004 | A habit that is not a Published catalog habit is refused as a catalog habit(n: "04", action: "starts a new goal from", habit: "an identifier that the test creates and that belon"···, __pickleIndex: "75", exampleTags: []) | @F004 @AC-014 @FR-008 @US1-AS8 | passed | 00:00:00.1732615 |
| F002 | An unknown identifier does not exist for the administrator(n: "03", action: "publishes", __pickleIndex: "102", exampleTags: []) | @F002 @AC-032 @FR-013 @US3-AS12 | passed | 00:00:00.0857956 |
| F004 | "Today" is the date in the user's own time zone(n: "03", timeZone: "`America/New_York`", time: "`2026-11-17T03:00:00Z`", startDate: "2026-11-16", result: "creating succeeds", __pickleIndex: "178", exampleTags: []) | @F004 @AC-044 @FR-006 @FR-007 @FR-012 @US4-AS8 | passed | 00:00:00.0969221 |
| F004 | Use cases check the acting user, the role, the identifier and the fields, in this order(n: "03", actingUser: "`f4.ac035.user.03@example.com`", action: "reads the evaluation calendar from 2026-11-24 to 2"···, message: "\"This goal does not exist.\"", __pickleIndex: "149", exampleTags: []) | @F004 @AC-035 @FR-023 | passed | 00:00:00.1581744 |
| F002 | Only the 24 habit icons are accepted(n: "09", icon: "`dumbbell`", result: "success", __pickleIndex: "172", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0887696 |
| F005 | A final per-day yes/no period counts its Yes records(n: "04", settings: "Build, yes/no, 2 times per day", records: "Yes for 2026-11-18 and Yes for 2026-11-18", state: "Met", progress: "progress 2 of 2 times", __pickleIndex: "82", exampleTags: []) | @F005 @AC-020 @FR-014 @US2-AS10 | passed | 00:00:00.1111529 |
| F004 | Unpublishing a habit that goals use needs confirmation and gives only the number of goals(n: "03", goals: "`f4.ac057.a.03@example.com` created two goals and "···, count: "3", text: "\"3 goals use this habit.\"", __pickleIndex: "204", exampleTags: []) | @F004 @AC-057 @FR-033 @US7-AS1 @US7-AS3 @US7-AS5 | passed | 00:00:00.2606159 |
| F009 | Ending removes a version that took effect on the ending date or in the week in progress(n: "01", goal: "`Meditation, 10 min daily`", changeTime: "2026-11-15T10:00:00Z", changed: "Build, duration 20 minutes, fixed days on all seve"···, from: "2026-11-16", endTime: "2026-11-16T10:00:00Z", ending: "2026-11-16", settings: "Build, duration 10 minutes, fixed days on all seve"···, start: "2026-11-17", __pickleIndex: "78", exampleTags: []) | @F009 @AC-038 @FR-004 @FR-009 @FR-011 | passed | 00:00:00.1182623 |
| F007 | Every streak carries the unit of its goal, singular for 1(n: "09", settings: "Build, yes/no, fixed days on all seven days", created: "2026-11-01T08:00:00Z", start: "2026-11-01", yes: "no date", read: "2026-11-06T10:00:00Z", streak: "\"0 commitments\"", number: "0", unit: "\"commitments\"", __pickleIndex: "31", exampleTags: []) | @F007 @AC-014 @FR-004 @US2-AS6 | passed | 00:00:00.0927443 |
| F004 | A per-week goal tells when its first week starts(n: "03", startDate: "2026-11-18", time: "`2026-11-23T00:00:00Z`", list: "no first week starts, no start date and no next co"···, __pickleIndex: "162", exampleTags: []) | @F004 @AC-039 @FR-014 @FR-016 @US4-AS4 | passed | 00:00:00.0998178 |
| F004 | A custom habit is looked up only among the acting user's custom habits(n: "03", action: "starts a new goal from", habit: "the identifier of `A4.033 03 Reading`", __pickleIndex: "143", exampleTags: []) | @F004 @AC-033 @FR-008 @US3-AS5 | passed | 00:00:00.2481916 |
| F002 | A catalog habit's identifier and a deleted custom habit do not exist as custom habits(n: "05", action: "deletes a custom habit with the identifier of `A05"···, __pickleIndex: "235", exampleTags: []) | @F002 @AC-058 @FR-022 | passed | 00:00:00.1801152 |
| F004 | Each field refusal of goal creation, with its message(n: "22", settings: "Reduce, count 2 `cups`, 2 times per day", message: "\"A Reduce goal with an amount has 1 time per peri"···, __pickleIndex: "29", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1762251 |
| F009 | A goal whose new attempt has not begun can be ended | @F009 @AC-042 @FR-007 @FR-014 @FR-015 | passed | 00:00:00.1417769 |
| F004 | A habit's details give the user's goal count and their goals on it, in name order | @F004 @AC-054 @FR-031 @US6-AS3 | passed | 00:00:00.2115668 |
| F004 | Each field refusal of goal creation, with its message(n: "19", settings: "Build, yes/no, 0 times per week", message: "\"Enter a number of times from 1 to 20.\"", __pickleIndex: "26", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1876446 |
| F009 | A new attempt with a value that goal creation refuses is refused with its message(n: "05", settings: "Build, duration 1000 minutes, fixed days on all se"···, date: "2026-11-18", message: "\"Enter a whole number from 1 to 999.\"", __pickleIndex: "110", exampleTags: []) | @F009 @AC-053 @FR-012 @US3-AS6 | passed | 00:00:00.1316525 |
| F008 | A pause of several months is allowed and leaves the streak before it unchanged | @F008 @AC-088 @FR-006 @FR-014 | passed | 00:00:00.1234697 |
| F009 | The next boundary just before and just after midnight and a week's end(n: "01", goal: "`Reading, 15 min daily`", time: "2026-11-11T23:59:59Z", settings: "Build, duration 20 minutes, fixed days on all seve"···, from: "2026-11-12", __pickleIndex: "11", exampleTags: []) | @F009 @AC-009 @FR-002 | passed | 00:00:00.1009741 |
| F002 | Custom habits never appear in browsing, for any audience(n: "01", actingUser: "the registered user `ac006.owner.01@example.com`", __pickleIndex: "14", exampleTags: []) | @F002 @AC-006 @FR-024 @US1-AS6 | passed | 00:00:00.2618228 |
| F002 | Only the 24 habit icons are accepted(n: "22", icon: "`sprout`", result: "success", __pickleIndex: "185", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0840347 |
| F001 | Administrator creation without an email or a password configures nothing(email: "\"   \"", password: "\"curator2026\"", __pickleIndex: "67", exampleTags: []) | @F001 @AC-043 @FR-014 @US4-AS4 @US4-AS5 | passed | 00:00:00.0023052 |
| F009 | A new attempt with a value that goal creation refuses is refused with its message(n: "03", settings: "Build, yes/no with the amount 5, fixed days on all"···, date: "2026-11-18", message: "\"A yes/no goal has no amount or unit.\"", __pickleIndex: "108", exampleTags: []) | @F009 @AC-053 @FR-012 @US3-AS6 | passed | 00:00:00.1365924 |
| F009 | The day after the ending date and a date 365 days ahead are accepted(n: "01", time: "2026-11-18T08:00:00Z", date: "2027-11-18", __pickleIndex: "103", exampleTags: []) | @F009 @AC-052 @FR-012 @US3-AS6 | passed | 00:00:00.1349617 |
| F005 | Another registered user gets "This goal does not exist." from every use case of this slice(n: "08", useCase: "record", goal: "a goal identifier that belongs to no goal", __pickleIndex: "190", exampleTags: []) | @F005 @AC-047 @FR-017 @FR-018 @US6-AS1 | passed | 00:00:00.1979475 |
| F004 | Each field refusal of goal creation, with its message(n: "21", settings: "Build, yes/no, 3 times with no period", message: "\"Choose per day or per week.\"", __pickleIndex: "28", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1732943 |
| F001 | Five failed sign-ins in a row block however far apart they are | @F001 @AC-021 @FR-008 | passed | 00:00:00.2698536 |
| F009 | A settings change and a time zone change merge into the one later version(n: "02", first: "changed the amount to 20 minutes", second: "changes the account's time zone to `Europe/Kyiv`", __pickleIndex: "50", exampleTags: []) | @F009 @AC-018 @FR-002 @US1-AS13 | passed | 00:00:00.1117491 |
| F004 | Values that do not belong to the chosen measurement or schedule are neither refused nor stored(n: "02", submitted: "Build, duration 30 minutes with the count unit `pa"···, stored: "duration 30 minutes, no count unit", targetText: "\"30 min, 3 times a week\"", __pickleIndex: "67", exampleTags: []) | @F004 @AC-013 @FR-002 @FR-006 | passed | 00:00:00.1891247 |
| F001 | The block ends exactly 5 minutes after the fifth failure | @F001 @AC-016 @FR-008 @US2-AS5 | passed | 00:00:00.3194573 |
| F002 | A custom habit is not a catalog habit for the administrator(n: "02", action: "edits, with the name `A033 02 Taken over`, the cat"···, __pickleIndex: "105", exampleTags: []) | @F002 @AC-033 @FR-013 @FR-024 @US3-AS13 | passed | 00:00:00.1668276 |
| F009 | A settings change has no time of making of its own | @F009 @AC-022 @FR-026 | passed | 00:00:00.1238583 |
| F002 | The category filter counts only Published catalog habits(n: "01", actingUser: "the anonymous visitor", __pickleIndex: "20", exampleTags: []) | @F002 @AC-009 @FR-002 @FR-009 @FR-024 @US1-AS9 | passed | 00:00:00.4058055 |
| F008 | A pause cannot share a date with another pause of the goal, but may touch it(n: "01", first: "2026-11-21", last: "2026-11-24", result: "\"This goal already has a pause on these dates.\"", __pickleIndex: "43", exampleTags: []) | @F008 @AC-026 @FR-006 @US2-AS4 | passed | 00:00:00.0940895 |
| F007 | Every streak carries the unit of its goal, singular for 1(n: "08", settings: "Build, yes/no, fixed days on all seven days", created: "2026-11-01T08:00:00Z", start: "2026-11-01", yes: "2026-11-02 and 2026-11-03", read: "2026-11-06T10:00:00Z", streak: "\"2 commitments\"", number: "2", unit: "\"commitments\"", __pickleIndex: "30", exampleTags: []) | @F007 @AC-014 @FR-004 @US2-AS6 | passed | 00:00:00.1008399 |
| F004 | A second change replaces a version not yet begun, and follows a version already in effect(n: "01", schedule: "3 times per week", startDate: "2026-11-16", from: "2026-11-16", to: "2026-11-29", versions: "the time zone `Europe/Kyiv` from 2026-11-16 and a "···, entries: "2026-11-16 to 2026-11-22 from `2026-11-15T22:00:00"···, __pickleIndex: "268", exampleTags: []) | @F004 @AC-081 @FR-026 @US10-AS10 | passed | 00:00:00.1139631 |
| F009 | A change of measurement or of Build and Reduce keeps each date's own target(n: "01", settings: "Build, count 10 `pages`, fixed days on all seven d"···, __pickleIndex: "52", exampleTags: []) | @F009 @AC-020 @FR-001 @FR-005 | passed | 00:00:00.1162803 |
| F002 | A custom habit is not a catalog habit for the administrator(n: "03", action: "publishes", __pickleIndex: "106", exampleTags: []) | @F002 @AC-033 @FR-013 @FR-024 @US3-AS13 | passed | 00:00:00.1694703 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "12", settings: "Reduce, duration 30 minutes, 1 time per day", records: "20 and 10 for 2026-11-18", state: "Met", progress: "progress total 30 of at most 30", __pickleIndex: "248", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1044928 |
| F008 | A goal without excusals or pauses keeps slice 6's figures and is counted | @F008 @AC-075 @FR-023 | passed | 00:00:00.1519770 |
| F002 | The administrator reads a Draft with all its fields and its state | @F002 @AC-042 @FR-001 @FR-012 | passed | 00:00:00.0901951 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "09", second: "Build, duration 0 minutes, 1 time per day", result: "\"Enter a whole number from 1 to 999.\"", __pickleIndex: "124", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0949546 |
| F008 | A reason has at most 200 characters(n: "01", reason: "`x` repeated 200 times", result: "\"excused\"", entry: "Excused, reason `x` repeated 200 times", __pickleIndex: "28", exampleTags: []) | @F008 @AC-016 @FR-001 @FR-002 @US1-AS11 | passed | 00:00:00.1059062 |
| F002 | Field checks refuse a custom habit with the same messages(n: "03", name: "`Long text`", description: "a text of 501 characters", category: "Body", intent: "Build", icon: "`droplet`", result: "\"The description can have at most 500 characters."···, __pickleIndex: "221", exampleTags: []) | @F002 @AC-056 @FR-005 @US4-AS10 | passed | 00:00:00.0812955 |
| F001 | Administrator creation matches the email whatever its case and spaces | @F001 @AC-054 @FR-003 @FR-014 | passed | 00:00:00.0980918 |
| F009 | Reading one earlier attempt gives its History and recent results | @F009 @AC-058 @FR-014 @FR-022 @US3-AS11 | passed | 00:00:00.1632443 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "23", settings: "Reduce, duration 30 minutes, fixed days on all sev"···, records: "29 for 2026-11-18", state: "Met", progress: "progress 29 of 30", __pickleIndex: "259", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1049611 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "20", settings: "Build, count 5 `pages`, 2 times per day", records: "6 and 6 for 2026-11-18", state: "Met", progress: "progress 2 of 2 times", __pickleIndex: "256", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1047656 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "14", second: "Reduce, duration 1000 hours, 1 time per day", result: "\"Enter a whole number from 0 to 999.\"", __pickleIndex: "129", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0917777 |
| F002 | Only the 24 habit icons are accepted(n: "12", icon: "`brain`", result: "success", __pickleIndex: "175", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0921003 |
| F005 | A final per-day Reduce count period is Met when its total is within the limit(n: "03", records: "0 for 2026-11-18", state: "Met", progress: "progress total 0 of at most 1", __pickleIndex: "77", exampleTags: []) | @F005 @AC-019 @FR-014 @US2-AS9 | passed | 00:00:00.0987681 |
| F008 | Excusing just before, at and just after the end of the grace period(n: "03", time: "2026-11-14T00:00:01Z", result: "\"This commitment is final and can no longer be ex"···, state: "Missed", __pickleIndex: "12", exampleTags: []) | @F008 @AC-007 @FR-002 | passed | 00:00:00.0987715 |
| F007 | The overview gives the progress of each Due entry | @F007 @AC-031 @FR-011 @US5-AS3 | passed | 00:00:00.1278640 |
| F005 | An ended commitment or period stays Pending during its grace period, even when its records reach the target(n: "01", settings: "duration 20 minutes, fixed days on all seven days", value: "20", time: "`2026-11-19T00:00:00Z`", entry: "Pending, grace ends `2026-11-21T00:00:00Z`, progre"···, __pickleIndex: "86", exampleTags: []) | @F005 @AC-021 @FR-012 @US2-AS11 | passed | 00:00:00.1035428 |
| F005 | The history's range has 1 to 366 days and is checked after the goal(n: "04", actor: "`f5.ac043.owner.<n>@example.com`", first: "2026-11-19", last: "2026-11-18", result: "the result is \"Choose a range of 1 to 366 days.\"", __pickleIndex: "164", exampleTags: []) | @F005 @AC-043 @FR-009 @FR-018 @US5-AS4 | passed | 00:00:00.1776383 |
| F009 | Only an ended goal can start a new attempt(n: "02", action: "reads the starting values of a new attempt", __pickleIndex: "122", exampleTags: []) | @F009 @AC-054 @FR-011 @FR-012 @US3-AS7 | passed | 00:00:00.1074461 |
| F009 | A change cannot switch the schedule kind(n: "01", goal: "`Reading, 15 min daily`", settings: "Build, duration 15 minutes, 5 times per week", current: "Build, duration 15 minutes, fixed days on all seve"···, __pickleIndex: "16", exampleTags: []) | @F009 @AC-010 @FR-001 @FR-003 @US1-AS8 | passed | 00:00:00.1006806 |
| F007 | A per-day goal of 2 times has one bar per day with the day's progress against 2 | @F007 @AC-065 @FR-006 | passed | 00:00:00.1539960 |
| F002 | Browsing by category returns only that category | @F002 @AC-003 @FR-009 @US1-AS3 | passed | 00:00:00.0884863 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "04", settings: "Build, count 5 `pages`, 2 times per day", records: "5 and 5 for 2026-11-18", state: "Met", progress: "progress 2 of 2 times", __pickleIndex: "240", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1044102 |
| F002 | Search matches part of the name, trimmed and ignoring case(n: "05", search: "`\"\"`", morning: "contains", evening: "contains", __pickleIndex: "12", exampleTags: []) | @F002 @AC-005 @FR-009 @US1-AS5 | passed | 00:00:00.0955276 |
| F002 | Custom-habit names and descriptions are trimmed before they are checked and stored(n: "01", name: "`\"   Cold shower   \"`", description: "`\"  In the morning.  \"`", storedName: "`Cold shower`", storedDescription: "the description \"In the morning.\"", __pickleIndex: "256", exampleTags: []) | @F002 @AC-073 @FR-004 @FR-005 | passed | 00:00:00.0931035 |
| F004 | Goal creation gives the first refusal in FR-006 order(n: "03", goal: "on `A4.008 03 Reading` with no Build or Reduce, no"···, message: "\"Choose Build or Reduce.\"", __pickleIndex: "32", exampleTags: []) | @F004 @AC-008 @FR-006 @FR-023 | passed | 00:00:00.1964623 |
| F005 | A final per-day yes/no period counts its Yes records(n: "06", settings: "Build, yes/no, 2 times per day", records: "Yes for 2026-11-18 and No for 2026-11-18", state: "Failed", progress: "progress 1 of 2 times", __pickleIndex: "84", exampleTags: []) | @F005 @AC-020 @FR-014 @US2-AS10 | passed | 00:00:00.1204645 |
| F004 | Reading a goal gives the version of its current date and the one later version(n: "03", schedule: "fixed days Monday, Wednesday and Friday", startDate: "2026-11-16", time: "`2026-11-19T05:00:00Z`", versions: "the time zone `America/New_York` from 2026-11-19 a"···, __pickleIndex: "245", exampleTags: []) | @F004 @AC-073 @FR-016 @FR-026 @US10-AS6 | passed | 00:00:00.1018818 |
| F009 | The name is trimmed, an empty name is none, and a name changes at once with the settings(n: "04", settings: "Build, duration 15 minutes, fixed days on all seve"···, given: "two spaces, `x` repeated 60 times, two spaces", result: "\"settings changed\" with no date", name: "`x` repeated 60 times", __pickleIndex: "46", exampleTags: []) | @F009 @AC-016 @FR-003 @FR-004 | passed | 00:00:00.0866613 |
| F002 | The anonymous visitor cannot manage the catalog(n: "04", action: "edits `A031 04 Published` to the name `A031 04 Ren"···, __pickleIndex: "97", exampleTags: []) | @F002 @AC-031 @FR-014 @US3-AS11 | passed | 00:00:00.0939461 |
| F002 | The text and kind of a suggested starting goal follow fixed rules(n: "15", fields: "Build, yes/no, fixed days Monday, Tuesday, Wednesd"···, text: "\"6 days a week\"", kind: "\"Yes/no · fixed days Mon–Wed, Fri–Sun\"", __pickleIndex: "42", exampleTags: []) | @F002 @AC-015 @FR-017 @US2-AS3 | passed | 00:00:00.0860786 |
| F005 | A note given with a record is trimmed | @F005 @AC-011 @FR-007 @US1-AS8 | passed | 00:00:00.1103932 |
| F004 | Use cases check the acting user, the role, the identifier and the fields, in this order(n: "01", actingUser: "the anonymous visitor", action: "reads the evaluation calendar from 2026-11-24 to 2"···, message: "\"You are not signed in.\"", __pickleIndex: "147", exampleTags: []) | @F004 @AC-035 @FR-023 | passed | 00:00:00.1666907 |
| F008 | A commitment whose excusal is removed is evaluated as if it had never been excused | @F008 @AC-020 @FR-004 @FR-024 | passed | 00:00:00.1097643 |
| F001 | A password of only spaces creates no account | @F001 @AC-044 @FR-014 @US4-AS5 | passed | 00:00:00.0907529 |
| F001 | Administrator creation without an email or a password configures nothing(email: "\"sixth.admin@example.com\"", password: "\"\"", __pickleIndex: "69", exampleTags: []) | @F001 @AC-043 @FR-014 @US4-AS4 @US4-AS5 | passed | 00:00:00.0036970 |
| F004 | A named time zone is kept as given, and the same time zone changes nothing(n: "02", value: "`Europe/Kiev`", later: "a later version `Europe/Kiev` from 2026-11-19", __pickleIndex: "258", exampleTags: []) | @F004 @AC-075 @FR-024 @FR-026 | passed | 00:00:00.0995965 |
| F008 | For a goal that has not started, a pause is current or past by the account's today(n: "01", time: "2026-11-16T10:00:00Z", kind: "current", __pickleIndex: "145", exampleTags: []) | @F008 @AC-086 @FR-012 | passed | 00:00:00.0958963 |
| F007 | A per-week or per-day result counts only from the end of its grace period(n: "06", settings: "Reduce, count 1 `sweets`, 1 time per day", created: "2026-11-01T08:00:00Z", start: "2026-11-01", records: "2 for 2026-11-01", read: "2026-11-04T00:00:00Z", consistency: "\"0% (0 of 1)\"", current: "\"0 days\"", first: "2026-11-01 Failed", __pickleIndex: "117", exampleTags: []) | @F007 @AC-062 @FR-001 @FR-003 @FR-008 | passed | 00:00:00.1127535 |
| F001 | Demo loading with a password that breaks the password rule creates no account(demoPassword: "\"exampl1\"", whyItBreaksTheRule: "7 characters, with a digit", __pickleIndex: "88", exampleTags: []) | @F001 @AC-056 @FR-002 @FR-016 @US7-AS4 | passed | 00:00:00.6960805 |
| F008 | The pause checks come in their order(n: "04", days: "from 2026-11-24 until 2026-11-30", reason: "`x` repeated 201 times", result: "\"This goal already has a pause on these dates.\"", __pickleIndex: "53", exampleTags: []) | @F008 @AC-028 @FR-006 | passed | 00:00:00.1016301 |
| F009 | A goal ended on its start date has no commitment | @F009 @AC-036 @FR-007 @FR-008 | passed | 00:00:00.1072567 |
| F009 | A start date in the past, on or before the ending date, or more than a year ahead is refused(n: "02", time: "2026-11-18T08:00:00Z", date: "the start date 2026-11-17", message: "\"The start date cannot be in the past.\"", __pickleIndex: "97", exampleTags: []) | @F009 @AC-051 @FR-012 @US3-AS6 | passed | 00:00:00.1329527 |
| F005 | Recording again for a commitment replaces its one record | @F005 @AC-002 @FR-003 @US1-AS2 | passed | 00:00:00.1429670 |
| F005 | A final Build duration commitment is Met at or above its target and Failed below it(n: "03", duration: "duration 20 minutes", value: "21", state: "Met", progress: "progress 21 of 20 minutes", __pickleIndex: "50", exampleTags: []) | @F005 @AC-014 @FR-004 @FR-014 @US2-AS4 | passed | 00:00:00.1152082 |
| F009 | A new attempt with a value that goal creation refuses is refused with its message(n: "12", settings: "Build, duration 10 minutes, 21 times per day", date: "2026-11-18", message: "\"Enter a number of times from 1 to 20.\"", __pickleIndex: "117", exampleTags: []) | @F009 @AC-053 @FR-012 @US3-AS6 | passed | 00:00:00.1273761 |
| F008 | A pause cannot start before today | @F008 @AC-024 @FR-006 @US2-AS2 | passed | 00:00:00.0903328 |
| F002 | The text and kind of a suggested starting goal follow fixed rules(n: "02", fields: "Reduce, duration 2 hours, 1 time per day", text: "\"at most 2 h a day\"", kind: "\"Duration · flexible\"", __pickleIndex: "29", exampleTags: []) | @F002 @AC-015 @FR-017 @US2-AS3 | passed | 00:00:00.0925013 |
| F004 | An account name has at most 60 characters | @F004 @AC-085 @FR-028 @US11-AS2 | passed | 00:00:00.1746449 |
| F002 | Custom habits never appear in browsing, for any audience(n: "04", actingUser: "the anonymous visitor", __pickleIndex: "17", exampleTags: []) | @F002 @AC-006 @FR-024 @US1-AS6 | passed | 00:00:00.2532653 |
| F004 | Registration keeps a named browser time zone, and otherwise gives the default(n: "11", browserTimeZone: "the browser time zone `\"\"`", timeZone: "`UTC`", __pickleIndex: "232", exampleTags: []) | @F004 @AC-070 @FR-019 @FR-024 @FR-025 @US10-AS1 @US10-AS2 | passed | 00:00:00.0946468 |
| F002 | The anonymous visitor has no access to custom habits(n: "02", action: "reads `Secret` by its identifier", __pickleIndex: "215", exampleTags: []) | @F002 @AC-055 @FR-023 @US4-AS9 | passed | 00:00:00.0841427 |
| F004 | Goal creation gives the first refusal in FR-006 order(n: "12", goal: "on `A4.008 12 Reading` with Build, yes/no, fixed d"···, message: "\"Choose a start date.\"", __pickleIndex: "41", exampleTags: []) | @F004 @AC-008 @FR-006 @FR-023 | passed | 00:00:00.1825333 |
| F007 | A commitment-based duration goal has one bar per commitment, the last 14 | @F007 @AC-023 @FR-006 @US4-AS3 | passed | 00:00:00.1477418 |
| F009 | A goal ended before its start date keeps its first version | @F009 @AC-035 @FR-005 @FR-007 @FR-008 @FR-009 @FR-011 @US2-AS12 | passed | 00:00:00.1124088 |
| F002 | Browsing orders habits by name, ignoring case | @F002 @AC-002 @FR-004 @FR-008 @US1-AS2 | passed | 00:00:00.0866907 |
| F004 | An administrator gets no goal use case(n: "01", action: "starts a new goal from `A4.031 01 Reading`", __pickleIndex: "129", exampleTags: []) | @F004 @AC-031 @FR-021 @US3-AS3 | passed | 00:00:00.1834991 |
| F008 | An administrator cannot use any use case of this slice(n: "01", action: "excuses 2026-11-18 without a reason", __pickleIndex: "114", exampleTags: []) | @F008 @AC-073 @FR-022 @US5-AS2 | passed | 00:00:00.1924268 |
| F008 | Consistency leaves Excused and Paused results out | @F008 @AC-053 @FR-013 @US3-AS1 | passed | 00:00:00.1292666 |
| F002 | Suggested starting goals are checked in list order, and each by its first failing field(n: "02", goals: "(1) Build, yes/no, 1 time per day (marked); (2) Bu"···, result: "\"Choose how it is measured.\"", position: "2", __pickleIndex: "155", exampleTags: []) | @F002 @AC-041 @FR-007 | passed | 00:00:00.0910480 |
| F005 | The demo Yoga goal's weeks when R is a Sunday or a Tuesday(n: "01", runTime: "`2026-11-22T10:00:00Z`", r: "Sunday 2026-11-22", startDate: "2026-10-25", lastDate: "2026-11-22", entries: "4 entries: 2026-10-26 to 2026-11-01, Missed, no re"···, __pickleIndex: "271", exampleTags: []) | @F005 @AC-068 @FR-030 @US7-AS2 | passed | 00:00:00.5308513 |
| F008 | The pauses of a goal are listed with the latest first day first | @F008 @AC-052 @FR-012 @US2-AS13 | passed | 00:00:00.1404424 |
| F004 | A custom habit is looked up only among the acting user's custom habits(n: "01", action: "starts a new goal from", habit: "`f4.ac033.b.01@example.com`'s custom habit `Cold s"···, __pickleIndex: "141", exampleTags: []) | @F004 @AC-033 @FR-008 @US3-AS5 | passed | 00:00:00.2703630 |
| F009 | A new attempt keeps the goal's identifier, habit and own name | @F009 @AC-065 @FR-004 @FR-012 | passed | 00:00:00.1008783 |
| F001 | Registration refuses an email that is not valid(email: "\"ana@\"", whyItIsNotValid: "no domain", __pickleIndex: "8", exampleTags: []) | @F001 @AC-004 @FR-003 @US1-AS5 | passed | 00:00:00.0011869 |
| F005 | The anonymous visitor gets "You are not signed in." from every use case of this slice(n: "04", useCase: "save note", __pickleIndex: "204", exampleTags: []) | @F005 @AC-050 @FR-018 @US6-AS4 | passed | 00:00:00.1145731 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "09", settings: "Build, duration 30 minutes, fixed days on all seve"···, targetText: "\"30 min daily\"", __pickleIndex: "95", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.0921323 |
| F005 | The evaluation calendar still gives no state | @F005 @AC-063 @FR-019 | passed | 00:00:00.1173950 |
| F004 | Goal creation gives the first refusal in FR-006 order(n: "06", goal: "on `A4.008 06 Reading` with Build, count 20 with n"···, message: "\"Enter a unit, for example pages.\"", __pickleIndex: "35", exampleTags: []) | @F004 @AC-008 @FR-006 @FR-023 | passed | 00:00:00.1672854 |
| F009 | A catalog habit used only by an ended goal is not unpublished without confirmation | @F009 @AC-106 @FR-020 | passed | 00:00:00.2177034 |
| F004 | Values that do not belong to the chosen measurement or schedule are neither refused nor stored(n: "04", submitted: "Build, yes/no, fixed days Monday and Wednesday, wi"···, stored: "fixed days Monday and Wednesday, no number of time"···, targetText: "\"2 days a week\"", __pickleIndex: "69", exampleTags: []) | @F004 @AC-013 @FR-002 @FR-006 | passed | 00:00:00.1729023 |
| F002 | The anonymous visitor cannot manage the catalog(n: "06", action: "unpublishes `A031 06 Published`", __pickleIndex: "99", exampleTags: []) | @F002 @AC-031 @FR-014 @US3-AS11 | passed | 00:00:00.0893633 |
| F001 | An administrator reads their own account details | @F001 @AC-028 @FR-009 @FR-012 @FR-015 @US3-AS3 | passed | 00:00:00.1001133 |
| F005 | The anonymous visitor gets "You are not signed in." from every use case of this slice(n: "07", useCase: "recent notes", __pickleIndex: "207", exampleTags: []) | @F005 @AC-050 @FR-018 @US6-AS4 | passed | 00:00:00.1290264 |
| F005 | Changing a record checks the record, the value and the note as recording does, and stores only what belongs to the measurement(n: "02", measurement: "count 5 `pages`", before: "5", change: "the record of 2026-11-18 to -1", result: "the result is \"Enter a whole number from 0 to 999"···, __pickleIndex: "226", exampleTags: []) | @F005 @AC-064 @FR-004 @FR-005 @FR-006 @FR-007 | passed | 00:00:00.1010828 |
| F009 | An anonymous visitor cannot use any use case of this slice(n: "03", action: "reads the starting values of a new attempt of the "···, __pickleIndex: "173", exampleTags: []) | @F009 @AC-086 @FR-023 @US5-AS3 | passed | 00:00:00.1510619 |
| F007 | A Pending result neither extends nor resets the streak until it is Met(n: "03", nov6: "none", read: "2026-11-08T23:59:59Z", current: "\"2 commitments\"", longest: "\"2 commitments\"", last: "2026-11-06 Pending", __pickleIndex: "21", exampleTags: []) | @F007 @AC-012 @FR-003 @US2-AS4 | passed | 00:00:00.1023135 |
| F007 | A latest Failed or Missed result gives a current streak of 0(n: "02", nov6: "none", __pickleIndex: "18", exampleTags: []) | @F007 @AC-011 @FR-003 @US2-AS3 | passed | 00:00:00.1159903 |
| F002 | The text and kind of a suggested starting goal follow fixed rules(n: "04", fields: "Build, yes/no, 1 time per week", text: "\"once a week\"", kind: "\"Yes/no · flexible\"", __pickleIndex: "31", exampleTags: []) | @F002 @AC-015 @FR-017 @US2-AS3 | passed | 00:00:00.0999927 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "15", settings: "Reduce, count 3 `sweets`, 1 time per week", records: "2 for 2026-11-16 and 2 for 2026-11-18", state: "Failed", progress: "progress total 4 of at most 3", __pickleIndex: "251", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1083042 |
| F008 | The demo figures of `demo6@example.com` hold on every weekday(n: "04", time: "2026-11-19T10:00:00Z", last: "2026-11-24", __pickleIndex: "131", exampleTags: []) | @F008 @AC-077 @FR-031 @US6-AS2 | passed | 00:00:00.6557260 |
| F002 | A catalog-habit name is taken in every state, ignoring case and spaces(n: "06", state: "Unpublished", action: "edits `A026 06 Other`", __pickleIndex: "69", exampleTags: []) | @F002 @AC-026 @FR-004 @FR-005 @US3-AS9 | passed | 00:00:00.0950233 |
| F004 | A per-week goal tells when its first week starts(n: "02", startDate: "2026-11-18", time: "`2026-11-22T23:59:59Z`", list: "first week starts 2026-11-23, no start date and no"···, __pickleIndex: "161", exampleTags: []) | @F004 @AC-039 @FR-014 @FR-016 @US4-AS4 | passed | 00:00:00.1071761 |
| F002 | Field checks refuse a custom habit with the same messages(n: "05", name: "`No intent`", description: "none", category: "Body", intent: "none", icon: "`droplet`", result: "\"Choose Build or Reduce.\"", __pickleIndex: "223", exampleTags: []) | @F002 @AC-056 @FR-005 @US4-AS10 | passed | 00:00:00.0826966 |
| F008 | For a goal that has not started, "today" is the account's today(n: "01", first: "2026-11-16", result: "\"paused\" with the first day 2026-11-16 and the l"···, __pickleIndex: "56", exampleTags: []) | @F008 @AC-029 @FR-006 | passed | 00:00:00.0969045 |
| F007 | demo5 has one result Missed this week on every weekday(n: "01", run: "2026-11-16T10:00:00Z", date: "2026-11-13", __pickleIndex: "92", exampleTags: []) | @F007 @AC-053 @FR-032 @FR-012 @US8-AS11 | passed | 00:00:00.5962037 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "12", second: "Reduce, count -1 `sweets`, 1 time per day", result: "\"Enter a whole number from 0 to 999.\"", __pickleIndex: "127", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0953775 |
| F005 | A change is a correction only from the instant its grace period ends(n: "03", before: "12 for 2026-11-18", time: "`2026-11-18T12:00:00Z`", action: "deletes the record of 2026-11-18", result: "deleting succeeds with the state Due, not a correc"···, __pickleIndex: "112", exampleTags: []) | @F005 @AC-027 @FR-006 | passed | 00:00:00.1068038 |
| F002 | Only the 24 habit icons are accepted(n: "27", icon: "`search`", result: "\"Choose an icon.\"", __pickleIndex: "190", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0821119 |
| F005 | A final Reduce count commitment is Met at or below its limit and Failed above it(n: "03", count: "count 2 `cups`", value: "2", state: "Met", __pickleIndex: "58", exampleTags: []) | @F005 @AC-015 @FR-014 @US2-AS5 | passed | 00:00:00.0978462 |
| F008 | A yes/no week whose commitments are all Excused is marked Excused | @F008 @AC-064 @FR-016 | passed | 00:00:00.1222247 |
| F009 | A new attempt with a value that goal creation refuses is refused with its message(n: "15", settings: "no Build or Reduce, duration 10 minutes, fixed day"···, date: "2026-11-16", message: "\"Choose Build or Reduce.\"", __pickleIndex: "120", exampleTags: []) | @F009 @AC-053 @FR-012 @US3-AS6 | passed | 00:00:00.1500736 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "22", second: "Build, duration 15 minutes, 3 times with no period", result: "\"Choose per day or per week.\"", __pickleIndex: "137", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0946270 |
| F005 | Deleting the only record of a commitment keeps its note(n: "02", time: "`2026-11-22T10:00:00Z`", result: "deleting succeeds with the state Missed, a correct"···, state: "Missed", __pickleIndex: "278", exampleTags: []) | @F005 @AC-070 @FR-007 @US4-AS8 | passed | 00:00:00.1116336 |
| F009 | A correction of an ended attempt's date changes its figures | @F009 @AC-026 @FR-010 @FR-025 @US2-AS4 | passed | 00:00:00.1470149 |
| F009 | A change applies from the next date and keeps the name until then | @F009 @AC-001 @FR-001 @FR-002 @FR-003 @FR-005 @US1-AS1 | passed | 00:00:00.1064477 |
| F005 | The demo Yoga goal's weeks when R is a Sunday or a Tuesday(n: "02", runTime: "`2026-11-24T10:00:00Z`", r: "Tuesday 2026-11-24", startDate: "2026-10-27", lastDate: "2026-11-29", entries: "4 entries: 2026-11-02 to 2026-11-08, Missed, no re"···, __pickleIndex: "272", exampleTags: []) | @F005 @AC-068 @FR-030 @US7-AS2 | passed | 00:00:00.5185613 |
| F005 | A final Build duration commitment is Met at or above its target and Failed below it(n: "05", duration: "duration 20 minutes", value: "0", state: "Failed", progress: "progress 0 of 20 minutes", __pickleIndex: "52", exampleTags: []) | @F005 @AC-014 @FR-004 @FR-014 @US2-AS4 | passed | 00:00:00.1000447 |
| F005 | A final per-week Build yes/no period is Met with at least N Yes records(n: "01", records: "Yes for 2026-11-16, Yes for 2026-11-18 and Yes for"···, state: "Met", progress: "progress 3 of 3 times", __pickleIndex: "66", exampleTags: []) | @F005 @AC-017 @FR-014 @US2-AS7 | passed | 00:00:00.1131934 |
| F001 | Demo loading without a demo password creates no account(demoPassword: "\"   \"", __pickleIndex: "86", exampleTags: []) | @F001 @AC-055 @FR-016 @US7-AS3 | passed | 00:00:00.3933135 |
| F004 | Registration keeps a named browser time zone, and otherwise gives the default(n: "12", browserTimeZone: "the browser time zone `Europe/Kiev`", timeZone: "`Europe/Kiev`", __pickleIndex: "233", exampleTags: []) | @F004 @AC-070 @FR-019 @FR-024 @FR-025 @US10-AS1 @US10-AS2 | passed | 00:00:00.0930431 |
| F004 | A goal on an Unpublished habit keeps working, and no new goal can use that habit(n: "01", actingUser: "`f4.ac060.owner.01@example.com`", action: "lists their goals", result: "the list contains \"A4.060 01 Reading, 15 min, 5 d"···, __pickleIndex: "208", exampleTags: []) | @F004 @AC-060 @FR-016 @FR-034 @US7-AS6 | passed | 00:00:00.2679215 |
| F001 | A blocked account still fails with the correct password 4 minutes 59 seconds after the fifth failure | @F001 @AC-015 @FR-007 @FR-008 @US2-AS4 | passed | 00:00:00.2675795 |
| F008 | An excused commitment stays Excused after its grace period would have ended(n: "02", time: "2026-12-01T00:00:00Z", __pickleIndex: "5", exampleTags: []) | @F008 @AC-004 @FR-003 @FR-017 @US1-AS3 | passed | 00:00:00.0963645 |
| F002 | Only the 24 habit icons are accepted(n: "11", icon: "`bike`", result: "success", __pickleIndex: "174", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0828116 |
| F005 | A note saved on its own replaces the note, and an empty one removes it(n: "04", note: "\"  New note.  \"", result: "the note \"New note.\"", __pickleIndex: "137", exampleTags: []) | @F005 @AC-036 @FR-007 @US4-AS2 | passed | 00:00:00.1094800 |
| F005 | A final Build duration commitment is Met at or above its target and Failed below it(n: "08", duration: "duration 1 in hours", value: "61", state: "Met", progress: "progress 61 of 60 minutes", __pickleIndex: "55", exampleTags: []) | @F005 @AC-014 @FR-004 @FR-014 @US2-AS4 | passed | 00:00:00.1034791 |
| F005 | A record identifier that is not a record of the goal named in the call does not exist(n: "04", action: "deletes a record identifier that belongs to no rec"···, __pickleIndex: "124", exampleTags: []) | @F005 @AC-032 @FR-005 @FR-017 @US3-AS7 | passed | 00:00:00.1039058 |
| F005 | A record identifier that is not a record of the goal named in the call does not exist(n: "01", action: "changes the second goal's record of 2026-11-18 to "···, __pickleIndex: "121", exampleTags: []) | @F005 @AC-032 @FR-005 @FR-017 @US3-AS7 | passed | 00:00:00.1973906 |
| F009 | Dates between two attempts belong to none(n: "03", date: "2026-11-22", __pickleIndex: "126", exampleTags: []) | @F009 @AC-055 @FR-010 @FR-011 @FR-013 @US3-AS8 | passed | 00:00:00.1257523 |
| F002 | For custom habits the acting user and ownership come first, the name check last(n: "04", actingUser: "the registered user `ac057.a.04@example.com`", action: "creates a custom habit with the name `taken` and n"···, result: "\"Choose a category.\"", __pickleIndex: "229", exampleTags: []) | @F002 @AC-057 @FR-005 @FR-016 @US4-AS11 | passed | 00:00:00.1665386 |
| F002 | Field checks refuse a catalog habit with a message per field(n: "01", name: "`\"   \"`", description: "none", category: "Body", intent: "Build", icon: "`book-open`", result: "\"Enter a name.\"", __pickleIndex: "70", exampleTags: []) | @F002 @AC-027 @FR-003 @FR-005 @US3-AS10 | passed | 00:00:00.0785964 |
| F004 | An administrator gets no goal use case(n: "06", action: "browses the catalog as `f4.ac031.admin.06@example."···, __pickleIndex: "134", exampleTags: []) | @F004 @AC-031 @FR-021 @US3-AS3 | passed | 00:00:00.1859316 |
| F004 | A habit that is not a Published catalog habit is refused as a catalog habit(n: "07", action: "creates a goal with Build, yes/no, fixed days Mond"···, habit: "the identifier of their custom habit `Cold shower`", __pickleIndex: "78", exampleTags: []) | @F004 @AC-014 @FR-008 @US1-AS8 | passed | 00:00:00.1793559 |
| F005 | A final per-week Build yes/no period is Met with at least N Yes records(n: "02", records: "Yes for 2026-11-16, Yes for 2026-11-18 and No for "···, state: "Failed", progress: "progress 2 of 3 times", __pickleIndex: "67", exampleTags: []) | @F005 @AC-017 @FR-014 @US2-AS7 | passed | 00:00:00.1120202 |
| F007 | demo4's Yoga goal reads its weeks by the weekday of the run(n: "04", run: "2026-11-16T10:00:00Z", consistency: "\"33% (1 of 3)\"", current: "\"0 weeks\"", longest: "\"1 week\"", __pickleIndex: "78", exampleTags: []) | @F007 @AC-044 @FR-030 @US8-AS3 | passed | 00:00:00.5792213 |
| F002 | Suggested starting goals are checked in list order, and each by its first failing field(n: "01", goals: "(1) no Build or Reduce, no measurement, no schedul"···, result: "\"Choose Build or Reduce.\"", position: "1", __pickleIndex: "154", exampleTags: []) | @F002 @AC-041 @FR-007 | passed | 00:00:00.0862180 |
| F004 | The start date is today or up to 365 days later(n: "01", startDate: "the start date 2026-11-18", result: "creating succeeds", __pickleIndex: "52", exampleTags: []) | @F004 @AC-010 @FR-006 @FR-012 | passed | 00:00:00.1694463 |
| F009 | An anonymous visitor cannot use any use case of this slice(n: "07", action: "reads the goal history", __pickleIndex: "177", exampleTags: []) | @F009 @AC-086 @FR-023 @US5-AS3 | passed | 00:00:00.1418297 |
| F005 | Another registered user gets "This goal does not exist." from every use case of this slice(n: "04", useCase: "save note", goal: "the goal of `f5.ac047.owner.<n>@example.com`", __pickleIndex: "186", exampleTags: []) | @F005 @AC-047 @FR-017 @FR-018 @US6-AS1 | passed | 00:00:00.1826999 |
| F001 | Demo loading decides per demo email, and a demo email registered earlier keeps its owner's password | @F001 @AC-060 @FR-003 @FR-016 | passed | 00:00:00.6665059 |
| F002 | A catalog habit's identifier and a deleted custom habit do not exist as custom habits(n: "06", action: "edits a custom habit with the identifier of `A058 "···, __pickleIndex: "236", exampleTags: []) | @F002 @AC-058 @FR-022 | passed | 00:00:00.1691883 |
| F004 | An account name is trimmed, and empty means no name(n: "01", name: "the name \"  Yuri  \"", result: "the name \"Yuri\"", __pickleIndex: "273", exampleTags: []) | @F004 @AC-084 @FR-019 @FR-028 @US11-AS1 | passed | 00:00:00.0926939 |
| F002 | Browsing returns only Published habits, with their card content, to every audience(n: "02", actingUser: "the registered user `ac001.user.02@example.com`", __pickleIndex: "1", exampleTags: []) | @F002 @AC-001 @FR-008 @US1-AS1 | passed | 00:00:00.1938907 |
| F009 | The demo figures of `demo7@example.com` hold on every weekday(n: "01", time: "2026-11-16T10:00:00Z", __pickleIndex: "181", exampleTags: []) | @F009 @AC-090 @FR-031 @US6-AS2 | passed | 00:00:00.7427566 |
| F004 | A value that is not a named time zone is refused and changes nothing(n: "01", value: "`Mars/Olympus`", __pickleIndex: "249", exampleTags: []) | @F004 @AC-074 @FR-024 @FR-026 @US10-AS7 | passed | 00:00:00.0998026 |
| F009 | An ended goal cannot be changed or paused(n: "02", action: "changes the settings of the goal to Build, duratio"···, __pickleIndex: "71", exampleTags: []) | @F009 @AC-032 @FR-003 @FR-010 @US2-AS9 | passed | 00:00:00.1375412 |
| F004 | Each goal follows a time zone change from its own next day or week(n: "02", schedule: "3 times per week", startDate: "2026-11-16", from: "2026-11-16", to: "2026-11-29", entries: "2026-11-16 to 2026-11-22 from `2026-11-15T22:00:00"···, __pickleIndex: "241", exampleTags: []) | @F004 @AC-072 @FR-026 @FR-027 @US10-AS5 | passed | 00:00:00.1003062 |
| F005 | A demo goal is left out when its catalog habit is not Published, and the results stay the same(n: "02", habits: "a Published `reading`, a Draft `Sugar` and a Draft"···, goals: "exactly one goal, on the catalog habit `reading`, "···, __pickleIndex: "218", exampleTags: []) | @F005 @AC-060 @FR-030 | passed | 00:00:00.5903782 |
| F002 | The text and kind of a suggested starting goal follow fixed rules(n: "14", fields: "Build, yes/no, fixed days Monday, Tuesday and Sund"···, text: "\"3 days a week\"", kind: "\"Yes/no · fixed days Mon, Tue, Sun\"", __pickleIndex: "41", exampleTags: []) | @F002 @AC-015 @FR-017 @US2-AS3 | passed | 00:00:00.0877354 |
| F005 | The first record of a Missed commitment that has a note: the note given is the note, no note keeps it(n: "03", action: "records 20 for 2026-11-18 with the note `\"   \"`", note: "no note", __pickleIndex: "281", exampleTags: []) | @F005 @AC-071 @FR-007 @US4-AS9 | passed | 00:00:00.1082439 |
| F005 | An ended commitment or period stays Pending during its grace period, even when its records reach the target(n: "05", settings: "duration 20 minutes, fixed days on all seven days", value: "12", time: "`2026-11-21T00:00:00Z`", entry: "Failed, no grace end, progress 12 of 20 minutes", __pickleIndex: "90", exampleTags: []) | @F005 @AC-021 @FR-012 @US2-AS11 | passed | 00:00:00.1085431 |
| F004 | Anonymous visitors and administrators get the catalog without goal information(n: "05", actingUser: "the anonymous visitor", action: "browses the catalog as the anonymous visitor with "···, result: "the result is \"You are not signed in.\"", __pickleIndex: "199", exampleTags: []) | @F004 @AC-055 @FR-032 @US6-AS4 | passed | 00:00:00.1700203 |
| F008 | Demo pause loading without a valid demo password creates nothing(n: "01", password: "with no demo password", result: "no demo password configured", __pickleIndex: "137", exampleTags: []) | @F008 @AC-080 @FR-031 @US6-AS4 | passed | 00:00:00.5183338 |
| F004 | A habit that changed between starting and creating is looked up again(n: "02", habit: "their custom habit `Cold shower`", change: "`f4.ac015.user.02@example.com` deleted their custo"···, message: "\"This custom habit does not exist.\"", __pickleIndex: "81", exampleTags: []) | @F004 @AC-015 @FR-008 @FR-034 | passed | 00:00:00.1873416 |
| F007 | demo5's dashboard on Wednesday 2026-11-18 | @F007 @AC-054 @FR-032 @FR-011 @FR-012 @US8-AS12 | passed | 00:00:00.6045537 |
| F009 | A start date in the past, on or before the ending date, or more than a year ahead is refused(n: "05", time: "2026-11-18T08:00:00Z", date: "the start date 2027-11-20", message: "\"Choose a start date within a year from today.\"", __pickleIndex: "100", exampleTags: []) | @F009 @AC-051 @FR-012 @US3-AS6 | passed | 00:00:00.1789986 |
| F004 | The Home greeting follows the time of day in the account's time zone(n: "04", time: "`2026-11-18T10:00:00Z` (12:00 in Kyiv)", greeting: "\"Good afternoon, Yuri\"", __pickleIndex: "281", exampleTags: []) | @F004 @AC-086 @FR-029 @US11-AS3 | passed | 00:00:00.0931792 |
| F007 | Reduce results count like Build results(n: "02", settings: "Reduce, yes/no, fixed days on all seven days", nov1: "No", nov2: "Yes", __pickleIndex: "10", exampleTags: []) | @F007 @AC-006 @FR-001 @US1-AS5 | passed | 00:00:00.1038833 |
| F009 | Another registered user gets "This goal does not exist." before the ended check of a restart(n: "02", action: "starts a new attempt of the goal of `f9.ac104.02.a"···, __pickleIndex: "206", exampleTags: []) | @F009 @AC-104 @FR-011 @FR-012 @FR-022 | passed | 00:00:00.1940519 |
| F005 | The demo goal "Yoga, 3 times a week" shows a Met, a Failed and a Missed week and a Due week when R is a Wednesday | @F005 @AC-054 @FR-030 @US7-AS2 | passed | 00:00:00.5303099 |
| F008 | An excusal can be removed while the grace period is open | @F008 @AC-017 @FR-004 @US1-AS8 | passed | 00:00:00.1027680 |
| F004 | Each goal follows a time zone change from its own next day or week(n: "01", schedule: "1 time per day", startDate: "2026-11-16", from: "2026-11-18", to: "2026-11-19", entries: "2026-11-18 from `2026-11-17T22:00:00Z` to `2026-11"···, __pickleIndex: "240", exampleTags: []) | @F004 @AC-072 @FR-026 @FR-027 @US10-AS5 | passed | 00:00:00.1024579 |
| F009 | A new attempt uses the account's time zone when it starts | @F009 @AC-082 @FR-012 @FR-021 | passed | 00:00:00.1452965 |
| F008 | A yes/no week's target and value leave a Paused commitment out | @F008 @AC-062 @FR-016 | passed | 00:00:00.1289723 |
| F005 | A date that belongs to no commitment or period cannot be recorded(n: "02", schedule: "fixed days on all seven days", createdAt: "`2026-11-18T10:00:00Z`", startDate: "2026-11-18", date: "2026-11-17", why: "before the start date", __pickleIndex: "5", exampleTags: []) | @F005 @AC-005 @FR-002 @US1-AS5 | passed | 00:00:00.0889117 |
| F004 | Reading a goal gives the version of its current date and the one later version(n: "04", schedule: "fixed days Monday, Wednesday and Friday", startDate: "2026-11-16", time: "`2026-11-20T12:00:00Z`", versions: "the time zone `America/New_York` from 2026-11-19 a"···, __pickleIndex: "246", exampleTags: []) | @F004 @AC-073 @FR-016 @FR-026 @US10-AS6 | passed | 00:00:00.1187985 |
| F008 | The first day is compared with the current date on the goal's own timeline(n: "02", zone: "Europe/Kyiv", result: "\"A pause cannot start before today.\"", __pickleIndex: "59", exampleTags: []) | @F008 @AC-030 @FR-006 | passed | 00:00:00.0975866 |
| F001 | Failed sign-ins for an email that has no account block nothing | @F001 @AC-025 @FR-007 @FR-008 | passed | 00:00:00.0897773 |
| F002 | Field checks come in a fixed order(n: "02", fields: "a name of 61 characters with the prefix `A029 02`,"···, result: "\"The name can have at most 60 characters.\"", __pickleIndex: "80", exampleTags: []) | @F002 @AC-029 @FR-005 @FR-016 | passed | 00:00:00.0897571 |
| F005 | A day that has not begun on the goal's timeline cannot be recorded(n: "03", timeZone: "UTC", schedule: "fixed days Monday, Wednesday and Friday", time: "`2026-11-18T10:00:00Z`", date: "2026-11-19", result: "the result is \"Nothing is scheduled on this date."···, __pickleIndex: "11", exampleTags: []) | @F005 @AC-006 @FR-002 @US1-AS6 | passed | 00:00:00.0890228 |
| F002 | A catalog-habit name is taken in every state, ignoring case and spaces(n: "05", state: "Published", action: "edits `A026 05 Other`", __pickleIndex: "68", exampleTags: []) | @F002 @AC-026 @FR-004 @FR-005 @US3-AS9 | passed | 00:00:00.0982450 |
| F007 | "Missed this week" starts on Monday at 00:00 in the account's time zone and includes the previous Friday(n: "01", zone: "`UTC`", read: "2026-11-15T23:59:59Z", missed: "2026-11-12", pending: "2026-11-13", __pickleIndex: "54", exampleTags: []) | @F007 @AC-034 @FR-012 @US6-AS4 | passed | 00:00:00.1120396 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "03", settings: "Reduce, count 1 `sweet`, 1 time per day", targetText: "\"at most 1 sweet a day\"", __pickleIndex: "89", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.0946976 |
| F007 | demo5 has one result Missed this week on every weekday(n: "05", run: "2026-11-20T10:00:00Z", date: "2026-11-17", __pickleIndex: "96", exampleTags: []) | @F007 @AC-053 @FR-032 @FR-012 @US8-AS11 | passed | 00:00:00.6215598 |
| F001 | A password change checks the current password before the password rule | @F001 @AC-035 @FR-013 @US6-AS4 | passed | 00:00:00.1445078 |
| F004 | A goal stays as it was created | @F004 @AC-028 @FR-017 @FR-018 | passed | 00:00:00.1955828 |
| F005 | The first record of a Missed commitment that has a note: the note given is the note, no note keeps it(n: "02", action: "records 20 for 2026-11-18 with the note `\"\"`", note: "no note", __pickleIndex: "280", exampleTags: []) | @F005 @AC-071 @FR-007 @US4-AS9 | passed | 00:00:00.0974725 |
| F008 | The last day cannot be before the first day | @F008 @AC-025 @FR-006 @US2-AS3 | passed | 00:00:00.1045884 |
| F005 | Demo history loading run again leaves the existing demo account with history unchanged | @F005 @AC-057 @FR-030 @US7-AS3 | passed | 00:00:00.5363212 |
| F004 | Each field refusal of goal creation, with its message(n: "09", settings: "Reduce, count -1 `cups`, 1 time per day", message: "\"Enter a whole number from 0 to 999.\"", __pickleIndex: "16", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1698610 |
| F007 | Around a clock change back, a grace period ends at 23:00 local time and a 25-hour day counts once(n: "03", read: "2026-10-27T22:59:59Z", consistency: "\"80% (4 of 5)\"", current: "\"0 commitments\"", date: "2026-10-25", state: "Pending", __pickleIndex: "104", exampleTags: []) | @F007 @AC-057 @FR-001 @FR-003 @FR-008 | passed | 00:00:00.1163669 |
| F004 | Each field refusal of goal creation, with its message(n: "17", settings: "Build, yes/no, fixed days with no day", message: "\"Choose at least one day.\"", __pickleIndex: "24", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1737164 |
| F008 | Resuming during a pause ends it on the day before today | @F008 @AC-042 @FR-010 @FR-012 @FR-018 @US2-AS5 | passed | 00:00:00.1080520 |
| F004 | The start date is today or up to 365 days later(n: "04", startDate: "the start date 2027-11-19", result: "\"Choose a start date within a year from today.\"", __pickleIndex: "55", exampleTags: []) | @F004 @AC-010 @FR-006 @FR-012 | passed | 00:00:00.1626397 |
| F005 | Another registered user gets "This goal does not exist." from every use case of this slice(n: "05", useCase: "history", goal: "the goal of `f5.ac047.owner.<n>@example.com`", __pickleIndex: "187", exampleTags: []) | @F005 @AC-047 @FR-017 @FR-018 @US6-AS1 | passed | 00:00:00.1868574 |
| F002 | Suggested starting goals are checked in list order, and each by its first failing field(n: "03", goals: "(1) Build, yes/no, 1 time per day (marked); (2) Bu"···, result: "\"Choose fixed days or how many times.\"", position: "3", __pickleIndex: "156", exampleTags: []) | @F002 @AC-041 @FR-007 | passed | 00:00:00.0935728 |
| F007 | A duration goal in hours has its trend values and target in minutes | @F007 @AC-058 @FR-006 | passed | 00:00:00.1052617 |
| F004 | Goal creation gives the first refusal in FR-006 order(n: "02", goal: "on `A4.008 02 Draft` with Build, no measurement, f"···, message: "\"This habit is not in the catalog.\"", __pickleIndex: "31", exampleTags: []) | @F004 @AC-008 @FR-006 @FR-023 | passed | 00:00:00.1695766 |
| F002 | The Home preview is the first four Published habits in name order | @F002 @AC-012 @FR-008 @FR-024 @US5-AS2 | passed | 00:00:00.4459648 |
| F002 | An administrator has no access to custom habits, whatever the fields(n: "02", action: "reads `Secret` by its identifier", __pickleIndex: "208", exampleTags: []) | @F002 @AC-054 @FR-016 @FR-025 @US4-AS8 | passed | 00:00:00.1537882 |
| F005 | Progress is given at any state, as the goal's kind of target counts it(n: "03", settings: "Reduce, count 1 `sweet`, 1 time per day", records: "1 for 2026-11-18 and 1 for 2026-11-18", progress: "progress total 2 of at most 1", __pickleIndex: "169", exampleTags: []) | @F005 @AC-044 @FR-014 @US5-AS2 | passed | 00:00:00.0979585 |
| F007 | A latest Failed or Missed result gives a current streak of 0(n: "01", nov6: "12", __pickleIndex: "17", exampleTags: []) | @F007 @AC-011 @FR-003 @US2-AS3 | passed | 00:00:00.1111076 |
| F002 | The bounds of a suggested starting goal's fields are accepted(n: "07", fields: "Build, count 5 with a unit of 20 characters, 1 tim"···, storedUnit: "that unit of 20 characters", __pickleIndex: "144", exampleTags: []) | @F002 @AC-037 @FR-007 @US3-AS16 | passed | 00:00:00.0898596 |
| F004 | An administrator gets no goal use case(n: "02", action: "creates a goal on `A4.031 02 Reading` with Build, "···, __pickleIndex: "130", exampleTags: []) | @F004 @AC-031 @FR-021 @US3-AS3 | passed | 00:00:00.1789724 |
| F009 | An anonymous visitor cannot use any use case of this slice(n: "06", action: "reads attempt 1 of the goal of `f9.ac086.06.a@exam"···, __pickleIndex: "176", exampleTags: []) | @F009 @AC-086 @FR-023 @US5-AS3 | passed | 00:00:00.1428816 |
| F001 | Administrator creation checks the email before the password rule | @F001 @AC-049 @FR-003 @FR-014 | passed | 00:00:00.0015560 |
| F005 | A note saved on its own replaces the note, and an empty one removes it(n: "03", note: "\"New note.\"", result: "the note \"New note.\"", __pickleIndex: "136", exampleTags: []) | @F005 @AC-036 @FR-007 @US4-AS2 | passed | 00:00:00.1134411 |
| F009 | Excusals and records of an ended attempt's dates keep working(n: "02", action: "removes the excusal of 2026-11-14", date: "2026-11-14", entry: "Pending, no record", __pickleIndex: "82", exampleTags: []) | @F009 @AC-040 @FR-010 | passed | 00:00:00.1386591 |
| F008 | An administrator cannot use any use case of this slice(n: "02", action: "removes the excusal of 2026-11-11", __pickleIndex: "115", exampleTags: []) | @F008 @AC-073 @FR-022 @US5-AS2 | passed | 00:00:00.1932155 |
| F008 | A commitment that has a record cannot be excused(n: "02", reason: "`x` repeated 201 times", __pickleIndex: "26", exampleTags: []) | @F008 @AC-014 @FR-002 @US1-AS10 | passed | 00:00:00.1141943 |
| F001 | Administrator creation finds a registered user whatever the case and spaces of the email | @F001 @AC-063 @FR-003 @FR-014 | passed | 00:00:00.1070553 |
| F002 | Browsing by intent returns only that intent(n: "03", intent: "both", sugar: "contains", water: "contains", __pickleIndex: "7", exampleTags: []) | @F002 @AC-004 @FR-009 @US1-AS4 | passed | 00:00:00.1078444 |
| F004 | The profile gives "member since" with the month and year of creation in the account's time zone(n: "03", time: "`2026-11-30T22:30:00Z`", browserTimeZone: "no browser time zone", memberSince: "\"member since November 2026\"", __pickleIndex: "291", exampleTags: []) | @F004 @AC-089 @FR-030 @US11-AS6 | passed | 00:00:00.1010543 |
| F008 | The pause checks come in their order(n: "05", days: "from 2026-11-17 until 2026-11-18", reason: "`x` repeated 201 times", result: "\"Keep the reason to 200 characters or fewer.\"", __pickleIndex: "54", exampleTags: []) | @F008 @AC-028 @FR-006 | passed | 00:00:00.0977506 |
| F005 | Around a clock change the grace period lasts exactly 48 elapsed hours(n: "04", createdAt: "`2027-03-27T08:00:00Z`", date: "2027-03-27", time: "`2027-03-29T22:00:00Z`", start: "`2027-03-26T22:00:00Z`", end: "`2027-03-27T22:00:00Z`", entry: "Missed, no grace end", __pickleIndex: "105", exampleTags: []) | @F005 @AC-023 @FR-016 @US2-AS13 | passed | 00:00:00.0956358 |
| F009 | A change gives the first refusal in the order of FR-003(n: "01", settings: "no Build or Reduce, no measurement, fixed days on "···, name: "\"\"", message: "\"Choose Build or Reduce.\"", __pickleIndex: "35", exampleTags: []) | @F009 @AC-012 @FR-003 | passed | 00:00:00.1005244 |
| F009 | Ending a goal stores the ending date and leaves the ending date out of the attempt | @F009 @AC-023 @FR-007 @FR-008 @FR-016 @FR-017 @US2-AS1 | passed | 00:00:00.1334956 |
| F004 | A value that is not a named time zone is refused and changes nothing(n: "07", value: "`europe/kyiv`", __pickleIndex: "255", exampleTags: []) | @F004 @AC-074 @FR-024 @FR-026 @US10-AS7 | passed | 00:00:00.1044601 |
| F004 | The next commitment is the first commitment that has not ended(n: "04", time: "`2026-11-19T00:00:00Z`", next: "2026-11-20", __pickleIndex: "117", exampleTags: []) | @F004 @AC-023 @FR-014 @US2-AS2 | passed | 00:00:00.0954992 |
| F009 | A change to a goal that has not begun replaces its first version | @F009 @AC-017 @FR-002 @FR-005 @US1-AS12 | passed | 00:00:00.1171551 |
| F004 | Each field refusal of goal creation, with its message(n: "13", settings: "Build, count 20 with no unit, 3 times per week", message: "\"Enter a unit, for example pages.\"", __pickleIndex: "20", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1679802 |
| F005 | Changing a record checks the record, the value and the note as recording does, and stores only what belongs to the measurement(n: "08", measurement: "count 5 `pages`", before: "5", change: "the record of 2026-11-18 to 9999", result: "changing succeeds with the state Met, a correction"···, __pickleIndex: "232", exampleTags: []) | @F005 @AC-064 @FR-004 @FR-005 @FR-006 @FR-007 | passed | 00:00:00.1096227 |
| F002 | Custom-habit names and descriptions are trimmed before they are checked and stored(n: "03", name: "`\"   \"` + `Habit ` followed by `x` up to 60 char"···, description: "none", storedName: "the 60-character name", storedDescription: "no description", __pickleIndex: "258", exampleTags: []) | @F002 @AC-073 @FR-004 @FR-005 | passed | 00:00:00.0899757 |
| F002 | Details of a habit that is not Published give the same refusal to every audience(n: "07", actingUser: "the administrator `ac016.admin.07@example.com`", habit: "`A016 07 Draft habit`", __pickleIndex: "50", exampleTags: []) | @F002 @AC-016 @FR-010 @US2-AS4 | passed | 00:00:00.1859830 |
| F004 | The days around a clock change meet at local midnight | @F004 @AC-041 @FR-012 @FR-013 @US4-AS5 | passed | 00:00:00.1055060 |
| F002 | Only the 24 habit icons are accepted(n: "05", icon: "`piggy-bank`", result: "success", __pickleIndex: "168", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0897150 |
| F009 | Ending removes a version that took effect on the ending date or in the week in progress(n: "02", goal: "`Yoga, 3 times a week`", changeTime: "2026-11-11T10:00:00Z", changed: "Build, yes/no, 4 times per week", from: "2026-11-16", endTime: "2026-11-18T10:00:00Z", ending: "2026-11-18", settings: "Build, yes/no, 3 times per week", start: "2026-11-19", __pickleIndex: "79", exampleTags: []) | @F009 @AC-038 @FR-004 @FR-009 @FR-011 | passed | 00:00:00.1127188 |
| F005 | When R is a Monday, the demo Yoga goal's last full week is Pending and it has a week before week 3 | @F005 @AC-055 @FR-030 @US7-AS2 | passed | 00:00:00.5290053 |
| F005 | Another registered user gets "This goal does not exist." from every use case of this slice(n: "06", useCase: "recordable now", goal: "the goal of `f5.ac047.owner.<n>@example.com`", __pickleIndex: "188", exampleTags: []) | @F005 @AC-047 @FR-017 @FR-018 @US6-AS1 | passed | 00:00:00.1789566 |
| F008 | Excusing just before, at and just after the end of the grace period(n: "02", time: "2026-11-14T00:00:00Z", result: "\"This commitment is final and can no longer be ex"···, state: "Missed", __pickleIndex: "11", exampleTags: []) | @F008 @AC-007 @FR-002 | passed | 00:00:00.1392012 |
| F009 | A change with a value that goal creation refuses is refused with its message(n: "08", settings: "Build, count 20 `abcdefghijklmnopqrstu`, fixed day"···, message: "\"The unit can have at most 20 characters.\"", __pickleIndex: "28", exampleTags: []) | @F009 @AC-011 @FR-003 @US1-AS9 | passed | 00:00:00.1110900 |
| F002 | The bounds of a suggested starting goal's fields are accepted(n: "03", fields: "Reduce, count 0 `sweets`, 1 time per day", storedUnit: "`sweets`", __pickleIndex: "140", exampleTags: []) | @F002 @AC-037 @FR-007 @US3-AS16 | passed | 00:00:00.0888386 |
| F004 | A suggested starting goal position the habit does not have is refused(n: "02", position: "0", __pickleIndex: "5", exampleTags: []) | @F004 @AC-004 @FR-007 @US1-AS4 | passed | 00:00:00.1985495 |
| F002 | Demo loading run again leaves the seed catalog unchanged | @F002 @AC-061 @FR-030 @US6-AS2 | passed | 00:00:00.4882599 |
| F005 | A per-week period holds one record per recording, listed in date order | @F005 @AC-003 @FR-003 @FR-009 @FR-014 @US1-AS3 | passed | 00:00:00.1135151 |
| F004 | After a move west, a fixed-days goal keeps the old time zone up to its current date | @F004 @AC-071 @FR-011 @FR-026 @FR-027 @US10-AS4 | passed | 00:00:00.1069273 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "24", settings: "Reduce, duration 30 minutes, 1 time per day", records: "20 and 9 for 2026-11-18", state: "Met", progress: "progress total 29 of at most 30", __pickleIndex: "260", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1057875 |
| F004 | "Today" is the date in the user's own time zone(n: "02", timeZone: "`Europe/Kyiv`", time: "`2026-11-16T22:30:00Z`", startDate: "2026-11-17", result: "\"The start date cannot be in the past.\"", __pickleIndex: "177", exampleTags: []) | @F004 @AC-044 @FR-006 @FR-007 @FR-012 @US4-AS8 | passed | 00:00:00.0904211 |
| F009 | Reading a goal's attempts gives every attempt, the latest first | @F009 @AC-056 @FR-014 @US3-AS9 | passed | 00:00:00.1621127 |
| F004 | Unpublishing a habit that goals use needs confirmation and gives only the number of goals(n: "02", goals: "`f4.ac057.a.02@example.com` created one goal", count: "1", text: "\"1 goal uses this habit.\"", __pickleIndex: "203", exampleTags: []) | @F004 @AC-057 @FR-033 @US7-AS1 @US7-AS3 @US7-AS5 | passed | 00:00:00.2576516 |
| F005 | A final Build duration commitment is Met at or above its target and Failed below it(n: "02", duration: "duration 20 minutes", value: "20", state: "Met", progress: "progress 20 of 20 minutes", __pickleIndex: "49", exampleTags: []) | @F005 @AC-014 @FR-004 @FR-014 @US2-AS4 | passed | 00:00:00.1034389 |
| F005 | Demo history loading takes a demo password only with at least 8 characters and a digit(n: "04", demoPassword: "`exampl12`", why: "8 characters, with a digit", result: "its results are, in this order, \"created\", \"dem"···, __pickleIndex: "276", exampleTags: []) | @F005 @AC-069 @FR-030 @US7-AS6 | passed | 00:00:00.4819441 |
| F009 | The evaluation calendar gives no date between two attempts | @F009 @AC-097 @FR-013 @FR-016 @US3-AS4 | passed | 00:00:00.1351584 |
| F008 | Resuming a per-week goal in a new week leaves the earlier partly paused week Paused | @F008 @AC-035 @FR-010 @US2-AS12 | passed | 00:00:00.1018326 |
| F009 | A change with a value that goal creation refuses is refused with its message(n: "04", settings: "Build, duration 0 minutes, fixed days on all seven"···, message: "\"Enter a whole number from 1 to 999.\"", __pickleIndex: "24", exampleTags: []) | @F009 @AC-011 @FR-003 @US1-AS9 | passed | 00:00:00.1033259 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "18", settings: "Reduce, yes/no, 2 times per day", records: "Yes and Yes for 2026-11-18", state: "Met", progress: "progress 2 of at most 2", __pickleIndex: "254", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1056636 |
| F004 | The edges of every target range are accepted(n: "05", settings: "Build, count 5 with a unit of 20 characters, 1 tim"···, targetText: "\"5 uuuuuuuuuuuuuuuuuuuu a day\"", __pickleIndex: "48", exampleTags: []) | @F004 @AC-009 @FR-002 @FR-006 | passed | 00:00:00.1852098 |
| F007 | An anonymous visitor and an administrator are refused by every use case of this slice(n: "06", actor: "the administrator `f7.ac041.admin.06@example.com`", useCase: "the goal report for the identifier `3f2b8c1e-0000-"···, result: "\"Goals are for registered users.\"", __pickleIndex: "70", exampleTags: []) | @F007 @AC-041 @FR-015 @FR-007 @US7-AS3 @US7-AS4 | passed | 00:00:00.1690083 |
| F001 | A successful sign-in resets the count of failed sign-ins | @F001 @AC-019 @FR-008 @US2-AS8 | passed | 00:00:00.4748867 |
| F002 | An administrator has no access to custom habits, whatever the fields(n: "06", action: "creates a custom habit with the name `\"   \"` and"···, __pickleIndex: "212", exampleTags: []) | @F002 @AC-054 @FR-016 @FR-025 @US4-AS8 | passed | 00:00:00.2004942 |
| F002 | The text and kind of a suggested starting goal follow fixed rules(n: "11", fields: "Build, yes/no, 2 times per day", text: "\"2 times a day\"", kind: "\"Yes/no · flexible\"", __pickleIndex: "38", exampleTags: []) | @F002 @AC-015 @FR-017 @US2-AS3 | passed | 00:00:00.0960329 |
| F002 | Only the 24 habit icons are accepted(n: "25", icon: "`menu`", result: "\"Choose an icon.\"", __pickleIndex: "188", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0882599 |
| F009 | An administrator cannot use any use case of this slice(n: "04", action: "starts a new attempt of the goal of `f9.ac085.04.a"···, __pickleIndex: "167", exampleTags: []) | @F009 @AC-085 @FR-023 @US5-AS2 | passed | 00:00:00.2208108 |
| F007 | The percentage is rounded down to a whole number(n: "01", nov1: "20", nov2: "20", nov3: "12", text: "\"66% (2 of 3)\"", percentage: "66", successful: "2", __pickleIndex: "4", exampleTags: []) | @F007 @AC-004 @FR-002 @US1-AS4 | passed | 00:00:00.1100643 |
| F008 | A per-week period is Paused as a whole while one of its dates is paused | @F008 @AC-033 @FR-007 @FR-018 @US2-AS12 | passed | 00:00:00.1096716 |
| F001 | A block applies only to its own account | @F001 @AC-024 @FR-008 | passed | 00:00:00.3482450 |
| F002 | Details with a custom habit's identifier give "not in the catalog"(n: "03", actingUser: "the anonymous visitor", __pickleIndex: "55", exampleTags: []) | @F002 @AC-017 @FR-010 @FR-024 @US2-AS5 | passed | 00:00:00.1815791 |
| F008 | A date that is not a commitment of the goal cannot be excused(n: "01", date: "2026-11-10", __pickleIndex: "18", exampleTags: []) | @F008 @AC-010 @FR-002 @US1-AS7 | passed | 00:00:00.0908077 |
| F004 | A new version's first period that has already ended is kept | @F004 @AC-083 @FR-027 | passed | 00:00:00.1013421 |
| F004 | A per-week goal has one evaluation period per Monday-to-Sunday week, from its first full week(n: "04", startDate: "2026-11-23", from: "2026-11-23", to: "2026-11-29", periods: "1 period: 2026-11-23 to 2026-11-29 from `2026-11-2"···, __pickleIndex: "159", exampleTags: []) | @F004 @AC-038 @FR-013 @US4-AS3 | passed | 00:00:00.1082443 |
| F007 | demo5 has one result Missed this week on every weekday(n: "02", run: "2026-11-17T10:00:00Z", date: "2026-11-14", __pickleIndex: "93", exampleTags: []) | @F007 @AC-053 @FR-032 @FR-012 @US8-AS11 | passed | 00:00:00.5885264 |
| F002 | The anonymous visitor cannot manage the catalog(n: "02", action: "reads `A031 02 Published` as an administrator", __pickleIndex: "95", exampleTags: []) | @F002 @AC-031 @FR-014 @US3-AS11 | passed | 00:00:00.0963499 |
| F004 | Each field refusal of goal creation, with its message(n: "12", settings: "Build, count 20 with the unit `\"   \"`, 3 times p"···, message: "\"Enter a unit, for example pages.\"", __pickleIndex: "19", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1844860 |
| F007 | A per-week or per-day result counts only from the end of its grace period(n: "01", settings: "Build, yes/no, 1 time per week", created: "2026-11-02T08:00:00Z", start: "2026-11-02", records: "nothing", read: "2026-11-10T23:59:59Z", consistency: "\"N/A\"", current: "\"0 weeks\"", first: "2026-11-02 – 2026-11-08 Pending", __pickleIndex: "112", exampleTags: []) | @F007 @AC-062 @FR-001 @FR-003 @FR-008 | passed | 00:00:00.0962068 |
| F004 | A Reduce goal with an amount has 1 time per period(n: "02", settings: "Reduce, duration 30 minutes, 2 times per week", result: "\"A Reduce goal with an amount has 1 time per peri"···, __pickleIndex: "61", exampleTags: []) | @F004 @AC-012 @FR-004 @FR-006 | passed | 00:00:00.1807078 |
| F004 | The edges of every target range are accepted(n: "06", settings: "Build, yes/no, 1 time per week", targetText: "\"once a week\"", __pickleIndex: "49", exampleTags: []) | @F004 @AC-009 @FR-002 @FR-006 | passed | 00:00:00.2017049 |
| F008 | A goal that has not started can be resumed from its current pause | @F008 @AC-087 @FR-010 | passed | 00:00:00.1106338 |
| F002 | A registered user cannot manage the catalog(n: "03", action: "creates the catalog habit `A030 03 New`", __pickleIndex: "90", exampleTags: []) | @F002 @AC-030 @FR-014 @US3-AS11 | passed | 00:00:00.1820667 |
| F007 | A per-week goal has one bar per week, the last 12, with the week's progress | @F007 @AC-024 @FR-006 @US4-AS4 | passed | 00:00:00.1789069 |
| F005 | A commitment is Upcoming before its start instant and Due from it(n: "02", time: "`2026-11-18T23:59:59Z`", first: "Due, grace ends `2026-11-21T00:00:00Z`", second: "Upcoming, no grace end", __pickleIndex: "42", exampleTags: []) | @F005 @AC-012 @FR-010 @US2-AS1 | passed | 00:00:00.0937349 |
| F009 | The next boundary just before and just after midnight and a week's end(n: "02", goal: "`Reading, 15 min daily`", time: "2026-11-12T00:00:00Z", settings: "Build, duration 20 minutes, fixed days on all seve"···, from: "2026-11-13", __pickleIndex: "12", exampleTags: []) | @F009 @AC-009 @FR-002 | passed | 00:00:00.1015017 |
| F007 | An anonymous visitor and an administrator are refused by every use case of this slice(n: "05", actor: "the administrator `f7.ac041.admin.05@example.com`", useCase: "the goal report for the goal of `f7.ac041.owner.05"···, result: "\"Goals are for registered users.\"", __pickleIndex: "69", exampleTags: []) | @F007 @AC-041 @FR-015 @FR-007 @US7-AS3 @US7-AS4 | passed | 00:00:00.1738886 |
| F009 | A restarted per-week goal's first week starts on the first Monday on or after its start date | @F009 @AC-067 @FR-013 @FR-016 | passed | 00:00:00.1072226 |
| F002 | Each of the six categories can be given to a catalog habit(n: "02", category: "Mind", __pickleIndex: "159", exampleTags: []) | @F002 @AC-043 @FR-002 | passed | 00:00:00.0815947 |
| F004 | An anonymous visitor gets no Home heading, no name change and no profile(n: "01", action: "reads the Home heading", __pickleIndex: "293", exampleTags: []) | @F004 @AC-091 @FR-023 @FR-028 @FR-029 @FR-030 @US11-AS8 | passed | 00:00:00.0006861 |
| F004 | A value that is not a named time zone is refused and changes nothing(n: "03", value: "`Etc/GMT+3`", __pickleIndex: "251", exampleTags: []) | @F004 @AC-074 @FR-024 @FR-026 @US10-AS7 | passed | 00:00:00.1022697 |
| F004 | An anonymous visitor gets no goal use case(n: "02", action: "creates a goal on `A4.032 02 Reading` with Build, "···, __pickleIndex: "136", exampleTags: []) | @F004 @AC-032 @FR-022 @US3-AS4 | passed | 00:00:00.1733148 |
| F007 | demo5's reports on a Wednesday run(n: "01", goal: "\"Screen time, at most 120 min a day\"", consistency: "\"93% (77 of 82)\"", current: "\"0 days\"", longest: "\"34 days\"", bars: "14", __pickleIndex: "82", exampleTags: []) | @F007 @AC-048 @FR-032 @US8-AS8 | passed | 00:00:00.6037817 |
| F002 | Names and descriptions are trimmed before they are checked and stored(n: "02", name: "`\"A070 02 Blank\"`", description: "`\"   \"`", storedName: "`A070 02 Blank`", storedDescription: "no description", __pickleIndex: "251", exampleTags: []) | @F002 @AC-070 @FR-004 @FR-005 | passed | 00:00:00.0851214 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "02", settings: "Build, count 5 `pages`, fixed days on all seven da"···, records: "5 for 2026-11-18", state: "Met", progress: "progress 5 of 5", __pickleIndex: "238", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1017289 |
| F005 | A final Reduce count commitment is Met at or below its limit and Failed above it(n: "06", count: "count 0 `cigarettes`", value: "1", state: "Failed", __pickleIndex: "61", exampleTags: []) | @F005 @AC-015 @FR-014 @US2-AS5 | passed | 00:00:00.1068279 |
| F007 | demo4's Yoga goal reads its weeks by the weekday of the run(n: "03", run: "2026-11-17T10:00:00Z", consistency: "\"0% (0 of 2)\"", current: "\"0 weeks\"", longest: "\"0 weeks\"", __pickleIndex: "77", exampleTags: []) | @F007 @AC-044 @FR-030 @US8-AS3 | passed | 00:00:00.5970126 |
| F002 | For custom habits the acting user and ownership come first, the name check last(n: "02", actingUser: "the registered user `ac057.b.02@example.com`", action: "edits `Secret` of `ac057.a.02@example.com` with th"···, result: "\"This custom habit does not exist.\"", __pickleIndex: "227", exampleTags: []) | @F002 @AC-057 @FR-005 @FR-016 @US4-AS11 | passed | 00:00:00.1652564 |
| F007 | A goal that has not started has streaks of 0, no recent results and no trend(n: "03", settings: "Build, yes/no, fixed days on all seven days", start: "2026-11-25", streak: "\"0 commitments\"", __pickleIndex: "34", exampleTags: []) | @F007 @AC-015 @FR-004 @FR-005 @FR-006 @US2-AS7 | passed | 00:00:00.0866278 |
| F007 | demo5 has one result Missed this week on every weekday(n: "06", run: "2026-11-21T10:00:00Z", date: "2026-11-18", __pickleIndex: "97", exampleTags: []) | @F007 @AC-053 @FR-032 @FR-012 @US8-AS11 | passed | 00:00:00.6110849 |
| F002 | A registered user cannot manage the catalog(n: "04", action: "edits `A030 04 Draft` to the name `A030 04 Renamed"···, __pickleIndex: "91", exampleTags: []) | @F002 @AC-030 @FR-014 @US3-AS11 | passed | 00:00:00.1747466 |
| F009 | After a restart in the same week, the earlier attempt's Pending date stays recordable and its Missed date is not listed | @F009 @AC-059 @FR-016 @FR-019 @US3-AS12 | passed | 00:00:00.1717581 |
| F002 | Names and descriptions are trimmed before they are checked and stored(n: "01", name: "`\"   A070 01 Trimmed   \"`", description: "`\"  Read daily.  \"`", storedName: "`A070 01 Trimmed`", storedDescription: "the description \"Read daily.\"", __pickleIndex: "250", exampleTags: []) | @F002 @AC-070 @FR-004 @FR-005 | passed | 00:00:00.0804995 |
| F008 | The demo figures of `demo6@example.com` hold on every weekday(n: "03", time: "2026-11-18T10:00:00Z", last: "2026-11-23", __pickleIndex: "130", exampleTags: []) | @F008 @AC-077 @FR-031 @US6-AS2 | passed | 00:00:00.6814741 |
| F002 | The list of suggested starting goals is checked for its length first, then for its mark(n: "04", count: "6", marks: "the first marked", result: "\"A habit can have at most 5 suggested starting go"···, after: "no suggested starting goal", __pickleIndex: "112", exampleTags: []) | @F002 @AC-035 @FR-006 @US3-AS15 | passed | 00:00:00.0953447 |
| F005 | Deleting the only record of a final commitment is a correction that makes it Missed | @F005 @AC-026 @FR-006 @US3-AS3 | passed | 00:00:00.1065786 |
| F002 | Only the 24 habit icons are accepted(n: "15", icon: "`music`", result: "success", __pickleIndex: "178", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0883522 |
| F005 | An administrator gets "Goals are for registered users." from every use case of this slice(n: "05", useCase: "history", __pickleIndex: "198", exampleTags: []) | @F005 @AC-049 @FR-018 @US6-AS3 | passed | 00:00:00.1782098 |
| F004 | Anonymous visitors and administrators get the catalog without goal information(n: "04", actingUser: "`f4.ac055.admin.04@example.com`", action: "reads the details of `A4.055 04 Reading` as `f4.ac"···, result: "the details have no goal count and no goals", __pickleIndex: "198", exampleTags: []) | @F004 @AC-055 @FR-032 @US6-AS4 | passed | 00:00:00.1916116 |
| F005 | A Reduce commitment or period with no record is Missed, and Met only on an explicit No or an amount within the limit(n: "03", settings: "count 1 `sweet`, 1 time per day", records: "nothing", state: "Missed, no record", __pickleIndex: "95", exampleTags: []) | @F005 @AC-022 @FR-013 @US2-AS12 | passed | 00:00:00.0993941 |
| F008 | The Upcoming entry skips a Paused commitment | @F008 @AC-069 @FR-019 @US4-AS4 | passed | 00:00:00.1025739 |
| F005 | Recording checks the acting user, the goal, the date, the value and the note in that order(n: "05", actor: "`f5.ac010.owner.<n>@example.com`", date: "2026-11-19", value: "no value", note: "a text of 501 characters", result: "\"You cannot record a day that has not begun.\"", __pickleIndex: "37", exampleTags: []) | @F005 @AC-010 @FR-005 @FR-018 @US1-AS7 | passed | 00:00:00.2391086 |
| F005 | What can be recorded now is every Due and every Pending commitment or period, newest first(n: "02", schedule: "1 time per day", startDate: "2026-11-16", time: "`2026-11-19T10:00:00Z`", entries: "in this order: 2026-11-19, Due; 2026-11-18, Pendin"···, __pickleIndex: "175", exampleTags: []) | @F005 @AC-045 @FR-011 @US5-AS3 | passed | 00:00:00.1038063 |
| F004 | Reading a goal that has not started gives its first version and attempt from its start date | @F004 @AC-026 @FR-005 @FR-016 @FR-018 | passed | 00:00:00.0939972 |
| F009 | A start date in the past, on or before the ending date, or more than a year ahead is refused(n: "03", time: "2026-11-18T08:00:00Z", date: "the start date 2026-11-16", message: "\"The start date cannot be in the past.\"", __pickleIndex: "98", exampleTags: []) | @F009 @AC-051 @FR-012 @US3-AS6 | passed | 00:00:00.1423501 |
| F001 | A new email creates an additional administrator | @F001 @AC-053 @FR-014 @US4-AS9 | passed | 00:00:00.1868298 |
| F005 | A note given with a record is the note; no note leaves it unchanged(n: "05", action: "changes the record of 2026-11-16 to No", note: "the note \"Knee was sore.\"", __pickleIndex: "142", exampleTags: []) | @F005 @AC-037 @FR-007 @US4-AS3 | passed | 00:00:00.1039289 |
| F005 | Demo history loading without a demo password creates no account(n: "01", demoPassword: "absent", __pickleIndex: "220", exampleTags: []) | @F005 @AC-061 @FR-030 @US7-AS6 | passed | 00:00:00.4622427 |
| F009 | The goal history lists every ended attempt, the latest ending first | @F009 @AC-075 @FR-015 @US4-AS3 | passed | 00:00:00.2476497 |
| F005 | A date that belongs to no commitment or period cannot be recorded(n: "04", schedule: "3 times per week", createdAt: "`2026-11-18T10:00:00Z`", startDate: "2026-11-18", date: "2026-11-18", why: "before the first week, 2026-11-23 to 2026-11-29", __pickleIndex: "7", exampleTags: []) | @F005 @AC-005 @FR-002 @US1-AS5 | passed | 00:00:00.0917919 |
| F009 | An earlier attempt's History gives at most its newest 366 dates | @F009 @AC-068 @FR-014 | passed | 00:00:00.1048994 |
| F005 | A day that has not begun on the goal's timeline cannot be recorded(n: "06", timeZone: "Europe/Kyiv", schedule: "fixed days on all seven days", time: "`2026-11-18T21:59:59Z`", date: "2026-11-19", result: "the result is \"You cannot record a day that has n"···, __pickleIndex: "14", exampleTags: []) | @F005 @AC-006 @FR-002 @US1-AS6 | passed | 00:00:00.0969091 |
| F002 | Details of a habit that is not Published give the same refusal to every audience(n: "04", actingUser: "the registered user `ac016.user.04@example.com`", habit: "`A016 04 Draft habit`", __pickleIndex: "47", exampleTags: []) | @F002 @AC-016 @FR-010 @US2-AS4 | passed | 00:00:00.1704623 |
| F005 | Recording checks the acting user, the goal, the date, the value and the note in that order(n: "07", actor: "`f5.ac010.owner.<n>@example.com`", date: "2026-11-18", value: "3", note: "a text of 501 characters", result: "\"The note can have at most 500 characters.\"", __pickleIndex: "39", exampleTags: []) | @F005 @AC-010 @FR-005 @FR-018 @US1-AS7 | passed | 00:00:00.2547344 |
| F005 | The lowest and highest amounts are accepted and kept(n: "04", measurement: "duration 20 minutes", value: "1440", __pickleIndex: "28", exampleTags: []) | @F005 @AC-008 @FR-004 @FR-005 | passed | 00:00:00.1020461 |
| F009 | A new attempt with a value that goal creation refuses is refused with its message(n: "02", settings: "Build, no measurement, fixed days on all seven day"···, date: "2026-11-18", message: "\"Choose how it is measured.\"", __pickleIndex: "107", exampleTags: []) | @F009 @AC-053 @FR-012 @US3-AS6 | passed | 00:00:00.1396675 |
| F004 | A goal on an Unpublished habit keeps working, and no new goal can use that habit(n: "03", actingUser: "`f4.ac060.owner.03@example.com`", action: "starts a new goal from `A4.060 03 Reading`", result: "the result is \"This habit is not in the catalog.\"···, __pickleIndex: "210", exampleTags: []) | @F004 @AC-060 @FR-016 @FR-034 @US7-AS6 | passed | 00:00:00.2674753 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "32", settings: "Build, duration 20 minutes, 3 times per week", records: "60 for 2026-11-16", state: "Failed", progress: "progress 1 of 3 times", __pickleIndex: "268", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1014201 |
| F002 | Only the 24 habit icons are accepted(n: "04", icon: "`footprints`", result: "success", __pickleIndex: "167", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0869774 |
| F001 | Registration refuses an email that is not valid(email: "\"ana@example.com.\"", whyItIsNotValid: "empty domain part after two non-empty ones", __pickleIndex: "15", exampleTags: []) | @F001 @AC-004 @FR-003 @US1-AS5 | passed | 00:00:00.0170822 |
| F009 | A correction is judged by the settings of its date(n: "01", date: "2026-11-09", value: "12", state: "Failed", __pickleIndex: "5", exampleTags: []) | @F009 @AC-005 @FR-005 @FR-025 @US1-AS5 | passed | 00:00:00.1438644 |
| F004 | Registration keeps a named browser time zone, and otherwise gives the default(n: "13", browserTimeZone: "the browser time zone `Asia/Calcutta`", timeZone: "`Asia/Calcutta`", __pickleIndex: "234", exampleTags: []) | @F004 @AC-070 @FR-019 @FR-024 @FR-025 @US10-AS1 @US10-AS2 | passed | 00:00:00.0980940 |
| F004 | A goal name has at most 60 characters after trimming(n: "03", name: "two spaces, a text of 60 characters and two spaces", result: "creating succeeds, and reading the goal gives the "···, __pickleIndex: "59", exampleTags: []) | @F004 @AC-011 @FR-006 @FR-009 | passed | 00:00:00.1782266 |
| F008 | A yes/no week whose commitments are all Excused or Paused, at least one Paused, is marked Paused | @F008 @AC-065 @FR-016 | passed | 00:00:00.1128295 |
| F005 | Changing the record of a commitment without a note, with a note, adds the note | @F005 @AC-072 @FR-007 @US4-AS10 | passed | 00:00:00.1085755 |
| F001 | Sign-in with an email that has no account fails with the single message | @F001 @AC-012 @FR-007 @US2-AS2 | passed | 00:00:00.0053080 |
| F009 | A date of a new attempt cannot be recorded before its day begins(n: "02", time: "2026-11-23T00:00:00Z", result: "the state Due, correction no", __pickleIndex: "143", exampleTags: []) | @F009 @AC-069 @FR-013 @FR-016 | passed | 00:00:00.1478870 |
| F004 | "Only habits I track" returns the Published habits with the user's goals, with the other filters(n: "01", filter: "no category", result: "`A4.053 01 Reading` and `A4.053 01 Sugar`, and not"···, __pickleIndex: "191", exampleTags: []) | @F004 @AC-053 @FR-031 @US6-AS2 | passed | 00:00:00.2122177 |
| F004 | Each field refusal of goal creation, with its message(n: "10", settings: "Reduce, count 1000 `cups`, 1 time per day", message: "\"Enter a whole number from 0 to 999.\"", __pickleIndex: "17", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1864734 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "25", settings: "Reduce, count 3 `sweets`, 1 time per week", records: "1 for 2026-11-16 and 1 for 2026-11-18", state: "Met", progress: "progress total 2 of at most 3", __pickleIndex: "261", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1020086 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "17", second: "Build, duration 15 with no unit, 1 time per day", result: "\"Choose minutes or hours.\"", __pickleIndex: "132", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0842558 |
| F005 | Changing a record checks the record, the value and the note as recording does, and stores only what belongs to the measurement(n: "05", measurement: "yes/no", before: "Yes", change: "the record of 2026-11-18 to no value", result: "the result is \"Choose Yes or No.\" and the histor"···, __pickleIndex: "229", exampleTags: []) | @F005 @AC-064 @FR-004 @FR-005 @FR-006 @FR-007 | passed | 00:00:00.1014480 |
| F009 | An ended attempt's Pending dates become Missed as usual and ending adds no failure | @F009 @AC-025 @FR-008 @FR-013 @US2-AS3 | passed | 00:00:00.1357485 |
| F007 | Demo report loading creates demo5 with its three goals | @F007 @AC-047 @FR-032 @FR-031 @US8-AS7 | passed | 00:00:00.5965557 |
| F004 | A goal name has at most 60 characters after trimming(n: "02", name: "a text of 61 characters", result: "\"The name can have at most 60 characters.\"", __pickleIndex: "58", exampleTags: []) | @F004 @AC-011 @FR-006 @FR-009 | passed | 00:00:00.1671995 |
| F002 | Another registered user cannot reach a custom habit(n: "01", action: "reads", __pickleIndex: "204", exampleTags: []) | @F002 @AC-053 @FR-021 @FR-022 @US4-AS7 | passed | 00:00:00.1798114 |
| F002 | Details of a habit that is not Published give the same refusal to every audience(n: "09", actingUser: "the administrator `ac016.admin.09@example.com`", habit: "an unknown identifier", __pickleIndex: "52", exampleTags: []) | @F002 @AC-016 @FR-010 @US2-AS4 | passed | 00:00:00.1681796 |
| F009 | A goal without changes, ending or restart keeps slice 6's figures and is counted | @F009 @AC-088 @FR-024 | passed | 00:00:00.1518947 |
| F005 | Demo loading still names only the three slice-4 demo accounts, and their goals get no records | @F005 @AC-062 @FR-019 @FR-031 @US7-AS5 | passed | 00:00:00.6479175 |
| F004 | Each field refusal of goal creation, with its message(n: "05", settings: "Build, count with no amount and the unit `pages`, "···, message: "\"Enter a whole number from 1 to 999.\"", __pickleIndex: "12", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1894862 |
| F002 | A demo email that a person registered first keeps its owner's data untouched | @F002 @AC-067 @FR-031 @US6-AS8 | passed | 00:00:00.4494564 |
| F004 | A named time zone is kept as given, and the same time zone changes nothing(n: "01", value: "`Europe/Kyiv`", later: "no later version", __pickleIndex: "257", exampleTags: []) | @F004 @AC-075 @FR-024 @FR-026 | passed | 00:00:00.1055917 |
| F005 | An administrator gets "Goals are for registered users." from every use case of this slice(n: "07", useCase: "recent notes", __pickleIndex: "200", exampleTags: []) | @F005 @AC-049 @FR-018 @US6-AS3 | passed | 00:00:00.1815672 |
| F005 | After a time zone change, each commitment keeps the instants and grace period of its own settings version | @F005 @AC-030 @FR-015 @FR-016 | passed | 00:00:00.1441584 |
| F005 | A final yes/no commitment is Met on Yes for Build and on No for Reduce(n: "02", intent: "Build", value: "No", state: "Failed", __pickleIndex: "63", exampleTags: []) | @F005 @AC-016 @FR-014 @US2-AS6 | passed | 00:00:00.0939332 |
| F007 | An anonymous visitor and an administrator are refused by every use case of this slice(n: "04", actor: "the anonymous visitor", useCase: "the dashboard", result: "\"You are not signed in.\"", __pickleIndex: "68", exampleTags: []) | @F007 @AC-041 @FR-015 @FR-007 @US7-AS3 @US7-AS4 | passed | 00:00:00.1757398 |
| F008 | A reason has at most 200 characters(n: "02", reason: "`x` repeated 201 times", result: "\"Keep the reason to 200 characters or fewer.\"", entry: "Pending", __pickleIndex: "29", exampleTags: []) | @F008 @AC-016 @FR-001 @FR-002 @US1-AS11 | passed | 00:00:00.1087003 |
| F002 | A demo email held by an administrator gets no custom habit | @F002 @AC-068 @FR-025 @FR-031 | passed | 00:00:00.4243231 |
| F001 | Sign-in with a wrong password fails with the single message | @F001 @AC-013 @FR-007 @US2-AS3 | passed | 00:00:00.0752444 |
| F004 | An administrator gets no goal use case(n: "05", action: "reads the evaluation calendar of `f4.ac031.user.05"···, __pickleIndex: "133", exampleTags: []) | @F004 @AC-031 @FR-021 @US3-AS3 | passed | 00:00:00.1939045 |
| F002 | The list of suggested starting goals is checked for its length first, then for its mark(n: "01", count: "2", marks: "none marked", result: "\"Mark one suggested starting goal for the card.\"", after: "no suggested starting goal", __pickleIndex: "109", exampleTags: []) | @F002 @AC-035 @FR-006 @US3-AS15 | passed | 00:00:00.0946807 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "16", second: "Build, count 5 with a unit of 21 characters, 1 tim"···, result: "\"The unit can have at most 20 characters.\"", __pickleIndex: "131", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0942096 |
| F004 | Registration keeps a named browser time zone, and otherwise gives the default(n: "02", browserTimeZone: "no browser time zone", timeZone: "`UTC`", __pickleIndex: "223", exampleTags: []) | @F004 @AC-070 @FR-019 @FR-024 @FR-025 @US10-AS1 @US10-AS2 | passed | 00:00:00.0906112 |
| F002 | An unknown identifier does not exist for the administrator(n: "04", action: "unpublishes", __pickleIndex: "103", exampleTags: []) | @F002 @AC-032 @FR-013 @US3-AS12 | passed | 00:00:00.0858236 |
| F005 | A final per-week Build yes/no period is Met with at least N Yes records(n: "03", records: "Yes for 2026-11-16, Yes for 2026-11-17, Yes for 20"···, state: "Met", progress: "progress 4 of 3 times", __pickleIndex: "68", exampleTags: []) | @F005 @AC-017 @FR-014 @US2-AS7 | passed | 00:00:00.1071715 |
| F009 | The demo figures of `demo7@example.com` hold on every weekday(n: "06", time: "2026-11-21T10:00:00Z", __pickleIndex: "186", exampleTags: []) | @F009 @AC-090 @FR-031 @US6-AS2 | passed | 00:00:00.7025278 |
| F004 | A range before the start date gives an empty calendar | @F004 @AC-042 @FR-013 @US4-AS6 | passed | 00:00:00.0914222 |
| F009 | The changed settings and name take effect at midnight(n: "02", time: "2026-11-12T00:00:00Z", name: "`Reading, 20 min daily`", inEffect: "Build, duration 20 minutes, fixed days on all seve"···, later: "no later settings", __pickleIndex: "2", exampleTags: []) | @F009 @AC-002 @FR-004 @FR-005 @US1-AS2 | passed | 00:00:00.1216014 |
| F005 | A note given with a record is the note; no note leaves it unchanged(n: "03", action: "records Yes for 2026-11-18 with the note `\"\"`", note: "no note", __pickleIndex: "140", exampleTags: []) | @F005 @AC-037 @FR-007 @US4-AS3 | passed | 00:00:00.1122150 |
| F001 | Five failed attempts during the block do not start a new block | @F001 @AC-023 @FR-008 | passed | 00:00:00.3324998 |
| F005 | An evaluation period takes at most 50 records, but its records can still be changed or deleted(n: "02", action: "records Yes for 2026-11-18 with the note a text of"···, result: "the result is \"The note can have at most 500 char"···, __pickleIndex: "126", exampleTags: []) | @F005 @AC-033 @FR-003 @FR-005 | passed | 00:00:00.2394007 |
| F009 | Demo goal-change loading leaves an existing `demo7@example.com` unchanged | @F009 @AC-092 @FR-031 @US6-AS3 | passed | 00:00:00.7123916 |
| F005 | A value that does not belong to the goal's measurement is not stored(n: "02", measurement: "count 5 `pages`", given: "the amount 3 together with Yes", stored: "(2026-11-18, 3), with neither Yes nor No", __pickleIndex: "31", exampleTags: []) | @F005 @AC-009 @FR-004 | passed | 00:00:00.1069902 |
| F008 | The first day is compared with the current date on the goal's own timeline(n: "01", zone: "UTC", result: "\"paused\" with the first day 2026-11-15 and the l"···, __pickleIndex: "58", exampleTags: []) | @F008 @AC-030 @FR-006 | passed | 00:00:00.0945893 |
| F005 | A final Reduce count commitment is Met at or below its limit and Failed above it(n: "02", count: "count 2 `cups`", value: "1", state: "Met", __pickleIndex: "57", exampleTags: []) | @F005 @AC-015 @FR-014 @US2-AS5 | passed | 00:00:00.0996640 |
| F005 | The demo goal "Reading, 20 min daily" shows Met, Failed with a partial amount, Missed with a note, Pending and Due | @F005 @AC-052 @FR-030 @US7-AS2 | passed | 00:00:00.5111053 |
| F001 | Registration refuses an email that is not valid(email: "\"\"", whyItIsNotValid: "empty", __pickleIndex: "19", exampleTags: []) | @F001 @AC-004 @FR-003 @US1-AS5 | passed | 00:00:00.0009073 |
| F009 | An ended goal cannot be changed or paused(n: "03", action: "pauses the goal from 2026-11-18 until 2026-11-20 w"···, __pickleIndex: "72", exampleTags: []) | @F009 @AC-032 @FR-003 @FR-010 @US2-AS9 | passed | 00:00:00.1382912 |
| F008 | Another registered user cannot use any use case of this slice on someone else's goal(n: "05", action: "cancels the pause 2026-11-23 – 2026-11-27", __pickleIndex: "112", exampleTags: []) | @F008 @AC-072 @FR-021 @US5-AS1 | passed | 00:00:00.1964987 |
| F009 | An earlier attempt's dates can be recorded while the new attempt waits to begin | @F009 @AC-049 @FR-010 @FR-014 @US3-AS4 | passed | 00:00:00.1364419 |
| F007 | The dashboard counts Due, Pending, Missed-this-week results and goals | @F007 @AC-032 @FR-012 @US6-AS1 @US6-AS3 | passed | 00:00:00.1294342 |
| F009 | A name-only change applies at once and adds no version | @F009 @AC-014 @FR-003 @FR-004 @US1-AS11 | passed | 00:00:00.1049312 |
| F007 | Around a clock change back, a grace period ends at 23:00 local time and a 25-hour day counts once(n: "04", read: "2026-10-27T23:00:00Z", consistency: "\"83% (5 of 6)\"", current: "\"1 commitment\"", date: "2026-10-25", state: "Met", __pickleIndex: "105", exampleTags: []) | @F007 @AC-057 @FR-001 @FR-003 @FR-008 | passed | 00:00:00.3889604 |
| F008 | An excusal applies at every supplied time, also one earlier than the excusing call | @F008 @AC-005 @FR-003 @FR-025 | passed | 00:00:00.1049754 |
| F001 | An unknown email, a wrong password and a blocked account give the same result | @F001 @AC-014 @FR-007 @FR-008 | passed | 00:00:00.3481130 |
| F005 | Progress is given at any state, as the goal's kind of target counts it(n: "01", settings: "Build, duration 20 minutes, fixed days on all seve"···, records: "12 for 2026-11-18", progress: "progress 12 of 20 minutes", __pickleIndex: "167", exampleTags: []) | @F005 @AC-044 @FR-014 @US5-AS2 | passed | 00:00:00.0952154 |
| F001 | Administrator creation checks for a missing password before the email | @F001 @AC-048 @FR-014 | passed | 00:00:00.0026723 |
| F008 | Recent notes show Excused and Paused as the state | @F008 @AC-071 @FR-020 | passed | 00:00:00.1284803 |
| F004 | The calendar range has 1 to 366 days(n: "03", from: "2026-11-18", to: "2027-11-18", result: "a calendar of 53 commitments, the first on 2026-11"···, __pickleIndex: "174", exampleTags: []) | @F004 @AC-043 @FR-013 @US4-AS7 | passed | 00:00:00.1030079 |
| F001 | Administrator creation without an email or a password configures nothing(email: "absent", password: "\"curator2026\"", __pickleIndex: "65", exampleTags: []) | @F001 @AC-043 @FR-014 @US4-AS4 @US4-AS5 | passed | 00:00:00.0016005 |
| F002 | Details of a habit that is not Published give the same refusal to every audience(n: "01", actingUser: "the anonymous visitor", habit: "`A016 01 Draft habit`", __pickleIndex: "44", exampleTags: []) | @F002 @AC-016 @FR-010 @US2-AS4 | passed | 00:00:00.2017471 |
| F009 | An anonymous visitor cannot use any use case of this slice(n: "05", action: "reads the attempts of the goal of `f9.ac086.05.a@e"···, __pickleIndex: "175", exampleTags: []) | @F009 @AC-086 @FR-023 @US5-AS3 | passed | 00:00:00.1382309 |
| F005 | What can be recorded now is every Due and every Pending commitment or period, newest first(n: "03", schedule: "fixed days Monday, Wednesday and Friday", startDate: "2026-11-16", time: "`2026-11-19T10:00:00Z`", entries: "exactly one entry: 2026-11-18, Pending, grace ends"···, __pickleIndex: "176", exampleTags: []) | @F005 @AC-045 @FR-011 @US5-AS3 | passed | 00:00:00.0943605 |
| F002 | Publishing a Published habit is a success that changes nothing | @F002 @AC-024 @FR-011 @US3-AS7 | passed | 00:00:00.1055483 |
| F009 | An ended goal cannot be changed or paused(n: "01", action: "changes the settings of the goal to Build, duratio"···, __pickleIndex: "70", exampleTags: []) | @F009 @AC-032 @FR-003 @FR-010 @US2-AS9 | passed | 00:00:00.1388605 |
| F004 | A value that is not a named time zone is refused and changes nothing(n: "05", value: "`EST`", __pickleIndex: "253", exampleTags: []) | @F004 @AC-074 @FR-024 @FR-026 @US10-AS7 | passed | 00:00:00.0976781 |
| F009 | An ending note longer than 500 characters is refused(n: "01", outcome: "the outcome Abandoned", message: "\"The note can have at most 500 characters.\"", __pickleIndex: "63", exampleTags: []) | @F009 @AC-029 @FR-007 @US2-AS7 | passed | 00:00:00.1091368 |
| F005 | A note given with a record is the note; no note leaves it unchanged(n: "02", action: "records Yes for 2026-11-18 with the note `\"   \"`", note: "no note", __pickleIndex: "139", exampleTags: []) | @F005 @AC-037 @FR-007 @US4-AS3 | passed | 00:00:00.1184379 |
| F008 | Another registered user cannot use any use case of this slice on someone else's goal(n: "04", action: "resumes the goal", __pickleIndex: "111", exampleTags: []) | @F008 @AC-072 @FR-021 @US5-AS1 | passed | 00:00:00.2220922 |
| F002 | The role and the identifier are checked before the fields(n: "04", actingUser: "the registered user `ac039.user.04@example.com`", action: "edits an unknown identifier with the name `\"   \""···, result: "\"Only administrators can manage the catalog.\"", __pickleIndex: "152", exampleTags: []) | @F002 @AC-039 @FR-016 @US3-AS18 | passed | 00:00:00.1652854 |
| F004 | "Today" follows the new time zone at once | @F004 @AC-076 @FR-012 @FR-026 | passed | 00:00:00.1107413 |
| F004 | Use cases check the acting user, the role, the identifier and the fields, in this order(n: "02", actingUser: "`f4.ac035.admin.02@example.com`", action: "reads the evaluation calendar from 2026-11-24 to 2"···, message: "\"Goals are for registered users.\"", __pickleIndex: "148", exampleTags: []) | @F004 @AC-035 @FR-023 | passed | 00:00:00.1652076 |
| F008 | Excusing a Due commitment without a reason | @F008 @AC-002 @FR-001 @FR-002 @US1-AS2 | passed | 00:00:00.1030423 |
| F009 | A change with a value that goal creation refuses is refused with its message(n: "05", settings: "Build, duration 1000 minutes, fixed days on all se"···, message: "\"Enter a whole number from 1 to 999.\"", __pickleIndex: "25", exampleTags: []) | @F009 @AC-011 @FR-003 @US1-AS9 | passed | 00:00:00.1136816 |
| F002 | The text and kind of a suggested starting goal follow fixed rules(n: "09", fields: "Build, yes/no, fixed days Saturday and Sunday", text: "\"2 days a week\"", kind: "\"Yes/no · fixed days Sat, Sun\"", __pickleIndex: "36", exampleTags: []) | @F002 @AC-015 @FR-017 @US2-AS3 | passed | 00:00:00.0948982 |
| F002 | The bounds of a suggested starting goal's fields are accepted(n: "01", fields: "Build, count 1 `page`, 1 time per day", storedUnit: "`page`", __pickleIndex: "138", exampleTags: []) | @F002 @AC-037 @FR-007 @US3-AS16 | passed | 00:00:00.0974383 |
| F002 | The anonymous visitor cannot manage the catalog(n: "05", action: "publishes `A031 05 Published`", __pickleIndex: "98", exampleTags: []) | @F002 @AC-031 @FR-014 @US3-AS11 | passed | 00:00:00.0939582 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "05", second: "Build, count with no amount and the unit `pages`, "···, result: "\"Enter a whole number from 1 to 999.\"", __pickleIndex: "120", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.1019522 |
| F008 | An excused commitment cannot be recorded | @F008 @AC-021 @FR-005 @US1-AS9 | passed | 00:00:00.1148973 |
| F004 | After a move west, a commitment already over is not the next one(n: "02", time: "`2026-11-18T23:00:00Z`", next: "2026-11-20", __pickleIndex: "262", exampleTags: []) | @F004 @AC-077 @FR-014 @FR-026 | passed | 00:00:00.1072910 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "14", settings: "Reduce, count 3 `sweets`, 1 time per week", records: "1 for 2026-11-16 and 2 for 2026-11-18", state: "Met", progress: "progress total 3 of at most 3", __pickleIndex: "250", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1140463 |
| F007 | A per-week or per-day result counts only from the end of its grace period(n: "05", settings: "Reduce, count 1 `sweets`, 1 time per day", created: "2026-11-01T08:00:00Z", start: "2026-11-01", records: "0 for 2026-11-01", read: "2026-11-04T00:00:00Z", consistency: "\"100% (1 of 1)\"", current: "\"1 day\"", first: "2026-11-01 Met", __pickleIndex: "116", exampleTags: []) | @F007 @AC-062 @FR-001 @FR-003 @FR-008 | passed | 00:00:00.1043660 |
| F007 | A late record for a Missed day joins the runs on both sides | @F007 @AC-016 @FR-008 @US3-AS1 | passed | 00:00:00.1168456 |
| F009 | A per-week goal ended on a Sunday or a Monday(n: "02", time: "2026-11-23T10:00:00Z", ending: "2026-11-23", last: "2026-11-22", consistency: "\"66% (2 of 3)\"", __pickleIndex: "199", exampleTags: []) | @F009 @AC-099 @FR-008 | passed | 00:00:00.1256709 |
| F009 | An ended goal has no commitment on or after its ending date(n: "01", time: "2026-11-16T10:05:00Z", date: "2026-11-16", __pickleIndex: "60", exampleTags: []) | @F009 @AC-027 @FR-010 @US2-AS5 | passed | 00:00:00.1293750 |
| F004 | The calendar range has 1 to 366 days(n: "04", from: "2026-11-18", to: "2026-11-18", result: "a calendar of 1 commitment, on 2026-11-18", __pickleIndex: "175", exampleTags: []) | @F004 @AC-043 @FR-013 @US4-AS7 | passed | 00:00:00.1014378 |
| F005 | An unrecorded commitment is Pending for 48 hours after its end and then Missed by itself(n: "01", time: "`2026-11-19T00:00:00Z`", entry: "Pending, grace ends `2026-11-21T00:00:00Z`, no cor"···, __pickleIndex: "44", exampleTags: []) | @F005 @AC-013 @FR-010 @FR-016 @US2-AS2 @US2-AS3 | passed | 00:00:00.0932356 |
| F004 | An account name is trimmed, and empty means no name(n: "03", name: "the name `\"   \"`", result: "no name", __pickleIndex: "275", exampleTags: []) | @F004 @AC-084 @FR-019 @FR-028 @US11-AS1 | passed | 00:00:00.0957084 |
| F008 | An Excused commitment whose grace period would have ended this week is not Missed | @F008 @AC-070 @FR-019 | passed | 00:00:00.0973466 |
| F005 | Any begun date of a week names that week's one note(n: "04", action: "saves the note \"Week note.\" for 2026-11-15", result: "the result is \"Nothing is scheduled on this date."···, __pickleIndex: "155", exampleTags: []) | @F005 @AC-039 @FR-002 @FR-007 @US4-AS5 | passed | 00:00:00.1023876 |
| F005 | Progress is given at any state, as the goal's kind of target counts it(n: "07", settings: "Reduce, duration 30 minutes, 1 time per day", records: "10 and 15 for 2026-11-18", progress: "progress total 25 of at most 30", __pickleIndex: "173", exampleTags: []) | @F005 @AC-044 @FR-014 @US5-AS2 | passed | 00:00:00.0930029 |
| F005 | A note saved on its own replaces the note, and an empty one removes it(n: "02", note: "`\"   \"`", result: "no note", __pickleIndex: "135", exampleTags: []) | @F005 @AC-036 @FR-007 @US4-AS2 | passed | 00:00:00.1092241 |
| F007 | Without a valid demo password demo report loading creates nothing(n: "02", password: "the demo password `abc`", result: "\"demo password does not meet the password rule\"", __pickleIndex: "91", exampleTags: []) | @F007 @AC-052 @FR-032 @US8-AS10 | passed | 00:00:00.4289950 |
| F009 | An ending note longer than 500 characters is refused(n: "02", outcome: "no outcome", message: "\"Choose how the goal ended.\"", __pickleIndex: "64", exampleTags: []) | @F009 @AC-029 @FR-007 @US2-AS7 | passed | 00:00:00.1004775 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "04", settings: "Build, yes/no, fixed days on all seven days", targetText: "\"daily\"", __pickleIndex: "90", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.0978666 |
| F005 | Another account's record identifier does not exist on one's own goal(n: "02", action: "deletes the record", __pickleIndex: "193", exampleTags: []) | @F005 @AC-048 @FR-017 @US6-AS2 | passed | 00:00:00.2065696 |
| F005 | A note has at most 500 characters(n: "03", action: "records 20 for 2026-11-18 with the note a text of "···, result: "the result is \"The note can have at most 500 char"···, __pickleIndex: "148", exampleTags: []) | @F005 @AC-038 @FR-005 @FR-007 @US4-AS4 | passed | 00:00:00.1113178 |
| F005 | Around a clock change the grace period lasts exactly 48 elapsed hours(n: "03", createdAt: "`2027-03-27T08:00:00Z`", date: "2027-03-27", time: "`2027-03-29T21:59:59Z`", start: "`2027-03-26T22:00:00Z`", end: "`2027-03-27T22:00:00Z`", entry: "Pending, grace ends `2027-03-29T22:00:00Z` (01:00 "···, __pickleIndex: "104", exampleTags: []) | @F005 @AC-023 @FR-016 @US2-AS13 | passed | 00:00:00.1073080 |
| F007 | After a time zone change each result is evaluated with the version of its own date(n: "02", read: "2026-11-08T23:00:00Z", consistency: "\"66% (4 of 6)\"", results: "2026-11-01 Met, 2026-11-02 Met, 2026-11-03 Met, 20"···, __pickleIndex: "40", exampleTags: []) | @F007 @AC-020 @FR-009 @US3-AS5 | passed | 00:00:00.1047323 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "15", second: "Build, count 5 with the unit `\"  \"`, 1 time per "···, result: "\"Enter a unit, for example pages.\"", __pickleIndex: "130", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0953840 |
| F001 | Administrator creation finds a registered user before it checks the password rule | @F001 @AC-050 @FR-014 | passed | 00:00:00.1003335 |
| F005 | What can be recorded now is every Due and every Pending commitment or period, newest first(n: "05", schedule: "3 times per week", startDate: "2026-11-16", time: "`2026-11-24T10:00:00Z`", entries: "in this order: 2026-11-23 to 2026-11-29, Due, grac"···, __pickleIndex: "178", exampleTags: []) | @F005 @AC-045 @FR-011 @US5-AS3 | passed | 00:00:00.0959313 |
| F004 | The profile gives "member since" with the month and year of creation in the account's time zone(n: "02", time: "`2026-11-30T22:30:00Z`", browserTimeZone: "the browser time zone `Europe/Kyiv`", memberSince: "\"member since December 2026\"", __pickleIndex: "290", exampleTags: []) | @F004 @AC-089 @FR-030 @US11-AS6 | passed | 00:00:00.0915057 |
| F002 | The bounds of a suggested starting goal's fields are accepted(n: "08", fields: "Build, count 5 with the unit `\"  Pages  \"` (5 ch"···, storedUnit: "`Pages`", __pickleIndex: "145", exampleTags: []) | @F002 @AC-037 @FR-007 @US3-AS16 | passed | 00:00:00.0824297 |
| F008 | A Paused week of a per-week goal is not counted and does not break the streak | @F008 @AC-059 @FR-013 @FR-014 @US3-AS7 | passed | 00:00:00.1273512 |
| F004 | Reading a goal gives the version of its current date and the one later version(n: "01", schedule: "fixed days Monday, Wednesday and Friday", startDate: "2026-11-16", time: "`2026-11-18T12:00:00Z`", versions: "the time zone `Europe/Kyiv` from 2026-11-16 and a "···, __pickleIndex: "243", exampleTags: []) | @F004 @AC-073 @FR-016 @FR-026 @US10-AS6 | passed | 00:00:00.1053694 |
| F007 | A goal with no final result has the consistency "N/A"(n: "01", created: "2026-11-23T08:00:00Z", start: "2026-11-25", recorded: "no date", note: "not started", __pickleIndex: "2", exampleTags: []) | @F007 @AC-003 @FR-002 @US1-AS3 | passed | 00:00:00.1087717 |
| F008 | An anonymous visitor cannot use any use case of this slice(n: "04", action: "resumes the goal", __pickleIndex: "123", exampleTags: []) | @F008 @AC-074 @FR-022 @US5-AS3 | passed | 00:00:00.1057046 |
| F004 | A goal on a custom habit is based on it and named after it | @F004 @AC-047 @FR-001 @FR-010 @US5-AS2 | passed | 00:00:00.1030674 |
| F004 | The Home greeting follows the time of day in the account's time zone(n: "01", time: "`2026-11-18T02:59:00Z` (04:59 in Kyiv)", greeting: "\"Good evening, Yuri\"", __pickleIndex: "278", exampleTags: []) | @F004 @AC-086 @FR-029 @US11-AS3 | passed | 00:00:00.0889777 |
| F002 | Only the 24 habit icons are accepted(n: "26", icon: "`trash-2`", result: "\"Choose an icon.\"", __pickleIndex: "189", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0860821 |
| F009 | A correction is judged by the settings of its date(n: "02", date: "2026-11-09", value: "17", state: "Met", __pickleIndex: "6", exampleTags: []) | @F009 @AC-005 @FR-005 @FR-025 @US1-AS5 | passed | 00:00:00.1408401 |
| F001 | Registration refuses an email that is not valid(email: "\"   \"", whyItIsNotValid: "only spaces, empty after trimming", __pickleIndex: "20", exampleTags: []) | @F001 @AC-004 @FR-003 @US1-AS5 | passed | 00:00:00.0041930 |
| F004 | The start date is today or up to 365 days later(n: "03", startDate: "the start date 2027-11-18", result: "creating succeeds", __pickleIndex: "54", exampleTags: []) | @F004 @AC-010 @FR-006 @FR-012 | passed | 00:00:00.1808265 |
| F007 | An anonymous visitor and an administrator are refused by every use case of this slice(n: "07", actor: "the administrator `f7.ac041.admin.07@example.com`", useCase: "the goals overview", result: "\"Goals are for registered users.\"", __pickleIndex: "71", exampleTags: []) | @F007 @AC-041 @FR-015 @FR-007 @US7-AS3 @US7-AS4 | passed | 00:00:00.1931586 |
| F004 | After a move east, a commitment in progress is still the next one(n: "01", time: "`2026-11-18T16:00:00Z`", next: "2026-11-18", __pickleIndex: "263", exampleTags: []) | @F004 @AC-078 @FR-014 @FR-026 | passed | 00:00:00.0913009 |
| F002 | Unpublishing a Published habit takes it out of the catalog at once | @F002 @AC-021 @FR-011 @FR-015 @US3-AS4 | passed | 00:00:00.1063895 |
| F002 | The category filter counts only Published catalog habits(n: "03", actingUser: "the administrator `ac009.admin.03@example.com`", __pickleIndex: "22", exampleTags: []) | @F002 @AC-009 @FR-002 @FR-009 @FR-024 @US1-AS9 | passed | 00:00:00.3932692 |
| F002 | Details of a habit that is not Published give the same refusal to every audience(n: "06", actingUser: "the registered user `ac016.user.06@example.com`", habit: "an unknown identifier", __pickleIndex: "49", exampleTags: []) | @F002 @AC-016 @FR-010 @US2-AS4 | passed | 00:00:00.1780801 |
| F005 | A value that does not fit the goal's measurement is refused with its message(n: "04", measurement: "count 5 `pages`", value: "10000", message: "\"Enter a whole number from 0 to 9999.\"", __pickleIndex: "20", exampleTags: []) | @F005 @AC-007 @FR-005 @US1-AS7 | passed | 00:00:00.0940248 |
| F001 | The anonymous visitor cannot read account details | @F001 @AC-026 @FR-011 @US3-AS1 | passed | 00:00:00.0016329 |
| F008 | A date of a Paused week that is not itself paused cannot be recorded | @F008 @AC-034 @FR-005 @FR-009 @US2-AS12 | passed | 00:00:00.1107846 |
| F008 | A final commitment cannot be excused(n: "01", setup: "records nothing", date: "2026-11-09", state: "Missed", __pickleIndex: "7", exampleTags: []) | @F008 @AC-006 @FR-002 @US1-AS4 | passed | 00:00:00.0909939 |
| F008 | An Upcoming commitment cannot be excused, also with a reason that is too long(n: "01", time: "2026-11-12T23:59:59Z", reason: "\"Away\"", result: "\"You cannot excuse a commitment that has not begu"···, __pickleIndex: "13", exampleTags: []) | @F008 @AC-008 @FR-002 @US1-AS5 | passed | 00:00:00.1062917 |
| F001 | Registration accepts the shortest valid email and a domain of three parts(email: "\"a@b.c\"", __pickleIndex: "21", exampleTags: []) | @F001 @AC-005 @FR-001 @FR-003 | passed | 00:00:00.0856970 |
| F004 | A Reduce goal with an amount has 1 time per period(n: "06", settings: "Reduce, count 2 `cups`, fixed days Monday, Wednesd"···, result: "creating succeeds", __pickleIndex: "65", exampleTags: []) | @F004 @AC-012 @FR-004 @FR-006 | passed | 00:00:00.1770860 |
| F005 | A note given with a record is the note; no note leaves it unchanged(n: "08", action: "changes the record of 2026-11-16 to No with the no"···, note: "the note \"Knee was sore.\"", __pickleIndex: "145", exampleTags: []) | @F005 @AC-037 @FR-007 @US4-AS3 | passed | 00:00:00.1071745 |
| F004 | An anonymous visitor gets no goal use case(n: "01", action: "starts a new goal from `A4.032 01 Reading`", __pickleIndex: "135", exampleTags: []) | @F004 @AC-032 @FR-022 @US3-AS4 | passed | 00:00:00.1797238 |
| F005 | Progress is given at any state, as the goal's kind of target counts it(n: "06", settings: "Build, yes/no, 2 times per day", records: "Yes and No for 2026-11-18", progress: "progress 1 of 2 times", __pickleIndex: "172", exampleTags: []) | @F005 @AC-044 @FR-014 @US5-AS2 | passed | 00:00:00.1084497 |
| F002 | An unknown identifier does not exist for the administrator(n: "02", action: "edits, with the name `A032 02 Name`, the category "···, __pickleIndex: "101", exampleTags: []) | @F002 @AC-032 @FR-013 @US3-AS12 | passed | 00:00:00.0891677 |
| F004 | Registration keeps a named browser time zone, and otherwise gives the default(n: "08", browserTimeZone: "the browser time zone `GMT`", timeZone: "`UTC`", __pickleIndex: "229", exampleTags: []) | @F004 @AC-070 @FR-019 @FR-024 @FR-025 @US10-AS1 @US10-AS2 | passed | 00:00:00.0880985 |
| F009 | "settings unchanged" compares with the latest version, also while it waits(n: "01", settings: "Build, duration 20 minutes, fixed days on all seve"···, result: "\"settings unchanged\"", later: "Build, duration 20 minutes, fixed days on all seve"···, __pickleIndex: "200", exampleTags: []) | @F009 @AC-100 @FR-003 | passed | 00:00:00.1116524 |
| F007 | Every streak carries the unit of its goal, singular for 1(n: "01", settings: "Build, yes/no, 1 time per day", created: "2026-11-01T08:00:00Z", start: "2026-11-01", yes: "2026-11-03", read: "2026-11-06T10:00:00Z", streak: "\"1 day\"", number: "1", unit: "\"day\"", __pickleIndex: "23", exampleTags: []) | @F007 @AC-014 @FR-004 @US2-AS6 | passed | 00:00:00.0988152 |
| F009 | A new attempt with a value that goal creation refuses is refused with its message(n: "01", settings: "no Build or Reduce, duration 10 minutes, fixed day"···, date: "2026-11-18", message: "\"Choose Build or Reduce.\"", __pickleIndex: "106", exampleTags: []) | @F009 @AC-053 @FR-012 @US3-AS6 | passed | 00:00:00.1286621 |
| F005 | A value that does not fit the goal's measurement is refused with its message(n: "01", measurement: "yes/no", value: "no value", message: "\"Choose Yes or No.\"", __pickleIndex: "17", exampleTags: []) | @F005 @AC-007 @FR-005 @US1-AS7 | passed | 00:00:00.1080169 |
| F001 | Administrator creation without an email or a password configures nothing(email: "\"\"", password: "\"curator2026\"", __pickleIndex: "66", exampleTags: []) | @F001 @AC-043 @FR-014 @US4-AS4 @US4-AS5 | passed | 00:00:00.0009542 |
| F004 | A habit that changed between starting and creating is looked up again(n: "01", habit: "`A4.015 01 Reading`", change: "the administrator unpublished `A4.015 01 Reading` "···, message: "\"This habit is not in the catalog.\"", __pickleIndex: "80", exampleTags: []) | @F004 @AC-015 @FR-008 @FR-034 | passed | 00:00:00.2024449 |
| F008 | An administrator cannot use any use case of this slice(n: "06", action: "reads the pauses of the goal", __pickleIndex: "119", exampleTags: []) | @F008 @AC-073 @FR-022 @US5-AS2 | passed | 00:00:00.1899283 |
| F009 | The name is trimmed, an empty name is none, and a name changes at once with the settings(n: "01", settings: "Build, duration 15 minutes, fixed days on all seve"···, given: "\"  Morning pages  \"", result: "\"settings changed\" with no date", name: "\"Morning pages\"", __pickleIndex: "43", exampleTags: []) | @F009 @AC-016 @FR-003 @FR-004 | passed | 00:00:00.0973823 |
| F004 | The calendar range has 1 to 366 days(n: "02", from: "2026-11-18", to: "2027-11-19", result: "\"Choose a range of 1 to 366 days.\"", __pickleIndex: "173", exampleTags: []) | @F004 @AC-043 @FR-013 @US4-AS7 | passed | 00:00:00.0942810 |
| F001 | Registration refuses an email that is not valid(email: "\"@example.com\"", whyItIsNotValid: "nothing before the \"@\"", __pickleIndex: "18", exampleTags: []) | @F001 @AC-004 @FR-003 @US1-AS5 | passed | 00:00:00.0008243 |
| F002 | Only the 24 habit icons are accepted(n: "06", icon: "`candy`", result: "success", __pickleIndex: "169", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0904045 |
| F005 | A Reduce commitment or period with no record is Missed, and Met only on an explicit No or an amount within the limit(n: "02", settings: "yes/no, 1 time per day", records: "nothing", state: "Missed, no record", __pickleIndex: "94", exampleTags: []) | @F005 @AC-022 @FR-013 @US2-AS12 | passed | 00:00:00.0928095 |
| F002 | Only the 24 habit icons are accepted(n: "10", icon: "`droplet`", result: "success", __pickleIndex: "173", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0888250 |
| F005 | A value that does not fit the goal's measurement is refused with its message(n: "08", measurement: "duration 1 in hours", value: "1441", message: "\"Enter a whole number of minutes from 0 to 1440.\"···, __pickleIndex: "24", exampleTags: []) | @F005 @AC-007 @FR-005 @US1-AS7 | passed | 00:00:00.0983013 |
| F004 | Several goals on one habit are independent | @F004 @AC-017 @FR-001 @US1-AS10 | passed | 00:00:00.2160806 |
| F009 | The day after the ending date and a date 365 days ahead are accepted(n: "03", time: "2026-11-18T08:00:00Z", date: "2026-11-18", __pickleIndex: "105", exampleTags: []) | @F009 @AC-052 @FR-012 @US3-AS6 | passed | 00:00:05.2202645 |
| F005 | A final per-week Build yes/no period is Met with at least N Yes records(n: "04", records: "Yes for 2026-11-16 and Yes for 2026-11-18", state: "Failed", progress: "progress 2 of 3 times", __pickleIndex: "69", exampleTags: []) | @F005 @AC-017 @FR-014 @US2-AS7 | passed | 00:00:00.1147370 |
| F008 | Another registered user cannot use any use case of this slice on someone else's goal(n: "01", action: "excuses 2026-11-18 without a reason", __pickleIndex: "108", exampleTags: []) | @F008 @AC-072 @FR-021 @US5-AS1 | passed | 00:00:00.1719391 |
| F004 | Use cases check the acting user, the role, the identifier and the fields, in this order(n: "06", actingUser: "`f4.ac035.user.06@example.com`", action: "starts a new goal from `A4.035 06 Draft` with the "···, message: "\"This habit is not in the catalog.\"", __pickleIndex: "152", exampleTags: []) | @F004 @AC-035 @FR-023 | passed | 00:00:00.1717870 |
| F008 | A commitment that is already excused cannot be excused again(n: "02", time: "2026-11-14T10:00:00Z", __pickleIndex: "24", exampleTags: []) | @F008 @AC-013 @FR-002 | passed | 00:00:00.0996816 |
| F009 | An administrator cannot use any use case of this slice(n: "02", action: "ends the goal of `f9.ac085.02.a@example.com` with "···, __pickleIndex: "165", exampleTags: []) | @F009 @AC-085 @FR-023 @US5-AS2 | passed | 00:00:00.2163512 |
| F001 | The end of a block resets the count of failed sign-ins | @F001 @AC-018 @FR-008 @US2-AS7 | passed | 00:00:00.5066913 |
| F007 | A Failed result resets the current streak | @F007 @AC-009 @FR-003 @FR-004 @US2-AS1 | passed | 00:00:00.1338961 |
| F005 | The lowest and highest amounts are accepted and kept(n: "05", measurement: "duration 1 in hours", value: "1440", __pickleIndex: "29", exampleTags: []) | @F005 @AC-008 @FR-004 @FR-005 | passed | 00:00:00.0969893 |
| F004 | A new goal can start without a habit, but not be created without one | @F004 @AC-063 @FR-006 @FR-007 @US8-AS4 | passed | 00:00:00.0971873 |
| F005 | A record identifier that is not a record of the goal named in the call does not exist(n: "03", action: "changes a record identifier that belongs to no rec"···, __pickleIndex: "123", exampleTags: []) | @F005 @AC-032 @FR-005 @FR-017 @US3-AS7 | passed | 00:00:00.1040909 |
| F002 | Publishing a Draft makes it public | @F002 @AC-019 @FR-011 @US3-AS2 | passed | 00:00:00.0908887 |
| F009 | A change with a value that goal creation refuses is refused with its message(n: "01", settings: "no Build or Reduce, duration 15 minutes, fixed day"···, message: "\"Choose Build or Reduce.\"", __pickleIndex: "21", exampleTags: []) | @F009 @AC-011 @FR-003 @US1-AS9 | passed | 00:00:00.1068955 |
| F008 | A demo goal whose catalog habit is not Published is left out(n: "02", habits: "the catalog habits \"Meditation\" and \"Drinking w"···, goals: "no goal", __pickleIndex: "140", exampleTags: []) | @F008 @AC-081 @FR-031 | passed | 00:00:00.7032532 |
| F005 | Recording checks the acting user, the goal, the date, the value and the note in that order(n: "02", actor: "the administrator `f5.ac010.admin.<n>@example.com`", date: "2026-11-17", value: "no value", note: "a text of 501 characters", result: "\"Goals are for registered users.\"", __pickleIndex: "34", exampleTags: []) | @F005 @AC-010 @FR-005 @FR-018 @US1-AS7 | passed | 00:00:00.2526491 |
| F004 | Each field refusal of goal creation, with its message(n: "03", settings: "Build, yes/no with the amount 5, fixed days Monday", message: "\"A yes/no goal has no amount or unit.\"", __pickleIndex: "10", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1964740 |
| F005 | The first record of a Missed commitment that has a note: the note given is the note, no note keeps it(n: "04", action: "records 20 for 2026-11-18", note: "note \"Away for the weekend.\"", __pickleIndex: "282", exampleTags: []) | @F005 @AC-071 @FR-007 @US4-AS9 | passed | 00:00:00.1021802 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "07", second: "Build, count 1000 `pages`, 1 time per day", result: "\"Enter a whole number from 1 to 999.\"", __pickleIndex: "122", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0927961 |
| F007 | The overview puts goals with a Pending result first, then those with a Due result, each group in name and creation order | @F007 @AC-030 @FR-011 @US5-AS2 | passed | 00:00:00.1179353 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "14", settings: "Reduce, yes/no, 1 time per day", targetText: "\"at most once a day\"", __pickleIndex: "100", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.1040150 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "19", settings: "Reduce, yes/no, 2 times per day", records: "Yes, Yes and Yes for 2026-11-18", state: "Failed", progress: "progress 3 of at most 2", __pickleIndex: "255", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1011073 |
| F005 | A final per-week Build count period counts only the records that reach the amount(n: "04", records: "20 for 2026-11-16, 20 for 2026-11-17 and 20 for 20"···, state: "Met", progress: "progress 3 of 3 times", __pickleIndex: "73", exampleTags: []) | @F005 @AC-018 @FR-014 @US2-AS8 | passed | 00:00:00.1266758 |
| F001 | Registration refuses an email that is not valid(email: "\"ana @example.com\"", whyItIsNotValid: "a space inside", __pickleIndex: "16", exampleTags: []) | @F001 @AC-004 @FR-003 @US1-AS5 | passed | 00:00:00.0010226 |
| F009 | Demo goal-change loading without a valid demo password creates nothing(n: "01", password: "with no demo password", result: "no demo password configured", __pickleIndex: "190", exampleTags: []) | @F009 @AC-093 @FR-031 @US6-AS4 | passed | 00:00:00.5934170 |
| F004 | Use cases check the acting user, the role, the identifier and the fields, in this order(n: "07", actingUser: "`f4.ac035.admin.07@example.com`", action: "starts a new goal from `A4.035 07 Draft` with the "···, message: "\"Goals are for registered users.\"", __pickleIndex: "153", exampleTags: []) | @F004 @AC-035 @FR-023 | passed | 00:00:00.1887050 |
| F005 | The history's range has 1 to 366 days and is checked after the goal(n: "06", actor: "the anonymous visitor", first: "2026-11-16", last: "2027-11-17", result: "the result is \"You are not signed in.\"", __pickleIndex: "166", exampleTags: []) | @F005 @AC-043 @FR-009 @FR-018 @US5-AS4 | passed | 00:00:00.1821277 |
| F007 | demo5's reports on a Wednesday run(n: "03", goal: "\"Walking, 30 min, 3 days a week\"", consistency: "\"82% (29 of 35)\"", current: "\"7 commitments\"", longest: "\"15 commitments\"", bars: "14", __pickleIndex: "84", exampleTags: []) | @F007 @AC-048 @FR-032 @US8-AS8 | passed | 00:00:00.6041016 |
| F008 | The trend of a per-day goal marks its Paused days | @F008 @AC-061 @FR-016 | passed | 00:00:00.1427571 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "13", settings: "Reduce, duration 30 minutes, 1 time per day", records: "20 and 11 for 2026-11-18", state: "Failed", progress: "progress total 31 of at most 30", __pickleIndex: "249", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1126190 |
| F008 | An excused commitment leaves the Pending count and the Today list | @F008 @AC-068 @FR-019 @US4-AS3 | passed | 00:00:00.1948072 |
| F009 | A new attempt can start on an Unpublished catalog habit | @F009 @AC-064 @FR-012 | passed | 00:00:00.6325313 |
| F004 | A second change replaces a version not yet begun, and follows a version already in effect(n: "02", schedule: "1 time per day", startDate: "2026-11-16", from: "2026-11-18", to: "2026-11-20", versions: "the time zone `Asia/Tokyo` from 2026-11-20 and no "···, entries: "2026-11-18 from `2026-11-17T22:00:00Z` to `2026-11"···, __pickleIndex: "269", exampleTags: []) | @F004 @AC-081 @FR-026 @US10-AS10 | passed | 00:00:00.1149852 |
| F005 | Recording checks the acting user, the goal, the date, the value and the note in that order(n: "04", actor: "`f5.ac010.owner.<n>@example.com`", date: "2026-11-17", value: "no value", note: "a text of 501 characters", result: "\"Nothing is scheduled on this date.\"", __pickleIndex: "36", exampleTags: []) | @F005 @AC-010 @FR-005 @FR-018 @US1-AS7 | passed | 00:00:00.2647696 |
| F001 | Administrator creation without an email or a password configures nothing(email: "\"fourth.admin@example.com\"", password: "absent", __pickleIndex: "64", exampleTags: []) | @F001 @AC-043 @FR-014 @US4-AS4 @US4-AS5 | passed | 00:00:00.0008687 |
| F007 | The dashboard and the overview contain only the acting user's goals | @F007 @AC-040 @FR-014 @US7-AS2 | passed | 00:00:00.1895146 |
| F007 | Around a clock change forward, a grace period ends at 01:00 local time and a 23-hour day counts once(n: "01", read: "2026-03-30T22:59:59Z", consistency: "\"100% (5 of 5)\"", current: "\"5 commitments\"", date: "2026-03-28", state: "Pending", __pickleIndex: "109", exampleTags: []) | @F007 @AC-061 @FR-001 @FR-003 @FR-008 | passed | 00:00:00.1203668 |
| F005 | A demo goal is left out when its catalog habit is not Published, and the results stay the same(n: "03", habits: "a Draft `Reading`, a Draft `Sugar` and a Draft `Yo"···, goals: "empty", __pickleIndex: "219", exampleTags: []) | @F005 @AC-060 @FR-030 | passed | 00:00:00.5534131 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "08", settings: "Build, duration 2 hours, 3 times per day", targetText: "\"2 h, 3 times a day\"", __pickleIndex: "94", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.1010423 |
| F002 | Field checks come in a fixed order(n: "06", fields: "the name `A029 06 Taken`, the category Body, the i"···, result: "\"Choose an icon.\"", __pickleIndex: "84", exampleTags: []) | @F002 @AC-029 @FR-005 @FR-016 | passed | 00:00:00.0832309 |
| F001 | Demo loading accepts a demo password at the lower bound of the password rule | @F001 @AC-058 @FR-002 @FR-016 | passed | 00:00:00.4681472 |
| F005 | A record belongs to the week of its date, not to the week of the instant it is saved(n: "01", time: "`2026-11-22T23:59:59Z`", date: "2026-11-22", state: "Due", firstWeek: "records (2026-11-22, Yes)", secondWeek: "no record", __pickleIndex: "130", exampleTags: []) | @F005 @AC-034 @FR-001 @FR-009 | passed | 00:00:00.1028342 |
| F002 | Field checks refuse a custom habit with the same messages(n: "02", name: "a name of 61 characters with the prefix `Habit`", description: "none", category: "Body", intent: "Build", icon: "`droplet`", result: "\"The name can have at most 60 characters.\"", __pickleIndex: "220", exampleTags: []) | @F002 @AC-056 @FR-005 @US4-AS10 | passed | 00:00:00.0943889 |
| F009 | An ended goal is not tracked in the catalog | @F009 @AC-078 @FR-020 @US4-AS5 | passed | 00:00:00.5846114 |
| F001 | Registration refuses an email that is not valid(email: "\"ana@.example.com\"", whyItIsNotValid: "empty domain part before two non-empty ones", __pickleIndex: "14", exampleTags: []) | @F001 @AC-004 @FR-003 @US1-AS5 | passed | 00:00:00.0015464 |
| F008 | An Upcoming commitment cannot be excused, also with a reason that is too long(n: "03", time: "2026-11-12T10:00:00Z", reason: "`x` repeated 201 times", result: "\"You cannot excuse a commitment that has not begu"···, __pickleIndex: "15", exampleTags: []) | @F008 @AC-008 @FR-002 @US1-AS5 | passed | 00:00:00.1031881 |
| F009 | A record on the ending date is not counted | @F009 @AC-039 @FR-008 | passed | 00:00:00.1420457 |
| F002 | Field checks refuse a catalog habit with a message per field(n: "07", name: "`A027 07 No icon`", description: "none", category: "Body", intent: "Build", icon: "none", result: "\"Choose an icon.\"", __pickleIndex: "76", exampleTags: []) | @F002 @AC-027 @FR-003 @FR-005 @US3-AS10 | passed | 00:00:00.0892631 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "29", settings: "Reduce, duration 60 minutes, 1 time per week", records: "30 for 2026-11-16 and 30 for 2026-11-18", state: "Met", progress: "progress total 60 of at most 60", __pickleIndex: "265", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1168569 |
| F009 | The demo dates, settings, states and notes of `demo7@example.com` | @F009 @AC-091 @FR-031 @US6-AS2 | passed | 00:00:00.7344121 |
| F004 | A suggested starting goal position the habit does not have is refused(n: "01", position: "4", __pickleIndex: "4", exampleTags: []) | @F004 @AC-004 @FR-007 @US1-AS4 | passed | 00:00:00.1793281 |
| F004 | Another user's goal does not exist for them(n: "04", action: "reads the evaluation calendar from 2026-11-18 to 2"···, goal: "an identifier that the test creates and that belon"···, __pickleIndex: "127", exampleTags: []) | @F004 @AC-029 @FR-020 @US3-AS1 | passed | 00:00:00.2671019 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "17", settings: "Reduce, yes/no, 2 times per week", records: "Yes for 2026-11-16, Yes for 2026-11-17 and Yes for"···, state: "Failed", progress: "progress 3 of at most 2", __pickleIndex: "253", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1187930 |
| F009 | A new attempt with new settings that starts later | @F009 @AC-048 @FR-004 @FR-005 @FR-012 @FR-014 @US3-AS4 | passed | 00:00:00.1558884 |
| F004 | A per-week goal has one evaluation period per Monday-to-Sunday week, from its first full week(n: "03", startDate: "2026-11-18", from: "2026-11-18", to: "2026-11-22", periods: "no period", __pickleIndex: "158", exampleTags: []) | @F004 @AC-038 @FR-013 @US4-AS3 | passed | 00:00:00.0995253 |
| F004 | A habit that is not a Published catalog habit is refused as a catalog habit(n: "01", action: "starts a new goal from", habit: "`A4.014 01 Draft`", __pickleIndex: "72", exampleTags: []) | @F004 @AC-014 @FR-008 @US1-AS8 | passed | 00:00:00.1766127 |
| F002 | The list of suggested starting goals is checked for its length first, then for its mark(n: "03", count: "6", marks: "none marked", result: "\"A habit can have at most 5 suggested starting go"···, after: "no suggested starting goal", __pickleIndex: "111", exampleTags: []) | @F002 @AC-035 @FR-006 @US3-AS15 | passed | 00:00:00.0931696 |
| F009 | The dashboard keeps an ended goal's Pending entries and nothing else of it | @F009 @AC-072 @FR-019 @US4-AS2 | passed | 00:00:00.2153681 |
| F009 | The starting values of a new attempt copy the last settings and start after the ending date(n: "02", time: "2026-11-16T11:00:00Z", start: "2026-11-17", __pickleIndex: "89", exampleTags: []) | @F009 @AC-044 @FR-011 @US3-AS1 | passed | 00:00:00.1310164 |
| F001 | Registration refuses an email that is not valid(email: "\"ana@@example.com\"", whyItIsNotValid: "two \"@\"", __pickleIndex: "17", exampleTags: []) | @F001 @AC-004 @FR-003 @US1-AS5 | passed | 00:00:00.0008905 |
| F005 | A final per-day Reduce count period is Met when its total is within the limit(n: "01", records: "0 for 2026-11-18 and 1 for 2026-11-18", state: "Met", progress: "progress total 1 of at most 1", __pickleIndex: "75", exampleTags: []) | @F005 @AC-019 @FR-014 @US2-AS9 | passed | 00:00:00.0988570 |
| F004 | Goal creation gives the first refusal in FR-006 order(n: "05", goal: "on `A4.008 05 Reading` with Build, count 0 with no"···, message: "\"Enter a whole number from 1 to 999.\"", __pickleIndex: "34", exampleTags: []) | @F004 @AC-008 @FR-006 @FR-023 | passed | 00:00:00.1667443 |
| F007 | Two goals on the same habit have their own figures and nothing combines them | @F007 @AC-008 @FR-010 @US1-AS7 | passed | 00:00:00.1916020 |
| F005 | A note given with a record is the note; no note leaves it unchanged(n: "04", action: "records Yes for 2026-11-18 with the note \"Better "···, note: "the note \"Better today.\"", __pickleIndex: "141", exampleTags: []) | @F005 @AC-037 @FR-007 @US4-AS3 | passed | 00:00:00.1020698 |
| F009 | Demo goal-change loading without a valid demo password creates nothing(n: "02", password: "with the demo password `abc`", result: "demo password does not meet the password rule", __pickleIndex: "191", exampleTags: []) | @F009 @AC-093 @FR-031 @US6-AS4 | passed | 00:00:00.6043183 |
| F009 | A change with a value that goal creation refuses is refused with its message(n: "13", settings: "Build, duration 15 minutes, 3 times with no period", message: "\"Choose per day or per week.\"", __pickleIndex: "33", exampleTags: []) | @F009 @AC-011 @FR-003 @US1-AS9 | passed | 00:00:00.1057968 |
| F008 | Resuming a commitment-based goal makes today's commitment Due again | @F008 @AC-032 @FR-010 @US2-AS11 | passed | 00:00:00.1143673 |
| F005 | The history gives every commitment of the range in date order, each with its state at the supplied time | @F005 @AC-042 @FR-009 @FR-010 @US5-AS1 | passed | 00:00:00.1156981 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "07", settings: "Build, yes/no, 1 time per week", targetText: "\"once a week\"", __pickleIndex: "93", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.1033925 |
| F007 | "This week" follows the account's time zone, also for days of an older version(n: "01", read: "2026-11-15T21:59:59Z", missed: "1", entries: "(the goal, 2026-11-13, Pending, grace ends 2026-11"···, __pickleIndex: "122", exampleTags: []) | @F007 @AC-067 @FR-012 @US6-AS4 | passed | 00:00:00.1689810 |
| F007 | "Missed this week" starts on Monday at 00:00 in the account's time zone and includes the previous Friday(n: "03", zone: "`Europe/Kyiv`", read: "2026-11-15T21:59:59Z", missed: "2026-11-12", pending: "2026-11-13", __pickleIndex: "56", exampleTags: []) | @F007 @AC-034 @FR-012 @US6-AS4 | passed | 00:00:00.1089960 |
| F001 | Administrator creation checks for a missing password before it looks for an existing administrator | @F001 @AC-051 @FR-014 | passed | 00:00:00.5416969 |
| F005 | A note has at most 500 characters(n: "01", action: "saves the note a text of 501 characters for 2026-1"···, result: "the result is \"The note can have at most 500 char"···, __pickleIndex: "146", exampleTags: []) | @F005 @AC-038 @FR-005 @FR-007 @US4-AS4 | passed | 00:00:00.1078423 |
| F008 | Cancelling just before and on a pause's first day(n: "01", time: "2026-11-16T23:59:59Z", result: "\"pause cancelled\"", __pickleIndex: "82", exampleTags: []) | @F008 @AC-050 @FR-011 | passed | 00:00:00.0925030 |
| F001 | Registration accepts the shortest valid email and a domain of three parts(email: "\"ana@sub.example.com\"", __pickleIndex: "22", exampleTags: []) | @F001 @AC-005 @FR-001 @FR-003 | passed | 00:00:00.0980885 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "02", second: "Build, no measurement, 1 time per day", result: "\"Choose how it is measured.\"", __pickleIndex: "117", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0921532 |
| F005 | Progress is given at any state, as the goal's kind of target counts it(n: "04", settings: "Reduce, yes/no, 1 time per day", records: "Yes, Yes and No for 2026-11-18", progress: "progress 2 of at most 1", __pickleIndex: "170", exampleTags: []) | @F005 @AC-044 @FR-014 @US5-AS2 | passed | 00:00:00.1142159 |
| F002 | Custom-habit names and descriptions are trimmed before they are checked and stored(n: "04", name: "`\"Long\"`", description: "`\"  \"` + a text of 500 characters + `\"  \"` (50"···, storedName: "`Long`", storedDescription: "the 500-character description", __pickleIndex: "259", exampleTags: []) | @F002 @AC-073 @FR-004 @FR-005 | passed | 00:00:00.0962269 |
| F005 | The history's range has 1 to 366 days and is checked after the goal(n: "03", actor: "`f5.ac043.owner.<n>@example.com`", first: "2026-11-16", last: "2027-11-17", result: "the result is \"Choose a range of 1 to 366 days.\"", __pickleIndex: "163", exampleTags: []) | @F005 @AC-043 @FR-009 @FR-018 @US5-AS4 | passed | 00:00:00.1791306 |
| F009 | A pause does not block a change | @F009 @AC-019 @FR-001 @US1-AS14 | passed | 00:00:00.1379045 |
| F002 | Custom habits never appear in browsing, for any audience(n: "03", actingUser: "the administrator `ac006.admin.03@example.com`", __pickleIndex: "16", exampleTags: []) | @F002 @AC-006 @FR-024 @US1-AS6 | passed | 00:00:00.2584376 |
| F005 | A final per-week Build count period counts only the records that reach the amount(n: "02", records: "20 for 2026-11-16, 25 for 2026-11-17, 12 for 2026-"···, state: "Met", progress: "progress 3 of 3 times", __pickleIndex: "71", exampleTags: []) | @F005 @AC-018 @FR-014 @US2-AS8 | passed | 00:00:00.1150668 |
| F002 | Field checks refuse a catalog habit with a message per field(n: "05", name: "`A027 05 No category`", description: "none", category: "none", intent: "Build", icon: "`book-open`", result: "\"Choose a category.\"", __pickleIndex: "74", exampleTags: []) | @F002 @AC-027 @FR-003 @FR-005 @US3-AS10 | passed | 00:00:00.0851242 |
| F004 | Demo loading results name the demo email but never a goal, habit or account name | @F004 @AC-068 @FR-040 @US9-AS4 | passed | 00:00:00.3701053 |
| F002 | A new catalog habit is a Draft that the public catalog does not show | @F002 @AC-018 @FR-011 @FR-012 @US3-AS1 | passed | 00:00:00.1062999 |
| F007 | Around a clock change back, a grace period ends at 23:00 local time and a 25-hour day counts once(n: "01", read: "2026-10-26T21:59:59Z", consistency: "\"100% (4 of 4)\"", current: "\"4 commitments\"", date: "2026-10-24", state: "Pending", __pickleIndex: "102", exampleTags: []) | @F007 @AC-057 @FR-001 @FR-003 @FR-008 | passed | 00:00:00.1135641 |
| F005 | The anonymous visitor gets "You are not signed in." from every use case of this slice(n: "06", useCase: "recordable now", __pickleIndex: "206", exampleTags: []) | @F005 @AC-050 @FR-018 @US6-AS4 | passed | 00:00:00.1073642 |
| F009 | An ending has no time of making of its own | @F009 @AC-043 @FR-026 | passed | 00:00:00.1359228 |
| F009 | A new attempt with a value that goal creation refuses is refused with its message(n: "10", settings: "Build, duration 10 minutes, no schedule", date: "2026-11-18", message: "\"Choose fixed days or how many times.\"", __pickleIndex: "115", exampleTags: []) | @F009 @AC-053 @FR-012 @US3-AS6 | passed | 00:00:00.1421061 |
| F004 | Registration keeps a named browser time zone, and otherwise gives the default(n: "15", browserTimeZone: "the browser time zone `America/Argentina/Buenos_Ai"···, timeZone: "`America/Argentina/Buenos_Aires`", __pickleIndex: "236", exampleTags: []) | @F004 @AC-070 @FR-019 @FR-024 @FR-025 @US10-AS1 @US10-AS2 | passed | 00:00:00.0934247 |
| F009 | Another registered user cannot use any use case of this slice on someone else's goal(n: "05", action: "reads the attempts of the goal of `f9.ac084.05.a@e"···, __pickleIndex: "162", exampleTags: []) | @F009 @AC-084 @FR-022 @US5-AS1 | passed | 00:00:00.2251983 |
| F002 | The text and kind of a suggested starting goal follow fixed rules(n: "06", fields: "Build, count 10 `pages`, fixed day Saturday", text: "\"10 pages, once a week\"", kind: "\"Count · fixed days Sat\"", __pickleIndex: "33", exampleTags: []) | @F002 @AC-015 @FR-017 @US2-AS3 | passed | 00:00:00.0922288 |
| F004 | Registration keeps a named browser time zone, and otherwise gives the default(n: "04", browserTimeZone: "the browser time zone `FLE Standard Time`", timeZone: "`UTC`", __pickleIndex: "225", exampleTags: []) | @F004 @AC-070 @FR-019 @FR-024 @FR-025 @US10-AS1 @US10-AS2 | passed | 00:00:00.0949412 |
| F008 | Cancelling the upcoming pause that paused the current week makes the week Due again | @F008 @AC-047 @FR-011 @FR-024 | passed | 00:00:00.1098775 |
| F002 | The text and kind of a suggested starting goal follow fixed rules(n: "01", fields: "Build, duration 30 minutes, fixed days Monday to S"···, text: "\"30 min daily\"", kind: "\"Duration · fixed days every day\"", __pickleIndex: "28", exampleTags: []) | @F002 @AC-015 @FR-017 @US2-AS3 | passed | 00:00:00.0944446 |
| F005 | A commitment in the old time zone becomes final, and is corrected, at the end of its own grace period(n: "02", time: "`2026-11-19T22:00:00Z`", state: "Met", correction: "a correction", __pickleIndex: "120", exampleTags: []) | @F005 @AC-031 @FR-006 @FR-015 @US3-AS6 | passed | 00:00:00.1099873 |
| F005 | After a move east, the old and the new day are both Due while they overlap(n: "01", time: "`2026-11-18T23:00:00Z`", entries: "2026-11-19 from `2026-11-18T22:00:00Z` to `2026-11"···, __pickleIndex: "181", exampleTags: []) | @F005 @AC-046 @FR-011 @US5-AS3 | passed | 00:00:00.1122094 |
| F009 | Recording the earlier attempt's Pending date counts in that attempt only | @F009 @AC-060 @FR-014 @FR-025 @US3-AS12 | passed | 00:00:00.1390332 |
| F004 | Browsing and details without an acting user give the slice 2 result | @F004 @AC-056 @FR-019 @FR-031 | passed | 00:00:00.1725812 |
| F004 | Starting from a custom habit gives only Build or Reduce from its intent(n: "02", intent: "Reduce", __pickleIndex: "182", exampleTags: []) | @F004 @AC-046 @FR-007 @US5-AS1 | passed | 00:00:00.1036422 |
| F008 | Removing an excusal that does not exist(n: "01", date: "2026-11-11", state: "Pending", __pickleIndex: "34", exampleTags: []) | @F008 @AC-019 @FR-004 | passed | 00:00:00.1027148 |
| F002 | The list of suggested starting goals is checked for its length first, then for its mark(n: "05", count: "5", marks: "the third marked", result: "success", after: "5 suggested starting goals, the third marked", __pickleIndex: "113", exampleTags: []) | @F002 @AC-035 @FR-006 @US3-AS15 | passed | 00:00:00.1001096 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "18", settings: "Reduce, yes/no, fixed days Monday to Friday", targetText: "\"avoided on Mon–Fri\"", __pickleIndex: "104", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.0885509 |
| F009 | Another registered user cannot use any use case of this slice on someone else's goal(n: "06", action: "reads attempt 1 of the goal of `f9.ac084.06.a@exam"···, __pickleIndex: "163", exampleTags: []) | @F009 @AC-084 @FR-022 @US5-AS1 | passed | 00:00:00.2212619 |
| F004 | Goal creation gives the first refusal in FR-006 order(n: "07", goal: "on `A4.008 07 Reading` with Build, count 20 with a"···, message: "\"The unit can have at most 20 characters.\"", __pickleIndex: "36", exampleTags: []) | @F004 @AC-008 @FR-006 @FR-023 | passed | 00:00:00.1863536 |
| F007 | demo5 has one result Missed this week on every weekday(n: "03", run: "2026-11-18T10:00:00Z", date: "2026-11-15", __pickleIndex: "94", exampleTags: []) | @F007 @AC-053 @FR-032 @FR-012 @US8-AS11 | passed | 00:00:00.5843626 |
| F004 | After a move east, a commitment in progress is still the next one(n: "03", time: "`2026-11-19T05:00:00Z`", next: "2026-11-20", __pickleIndex: "265", exampleTags: []) | @F004 @AC-078 @FR-014 @FR-026 | passed | 00:00:00.1005527 |
| F009 | A change with a value that goal creation refuses is refused with its message(n: "03", settings: "Build, yes/no with the amount 5, fixed days on all"···, message: "\"A yes/no goal has no amount or unit.\"", __pickleIndex: "23", exampleTags: []) | @F009 @AC-011 @FR-003 @US1-AS9 | passed | 00:00:00.1018771 |
| F005 | Around a clock change the grace period lasts exactly 48 elapsed hours(n: "01", createdAt: "`2026-10-24T08:00:00Z`", date: "2026-10-24", time: "`2026-10-26T20:59:59Z`", start: "`2026-10-23T21:00:00Z`", end: "`2026-10-24T21:00:00Z`", entry: "Pending, grace ends `2026-10-26T21:00:00Z` (23:00 "···, __pickleIndex: "102", exampleTags: []) | @F005 @AC-023 @FR-016 @US2-AS13 | passed | 00:00:00.1312835 |
| F007 | A goal that has not started has streaks of 0, no recent results and no trend(n: "01", settings: "Build, yes/no, 1 time per day", start: "2026-11-25", streak: "\"0 days\"", __pickleIndex: "32", exampleTags: []) | @F007 @AC-015 @FR-004 @FR-005 @FR-006 @US2-AS7 | passed | 00:00:00.0918178 |
| F007 | Around a clock change forward, a grace period ends at 01:00 local time and a 23-hour day counts once(n: "03", read: "2026-03-31T22:00:00Z", consistency: "\"85% (6 of 7)\"", current: "\"1 commitment\"", date: "2026-03-29", state: "Met", __pickleIndex: "111", exampleTags: []) | @F007 @AC-061 @FR-001 @FR-003 @FR-008 | passed | 00:00:00.1176696 |
| F005 | A commitment is Upcoming before its start instant and Due from it(n: "03", time: "`2026-11-19T00:00:00Z`", first: "Pending, grace ends `2026-11-21T00:00:00Z`", second: "Due, grace ends `2026-11-22T00:00:00Z`", __pickleIndex: "43", exampleTags: []) | @F005 @AC-012 @FR-010 @US2-AS1 | passed | 00:00:00.1061210 |
| F005 | An evaluation period takes at most 50 records, but its records can still be changed or deleted(n: "01", action: "records Yes for 2026-11-18", result: "the result is \"This evaluation period already has"···, __pickleIndex: "125", exampleTags: []) | @F005 @AC-033 @FR-003 @FR-005 | passed | 00:00:00.2435897 |
| F009 | Excusals and records of an ended attempt's dates keep working(n: "03", action: "changes the record of 2026-11-12 to 5", date: "2026-11-12", entry: "Failed, record 5", __pickleIndex: "83", exampleTags: []) | @F009 @AC-040 @FR-010 | passed | 00:00:00.1495854 |
| F007 | Every streak carries the unit of its goal, singular for 1(n: "04", settings: "Build, yes/no, 1 time per week", created: "2026-10-26T08:00:00Z", start: "2026-10-26", yes: "2026-11-02", read: "2026-11-11T10:00:00Z", streak: "\"1 week\"", number: "1", unit: "\"week\"", __pickleIndex: "26", exampleTags: []) | @F007 @AC-014 @FR-004 @US2-AS6 | passed | 00:00:00.0914194 |
| F002 | Publish and unpublish check the acting user and the role before the identifier(n: "02", actingUser: "the registered user `ac046.user.02@example.com`", action: "unpublishes", result: "\"Only administrators can manage the catalog.\"", __pickleIndex: "194", exampleTags: []) | @F002 @AC-046 @FR-016 | passed | 00:00:00.0849250 |
| F004 | Values that do not belong to the chosen measurement or schedule are neither refused nor stored(n: "05", submitted: "Build, yes/no, 2 times per day, with the fixed day"···, stored: "2 times per day, no fixed days", targetText: "\"2 times a day\"", __pickleIndex: "70", exampleTags: []) | @F004 @AC-013 @FR-002 @FR-006 | passed | 00:00:00.1833875 |
| F004 | Goal creation gives the first refusal in FR-006 order(n: "10", goal: "on `A4.008 10 Reading` with Build, yes/no, 21 time"···, message: "\"Enter a number of times from 1 to 20.\"", __pickleIndex: "39", exampleTags: []) | @F004 @AC-008 @FR-006 @FR-023 | passed | 00:00:00.1664793 |
| F005 | After a move east, the old and the new day are both Due while they overlap(n: "02", time: "`2026-11-19T05:00:00Z`", entries: "2026-11-19, Due, grace ends `2026-11-21T22:00:00Z`"···, __pickleIndex: "182", exampleTags: []) | @F005 @AC-046 @FR-011 @US5-AS3 | passed | 00:00:00.1077939 |
| F007 | A commitment-based yes/no goal has one bar per week with its commitments as the target | @F007 @AC-025 @FR-006 @US4-AS5 | passed | 00:00:00.1115624 |
| F002 | Publish and unpublish check the acting user and the role before the identifier(n: "01", actingUser: "the registered user `ac046.user.01@example.com`", action: "publishes", result: "\"Only administrators can manage the catalog.\"", __pickleIndex: "193", exampleTags: []) | @F002 @AC-046 @FR-016 | passed | 00:00:00.0884239 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "04", second: "Build, yes/no with the unit `pages`, 1 time per da"···, result: "\"A yes/no suggested starting goal has no amount o"···, __pickleIndex: "119", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0927468 |
| F009 | A second change before the first takes effect replaces the waiting version | @F009 @AC-006 @FR-002 @US1-AS6 | passed | 00:00:00.1125875 |
| F002 | Field checks refuse a custom habit with the same messages(n: "01", name: "`\"   \"`", description: "none", category: "Body", intent: "Build", icon: "`droplet`", result: "\"Enter a name.\"", __pickleIndex: "219", exampleTags: []) | @F002 @AC-056 @FR-005 @US4-AS10 | passed | 00:00:00.0940796 |
| F008 | The earlier demo accounts get no excusal and no pause | @F008 @AC-082 @FR-030 @US6-AS5 | passed | 00:00:00.8569462 |
| F004 | A day or week with a clock change keeps local midnights and lasts 23 or 25 hours(n: "03", schedule: "1 time per day", date: "2027-03-28", entry: "2027-03-28 from `2027-03-27T22:00:00Z` to `2027-03"···, __pickleIndex: "166", exampleTags: []) | @F004 @AC-040 @FR-012 @FR-013 @US4-AS5 | passed | 00:00:00.0987194 |
| F007 | Every streak carries the unit of its goal, singular for 1(n: "06", settings: "Build, yes/no, 1 time per week", created: "2026-10-26T08:00:00Z", start: "2026-10-26", yes: "no date", read: "2026-11-11T10:00:00Z", streak: "\"0 weeks\"", number: "0", unit: "\"weeks\"", __pickleIndex: "28", exampleTags: []) | @F007 @AC-014 @FR-004 @US2-AS6 | passed | 00:00:00.0890117 |
| F009 | A change with a value that goal creation refuses is refused with its message(n: "06", settings: "Reduce, count 1000 `sweets`, fixed days on all sev"···, message: "\"Enter a whole number from 0 to 999.\"", __pickleIndex: "26", exampleTags: []) | @F009 @AC-011 @FR-003 @US1-AS9 | passed | 00:00:00.1232635 |
| F004 | Registration keeps a named browser time zone, and otherwise gives the default(n: "05", browserTimeZone: "the browser time zone `Etc/GMT+3`", timeZone: "`UTC`", __pickleIndex: "226", exampleTags: []) | @F004 @AC-070 @FR-019 @FR-024 @FR-025 @US10-AS1 @US10-AS2 | passed | 00:00:00.0907397 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "21", settings: "Build, duration 20 minutes, 1 time per day", records: "21 for 2026-11-18", state: "Met", progress: "progress 1 of 1 times", __pickleIndex: "257", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1170806 |
| F002 | The list of suggested starting goals is checked for its length first, then for its mark(n: "02", count: "2", marks: "both marked", result: "\"Mark one suggested starting goal for the card.\"", after: "no suggested starting goal", __pickleIndex: "110", exampleTags: []) | @F002 @AC-035 @FR-006 @US3-AS15 | passed | 00:00:00.0828086 |
| F005 | The recent notes are the 5 with the latest dates, newest first, each with its state | @F005 @AC-040 @FR-008 @US4-AS6 | passed | 00:00:00.1305652 |
| F002 | Field checks refuse a custom habit with the same messages(n: "04", name: "`No category`", description: "none", category: "none", intent: "Build", icon: "`droplet`", result: "\"Choose a category.\"", __pickleIndex: "222", exampleTags: []) | @F002 @AC-056 @FR-005 @US4-AS10 | passed | 00:00:00.0860076 |
| F004 | The Home date is today in the account's time zone, in English whatever the culture(n: "03", culture: "`de-DE`", __pickleIndex: "288", exampleTags: []) | @F004 @AC-088 @FR-029 @US11-AS5 | passed | 00:00:00.0999085 |
| F009 | Attempts with the same ending date are ordered by name | @F009 @AC-076 @FR-015 | passed | 00:00:00.1297479 |
| F002 | Field checks come in a fixed order(n: "01", fields: "the name `\"   \"`, no category and no icon", result: "\"Enter a name.\"", __pickleIndex: "79", exampleTags: []) | @F002 @AC-029 @FR-005 @FR-016 | passed | 00:00:00.0965517 |
| F004 | A catalog habit without suggested starting goals gives only Build or Reduce from its intent | @F004 @AC-003 @FR-007 @US1-AS3 | passed | 00:00:00.1696755 |
| F002 | Field checks come in a fixed order(n: "09", fields: "the name `a029 09 taken`, the category Body, the i"···, result: "\"A catalog habit with this name already exists.\"", __pickleIndex: "87", exampleTags: []) | @F002 @AC-029 @FR-005 @FR-016 | passed | 00:00:00.0990091 |
| F004 | A fixed-days goal has one commitment per scheduled day, from midnight to midnight in its time zone | @F004 @AC-036 @FR-003 @FR-011 @FR-012 @FR-013 @US4-AS1 @US10-AS3 | passed | 00:00:00.0992431 |
| F007 | A Pending result that becomes Missed resets the streak at its grace end | @F007 @AC-013 @FR-003 @FR-008 @US2-AS5 | passed | 00:00:00.1448992 |
| F007 | A goal that has not started has streaks of 0, no recent results and no trend(n: "02", settings: "Build, yes/no, 1 time per week", start: "2026-11-30", streak: "\"0 weeks\"", __pickleIndex: "33", exampleTags: []) | @F007 @AC-015 @FR-004 @FR-005 @FR-006 @US2-AS7 | passed | 00:00:00.1059363 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "06", settings: "Build, yes/no, fixed days Sunday", targetText: "\"once a week\"", __pickleIndex: "92", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.0943206 |
| F008 | Another registered user cannot use any use case of this slice on someone else's goal(n: "03", action: "pauses the goal from 2026-11-28 until 2026-11-29 w"···, __pickleIndex: "110", exampleTags: []) | @F008 @AC-072 @FR-021 @US5-AS1 | passed | 00:00:00.1857051 |
| F002 | Details of a habit that is not Published give the same refusal to every audience(n: "05", actingUser: "the registered user `ac016.user.05@example.com`", habit: "`A016 05 Old habit`", __pickleIndex: "48", exampleTags: []) | @F002 @AC-016 @FR-010 @US2-AS4 | passed | 00:00:00.1810163 |
| F004 | The next commitment is the first commitment that has not ended(n: "03", time: "`2026-11-18T23:59:59Z`", next: "2026-11-18", __pickleIndex: "116", exampleTags: []) | @F004 @AC-023 @FR-014 @US2-AS2 | passed | 00:00:00.0911436 |
| F009 | The changed settings and name take effect at midnight(n: "01", time: "2026-11-11T23:59:59Z", name: "`Reading, 15 min daily`", inEffect: "Build, duration 15 minutes, fixed days on all seve"···, later: "the later settings Build, duration 20 minutes, fix"···, __pickleIndex: "1", exampleTags: []) | @F009 @AC-002 @FR-004 @FR-005 @US1-AS2 | passed | 00:00:00.1006091 |
| F008 | Another registered user cannot use any use case of this slice on someone else's goal(n: "06", action: "reads the pauses of the goal", __pickleIndex: "113", exampleTags: []) | @F008 @AC-072 @FR-021 @US5-AS1 | passed | 00:00:00.1914537 |
| F002 | A catalog-habit name is taken in every state, ignoring case and spaces(n: "04", state: "Draft", action: "edits `A026 04 Other`", __pickleIndex: "67", exampleTags: []) | @F002 @AC-026 @FR-004 @FR-005 @US3-AS9 | passed | 00:00:00.0985690 |
| F004 | Reading a custom habit gives the number of goals that use it | @F004 @AC-051 @FR-035 | passed | 00:00:00.1058439 |
| F004 | A custom habit that goals use cannot be deleted | @F004 @AC-048 @FR-035 @US5-AS3 | passed | 00:00:00.1183903 |
| F009 | Ending a per-week goal mid-week leaves the week in progress out of the attempt | @F009 @AC-034 @FR-008 @US2-AS11 | passed | 00:00:00.1156859 |
| F005 | Changing a record checks the record, the value and the note as recording does, and stores only what belongs to the measurement(n: "06", measurement: "count 5 `pages`", before: "5", change: "the record of 2026-11-18 to 3 with the note a text"···, result: "the result is \"The note can have at most 500 char"···, __pickleIndex: "230", exampleTags: []) | @F005 @AC-064 @FR-004 @FR-005 @FR-006 @FR-007 | passed | 00:00:00.1103421 |
| F005 | A demo goal is left out when its catalog habit is not Published, and the results stay the same(n: "01", habits: "a Published `Yoga`, a Draft `Reading` and an Unpub"···, goals: "exactly one goal, on the catalog habit `Yoga`, Bui"···, __pickleIndex: "217", exampleTags: []) | @F005 @AC-060 @FR-030 | passed | 00:00:00.5944487 |
| F007 | An anonymous visitor and an administrator are refused by every use case of this slice(n: "08", actor: "the administrator `f7.ac041.admin.08@example.com`", useCase: "the dashboard", result: "\"Goals are for registered users.\"", __pickleIndex: "72", exampleTags: []) | @F007 @AC-041 @FR-015 @FR-007 @US7-AS3 @US7-AS4 | passed | 00:00:00.1815561 |
| F009 | A change with a value that goal creation refuses is refused with its message(n: "11", settings: "Build, duration 15 minutes, fixed days with no day", message: "\"Choose at least one day.\"", __pickleIndex: "31", exampleTags: []) | @F009 @AC-011 @FR-003 @US1-AS9 | passed | 00:00:00.0955377 |
| F005 | A final Reduce count commitment is Met at or below its limit and Failed above it(n: "05", count: "count 0 `cigarettes`", value: "0", state: "Met", __pickleIndex: "60", exampleTags: []) | @F005 @AC-015 @FR-014 @US2-AS5 | passed | 00:00:00.0967580 |
| F008 | The trend of a per-week goal marks a Paused week | @F008 @AC-060 @FR-016 @US3-AS7 | passed | 00:00:00.1182456 |
| F001 | Sign-in matches the email whatever its case | @F001 @AC-010 @FR-005 @FR-006 @US2-AS1 | passed | 00:00:00.1126014 |
| F002 | Only the 24 habit icons are accepted(n: "02", icon: "`person-standing`", result: "success", __pickleIndex: "165", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0855897 |
| F002 | An unknown identifier does not exist for the administrator(n: "01", action: "reads", __pickleIndex: "100", exampleTags: []) | @F002 @AC-032 @FR-013 @US3-AS12 | passed | 00:00:00.0790050 |
| F001 | A registered user cannot change another account's password | @F001 @AC-037 @FR-010 @FR-013 @US6-AS6 | passed | 00:00:00.2783360 |
| F005 | An administrator gets "Goals are for registered users." from every use case of this slice(n: "01", useCase: "record", __pickleIndex: "194", exampleTags: []) | @F005 @AC-049 @FR-018 @US6-AS3 | passed | 00:00:00.1941387 |
| F002 | Custom-habit names and descriptions are trimmed before they are checked and stored(n: "02", name: "`\"Blank\"`", description: "`\"   \"`", storedName: "`Blank`", storedDescription: "no description", __pickleIndex: "257", exampleTags: []) | @F002 @AC-073 @FR-004 @FR-005 | passed | 00:00:00.0870556 |
| F002 | A habit without suggested starting goals is shown without one | @F002 @AC-014 @FR-008 @FR-010 @US2-AS2 | passed | 00:00:00.0964949 |
| F007 | The recent results count each state, and the figures count every result of the attempt | @F007 @AC-022 @FR-005 @FR-001 @FR-003 @US4-AS2 | passed | 00:00:00.2160119 |
| F002 | The administrator's list is in name order and can be searched | @F002 @AC-040 @FR-004 @FR-012 @US3-AS19 | passed | 00:00:00.1115780 |
| F004 | A per-week goal tells when its first week starts(n: "04", startDate: "2026-11-23", time: "`2026-11-18T10:00:00Z`", list: "first week starts 2026-11-23, start date 2026-11-2"···, __pickleIndex: "163", exampleTags: []) | @F004 @AC-039 @FR-014 @FR-016 @US4-AS4 | passed | 00:00:00.0943126 |
| F002 | The text and kind of a suggested starting goal follow fixed rules(n: "13", fields: "Build, yes/no, fixed days Monday to Saturday", text: "\"6 days a week\"", kind: "\"Yes/no · fixed days Mon–Sat\"", __pickleIndex: "40", exampleTags: []) | @F002 @AC-015 @FR-017 @US2-AS3 | passed | 00:00:00.0922110 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "12", settings: "Build, yes/no, 2 times per day", targetText: "\"2 times a day\"", __pickleIndex: "98", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.1030887 |
| F002 | The text and kind of a suggested starting goal follow fixed rules(n: "10", fields: "Build, count 2 `glasses`, 3 times per day", text: "\"2 glasses, 3 times a day\"", kind: "\"Count · flexible\"", __pickleIndex: "37", exampleTags: []) | @F002 @AC-015 @FR-017 @US2-AS3 | passed | 00:00:00.0950947 |
| F005 | After a move east, the old and the new day can both be recorded while they overlap | @F005 @AC-067 @FR-002 @FR-011 @US5-AS3 | passed | 00:00:00.1177449 |
| F005 | Demo history loading creates the demo account with history and its three demo goals | @F005 @AC-051 @FR-030 @US7-AS1 | passed | 00:00:00.5461007 |
| F005 | Another registered user gets "This goal does not exist." from every use case of this slice(n: "07", useCase: "recent notes", goal: "the goal of `f5.ac047.owner.<n>@example.com`", __pickleIndex: "189", exampleTags: []) | @F005 @AC-047 @FR-017 @FR-018 @US6-AS1 | passed | 00:00:00.1903697 |
| F004 | A user with no goals gets an empty list | @F004 @AC-027 @FR-015 @US2-AS5 | passed | 00:00:00.0830549 |
| F008 | Resuming on a pause's first day removes the pause | @F008 @AC-043 @FR-010 @FR-024 @US2-AS6 | passed | 00:00:00.1034582 |
| F002 | Only the 24 habit icons are accepted(n: "24", icon: "`tv`", result: "success", __pickleIndex: "187", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.1000754 |
| F004 | A value that is not a named time zone is refused and changes nothing(n: "08", value: "`\"\"`", __pickleIndex: "256", exampleTags: []) | @F004 @AC-074 @FR-024 @FR-026 @US10-AS7 | passed | 00:00:00.1064167 |
| F009 | A change of measurement or of Build and Reduce keeps each date's own target(n: "02", settings: "Reduce, duration 20 minutes, fixed days on all sev"···, __pickleIndex: "53", exampleTags: []) | @F009 @AC-020 @FR-001 @FR-005 | passed | 00:00:00.1174774 |
| F005 | A date that belongs to no commitment or period cannot be recorded(n: "03", schedule: "1 time per day", createdAt: "`2026-11-18T10:00:00Z`", startDate: "2026-11-18", date: "2026-11-17", why: "before the start date", __pickleIndex: "6", exampleTags: []) | @F005 @AC-005 @FR-002 @US1-AS5 | passed | 00:00:00.0898053 |
| F009 | A change with a value that goal creation refuses is refused with its message(n: "12", settings: "Build, duration 15 minutes, 21 times per day", message: "\"Enter a number of times from 1 to 20.\"", __pickleIndex: "32", exampleTags: []) | @F009 @AC-011 @FR-003 @US1-AS9 | passed | 00:00:00.0985637 |
| F009 | The demo figures of `demo7@example.com` hold on every weekday(n: "02", time: "2026-11-17T10:00:00Z", __pickleIndex: "182", exampleTags: []) | @F009 @AC-090 @FR-031 @US6-AS2 | passed | 00:00:00.7368960 |
| F001 | An administrator gets only their own account details | @F001 @AC-030 @FR-010 @FR-012 @FR-015 @US3-AS5 | passed | 00:00:00.1515158 |
| F009 | A new attempt cannot start on the ending date when the account's today is a day behind(n: "02", date: "2026-11-16", message: "\"A new attempt starts after the day the goal ende"···, __pickleIndex: "134", exampleTags: []) | @F009 @AC-062 @FR-012 @US3-AS13 | passed | 00:00:00.1077676 |
| F005 | Recording checks the acting user, the goal, the date, the value and the note in that order(n: "06", actor: "`f5.ac010.owner.<n>@example.com`", date: "2026-11-18", value: "no value", note: "a text of 501 characters", result: "\"Enter a whole number from 0 to 9999.\"", __pickleIndex: "38", exampleTags: []) | @F005 @AC-010 @FR-005 @FR-018 @US1-AS7 | passed | 00:00:00.2708291 |
| F002 | Demo loading without a valid demo password creates no catalog and no custom habit(n: "02", demoPassword: "`\"   \"`", result: "\"no demo password configured\"", __pickleIndex: "242", exampleTags: []) | @F002 @AC-063 @FR-030 @FR-031 @US6-AS4 | passed | 00:00:00.3777881 |
| F001 | Registration refuses a password that breaks the password rule(email: "\"short.pw@example.com\"", password: "\"walk4\"", whyItBreaksTheRule: "5 characters", __pickleIndex: "1", exampleTags: []) | @F001 @AC-002 @FR-002 @US1-AS3 @US1-AS4 | passed | 00:00:00.0510119 |
| F005 | A change is a correction only from the instant its grace period ends(n: "01", before: "nothing", time: "`2026-11-20T23:59:59Z`", action: "records 20 for 2026-11-18", result: "recording succeeds with the state Pending, not a c"···, __pickleIndex: "110", exampleTags: []) | @F005 @AC-027 @FR-006 | passed | 00:00:00.1263531 |
| F005 | Another registered user gets "This goal does not exist." from every use case of this slice(n: "02", useCase: "change, with the owner's record identifier", goal: "the goal of `f5.ac047.owner.<n>@example.com`", __pickleIndex: "184", exampleTags: []) | @F005 @AC-047 @FR-017 @FR-018 @US6-AS1 | passed | 00:00:00.1986480 |
| F005 | Demo history loading's results name the demo email and no goal, habit, note, unit or amount | @F005 @AC-059 @FR-030 @US7-AS4 | passed | 00:00:00.4360385 |
| F007 | An anonymous visitor and an administrator are refused by every use case of this slice(n: "02", actor: "the anonymous visitor", useCase: "the goal report for the identifier `3f2b8c1e-0000-"···, result: "\"You are not signed in.\"", __pickleIndex: "66", exampleTags: []) | @F007 @AC-041 @FR-015 @FR-007 @US7-AS3 @US7-AS4 | passed | 00:00:00.1744813 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "11", settings: "Reduce, duration 30 minutes, fixed days on all sev"···, records: "31 for 2026-11-18", state: "Failed", progress: "progress 31 of 30", __pickleIndex: "247", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1044484 |
| F001 | Registration accepts a password at the lower bound of the password rule(email: "\"eight.pw@example.com\"", password: "\"walking4\"", whyItMeetsTheRule: "8 characters, with a digit", __pickleIndex: "5", exampleTags: []) | @F001 @AC-003 @FR-001 @FR-002 | passed | 00:00:00.0911783 |
| F005 | A value that does not belong to the goal's measurement is not stored(n: "01", measurement: "yes/no", given: "Yes together with the amount 5", stored: "(2026-11-18, Yes), with no amount", __pickleIndex: "30", exampleTags: []) | @F005 @AC-009 @FR-004 | passed | 00:00:00.1003405 |
| F009 | A start date in the past, on or before the ending date, or more than a year ahead is refused(n: "07", time: "2026-11-16T11:00:00Z", date: "the start date 2026-11-15", message: "\"The start date cannot be in the past.\"", __pickleIndex: "102", exampleTags: []) | @F009 @AC-051 @FR-012 @US3-AS6 | passed | 00:00:00.1395622 |
| F004 | The edges of every target range are accepted(n: "04", settings: "Reduce, count 999 `cups`, 1 time per day", targetText: "\"at most 999 cups a day\"", __pickleIndex: "47", exampleTags: []) | @F004 @AC-009 @FR-002 @FR-006 | passed | 00:00:00.1819532 |
| F007 | Each goal of the overview has its figures, its last 15 results and what can be recorded | @F007 @AC-029 @FR-011 @FR-005 @US5-AS1 | passed | 00:00:00.1595413 |
| F002 | The anonymous visitor cannot manage the catalog(n: "03", action: "creates the catalog habit `A031 03 New`", __pickleIndex: "96", exampleTags: []) | @F002 @AC-031 @FR-014 @US3-AS11 | passed | 00:00:00.0871392 |
| F007 | Another user's goal does not exist for the goal report(n: "02", goal: "the identifier `3f2b8c1e-0000-4000-8000-0000000000"···, __pickleIndex: "63", exampleTags: []) | @F007 @AC-039 @FR-014 @FR-007 @US7-AS1 | passed | 00:00:00.2036597 |
| F009 | A new attempt's figures count only its own results | @F009 @AC-047 @FR-013 @US3-AS3 | passed | 00:00:00.1560009 |
| F009 | A change gives the first refusal in the order of FR-003(n: "05", settings: "Build, duration 20 minutes, fixed days on all seve"···, name: "`x` repeated 61 times", message: "\"The name can have at most 60 characters.\"", __pickleIndex: "39", exampleTags: []) | @F009 @AC-012 @FR-003 | passed | 00:00:00.0933081 |
| F002 | Field checks refuse a catalog habit with a message per field(n: "08", name: "`A027 08 Menu icon`", description: "none", category: "Body", intent: "Build", icon: "`menu`", result: "\"Choose an icon.\"", __pickleIndex: "77", exampleTags: []) | @F002 @AC-027 @FR-003 @FR-005 @US3-AS10 | passed | 00:00:00.0954796 |
| F002 | A registered user deletes their custom habit | @F002 @AC-050 @FR-020 @US4-AS4 | passed | 00:00:00.1041325 |
| F009 | A restarted per-week goal's evaluation calendar gives no week outside an attempt | @F009 @AC-098 @FR-013 @FR-016 | passed | 00:00:00.1081087 |
| F004 | After a move west, a commitment already over is not the next one(n: "01", time: "`2026-11-18T21:59:59Z`", next: "2026-11-18", __pickleIndex: "261", exampleTags: []) | @F004 @AC-077 @FR-014 @FR-026 | passed | 00:00:00.1076206 |
| F005 | A note has at most 500 characters(n: "06", action: "records 20 for 2026-11-18 with the note a padded t"···, result: "recording succeeds with the state Due, not a corre"···, __pickleIndex: "151", exampleTags: []) | @F005 @AC-038 @FR-005 @FR-007 @US4-AS4 | passed | 00:00:00.1103146 |
| F002 | The list of suggested starting goals is checked for its length first, then for its mark(n: "07", count: "1", marks: "none marked", result: "\"Mark one suggested starting goal for the card.\"", after: "no suggested starting goal", __pickleIndex: "115", exampleTags: []) | @F002 @AC-035 @FR-006 @US3-AS15 | passed | 00:00:00.0904910 |
| F004 | Goal creation gives the first refusal in FR-006 order(n: "09", goal: "on `A4.008 09 Reading` with Build, yes/no, fixed d"···, message: "\"Choose at least one day.\"", __pickleIndex: "38", exampleTags: []) | @F004 @AC-008 @FR-006 @FR-023 | passed | 00:00:00.1899179 |
| F001 | A failed attempt during the block does not count after the block | @F001 @AC-022 @FR-008 | passed | 00:00:00.4714237 |
| F009 | Another registered user cannot use any use case of this slice on someone else's goal(n: "02", action: "ends the goal of `f9.ac084.02.a@example.com` with "···, __pickleIndex: "159", exampleTags: []) | @F009 @AC-084 @FR-022 @US5-AS1 | passed | 00:00:00.2192022 |
| F007 | Deleting the only record of a final commitment makes it Missed | @F007 @AC-018 @FR-008 @US3-AS3 | passed | 00:00:00.1700749 |
| F009 | After ending, the Pending dates can still be recorded and the ending date cannot | @F009 @AC-024 @FR-008 @FR-016 @US2-AS2 | passed | 00:00:00.1332502 |
| F002 | Another registered user cannot reach a custom habit(n: "02", action: "edits, with the name `Mine now`, the category Body"···, __pickleIndex: "205", exampleTags: []) | @F002 @AC-053 @FR-021 @FR-022 @US4-AS7 | passed | 00:00:00.1902271 |
| F004 | A goal on an Unpublished habit keeps working, and no new goal can use that habit(n: "05", actingUser: "`f4.ac060.other.05@example.com`", action: "creates a goal on `A4.060 05 Reading` with Build, "···, result: "the result is \"This habit is not in the catalog.\"···, __pickleIndex: "212", exampleTags: []) | @F004 @AC-060 @FR-016 @FR-034 @US7-AS6 | passed | 00:00:00.2507750 |
| F004 | A goal keeps the values it was created with, whatever happens to the suggested starting goal | @F004 @AC-092 @FR-007 | passed | 00:00:00.2071831 |
| F007 | demo5's Strength training and Screen time goals on other weekdays(n: "03", run: "2026-11-22T10:00:00Z", strength: "\"81% (9 of 11)\"", current: "\"3 weeks\"", longest: "\"4 weeks\"", __pickleIndex: "87", exampleTags: []) | @F007 @AC-049 @FR-032 | passed | 00:00:00.6043548 |
| F005 | A final per-week Build count period counts only the records that reach the amount(n: "01", records: "20 for 2026-11-16, 25 for 2026-11-17 and 12 for 20"···, state: "Failed", progress: "progress 2 of 3 times", __pickleIndex: "70", exampleTags: []) | @F005 @AC-018 @FR-014 @US2-AS8 | passed | 00:00:00.1029554 |
| F005 | An ended commitment or period stays Pending during its grace period, even when its records reach the target(n: "03", settings: "duration 20 minutes, fixed days on all seven days", value: "20", time: "`2026-11-21T00:00:00Z`", entry: "Met, no grace end, progress 20 of 20 minutes", __pickleIndex: "88", exampleTags: []) | @F005 @AC-021 @FR-012 @US2-AS11 | passed | 00:00:00.1172136 |
| F008 | The demo figures of `demo6@example.com` hold on every weekday(n: "01", time: "2026-11-16T10:00:00Z", last: "2026-11-21", __pickleIndex: "128", exampleTags: []) | @F008 @AC-077 @FR-031 @US6-AS2 | passed | 00:00:00.6770950 |
| F009 | Reading the latest attempt while it is not ended gives its History up to the current date | @F009 @AC-101 @FR-014 | passed | 00:00:00.1670017 |
| F002 | The anonymous visitor has no access to custom habits(n: "03", action: "creates the custom habit `Visitor habit`", __pickleIndex: "216", exampleTags: []) | @F002 @AC-055 @FR-023 @US4-AS9 | passed | 00:00:00.0877825 |
| F008 | An anonymous visitor cannot use any use case of this slice(n: "01", action: "excuses 2026-11-18 without a reason", __pickleIndex: "120", exampleTags: []) | @F008 @AC-074 @FR-022 @US5-AS3 | passed | 00:00:00.1072344 |
| F005 | Recording checks the acting user, the goal, the date, the value and the note in that order(n: "03", actor: "`f5.ac010.other.<n>@example.com`", date: "2026-11-17", value: "no value", note: "a text of 501 characters", result: "\"This goal does not exist.\"", __pickleIndex: "35", exampleTags: []) | @F005 @AC-010 @FR-005 @FR-018 @US1-AS7 | passed | 00:00:00.2529309 |
| F005 | Recording checks the acting user, the goal, the date, the value and the note in that order(n: "01", actor: "the anonymous visitor", date: "2026-11-17", value: "no value", note: "a text of 501 characters", result: "\"You are not signed in.\"", __pickleIndex: "33", exampleTags: []) | @F005 @AC-010 @FR-005 @FR-018 @US1-AS7 | passed | 00:00:00.2471871 |
| F009 | Attempt numbers count up and are never reused | @F009 @AC-066 @FR-012 @FR-014 | passed | 00:00:00.1445755 |
| F004 | Demo goals are left out when their catalog habit is not Published | @F004 @AC-066 @FR-040 @US9-AS3 | passed | 00:00:00.6273199 |
| F001 | Administrator creation leaves an existing administrator unchanged | @F001 @AC-041 @FR-014 @US4-AS2 | passed | 00:00:00.1398663 |
| F005 | Around a clock change the grace period lasts exactly 48 elapsed hours(n: "02", createdAt: "`2026-10-24T08:00:00Z`", date: "2026-10-24", time: "`2026-10-26T21:00:00Z`", start: "`2026-10-23T21:00:00Z`", end: "`2026-10-24T21:00:00Z`", entry: "Missed, no grace end", __pickleIndex: "103", exampleTags: []) | @F005 @AC-023 @FR-016 @US2-AS13 | passed | 00:00:00.1016941 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "28", settings: "Reduce, duration 60 minutes, 1 time per week", records: "30 for 2026-11-16 and 29 for 2026-11-18", state: "Met", progress: "progress total 59 of at most 60", __pickleIndex: "264", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1087233 |
| F008 | A commitment excused before a pause covered it is refused as paused, not as already excused | @F008 @AC-012 @FR-002 @FR-007 | passed | 00:00:00.0990361 |
| F008 | An Upcoming commitment cannot be excused, also with a reason that is too long(n: "02", time: "2026-11-13T00:00:00Z", reason: "\"Away\"", result: "\"excused\"", __pickleIndex: "14", exampleTags: []) | @F008 @AC-008 @FR-002 @US1-AS5 | passed | 00:00:00.1035303 |
| F002 | Field checks refuse a custom habit with the same messages(n: "06", name: "`No icon`", description: "none", category: "Body", intent: "Build", icon: "none", result: "\"Choose an icon.\"", __pickleIndex: "224", exampleTags: []) | @F002 @AC-056 @FR-005 @US4-AS10 | passed | 00:00:00.0865554 |
| F001 | Demo loading creates the three demo accounts | @F001 @AC-057 @FR-016 @US7-AS1 | passed | 00:00:00.5421419 |
| F004 | A day or week with a clock change keeps local midnights and lasts 23 or 25 hours(n: "04", schedule: "1 time per day", date: "2027-10-31", entry: "2027-10-31 from `2027-10-30T21:00:00Z` to `2027-10"···, __pickleIndex: "167", exampleTags: []) | @F004 @AC-040 @FR-012 @FR-013 @US4-AS5 | passed | 00:00:00.1001611 |
| F004 | A goal without a name of its own is named after its habit and target(n: "02", name: "the name \"Morning pages\"", goalName: "\"Morning pages\"", own: "its own", __pickleIndex: "83", exampleTags: []) | @F004 @AC-016 @FR-009 @FR-010 @US1-AS9 | passed | 00:00:00.1802608 |
| F007 | An anonymous visitor and an administrator are refused by every use case of this slice(n: "01", actor: "the anonymous visitor", useCase: "the goal report for the goal of `f7.ac041.owner.01"···, result: "\"You are not signed in.\"", __pickleIndex: "65", exampleTags: []) | @F007 @AC-041 @FR-015 @FR-007 @US7-AS3 @US7-AS4 | passed | 00:00:00.1764476 |
| F009 | An ended goal is named and read by its last version, which also gives the starting values | @F009 @AC-045 @FR-004 @FR-005 @FR-011 | passed | 00:00:00.1131426 |
| F002 | Field checks come in a fixed order(n: "07", fields: "the name `A029 07 Taken`, the category Body, the i"···, result: "\"Mark one suggested starting goal for the card.\"", __pickleIndex: "85", exampleTags: []) | @F002 @AC-029 @FR-005 @FR-016 | passed | 00:00:00.0870319 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "20", second: "Build, duration 15 minutes, 0 times per week", result: "\"Enter a number of times from 1 to 20.\"", __pickleIndex: "135", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0898830 |
| F004 | Each field refusal of goal creation, with its message(n: "11", settings: "Reduce, duration with no amount and the unit minut"···, message: "\"Enter a whole number from 0 to 999.\"", __pickleIndex: "18", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1854992 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "20", settings: "Reduce, yes/no, fixed days on all seven days", targetText: "\"avoided every day\"", __pickleIndex: "106", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.1011973 |
| F002 | The category filter starts with All and follows the fixed order | @F002 @AC-008 @FR-002 @FR-009 @US1-AS8 | passed | 00:00:00.1088998 |
| F004 | Registration keeps a named browser time zone, and otherwise gives the default(n: "06", browserTimeZone: "the browser time zone `EST`", timeZone: "`UTC`", __pickleIndex: "227", exampleTags: []) | @F004 @AC-070 @FR-019 @FR-024 @FR-025 @US10-AS1 @US10-AS2 | passed | 00:00:00.0922975 |
| F004 | Registration keeps a named browser time zone, and otherwise gives the default(n: "07", browserTimeZone: "the browser time zone `CET`", timeZone: "`UTC`", __pickleIndex: "228", exampleTags: []) | @F004 @AC-070 @FR-019 @FR-024 @FR-025 @US10-AS1 @US10-AS2 | passed | 00:00:00.0966830 |
| F008 | A pause is found only through its own goal(n: "04", actor: "f8.ac051.04.b@example.com", pause: "2026-11-16 – 2026-11-20", __pickleIndex: "87", exampleTags: []) | @F008 @AC-051 @FR-011 @FR-021 @US5-AS4 | passed | 00:00:00.2030274 |
| F002 | The anonymous visitor cannot manage the catalog(n: "01", action: "lists the catalog habits as an administrator", __pickleIndex: "94", exampleTags: []) | @F002 @AC-031 @FR-014 @US3-AS11 | passed | 00:00:00.0876799 |
| F007 | A commitment-based yes/no trend keeps its last 12 weeks | @F007 @AC-064 @FR-006 @US4-AS5 | passed | 00:00:00.2126301 |
| F005 | A day that has not begun on the goal's timeline cannot be recorded(n: "02", timeZone: "UTC", schedule: "1 time per day", time: "`2026-11-18T10:00:00Z`", date: "2026-11-19", result: "the result is \"You cannot record a day that has n"···, __pickleIndex: "10", exampleTags: []) | @F005 @AC-006 @FR-002 @US1-AS6 | passed | 00:00:00.0959747 |
| F005 | Progress is given at any state, as the goal's kind of target counts it(n: "05", settings: "Build, duration 1 in hours, fixed days on all seve"···, records: "45 for 2026-11-18", progress: "progress 45 of 60 minutes", __pickleIndex: "171", exampleTags: []) | @F005 @AC-044 @FR-014 @US5-AS2 | passed | 00:00:00.0982876 |
| F004 | A habit that is not a Published catalog habit is refused as a catalog habit(n: "02", action: "starts a new goal from", habit: "`A4.014 02 Gone`", __pickleIndex: "73", exampleTags: []) | @F004 @AC-014 @FR-008 @US1-AS8 | passed | 00:00:00.1683084 |
| F009 | Ending on the goal's timeline a day ahead of the account's today | @F009 @AC-061 @FR-007 @FR-011 @US3-AS13 | passed | 00:00:00.1194730 |
| F001 | Registration refuses a password that breaks the password rule(email: "\"eight.nodigit@example.com\"", password: "\"walkingx\"", whyItBreaksTheRule: "8 characters, no digit", __pickleIndex: "4", exampleTags: []) | @F001 @AC-002 @FR-002 @US1-AS3 @US1-AS4 | passed | 00:00:00.0459809 |
| F002 | Only the 24 habit icons are accepted(n: "13", icon: "`pen-line`", result: "success", __pickleIndex: "176", exampleTags: []) | @F002 @AC-044 @FR-003 | passed | 00:00:00.0836750 |
| F005 | A final Reduce count commitment is Met at or below its limit and Failed above it(n: "04", count: "count 2 `cups`", value: "3", state: "Failed", __pickleIndex: "59", exampleTags: []) | @F005 @AC-015 @FR-014 @US2-AS5 | passed | 00:00:00.1031471 |
| F008 | A goal without a current pause cannot be resumed(n: "01", first: "2026-11-19", last: "2026-11-20", time: "2026-11-16T10:00:00Z", kind: "upcoming", __pickleIndex: "74", exampleTags: []) | @F008 @AC-044 @FR-010 | passed | 00:00:00.1072027 |
| F009 | An administrator cannot use any use case of this slice(n: "01", action: "changes the settings of the goal of `f9.ac085.01.a"···, __pickleIndex: "164", exampleTags: []) | @F009 @AC-085 @FR-023 @US5-AS2 | passed | 00:00:00.2206262 |
| F005 | A note given with a record is the note; no note leaves it unchanged(n: "07", action: "changes the record of 2026-11-16 to No with the no"···, note: "no note", __pickleIndex: "144", exampleTags: []) | @F005 @AC-037 @FR-007 @US4-AS3 | passed | 00:00:00.1257729 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "31", settings: "Build, count 5 `pages`, 2 times per day", records: "10 for 2026-11-18", state: "Failed", progress: "progress 1 of 2 times", __pickleIndex: "267", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1054617 |
| F009 | A change with a value that goal creation refuses is refused with its message(n: "02", settings: "Build, no measurement, fixed days on all seven day"···, message: "\"Choose how it is measured.\"", __pickleIndex: "22", exampleTags: []) | @F009 @AC-011 @FR-003 @US1-AS9 | passed | 00:00:00.0933332 |
| F004 | The edges of every target range are accepted(n: "07", settings: "Build, yes/no, 20 times per week", targetText: "\"20 times a week\"", __pickleIndex: "50", exampleTags: []) | @F004 @AC-009 @FR-002 @FR-006 | passed | 00:00:00.1823664 |
| F009 | A start date in the past, on or before the ending date, or more than a year ahead is refused(n: "01", time: "2026-11-18T08:00:00Z", date: "no start date", message: "\"Choose a start date.\"", __pickleIndex: "96", exampleTags: []) | @F009 @AC-051 @FR-012 @US3-AS6 | passed | 00:00:00.1420417 |
| F007 | "Missed this week" starts on Monday at 00:00 in the account's time zone and includes the previous Friday(n: "02", zone: "`UTC`", read: "2026-11-16T00:00:00Z", missed: "2026-11-13", pending: "2026-11-14", __pickleIndex: "55", exampleTags: []) | @F007 @AC-034 @FR-012 @US6-AS4 | passed | 00:00:00.1066456 |
| F002 | The anonymous visitor has no access to custom habits(n: "05", action: "deletes `Secret` by its identifier", __pickleIndex: "218", exampleTags: []) | @F002 @AC-055 @FR-023 @US4-AS9 | passed | 00:00:00.0968231 |
| F005 | The history's range has 1 to 366 days and is checked after the goal(n: "01", actor: "`f5.ac043.owner.<n>@example.com`", first: "2026-11-18", last: "2026-11-18", result: "it gives exactly one entry, 2026-11-18", __pickleIndex: "161", exampleTags: []) | @F005 @AC-043 @FR-009 @FR-018 @US5-AS4 | passed | 00:00:00.1781497 |
| F009 | Once its grace periods have ended, an ended goal leaves the dashboard | @F009 @AC-073 @FR-019 @US4-AS2 | passed | 00:00:00.3398252 |
| F009 | Clearing the name names the goal by its habit and target text again | @F009 @AC-015 @FR-004 @US1-AS11 | passed | 00:00:00.1018261 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "21", second: "Build, duration 15 minutes, 21 times per week", result: "\"Enter a number of times from 1 to 20.\"", __pickleIndex: "136", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0965744 |
| F005 | Another registered user gets "This goal does not exist." from every use case of this slice(n: "01", useCase: "record", goal: "the goal of `f5.ac047.owner.<n>@example.com`", __pickleIndex: "183", exampleTags: []) | @F005 @AC-047 @FR-017 @FR-018 @US6-AS1 | passed | 00:00:00.1766844 |
| F007 | The Today list has Pending, then Due, then this week's Missed results | @F007 @AC-033 @FR-012 @US6-AS2 @US6-AS3 | passed | 00:00:00.1577395 |
| F004 | Another user's goal does not exist for them(n: "02", action: "reads the evaluation calendar from 2026-11-18 to 2"···, goal: "`f4.ac029.a.02@example.com`'s goal", __pickleIndex: "125", exampleTags: []) | @F004 @AC-029 @FR-020 @US3-AS1 | passed | 00:00:00.2709164 |
| F004 | A day or week with a clock change keeps local midnights and lasts 23 or 25 hours(n: "05", schedule: "1 time per week", date: "2027-03-28", entry: "2027-03-22 to 2027-03-28 from `2027-03-21T22:00:00"···, __pickleIndex: "168", exampleTags: []) | @F004 @AC-040 @FR-012 @FR-013 @US4-AS5 | passed | 00:00:00.1023940 |
| F005 | Changing a record checks the record, the value and the note as recording does, and stores only what belongs to the measurement(n: "03", measurement: "count 5 `pages`", before: "5", change: "the record of 2026-11-18 to 10000", result: "the result is \"Enter a whole number from 0 to 999"···, __pickleIndex: "227", exampleTags: []) | @F005 @AC-064 @FR-004 @FR-005 @FR-006 @FR-007 | passed | 00:00:00.0972701 |
| F005 | A note given with a record is the note; no note leaves it unchanged(n: "01", action: "records Yes for 2026-11-18", note: "the note \"Knee was sore.\"", __pickleIndex: "138", exampleTags: []) | @F005 @AC-037 @FR-007 @US4-AS3 | passed | 00:00:00.1091849 |
| F007 | A Pending result neither extends nor resets the streak until it is Met(n: "02", nov6: "20", read: "2026-11-09T00:00:00Z", current: "\"3 commitments\"", longest: "\"3 commitments\"", last: "2026-11-06 Met", __pickleIndex: "20", exampleTags: []) | @F007 @AC-012 @FR-003 @US2-AS4 | passed | 00:00:00.1269096 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "08", second: "Build, duration with no amount and the unit minute"···, result: "\"Enter a whole number from 1 to 999.\"", __pickleIndex: "123", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0929639 |
| F002 | Field checks come in a fixed order(n: "05", fields: "the name `A029 05 Int`, the category Body, no inte"···, result: "\"Choose Build or Reduce.\"", __pickleIndex: "83", exampleTags: []) | @F002 @AC-029 @FR-005 @FR-016 | passed | 00:00:00.0827597 |
| F005 | Deleting the only record of a commitment keeps its note(n: "01", time: "`2026-11-18T12:00:00Z`", result: "deleting succeeds with the state Due, not a correc"···, state: "Due", __pickleIndex: "277", exampleTags: []) | @F005 @AC-070 @FR-007 @US4-AS8 | passed | 00:00:00.1106014 |
| F008 | The demo figures of `demo6@example.com` hold on every weekday(n: "06", time: "2026-11-21T10:00:00Z", last: "2026-11-26", __pickleIndex: "133", exampleTags: []) | @F008 @AC-077 @FR-031 @US6-AS2 | passed | 00:00:00.6345727 |
| F004 | Goal creation gives the first refusal in FR-006 order(n: "13", goal: "on `A4.008 13 Reading` with Build, yes/no, fixed d"···, message: "\"The start date cannot be in the past.\"", __pickleIndex: "42", exampleTags: []) | @F004 @AC-008 @FR-006 @FR-023 | passed | 00:00:00.1875370 |
| F009 | A new attempt cannot start on the ending date when the account's today is a day behind(n: "03", date: "2026-11-15", message: "\"The start date cannot be in the past.\"", __pickleIndex: "135", exampleTags: []) | @F009 @AC-062 @FR-012 @US3-AS13 | passed | 00:00:00.1207435 |
| F008 | A date in a pause cannot be excused, also when it has not begun(n: "01", date: "2026-11-16", __pickleIndex: "20", exampleTags: []) | @F008 @AC-011 @FR-002 @FR-007 | passed | 00:00:00.1084941 |
| F009 | After a restart, a goal's History, recent results and recent notes cover only its latest attempt | @F009 @AC-079 @FR-016 | passed | 00:00:00.1863970 |
| F008 | The pause checks come in their order(n: "01", days: "from 2026-11-15 with no last day", reason: "\"Away\"", result: "\"Choose the first and the last day.\"", __pickleIndex: "50", exampleTags: []) | @F008 @AC-028 @FR-006 | passed | 00:00:00.0998155 |
| F009 | A new attempt with a value that goal creation refuses is refused with its message(n: "04", settings: "Build, duration 0 minutes, fixed days on all seven"···, date: "2026-11-18", message: "\"Enter a whole number from 1 to 999.\"", __pickleIndex: "109", exampleTags: []) | @F009 @AC-053 @FR-012 @US3-AS6 | passed | 00:00:00.1385153 |
| F004 | A Reduce goal with an amount has 1 time per period(n: "01", settings: "Reduce, count 2 `cups`, 1 time per week", result: "creating succeeds", __pickleIndex: "60", exampleTags: []) | @F004 @AC-012 @FR-004 @FR-006 | passed | 00:00:00.1859404 |
| F005 | A final Build duration commitment is Met at or above its target and Failed below it(n: "07", duration: "duration 1 in hours", value: "60", state: "Met", progress: "progress 60 of 60 minutes", __pickleIndex: "54", exampleTags: []) | @F005 @AC-014 @FR-004 @FR-014 @US2-AS4 | passed | 00:00:00.1106356 |
| F005 | An ended commitment or period stays Pending during its grace period, even when its records reach the target(n: "07", settings: "yes/no, 1 time per day", value: "Yes", time: "`2026-11-21T00:00:00Z`", entry: "Met, no grace end, progress 1 of 1 times", __pickleIndex: "92", exampleTags: []) | @F005 @AC-021 @FR-012 @US2-AS11 | passed | 00:00:00.1021990 |
| F002 | Category, intent and search apply together | @F002 @AC-010 @FR-009 | passed | 00:00:00.0908220 |
| F004 | An administrator gets no goal use case(n: "04", action: "reads `f4.ac031.user.04@example.com`'s goal", __pickleIndex: "132", exampleTags: []) | @F004 @AC-031 @FR-021 @US3-AS3 | passed | 00:00:00.1925825 |
| F008 | Demo pause loading leaves an existing `demo6@example.com` unchanged | @F008 @AC-079 @FR-031 @US6-AS3 | passed | 00:00:00.6684272 |
| F002 | Names and descriptions are trimmed before they are checked and stored(n: "04", name: "`\"A070 04 Long\"`", description: "`\"  \"` + a text of 500 characters + `\"  \"` (50"···, storedName: "`A070 04 Long`", storedDescription: "the 500-character description", __pickleIndex: "253", exampleTags: []) | @F002 @AC-070 @FR-004 @FR-005 | passed | 00:00:00.1027030 |
| F005 | Another registered user gets "This goal does not exist." from every use case of this slice(n: "03", useCase: "delete, with the owner's record identifier", goal: "the goal of `f5.ac047.owner.<n>@example.com`", __pickleIndex: "185", exampleTags: []) | @F005 @AC-047 @FR-017 @FR-018 @US6-AS1 | passed | 00:00:00.1951974 |
| F009 | Starting a new attempt with the starting values | @F009 @AC-046 @FR-012 @FR-013 @FR-017 @US3-AS2 | passed | 00:00:00.1490840 |
| F008 | A pause needs a first and a last day(n: "02", days: "from 2026-11-16 with no last day", __pickleIndex: "48", exampleTags: []) | @F008 @AC-027 @FR-006 | passed | 00:00:00.0897297 |
| F005 | The first record of a Missed commitment that has a note: the note given is the note, no note keeps it(n: "01", action: "records 20 for 2026-11-18 with the note \"Away for"···, note: "note \"Away for the weekend.\"", __pickleIndex: "279", exampleTags: []) | @F005 @AC-071 @FR-007 @US4-AS9 | passed | 00:00:00.1088399 |
| F001 | Registration refuses an email that is not valid(email: "\"ana@example\"", whyItIsNotValid: "domain has one part", __pickleIndex: "9", exampleTags: []) | @F001 @AC-004 @FR-003 @US1-AS5 | passed | 00:00:00.0009148 |
| F009 | Demo goal-change loading creates `demo7@example.com` and names no private data in its results | @F009 @AC-089 @FR-031 @US6-AS1 | passed | 00:00:00.7014332 |
| F008 | An administrator cannot use any use case of this slice(n: "04", action: "resumes the goal", __pickleIndex: "117", exampleTags: []) | @F008 @AC-073 @FR-022 @US5-AS2 | passed | 00:00:00.1889808 |
| F009 | A time zone change adds no version to an ended goal | @F009 @AC-081 @FR-021 | passed | 00:00:00.1591851 |
| F002 | Each field of a suggested starting goal has its own refusal, with the position(n: "18", second: "Build, duration 15 minutes, no schedule", result: "\"Choose fixed days or how many times.\"", __pickleIndex: "133", exampleTags: []) | @F002 @AC-036 @FR-007 @US3-AS16 | passed | 00:00:00.0886492 |
| F004 | The edges of every target range are accepted(n: "08", settings: "Build, duration 999 hours, 1 time per day", targetText: "\"999 h a day\"", __pickleIndex: "51", exampleTags: []) | @F004 @AC-009 @FR-002 @FR-006 | passed | 00:00:00.1811573 |
| F009 | A date of a new attempt cannot be recorded before its day begins(n: "01", time: "2026-11-22T23:59:59Z", result: "\"You cannot record a day that has not begun.\"", __pickleIndex: "142", exampleTags: []) | @F009 @AC-069 @FR-013 @FR-016 | passed | 00:00:00.1356280 |
| F002 | Browsing gives the count of the habits it returns | @F002 @AC-011 @FR-008 | passed | 00:00:00.0973580 |
| F002 | Field checks refuse a catalog habit with a message per field(n: "06", name: "`A027 06 No intent`", description: "none", category: "Body", intent: "none", icon: "`book-open`", result: "\"Choose Build or Reduce.\"", __pickleIndex: "75", exampleTags: []) | @F002 @AC-027 @FR-003 @FR-005 @US3-AS10 | passed | 00:00:00.0829288 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "33", settings: "Build, duration 20 minutes, 3 times per week", records: "60 for 2026-11-16, 1 for 2026-11-17 and 59 for 202"···, state: "Failed", progress: "progress 2 of 3 times", __pickleIndex: "269", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1114725 |
| F009 | Dates begun before a change keep the old target, later dates are judged by the new one | @F009 @AC-003 @FR-002 @FR-005 @US1-AS3 | passed | 00:00:00.1409928 |
| F004 | Each field refusal of goal creation, with its message(n: "16", settings: "Build, yes/no, no schedule", message: "\"Choose fixed days or how many times.\"", __pickleIndex: "23", exampleTags: []) | @F004 @AC-007 @FR-006 @US1-AS7 | passed | 00:00:00.1895821 |
| F004 | Reading a goal gives all its fields, its settings version and its attempt | @F004 @AC-025 @FR-005 @FR-016 @FR-018 @US2-AS4 | passed | 00:00:00.1909243 |
| F004 | The edges of every target range are accepted(n: "02", settings: "Build, count 999 `pages`, 3 times per week", targetText: "\"999 pages, 3 times a week\"", __pickleIndex: "45", exampleTags: []) | @F004 @AC-009 @FR-002 @FR-006 | passed | 00:00:00.1986308 |
| F007 | Each commitment, day or week counts once, however many records it has(n: "01", settings: "Build, yes/no, 3 times per week", created: "2026-10-05T08:00:00Z", start: "2026-10-05", records: "`Yes` for 2026-10-05, 2026-10-06, 2026-10-07, 2026"···, read: "2026-11-11T10:00:00Z", text: "\"60% (3 of 5)\"", __pickleIndex: "11", exampleTags: []) | @F007 @AC-007 @FR-001 @US1-AS6 | passed | 00:00:00.1304761 |
| F005 | A record identifier that is not a record of the goal named in the call does not exist(n: "02", action: "deletes the second goal's record of 2026-11-18", __pickleIndex: "122", exampleTags: []) | @F005 @AC-032 @FR-005 @FR-017 @US3-AS7 | passed | 00:00:00.1193759 |
| F004 | Registration keeps a named browser time zone, and otherwise gives the default(n: "10", browserTimeZone: "the browser time zone `europe/kyiv`", timeZone: "`UTC`", __pickleIndex: "231", exampleTags: []) | @F004 @AC-070 @FR-019 @FR-024 @FR-025 @US10-AS1 @US10-AS2 | passed | 00:00:00.0983188 |
| F004 | Starting from a suggested starting goal position gives that suggestion | @F004 @AC-002 @FR-007 @US1-AS2 | passed | 00:00:00.1912175 |
| F009 | A change cannot switch the schedule kind(n: "05", goal: "`Sugar, at most 1 sweet a day`", settings: "Reduce, count 1 `sweet`, 1 time per week", current: "Reduce, count 1 `sweet`, 1 time per day", __pickleIndex: "20", exampleTags: []) | @F009 @AC-010 @FR-001 @FR-003 @US1-AS8 | passed | 00:00:00.1100670 |
| F009 | A value that does not belong to the chosen schedule is neither refused nor stored | @F009 @AC-021 @FR-003 | passed | 00:00:00.0961595 |
| F009 | An ending note is not a note of a commitment, and an ended goal's notes leave the dashboard | @F009 @AC-041 @FR-016 @FR-019 @FR-027 | passed | 00:00:00.1548758 |
| F004 | An anonymous visitor gets no goal use case(n: "05", action: "reads the evaluation calendar of `f4.ac032.user.05"···, __pickleIndex: "139", exampleTags: []) | @F004 @AC-032 @FR-022 @US3-AS4 | passed | 00:00:00.1846335 |
| F004 | The start date is today or up to 365 days later(n: "02", startDate: "the start date 2026-11-17", result: "\"The start date cannot be in the past.\"", __pickleIndex: "53", exampleTags: []) | @F004 @AC-010 @FR-006 @FR-012 | passed | 00:00:00.1749270 |
| F009 | A start date in the past, on or before the ending date, or more than a year ahead is refused(n: "06", time: "2026-11-16T11:00:00Z", date: "the start date 2026-11-16", message: "\"A new attempt starts after the day the goal ende"···, __pickleIndex: "101", exampleTags: []) | @F009 @AC-051 @FR-012 @US3-AS6 | passed | 00:00:00.1308120 |
| F009 | The earlier demo accounts get no settings change, ending or second attempt | @F009 @AC-095 @FR-030 @US6-AS5 | passed | 00:00:01.0119114 |
| F002 | The role and the identifier are checked before the fields(n: "03", actingUser: "the administrator `ac039.admin.03@example.com`", action: "edits an unknown identifier with the name `\"   \""···, result: "\"This catalog habit does not exist.\"", __pickleIndex: "151", exampleTags: []) | @F002 @AC-039 @FR-016 @US3-AS18 | passed | 00:00:00.1779500 |
| F009 | A new attempt with a value that goal creation refuses is refused with its message(n: "14", settings: "Reduce, count 1 `sweet`, 2 times per day", date: "2026-11-18", message: "\"A Reduce goal with an amount has 1 time per peri"···, __pickleIndex: "119", exampleTags: []) | @F009 @AC-053 @FR-012 @US3-AS6 | passed | 00:00:00.1392446 |
| F004 | An account name is trimmed, and empty means no name(n: "02", name: "no name", result: "no name", __pickleIndex: "274", exampleTags: []) | @F004 @AC-084 @FR-019 @FR-028 @US11-AS1 | passed | 00:00:00.0937533 |
| F004 | The target text follows the slice 2 rules, with the "avoided on" exception(n: "22", settings: "Reduce, yes/no, fixed days Sunday and Monday", targetText: "\"avoided on Mon, Sun\"", __pickleIndex: "108", exampleTags: []) | @F004 @AC-018 @FR-004 @FR-010 | passed | 00:00:00.0947191 |
| F008 | Removing an excusal just before, at and just after the end of the grace period(n: "01", time: "2026-11-13T23:59:59Z", result: "\"excusal removed\" with the state Pending", state: "Pending", __pickleIndex: "31", exampleTags: []) | @F008 @AC-018 @FR-004 @US1-AS8 | passed | 00:00:00.1079965 |
| F007 | Records entered late give the same report as records entered on time | @F007 @AC-019 @FR-008 @US3-AS4 | passed | 00:00:00.1540843 |
| F008 | Another registered user cannot use any use case of this slice on someone else's goal(n: "02", action: "removes the excusal of 2026-11-11", __pickleIndex: "109", exampleTags: []) | @F008 @AC-072 @FR-021 @US5-AS1 | passed | 00:00:00.1813101 |
| F004 | A habit that is not a Published catalog habit is refused as a catalog habit(n: "06", action: "creates a goal with Build, yes/no, fixed days Mond"···, habit: "`A4.014 06 Gone`", __pickleIndex: "77", exampleTags: []) | @F004 @AC-014 @FR-008 @US1-AS8 | passed | 00:00:00.1844975 |
| F004 | The Home greeting follows the time of day in the account's time zone(n: "02", time: "`2026-11-18T03:00:00Z` (05:00 in Kyiv)", greeting: "\"Good morning, Yuri\"", __pickleIndex: "279", exampleTags: []) | @F004 @AC-086 @FR-029 @US11-AS3 | passed | 00:00:00.0953683 |
| F005 | Demo history loading takes a demo password only with at least 8 characters and a digit(n: "03", demoPassword: "`abc`", why: "3 characters, no digit", result: "its result is \"demo password does not meet the pa"···, __pickleIndex: "275", exampleTags: []) | @F005 @AC-069 @FR-030 @US7-AS6 | passed | 00:00:00.4484339 |
| F002 | Browsing by intent returns only that intent(n: "02", intent: "Build", sugar: "does not contain", water: "contains", __pickleIndex: "6", exampleTags: []) | @F002 @AC-004 @FR-009 @US1-AS4 | passed | 00:00:00.0860011 |
| F002 | The text and kind of a suggested starting goal follow fixed rules(n: "16", fields: "Reduce, count 5 `cups`, 2 times per week", text: "\"at most 5 cups, 2 times a week\"", kind: "\"Count · flexible\"", __pickleIndex: "43", exampleTags: []) | @F002 @AC-015 @FR-017 @US2-AS3 | passed | 00:00:00.0966668 |
| F005 | An ended commitment or period stays Pending during its grace period, even when its records reach the target(n: "02", settings: "duration 20 minutes, fixed days on all seven days", value: "20", time: "`2026-11-20T23:59:59Z`", entry: "Pending, grace ends `2026-11-21T00:00:00Z`, progre"···, __pickleIndex: "87", exampleTags: []) | @F005 @AC-021 @FR-012 @US2-AS11 | passed | 00:00:00.1097011 |
| F007 | Demo loading and demo history loading are unchanged, and demo1 to demo3 have no final result | @F007 @AC-046 @FR-031 @US8-AS5 | passed | 00:00:00.6623085 |
| F002 | Field checks refuse a catalog habit with a message per field(n: "02", name: "`\"\"`", description: "none", category: "Body", intent: "Build", icon: "`book-open`", result: "\"Enter a name.\"", __pickleIndex: "71", exampleTags: []) | @F002 @AC-027 @FR-003 @FR-005 @US3-AS10 | passed | 00:00:00.0918067 |
| F009 | An administrator cannot use any use case of this slice(n: "07", action: "reads the goal history", __pickleIndex: "170", exampleTags: []) | @F009 @AC-085 @FR-023 @US5-AS2 | passed | 00:00:00.2140976 |
| F005 | A final per-day yes/no period counts its Yes records(n: "05", settings: "Build, yes/no, 2 times per day", records: "Yes for 2026-11-18", state: "Failed", progress: "progress 1 of 2 times", __pickleIndex: "83", exampleTags: []) | @F005 @AC-020 @FR-014 @US2-AS10 | passed | 00:00:00.1000199 |
| F007 | A second run of demo report loading leaves demo5 unchanged | @F007 @AC-050 @FR-032 @US8-AS9 | passed | 00:00:00.6127117 |
| F005 | The anonymous visitor gets "You are not signed in." from every use case of this slice(n: "02", useCase: "change, with the owner's record identifier", __pickleIndex: "202", exampleTags: []) | @F005 @AC-050 @FR-018 @US6-AS4 | passed | 00:00:00.1096441 |
| F004 | The Home greeting follows the time of day in the account's time zone(n: "03", time: "`2026-11-18T09:59:00Z` (11:59 in Kyiv)", greeting: "\"Good morning, Yuri\"", __pickleIndex: "280", exampleTags: []) | @F004 @AC-086 @FR-029 @US11-AS3 | passed | 00:00:00.0903024 |
| F007 | Consistency counts Met against Met, Failed and Missed final results | @F007 @AC-001 @FR-001 @FR-002 @FR-007 @US1-AS1 | passed | 00:00:00.1696423 |
| F002 | Demo loading without a valid demo password creates no catalog and no custom habit(n: "01", demoPassword: "absent", result: "\"no demo password configured\"", __pickleIndex: "241", exampleTags: []) | @F002 @AC-063 @FR-030 @FR-031 @US6-AS4 | passed | 00:00:00.3722998 |
| F001 | Administrator creation checks for a missing password before it looks for a registered user | @F001 @AC-052 @FR-014 | passed | 00:00:00.1384467 |
| F002 | The anonymous visitor has no access to custom habits(n: "04", action: "edits `Secret` by its identifier, with the name `S"···, __pickleIndex: "217", exampleTags: []) | @F002 @AC-055 @FR-023 @US4-AS9 | passed | 00:00:00.0836827 |
| F009 | A new attempt with a value that goal creation refuses is refused with its message(n: "11", settings: "Build, duration 10 minutes, fixed days with no day", date: "2026-11-18", message: "\"Choose at least one day.\"", __pickleIndex: "116", exampleTags: []) | @F009 @AC-053 @FR-012 @US3-AS6 | passed | 00:00:00.1424062 |
| F008 | The pause checks come in their order(n: "03", days: "from 2026-11-24 until 2026-11-23", reason: "`x` repeated 201 times", result: "\"The last day cannot be before the first day.\"", __pickleIndex: "52", exampleTags: []) | @F008 @AC-028 @FR-006 | passed | 00:00:00.1065056 |
| F004 | Administrators read and change their own time zone; anonymous visitors cannot | @F004 @AC-079 @FR-026 @US10-AS8 | passed | 00:00:00.1285317 |
| F007 | After a time zone change each result is evaluated with the version of its own date(n: "01", read: "2026-11-06T23:00:00Z", consistency: "\"100% (3 of 3)\"", results: "2026-11-01 Met, 2026-11-02 Met, 2026-11-03 Met, 20"···, __pickleIndex: "39", exampleTags: []) | @F007 @AC-020 @FR-009 @US3-AS5 | passed | 00:00:00.1200091 |
| F002 | Search matches part of the name, trimmed and ignoring case(n: "02", search: "`\"MORNING\"`", morning: "contains", evening: "does not contain", __pickleIndex: "9", exampleTags: []) | @F002 @AC-005 @FR-009 @US1-AS5 | passed | 00:00:00.0922038 |
| F008 | A pause needs a first and a last day(n: "03", days: "with no first day and no last day", __pickleIndex: "49", exampleTags: []) | @F008 @AC-027 @FR-006 | passed | 00:00:00.0897849 |
| F009 | A change with a value that goal creation refuses is refused with its message(n: "07", settings: "Build, count 20 with no unit, fixed days on all se"···, message: "\"Enter a unit, for example pages.\"", __pickleIndex: "27", exampleTags: []) | @F009 @AC-011 @FR-003 @US1-AS9 | passed | 00:00:00.1109731 |
| F009 | Only an ended goal can start a new attempt(n: "03", action: "starts a new attempt with no Build or Reduce, dura"···, __pickleIndex: "123", exampleTags: []) | @F009 @AC-054 @FR-011 @FR-012 @US3-AS7 | passed | 00:00:00.1063252 |
| F007 | A per-week or per-day result counts only from the end of its grace period(n: "02", settings: "Build, yes/no, 1 time per week", created: "2026-11-02T08:00:00Z", start: "2026-11-02", records: "nothing", read: "2026-11-11T00:00:00Z", consistency: "\"0% (0 of 1)\"", current: "\"0 weeks\"", first: "2026-11-02 – 2026-11-08 Missed", __pickleIndex: "113", exampleTags: []) | @F007 @AC-062 @FR-001 @FR-003 @FR-008 | passed | 00:00:00.1098960 |
| F008 | A record kept on a Paused date can be changed or deleted, and the date stays Paused(n: "01", action: "changes the record of 2026-11-16 to 9", records: "record 9", __pickleIndex: "70", exampleTags: []) | @F008 @AC-041 @FR-009 @FR-017 @US2-AS10 | passed | 00:00:00.1181159 |
| F001 | Administrator creation does not turn a registered user into an administrator | @F001 @AC-042 @FR-014 @US4-AS3 | passed | 00:00:00.0974329 |
| F008 | Excused and Paused results neither extend nor reset a streak | @F008 @AC-054 @FR-014 @US3-AS2 | passed | 00:00:00.1375730 |
| F009 | A per-week goal's change applies from the next Monday | @F009 @AC-007 @FR-002 @FR-005 @US1-AS7 | passed | 00:00:00.1034727 |
| F008 | Removing an excusal just before, at and just after the end of the grace period(n: "02", time: "2026-11-14T00:00:00Z", result: "\"This excusal can no longer be removed.\"", state: "Excused", __pickleIndex: "32", exampleTags: []) | @F008 @AC-018 @FR-004 @US1-AS8 | passed | 00:00:00.0967911 |
| F008 | A pause cannot share a date with another pause of the goal, but may touch it(n: "02", first: "2026-11-22", last: "2026-11-22", result: "\"This goal already has a pause on these dates.\"", __pickleIndex: "44", exampleTags: []) | @F008 @AC-026 @FR-006 @US2-AS4 | passed | 00:00:00.1027365 |
| F002 | For custom habits the acting user and ownership come first, the name check last(n: "03", actingUser: "the registered user `ac057.b.03@example.com`", action: "edits an unknown identifier with the name `\"   \""···, result: "\"This custom habit does not exist.\"", __pickleIndex: "228", exampleTags: []) | @F002 @AC-057 @FR-005 @FR-016 @US4-AS11 | passed | 00:00:00.1636256 |
| F004 | An anonymous visitor gets no Home heading, no name change and no profile(n: "03", action: "reads their profile", __pickleIndex: "295", exampleTags: []) | @F004 @AC-091 @FR-023 @FR-028 @FR-029 @FR-030 @US11-AS8 | passed | 00:00:00.0016433 |
| F005 | The lowest and highest amounts are accepted and kept(n: "01", measurement: "count 5 `pages`", value: "0", __pickleIndex: "25", exampleTags: []) | @F005 @AC-008 @FR-004 @FR-005 | passed | 00:00:00.1074304 |
| F002 | Publish and unpublish check the acting user and the role before the identifier(n: "03", actingUser: "the anonymous visitor", action: "publishes", result: "\"You are not signed in.\"", __pickleIndex: "195", exampleTags: []) | @F002 @AC-046 @FR-016 | passed | 00:00:00.0812361 |
| F002 | Demo accounts that demo loading creates get their demo custom habits | @F002 @AC-064 @FR-024 @FR-031 @US6-AS5 | passed | 00:00:00.5956335 |
| F005 | A day that has not begun on the goal's timeline cannot be recorded(n: "08", timeZone: "UTC", schedule: "3 times per week", time: "`2026-11-18T10:00:00Z`", date: "2026-11-20", result: "the result is \"You cannot record a day that has n"···, __pickleIndex: "16", exampleTags: []) | @F005 @AC-006 @FR-002 @US1-AS6 | passed | 00:00:00.0986979 |
| F004 | After a move east, a commitment in progress is still the next one(n: "02", time: "`2026-11-19T04:59:59Z`", next: "2026-11-18", __pickleIndex: "264", exampleTags: []) | @F004 @AC-078 @FR-014 @FR-026 | passed | 00:00:00.1076496 |
| F005 | Changing a record checks the record, the value and the note as recording does, and stores only what belongs to the measurement(n: "11", measurement: "count 5 `pages`", before: "5", change: "the record of 2026-11-18 to -1 with the note a tex"···, result: "the result is \"Enter a whole number from 0 to 999"···, __pickleIndex: "235", exampleTags: []) | @F005 @AC-064 @FR-004 @FR-005 @FR-006 @FR-007 | passed | 00:00:00.1021570 |
| F001 | Administrator creation refuses a password that breaks the password rule(email: "\"seventh.admin@example.com\"", password: "\"curatorship\"", whyItBreaksTheRule: "11 characters, no digit", __pickleIndex: "72", exampleTags: []) | @F001 @AC-046 @FR-002 @FR-014 @US4-AS7 | passed | 00:00:00.1078069 |
| F004 | An account name is trimmed, and empty means no name(n: "04", name: "the name `\"\"`", result: "no name", __pickleIndex: "276", exampleTags: []) | @F004 @AC-084 @FR-019 @FR-028 @US11-AS1 | passed | 00:00:00.0825270 |
| F002 | Demo loading loads the seed catalog into an empty catalog | @F002 @AC-060 @FR-030 @US6-AS1 | passed | 00:00:00.5514809 |
| F002 | A user's custom-habit name is taken, ignoring case and spaces(n: "02", action: "edits `Evening walk`", __pickleIndex: "202", exampleTags: []) | @F002 @AC-051 @FR-004 @FR-005 @US4-AS5 | passed | 00:00:00.0928035 |
| F001 | A password change to a password that breaks the password rule is refused(email: "\"weak.new7@example.com\"", newPassword: "\"runnin4\"", whyItBreaksTheRule: "7 characters, with a digit", __pickleIndex: "53", exampleTags: []) | @F001 @AC-034 @FR-002 @FR-013 @US6-AS3 | passed | 00:00:00.1889273 |
| F009 | The next boundary just before and just after midnight and a week's end(n: "04", goal: "`Yoga, 3 times a week`", time: "2026-11-23T00:00:00Z", settings: "Build, yes/no, 4 times per week", from: "2026-11-30", __pickleIndex: "14", exampleTags: []) | @F009 @AC-009 @FR-002 | passed | 00:00:00.0983480 |
| F004 | A habit that no goal uses is unpublished at once(n: "02", confirmation: "with confirmation", __pickleIndex: "207", exampleTags: []) | @F004 @AC-059 @FR-019 @FR-033 @US7-AS4 | passed | 00:00:00.0902413 |
| F008 | A date in a pause cannot be excused, also when it has not begun(n: "02", date: "2026-11-18", __pickleIndex: "21", exampleTags: []) | @F008 @AC-011 @FR-002 @FR-007 | passed | 00:00:00.0976202 |
| F002 | A Reduce amount of 0 is accepted and shown as "at most 0" | @F002 @AC-038 @FR-007 @FR-017 @US3-AS17 | passed | 00:00:00.0950052 |
| F001 | Administrator creation refuses an email that is not valid | @F001 @AC-045 @FR-003 @FR-014 @US4-AS6 | passed | 00:00:00.0022568 |
| F005 | An administrator gets "Goals are for registered users." from every use case of this slice(n: "06", useCase: "recordable now", __pickleIndex: "199", exampleTags: []) | @F005 @AC-049 @FR-018 @US6-AS3 | passed | 00:00:00.1863234 |
| F009 | An ending note of 500 characters is accepted, and the note is trimmed(n: "01", outcome: "Achieved", given: "`x` repeated 500 times", stored: "the note `x` repeated 500 times", __pickleIndex: "65", exampleTags: []) | @F009 @AC-030 @FR-007 @US2-AS7 | passed | 00:00:00.1145915 |
| F008 | A commitment of a period-based goal cannot be excused(n: "01", goal: "`Yoga, 3 times a week`", entry: "2026-11-09 – 2026-11-15 Due", __pickleIndex: "16", exampleTags: []) | @F008 @AC-009 @FR-002 @US1-AS6 | passed | 00:00:00.0989495 |
| F005 | The other kinds of target, just inside, at and just past their target(n: "10", settings: "Reduce, duration 30 minutes, fixed days on all sev"···, records: "30 for 2026-11-18", state: "Met", progress: "progress 30 of 30", __pickleIndex: "246", exampleTags: []) | @F005 @AC-066 @FR-014 | passed | 00:00:00.1133524 |
| F004 | A goal that has not started gives its start date | @F004 @AC-024 @FR-013 @FR-014 @US2-AS3 | passed | 00:00:00.1190174 |
