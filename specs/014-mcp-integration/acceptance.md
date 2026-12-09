# Acceptance criteria: Personal AI assistant integration (MCP)

**Feature**: specs/014-mcp-integration · **Tag**: F014 · **Spec**: spec.md

Conventions used by every item:

- **Accounts.** An account is written by a short name in backticks, such as `ana`. "The registered user `x`" means the anonymous visitor registered the account's email with the password `walking42`, with no time zone and no name, and sign-in succeeded; its time zone is the default, `UTC`. "The registered user `x` in `Z`" is the same, but registration gave the time zone `Z`. "The administrator `x`" means administrator creation ran with the account's email and the password `admin2026`, and sign-in succeeded. "An anonymous visitor" is the acting user who is not signed in. "`x` was deactivated at T" means an administrator of the item deactivated `x` at T with the reason "Misuse".
- **Names in the database.** The email of `x` in item AC-NNN is `f14.acNNN.x@example.com`, so it differs from every other item and from the other features' acceptance tests in the same database (ADR 0003). An item with an `Examples:` table runs once per row, each row as its own scenario; the email of `x` in row r (counted from 1) is `f14.acNNN.r<r>.x@example.com`, so rows never share data. "As in AC-NNN" means the same arrangement is made again in this item, under this item's names. Results and assertions name accounts by their short name.
- **Goals.** Unless an item names a catalog habit, every goal is on a custom habit of its owner: "`x` has the goal "G", …" means `x` created the custom habit "G" with the goal's intent (Build), the category Other and the icon `book-open`, then created a goal on it with the own name "G", so the goal is named "G". Only AC-044 uses a catalog habit, and its name carries the item number, so items never share a habit in the database. A count goal is written with its amount and unit (`count 1 session`); a period-based goal's schedule is written as N times per day or per week.
- **Secrets.** A "secret" is the token text returned by generation or regeneration; items name secrets S1, S2 and so on instead of fixed text.
- **Results reads.** "The commitments of X", "the evaluation periods of X" and "the commitments and evaluation periods of X" all name the one results read of FR-014 for the scope X (a goal, an attempt, or the acting user's own goals). It returns commitments for commitment-based goals and evaluation periods for period-based goals, so its range validation, state filter, refusals and not-found results are the same whichever of the three phrasings an item uses.
- **Time.** All instants are UTC; dates are written `2026-03-11`. 2026-02-02 and 2026-03-02 are Mondays. Unless an item gives another instant, a When step happens at 2026-03-11T12:00:00Z (a Wednesday). A Then step, and every And or But step after it, checks the outcome of the item's latest When step; a read in such a step happens at that When step's instant unless it gives its own. The arranging steps of an item run in the time order of their instants, steps with the same instant in written order, so the supplied time never moves backwards; setup that gives no instant (administrator creation, registration, sign-in, creating a custom habit) runs before every other step. Arranging steps without a stated instant happen at these instants, so that each one is allowed by the existing rules (F005, F008, F009):

- a goal starting on a date is created at 08:00:00Z on the day before that date;
- a record "on" a date is made at 20:00:00Z on that date;
- an excusal of a commitment is made at 07:00:00Z on the commitment's date, while it is Due;
- a pause is created at 07:00:00Z on its first day;
- a goal "ended on" a date is ended at 07:00:00Z on that date, which is its ending date; the attempt's last date is the day before;
- a restart whose new attempt starts on a date is made at 07:05:00Z on the previous attempt's ending date.

## Coverage

| Requirement / scenario | AC items | Note |
|---|---|---|
| FR-001 | AC-001, AC-002, AC-003, AC-004 | |
| FR-002 | AC-001, AC-043 | AC-043 uses an account in Europe/Berlin across the 2026-03-29 clock change, where 30 elapsed days and 30 local calendar days differ by one hour. |
| FR-003 | AC-003, AC-005 | |
| FR-004 | AC-002, AC-010, AC-040 | |
| FR-005 | AC-003, AC-005 | |
| FR-006 | AC-004, AC-010, AC-040 | |
| FR-007 | AC-006, AC-007, AC-040, AC-043 | |
| FR-008 | AC-011 | |
| FR-009 | AC-008 | |
| FR-010 | AC-008, AC-009 | |
| FR-011 | AC-012 | |
| FR-012 | AC-014, AC-015, AC-044 | |
| FR-013 | AC-025, AC-037 | |
| FR-014 | AC-016, AC-020, AC-026, AC-032, AC-033, AC-034, AC-045, AC-046 | AC-046 mixes commitments and an evaluation period in one own-goals read. |
| FR-015 | AC-017, AC-032, AC-038, AC-045, AC-046 | AC-045 returns a Failed result; AC-046 filters an evaluation period. |
| FR-016 | AC-022, AC-036 | |
| FR-017 | AC-027, AC-028, AC-034, AC-035, AC-039 | |
| FR-018 | AC-030 | |
| FR-019 | AC-018, AC-026, AC-029 | |
| FR-020 | AC-019 | |
| FR-021 | AC-021, AC-031, AC-041, AC-042 | |
| FR-022 | AC-023 | |
| FR-023 | AC-024, AC-025, AC-037, AC-044 | |
| FR-024 | AC-013 | |
| US1-AS1 | AC-001 | |
| US1-AS2 | AC-002 | |
| US1-AS3 | AC-003 | |
| US1-AS4 | AC-004 | |
| US1-AS5 | AC-006 | |
| US1-AS6 | AC-007 | |
| US1-AS7 | AC-008 | |
| US1-AS8 | AC-009 | |
| US1-AS9 | AC-012 | |
| US1-AS10 | — | Not testable through the API: *(page)* the Profile MCP access section is a Blazor page (HP-015 to HP-017, selective UI tests). |
| US1-AS11 | AC-010, AC-040 | |
| US1-AS12 | — | Not testable through the API: *(host)* a race between concurrent operations is not deterministic through sequential use-case calls; HP-011 is verified by integration tests (HP-020). |
| US1-AS13 | AC-013 | |
| US2-AS1 | AC-014 | |
| US2-AS2 | AC-016 | |
| US2-AS3 | AC-017, AC-038 | |
| US2-AS4 | AC-018 | |
| US2-AS5 | AC-019 | |
| US2-AS6 | AC-021, AC-041 | |
| US2-AS7 | AC-023 | |
| US2-AS8 | AC-020, AC-039 | |
| US2-AS9 | AC-022 | |
| US2-AS10 | AC-015 | |
| US2-AS11 | AC-024 | |
| US3-AS1 | AC-025, AC-037 | |
| US3-AS2 | AC-026 | |
| US3-AS3 | AC-027 | |
| US3-AS4 | AC-028 | |
| US3-AS5 | AC-029 | |
| US3-AS6 | AC-030 | |
| US3-AS7 | AC-031 | |
| US3-AS8 | AC-032 | |
| US3-AS9 | AC-033 | |
| US3-AS10 | AC-034, AC-035 | |
| US3-AS11 | AC-036 | |
| US4-AS1 | — | Not testable through the API: *(host)* the MCP catalog tool calls the existing public catalog use cases unchanged (HP-024); their behaviour is covered by the locked F002 criteria. |
| US4-AS2 | — | Not testable through the API: *(host)* the MCP community tool calls the existing public community use cases unchanged (HP-025); covered by the locked F010 criteria. |
| US4-AS3 | — | Not testable through the API: *(host)* catalog habit performance is the existing public read (HP-025); covered by the locked F010 criteria. |
| US4-AS4 | — | Not testable through the API: *(host)* withdrawal and deactivation on the next public read are existing behaviour (HP-026); covered by the locked F010 criteria. |
| US4-AS5 | — | Not testable through the API: *(host)* the public reads take no acting user, so participation cannot change their result (HP-026). |
| US5-AS1 | — | Not testable through the API: *(host)* a real LM Studio client over Streamable HTTP (HP-001, HP-023). |
| US5-AS2 | — | Not testable through the API: *(host)* real Claude Code and Codex clients (HP-009, HP-023). |
| US5-AS3 | — | Not testable through the API: *(host)* HTTP bearer authentication on each MCP request (HP-002); token validation itself is AC-006 to AC-008 and AC-040. |
| US5-AS4 | — | Not testable through the API: *(host)* the MCP tool list and protocol errors (HP-004, HP-005). |
| US5-AS5 | — | Not testable through the API: *(host)* compares MCP tool output with the Application reads (HP-020, SC-004). |
| US5-AS6 | — | Not testable through the API: *(page)* Profile guidance text (HP-017, HP-018). |

## Acceptance criteria

### AC-001 (FR-001; FR-002; US1-AS1) Generating a token issues a 30-day credential for the acting user

- Given the active registered user `ana` has never generated an MCP access token
- When `ana` generates a token at 2026-03-10T09:00:00Z
- Then the operation succeeds and returns the secret S1
- And validating S1 at 2026-03-10T09:00:00Z returns the account `ana`
- And `ana`'s token status is a valid token issued at 2026-03-10T09:00:00Z that expires at 2026-04-09T09:00:00Z

### AC-002 (FR-001; FR-004; US1-AS2) Token status shows issuance and expiry without the secret

- Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
- When `ana` reads their token status at 2026-03-11T12:00:00Z
- Then the status is a valid token issued at 2026-03-10T09:00:00Z that expires at 2026-04-09T09:00:00Z
- And the status does not contain the secret S1

### AC-003 (FR-001; FR-003; FR-005; US1-AS3) Regenerating returns a new secret once and invalidates the previous token

- Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
- When `ana` regenerates the token at 2026-03-12T10:00:00Z
- Then the operation succeeds and returns a secret S2 that differs from S1
- And validating S2 at 2026-03-12T10:00:00Z returns the account `ana`
- And validating S1 at 2026-03-12T10:00:00Z returns no authenticated identity
- And `ana`'s token status is a valid token issued at 2026-03-12T10:00:00Z that expires at 2026-04-11T10:00:00Z, without S2

### AC-004 (FR-001; FR-006; US1-AS4) Revoking a token stops it authenticating

- Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
- When `ana` revokes the token at 2026-03-11T12:00:00Z
- Then the operation succeeds
- And validating S1 at 2026-03-11T12:00:00Z returns no authenticated identity
- And `ana`'s token status is no valid token

### AC-005 (FR-003; FR-005) Generating again while a token is valid leaves only the newest token valid

- Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
- And `ana` regenerated it at 2026-03-10T10:00:00Z, which returned S2
- When `ana` generates a token at 2026-03-10T11:00:00Z, which returns S3
- Then validating S3 at 2026-03-10T11:00:00Z returns the account `ana`
- And validating S1 at 2026-03-10T11:00:00Z returns no authenticated identity
- And validating S2 at 2026-03-10T11:00:00Z returns no authenticated identity

### AC-006 (FR-007; US1-AS5) A token is valid up to, but not at, its expiration instant

- Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
- When S1 is validated at <instant>
- Then the result is <result>

Examples:

| instant | result |
|---|---|
| 2026-04-09T08:59:59Z | the account `ana` |
| 2026-04-09T09:00:00Z | no authenticated identity |
| 2026-04-09T09:00:01Z | no authenticated identity |

### AC-007 (FR-007; US1-AS6) Missing, malformed and unknown tokens authenticate nobody

- Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
- When the token <token> is validated at 2026-03-11T12:00:00Z
- Then no authenticated identity is returned

Examples:

| token |
|---|
| the empty text "" |
| the text "abc" |
| S1 with its last character replaced by a different character |
| S1 followed by the character "x" |

### AC-008 (FR-009; FR-010; US1-AS7) Deactivation invalidates the token and reactivation does not restore it

- Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
- And the administrator `admin` deactivated `ana` at 2026-03-11T08:00:00Z
- When S1 is validated at 2026-03-11T12:00:00Z
- Then no authenticated identity is returned
- When `admin` reactivates `ana` at 2026-03-12T08:00:00Z
- And S1 is validated at 2026-03-12T09:00:00Z
- Then no authenticated identity is returned
- And `ana`'s token status at 2026-03-12T09:00:00Z is no valid token
- When `ana` generates a token at 2026-03-12T10:00:00Z, which returns S2
- Then validating S2 at 2026-03-12T10:00:00Z returns the account `ana`

### AC-009 (FR-010; US1-AS8) Anonymous visitors, administrators and deactivated users cannot manage tokens

- Given `ben` is an active registered user with a token whose secret is S5, generated at 2026-03-10T09:00:00Z
- And `carl` is a registered user who was deactivated at 2026-03-09T08:00:00Z
- And `admin` is an administrator
- When <actor> requests <operation> at 2026-03-11T12:00:00Z
- Then the request is refused and no secret or token status is returned
- And validating S5 at 2026-03-11T12:00:00Z still returns the account `ben`

Examples:

| actor | operation |
|---|---|
| an anonymous visitor | token generation |
| an anonymous visitor | token status |
| an anonymous visitor | token regeneration |
| an anonymous visitor | token revocation |
| `admin` | token generation |
| `admin` | token status |
| `admin` | token regeneration |
| `admin` | token revocation |
| `carl` | token generation |
| `carl` | token status |
| `carl` | token regeneration |
| `carl` | token revocation |

### AC-010 (FR-004; FR-006; US1-AS11) Status and revocation without a valid token

- Given `ana` has never generated a token
- And `ben` generated a token with secret S5 at 2026-03-10T09:00:00Z
- When `ana` reads their token status at 2026-03-11T12:00:00Z
- Then the status is no valid token
- When `ana` revokes their token at 2026-03-11T12:00:00Z
- And `ana` revokes their token again at 2026-03-11T12:05:00Z
- Then both revocations succeed
- And `ana`'s token status is no valid token
- And validating S5 at 2026-03-11T12:05:00Z still returns the account `ben`

### AC-011 (FR-008) Validation returns the account the token was issued to

- Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
- And `ben` generated a token with secret S5 at 2026-03-10T09:30:00Z
- When S1 and S5 are validated at 2026-03-11T12:00:00Z
- Then S1 returns the account `ana`
- And S5 returns the account `ben`

### AC-012 (FR-011; US1-AS9) Token management affects only the acting user's own token

- Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
- And `ben` generated a token with secret S5 at 2026-03-10T09:30:00Z
- When `ana` regenerates their token at 2026-03-11T12:00:00Z, which returns S2
- And `ana` reads their token status at 2026-03-11T12:00:00Z
- Then the status is a valid token issued at 2026-03-11T12:00:00Z that expires at 2026-04-10T12:00:00Z
- And validating S5 at 2026-03-11T12:00:00Z returns the account `ben`
- And `ben`'s token status is a valid token issued at 2026-03-10T09:30:00Z that expires at 2026-04-09T09:30:00Z
- When `ana` revokes their token at 2026-03-11T12:10:00Z
- Then validating S5 at 2026-03-11T12:10:00Z returns the account `ben`

### AC-013 (FR-024; US1-AS13) A password change revokes the token

- Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
- When `ana` changes their password from `walking42` to `running43` at 2026-03-11T12:00:00Z
- Then validating S1 at 2026-03-11T12:01:00Z returns no authenticated identity
- And `ana`'s token status at 2026-03-11T12:01:00Z is no valid token
- When `ana` generates a token at 2026-03-11T12:02:00Z, which returns S2
- Then validating S2 at 2026-03-11T12:02:00Z returns the account `ana`

### AC-014 (FR-012; US2-AS1) Current goals contain the goals that have not ended, with their schedule, target, progress and report figures

- Given the registered user `fay` has these goals:
  - "Morning yoga", Build, yes/no, commitment-based on Monday, Wednesday and Friday, starting 2026-03-02, recorded done on 2026-03-02 and 2026-03-06, with no record on 2026-03-04, 2026-03-09 or 2026-03-11
  - "Weekly yoga", Build, count 1 session, period-based 3 times per week (Monday-to-Sunday weeks), starting 2026-03-02, with a count of 1 session recorded on each of 2026-03-03, 2026-03-05, 2026-03-07 and 2026-03-10
  - "Flossing", Build, yes/no, commitment-based every day, starting 2026-03-02, ended on 2026-03-09 with the outcome No longer relevant
- When `fay` reads their current goals
- Then exactly the goals "Morning yoga" and "Weekly yoga" are returned
- And "Morning yoga" has the schedule Monday, Wednesday and Friday, the target done, its current commitment on 2026-03-11 in the state Due with no progress, consistency 66% (2 of 3), a current streak of 1 commitment and a longest streak of 1 commitment
- And "Weekly yoga" has the target count 1 session, 3 times per week, its current evaluation period 2026-03-09 to 2026-03-15 in the state Due with a progress of 1 against 3, consistency 100% (1 of 1), a current streak of 1 week and a longest streak of 1 week
- And "Flossing" is not returned

### AC-015 (FR-012; US2-AS10) A future start date or an active pause does not end a goal

- Given the registered user `fay` created the goal "Swimming", Build, yes/no, commitment-based on Tuesday, starting 2026-03-17, at 2026-03-10T08:00:00Z
- And `fay` has the goal "Cycling", Build, yes/no, commitment-based on Saturday, starting 2026-03-02, paused from 2026-03-09 to 2026-03-15
- When `fay` reads their current goals
- Then the goals "Swimming" and "Cycling" are returned

### AC-016 (FR-014; US2-AS2) A goal's results in a range carry their states at the supplied time

- Given `fay`'s goal "Morning yoga" as in AC-014
- When `fay` reads the goal's commitments from 2026-03-02 to 2026-03-13
- Then exactly six results are returned, all of attempt 1, in date order: 2026-03-02 Met (done), 2026-03-04 Missed (no record), 2026-03-06 Met (done), 2026-03-09 Pending (no record), 2026-03-11 Due (no record), 2026-03-13 Upcoming (no record)

### AC-017 (FR-015; US2-AS3) A state filter returns only results in that state

- Given `fay`'s goal "Morning yoga" as in AC-014
- When `fay` reads the goal's commitments from 2026-03-02 to 2026-03-13 with the state filter <state>
- Then exactly the results dated <dates> are returned, each with the state <state>

Examples:

| state | dates |
|---|---|
| Met | 2026-03-02, 2026-03-06 |
| Missed | 2026-03-04 |
| Pending | 2026-03-09 |
| Due | 2026-03-11 |
| Upcoming | 2026-03-13 |
| Failed | none (a successful empty result) |

### AC-018 (FR-019; US2-AS4) A Pending result becomes Missed when its grace period ends

- Given `fay`'s goal "Morning yoga" as in AC-014, with no record on 2026-03-09
- When `fay` reads the goal's commitments from 2026-03-09 to 2026-03-09 at <instant>
- Then the commitment on 2026-03-09 has the state <state>

Examples:

| instant | state |
|---|---|
| 2026-03-11T23:59:59Z | Pending |
| 2026-03-12T00:00:00Z | Missed |

### AC-019 (FR-020; US2-AS5) A user without goals, or a range without results, gets successful empty results

- Given the registered user `lea` has no goals
- And `fay`'s goal "Morning yoga" as in AC-014
- When <user> reads <read>
- Then the result is <result>

Examples:

| user | read | result |
|---|---|---|
| `lea` | their current goals | a successful empty list |
| `lea` | the commitments and evaluation periods of their own goals from 2026-03-02 to 2026-03-13 | a successful empty list |
| `fay` | the commitments of "Morning yoga" from 2026-02-02 to 2026-02-08, before the goal starts | a successful empty list |
| `fay` | the range consistency of "Morning yoga" from 2026-02-02 to 2026-02-08 | N/A |

### AC-020 (FR-014; US2-AS8) A weekly period overlapping the range is returned and evaluated whole

- Given `fay`'s goal "Weekly yoga" as in AC-014
- When `fay` reads the goal's evaluation periods from 2026-03-05 to 2026-03-06
- Then exactly one result is returned: the period from 2026-03-02 to 2026-03-08, with a progress of 3 against a target of 3 and the state Met

### AC-021 (FR-021; US2-AS6) Another user's goal and an unknown goal give the same not-found result

- Given `fay`'s goal "Morning yoga" as in AC-014
- And the registered user `ben` has no goals
- When `ben` reads the commitments of <goal> from 2026-03-02 to 2026-03-13
- Then the result is "This goal does not exist." and contains no goal name, date, state or amount

Examples:

| goal |
|---|
| `fay`'s goal "Morning yoga" |
| a goal identifier that belongs to no goal |

### AC-022 (FR-016; US2-AS9) An invalid range or state filter in a results read is a validation failure

- Given `fay`'s goal "Morning yoga" as in AC-014
- And `hal`'s goal "Running" as in AC-025
- When <user> reads <scope> from <from> to <to> with the state filter <filter>
- Then the result is <result>

Examples:

| user | scope | from | to | filter | result |
|---|---|---|---|---|---|
| `fay` | the commitments of "Morning yoga" | 2026-03-13 | 2026-03-02 | none | the validation failure "Choose a range of 1 to 366 days." |
| `fay` | the commitments of "Morning yoga" | 2026-01-01 | 2027-01-02 | none | the validation failure "Choose a range of 1 to 366 days." |
| `fay` | the commitments of "Morning yoga" | 2026-01-01 | 2027-01-01 | none | a successful result |
| `fay` | the commitments of "Morning yoga" | 2026-03-02 | 2026-03-02 | none | a successful result |
| `fay` | the commitments of "Morning yoga" | 2026-03-02 | 2026-03-13 | Overdue | the validation failure "Choose a valid evaluation state." |
| `fay` | the commitments of their own goals | 2026-03-13 | 2026-03-02 | none | the validation failure "Choose a range of 1 to 366 days." |
| `fay` | the commitments of their own goals | 2026-01-01 | 2027-01-02 | none | the validation failure "Choose a range of 1 to 366 days." |
| `fay` | the commitments of their own goals | 2026-03-02 | 2026-03-13 | Overdue | the validation failure "Choose a valid evaluation state." |
| `hal` | the commitments of attempt 1 of "Running" | 2026-02-13 | 2026-02-02 | none | the validation failure "Choose a range of 1 to 366 days." |
| `hal` | the commitments of attempt 1 of "Running" | 2026-01-01 | 2027-01-02 | none | the validation failure "Choose a range of 1 to 366 days." |
| `hal` | the commitments of attempt 1 of "Running" | 2026-02-02 | 2026-02-13 | Overdue | the validation failure "Choose a valid evaluation state." |

### AC-023 (FR-022; US2-AS7) Personal reads refuse anonymous visitors, administrators and deactivated users

- Given `fay`'s goal "Morning yoga" as in AC-014
- And `hal`'s goal "Running" as in AC-025
- And `carl` is a registered user who has the goal "Rowing", Build, yes/no, commitment-based on Monday, starting 2026-03-02, and who was deactivated at 2026-03-09T08:00:00Z
- And `admin` is an administrator
- When <actor> requests <read>
- Then the request is refused and returns no goal name, date, state, amount or figure

Examples:

| actor | read |
|---|---|
| an anonymous visitor | the current goals |
| an anonymous visitor | the commitments of "Morning yoga" from 2026-03-02 to 2026-03-13 |
| an anonymous visitor | the commitments of attempt 1 of "Running" from 2026-02-02 to 2026-02-13 |
| an anonymous visitor | the commitments of their own goals from 2026-03-02 to 2026-03-13 |
| an anonymous visitor | the range consistency of "Morning yoga" from 2026-03-02 to 2026-03-13 |
| an anonymous visitor | the range consistency of attempt 1 of "Running" from 2026-02-02 to 2026-02-13 |
| an anonymous visitor | the attempts of "Running" |
| an anonymous visitor | the goal history |
| an anonymous visitor | the report of "Morning yoga" |
| an anonymous visitor | the report of attempt 1 of "Running" |
| `admin` | the current goals |
| `admin` | the commitments of "Morning yoga" from 2026-03-02 to 2026-03-13 |
| `admin` | the commitments of attempt 1 of "Running" from 2026-02-02 to 2026-02-13 |
| `admin` | the commitments of their own goals from 2026-03-02 to 2026-03-13 |
| `admin` | the range consistency of "Morning yoga" from 2026-03-02 to 2026-03-13 |
| `admin` | the range consistency of attempt 1 of "Running" from 2026-02-02 to 2026-02-13 |
| `admin` | the attempts of "Running" |
| `admin` | the goal history |
| `admin` | the report of "Morning yoga" |
| `admin` | the report of attempt 1 of "Running" |
| `carl` | the current goals |
| `carl` | the commitments of "Rowing" from 2026-03-02 to 2026-03-13 |
| `carl` | the commitments of attempt 1 of "Rowing" from 2026-03-02 to 2026-03-13 |
| `carl` | the commitments of their own goals from 2026-03-02 to 2026-03-13 |
| `carl` | the range consistency of "Rowing" from 2026-03-02 to 2026-03-13 |
| `carl` | the range consistency of attempt 1 of "Rowing" from 2026-03-02 to 2026-03-13 |
| `carl` | the attempts of "Rowing" |
| `carl` | the goal history |
| `carl` | the report of "Rowing" |
| `carl` | the report of attempt 1 of "Rowing" |

### AC-024 (FR-023; US2-AS11) Personal reads return no notes or reasons

- Given the registered user `gus` has the goal "Push-ups", Build, count 20 push-ups, commitment-based on Monday, Wednesday and Friday, starting 2026-03-02
- And a count of 25 push-ups was recorded on 2026-03-02 with the note "Felt stiff"
- And the commitment on 2026-03-04 was excused with the reason "Doctor visit"
- And a count of 20 push-ups was recorded on 2026-03-06
- And at 2026-03-08T10:00:00Z the goal was paused from 2026-03-09 to 2026-03-13 with the reason "Travel"
- When `gus` reads the goal's commitments from 2026-03-02 to 2026-03-13
- Then the results are 2026-03-02 Met with 25, 2026-03-04 Excused, 2026-03-06 Met with 20, and 2026-03-09, 2026-03-11 and 2026-03-13 Paused
- And none of the following reads contains any of the texts "Felt stiff", "Doctor visit" or "Travel": the goal's commitments from 2026-03-02 to 2026-03-13; the commitments of attempt 1 of "Push-ups" from 2026-03-02 to 2026-03-13; the commitments of `gus`'s own goals from 2026-03-02 to 2026-03-13; the current goals; the report of "Push-ups"; the report of attempt 1 of "Push-ups"; the attempts of "Push-ups"
- When `gus` reads the existing web history of "Push-ups" from 2026-03-02 to 2026-03-13
- Then it still returns the note "Felt stiff" on 2026-03-02 and the excusal reason "Doctor visit" on 2026-03-04
- And the existing pause list of "Push-ups" still returns the reason "Travel"

### AC-025 (FR-013; FR-023; US3-AS1) Goal attempts show each attempt's outcome, dates and own figures, without the ending note

- Given the registered user `hal` has the goal "Running", Build, yes/no, commitment-based on Monday, Wednesday and Friday
- And attempt 1 started on 2026-02-02, was recorded done on 2026-02-02, 2026-02-04, 2026-02-09, 2026-02-11 and 2026-02-13, had no record on 2026-02-06, and was ended on 2026-02-16 with the outcome Abandoned and the ending note "Knee pain"
- And attempt 2 started on 2026-03-02 and was recorded done on 2026-03-02, 2026-03-04 and 2026-03-06
- When `hal` reads the attempts of "Running"
- Then attempt 1 is returned with the start date 2026-02-02, the last date 2026-02-15, the ending date 2026-02-16, the outcome Abandoned and consistency 83% (5 of 6)
- And attempt 2 is returned as the current attempt with the start date 2026-03-02 and consistency 100% (3 of 3)
- And no part of the result contains the text "Knee pain"

### AC-026 (FR-014; FR-019; US3-AS2) An attempt's results use the settings version in effect for each date

- Given the registered user `mia` has the goal "Squats", Build, count 20 squats, commitment-based on Monday, Wednesday and Friday, starting 2026-03-02
- And at 2026-03-08T10:00:00Z `mia` changed the goal's settings to count 30 squats on Tuesday and Thursday, so that the new version is in effect from 2026-03-09
- When `mia` reads the commitments of attempt 1 of "Squats" from 2026-03-02 to 2026-03-13
- Then exactly five commitments are returned, in date order: 2026-03-02 with the target 20, 2026-03-04 with the target 20, 2026-03-06 with the target 20, 2026-03-10 with the target 30, 2026-03-12 with the target 30

### AC-027 (FR-017; US3-AS3) Range consistency counts Met results out of final results

- Given the registered user `ivy`, who is not a community participant, has the goal "Cold shower" (on the custom habit "Cold shower", as every goal here), Build, duration, commitment-based every day with a target of 5 minutes, starting 2026-03-02
- And it has these records: 5 minutes on 2026-03-02, 3 minutes on 2026-03-03, 6 minutes on 2026-03-08 and 5 minutes on 2026-03-09, and no record on 2026-03-04 or 2026-03-10
- And the commitment on 2026-03-05 is excused, and the goal is paused from 2026-03-06 to 2026-03-07
- When `ivy` requests the range consistency of "Cold shower" from <from> to <to>
- Then the result is <consistency>

Examples:

| from | to | consistency |
|---|---|---|
| 2026-03-02 | 2026-03-11 | 50% (2 of 4) |
| 2026-03-02 | 2026-03-03 | 50% (1 of 2) |
| 2026-03-02 | 2026-03-04 | 33% (1 of 3) |
| 2026-03-08 | 2026-03-08 | 100% (1 of 1) |

### AC-028 (FR-017; US3-AS4) Range consistency without final results is N/A

- Given `ivy`'s goal "Cold shower" as in AC-027
- When `ivy` requests the range consistency of "Cold shower" from <from> to <to>
- Then the result is N/A, not 0%

Examples:

| from | to |
|---|---|
| 2026-03-05 | 2026-03-07 |
| 2026-03-09 | 2026-03-11 |

### AC-029 (FR-019; US3-AS5) A correction is reflected on the next read

- Given `ivy`'s goal "Cold shower" as in AC-027
- And the range consistency from 2026-03-02 to 2026-03-03, read at 2026-03-11T12:00:00Z before the correction below, is 50% (1 of 2)
- When `ivy` corrects the record of 2026-03-03 to 5 minutes at 2026-03-11T12:00:00Z
- And `ivy` reads the commitments and the range consistency of "Cold shower" from 2026-03-02 to 2026-03-03 at 2026-03-11T12:00:00Z
- Then the commitment on 2026-03-03 is Met
- And the range consistency is 100% (2 of 2)

### AC-030 (FR-018; US3-AS6) Attempt reports are not merged and streaks carry their unit

- Given `hal`'s goal "Running" as in AC-025
- When `hal` reads the report of attempt 1 of "Running"
- Then it has consistency 83% (5 of 6), a current streak of 3 commitments and a longest streak of 3 commitments
- When `hal` reads the report of "Running"
- Then it covers attempt 2 only, with consistency 100% (3 of 3), a current streak of 3 commitments and a longest streak of 3 commitments

### AC-031 (FR-021; US3-AS7) Attempt reads of another user's goal or a wrong attempt are not found

- Given `hal`'s goal "Running" as in AC-025
- And `hal` has the goal "Rope skipping", Build, yes/no, commitment-based on Tuesday, starting 2026-03-03, with one attempt
- And `fay`'s goal "Morning yoga" as in AC-014
- When <actor> requests <read> of <attempt>
- Then the result is <result> and contains no goal name, date, state or figure

Examples:

| actor | read | attempt | result |
|---|---|---|---|
| `fay` | the commitments from 2026-02-02 to 2026-02-13 | attempt 1 of `hal`'s goal "Running" | "This goal does not exist." |
| `fay` | the range consistency from 2026-02-02 to 2026-02-13 | attempt 1 of `hal`'s goal "Running" | "This goal does not exist." |
| `fay` | the report | attempt 1 of `hal`'s goal "Running" | "This goal does not exist." |
| `hal` | the commitments from 2026-03-02 to 2026-03-13 | attempt 3 of "Running" | "This attempt does not exist." |
| `hal` | the range consistency from 2026-03-02 to 2026-03-13 | attempt 3 of "Running" | "This attempt does not exist." |
| `hal` | the report | attempt 3 of "Running" | "This attempt does not exist." |
| `hal` | the commitments from 2026-03-02 to 2026-03-13 | the attempt identifier of attempt 2 of "Running", given with the goal "Rope skipping" | "This attempt does not exist." |
| `hal` | the report | the attempt identifier of attempt 2 of "Running", given with the goal "Rope skipping" | "This attempt does not exist." |
| `fay` | the report | attempt 2 of "Morning yoga" | "This attempt does not exist." |

### AC-032 (FR-014; FR-015; US3-AS8) The own-goals read covers each goal's latest attempt plus ended attempts' Pending results

- Given the registered user `jon` has these goals, all Build, yes/no and starting 2026-03-02:
  - "Sit-ups", commitment-based on Monday, Wednesday and Friday, not ended, recorded done on 2026-03-02, 2026-03-04 and 2026-03-06, with no record on 2026-03-09 or 2026-03-11
  - "Walking", commitment-based every day; attempt 1 recorded done on each date from 2026-03-02 to 2026-03-08, with no record on 2026-03-09, ended on 2026-03-10 with the outcome Achieved; attempt 2 starts on 2026-03-11
  - "Journaling", commitment-based every day, recorded done on each date from 2026-03-02 to 2026-03-07, with no record on 2026-03-08 or 2026-03-09, ended on 2026-03-10 with the outcome Achieved and the ending note "Habit formed", not restarted
  - "Reading", commitment-based every day, recorded done on each date from 2026-03-02 to 2026-03-07, ended on 2026-03-08 with the outcome No longer relevant and the ending note "Finished the book", not restarted
- When `jon` reads the commitments of their own goals from 2026-03-06 to 2026-03-11
- Then exactly these six results are returned, in any order: "Sit-ups" 2026-03-06 attempt 1 Met; "Sit-ups" 2026-03-09 attempt 1 Pending; "Sit-ups" 2026-03-11 attempt 1 Due; "Walking" 2026-03-09 attempt 1 Pending; "Walking" 2026-03-11 attempt 2 Due; "Journaling" 2026-03-09 attempt 1 Pending
- And no result is returned for "Reading", for "Walking" from 2026-03-06 to 2026-03-08, or for "Journaling" on 2026-03-08
- When `jon` reads the same range with the state filter <state>
- Then exactly the results <results> are returned

Examples:

| state | results |
|---|---|
| Pending | "Sit-ups" 2026-03-09 attempt 1; "Walking" 2026-03-09 attempt 1; "Journaling" 2026-03-09 attempt 1 |
| Met | "Sit-ups" 2026-03-06 attempt 1 |
| Missed | none (a successful empty result) |

### AC-033 (FR-014; US3-AS9) A gap between attempts contains no results

- Given the registered user `kim` has the goal "Stretching", Build, yes/no, commitment-based every day
- And attempt 1 started on 2026-03-02, was recorded done on 2026-03-02, 2026-03-03 and 2026-03-04, and was ended on 2026-03-05 with the outcome Abandoned
- And attempt 2 started on 2026-03-09 and was recorded done on 2026-03-09 and 2026-03-11
- And the supplied time of the reads is 2026-03-14T12:00:00Z
- When `kim` reads the commitments of attempt <attempt> of "Stretching" from 2026-03-02 to 2026-03-11
- Then exactly the results dated <dates> are returned, each identifying attempt <attempt>

Examples:

| attempt | dates |
|---|---|
| 1 | 2026-03-02, 2026-03-03, 2026-03-04 |
| 2 | 2026-03-09, 2026-03-10, 2026-03-11 |

### AC-034 (FR-014; FR-017; US3-AS10) A goal-scoped read covers the latest attempt only

- Given `kim`'s goal "Stretching" as in AC-033, with reads at 2026-03-14T12:00:00Z
- When `kim` reads the commitments of "Stretching" from 2026-03-02 to 2026-03-11
- Then exactly these results are returned, all of attempt 2: 2026-03-09 Met, 2026-03-10 Missed, 2026-03-11 Met
- And the range consistency of "Stretching" from 2026-03-02 to 2026-03-11 is 66% (2 of 3)

### AC-035 (FR-017; US3-AS10) An earlier attempt's range figures are read by attempt

- Given `kim`'s goal "Stretching" as in AC-033, with reads at 2026-03-14T12:00:00Z
- When `kim` requests the range consistency of attempt 1 of "Stretching" from 2026-03-02 to 2026-03-11
- Then the result is 100% (3 of 3)

### AC-036 (FR-016; US3-AS11) An invalid range in a range consistency request is a validation failure

- Given `ivy`'s goal "Cold shower" as in AC-027
- And `hal`'s goal "Running" as in AC-025
- When <user> requests the range consistency of <scope> from <from> to <to>
- Then the result is <result>

Examples:

| user | scope | from | to | result |
|---|---|---|---|---|
| `ivy` | "Cold shower" | 2026-03-11 | 2026-03-02 | the validation failure "Choose a range of 1 to 366 days." |
| `ivy` | "Cold shower" | 2026-01-01 | 2027-01-02 | the validation failure "Choose a range of 1 to 366 days." |
| `ivy` | "Cold shower" | 2026-01-01 | 2027-01-01 | 50% (2 of 4) |
| `hal` | attempt 1 of "Running" | 2026-02-13 | 2026-02-02 | the validation failure "Choose a range of 1 to 366 days." |
| `hal` | attempt 1 of "Running" | 2026-01-01 | 2027-01-02 | the validation failure "Choose a range of 1 to 366 days." |
| `hal` | attempt 1 of "Running" | 2026-01-01 | 2027-01-01 | 83% (5 of 6) |

### AC-037 (FR-013; FR-023; US3-AS1) The goal history lists ended attempts with outcome, dates and figures, without ending notes

- Given `jon`'s goals as in AC-032
- When `jon` reads their goal history
- Then exactly three ended attempts are returned, in this order (the latest ending date first, then by name, then by attempt number, as in F009):
  - "Journaling" attempt 1, ending date 2026-03-10, outcome Achieved, consistency 85% (6 of 7)
  - "Walking" attempt 1, ending date 2026-03-10, outcome Achieved, consistency 100% (7 of 7)
  - "Reading" attempt 1, ending date 2026-03-08, outcome No longer relevant, consistency 100% (6 of 6)
- And "Sit-ups" and "Walking" attempt 2 are not returned
- And no part of the result contains the text "Habit formed" or "Finished the book"

### AC-038 (FR-015; US2-AS3) The Excused and Paused state filters return results in those states

- Given `gus`'s goal "Push-ups" as in AC-024
- When `gus` reads the goal's commitments from 2026-03-02 to 2026-03-13 with the state filter <state>
- Then exactly the results dated <dates> are returned, each with the state <state>

Examples:

| state | dates |
|---|---|
| Excused | 2026-03-04 |
| Paused | 2026-03-09, 2026-03-11, 2026-03-13 |
| Met | 2026-03-02, 2026-03-06 |

### AC-039 (FR-017; US2-AS8) Range consistency treats an overlapping weekly period as a whole

- Given `fay`'s goal "Weekly yoga" as in AC-014
- When `fay` requests the range consistency of "Weekly yoga" from <from> to <to>
- Then the result is <consistency>

Examples:

| from | to | consistency |
|---|---|---|
| 2026-03-05 | 2026-03-06 | 100% (1 of 1) |
| 2026-03-08 | 2026-03-09 | 100% (1 of 1) |
| 2026-03-10 | 2026-03-11 | N/A |

### AC-040 (FR-004; FR-006; FR-007; US1-AS11) After expiry, status is no valid token and revocation still succeeds

- Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
- When `ana` reads their token status at 2026-04-09T09:00:00Z
- Then the status is no valid token
- When `ana` revokes their token at 2026-04-09T09:05:00Z
- Then the revocation succeeds
- And validating S1 at 2026-04-09T09:05:00Z returns no authenticated identity
- And `ana`'s token status is no valid token

### AC-041 (FR-021; US2-AS6) Goal-specific reads of another user's goal give the not-found result

- Given `fay`'s goal "Morning yoga" as in AC-014
- And the registered user `ben` has no goals
- When `ben` requests <read> of `fay`'s goal "Morning yoga"
- Then the result is "This goal does not exist." and contains no goal name, date, state, amount or figure

Examples:

| read |
|---|
| the range consistency from 2026-03-02 to 2026-03-13 |
| the attempts |
| the report |

### AC-042 (FR-021) Reads without a goal identifier return only the acting user's own data

- Given `fay`'s goals as in AC-014, including the ended goal "Flossing"
- And the registered user `ben` has no goals
- When `ben` reads <read>
- Then the result is a successful empty list and contains no goal name, date, state or amount of `fay`'s

Examples:

| read |
|---|
| their current goals |
| their goal history |
| the commitments of their own goals from 2026-03-02 to 2026-03-13 |

### AC-043 (FR-002; FR-007) Expiry counts 30 elapsed days, also across a clock change in the account's time zone

- Given the registered user `ana` in `Europe/Berlin`
- When `ana` generates a token at 2026-03-10T09:00:00Z, which returns S1
- Then `ana`'s token status at 2026-03-10T09:00:00Z shows the expiry 2026-04-09T09:00:00Z
- When S1 is validated at <instant>
- Then the result is <result>

Examples:

| instant | result |
|---|---|
| 2026-04-09T08:00:00Z | the account `ana` |
| 2026-04-09T08:59:59Z | the account `ana` |
| 2026-04-09T09:00:00Z | no authenticated identity |

### AC-044 (FR-012; FR-023) Personal reads return the goal's own name, its habit name and its unit, for catalog and custom habits

- Given at 2026-03-01T07:00:00Z the administrator `admin` created the catalog habit "F14 AC044 Yoga" with the intent Build, the category Other and the icon `book-open`, and published it
- And the registered user `ned` created a goal on the catalog habit "F14 AC044 Yoga" with the own name "Evening flow", Build, yes/no, commitment-based on Monday, Wednesday and Friday, starting 2026-03-02
- And `ned` has the goal "Laps", Build, count 10 laps, commitment-based on Tuesday and Thursday, starting 2026-03-03, with a count of 12 laps recorded on 2026-03-10
- And `ned` created the custom habit "Stretch" with the intent Build, the category Other and the icon `book-open`, and a goal on it with no own name, Build, yes/no, commitment-based on Saturday, starting 2026-03-07
- When `ned` reads their current goals
- Then exactly three goals are returned: the goal with the own name "Evening flow" and the habit name "F14 AC044 Yoga"; the goal with the own name "Laps", the habit name "Laps" and the count unit laps; and the goal on the habit "Stretch", which has no own name
- When `ned` reads the commitments of their own goals from 2026-03-09 to 2026-03-11
- Then the results are "Evening flow" 2026-03-09 Pending, "Laps" 2026-03-10 Pending with 12 laps, and "Evening flow" 2026-03-11 Due, each with its goal's own name and habit name

### AC-045 (FR-014; FR-015) A recorded result below its target is returned as Failed, not as Missed

- Given `ivy`'s goal "Cold shower" as in AC-027
- When `ivy` reads the commitments of "Cold shower" from 2026-03-02 to 2026-03-04
- Then exactly three results are returned, all of attempt 1, in date order: 2026-03-02 Met with 5 minutes, 2026-03-03 Failed with 3 minutes, 2026-03-04 Missed (no record)
- When `ivy` reads the same range with the state filter <state>
- Then exactly the results dated <dates> are returned, each with the state <state>

Examples:

| state | dates |
|---|---|
| Failed | 2026-03-03 |
| Missed | 2026-03-04 |

### AC-046 (FR-014; FR-015) The own-goals read returns commitments and evaluation periods together

- Given `fay`'s goals as in AC-014, including the ended goal "Flossing"
- When `fay` reads the commitments and evaluation periods of their own goals from 2026-03-09 to 2026-03-11
- Then exactly these three results are returned, in any order: "Morning yoga" the commitment on 2026-03-09 attempt 1 Pending; "Morning yoga" the commitment on 2026-03-11 attempt 1 Due; "Weekly yoga" the evaluation period 2026-03-09 to 2026-03-15 attempt 1 Due with a progress of 1 against 3
- And no result is returned for "Flossing"
- When `fay` reads the same range with the state filter <state>
- Then exactly the results <results> are returned

Examples:

| state | results |
|---|---|
| Due | "Morning yoga" the commitment on 2026-03-11; "Weekly yoga" the evaluation period 2026-03-09 to 2026-03-15 |
| Pending | "Morning yoga" the commitment on 2026-03-09 |
| Met | none (a successful empty result) |
