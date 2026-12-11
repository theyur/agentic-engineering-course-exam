# AC results

Scope: current feature F014 only (regression not run)
Date: 2026-12-11

## Current feature (F014)

Total: 144 · passed: 137 · failed: 7 · pending: 0 · skipped: 0

| Feature | Scenario | Tags | Outcome | Duration |
|---|---|---|---|---|
| F014 | Range consistency without final results is N/A(from: "2026-03-05", to: "2026-03-07", __pickleIndex: "95", exampleTags: []) | @F014 @AC-028 @FR-017 @US3-AS4 | passed | 00:00:00.1237659 |
| F014 | Attempt reports are not merged and streaks carry their unit | @F014 @AC-030 @FR-018 @US3-AS6 | passed | 00:00:00.1459129 |
| F014 | Range consistency treats an overlapping weekly period as a whole(from: "2026-03-05", to: "2026-03-06", consistency: "100% (1 of 1)", __pickleIndex: "125", exampleTags: []) | @F014 @AC-039 @FR-017 @US2-AS8 | passed | 00:00:00.1366665 |
| F014 | Attempt reads of another user's goal or a wrong attempt are not found(actor: "`hal`", read: "the report", attempt: "attempt 3 of \"Running\"", result: "\"This attempt does not exist.\"", __pickleIndex: "104", exampleTags: []) | @F014 @AC-031 @FR-021 @US3-AS7 | passed | 00:00:00.2452091 |
| F014 | Token status shows issuance and expiry without the secret | @F014 @AC-002 @FR-001 @FR-004 @US1-AS2 | passed | 00:00:00.1052223 |
| F014 | The goal history lists ended attempts with outcome, dates and figures, without ending notes | @F014 @AC-037 @FR-013 @FR-023 @US3-AS1 | passed | 00:00:00.2280315 |
| F014 | An invalid range or state filter in a results read is a validation failure(user: "`hal`", scope: "the commitments of attempt 1 of \"Running\"", from: "2026-02-13", to: "2026-02-02", filter: "none", result: "the validation failure \"Choose a range of 1 to 36"···, __pickleIndex: "55", exampleTags: []) | @F014 @AC-022 @FR-016 @US2-AS9 | passed | 00:00:00.2476394 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`admin`", read: "the commitments of \"Morning yoga\" from 2026-03-0"···, __pickleIndex: "69", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4543297 |
| F014 | The own-goals read covers each goal's latest attempt plus ended attempts' Pending results(state: "Met", results: "\"Sit-ups\" 2026-03-06 attempt 1", __pickleIndex: "109", exampleTags: []) | @F014 @AC-032 @FR-014 @FR-015 @US3-AS8 | passed | 00:00:00.1875622 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`admin`", read: "the report of attempt 1 of \"Running\"", __pickleIndex: "77", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.5097391 |
| F014 | Attempt reads of another user's goal or a wrong attempt are not found(actor: "`fay`", read: "the range consistency from 2026-02-02 to 2026-02-1"···, attempt: "attempt 1 of `hal`'s goal \"Running\"", result: "\"This goal does not exist.\"", __pickleIndex: "100", exampleTags: []) | @F014 @AC-031 @FR-021 @US3-AS7 | passed | 00:00:00.2453437 |
| F014 | The own-goals read covers each goal's latest attempt plus ended attempts' Pending results(state: "Pending", results: "\"Sit-ups\" 2026-03-09 attempt 1; \"Walking\" 2026"···, __pickleIndex: "108", exampleTags: []) | @F014 @AC-032 @FR-014 @FR-015 @US3-AS8 | passed | 00:00:00.1905310 |
| F014 | Range consistency treats an overlapping weekly period as a whole(from: "2026-03-10", to: "2026-03-11", consistency: "N/A", __pickleIndex: "127", exampleTags: []) | @F014 @AC-039 @FR-017 @US2-AS8 | passed | 00:00:00.1204827 |
| F014 | A recorded result below its target is returned as Failed, not as Missed(state: "Failed", dates: "2026-03-03", __pickleIndex: "139", exampleTags: []) | @F014 @AC-045 @FR-014 @FR-015 | passed | 00:00:00.1318233 |
| F014 | Expiry counts 30 elapsed days, also across a clock change in the account's time zone(instant: "2026-04-09T09:00:00Z", result: "no authenticated identity", __pickleIndex: "137", exampleTags: []) | @F014 @AC-043 @FR-002 @FR-007 | passed | 00:00:00.1221646 |
| F014 | A Pending result becomes Missed when its grace period ends(instant: "2026-03-11T23:59:59Z", state: "Pending", __pickleIndex: "38", exampleTags: []) | @F014 @AC-018 @FR-019 @US2-AS4 | passed | 00:00:00.1366087 |
| F014 | An earlier attempt's range figures are read by attempt | @F014 @AC-035 @FR-017 @US3-AS10 | passed | 00:00:00.1239995 |
| F014 | Anonymous visitors, administrators and deactivated users cannot manage tokens(actor: "`carl`", operation: "token revocation", __pickleIndex: "24", exampleTags: []) | @F014 @AC-009 @FR-010 @US1-AS8 | passed | 00:00:00.2947417 |
| F014 | A recorded result below its target is returned as Failed, not as Missed(state: "Missed", dates: "2026-03-04", __pickleIndex: "140", exampleTags: []) | @F014 @AC-045 @FR-014 @FR-015 | passed | 00:00:00.1273104 |
| F014 | An invalid range in a range consistency request is a validation failure(user: "`hal`", scope: "attempt 1 of \"Running\"", from: "2026-02-13", to: "2026-02-02", result: "the validation failure \"Choose a range of 1 to 36"···, __pickleIndex: "118", exampleTags: []) | @F014 @AC-036 @FR-016 @US3-AS11 | passed | 00:00:00.2519774 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "an anonymous visitor", read: "the range consistency of \"Morning yoga\" from 202"···, __pickleIndex: "62", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4209314 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`admin`", read: "the current goals", __pickleIndex: "68", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4426436 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "an anonymous visitor", read: "the commitments of attempt 1 of \"Running\" from 2"···, __pickleIndex: "60", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4192321 |
| F014 | An invalid range or state filter in a results read is a validation failure(user: "`hal`", scope: "the commitments of attempt 1 of \"Running\"", from: "2026-01-01", to: "2027-01-02", filter: "none", result: "the validation failure \"Choose a range of 1 to 36"···, __pickleIndex: "56", exampleTags: []) | @F014 @AC-022 @FR-016 @US2-AS9 | passed | 00:00:00.2417091 |
| F014 | Expiry counts 30 elapsed days, also across a clock change in the account's time zone(instant: "2026-04-09T08:59:59Z", result: "the account `ana`", __pickleIndex: "136", exampleTags: []) | @F014 @AC-043 @FR-002 @FR-007 | passed | 00:00:00.1048624 |
| F014 | An invalid range or state filter in a results read is a validation failure(user: "`fay`", scope: "the commitments of \"Morning yoga\"", from: "2026-03-13", to: "2026-03-02", filter: "none", result: "the validation failure \"Choose a range of 1 to 36"···, __pickleIndex: "47", exampleTags: []) | @F014 @AC-022 @FR-016 @US2-AS9 | passed | 00:00:00.2391395 |
| F014 | Reads without a goal identifier return only the acting user's own data(read: "their current goals", __pickleIndex: "132", exampleTags: []) | @F014 @AC-042 @FR-021 | passed | 00:00:00.2237104 |
| F014 | A user without goals, or a range without results, gets successful empty results(user: "`lea`", read: "the commitments and evaluation periods of their ow"···, result: "a successful empty list", __pickleIndex: "41", exampleTags: []) | @F014 @AC-019 @FR-020 @US2-AS5 | passed | 00:00:00.2246498 |
| F014 | An invalid range or state filter in a results read is a validation failure(user: "`fay`", scope: "the commitments of \"Morning yoga\"", from: "2026-03-02", to: "2026-03-13", filter: "Overdue", result: "the validation failure \"Choose a valid evaluation"···, __pickleIndex: "51", exampleTags: []) | @F014 @AC-022 @FR-016 @US2-AS9 | passed | 00:00:00.2383835 |
| F014 | Goal-specific reads of another user's goal give the not-found result(read: "the attempts", __pickleIndex: "130", exampleTags: []) | @F014 @AC-041 @FR-021 @US2-AS6 | passed | 00:00:00.2045501 |
| F014 | A future start date or an active pause does not end a goal | @F014 @AC-015 @FR-012 @US2-AS10 | passed | 00:00:00.1195844 |
| F014 | An invalid range in a range consistency request is a validation failure(user: "`ivy`", scope: "\"Cold shower\"", from: "2026-01-01", to: "2027-01-02", result: "the validation failure \"Choose a range of 1 to 36"···, __pickleIndex: "116", exampleTags: []) | @F014 @AC-036 @FR-016 @US3-AS11 | passed | 00:00:00.2482508 |
| F014 | A token is valid up to, but not at, its expiration instant(instant: "2026-04-09T08:59:59Z", result: "the account `ana`", __pickleIndex: "5", exampleTags: []) | @F014 @AC-006 @FR-007 @US1-AS5 | passed | 00:00:00.1019179 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`carl`", read: "the report of \"Rowing\"", __pickleIndex: "86", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4241807 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`carl`", read: "the attempts of \"Rowing\"", __pickleIndex: "84", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4602849 |
| F014 | Range consistency without final results is N/A(from: "2026-03-09", to: "2026-03-11", __pickleIndex: "96", exampleTags: []) | @F014 @AC-028 @FR-017 @US3-AS4 | passed | 00:00:00.1953799 |
| F014 | Anonymous visitors, administrators and deactivated users cannot manage tokens(actor: "`admin`", operation: "token status", __pickleIndex: "18", exampleTags: []) | @F014 @AC-009 @FR-010 @US1-AS8 | passed | 00:00:00.2894223 |
| F014 | Goal attempts show each attempt's outcome, dates and own figures, without the ending note | @F014 @AC-025 @FR-013 @FR-023 @US3-AS1 | passed | 00:00:00.1463932 |
| F014 | Anonymous visitors, administrators and deactivated users cannot manage tokens(actor: "`carl`", operation: "token status", __pickleIndex: "22", exampleTags: []) | @F014 @AC-009 @FR-010 @US1-AS8 | passed | 00:00:00.2879981 |
| F014 | Range consistency counts Met results out of final results(from: "2026-03-08", to: "2026-03-08", consistency: "100% (1 of 1)", __pickleIndex: "94", exampleTags: []) | @F014 @AC-027 @FR-017 @US3-AS3 | passed | 00:00:00.1223591 |
| F014 | An invalid range or state filter in a results read is a validation failure(user: "`fay`", scope: "the commitments of their own goals", from: "2026-03-02", to: "2026-03-13", filter: "Overdue", result: "the validation failure \"Choose a valid evaluation"···, __pickleIndex: "54", exampleTags: []) | @F014 @AC-022 @FR-016 @US2-AS9 | passed | 00:00:00.2364889 |
| F014 | A user without goals, or a range without results, gets successful empty results(user: "`fay`", read: "the commitments of \"Morning yoga\" from 2026-02-0"···, result: "a successful empty list", __pickleIndex: "42", exampleTags: []) | @F014 @AC-019 @FR-020 @US2-AS5 | passed | 00:00:00.2206566 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`admin`", read: "the goal history", __pickleIndex: "75", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4391167 |
| F014 | Attempt reads of another user's goal or a wrong attempt are not found(actor: "`hal`", read: "the report", attempt: "the attempt identifier of attempt 2 of \"Running\""···, result: "\"This attempt does not exist.\"", __pickleIndex: "106", exampleTags: []) | @F014 @AC-031 @FR-021 @US3-AS7 | passed | 00:00:00.2405920 |
| F014 | Reads without a goal identifier return only the acting user's own data(read: "the commitments of their own goals from 2026-03-02"···, __pickleIndex: "134", exampleTags: []) | @F014 @AC-042 @FR-021 | passed | 00:00:00.2268362 |
| F014 | Missing, malformed and unknown tokens authenticate nobody(token: "S1 with its last character replaced by a different"···, __pickleIndex: "10", exampleTags: []) | @F014 @AC-007 @FR-007 @US1-AS6 | passed | 00:00:00.1065142 |
| F014 | An invalid range in a range consistency request is a validation failure(user: "`hal`", scope: "attempt 1 of \"Running\"", from: "2026-01-01", to: "2027-01-01", result: "83% (5 of 6)", __pickleIndex: "120", exampleTags: []) | @F014 @AC-036 @FR-016 @US3-AS11 | passed | 00:00:00.2422895 |
| F014 | Range consistency counts Met results out of final results(from: "2026-03-02", to: "2026-03-03", consistency: "50% (1 of 2)", __pickleIndex: "92", exampleTags: []) | @F014 @AC-027 @FR-017 @US3-AS3 | passed | 00:00:00.1266647 |
| F014 | A state filter returns only results in that state(state: "Failed", dates: "none (a successful empty result)", __pickleIndex: "37", exampleTags: []) | @F014 @AC-017 @FR-015 @US2-AS3 | passed | 00:00:00.1181061 |
| F014 | Anonymous visitors, administrators and deactivated users cannot manage tokens(actor: "`admin`", operation: "token generation", __pickleIndex: "17", exampleTags: []) | @F014 @AC-009 @FR-010 @US1-AS8 | passed | 00:00:00.2883101 |
| F014 | Attempt reads of another user's goal or a wrong attempt are not found(actor: "`hal`", read: "the commitments from 2026-03-02 to 2026-03-13", attempt: "the attempt identifier of attempt 2 of \"Running\""···, result: "\"This attempt does not exist.\"", __pickleIndex: "105", exampleTags: []) | @F014 @AC-031 @FR-021 @US3-AS7 | passed | 00:00:00.2440553 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`carl`", read: "the commitments of \"Rowing\" from 2026-03-02 to 2"···, __pickleIndex: "79", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4225782 |
| F014 | An invalid range or state filter in a results read is a validation failure(user: "`fay`", scope: "the commitments of \"Morning yoga\"", from: "2026-01-01", to: "2027-01-01", filter: "none", result: "a successful result", __pickleIndex: "49", exampleTags: []) | @F014 @AC-022 @FR-016 @US2-AS9 | passed | 00:00:00.2353776 |
| F014 | A user without goals, or a range without results, gets successful empty results(user: "`lea`", read: "their current goals", result: "a successful empty list", __pickleIndex: "40", exampleTags: []) | @F014 @AC-019 @FR-020 @US2-AS5 | passed | 00:00:00.2329996 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`admin`", read: "the commitments of their own goals from 2026-03-02"···, __pickleIndex: "71", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4214739 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "an anonymous visitor", read: "the goal history", __pickleIndex: "65", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4209119 |
| F014 | An invalid range or state filter in a results read is a validation failure(user: "`fay`", scope: "the commitments of \"Morning yoga\"", from: "2026-01-01", to: "2027-01-02", filter: "none", result: "the validation failure \"Choose a range of 1 to 36"···, __pickleIndex: "48", exampleTags: []) | @F014 @AC-022 @FR-016 @US2-AS9 | passed | 00:00:00.2374370 |
| F014 | A correction is reflected on the next read | @F014 @AC-029 @FR-019 @US3-AS5 | passed | 00:00:00.1529139 |
| F014 | The Excused and Paused state filters return results in those states(state: "Met", dates: "2026-03-02, 2026-03-06", __pickleIndex: "124", exampleTags: []) | @F014 @AC-038 @FR-015 @US2-AS3 | passed | 00:00:00.1408454 |
| F014 | Goal-specific reads of another user's goal give the not-found result(read: "the report", __pickleIndex: "131", exampleTags: []) | @F014 @AC-041 @FR-021 @US2-AS6 | passed | 00:00:00.2053990 |
| F014 | Another user's goal and an unknown goal give the same not-found result(goal: "a goal identifier that belongs to no goal", __pickleIndex: "46", exampleTags: []) | @F014 @AC-021 @FR-021 @US2-AS6 | passed | 00:00:00.2069196 |
| F014 | Deactivation invalidates the token and reactivation does not restore it | @F014 @AC-008 @FR-009 @FR-010 @US1-AS7 | passed | 00:00:00.2169973 |
| F014 | Anonymous visitors, administrators and deactivated users cannot manage tokens(actor: "`carl`", operation: "token regeneration", __pickleIndex: "23", exampleTags: []) | @F014 @AC-009 @FR-010 @US1-AS8 | passed | 00:00:00.2893499 |
| F014 | Anonymous visitors, administrators and deactivated users cannot manage tokens(actor: "an anonymous visitor", operation: "token regeneration", __pickleIndex: "15", exampleTags: []) | @F014 @AC-009 @FR-010 @US1-AS8 | passed | 00:00:00.2898780 |
| F014 | The own-goals read covers each goal's latest attempt plus ended attempts' Pending results(state: "Missed", results: "none (a successful empty result)", __pickleIndex: "110", exampleTags: []) | @F014 @AC-032 @FR-014 @FR-015 @US3-AS8 | passed | 00:00:00.1840222 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`carl`", read: "the commitments of attempt 1 of \"Rowing\" from 20"···, __pickleIndex: "80", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4785736 |
| F014 | An invalid range in a range consistency request is a validation failure(user: "`ivy`", scope: "\"Cold shower\"", from: "2026-01-01", to: "2027-01-01", result: "50% (2 of 4)", __pickleIndex: "117", exampleTags: []) | @F014 @AC-036 @FR-016 @US3-AS11 | passed | 00:00:00.2553343 |
| F014 | Reads without a goal identifier return only the acting user's own data(read: "their goal history", __pickleIndex: "133", exampleTags: []) | @F014 @AC-042 @FR-021 | passed | 00:00:00.2262348 |
| F014 | An invalid range in a range consistency request is a validation failure(user: "`ivy`", scope: "\"Cold shower\"", from: "2026-03-11", to: "2026-03-02", result: "the validation failure \"Choose a range of 1 to 36"···, __pickleIndex: "115", exampleTags: []) | @F014 @AC-036 @FR-016 @US3-AS11 | passed | 00:00:00.2449362 |
| F014 | A weekly period overlapping the range is returned and evaluated whole | @F014 @AC-020 @FR-014 @US2-AS8 | passed | 00:00:00.1231423 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`admin`", read: "the attempts of \"Running\"", __pickleIndex: "74", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4602236 |
| F014 | An attempt's results use the settings version in effect for each date | @F014 @AC-026 @FR-014 @FR-019 @US3-AS2 | passed | 00:00:00.9666689 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`carl`", read: "the report of attempt 1 of \"Rowing\"", __pickleIndex: "87", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.5662814 |
| F014 | Range consistency counts Met results out of final results(from: "2026-03-02", to: "2026-03-11", consistency: "50% (2 of 4)", __pickleIndex: "91", exampleTags: []) | @F014 @AC-027 @FR-017 @US3-AS3 | passed | 00:00:00.1271904 |
| F014 | The own-goals read returns commitments and evaluation periods together(state: "Due", results: "\"Morning yoga\" the commitment on 2026-03-11; \"W"···, __pickleIndex: "141", exampleTags: []) | @F014 @AC-046 @FR-014 @FR-015 | passed | 00:00:00.1439829 |
| F014 | A state filter returns only results in that state(state: "Due", dates: "2026-03-11", __pickleIndex: "35", exampleTags: []) | @F014 @AC-017 @FR-015 @US2-AS3 | passed | 00:00:00.1179292 |
| F014 | An invalid range in a range consistency request is a validation failure(user: "`hal`", scope: "attempt 1 of \"Running\"", from: "2026-01-01", to: "2027-01-02", result: "the validation failure \"Choose a range of 1 to 36"···, __pickleIndex: "119", exampleTags: []) | @F014 @AC-036 @FR-016 @US3-AS11 | passed | 00:00:00.2435769 |
| F014 | A state filter returns only results in that state(state: "Upcoming", dates: "2026-03-13", __pickleIndex: "36", exampleTags: []) | @F014 @AC-017 @FR-015 @US2-AS3 | passed | 00:00:00.1239868 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "an anonymous visitor", read: "the report of attempt 1 of \"Running\"", __pickleIndex: "67", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4603630 |
| F014 | The own-goals read returns commitments and evaluation periods together(state: "Pending", results: "\"Morning yoga\" the commitment on 2026-03-09", __pickleIndex: "142", exampleTags: []) | @F014 @AC-046 @FR-014 @FR-015 | passed | 00:00:00.1388581 |
| F014 | Regenerating returns a new secret once and invalidates the previous token | @F014 @AC-003 @FR-001 @FR-003 @FR-005 @US1-AS3 | failed | 00:00:00.1086212 |
| F014 | The Excused and Paused state filters return results in those states(state: "Excused", dates: "2026-03-04", __pickleIndex: "122", exampleTags: []) | @F014 @AC-038 @FR-015 @US2-AS3 | passed | 00:00:00.1203833 |
| F014 | Anonymous visitors, administrators and deactivated users cannot manage tokens(actor: "`carl`", operation: "token generation", __pickleIndex: "21", exampleTags: []) | @F014 @AC-009 @FR-010 @US1-AS8 | passed | 00:00:00.2882159 |
| F014 | Another user's goal and an unknown goal give the same not-found result(goal: "`fay`'s goal \"Morning yoga\"", __pickleIndex: "45", exampleTags: []) | @F014 @AC-021 @FR-021 @US2-AS6 | passed | 00:00:00.2049864 |
| F014 | Token management affects only the acting user's own token | @F014 @AC-012 @FR-011 @US1-AS9 | failed | 00:00:00.1998944 |
| F014 | The own-goals read returns commitments and evaluation periods together(state: "Met", results: "none (a successful empty result)", __pickleIndex: "143", exampleTags: []) | @F014 @AC-046 @FR-014 @FR-015 | passed | 00:00:00.1418420 |
| F014 | Personal reads return no notes or reasons | @F014 @AC-024 @FR-023 @US2-AS11 | failed | 00:00:00.0216706 |
| F014 | Attempt reads of another user's goal or a wrong attempt are not found(actor: "`hal`", read: "the commitments from 2026-03-02 to 2026-03-13", attempt: "attempt 3 of \"Running\"", result: "\"This attempt does not exist.\"", __pickleIndex: "102", exampleTags: []) | @F014 @AC-031 @FR-021 @US3-AS7 | passed | 00:00:00.2434836 |
| F014 | Expiry counts 30 elapsed days, also across a clock change in the account's time zone(instant: "2026-04-09T08:00:00Z", result: "the account `ana`", __pickleIndex: "135", exampleTags: []) | @F014 @AC-043 @FR-002 @FR-007 | passed | 00:00:00.1061982 |
| F014 | An invalid range or state filter in a results read is a validation failure(user: "`fay`", scope: "the commitments of their own goals", from: "2026-01-01", to: "2027-01-02", filter: "none", result: "the validation failure \"Choose a range of 1 to 36"···, __pickleIndex: "53", exampleTags: []) | @F014 @AC-022 @FR-016 @US2-AS9 | passed | 00:00:00.2368525 |
| F014 | Personal reads return the goal's own name, its habit name and its unit, for catalog and custom habits | @F014 @AC-044 @FR-012 @FR-023 | passed | 00:00:00.3258681 |
| F014 | Anonymous visitors, administrators and deactivated users cannot manage tokens(actor: "an anonymous visitor", operation: "token generation", __pickleIndex: "13", exampleTags: []) | @F014 @AC-009 @FR-010 @US1-AS8 | passed | 00:00:00.2886434 |
| F014 | Validation returns the account the token was issued to | @F014 @AC-011 @FR-008 | passed | 00:00:00.1995940 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`admin`", read: "the report of \"Morning yoga\"", __pickleIndex: "76", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4225759 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`carl`", read: "the goal history", __pickleIndex: "85", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4315936 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "an anonymous visitor", read: "the current goals", __pickleIndex: "58", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4437999 |
| F014 | Anonymous visitors, administrators and deactivated users cannot manage tokens(actor: "`admin`", operation: "token regeneration", __pickleIndex: "19", exampleTags: []) | @F014 @AC-009 @FR-010 @US1-AS8 | passed | 00:00:00.2896067 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "an anonymous visitor", read: "the report of \"Morning yoga\"", __pickleIndex: "66", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4764007 |
| F014 | A state filter returns only results in that state(state: "Met", dates: "2026-03-02, 2026-03-06", __pickleIndex: "32", exampleTags: []) | @F014 @AC-017 @FR-015 @US2-AS3 | passed | 00:00:00.1160598 |
| F014 | A goal-scoped read covers the latest attempt only | @F014 @AC-034 @FR-014 @FR-017 @US3-AS10 | passed | 00:00:00.1311669 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`admin`", read: "the range consistency of \"Morning yoga\" from 202"···, __pickleIndex: "72", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4283112 |
| F014 | A password change revokes the token | @F014 @AC-013 @FR-024 @US1-AS13 | passed | 00:00:00.2673884 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "an anonymous visitor", read: "the commitments of their own goals from 2026-03-02"···, __pickleIndex: "61", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4163901 |
| F014 | A gap between attempts contains no results(attempt: "2", dates: "2026-03-09, 2026-03-10, 2026-03-11", __pickleIndex: "112", exampleTags: []) | @F014 @AC-033 @FR-014 @US3-AS9 | passed | 00:00:00.1278734 |
| F014 | Status and revocation without a valid token | @F014 @AC-010 @FR-004 @FR-006 @US1-AS11 | failed | 00:00:00.2018286 |
| F014 | Attempt reads of another user's goal or a wrong attempt are not found(actor: "`fay`", read: "the report", attempt: "attempt 1 of `hal`'s goal \"Running\"", result: "\"This goal does not exist.\"", __pickleIndex: "101", exampleTags: []) | @F014 @AC-031 @FR-021 @US3-AS7 | passed | 00:00:00.2415129 |
| F014 | Revoking a token stops it authenticating | @F014 @AC-004 @FR-001 @FR-006 @US1-AS4 | failed | 00:00:00.1075441 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`carl`", read: "the commitments of their own goals from 2026-03-02"···, __pickleIndex: "81", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4488902 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "an anonymous visitor", read: "the attempts of \"Running\"", __pickleIndex: "64", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4557662 |
| F014 | Missing, malformed and unknown tokens authenticate nobody(token: "the text \"abc\"", __pickleIndex: "9", exampleTags: []) | @F014 @AC-007 @FR-007 @US1-AS6 | passed | 00:00:00.1041454 |
| F014 | A state filter returns only results in that state(state: "Pending", dates: "2026-03-09", __pickleIndex: "34", exampleTags: []) | @F014 @AC-017 @FR-015 @US2-AS3 | passed | 00:00:00.1115854 |
| F014 | An invalid range or state filter in a results read is a validation failure(user: "`hal`", scope: "the commitments of attempt 1 of \"Running\"", from: "2026-02-02", to: "2026-02-13", filter: "Overdue", result: "the validation failure \"Choose a valid evaluation"···, __pickleIndex: "57", exampleTags: []) | @F014 @AC-022 @FR-016 @US2-AS9 | passed | 00:00:00.2367386 |
| F014 | Missing, malformed and unknown tokens authenticate nobody(token: "the empty text \"\"", __pickleIndex: "8", exampleTags: []) | @F014 @AC-007 @FR-007 @US1-AS6 | passed | 00:00:00.1036168 |
| F014 | Goal-specific reads of another user's goal give the not-found result(read: "the range consistency from 2026-03-02 to 2026-03-1"···, __pickleIndex: "129", exampleTags: []) | @F014 @AC-041 @FR-021 @US2-AS6 | passed | 00:00:00.2064786 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`carl`", read: "the current goals", __pickleIndex: "78", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4202823 |
| F014 | The Excused and Paused state filters return results in those states(state: "Paused", dates: "2026-03-09, 2026-03-11, 2026-03-13", __pickleIndex: "123", exampleTags: []) | @F014 @AC-038 @FR-015 @US2-AS3 | passed | 00:00:00.1197404 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`admin`", read: "the commitments of attempt 1 of \"Running\" from 2"···, __pickleIndex: "70", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4214069 |
| F014 | Current goals contain the goals that have not ended, with their schedule, target, progress and report figures | @F014 @AC-014 @FR-012 @US2-AS1 | passed | 00:00:00.1588501 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "an anonymous visitor", read: "the commitments of \"Morning yoga\" from 2026-03-0"···, __pickleIndex: "59", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4318149 |
| F014 | Attempt reads of another user's goal or a wrong attempt are not found(actor: "`fay`", read: "the commitments from 2026-02-02 to 2026-02-13", attempt: "attempt 1 of `hal`'s goal \"Running\"", result: "\"This goal does not exist.\"", __pickleIndex: "99", exampleTags: []) | @F014 @AC-031 @FR-021 @US3-AS7 | passed | 00:00:00.2411886 |
| F014 | A token is valid up to, but not at, its expiration instant(instant: "2026-04-09T09:00:00Z", result: "no authenticated identity", __pickleIndex: "6", exampleTags: []) | @F014 @AC-006 @FR-007 @US1-AS5 | passed | 00:00:00.1053521 |
| F014 | An invalid range or state filter in a results read is a validation failure(user: "`fay`", scope: "the commitments of \"Morning yoga\"", from: "2026-03-02", to: "2026-03-02", filter: "none", result: "a successful result", __pickleIndex: "50", exampleTags: []) | @F014 @AC-022 @FR-016 @US2-AS9 | passed | 00:00:00.2729298 |
| F014 | A goal's results in a range carry their states at the supplied time | @F014 @AC-016 @FR-014 @US2-AS2 | passed | 00:00:00.1155232 |
| F014 | Generating again while a token is valid leaves only the newest token valid | @F014 @AC-005 @FR-003 @FR-005 | passed | 00:00:00.1068923 |
| F014 | Missing, malformed and unknown tokens authenticate nobody(token: "S1 followed by the character \"x\"", __pickleIndex: "11", exampleTags: []) | @F014 @AC-007 @FR-007 @US1-AS6 | passed | 00:00:00.1087520 |
| F014 | A gap between attempts contains no results(attempt: "1", dates: "2026-03-02, 2026-03-03, 2026-03-04", __pickleIndex: "111", exampleTags: []) | @F014 @AC-033 @FR-014 @US3-AS9 | passed | 00:00:00.1300618 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`carl`", read: "the range consistency of attempt 1 of \"Rowing\" f"···, __pickleIndex: "83", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4157371 |
| F014 | Attempt reads of another user's goal or a wrong attempt are not found(actor: "`hal`", read: "the range consistency from 2026-03-02 to 2026-03-1"···, attempt: "attempt 3 of \"Running\"", result: "\"This attempt does not exist.\"", __pickleIndex: "103", exampleTags: []) | @F014 @AC-031 @FR-021 @US3-AS7 | passed | 00:00:00.2470747 |
| F014 | After expiry, status is no valid token and revocation still succeeds | @F014 @AC-040 @FR-004 @FR-006 @FR-007 @US1-AS11 | failed | 00:00:00.1275953 |
| F014 | A Pending result becomes Missed when its grace period ends(instant: "2026-03-12T00:00:00Z", state: "Missed", __pickleIndex: "39", exampleTags: []) | @F014 @AC-018 @FR-019 @US2-AS4 | passed | 00:00:00.1162100 |
| F014 | A state filter returns only results in that state(state: "Missed", dates: "2026-03-04", __pickleIndex: "33", exampleTags: []) | @F014 @AC-017 @FR-015 @US2-AS3 | passed | 00:00:00.1118982 |
| F014 | Range consistency counts Met results out of final results(from: "2026-03-02", to: "2026-03-04", consistency: "33% (1 of 3)", __pickleIndex: "93", exampleTags: []) | @F014 @AC-027 @FR-017 @US3-AS3 | passed | 00:00:00.1266629 |
| F014 | A user without goals, or a range without results, gets successful empty results(user: "`fay`", read: "the range consistency of \"Morning yoga\" from 202"···, result: "N/A", __pickleIndex: "43", exampleTags: []) | @F014 @AC-019 @FR-020 @US2-AS5 | passed | 00:00:00.2077793 |
| F014 | Anonymous visitors, administrators and deactivated users cannot manage tokens(actor: "`admin`", operation: "token revocation", __pickleIndex: "20", exampleTags: []) | @F014 @AC-009 @FR-010 @US1-AS8 | passed | 00:00:00.2913947 |
| F014 | A token is valid up to, but not at, its expiration instant(instant: "2026-04-09T09:00:01Z", result: "no authenticated identity", __pickleIndex: "7", exampleTags: []) | @F014 @AC-006 @FR-007 @US1-AS5 | passed | 00:00:00.1042733 |
| F014 | Attempt reads of another user's goal or a wrong attempt are not found(actor: "`fay`", read: "the report", attempt: "attempt 2 of \"Morning yoga\"", result: "\"This attempt does not exist.\"", __pickleIndex: "107", exampleTags: []) | @F014 @AC-031 @FR-021 @US3-AS7 | passed | 00:00:00.2428917 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`admin`", read: "the range consistency of attempt 1 of \"Running\" "···, __pickleIndex: "73", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4214928 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "an anonymous visitor", read: "the range consistency of attempt 1 of \"Running\" "···, __pickleIndex: "63", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4470124 |
| F014 | Generating a token issues a 30-day credential for the acting user | @F014 @AC-001 @FR-001 @FR-002 @US1-AS1 | failed | 00:00:00.1103948 |
| F014 | Personal reads refuse anonymous visitors, administrators and deactivated users(actor: "`carl`", read: "the range consistency of \"Rowing\" from 2026-03-0"···, __pickleIndex: "82", exampleTags: []) | @F014 @AC-023 @FR-022 @US2-AS7 | passed | 00:00:00.4722588 |
| F014 | Range consistency treats an overlapping weekly period as a whole(from: "2026-03-08", to: "2026-03-09", consistency: "100% (1 of 1)", __pickleIndex: "126", exampleTags: []) | @F014 @AC-039 @FR-017 @US2-AS8 | passed | 00:00:00.1185337 |
| F014 | An invalid range or state filter in a results read is a validation failure(user: "`fay`", scope: "the commitments of their own goals", from: "2026-03-13", to: "2026-03-02", filter: "none", result: "the validation failure \"Choose a range of 1 to 36"···, __pickleIndex: "52", exampleTags: []) | @F014 @AC-022 @FR-016 @US2-AS9 | passed | 00:00:00.2344123 |
| F014 | Anonymous visitors, administrators and deactivated users cannot manage tokens(actor: "an anonymous visitor", operation: "token status", __pickleIndex: "14", exampleTags: []) | @F014 @AC-009 @FR-010 @US1-AS8 | passed | 00:00:00.2902728 |
| F014 | Anonymous visitors, administrators and deactivated users cannot manage tokens(actor: "an anonymous visitor", operation: "token revocation", __pickleIndex: "16", exampleTags: []) | @F014 @AC-009 @FR-010 @US1-AS8 | passed | 00:00:00.3290519 |

