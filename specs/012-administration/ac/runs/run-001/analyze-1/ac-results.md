# AC results

## Current feature (F012)

Total: 138 · passed: 137 · failed: 1 · pending: 0 · skipped: 0

| Feature | Scenario | Tags | Outcome | Duration |
|---|---|---|---|---|
| F012 | Sent feedback is listed for an administrator with its time in the administrator's time zone | @F012 @AC-001 @FR-001 @FR-010 @US1-AS1 | passed | 00:00:00.1862798 |
| F012 | A registered user cannot review feedback(n: "05", action: "saves the note \"Seen X023R05\" on the item from `"···, __pickleIndex: "39", exampleTags: []) | @F012 @AC-023 @FR-014 @FR-015 @FR-041 @US2-AS6 | passed | 00:00:00.2380990 |
| F012 | An unknown account identifier is refused(n: "04", action: "deactivates an unknown account identifier with the"···, __pickleIndex: "104", exampleTags: []) | @F012 @AC-044 @FR-025 @US3-AS10 | passed | 00:00:00.0792925 |
| F012 | A deactivated sender's waiting suggestion can still be decided and stays in the history | @F012 @AC-069 @FR-026 | passed | 00:00:00.2173331 |
| F012 | Administrators are never listed | @F012 @AC-048 @FR-020 @US3-AS13 | passed | 00:00:00.1999952 |
| F012 | The active demo administration accounts have the demo time zone and no name, goals or custom habits(n: "1", __pickleIndex: "136", exampleTags: []) | @F012 @AC-071 @FR-050 | passed | 00:00:01.3834578 |
| F012 | A deactivated registered user is refused by every review and account use case before the administrator check(n: "03", action: "reads the item from `fb-X025R03@example.com`", __pickleIndex: "49", exampleTags: []) | @F012 @AC-025 @FR-014 @FR-015 @FR-020 @FR-025 @FR-031 | passed | 00:00:00.2405316 |
| F012 | During a sign-in block the correct password of a deactivated account gives the usual text | @F012 @AC-031 @FR-030 @US3-AS4 | passed | 00:00:00.4870398 |
| F012 | A deactivated registered user is refused by every review and account use case before the administrator check(n: "01", action: "lists feedback with the filter All", __pickleIndex: "47", exampleTags: []) | @F012 @AC-025 @FR-014 @FR-015 @FR-020 @FR-025 @FR-031 | passed | 00:00:00.2384281 |
| F012 | An unknown account identifier is refused(n: "03", action: "deactivates an unknown account identifier with the"···, __pickleIndex: "103", exampleTags: []) | @F012 @AC-044 @FR-025 @US3-AS10 | passed | 00:00:00.0811198 |
| F012 | A wrong password of a deactivated account gives the usual text | @F012 @AC-030 @FR-030 @US3-AS3 | passed | 00:00:00.1888455 |
| F012 | The deactivation date is taken in the administrator's time zone | @F012 @AC-052 @FR-021 @US3-AS16 | passed | 00:00:00.3179762 |
| F012 | An unknown feedback identifier is refused(n: "05", action: "saves the note `a`×501 on", __pickleIndex: "60", exampleTags: []) | @F012 @AC-026 @FR-015 @US2-AS7 | passed | 00:00:00.1021469 |
| F012 | The anonymous visitor cannot manage accounts(n: "02", before: "nothing else happened", action: "deactivates `target-X043R02@example.com` with the "···, state: "\"Active\"", __pickleIndex: "99", exampleTags: []) | @F012 @AC-043 @FR-020 @FR-025 @US3-AS10 | passed | 00:00:00.1980051 |
| F012 | A registered user cannot manage accounts(n: "03", before: "`target-X042R03@example.com` was deactivated with "···, action: "reactivates `target-X042R03@example.com`", state: "\"Deactivated\"", __pickleIndex: "97", exampleTags: []) | @F012 @AC-042 @FR-020 @FR-025 @US3-AS10 | passed | 00:00:00.2912077 |
| F012 | The deactivated demo account gets the deactivated notice | @F012 @AC-066 @FR-030 @FR-050 @US5-AS5 | passed | 00:00:01.2961507 |
| F012 | The deactivated refusal comes right after the signed-in check | @F012 @AC-036 @FR-002 @FR-031 | passed | 00:00:00.1556744 |
| F012 | The registration month is taken in the account's own time zone | @F012 @AC-051 @FR-021 @US3-AS15 | passed | 00:00:00.1652156 |
| F012 | A search of only spaces is ignored and the filter alone applies | @F012 @AC-047 @FR-020 | passed | 00:00:00.2972657 |
| F012 | Open feedback is listed newest first | @F012 @AC-012 @FR-010 @US2-AS1 | passed | 00:00:00.3040204 |
| F012 | The anonymous visitor cannot review feedback(n: "06", action: "reads the Open count", __pickleIndex: "46", exampleTags: []) | @F012 @AC-024 @FR-014 @FR-015 @FR-041 @US2-AS6 | passed | 00:00:00.1965152 |
| F012 | A reactivated contributor counts towards a catalog habit's performance again | @F012 @AC-068 @FR-033 @US4-AS3 | passed | 00:00:00.7888788 |
| F012 | The sender cannot list or read their own feedback(n: "02", action: "reads the item from `fb-X011@example.com`", __pickleIndex: "20", exampleTags: []) | @F012 @AC-011 @FR-004 @FR-041 | passed | 00:00:00.1988700 |
| F012 | Reactivating clears the deactivation date and reason | @F012 @AC-053 @FR-021 @FR-024 | passed | 00:00:00.2016390 |
| F012 | An administrator cannot send feedback(n: "02", input: "with no topic and the message \"\"", __pickleIndex: "16", exampleTags: []) | @F012 @AC-008 @FR-002 @US1-AS6 | passed | 00:00:00.1933317 |
| F012 | A note of 500 characters after trimming is saved, one of 501 is refused(n: "02", note: "two spaces, `a`×500, two spaces", result: "\"Note saved.\"", after: "a note that is not \"First note X018R02\"", __pickleIndex: "29", exampleTags: []) | @F012 @AC-018 @FR-013 @US2-AS4 | passed | 00:00:00.2035482 |
| F012 | Feedback carries nothing of the sender's private data | @F012 @AC-010 @FR-003 @FR-011 @FR-040 | passed | 00:00:00.2519168 |
| F012 | The search on the public display name matches only the names the list shows | @F012 @AC-050 @FR-020 @FR-021 | passed | 00:00:00.2030441 |
| F012 | A registered user cannot manage accounts(n: "02", before: "nothing else happened", action: "deactivates `target-X042R02@example.com` with the "···, state: "\"Active\"", __pickleIndex: "96", exampleTags: []) | @F012 @AC-042 @FR-020 @FR-025 @US3-AS10 | passed | 00:00:00.2893494 |
| F012 | The reason must have 1 to 500 characters after trimming(n: "04", reason: "two spaces, `a`×500, two spaces", result: "\"Account deactivated.\"", row: "the state \"Deactivated\" and the reason `a`×500", __pickleIndex: "87", exampleTags: []) | @F012 @AC-038 @FR-023 @FR-025 @US3-AS7 | passed | 00:00:00.1503953 |
| F012 | The message is stored trimmed | @F012 @AC-006 @FR-001 @US1-AS7 | passed | 00:00:00.1553817 |
| F012 | Reactivating restores the account with all its data unchanged | @F012 @AC-037 @FR-021 @FR-024 @FR-026 @US3-AS6 | passed | 00:00:00.3048077 |
| F012 | A deactivated acting user is refused by the earlier changing use cases, and nothing changes(n: "02", action: "creates the custom habit `TeaX035R02` with the cat"···, check: "`bad-X035R02@example.com` lists the custom habits:"···, __pickleIndex: "79", exampleTags: []) | @F012 @AC-035 @FR-031 @US3-AS5 | passed | 00:00:00.1802362 |
| F012 | A deactivated acting user is refused by the earlier reading use cases(n: "01", action: "lists the goals", __pickleIndex: "71", exampleTags: []) | @F012 @AC-034 @FR-031 @US3-AS5 | passed | 00:00:00.1701593 |
| F012 | A message of 1000 characters after trimming is sent, one of 1001 is refused(n: "03", message: "`a`×1001", result: "\"The message can have at most 1000 characters.\"", listed: "it does not list the item from `fb-X005R03@example"···, __pickleIndex: "11", exampleTags: []) | @F012 @AC-005 @FR-001 @FR-002 @US1-AS3 | passed | 00:00:00.1569541 |
| F012 | A deactivated registered user is refused by every review and account use case before the administrator check(n: "09", action: "reactivates `fb-X025R09@example.com`", __pickleIndex: "55", exampleTags: []) | @F012 @AC-025 @FR-014 @FR-015 @FR-020 @FR-025 @FR-031 | passed | 00:00:00.2434143 |
| F012 | An unknown feedback identifier is refused(n: "02", action: "resolves", __pickleIndex: "57", exampleTags: []) | @F012 @AC-026 @FR-015 @US2-AS7 | passed | 00:00:00.1022305 |
| F012 | Saving an empty note removes it | @F012 @AC-017 @FR-013 @US2-AS4 | passed | 00:00:00.1669393 |
| F012 | The sender cannot list or read their own feedback(n: "01", action: "lists feedback with the filter All", __pickleIndex: "19", exampleTags: []) | @F012 @AC-011 @FR-004 @FR-041 | failed | 00:00:00.0125609 |
| F012 | A deactivated participant is in no band even though its participation stays on | @F012 @AC-060 @FR-032 | passed | 00:00:00.6442006 |
| F012 | A deactivated registered user is refused by every review and account use case before the administrator check(n: "05", action: "reopens the item from `fb-X025R05@example.com`", __pickleIndex: "51", exampleTags: []) | @F012 @AC-025 @FR-014 @FR-015 @FR-020 @FR-025 @FR-031 | passed | 00:00:00.2972340 |
| F012 | The Open count follows resolving and sending(n: "01", before: "nothing else happened", count: "3", __pickleIndex: "127", exampleTags: []) | @F012 @AC-065 @FR-014 @FR-050 @US5-AS4 | passed | 00:00:01.3687771 |
| F012 | An administrator cannot send feedback(n: "01", input: "with the topic \"Other\" and the message \"From an"···, __pickleIndex: "15", exampleTags: []) | @F012 @AC-008 @FR-002 @US1-AS6 | passed | 00:00:00.1765010 |
| F012 | A deactivated registered user is refused by every review and account use case before the administrator check(n: "08", action: "deactivates `fb-X025R08@example.com` with the reas"···, __pickleIndex: "54", exampleTags: []) | @F012 @AC-025 @FR-014 @FR-015 @FR-020 @FR-025 @FR-031 | passed | 00:00:00.2616643 |
| F012 | The signed-in, deactivated and administrator checks come before the unknown identifier(n: "01", before: "nothing else happened", actor: "the anonymous visitor", result: "\"You are not signed in.\"", __pickleIndex: "61", exampleTags: []) | @F012 @AC-027 @FR-015 | passed | 00:00:00.1481344 |
| F012 | The Open count follows resolving and sending(n: "02", before: "the item's administrator resolved the item from `d"···, count: "2", __pickleIndex: "128", exampleTags: []) | @F012 @AC-065 @FR-014 @FR-050 @US5-AS4 | passed | 00:00:01.3845941 |
| F012 | A deactivated acting user is refused by the earlier changing use cases, and nothing changes(n: "04", action: "takes part as \"LateX035R04\"", check: "`bad-X035R04@example.com` reads the participation:"···, __pickleIndex: "81", exampleTags: []) | @F012 @AC-035 @FR-031 @US3-AS5 | passed | 00:00:00.2223530 |
| F012 | The signed-in, deactivated and administrator checks come before the unknown account(n: "01", before: "nothing else happened", actor: "the anonymous visitor", result: "\"You are not signed in.\"", __pickleIndex: "105", exampleTags: []) | @F012 @AC-045 @FR-025 @FR-031 | passed | 00:00:00.1512588 |
| F012 | The correct password of a deactivated account gives the deactivated notice(n: "02", email: "\"  bad-x029r02@EXAMPLE.COM  \"", __pickleIndex: "66", exampleTags: []) | @F012 @AC-029 @FR-030 @US3-AS2 | passed | 00:00:00.2460795 |
| F012 | A registered user cannot review feedback(n: "06", action: "reads the Open count", __pickleIndex: "40", exampleTags: []) | @F012 @AC-023 @FR-014 @FR-015 @FR-041 @US2-AS6 | passed | 00:00:00.2359899 |
| F012 | The filter is Open when none is given | @F012 @AC-022 @FR-010 | passed | 00:00:00.2986648 |
| F012 | The active demo administration accounts have the demo time zone and no name, goals or custom habits(n: "2", __pickleIndex: "137", exampleTags: []) | @F012 @AC-071 @FR-050 | passed | 00:00:01.6473716 |
| F012 | A registered user cannot review feedback(n: "02", action: "reads the item from `fb-X023R02@example.com`", __pickleIndex: "36", exampleTags: []) | @F012 @AC-023 @FR-014 @FR-015 @FR-041 @US2-AS6 | passed | 00:00:00.2635712 |
| F012 | An unknown feedback identifier is refused(n: "04", action: "saves the note \"Note X026R04\" on", __pickleIndex: "59", exampleTags: []) | @F012 @AC-026 @FR-015 @US2-AS7 | passed | 00:00:00.1022516 |
| F012 | A deactivated registered user is refused by every review and account use case before the administrator check(n: "06", action: "saves the note \"Seen X025R06\" on the item from `"···, __pickleIndex: "52", exampleTags: []) | @F012 @AC-025 @FR-014 @FR-015 @FR-020 @FR-025 @FR-031 | passed | 00:00:00.2363024 |
| F012 | The correct password of a deactivated account resets the failure count | @F012 @AC-032 @FR-030 | passed | 00:00:00.5263106 |
| F012 | A deactivated account's waiting suggestion and feedback stay with the administrators | @F012 @AC-054 @FR-026 | passed | 00:00:00.2074761 |
| F012 | After reactivation the account signs in with the same password | @F012 @AC-033 @FR-024 @FR-030 | passed | 00:00:00.2483556 |
| F012 | A deactivated registered user is refused by every review and account use case before the administrator check(n: "04", action: "resolves the item from `fb-X025R04@example.com`", __pickleIndex: "50", exampleTags: []) | @F012 @AC-025 @FR-014 @FR-015 @FR-020 @FR-025 @FR-031 | passed | 00:00:00.2447030 |
| F012 | An empty message or one of only spaces is refused(n: "01", message: "\"\"", __pickleIndex: "7", exampleTags: []) | @F012 @AC-004 @FR-002 @US1-AS2 | passed | 00:00:00.2007737 |
| F012 | Each of the four topics can be sent(n: "03", topic: "\"Catalog content\"", __pickleIndex: "3", exampleTags: []) | @F012 @AC-002 @FR-001 | passed | 00:00:00.1549618 |
| F012 | The anonymous visitor cannot manage accounts(n: "03", before: "`target-X043R03@example.com` was deactivated with "···, action: "reactivates `target-X043R03@example.com`", state: "\"Deactivated\"", __pickleIndex: "100", exampleTags: []) | @F012 @AC-043 @FR-020 @FR-025 @US3-AS10 | passed | 00:00:00.1992522 |
| F012 | The anonymous visitor cannot manage accounts(n: "01", before: "nothing else happened", action: "lists accounts", state: "\"Active\"", __pickleIndex: "98", exampleTags: []) | @F012 @AC-043 @FR-020 @FR-025 @US3-AS10 | passed | 00:00:00.1955457 |
| F012 | The topic is checked before the message | @F012 @AC-009 @FR-002 | passed | 00:00:00.1027700 |
| F012 | The anonymous visitor cannot review feedback(n: "04", action: "reopens the item from `fb-X024R04@example.com`", __pickleIndex: "44", exampleTags: []) | @F012 @AC-024 @FR-014 @FR-015 @FR-041 @US2-AS6 | passed | 00:00:00.1981471 |
| F012 | Each of the four topics can be sent(n: "04", topic: "\"Other\"", __pickleIndex: "4", exampleTags: []) | @F012 @AC-002 @FR-001 | passed | 00:00:00.1572938 |
| F012 | A registered user cannot review feedback(n: "01", action: "lists feedback with the filter All", __pickleIndex: "35", exampleTags: []) | @F012 @AC-023 @FR-014 @FR-015 @FR-041 @US2-AS6 | passed | 00:00:00.2390542 |
| F012 | A deactivated participant leaves the bands and the band summary on the next read | @F012 @AC-056 @FR-032 @US4-AS1 | passed | 00:00:00.2558229 |
| F012 | The administrator and state checks come before the reason checks(n: "01", target: "the administrator `adm-X041R01@example.com`", account: "`adm-X041R01@example.com`", result: "\"Administrator accounts cannot be deactivated.\"", __pickleIndex: "93", exampleTags: []) | @F012 @AC-041 @FR-025 | passed | 00:00:00.1941196 |
| F012 | The active demo administration accounts have the demo time zone and no name, goals or custom habits(n: "0", __pickleIndex: "135", exampleTags: []) | @F012 @AC-071 @FR-050 | passed | 00:00:01.4311364 |
| F012 | A deactivated registered user is refused by every review and account use case before the administrator check(n: "07", action: "lists accounts", __pickleIndex: "53", exampleTags: []) | @F012 @AC-025 @FR-014 @FR-015 @FR-020 @FR-025 @FR-031 | passed | 00:00:00.2457597 |
| F012 | An unknown account identifier is refused(n: "02", action: "reactivates an unknown account identifier", __pickleIndex: "102", exampleTags: []) | @F012 @AC-044 @FR-025 @US3-AS10 | passed | 00:00:00.0792142 |
| F012 | A reactivated participant is back in its band, with participation still on | @F012 @AC-058 @FR-033 @US4-AS3 | passed | 00:00:00.3701939 |
| F012 | Each of the four topics can be sent(n: "02", topic: "\"Idea for the app\"", __pickleIndex: "2", exampleTags: []) | @F012 @AC-002 @FR-001 | passed | 00:00:00.1544701 |
| F012 | A registered user cannot review feedback(n: "03", action: "resolves the item from `fb-X023R03@example.com`", __pickleIndex: "37", exampleTags: []) | @F012 @AC-023 @FR-014 @FR-015 @FR-041 @US2-AS6 | passed | 00:00:00.2371274 |
| F012 | The anonymous visitor cannot review feedback(n: "03", action: "resolves the item from `fb-X024R03@example.com`", __pickleIndex: "43", exampleTags: []) | @F012 @AC-024 @FR-014 @FR-015 @FR-041 @US2-AS6 | passed | 00:00:00.1997523 |
| F012 | A deactivated acting user is refused by the earlier reading use cases(n: "02", action: "reads the history of the goal from 2026-11-18 to 2"···, __pickleIndex: "72", exampleTags: []) | @F012 @AC-034 @FR-031 @US3-AS5 | passed | 00:00:00.1705845 |
| F012 | A deactivated acting user is refused by the earlier reading use cases(n: "03", action: "lists the custom habits", __pickleIndex: "73", exampleTags: []) | @F012 @AC-034 @FR-031 @US3-AS5 | passed | 00:00:00.1655912 |
| F012 | Running demo administration loading again changes nothing | @F012 @AC-064 @FR-050 @US5-AS2 | passed | 00:00:01.6668122 |
| F012 | The signed-in, deactivated and administrator checks come before the unknown account(n: "02", before: "`user-X045R02@example.com` was deactivated with th"···, actor: "`user-X045R02@example.com`", result: "\"This account is deactivated.\"", __pickleIndex: "106", exampleTags: []) | @F012 @AC-045 @FR-025 @FR-031 | passed | 00:00:00.1529904 |
| F012 | A saved note is read with the full message, also by another administrator | @F012 @AC-016 @FR-011 @FR-013 @US2-AS4 | passed | 00:00:00.2928655 |
| F012 | An administrator account cannot be deactivated(n: "01", action: "deactivates `adm-X040R01@example.com` with the rea"···, result: "\"Administrator accounts cannot be deactivated.\"", __pickleIndex: "91", exampleTags: []) | @F012 @AC-040 @FR-025 @US3-AS9 | passed | 00:00:00.1939623 |
| F012 | The search matches the topic, and a search text is trimmed | @F012 @AC-020 @FR-010 | passed | 00:00:00.2881482 |
| F012 | Deactivating a deactivated account or reactivating an active one changes nothing(n: "01", before: "`bad-X039R01@example.com` was deactivated with the"···, action: "deactivates `bad-X039R01@example.com` with the rea"···, result: "\"This account is already deactivated.\"", row: "the state \"Deactivated\", the deactivation date `"···, __pickleIndex: "89", exampleTags: []) | @F012 @AC-039 @FR-025 @US3-AS8 | passed | 00:00:00.1992002 |
| F012 | An unknown account identifier is refused(n: "01", action: "deactivates an unknown account identifier with the"···, __pickleIndex: "101", exampleTags: []) | @F012 @AC-044 @FR-025 @US3-AS10 | passed | 00:00:00.0802843 |
| F012 | The demo accounts are listed with their state, month and community state | @F012 @AC-062 @FR-021 @FR-050 @US5-AS1 | passed | 00:00:01.5894815 |
| F012 | A row gives the public display name and community state, and nothing private | @F012 @AC-049 @FR-021 @FR-022 @FR-040 @US3-AS14 | passed | 00:00:00.4392944 |
| F012 | The anonymous visitor cannot send feedback(n: "02", input: "with no topic and the message \"\"", __pickleIndex: "14", exampleTags: []) | @F012 @AC-007 @FR-002 @US1-AS5 | passed | 00:00:00.0774616 |
| F012 | An unknown feedback identifier is refused(n: "03", action: "reopens", __pickleIndex: "58", exampleTags: []) | @F012 @AC-026 @FR-015 @US2-AS7 | passed | 00:00:00.1023474 |
| F012 | The anonymous visitor cannot review feedback(n: "01", action: "lists feedback with the filter All", __pickleIndex: "41", exampleTags: []) | @F012 @AC-024 @FR-014 @FR-015 @FR-041 @US2-AS6 | passed | 00:00:00.1965020 |
| F012 | A deactivated acting user is refused by the earlier changing use cases, and nothing changes(n: "01", action: "records `Yes` for 2026-11-28", check: "`bad-X035R01@example.com` reads the history of the"···, __pickleIndex: "78", exampleTags: []) | @F012 @AC-035 @FR-031 @US3-AS5 | passed | 00:00:00.1997398 |
| F012 | The reason must have 1 to 500 characters after trimming(n: "01", reason: "\"\"", result: "\"Enter a reason.\"", row: "the state \"Active\"", __pickleIndex: "84", exampleTags: []) | @F012 @AC-038 @FR-023 @FR-025 @US3-AS7 | passed | 00:00:00.1554174 |
| F012 | The administrator and state checks come before the reason checks(n: "02", target: "the registered user `bad-X041R02@example.com`, who"···, account: "`bad-X041R02@example.com`", result: "\"This account is already deactivated.\"", __pickleIndex: "94", exampleTags: []) | @F012 @AC-041 @FR-025 | passed | 00:00:00.2017152 |
| F012 | Deactivating a deactivated account or reactivating an active one changes nothing(n: "02", before: "nothing else happened", action: "reactivates `bad-X039R02@example.com`", result: "\"This account is already active.\"", row: "the state \"Active\"", __pickleIndex: "90", exampleTags: []) | @F012 @AC-039 @FR-025 @US3-AS8 | passed | 00:00:00.1976533 |
| F012 | A deactivated acting user is refused by the earlier reading use cases(n: "05", action: "browses the catalog with the goal information", __pickleIndex: "75", exampleTags: []) | @F012 @AC-034 @FR-031 @US3-AS5 | passed | 00:00:00.1664265 |
| F012 | A deactivated acting user is refused by the earlier reading use cases(n: "07", action: "reads the details of `ReadingX034R07` with the goa"···, __pickleIndex: "77", exampleTags: []) | @F012 @AC-034 @FR-031 @US3-AS5 | passed | 00:00:00.1661316 |
| F012 | A note of 500 characters after trimming is saved, one of 501 is refused(n: "03", note: "`a`×501", result: "\"The note can have at most 500 characters.\"", after: "the note \"First note X018R03\"", __pickleIndex: "30", exampleTags: []) | @F012 @AC-018 @FR-013 @US2-AS4 | passed | 00:00:00.2028594 |
| F012 | Administrator creation with a deactivated registered user's email changes nothing | @F012 @AC-070 @FR-026 | passed | 00:00:00.1945612 |
| F012 | A message of 1000 characters after trimming is sent, one of 1001 is refused(n: "02", message: "two spaces, `a`×1000, two spaces", result: "\"Thank you, your feedback was sent.\"", listed: "the item from `fb-X005R02@example.com` gives the m"···, __pickleIndex: "10", exampleTags: []) | @F012 @AC-005 @FR-001 @FR-002 @US1-AS3 | passed | 00:00:00.1582434 |
| F012 | The demo feedback is exactly the four items of FR-050 | @F012 @AC-063 @FR-010 @FR-011 @FR-050 @US5-AS1 | passed | 00:00:01.6139552 |
| F012 | A reopened item is back in the Open list | @F012 @AC-014 @FR-012 @US2-AS3 | passed | 00:00:09.8318642 |
| F012 | The reason must have 1 to 500 characters after trimming(n: "02", reason: "\"   \"", result: "\"Enter a reason.\"", row: "the state \"Active\"", __pickleIndex: "85", exampleTags: []) | @F012 @AC-038 @FR-023 @FR-025 @US3-AS7 | passed | 00:00:00.1740403 |
| F012 | A note of 500 characters after trimming is saved, one of 501 is refused(n: "01", note: "`a`×500", result: "\"Note saved.\"", after: "the note `a`×500", __pickleIndex: "28", exampleTags: []) | @F012 @AC-018 @FR-013 @US2-AS4 | passed | 00:00:00.2202229 |
| F012 | Resolving a resolved item or reopening an open one changes nothing(n: "02", before: "nothing else happened", action: "reopens", result: "\"This feedback is already open.\"", state: "\"Open\"", __pickleIndex: "25", exampleTags: []) | @F012 @AC-015 @FR-012 @US2-AS8 | passed | 00:00:00.7382232 |
| F012 | A search of only spaces is ignored | @F012 @AC-021 @FR-010 | passed | 00:00:00.2970130 |
| F012 | The correct password of a deactivated account gives the deactivated notice(n: "01", email: "\"bad-X029R01@example.com\"", __pickleIndex: "65", exampleTags: []) | @F012 @AC-029 @FR-030 @US3-AS2 | passed | 00:00:00.2407455 |
| F012 | The search matches the message and the sender email, ignoring case | @F012 @AC-019 @FR-010 @US2-AS5 | passed | 00:00:00.3196623 |
| F012 | Resolving a resolved item or reopening an open one changes nothing(n: "01", before: "the item's administrator resolved the item from `f"···, action: "resolves", result: "\"This feedback is already resolved.\"", state: "\"Resolved\"", __pickleIndex: "24", exampleTags: []) | @F012 @AC-015 @FR-012 @US2-AS8 | passed | 00:00:00.1936503 |
| F012 | A deactivated registered user is refused by every review and account use case before the administrator check(n: "02", action: "reads the Open count", __pickleIndex: "48", exampleTags: []) | @F012 @AC-025 @FR-014 @FR-015 @FR-020 @FR-025 @FR-031 | passed | 00:00:00.2421201 |
| F012 | The anonymous visitor cannot review feedback(n: "02", action: "reads the item from `fb-X024R02@example.com`", __pickleIndex: "42", exampleTags: []) | @F012 @AC-024 @FR-014 @FR-015 @FR-041 @US2-AS6 | passed | 00:00:00.1970779 |
| F012 | The reason must have 1 to 500 characters after trimming(n: "03", reason: "`a`×500", result: "\"Account deactivated.\"", row: "the state \"Deactivated\" and the reason `a`×500", __pickleIndex: "86", exampleTags: []) | @F012 @AC-038 @FR-023 @FR-025 @US3-AS7 | passed | 00:00:00.1595167 |
| F012 | The signed-in, deactivated and administrator checks come before the unknown identifier(n: "03", before: "nothing else happened", actor: "`fb-X027R03@example.com`", result: "\"Only administrators can review feedback.\"", __pickleIndex: "63", exampleTags: []) | @F012 @AC-027 @FR-015 | passed | 00:00:00.1504114 |
| F012 | The signed-in, deactivated and administrator checks come before the unknown identifier(n: "02", before: "`fb-X027R02@example.com` was deactivated with the "···, actor: "`fb-X027R02@example.com`", result: "\"This account is deactivated.\"", __pickleIndex: "62", exampleTags: []) | @F012 @AC-027 @FR-015 | passed | 00:00:00.1583459 |
| F012 | The demo administration accounts take no part in the community views | @F012 @AC-067 @FR-032 @FR-050 @US5-AS3 | passed | 00:00:01.5723177 |
| F012 | Each of the four topics can be sent(n: "01", topic: "\"Something does not work\"", __pickleIndex: "1", exampleTags: []) | @F012 @AC-002 @FR-001 | passed | 00:00:00.1541247 |
| F012 | Accounts are listed in email order and filtered by state, All by default; the search is trimmed and ignores case | @F012 @AC-046 @FR-020 @US3-AS11 | passed | 00:00:00.3035497 |
| F012 | An empty message or one of only spaces is refused(n: "02", message: "\"   \"", __pickleIndex: "8", exampleTags: []) | @F012 @AC-004 @FR-002 @US1-AS2 | passed | 00:00:00.1957441 |
| F012 | A deactivated acting user is refused by the earlier reading use cases(n: "04", action: "reads the participation of `bad-X034R04@example.co"···, __pickleIndex: "74", exampleTags: []) | @F012 @AC-034 @FR-031 @US3-AS5 | passed | 00:00:00.1651281 |
| F012 | A registered user cannot review feedback(n: "04", action: "reopens the item from `fb-X023R04@example.com`", __pickleIndex: "38", exampleTags: []) | @F012 @AC-023 @FR-014 @FR-015 @FR-041 @US2-AS6 | passed | 00:00:00.2347765 |
| F012 | Demo administration loading creates the four demo accounts | @F012 @AC-061 @FR-050 @US5-AS1 | passed | 00:00:01.2690341 |
| F012 | The anonymous visitor cannot send feedback(n: "01", input: "with the topic \"Other\" and the message \"Anonymo"···, __pickleIndex: "13", exampleTags: []) | @F012 @AC-007 @FR-002 @US1-AS5 | passed | 00:00:00.0791008 |
| F012 | Active accounts work as before while another account is deactivated | @F012 @AC-055 @FR-042 | passed | 00:00:00.2839990 |
| F012 | Feedback without a topic or with a topic not in the list is refused(n: "02", topic: "with the topic \"Bug report\"", __pickleIndex: "6", exampleTags: []) | @F012 @AC-003 @FR-002 @US1-AS4 | passed | 00:00:00.1953222 |
| F012 | A deactivated acting user is refused by the earlier changing use cases, and nothing changes(n: "03", action: "sends feedback with the topic \"Other\" and the me"···, check: "the item's administrator lists feedback with the f"···, __pickleIndex: "80", exampleTags: []) | @F012 @AC-035 @FR-031 @US3-AS5 | passed | 00:00:00.1670923 |
| F012 | A registered user cannot manage accounts(n: "01", before: "nothing else happened", action: "lists accounts", state: "\"Active\"", __pickleIndex: "95", exampleTags: []) | @F012 @AC-042 @FR-020 @FR-025 @US3-AS10 | passed | 00:00:00.2859944 |
| F012 | A deactivated acting user is refused by the earlier reading use cases(n: "06", action: "browses only the tracked catalog habits", __pickleIndex: "76", exampleTags: []) | @F012 @AC-034 @FR-031 @US3-AS5 | passed | 00:00:00.2072501 |
| F012 | The signed-in, deactivated and administrator checks come before the unknown account(n: "03", before: "nothing else happened", actor: "`user-X045R03@example.com`", result: "\"Only administrators can manage accounts.\"", __pickleIndex: "107", exampleTags: []) | @F012 @AC-045 @FR-025 @FR-031 | passed | 00:00:00.1504612 |
| F012 | A message of 1000 characters after trimming is sent, one of 1001 is refused(n: "01", message: "`a`×1000", result: "\"Thank you, your feedback was sent.\"", listed: "the item from `fb-X005R01@example.com` gives the m"···, __pickleIndex: "9", exampleTags: []) | @F012 @AC-005 @FR-001 @FR-002 @US1-AS3 | passed | 00:00:00.1571609 |
| F012 | An administrator account cannot be deactivated(n: "02", action: "reactivates `adm-X040R02@example.com`", result: "\"This account is already active.\"", __pickleIndex: "92", exampleTags: []) | @F012 @AC-040 @FR-025 @US3-AS9 | passed | 00:00:00.1907165 |
| F012 | The reason must have 1 to 500 characters after trimming(n: "05", reason: "`a`×501", result: "\"The reason can have at most 500 characters.\"", row: "the state \"Active\"", __pickleIndex: "88", exampleTags: []) | @F012 @AC-038 @FR-023 @FR-025 @US3-AS7 | passed | 00:00:00.1549150 |
| F012 | Deactivating an account stores the date and the trimmed reason | @F012 @AC-028 @FR-021 @FR-023 @US3-AS1 @US3-AS12 | passed | 00:00:00.1611280 |
| F012 | A deactivated account's public display name stays reserved | @F012 @AC-059 @FR-034 @US4-AS4 | passed | 00:00:00.3022207 |
| F012 | A resolved item leaves the Open list and is in Resolved and All | @F012 @AC-013 @FR-010 @FR-012 @US2-AS2 | passed | 00:00:00.1658456 |
| F012 | A deactivated contributor no longer counts towards a catalog habit's minimum | @F012 @AC-057 @FR-032 @US4-AS2 | passed | 00:00:00.7137715 |
| F012 | The anonymous visitor cannot review feedback(n: "05", action: "saves the note \"Seen X024R05\" on the item from `"···, __pickleIndex: "45", exampleTags: []) | @F012 @AC-024 @FR-014 @FR-015 @FR-041 @US2-AS6 | passed | 00:00:00.1958993 |
| F012 | An unknown feedback identifier is refused(n: "01", action: "reads", __pickleIndex: "56", exampleTags: []) | @F012 @AC-026 @FR-015 @US2-AS7 | passed | 00:00:00.1029024 |
| F012 | The Open count follows resolving and sending(n: "03", before: "the item's administrator resolved the item from `d"···, count: "3", __pickleIndex: "129", exampleTags: []) | @F012 @AC-065 @FR-014 @FR-050 @US5-AS4 | passed | 00:00:01.4034951 |
| F012 | Feedback without a topic or with a topic not in the list is refused(n: "01", topic: "with no topic", __pickleIndex: "5", exampleTags: []) | @F012 @AC-003 @FR-002 @US1-AS4 | passed | 00:00:00.1931344 |

