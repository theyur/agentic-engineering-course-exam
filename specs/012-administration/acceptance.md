# Acceptance criteria: Administration

**Feature**: specs/012-administration · **Tag**: F012 · **Spec**: spec.md

Conventions used by every item:

- **Time.** Every use case takes the supplied current time (constitution II; spec "What acceptance tests can
  reach"). Steps run in the order they are written. A step runs at the time the item gives for it. Otherwise:
  - setup (administrator creation, registration, sign-in in a Given step, changing a time zone or an account name,
    creating and publishing a catalog habit, creating a custom habit, taking part) runs at **the setup time,
    2026-11-01T08:00:00Z**;
  - a Given step that sends feedback, resolves, reopens or notes it, deactivates or reactivates runs at **the
    earlier time, 2026-11-30T11:00:00Z**;
  - a When step runs at **the read time, 2026-11-30T12:00:00Z**;
  - a Then step, and every And or But step after it, runs at the When step's time. It checks the outcome of the
    item's When step; to check it, such a step may also read (the feedback list, a feedback item, the Open count,
    the account list, sign-in, goals and their history, custom habits, the account name, the time zone, the
    suggestion queue and history, a participation, the
    bands, the band summary, the catalog habit performance list, the performance of a catalog habit), which
    changes nothing. The one exception is AC-035, whose And step reactivates the account first, because a
    deactivated account cannot read its own data; that step is written with its expected result.

  Instants are written in UTC (`2026-11-30T12:00:00Z`); dates are written `2026-11-30`. A date and time that a use
  case gives an administrator is written in that administrator's time zone as `2026-11-30 14:00`; a registration
  month is written `November 2026`. A feedback item's time of sending and a deactivation's date are the supplied
  time of the step that sent or deactivated (spec "What acceptance tests can reach").
- **Names of their own** (spec "What acceptance tests can reach", Test data). Each item has its own suffix: `X`
  followed by the item's number (`X017` for AC-017). In an item with an `Examples:` table the suffix is `X`, the
  item's number, `R` and the row's value in the column `n` (`X023R01`), so rows never share data. The suffix is
  already written into every email, account name, public display name, custom-habit name, catalog-habit name and
  feedback message that an item uses to find its own data. AC-061 to AC-067 and AC-071 (User Story 5) use the demo emails,
  topics, messages, note and reason exactly as spec FR-050 gives them; only their administrators and registered
  users have a suffix.
- **Texts.** "`a`×N" stands for a text of N letters `a`. "two spaces, `a`×500, two spaces" is that text with two
  spaces before and after it. A text in double quotes is meant exactly, spaces included.
- **Accounts.**
  - "the anonymous visitor" is the acting user who is not signed in.
  - "the registered user `x`" means the anonymous visitor registered the email `x` with the password `walking42`,
    with no time zone and no account name, registration succeeded, and sign-in with `x` and `walking42` succeeded;
    `x` is then the acting user for the steps that name it. Its time zone is the default, `UTC`. "the registered
    user `x` in `Z`" is the same, but registration also gave the time zone `Z`; "with the name N" also gave the
    account name N.
  - **Emails are compared ignoring case.** The form in which an account keeps its email is slice 1's; an email
    that a use case gives (a sender email, the email of an account row) matches `x` when it equals `x` ignoring
    case. "the entry whose email is `x`" and "the item from `x`" are found the same way.
  - "`x` reads the account name" and "`x` reads the time zone" are slice 4's use cases for the acting user's own
    account name (written by the name or "no account name") and own time zone.
  - "administrator creation runs with the email `x`" is slice 1 FR-014's operator capability with the password
    `admin2026`; its result is written by its text.
  - "the administrator `a`" means administrator creation ran with the email `a` and the password `admin2026` and
    created the administrator, and sign-in with `a` and `admin2026` succeeded. Its time zone is `UTC`. "the
    administrator `a` in `Z`" is the same, and then `a` changed its own time zone to `Z` (slice 4), which
    succeeded. "the item's administrator" is `admin-` followed by the item's suffix, `@example.com`
    (`admin-X017@example.com`). Unless an item names another acting user, the item's administrator is the acting
    user of every step about the feedback list, feedback items, the Open count, the account list, deactivating and
    reactivating.
  - "`x` signs in with P" is the sign-in use case with the email `x` and the password P. Its outcome is written
    "sign-in succeeds" or by its text. A deactivated result gives no signed-in acting user.
  - "the account identifier of `x`" is the identifier that the account list gives for `x`, read by the item's
    administrator; for an administrator `a`, which the list never gives, it is the identifier of the acting user
    that sign-in of `a` gave. "an unknown account identifier" is an account identifier that the test creates and
    that belongs to no account.
- **Feedback** (use cases of this slice).
  - "`x` sends feedback with the topic T and the message M" is FR-001's use case; "with no topic" gives none. A
    success is written by its text, "Thank you, your feedback was sent."; a refusal by its text.
  - "`x` sent feedback T / M" in a Given step means `x` sent feedback with the topic T and the message M, which
    succeeded. "sent feedback" with no topic or message given uses the topic "Other" and the message "Hello" with
    the item's suffix (`Hello X017`).
  - "lists feedback" is FR-010's list use case with the filter Open and no search; "lists feedback with the filter F"
    and "with the search S" give F and S. Each entry gives its identifier, the date and time of sending, the topic,
    the sender email, the message and the state ("Open" or "Resolved"). "lists the item from `x`" means the list has
    an entry whose sender email is `x`; "does not list the item from `x`" means it has none; "the item from `x`
    with the message M" names one of two items of the same sender; "A comes before B" is about their order.
  - "reads the item from `x`" is FR-011's read use case with the identifier of that entry, taken from a list of
    the filter All read by the item's administrator. It gives what the entry gives plus the internal note, or "no
    note". "resolves", "reopens" and "saves the note N on" the item from `x` are FR-012's and FR-013's use cases
    with that identifier. "an unknown feedback identifier" is a feedback identifier that the test creates and that
    belongs to no feedback.
  - "reads the Open count" is FR-014's use case.
- **Accounts administration** (use cases of this slice).
  - "lists accounts" is FR-020's use case with the filter All and no search; "with the filter F" and "with the
    search S" give F and S. "the account row of `x`" is the entry whose email is `x`; "lists `x`" and "does not list
    `x`" are about such an entry; "A comes before B" is about their order. A row is written by its fields: the
    email, the registration month, the state ("Active" or "Deactivated"), for a deactivated account the
    deactivation date and the reason, the public display name or "no public display name", and the community state
    "Taking part", "Not taking part" or "no community state".
  - "deactivates `x` with the reason R" and "reactivates `x`" are FR-023's and FR-024's use cases with the account
    identifier of `x`. "`x` was deactivated with the reason R" in a Given step means the item's administrator
    deactivated `x` with the reason R, which gave "Account deactivated."
- **Catalog, goals and records** (slices 2, 4 and 5).
  - Every catalog habit an item names was created and published by the item's administrator, with no description,
    the category Other, the intent Build, the icon `book-open` and no suggested starting goal.
  - "a daily goal on `H` started D" means the user created, at D at 08:00 UTC, a goal on the catalog habit `H` with
    Build, yes/no, 1 time per day, the start date D and no name, and creating succeeded. "and Yes on D1 to D2" means
    that at 2026-11-28T09:00:00Z the goal's owner records `Yes` for each date from D1 to D2 of that goal; each
    record succeeds. A date not named has no record. "saves the note N for D" is slice 5's note use case for that
    goal.
  - "lists the goals", "reads the history of the goal from D1 to D2" (each entry its date and "record V" or "no
    record", with its note or no note), "records V for D", "browses the catalog with the goal information" (slice 4
    FR-031), "browses only the tracked catalog habits" and "reads the details of `H` with the goal information"
    (slice 4 FR-032) are the earlier use cases with the acting user named.
  - "the custom habit `C` of `x`" means `x` created the custom habit `C` with the category Other, the intent Build,
    the icon `book-open` and no description, which succeeded. "lists the custom habits" is slice 2's list use case.
  - "`x` suggested `C` with the message M" means `x` suggested its custom habit `C` for the catalog (slice 10) at
    2026-11-20T09:00:00Z, which succeeded. "lists the suggestion queue" is slice 10's queue, read by the item's
    administrator; "it lists `C`" means it has an entry with the copied name `C`. "rejects the suggestion `C` with
    the reason R" is slice 10's Reject of the suggestion with the identifier of the queue entry `C`; a success is
    written "rejecting succeeds". "lists the suggestion history" is slice 10's history of decided suggestions, read
    by the item's administrator; "it lists `C` with the reason R" means it has an entry with the copied name `C`
    and the reason R.