### F014/AC-003 Regenerating returns a new secret once and invalidates the previous token — failed

Step trace:
```
Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
-> done: TokenSteps.GivenGenerated("ana", "S1", "2026-03-10T09:00:00Z") (0,0s)
When `ana` regenerates the token at 2026-03-12T10:00:00Z
-> done: TokenSteps.WhenGenerates("ana", "2026-03-12T10:00:00Z") (0,1s)
Then the operation succeeds and returns a secret S2 that differs from S1
-> done: TokenSteps.ThenIssuedDifferentSecret("S2", "S1") (0,0s)
And validating S2 at 2026-03-12T10:00:00Z returns the account `ana`
-> done: TokenSteps.ThenValidatingReturnsAccount("S2", "2026-03-12T10:00:00Z", "ana") (0,0s)
And validating S1 at 2026-03-12T10:00:00Z returns no authenticated identity
-> done: TokenSteps.ThenValidatingReturnsNobody("S1", "2026-03-12T10:00:00Z") (0,0s)
And `ana`'s token status is a valid token issued at 2026-03-12T10:00:00Z that expires at 2026-04-11T10:00:00Z, without S2
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F014.TokenSteps.ThenAccountStatusValid(String, String, String, String, String)' should have 4 parameters
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F014.TokenSteps.ThenAccountStatusValid(String, String, String, String, String)' should have 4 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F014.PersonalAIAssistantIntegrationMCPFeature.RegeneratingReturnsANewSecretOnceAndInvalidatesThePreviousToken() in tests/HT.AcceptanceTests/Features/F014/mcp-integration.feature:line 26
[non-AC frame(s) hidden]
```