### F012/AC-011 The sender cannot list or read their own feedback(n: "01", action: "lists feedback with the filter All", __pickleIndex: "19", exampleTags: []) — failed

Step trace:
```
Given the registered user `fb-X011@example.com`
-> error: Registering `fb-X011@example.com` gave EmailTaken: "An account with this email already exists.". (0,0s)
And the item's administrator
-> skipped because of previous errors
And `fb-X011@example.com` sent feedback "Other" / "My own feedback X011"
-> skipped because of previous errors
When `fb-X011@example.com` lists feedback with the filter All
-> skipped because of previous errors
Then the result is "Only administrators can review feedback."
-> skipped because of previous errors
```

Exception:
```
Registering `fb-X011@example.com` gave EmailTaken: "An account with this email already exists.".
```

Stack trace (AC project frames only):
```
at HT.AcceptanceTests.Support.F012.F012Arrange.RegisteredUserAsync(String email, String timeZone, String name) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\brave-grothendieck-2e12fa\tests\HT.AcceptanceTests\Support\F012\F012Arrange.cs:line 89
at HT.AcceptanceTests.StepDefinitions.F012.GivenSteps.GivenTheRegisteredUser(String email, String inZone, String withName) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\brave-grothendieck-2e12fa\tests\HT.AcceptanceTests\StepDefinitions\F012\GivenSteps.cs:line 29
[non-AC frame(s) hidden]
at HT.AcceptanceTests.Features.F012.AdministrationFeature.TheSenderCannotListOrReadTheirOwnFeedback(String n, String action, String __pickleIndex, String[] exampleTags) in E:\Personal\agentic-engineering-course-exam\.claude\worktrees\brave-grothendieck-2e12fa\tests\HT.AcceptanceTests\Features\F012\administration.feature:line 124
[non-AC frame(s) hidden]
```

## Regression (other features)

Not part of this analysis (--current): 0 result(s) of other features (passed 0 · failed 0 · pending 0 · skipped 0); not passed: none.