- **Community** (slice 9).
  - "`x` takes part as N" is slice 9's use case with "taking part" on and the public display name N. "the participant
    N (`x`)" in a Given step means the registered user `x`, who took part as N, which succeeded. "`x` turns
    participation off" is the same use case with "taking part" off and no name, which succeeded.
  - "reads the participation of `x`" is slice 9's read use case, read by `x`: "taking part" or "not taking part",
    and the public display name or no public display name.
  - "reads the bands", "reads the band summary" and "reads the performance of `H`" are slice 9's use cases, read by
    the anonymous visitor. "N is in B" means band B lists N and no other band does; "N is in no band" means no band
    lists N. The band summary is written as the four counts in band order ("90%+: 1, 70%+: 2, 50%+: 2, Below 50%:
    2").
  - At the read time, for a goal in `UTC`, the daily results of 2026-11-27 and earlier are final and those of
    2026-11-28 and 2026-11-29 are Pending (the 48-hour grace period, SPEC §5.2), so "a daily goal on `H` started
    2026-11-18 and Yes on 2026-11-18 to 2026-11-25" gives 8 Met of 10 (80%, "70%+"), and "Yes on 2026-11-18 to
    2026-11-27" gives 10 of 10 ("90%+").
- **Demo data.** "the AC database is reset" means the reset entry point of `HT.Persistence` (ADR 0003) drops and
  rebuilds the schema, so no account, no habit and no feedback exists. "the earlier demo tasks run at T" means: the
  AC database is reset, then demo loading, demo history loading, demo report loading, demo pause loading, demo
  goal-change loading, demo community loading and demo suggestion loading run in that order at T with the demo
  password `example2026`. "demo administration loading runs at T" is FR-050's operator capability with the demo
  password `example2026`. In User Story 5, T is **2026-12-05T10:00:00Z**, so T − 1 day is `2026-12-04T10:00:00Z`,
  T − 2 days `2026-12-03T10:00:00Z`, T − 3 days `2026-12-02T10:00:00Z`, T − 8 days `2026-11-27T10:00:00Z` and
  T − 10 days `2026-11-25T10:00:00Z`; the item's administrator is created after the demo tasks, and every step that
  gives no time runs at T. A demo account signs in with its email and `example2026`. A result of a demo task is
  written (email, text).
- **Examples.** An item with an `Examples:` table runs once per row, each row as its own scenario. An item that
  starts from a reset database resets it for every row.

## Coverage

| Requirement / scenario | AC items | Note |
|---|---|---|
| FR-001 | AC-001, AC-002, AC-005, AC-006 | |
| FR-002 | AC-003, AC-004, AC-005, AC-007, AC-008, AC-009, AC-036 | Step (2) before step (3), a deactivated administrator, cannot be arranged: administrators cannot be deactivated (FR-025). |
| FR-003 | AC-010 | |
| FR-004 | AC-011 | That no use case of a registered user gives feedback is checked through the review use cases, which refuse every registered user (AC-011, AC-023). |
| FR-010 | AC-001, AC-012, AC-013, AC-019, AC-020, AC-021, AC-022, AC-063 | The order of two items with the same time of sending ("then by identifier") is not checked: an identifier's order cannot be chosen through the use cases. |
| FR-011 | AC-010, AC-016, AC-063 | |
| FR-012 | AC-013, AC-014, AC-015 | |
| FR-013 | AC-016, AC-017, AC-018 | Whether a note is stored trimmed is not checked: FR-013 limits the length after trimming but does not say the note is stored trimmed. |
| FR-014 | AC-065, AC-023, AC-024, AC-025 | The count is a total over the database, so it is checked only after a reset (spec Test data). |
| FR-015 | AC-023, AC-024, AC-025, AC-026, AC-027 | |
| FR-020 | AC-025, AC-046, AC-047, AC-048, AC-050 | The email order "ignoring case" is checked only for emails that differ in a letter, not only in case: the case an email is stored in is slice 1's, and emails are compared ignoring case (Conventions). |
| FR-021 | AC-028, AC-037, AC-049, AC-050, AC-051, AC-052, AC-053, AC-060, AC-062 | "None" for an account without a registration date cannot be arranged through the use cases (spec US3-AS15). |
| FR-022 | AC-049 | |
| FR-023 | AC-028, AC-038 | |
| FR-024 | AC-033, AC-037, AC-053, AC-058 | |
| FR-025 | AC-025, AC-038, AC-039, AC-040, AC-041, AC-042, AC-043, AC-044, AC-045 | That the account list takes no account identifier is a property of its signature. |
| FR-026 | AC-037, AC-054, AC-069, AC-070 | AC-070 checks the spec's edge case of administrator creation with a deactivated account's email, which must not change the account either. Pauses, excusals and attempts are not arranged: SC-004 does not name them, and AC-037 checks the goal, its records and note. |
| FR-030 | AC-029, AC-030, AC-031, AC-032, AC-033, AC-066 | The unknown-email and wrong-password cases of active accounts are slice 1's, checked by the locked F001 scenarios. |
| FR-031 | AC-025, AC-034, AC-035, AC-036, AC-045 | AC-025 checks every review and account use case of this slice, AC-036 sending feedback; AC-034 and AC-035 check a sample of the earlier use cases. |
| FR-032 | AC-056, AC-057, AC-060, AC-067 | |
| FR-033 | AC-058, AC-068 | |
| FR-034 | AC-059 | spec.md does not restate slice 9's refusal text for a taken name, so AC-059 checks that the name is not saved, not the refusal text. |
| FR-040 | AC-010, AC-049 | |
| FR-041 | AC-011, AC-023, AC-024 | |
| FR-042 | AC-055 | The locked F001 to F011 scenarios are run unchanged as well. |
| FR-050 | AC-061, AC-062, AC-063, AC-064, AC-065, AC-066, AC-067, AC-071 | The demo password's checks and results (slice 1 FR-016) are not checked: spec.md does not restate their texts. The time zone, account name, goals and custom habits of `demo19` are not checked: a deactivated account cannot read them. The registration month cannot discriminate the time zone (T - 10 days is November in every time zone); AC-071 reads the time zone of `demo20` to `demo22`. |
| US1-AS1 | AC-001 | |
| US1-AS2 | AC-004 | |
| US1-AS3 | AC-005 | |
| US1-AS4 | AC-003 | |
| US1-AS5 | AC-007 | |
| US1-AS6 | AC-008 | |
| US1-AS7 | AC-006 | |
| US1-AS8 | — | Not testable through the API: page behaviour (the Footer link and the FeedbackDialog; HP-001). |
| US2-AS1 | AC-012 | |
| US2-AS2 | AC-013 | |
| US2-AS3 | AC-014 | |
| US2-AS4 | AC-016, AC-017, AC-018 | |
| US2-AS5 | AC-019 | |
| US2-AS6 | AC-023, AC-024 | |
| US2-AS7 | AC-026 | |
| US2-AS8 | AC-015 | |
| US2-AS9 | — | Not testable through the API: page behaviour (the selected row and the detail card; HP-003). |
| US3-AS1 | AC-028 | |
| US3-AS2 | AC-029 | |
| US3-AS3 | AC-030 | |
| US3-AS4 | AC-031 | |
| US3-AS5 | AC-034, AC-035 | |
| US3-AS6 | AC-037 | |
| US3-AS7 | AC-038 | |
| US3-AS8 | AC-039 | |
| US3-AS9 | AC-040 | |
| US3-AS10 | AC-042, AC-043, AC-044 | |
| US3-AS11 | AC-046 | |
| US3-AS12 | AC-028 | |
| US3-AS13 | AC-048 | |
| US3-AS14 | AC-049 | |
| US3-AS15 | AC-051 | |
| US3-AS16 | AC-052 | |
| US3-AS17 | — | Not testable through the API: ending an open browser session is host behaviour (HP-006). |
| US4-AS1 | AC-056 | |
| US4-AS2 | AC-057 | |
| US4-AS3 | AC-058, AC-068 | |
| US4-AS4 | AC-059 | |
| US5-AS1 | AC-061, AC-062, AC-063 | |
| US5-AS2 | AC-064 | |
| US5-AS3 | AC-067 | |
| US5-AS4 | AC-065 | |
| US5-AS5 | AC-066 | |

Edge cases of spec.md with an item: sending from an account deactivated after sign-in (AC-035 row 03); a deactivated
account's waiting suggestion, which stays in the queue and can be decided, and its feedback (AC-054, AC-069); a
search of only spaces (AC-021, AC-047); the correct password resetting the failure count (AC-032); administrator
creation with a deactivated registered user's email (AC-070). Not checked: two administrators acting at the same
moment (integration tests); a deactivated account's password change (no such use case for it); that the sender
sees the outcome of a decided suggestion after reactivation (slice 10 behaviour, unchanged); the shared hosted demo
(host behaviour).

## Acceptance criteria

### AC-001 (FR-001; FR-010; US1-AS1) Sent feedback is listed for an administrator with its time in the administrator's time zone

- Given the registered user `fb-X001@example.com`
- And the administrator `admin-X001@example.com` in `Europe/Kyiv`
- When at 2026-11-30T22:30:00Z `fb-X001@example.com` sends feedback with the topic "Idea for the app" and the message "Could the week start on Sunday? X001"
- Then the result is "Thank you, your feedback was sent."
- And at 2026-11-30T23:00:00Z the item's administrator lists feedback: the item from `fb-X001@example.com` gives the date and time `2026-12-01 00:30`, the topic "Idea for the app", the sender email `fb-X001@example.com`, the message "Could the week start on Sunday? X001" and the state "Open"

### AC-002 (FR-001) Each of the four topics can be sent

- Given the registered user `fb-X002R<n>@example.com`
- And the item's administrator
- When `fb-X002R<n>@example.com` sends feedback with the topic <topic> and the message "Topic check X002R<n>"
- Then the result is "Thank you, your feedback was sent."
- And the item's administrator lists feedback with the filter All: the item from `fb-X002R<n>@example.com` gives the topic <topic>

Examples:

| n | topic |
|---|---|
| 01 | "Something does not work" |
| 02 | "Idea for the app" |
| 03 | "Catalog content" |
| 04 | "Other" |

### AC-003 (FR-002; US1-AS4) Feedback without a topic or with a topic not in the list is refused

- Given the registered user `fb-X003R<n>@example.com`
- And the item's administrator
- When `fb-X003R<n>@example.com` sends feedback <topic> and the message "Topic missing X003R<n>"
- Then the result is "Choose a topic."
- And the item's administrator lists feedback with the filter All: it does not list the item from `fb-X003R<n>@example.com`

Examples:

| n | topic |
|---|---|
| 01 | with no topic |
| 02 | with the topic "Bug report" |

### AC-004 (FR-002; US1-AS2) An empty message or one of only spaces is refused

- Given the registered user `fb-X004R<n>@example.com`
- And the item's administrator
- When `fb-X004R<n>@example.com` sends feedback with the topic "Other" and the message <message>
- Then the result is "Enter a message."
- And the item's administrator lists feedback with the filter All: it does not list the item from `fb-X004R<n>@example.com`

Examples:

| n | message |
|---|---|
| 01 | "" |
| 02 | "   " |

### AC-005 (FR-001; FR-002; US1-AS3) A message of 1000 characters after trimming is sent, one of 1001 is refused

- Given the registered user `fb-X005R<n>@example.com`
- And the item's administrator
- When `fb-X005R<n>@example.com` sends feedback with the topic "Other" and the message <message>
- Then the result is <result>
- And the item's administrator lists feedback with the filter All: <listed>

Examples:

| n | message | result | listed |
|---|---|---|---|
| 01 | `a`×1000 | "Thank you, your feedback was sent." | the item from `fb-X005R01@example.com` gives the message `a`×1000 |
| 02 | two spaces, `a`×1000, two spaces | "Thank you, your feedback was sent." | the item from `fb-X005R02@example.com` gives the message `a`×1000 |
| 03 | `a`×1001 | "The message can have at most 1000 characters." | it does not list the item from `fb-X005R03@example.com` |

### AC-006 (FR-001; US1-AS7) The message is stored trimmed

- Given the registered user `fb-X006@example.com`
- And the item's administrator
- When `fb-X006@example.com` sends feedback with the topic "Other" and the message "  The chart is too small. X006  "
- Then the result is "Thank you, your feedback was sent."
- And the item's administrator reads the item from `fb-X006@example.com`: it gives the message "The chart is too small. X006"

### AC-007 (FR-002; US1-AS5) The anonymous visitor cannot send feedback

- Given the item's administrator
- When the anonymous visitor sends feedback <input>
- Then the result is "You are not signed in."

Examples:

| n | input |
|---|---|
| 01 | with the topic "Other" and the message "Anonymous X007R01" |
| 02 | with no topic and the message "" |

### AC-008 (FR-002; US1-AS6) An administrator cannot send feedback

- Given the administrator `adm-fb-X008R<n>@example.com`
- And the item's administrator
- When `adm-fb-X008R<n>@example.com` sends feedback <input>
- Then the result is "Feedback is for registered users."
- And the item's administrator lists feedback with the filter All: it does not list the item from `adm-fb-X008R<n>@example.com`

Examples:

| n | input |
|---|---|
| 01 | with the topic "Other" and the message "From an administrator X008R01" |
| 02 | with no topic and the message "" |

### AC-009 (FR-002) The topic is checked before the message

- Given the registered user `fb-X009@example.com`
- When `fb-X009@example.com` sends feedback with no topic and the message ""
- Then the result is "Choose a topic."

### AC-010 (FR-003; FR-011; FR-040) Feedback carries nothing of the sender's private data

- Given the item's administrator
- And the registered user `fb-X010@example.com` with the name "Olena SecretX010"
- And the custom habit `Cold showerX010` of `fb-X010@example.com`
- And `fb-X010@example.com` has a daily goal on `ReadingX010` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-20
- And at 2026-11-28T09:00:00Z `fb-X010@example.com` saves the note "Knee hurts todayX010" for 2026-11-20
- When `fb-X010@example.com` sends feedback with the topic "Something does not work" and the message "The chart does not load. X010"
- Then the result is "Thank you, your feedback was sent."
- And the item's administrator lists feedback: the entry of the item from `fb-X010@example.com` gives exactly its identifier, the date and time `2026-11-30 12:00`, the topic "Something does not work", the sender email `fb-X010@example.com`, the message "The chart does not load. X010" and the state "Open", and nothing else
- And the item's administrator reads the item from `fb-X010@example.com`: it gives the same fields and "no note", and nothing else
- And neither result contains "Olena SecretX010", "Cold showerX010", "ReadingX010" or "Knee hurts todayX010"

### AC-011 (FR-004; FR-041) The sender cannot list or read their own feedback

- Given the registered user `fb-X011R<n>@example.com`
- And the item's administrator
- And `fb-X011R<n>@example.com` sent feedback "Other" / "My own feedback X011R<n>"
- When `fb-X011R<n>@example.com` <action>
- Then the result is "Only administrators can review feedback."

Examples:

| n | action |
|---|---|
| 01 | lists feedback with the filter All |
| 02 | reads the item from `fb-X011R02@example.com` |

### AC-012 (FR-010; US2-AS1) Open feedback is listed newest first

- Given the registered users `fb-a-X012@example.com` and `fb-b-X012@example.com`
- And the item's administrator
- And at 2026-11-30T10:00:00Z `fb-a-X012@example.com` sent feedback "Other" / "At ten X012"
- And at 2026-11-30T11:00:00Z `fb-b-X012@example.com` sent feedback "Other" / "At eleven X012"
- When the item's administrator lists feedback
- Then it lists the items from `fb-a-X012@example.com` and `fb-b-X012@example.com`
- And the item from `fb-b-X012@example.com` comes before the item from `fb-a-X012@example.com`

### AC-013 (FR-010; FR-012; US2-AS2) A resolved item leaves the Open list and is in Resolved and All

- Given the registered user `fb-X013@example.com`
- And the item's administrator
- And `fb-X013@example.com` sent feedback
- When the item's administrator resolves the item from `fb-X013@example.com`
- Then the result is "Feedback resolved."
- And listing feedback does not list the item from `fb-X013@example.com`
- And listing feedback with the filter Resolved lists the item from `fb-X013@example.com` with the state "Resolved"
- And listing feedback with the filter All lists the item from `fb-X013@example.com` with the state "Resolved"

### AC-014 (FR-012; US2-AS3) A reopened item is back in the Open list

- Given the registered user `fb-X014@example.com`
- And the item's administrator
- And `fb-X014@example.com` sent feedback
- And the item's administrator resolved the item from `fb-X014@example.com`, which gave "Feedback resolved."
- When the item's administrator reopens the item from `fb-X014@example.com`
- Then the result is "Feedback reopened."
- And listing feedback lists the item from `fb-X014@example.com` with the state "Open"
- And listing feedback with the filter Resolved does not list the item from `fb-X014@example.com`

### AC-015 (FR-012; US2-AS8) Resolving a resolved item or reopening an open one changes nothing

- Given the registered user `fb-X015R<n>@example.com`
- And the item's administrator
- And `fb-X015R<n>@example.com` sent feedback
- And <before>
- When the item's administrator <action> the item from `fb-X015R<n>@example.com`
- Then the result is <result>
- And listing feedback with the filter All lists the item from `fb-X015R<n>@example.com` with the state <state>

Examples:

| n | before | action | result | state |
|---|---|---|---|---|
| 01 | the item's administrator resolved the item from `fb-X015R01@example.com`, which gave "Feedback resolved." | resolves | "This feedback is already resolved." | "Resolved" |
| 02 | nothing else happened | reopens | "This feedback is already open." | "Open" |

### AC-016 (FR-011; FR-013; US2-AS4) A saved note is read with the full message, also by another administrator

- Given the registered user `fb-X016@example.com`
- And the item's administrator
- And the administrator `admin-b-X016@example.com`
- And `fb-X016@example.com` sent feedback "Something does not work" / "Recording fails on my phone. X016"
- When the item's administrator saves the note "Asked on the forum, Android only" on the item from `fb-X016@example.com`
- Then the result is "Note saved."
- And `admin-b-X016@example.com` reads the item from `fb-X016@example.com`: it gives the message "Recording fails on my phone. X016" and the note "Asked on the forum, Android only"

### AC-017 (FR-013; US2-AS4) Saving an empty note removes it

- Given the registered user `fb-X017@example.com`
- And the item's administrator
- And `fb-X017@example.com` sent feedback
- And the item's administrator saved the note "First note X017" on the item from `fb-X017@example.com`, which gave "Note saved."
- When the item's administrator saves the note "" on the item from `fb-X017@example.com`
- Then the result is "Note saved."
- And reading the item from `fb-X017@example.com` gives "no note"

### AC-018 (FR-013; US2-AS4) A note of 500 characters after trimming is saved, one of 501 is refused

- Given the registered user `fb-X018R<n>@example.com`
- And the item's administrator
- And `fb-X018R<n>@example.com` sent feedback
- And the item's administrator saved the note "First note X018R<n>" on the item from `fb-X018R<n>@example.com`, which gave "Note saved."
- When the item's administrator saves the note <note> on the item from `fb-X018R<n>@example.com`
- Then the result is <result>
- And reading the item from `fb-X018R<n>@example.com` gives <after>

Examples:

| n | note | result | after |
|---|---|---|---|
| 01 | `a`×500 | "Note saved." | the note `a`×500 |
| 02 | two spaces, `a`×500, two spaces | "Note saved." | a note that is not "First note X018R02" |
| 03 | `a`×501 | "The note can have at most 500 characters." | the note "First note X018R03" |

### AC-019 (FR-010; US2-AS5) The search matches the message and the sender email, ignoring case

- Given the registered users `fb-a-X019@example.com`, `fb-phone-X019@example.com` and `fb-c-X019@example.com`
- And the item's administrator
- And `fb-a-X019@example.com` sent feedback "Something does not work" / "Broken on my phone-X019 since Monday"
- And `fb-phone-X019@example.com` sent feedback "Other" / "Nothing to add, sender X019"
- And `fb-c-X019@example.com` sent feedback "Other" / "Unrelated X019"
- When the item's administrator lists feedback with the search "PHONE-X019"
- Then it lists the items from `fb-a-X019@example.com` and `fb-phone-X019@example.com`
- And it does not list the item from `fb-c-X019@example.com`
- And listing feedback with the filter Resolved and the search "phone-X019" lists neither the item from `fb-a-X019@example.com` nor the item from `fb-phone-X019@example.com`

### AC-020 (FR-010) The search matches the topic, and a search text is trimmed

- Given the registered users `fb-a-X020@example.com` and `fb-b-X020@example.com`
- And the item's administrator
- And `fb-a-X020@example.com` sent feedback "Catalog content" / "Please add rowing X020"
- And `fb-b-X020@example.com` sent feedback "Other" / "Please add rowing too X020"
- When the item's administrator lists feedback with the search "catalog CONT"
- Then it lists the item from `fb-a-X020@example.com`
- And it does not list the item from `fb-b-X020@example.com`
- And listing feedback with the search "  Please add rowing X020  " lists the item from `fb-a-X020@example.com` and does not list the item from `fb-b-X020@example.com`

### AC-021 (FR-010) A search of only spaces is ignored

- Given the registered users `fb-a-X021@example.com` and `fb-b-X021@example.com`
- And the item's administrator
- And `fb-a-X021@example.com` sent feedback
- And `fb-b-X021@example.com` sent feedback
- And the item's administrator resolved the item from `fb-b-X021@example.com`, which gave "Feedback resolved."
- When the item's administrator lists feedback with the search "   "
- Then it lists the item from `fb-a-X021@example.com`
- And it does not list the item from `fb-b-X021@example.com`

### AC-022 (FR-010) The filter is Open when none is given

- Given the registered users `fb-a-X022@example.com` and `fb-b-X022@example.com`
- And the item's administrator
- And `fb-a-X022@example.com` sent feedback
- And `fb-b-X022@example.com` sent feedback
- And the item's administrator resolved the item from `fb-b-X022@example.com`, which gave "Feedback resolved."
- When the item's administrator lists feedback with no filter and no search
- Then it lists the item from `fb-a-X022@example.com`
- And it does not list the item from `fb-b-X022@example.com`

### AC-023 (FR-014; FR-015; FR-041; US2-AS6) A registered user cannot review feedback

- Given the registered users `fb-X023R<n>@example.com` and `other-X023R<n>@example.com`
- And the item's administrator
- And `fb-X023R<n>@example.com` sent feedback
- When `other-X023R<n>@example.com` <action>
- Then the result is "Only administrators can review feedback."
- And the item's administrator reads the item from `fb-X023R<n>@example.com`: it gives the state "Open" and "no note"

Examples:

| n | action |
|---|---|
| 01 | lists feedback with the filter All |
| 02 | reads the item from `fb-X023R02@example.com` |
| 03 | resolves the item from `fb-X023R03@example.com` |
| 04 | reopens the item from `fb-X023R04@example.com` |
| 05 | saves the note "Seen X023R05" on the item from `fb-X023R05@example.com` |
| 06 | reads the Open count |

### AC-024 (FR-014; FR-015; FR-041; US2-AS6) The anonymous visitor cannot review feedback

- Given the registered user `fb-X024R<n>@example.com`
- And the item's administrator
- And `fb-X024R<n>@example.com` sent feedback
- When the anonymous visitor <action>
- Then the result is "You are not signed in."
- And the item's administrator reads the item from `fb-X024R<n>@example.com`: it gives the state "Open" and "no note"

Examples:

| n | action |
|---|---|
| 01 | lists feedback with the filter All |
| 02 | reads the item from `fb-X024R02@example.com` |
| 03 | resolves the item from `fb-X024R03@example.com` |
| 04 | reopens the item from `fb-X024R04@example.com` |
| 05 | saves the note "Seen X024R05" on the item from `fb-X024R05@example.com` |
| 06 | reads the Open count |

### AC-025 (FR-014; FR-015; FR-020; FR-025; FR-031) A deactivated registered user is refused by every review and account use case before the administrator check

- Given the registered users `bad-X025R<n>@example.com` and `fb-X025R<n>@example.com`
- And the item's administrator
- And `fb-X025R<n>@example.com` sent feedback
- And `bad-X025R<n>@example.com` was deactivated with the reason "Misuse X025R<n>"
- When `bad-X025R<n>@example.com` <action>
- Then the result is "This account is deactivated."
- And the item's administrator reads the item from `fb-X025R<n>@example.com`: it gives the state "Open" and "no note"
- And the item's administrator lists accounts: the account row of `fb-X025R<n>@example.com` gives the state "Active"

Examples:

| n | action |
|---|---|
| 01 | lists feedback with the filter All |
| 02 | reads the Open count |
| 03 | reads the item from `fb-X025R03@example.com` |
| 04 | resolves the item from `fb-X025R04@example.com` |
| 05 | reopens the item from `fb-X025R05@example.com` |
| 06 | saves the note "Seen X025R06" on the item from `fb-X025R06@example.com` |
| 07 | lists accounts |
| 08 | deactivates `fb-X025R08@example.com` with the reason "Misuse X025R08" |
| 09 | reactivates `fb-X025R09@example.com` |

### AC-026 (FR-015; US2-AS7) An unknown feedback identifier is refused

- Given the item's administrator
- When the item's administrator <action> an unknown feedback identifier
- Then the result is "This feedback does not exist."

Examples:

| n | action |
|---|---|
| 01 | reads |
| 02 | resolves |
| 03 | reopens |
| 04 | saves the note "Note X026R04" on |
| 05 | saves the note `a`×501 on |

### AC-027 (FR-015) The signed-in, deactivated and administrator checks come before the unknown identifier

- Given the item's administrator
- And the registered user `fb-X027R<n>@example.com`
- And <before>
- When <actor> resolves an unknown feedback identifier
- Then the result is <result>

Examples:

| n | before | actor | result |
|---|---|---|---|
| 01 | nothing else happened | the anonymous visitor | "You are not signed in." |
| 02 | `fb-X027R02@example.com` was deactivated with the reason "Misuse X027R02" | `fb-X027R02@example.com` | "This account is deactivated." |
| 03 | nothing else happened | `fb-X027R03@example.com` | "Only administrators can review feedback." |

### AC-028 (FR-021; FR-023; US3-AS1; US3-AS12) Deactivating an account stores the date and the trimmed reason

- Given the registered user `bad-X028@example.com`
- And the item's administrator
- When the item's administrator deactivates `bad-X028@example.com` with the reason "  Spam display name X028  "
- Then the result is "Account deactivated."
- And the item's administrator lists accounts: the account row of `bad-X028@example.com` gives the state "Deactivated", the deactivation date `2026-11-30` and the reason "Spam display name X028"

### AC-029 (FR-030; US3-AS2) The correct password of a deactivated account gives the deactivated notice

- Given the registered user `bad-X029R<n>@example.com`
- And the item's administrator
- And `bad-X029R<n>@example.com` was deactivated with the reason "Misuse X029R<n>"
- When <email> signs in with `walking42`
- Then the result is "This account is deactivated. Contact the administrators."
- And it gives no signed-in acting user

Examples:

| n | email |
|---|---|
| 01 | "bad-X029R01@example.com" |
| 02 | "  bad-x029r02@EXAMPLE.COM  " |

### AC-030 (FR-030; US3-AS3) A wrong password of a deactivated account gives the usual text

- Given the registered user `bad-X030@example.com`
- And the item's administrator
- And `bad-X030@example.com` was deactivated with the reason "Misuse X030"
- When `bad-X030@example.com` signs in with `wrong-password`
- Then the result is "Email or password is not correct."

### AC-031 (FR-030; US3-AS4) During a sign-in block the correct password of a deactivated account gives the usual text

- Given the registered user `bad-X031@example.com`
- And the item's administrator
- And `bad-X031@example.com` was deactivated with the reason "Misuse X031"
- And at 2026-11-30T11:30:00Z, 11:30:01Z, 11:30:02Z, 11:30:03Z and 11:30:04Z `bad-X031@example.com` signed in with `wrong-password`, each giving "Email or password is not correct."
- When at 2026-11-30T11:32:00Z `bad-X031@example.com` signs in with `walking42`
- Then the result is "Email or password is not correct."
- And at 2026-11-30T11:40:00Z `bad-X031@example.com` signing in with `walking42` gives "This account is deactivated. Contact the administrators."

### AC-032 (FR-030) The correct password of a deactivated account resets the failure count

- Given the registered user `bad-X032@example.com`
- And the item's administrator
- And `bad-X032@example.com` was deactivated with the reason "Misuse X032"
- And at 2026-11-30T11:30:00Z, 11:30:01Z, 11:30:02Z and 11:30:03Z `bad-X032@example.com` signed in with `wrong-password`, each giving "Email or password is not correct."
- And at 2026-11-30T11:30:10Z `bad-X032@example.com` signed in with `walking42`, which gave "This account is deactivated. Contact the administrators."
- And at 2026-11-30T11:30:20Z `bad-X032@example.com` signed in with `wrong-password`, which gave "Email or password is not correct."
- When at 2026-11-30T11:30:30Z `bad-X032@example.com` signs in with `walking42`
- Then the result is "This account is deactivated. Contact the administrators."

Without the reset, the fifth failure in a row at 11:30:20Z would block sign-in and give "Email or password is not
correct." here.

### AC-033 (FR-024; FR-030) After reactivation the account signs in with the same password

- Given the registered user `bad-X033@example.com`
- And the item's administrator
- And `bad-X033@example.com` was deactivated with the reason "Misuse X033"
- And at 2026-11-30T11:30:00Z the item's administrator reactivated `bad-X033@example.com`, which gave "Account reactivated."
- When `bad-X033@example.com` signs in with `walking42`
- Then sign-in succeeds

### AC-034 (FR-031; US3-AS5) A deactivated acting user is refused by the earlier reading use cases

- Given the item's administrator
- And the registered user `bad-X034R<n>@example.com`
- And `bad-X034R<n>@example.com` has a daily goal on `ReadingX034R<n>` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-20
- And `bad-X034R<n>@example.com` was deactivated with the reason "Misuse X034R<n>"
- When `bad-X034R<n>@example.com` <action>
- Then the result is "This account is deactivated."

Examples:

| n | action |
|---|---|
| 01 | lists the goals |
| 02 | reads the history of the goal from 2026-11-18 to 2026-11-20 |
| 03 | lists the custom habits |
| 04 | reads the participation of `bad-X034R04@example.com` |
| 05 | browses the catalog with the goal information |
| 06 | browses only the tracked catalog habits |
| 07 | reads the details of `ReadingX034R07` with the goal information |

### AC-035 (FR-031; US3-AS5) A deactivated acting user is refused by the earlier changing use cases, and nothing changes

- Given the item's administrator
- And the registered user `bad-X035R<n>@example.com`
- And `bad-X035R<n>@example.com` has a daily goal on `ReadingX035R<n>` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-20
- And `bad-X035R<n>@example.com` was deactivated with the reason "Misuse X035R<n>"
- When `bad-X035R<n>@example.com` <action>
- Then the result is "This account is deactivated."
- And at 2026-11-30T12:30:00Z the item's administrator reactivates `bad-X035R<n>@example.com`, which gives "Account reactivated."
- And at 2026-11-30T12:30:00Z <check>

Examples:

| n | action | check |
|---|---|---|
| 01 | records `Yes` for 2026-11-28 | `bad-X035R01@example.com` reads the history of the goal from 2026-11-28 to 2026-11-28: 2026-11-28 has no record |
| 02 | creates the custom habit `TeaX035R02` with the category Other, the intent Build, the icon `book-open` and no description | `bad-X035R02@example.com` lists the custom habits: the list does not contain `TeaX035R02` |
| 03 | sends feedback with the topic "Other" and the message "Too late X035R03" | the item's administrator lists feedback with the filter All: it does not list the item from `bad-X035R03@example.com` |
| 04 | takes part as "LateX035R04" | `bad-X035R04@example.com` reads the participation: "not taking part" and no public display name |

### AC-036 (FR-002; FR-031) The deactivated refusal comes right after the signed-in check

- Given the registered user `bad-X036@example.com`
- And the item's administrator
- And `bad-X036@example.com` was deactivated with the reason "Misuse X036"
- When `bad-X036@example.com` sends feedback with no topic and the message ""
- Then the result is "This account is deactivated."

### AC-037 (FR-021; FR-024; FR-026; US3-AS6) Reactivating restores the account with all its data unchanged

- Given the registered user `olena-X037@example.com` in `Europe/Kyiv` with the name "Olena X037"
- And the item's administrator
- And the custom habit `Cold showerX037` of `olena-X037@example.com`
- And `olena-X037@example.com` suggested `Cold showerX037` with the message "Try it. X037"
- And `olena-X037@example.com` has a daily goal on `ReadingX037` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-20
- And at 2026-11-28T09:00:00Z `olena-X037@example.com` saves the note "Knee hurts X037" for 2026-11-20
- And `olena-X037@example.com` takes part as "OlenaX037"
- And at 2026-11-29T09:00:00Z `olena-X037@example.com` sent feedback "Other" / "Before deactivation X037"
- And `olena-X037@example.com` was deactivated with the reason "Misuse X037"
- When the item's administrator reactivates `olena-X037@example.com`
- Then the result is "Account reactivated."
- And `olena-X037@example.com` signs in with `walking42`: sign-in succeeds
- And `olena-X037@example.com` reads the history of the goal from 2026-11-18 to 2026-11-20: each date has the record `Yes`, and 2026-11-20 has the note "Knee hurts X037"
- And `olena-X037@example.com` lists the custom habits: the list contains `Cold showerX037`
- And `olena-X037@example.com` reads the participation: "taking part" with the public display name "OlenaX037"
- And `olena-X037@example.com` reads the account name: "Olena X037"
- And `olena-X037@example.com` reads the time zone: `Europe/Kyiv`
- And the item's administrator lists the suggestion queue: it lists `Cold showerX037` with the message "Try it. X037"
- And the item's administrator lists feedback: it lists the item from `olena-X037@example.com` with the message "Before deactivation X037"
- And the item's administrator lists accounts: the account row of `olena-X037@example.com` gives the state "Active", no deactivation date, no reason, the public display name "OlenaX037" and the community state "Taking part"

### AC-038 (FR-023; FR-025; US3-AS7) The reason must have 1 to 500 characters after trimming

- Given the registered user `bad-X038R<n>@example.com`
- And the item's administrator
- When the item's administrator deactivates `bad-X038R<n>@example.com` with the reason <reason>
- Then the result is <result>
- And the item's administrator lists accounts: the account row of `bad-X038R<n>@example.com` gives <row>

Examples:

| n | reason | result | row |
|---|---|---|---|
| 01 | "" | "Enter a reason." | the state "Active" |
| 02 | "   " | "Enter a reason." | the state "Active" |
| 03 | `a`×500 | "Account deactivated." | the state "Deactivated" and the reason `a`×500 |
| 04 | two spaces, `a`×500, two spaces | "Account deactivated." | the state "Deactivated" and the reason `a`×500 |
| 05 | `a`×501 | "The reason can have at most 500 characters." | the state "Active" |

### AC-039 (FR-025; US3-AS8) Deactivating a deactivated account or reactivating an active one changes nothing

- Given the registered user `bad-X039R<n>@example.com`
- And the item's administrator
- And <before>
- When the item's administrator <action>
- Then the result is <result>
- And the item's administrator lists accounts: the account row of `bad-X039R<n>@example.com` gives <row>

Examples:

| n | before | action | result | row |
|---|---|---|---|---|
| 01 | `bad-X039R01@example.com` was deactivated with the reason "First reason X039R01" | deactivates `bad-X039R01@example.com` with the reason "Second reason X039R01" | "This account is already deactivated." | the state "Deactivated", the deactivation date `2026-11-30` and the reason "First reason X039R01" |
| 02 | nothing else happened | reactivates `bad-X039R02@example.com` | "This account is already active." | the state "Active" |

### AC-040 (FR-025; US3-AS9) An administrator account cannot be deactivated

- Given the administrator `adm-X040R<n>@example.com`
- And the item's administrator
- When the item's administrator <action>
- Then the result is <result>
- And `adm-X040R<n>@example.com` signs in with `admin2026`: sign-in succeeds

Examples:

| n | action | result |
|---|---|---|
| 01 | deactivates `adm-X040R01@example.com` with the reason "Lock out X040R01" | "Administrator accounts cannot be deactivated." |
| 02 | reactivates `adm-X040R02@example.com` | "This account is already active." |

### AC-041 (FR-025) The administrator and state checks come before the reason checks

- Given the item's administrator
- And <target>
- When the item's administrator deactivates <account> with the reason ""
- Then the result is <result>

Examples:

| n | target | account | result |
|---|---|---|---|
| 01 | the administrator `adm-X041R01@example.com` | `adm-X041R01@example.com` | "Administrator accounts cannot be deactivated." |
| 02 | the registered user `bad-X041R02@example.com`, who was deactivated with the reason "First X041R02" | `bad-X041R02@example.com` | "This account is already deactivated." |

### AC-042 (FR-020; FR-025; US3-AS10) A registered user cannot manage accounts

- Given the registered users `user-X042R<n>@example.com` and `target-X042R<n>@example.com`
- And the item's administrator
- And <before>
- When `user-X042R<n>@example.com` <action>
- Then the result is "Only administrators can manage accounts."
- And the item's administrator lists accounts: the account row of `target-X042R<n>@example.com` gives the state <state>

Examples:

| n | before | action | state |
|---|---|---|---|
| 01 | nothing else happened | lists accounts | "Active" |
| 02 | nothing else happened | deactivates `target-X042R02@example.com` with the reason "Misuse X042R02" | "Active" |
| 03 | `target-X042R03@example.com` was deactivated with the reason "Misuse X042R03" | reactivates `target-X042R03@example.com` | "Deactivated" |

### AC-043 (FR-020; FR-025; US3-AS10) The anonymous visitor cannot manage accounts

- Given the registered user `target-X043R<n>@example.com`
- And the item's administrator
- And <before>
- When the anonymous visitor <action>
- Then the result is "You are not signed in."
- And the item's administrator lists accounts: the account row of `target-X043R<n>@example.com` gives the state <state>

Examples:

| n | before | action | state |
|---|---|---|---|
| 01 | nothing else happened | lists accounts | "Active" |
| 02 | nothing else happened | deactivates `target-X043R02@example.com` with the reason "Misuse X043R02" | "Active" |
| 03 | `target-X043R03@example.com` was deactivated with the reason "Misuse X043R03" | reactivates `target-X043R03@example.com` | "Deactivated" |

### AC-044 (FR-025; US3-AS10) An unknown account identifier is refused

- Given the item's administrator
- When the item's administrator <action>
- Then the result is "This account does not exist."

Examples:

| n | action |
|---|---|
| 01 | deactivates an unknown account identifier with the reason "Misuse X044R01" |
| 02 | reactivates an unknown account identifier |
| 03 | deactivates an unknown account identifier with the reason "" |
| 04 | deactivates an unknown account identifier with the reason `a`×501 |

### AC-045 (FR-025; FR-031) The signed-in, deactivated and administrator checks come before the unknown account

- Given the registered user `user-X045R<n>@example.com`
- And the item's administrator
- And <before>
- When <actor> deactivates an unknown account identifier with the reason "Misuse X045R<n>"
- Then the result is <result>

Examples:

| n | before | actor | result |
|---|---|---|---|
| 01 | nothing else happened | the anonymous visitor | "You are not signed in." |
| 02 | `user-X045R02@example.com` was deactivated with the reason "Misuse X045R02" | `user-X045R02@example.com` | "This account is deactivated." |
| 03 | nothing else happened | `user-X045R03@example.com` | "Only administrators can manage accounts." |

### AC-046 (FR-020; US3-AS11) Accounts are listed in email order and filtered by state, All by default; the search is trimmed and ignores case

- Given the registered users `acc-a-X046@example.com` and `acc-b-X046@example.com`
- And the item's administrator
- And `acc-a-X046@example.com` was deactivated with the reason "Misuse X046"
- When the item's administrator lists accounts with the filter All
- Then it lists `acc-a-X046@example.com` and `acc-b-X046@example.com`, and `acc-a-X046@example.com` comes before `acc-b-X046@example.com`
- And listing accounts with the filter Active lists `acc-b-X046@example.com` and does not list `acc-a-X046@example.com`
- And listing accounts with the filter Deactivated lists `acc-a-X046@example.com` and does not list `acc-b-X046@example.com`
- And listing accounts with the search "ACC-A-x046" lists `acc-a-X046@example.com` and does not list `acc-b-X046@example.com`
- And listing accounts with the search "  acc-a-X046  " lists `acc-a-X046@example.com` and does not list `acc-b-X046@example.com`
- And listing accounts with no filter and no search lists `acc-a-X046@example.com` and `acc-b-X046@example.com`

### AC-047 (FR-020) A search of only spaces is ignored and the filter alone applies

- Given the registered users `acc-a-X047@example.com` and `acc-b-X047@example.com`
- And the item's administrator
- And `acc-a-X047@example.com` was deactivated with the reason "Misuse X047"
- When the item's administrator lists accounts with the filter Deactivated and the search "   "
- Then it lists `acc-a-X047@example.com`
- And it does not list `acc-b-X047@example.com`

### AC-048 (FR-020; US3-AS13) Administrators are never listed

- Given the administrator `adm-X048@example.com`
- And the item's administrator
- When the item's administrator lists accounts with the filter All and the search "adm-X048"
- Then the list is empty

### AC-049 (FR-021; FR-022; FR-040; US3-AS14) A row gives the public display name and community state, and nothing private

- Given the item's administrator
- And the registered user `anna-X049@example.com` in `Asia/Tokyo` with the name "Anna SecretX049"
- And the custom habit `Cold showerX049` of `anna-X049@example.com`
- And `anna-X049@example.com` has a daily goal on `ReadingX049` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-25
- And at 2026-11-28T09:00:00Z `anna-X049@example.com` saves the note "Knee hurts X049" for 2026-11-20
- And `anna-X049@example.com` takes part as "Anna KX049"
- And the registered user `ben-X049@example.com`
- And the participant "SpammyX049" (`spam-X049@example.com`)
- And `spam-X049@example.com` was deactivated with the reason "Misuse X049"
- When the item's administrator lists accounts
- Then the account row of `anna-X049@example.com` gives exactly its account identifier, the email `anna-X049@example.com`, the registration month `November 2026`, the state "Active", the public display name "Anna KX049" and the community state "Taking part", and nothing else
- And the account row of `ben-X049@example.com` gives the state "Active", no public display name and the community state "Not taking part"
- And the account row of `spam-X049@example.com` gives the state "Deactivated", the public display name "SpammyX049" and no community state
- And no row contains "Anna SecretX049", "Asia/Tokyo", "Cold showerX049", "ReadingX049", "Knee hurts X049", "70%+", "80%" or "8 of 10" (the band and community consistency of `anna-X049@example.com` under the rule of the Community conventions)
- And listing accounts with the search "anna kx049" lists `anna-X049@example.com`
- And listing accounts with the search "spammyx049" lists `spam-X049@example.com`

### AC-050 (FR-020; FR-021) The search on the public display name matches only the names the list shows

- Given the participant "OlekX050" (`olek-X050@example.com`)
- And `olek-X050@example.com` turns participation off
- And the item's administrator
- When the item's administrator lists accounts with the search "OlekX050"
- Then it does not list `olek-X050@example.com`
- And listing accounts with the search "olek-X050" lists `olek-X050@example.com` with no public display name and the community state "Not taking part"

### AC-051 (FR-021; US3-AS15) The registration month is taken in the account's own time zone

- Given at 2026-10-31T12:30:00Z the anonymous visitor registered the email `nz-X051@example.com` with the password `walking42` and the time zone `Pacific/Auckland`, and registration succeeded
- And the administrator `admin-X051@example.com` in `Europe/Kyiv`
- When the item's administrator lists accounts
- Then the account row of `nz-X051@example.com` gives the registration month `November 2026`

At 2026-10-31T12:30:00Z it is 1 November 01:30 in Auckland and 31 October in Kyiv and in UTC.

### AC-052 (FR-021; US3-AS16) The deactivation date is taken in the administrator's time zone

- Given the registered user `bad-X052@example.com`
- And the administrator `admin-X052@example.com` in `Europe/Kyiv`
- And the administrator `admin-utc-X052@example.com`
- And at 2026-12-04T22:30:00Z `bad-X052@example.com` was deactivated with the reason "Misuse X052"
- When at 2026-12-05T08:00:00Z the item's administrator lists accounts
- Then the account row of `bad-X052@example.com` gives the deactivation date `2026-12-05`
- And at 2026-12-05T08:00:00Z `admin-utc-X052@example.com` lists accounts: the account row of `bad-X052@example.com` gives the deactivation date `2026-12-04`

### AC-053 (FR-021; FR-024) Reactivating clears the deactivation date and reason

- Given the registered user `bad-X053@example.com`
- And the item's administrator
- And `bad-X053@example.com` was deactivated with the reason "Misuse X053"
- When the item's administrator reactivates `bad-X053@example.com`
- Then the result is "Account reactivated."
- And listing accounts gives the account row of `bad-X053@example.com` with the state "Active", no deactivation date and no reason

### AC-054 (FR-026) A deactivated account's waiting suggestion and feedback stay with the administrators

- Given the registered user `bad-X054@example.com`
- And the item's administrator
- And the custom habit `Cold showerX054` of `bad-X054@example.com`
- And `bad-X054@example.com` suggested `Cold showerX054` with the message "Try it. X054"
- And at 2026-11-29T09:00:00Z `bad-X054@example.com` sent feedback "Other" / "Before deactivation X054"
- And `bad-X054@example.com` was deactivated with the reason "Misuse X054"
- When the item's administrator lists feedback
- Then it lists the item from `bad-X054@example.com` with the message "Before deactivation X054"
- And the item's administrator lists the suggestion queue: it lists `Cold showerX054` with the message "Try it. X054"

### AC-055 (FR-042) Active accounts work as before while another account is deactivated

- Given the item's administrator
- And the registered users `bad-X055@example.com` and `good-X055@example.com`
- And `good-X055@example.com` has a daily goal on `ReadingX055` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-20
- And `bad-X055@example.com` was deactivated with the reason "Misuse X055"
- When `good-X055@example.com` sends feedback with the topic "Other" and the message "Still working X055"
- Then the result is "Thank you, your feedback was sent."
- And `good-X055@example.com` lists the goals: the list contains the goal on `ReadingX055`

### AC-056 (FR-032; US4-AS1) A deactivated participant leaves the bands and the band summary on the next read

- Given the item's administrator
- And the participant "SpammyX056" (`spam-X056@example.com`) with a daily goal on `ReadingX056` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-25
- And at 2026-11-30T12:00:00Z the anonymous visitor read the bands, which gave "SpammyX056" in "70%+", and the band summary, whose count for "70%+" is C
- When at 2026-11-30T12:00:00Z the item's administrator deactivates `spam-X056@example.com` with the reason "Misuse X056"
- Then the result is "Account deactivated."
- And the bands give "SpammyX056" in no band
- And the band summary's count for "70%+" is C − 1

### AC-057 (FR-032; US4-AS2) A deactivated contributor no longer counts towards a catalog habit's minimum

- Given the item's administrator
- And the participants "AdaX057" (`ada-X057@example.com`), "BenX057" (`ben-X057@example.com`), "CleoX057" (`cleo-X057@example.com`), "DanX057" (`dan-X057@example.com`) and "EvaX057" (`eva-X057@example.com`), each with a daily goal on `YogaX057` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
- And at 2026-11-30T12:00:00Z the anonymous visitor read the performance of `YogaX057`, which gave the band "90%+" and the contributor count 5
- When at 2026-11-30T12:00:00Z the item's administrator deactivates `eva-X057@example.com` with the reason "Misuse X057"
- Then the performance of `YogaX057` gives "Insufficient community data", no band and no contributor count

### AC-058 (FR-033; US4-AS3) A reactivated participant is back in its band, with participation still on

- Given the item's administrator
- And the participant "SpammyX058" (`spam-X058@example.com`) with a daily goal on `ReadingX058` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-25
- And at 2026-11-30T12:00:00Z the anonymous visitor read the band summary, whose count for "70%+" is C
- And at 2026-11-30T12:00:00Z `spam-X058@example.com` was deactivated with the reason "Misuse X058"
- When at 2026-11-30T12:00:00Z the item's administrator reactivates `spam-X058@example.com`
- Then the result is "Account reactivated."
- And the bands give "SpammyX058" in "70%+"
- And the band summary's count for "70%+" is C
- And `spam-X058@example.com` reads the participation: "taking part" with the public display name "SpammyX058"

### AC-059 (FR-034; US4-AS4) A deactivated account's public display name stays reserved

- Given the participant "SpammyX059" (`spam-X059@example.com`)
- And the registered user `other-X059@example.com`
- And the item's administrator
- And `spam-X059@example.com` was deactivated with the reason "Misuse X059"
- When `other-X059@example.com` takes part as "spammyx059"
- Then taking part does not succeed
- And `other-X059@example.com` reads the participation: "not taking part" and no public display name
- And the item's administrator lists accounts: the account row of `spam-X059@example.com` gives the public display name "SpammyX059"

### AC-060 (FR-032) A deactivated participant is in no band even though its participation stays on

- Given the item's administrator
- And the participant "SpammyX060" (`spam-X060@example.com`) with a daily goal on `ReadingX060` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
- When the item's administrator deactivates `spam-X060@example.com` with the reason "Misuse X060"
- Then the bands give "SpammyX060" in no band
- And the item's administrator lists accounts: the account row of `spam-X060@example.com` gives the public display name "SpammyX060" and no community state

### AC-061 (FR-050; US5-AS1) Demo administration loading creates the four demo accounts

- Given the earlier demo tasks run at T
- When demo administration loading runs at T
- Then the results are (`demo19@example.com`, "created"), (`demo20@example.com`, "created"), (`demo21@example.com`, "created") and (`demo22@example.com`, "created")

### AC-062 (FR-021; FR-050; US5-AS1) The demo accounts are listed with their state, month and community state

- Given the earlier demo tasks run at T
- And demo administration loading ran at T
- And the item's administrator
- When the item's administrator lists accounts
- Then the account row of `demo19@example.com` gives the registration month `November 2026`, the state "Deactivated", the deactivation date `2026-12-04`, the reason "Demo: misuse of the community display name.", no public display name and no community state
- And the account rows of `demo20@example.com`, `demo21@example.com` and `demo22@example.com` each give the registration month `November 2026`, the state "Active", no public display name and the community state "Not taking part"

### AC-063 (FR-010; FR-011; FR-050; US5-AS1) The demo feedback is exactly the four items of FR-050

- Given the earlier demo tasks run at T
- And demo administration loading ran at T
- And the item's administrator
- When the item's administrator lists feedback with the filter All
- Then the list gives exactly these entries, in this order:

| date and time | topic | sender email | message | state |
|---|---|---|---|---|
| `2026-12-04 10:00` | "Something does not work" | `demo20@example.com` | "The Record button on Today does nothing on my phone." | "Open" |
| `2026-12-03 10:00` | "Idea for the app" | `demo21@example.com` | "Could the week start on Sunday for me?" | "Open" |
| `2026-12-02 10:00` | "Catalog content" | `demo22@example.com` | "Please add Stretching to the catalog." | "Open" |
| `2026-11-27 10:00` | "Other" | `demo20@example.com` | "Thanks, a calm and clear app." | "Resolved" |

- And reading the item from `demo20@example.com` with the message "Thanks, a calm and clear app." gives the note "No action needed."
- And reading the item from `demo20@example.com` with the message "The Record button on Today does nothing on my phone." gives "no note"

### AC-064 (FR-050; US5-AS2) Running demo administration loading again changes nothing

- Given the earlier demo tasks run at T
- And demo administration loading ran at T
- And the item's administrator
- And the item's administrator reactivated `demo19@example.com`, which gave "Account reactivated."
- And the item's administrator reopened the item from `demo20@example.com` with the message "Thanks, a calm and clear app.", which gave "Feedback reopened."
- When at 2026-12-05T11:00:00Z demo administration loading runs
- Then the results are (`demo19@example.com`, "already exists"), (`demo20@example.com`, "already exists"), (`demo21@example.com`, "already exists") and (`demo22@example.com`, "already exists")
- And the item's administrator lists accounts: the account row of `demo19@example.com` gives the state "Active", no deactivation date and no reason
- And the item's administrator lists feedback with the filter All: the list gives exactly four entries, and the item from `demo20@example.com` with the message "Thanks, a calm and clear app." gives the date and time `2026-11-27 10:00` and the state "Open"

### AC-065 (FR-014; FR-050; US5-AS4) The Open count follows resolving and sending

- Given the earlier demo tasks run at T
- And demo administration loading ran at T
- And the item's administrator
- And the registered user `fb-X065R<n>@example.com`
- And <before>
- When the item's administrator reads the Open count
- Then it is <count>

Examples:

| n | before | count |
|---|---|---|
| 01 | nothing else happened | 3 |
| 02 | the item's administrator resolved the item from `demo21@example.com`, which gave "Feedback resolved." | 2 |
| 03 | the item's administrator resolved the item from `demo21@example.com`, which gave "Feedback resolved.", and then `fb-X065R03@example.com` sent feedback "Other" / "Count check X065R03" | 3 |

### AC-066 (FR-030; FR-050; US5-AS5) The deactivated demo account gets the deactivated notice

- Given the earlier demo tasks run at T
- And demo administration loading ran at T
- When `demo19@example.com` signs in with `example2026`
- Then the result is "This account is deactivated. Contact the administrators."
- And `demo20@example.com` signing in with `example2026` succeeds

### AC-067 (FR-032; FR-050; US5-AS3) The demo administration accounts take no part in the community views

- Given the earlier demo tasks run at T
- And the anonymous visitor read the bands, the band summary and the catalog habit performance list at T, which gave the values B, S and P
- When demo administration loading runs at T
- Then reading the bands at T gives B
- And reading the band summary at T gives S
- And reading the catalog habit performance list at T gives P

### AC-068 (FR-033; US4-AS3) A reactivated contributor counts towards a catalog habit's performance again

- Given the item's administrator
- And the participants "AdaX068" (`ada-X068@example.com`), "BenX068" (`ben-X068@example.com`), "CleoX068" (`cleo-X068@example.com`), "DanX068" (`dan-X068@example.com`) and "EvaX068" (`eva-X068@example.com`), each with a daily goal on `YogaX068` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
- And `eva-X068@example.com` was deactivated with the reason "Misuse X068"
- When the item's administrator reactivates `eva-X068@example.com`
- Then the result is "Account reactivated."
- And the performance of `YogaX068` gives the band "90%+" and the contributor count 5

### AC-069 (FR-026) A deactivated sender's waiting suggestion can still be decided and stays in the history

- Given the item's administrator
- And the registered user `bad-X069@example.com`
- And the custom habit `Cold showerX069` of `bad-X069@example.com`
- And `bad-X069@example.com` suggested `Cold showerX069` with the message "Try it. X069"
- And `bad-X069@example.com` was deactivated with the reason "Misuse X069"
- When the item's administrator rejects the suggestion `Cold showerX069` with the reason "Already in the catalog X069"
- Then rejecting succeeds
- And the item's administrator lists the suggestion queue: it does not list `Cold showerX069`
- And the item's administrator lists the suggestion history: it lists `Cold showerX069` with the reason "Already in the catalog X069"

### AC-070 (FR-026) Administrator creation with a deactivated registered user's email changes nothing

- Given the item's administrator
- And the registered user `bad-X070@example.com`
- And `bad-X070@example.com` was deactivated with the reason "Misuse X070"
- When administrator creation runs with the email `bad-X070@example.com`
- Then the result is "email belongs to a registered user"
- And the item's administrator lists accounts: the account row of `bad-X070@example.com` gives the state "Deactivated" and the reason "Misuse X070"
- And `bad-X070@example.com` signing in with `admin2026` gives "Email or password is not correct."

### AC-071 (FR-050) The active demo administration accounts have the demo time zone and no name, goals or custom habits

- Given the earlier demo tasks run at T
- And demo administration loading ran at T
- When `demo2<n>@example.com` signs in with `example2026`
- Then sign-in succeeds
- And `demo2<n>@example.com` reads the time zone: `Europe/Kyiv`
- And `demo2<n>@example.com` reads the account name: no account name
- And `demo2<n>@example.com` lists the goals: the list is empty
- And `demo2<n>@example.com` lists the custom habits: the list is empty

Examples:

| n |
|---|
| 0 |
| 1 |
| 2 |