### F014/AC-012 Token management affects only the acting user's own token — failed

Step trace:
```
Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
-> done: TokenSteps.GivenGenerated("ana", "S1", "2026-03-10T09:00:00Z") (0,0s)
And `ben` generated a token with secret S5 at 2026-03-10T09:30:00Z
-> done: TokenSteps.GivenGenerated("ben", "S5", "2026-03-10T09:30:00Z") (0,0s)
When `ana` regenerates their token at 2026-03-11T12:00:00Z, which returns S2
-> done: TokenSteps.WhenGeneratesWhichReturns("ana", "2026-03-11T12:00:00Z", "S2") (0,2s)
And `ana` reads their token status at 2026-03-11T12:00:00Z
-> done: ReadWhenSteps.WhenActorReads("`ana`", "their token statu...") (0,0s)
Then the status is a valid token issued at 2026-03-11T12:00:00Z that expires at 2026-04-10T12:00:00Z
-> done: TokenSteps.ThenStatusValid("2026-03-11T12:00:00Z", "2026-04-10T12:00:00Z") (0,0s)
And validating S5 at 2026-03-11T12:00:00Z returns the account `ben`
-> done: TokenSteps.ThenValidatingReturnsAccount("S5", "2026-03-11T12:00:00Z", "ben") (0,0s)
And `ben`'s token status is a valid token issued at 2026-03-10T09:30:00Z that expires at 2026-04-09T09:30:00Z
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F014.TokenSteps.ThenAccountStatusValid(String, String, String, String, String)' should have 3 parameters
When `ana` revokes their token at 2026-03-11T12:10:00Z
-> skipped because of previous errors
Then validating S5 at 2026-03-11T12:10:00Z returns the account `ben`
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F014.TokenSteps.ThenAccountStatusValid(String, String, String, String, String)' should have 3 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F014.PersonalAIAssistantIntegrationMCPFeature.TokenManagementAffectsOnlyTheActingUsersOwnToken() in tests/HT.AcceptanceTests/Features/F014/mcp-integration.feature:line 137
[non-AC frame(s) hidden]
```

### F014/AC-024 Personal reads return no notes or reasons — failed

Step trace:
```
Given the registered user `gus` has the goal "Push-ups", Build, count 20 push-ups, commitment-based on Monday, Wednesday and Friday, starting 2026-03-02
-> done: GoalGivenSteps.GivenRegisteredUserHasGoal("gus", ""Push-ups", Build...") (0,0s)
And a count of 25 push-ups was recorded on 2026-03-02 with the note "Felt stiff"
-> done: GoalGivenSteps.GivenCountRecorded("25", "2026-03-02", "Felt stiff") (0,0s)
And the commitment on 2026-03-04 was excused with the reason "Doctor visit"
-> done: GoalGivenSteps.GivenExcusedWithReason("2026-03-04", "Doctor visit") (0,0s)
And a count of 20 push-ups was recorded on 2026-03-06
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F014.GoalGivenSteps.GivenCountRecorded(String, String, String)' should have 2 parameters
And at 2026-03-08T10:00:00Z the goal was paused from 2026-03-09 to 2026-03-13 with the reason "Travel"
-> skipped because of previous errors
When `gus` reads the goal's commitments from 2026-03-02 to 2026-03-13
-> skipped because of previous errors
Then the results are 2026-03-02 Met with 25, 2026-03-04 Excused, 2026-03-06 Met with 20, and 2026-03-09, 2026-03-11 and 2026-03-13 Paused
-> No matching step definition found for the step. There are matching step definitions, but none of them have matching scope for this step: OtherThenSteps.ThenTheResultsAre().
-> undefined: Change the scope or use the following code to create a new step definition:
        [Then("the results are {DateTime} Met with {int}, {DateTime} Excused, {DateTime} Met with {int}, and {DateTime}, {DateTime} and {DateTime} Paused")]
public void ThenTheResultsAreMetWithExcusedMetWithAndAndPaused(DateTime p0, int p1, DateTime p2, DateTime p3, int p4, DateTime p5, DateTime p6, DateTime p7)
{
    throw new PendingStepException();
}

And none of the following reads contains any of the texts "Felt stiff", "Doctor visit" or "Travel": the goal's commitments from 2026-03-02 to 2026-03-13; the commitments of attempt 1 of "Push-ups" from 2026-03-02 to 2026-03-13; the commitments of `gus`'s own goals from 2026-03-02 to 2026-03-13; the current goals; the report of "Push-ups"; the report of attempt 1 of "Push-ups"; the attempts of "Push-ups"
-> skipped because of previous errors
When `gus` reads the existing web history of "Push-ups" from 2026-03-02 to 2026-03-13
-> skipped because of previous errors
Then it still returns the note "Felt stiff" on 2026-03-02 and the excusal reason "Doctor visit" on 2026-03-04
-> skipped because of previous errors
And the existing pause list of "Push-ups" still returns the reason "Travel"
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F014.GoalGivenSteps.GivenCountRecorded(String, String, String)' should have 2 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F014.PersonalAIAssistantIntegrationMCPFeature.PersonalReadsReturnNoNotesOrReasons() in tests/HT.AcceptanceTests/Features/F014/mcp-integration.feature:line 307
[non-AC frame(s) hidden]
```

### F014/AC-010 Status and revocation without a valid token — failed

Step trace:
```
Given `ana` has never generated a token
-> done: TokenSteps.GivenNeverGenerated("ana") (0,0s)
And `ben` generated a token with secret S5 at 2026-03-10T09:00:00Z
-> done: TokenSteps.GivenGenerated("ben", "S5", "2026-03-10T09:00:00Z") (0,0s)
When `ana` reads their token status at 2026-03-11T12:00:00Z
-> done: ReadWhenSteps.WhenActorReads("`ana`", "their token statu...") (0,2s)
Then the status is no valid token
-> done: TokenSteps.ThenStatusNone() (0,0s)
When `ana` revokes their token at 2026-03-11T12:00:00Z
-> done: TokenSteps.WhenRevokes("ana", "2026-03-11T12:00:00Z") (0,0s)
And `ana` revokes their token again at 2026-03-11T12:05:00Z
-> done: TokenSteps.WhenRevokes("ana", "2026-03-11T12:05:00Z") (0,0s)
Then both revocations succeed
-> done: TokenSteps.ThenBothRevocationsSucceed() (0,0s)
And `ana`'s token status is no valid token
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F014.TokenSteps.ThenAccountStatusNone(String, String)' should have 1 parameters
And validating S5 at 2026-03-11T12:05:00Z still returns the account `ben`
-> skipped because of previous errors
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F014.TokenSteps.ThenAccountStatusNone(String, String)' should have 1 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F014.PersonalAIAssistantIntegrationMCPFeature.StatusAndRevocationWithoutAValidToken() in tests/HT.AcceptanceTests/Features/F014/mcp-integration.feature:line 117
[non-AC frame(s) hidden]
```

### F014/AC-004 Revoking a token stops it authenticating — failed

Step trace:
```
Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
-> done: TokenSteps.GivenGenerated("ana", "S1", "2026-03-10T09:00:00Z") (0,0s)
When `ana` revokes the token at 2026-03-11T12:00:00Z
-> done: TokenSteps.WhenRevokes("ana", "2026-03-11T12:00:00Z") (0,1s)
Then the operation succeeds
-> done: TokenSteps.ThenOperationSucceeds() (0,0s)
And validating S1 at 2026-03-11T12:00:00Z returns no authenticated identity
-> done: TokenSteps.ThenValidatingReturnsNobody("S1", "2026-03-11T12:00:00Z") (0,0s)
And `ana`'s token status is no valid token
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F014.TokenSteps.ThenAccountStatusNone(String, String)' should have 1 parameters
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F014.TokenSteps.ThenAccountStatusNone(String, String)' should have 1 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F014.PersonalAIAssistantIntegrationMCPFeature.RevokingATokenStopsItAuthenticating() in tests/HT.AcceptanceTests/Features/F014/mcp-integration.feature:line 34
[non-AC frame(s) hidden]
```

### F014/AC-040 After expiry, status is no valid token and revocation still succeeds — failed

Step trace:
```
Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
-> done: TokenSteps.GivenGenerated("ana", "S1", "2026-03-10T09:00:00Z") (0,0s)
When `ana` reads their token status at 2026-04-09T09:00:00Z
-> done: ReadWhenSteps.WhenActorReads("`ana`", "their token statu...") (0,1s)
Then the status is no valid token
-> done: TokenSteps.ThenStatusNone() (0,0s)
When `ana` revokes their token at 2026-04-09T09:05:00Z
-> done: TokenSteps.WhenRevokes("ana", "2026-04-09T09:05:00Z") (0,0s)
Then the revocation succeeds
-> done: TokenSteps.ThenRevocationSucceeds() (0,0s)
And validating S1 at 2026-04-09T09:05:00Z returns no authenticated identity
-> done: TokenSteps.ThenValidatingReturnsNobody("S1", "2026-04-09T09:05:00Z") (0,0s)
And `ana`'s token status is no valid token
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F014.TokenSteps.ThenAccountStatusNone(String, String)' should have 1 parameters
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F014.TokenSteps.ThenAccountStatusNone(String, String)' should have 1 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F014.PersonalAIAssistantIntegrationMCPFeature.AfterExpiryStatusIsNoValidTokenAndRevocationStillSucceeds() in tests/HT.AcceptanceTests/Features/F014/mcp-integration.feature:line 496
[non-AC frame(s) hidden]
```

### F014/AC-001 Generating a token issues a 30-day credential for the acting user — failed

Step trace:
```
Given the active registered user `ana` has never generated an MCP access token
-> done: TokenSteps.GivenNeverGenerated("ana") (0,0s)
When `ana` generates a token at 2026-03-10T09:00:00Z
-> done: TokenSteps.WhenGenerates("ana", "2026-03-10T09:00:00Z") (0,1s)
Then the operation succeeds and returns the secret S1
-> done: TokenSteps.ThenIssuedSecret("S1") (0,0s)
And validating S1 at 2026-03-10T09:00:00Z returns the account `ana`
-> done: TokenSteps.ThenValidatingReturnsAccount("S1", "2026-03-10T09:00:00Z", "ana") (0,0s)
And `ana`'s token status is a valid token issued at 2026-03-10T09:00:00Z that expires at 2026-04-09T09:00:00Z
-> binding error: Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F014.TokenSteps.ThenAccountStatusValid(String, String, String, String, String)' should have 3 parameters
```

Exception:
```
Reqnroll.BindingException : Parameter count mismatch! The binding method 'HT.AcceptanceTests:HT.AcceptanceTests.StepDefinitions.F014.TokenSteps.ThenAccountStatusValid(String, String, String, String, String)' should have 3 parameters
```

Stack trace (AC project frames only):
```
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F014.PersonalAIAssistantIntegrationMCPFeature.GeneratingATokenIssuesA30_DayCredentialForTheActingUser() in tests/HT.AcceptanceTests/Features/F014/mcp-integration.feature:line 10
[non-AC frame(s) hidden]
```

## Regression (other features)

Not run: this was a current-feature run. Run `/speckit-ac-tests-analyze full` for the regression.
