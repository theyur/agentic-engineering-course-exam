@F014
Feature: Personal AI assistant integration (MCP)

  @AC-001 @FR-001 @FR-002 @US1-AS1
  Scenario: Generating a token issues a 30-day credential for the acting user
    Given the active registered user `ana` has never generated an MCP access token
    When `ana` generates a token at 2026-03-10T09:00:00Z
    Then the operation succeeds and returns the secret S1
    And validating S1 at 2026-03-10T09:00:00Z returns the account `ana`
    And `ana`'s token status is a valid token issued at 2026-03-10T09:00:00Z that expires at 2026-04-09T09:00:00Z

  @AC-002 @FR-001 @FR-004 @US1-AS2
  Scenario: Token status shows issuance and expiry without the secret
    Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
    When `ana` reads their token status at 2026-03-11T12:00:00Z
    Then the status is a valid token issued at 2026-03-10T09:00:00Z that expires at 2026-04-09T09:00:00Z
    And the status does not contain the secret S1

  @AC-003 @FR-001 @FR-003 @FR-005 @US1-AS3
  Scenario: Regenerating returns a new secret once and invalidates the previous token
    Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
    When `ana` regenerates the token at 2026-03-12T10:00:00Z
    Then the operation succeeds and returns a secret S2 that differs from S1
    And validating S2 at 2026-03-12T10:00:00Z returns the account `ana`
    And validating S1 at 2026-03-12T10:00:00Z returns no authenticated identity
    And `ana`'s token status is a valid token issued at 2026-03-12T10:00:00Z that expires at 2026-04-11T10:00:00Z, without S2

  @AC-004 @FR-001 @FR-006 @US1-AS4
  Scenario: Revoking a token stops it authenticating
    Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
    When `ana` revokes the token at 2026-03-11T12:00:00Z
    Then the operation succeeds
    And validating S1 at 2026-03-11T12:00:00Z returns no authenticated identity
    And `ana`'s token status is no valid token

  @AC-005 @FR-003 @FR-005
  Scenario: Generating again while a token is valid leaves only the newest token valid
    Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
    And `ana` regenerated it at 2026-03-10T10:00:00Z, which returned S2
    When `ana` generates a token at 2026-03-10T11:00:00Z, which returns S3
    Then validating S3 at 2026-03-10T11:00:00Z returns the account `ana`
    And validating S1 at 2026-03-10T11:00:00Z returns no authenticated identity
    And validating S2 at 2026-03-10T11:00:00Z returns no authenticated identity

  @AC-006 @FR-007 @US1-AS5
  Scenario Outline: A token is valid up to, but not at, its expiration instant
    Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
    When S1 is validated at <instant>
    Then the result is <result>

    Examples:
      | instant              | result                    |
      | 2026-04-09T08:59:59Z | the account `ana`         |
      | 2026-04-09T09:00:00Z | no authenticated identity |
      | 2026-04-09T09:00:01Z | no authenticated identity |

  @AC-007 @FR-007 @US1-AS6
  Scenario Outline: Missing, malformed and unknown tokens authenticate nobody
    Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
    When the token <token> is validated at 2026-03-11T12:00:00Z
    Then no authenticated identity is returned

    Examples:
      | token                                                        |
      | the empty text ""                                            |
      | the text "abc"                                               |
      | S1 with its last character replaced by a different character |
      | S1 followed by the character "x"                             |

  @AC-008 @FR-009 @FR-010 @US1-AS7
  Scenario: Deactivation invalidates the token and reactivation does not restore it
    Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
    And the administrator `admin` deactivated `ana` at 2026-03-11T08:00:00Z
    When S1 is validated at 2026-03-11T12:00:00Z
    Then no authenticated identity is returned
    When `admin` reactivates `ana` at 2026-03-12T08:00:00Z
    And S1 is validated at 2026-03-12T09:00:00Z
    Then no authenticated identity is returned
    And `ana`'s token status at 2026-03-12T09:00:00Z is no valid token
    When `ana` generates a token at 2026-03-12T10:00:00Z, which returns S2
    Then validating S2 at 2026-03-12T10:00:00Z returns the account `ana`

  @AC-009 @FR-010 @US1-AS8
  Scenario Outline: Anonymous visitors, administrators and deactivated users cannot manage tokens
    Given `ben` is an active registered user with a token whose secret is S5, generated at 2026-03-10T09:00:00Z
    And `carl` is a registered user who was deactivated at 2026-03-09T08:00:00Z
    And `admin` is an administrator
    When <actor> requests <operation> at 2026-03-11T12:00:00Z
    Then the request is refused and no secret or token status is returned
    And validating S5 at 2026-03-11T12:00:00Z still returns the account `ben`

    Examples:
      | actor                | operation           |
      | an anonymous visitor | token generation    |
      | an anonymous visitor | token status        |
      | an anonymous visitor | token regeneration  |
      | an anonymous visitor | token revocation    |
      | `admin`              | token generation    |
      | `admin`              | token status        |
      | `admin`              | token regeneration  |
      | `admin`              | token revocation    |
      | `carl`               | token generation    |
      | `carl`               | token status        |
      | `carl`               | token regeneration  |
      | `carl`               | token revocation    |

  @AC-010 @FR-004 @FR-006 @US1-AS11
  Scenario: Status and revocation without a valid token
    Given `ana` has never generated a token
    And `ben` generated a token with secret S5 at 2026-03-10T09:00:00Z
    When `ana` reads their token status at 2026-03-11T12:00:00Z
    Then the status is no valid token
    When `ana` revokes their token at 2026-03-11T12:00:00Z
    And `ana` revokes their token again at 2026-03-11T12:05:00Z
    Then both revocations succeed
    And `ana`'s token status is no valid token
    And validating S5 at 2026-03-11T12:05:00Z still returns the account `ben`

  @AC-011 @FR-008
  Scenario: Validation returns the account the token was issued to
    Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
    And `ben` generated a token with secret S5 at 2026-03-10T09:30:00Z
    When S1 and S5 are validated at 2026-03-11T12:00:00Z
    Then S1 returns the account `ana`
    And S5 returns the account `ben`

  @AC-012 @FR-011 @US1-AS9
  Scenario: Token management affects only the acting user's own token
    Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
    And `ben` generated a token with secret S5 at 2026-03-10T09:30:00Z
    When `ana` regenerates their token at 2026-03-11T12:00:00Z, which returns S2
    And `ana` reads their token status at 2026-03-11T12:00:00Z
    Then the status is a valid token issued at 2026-03-11T12:00:00Z that expires at 2026-04-10T12:00:00Z
    And validating S5 at 2026-03-11T12:00:00Z returns the account `ben`
    And `ben`'s token status is a valid token issued at 2026-03-10T09:30:00Z that expires at 2026-04-09T09:30:00Z
    When `ana` revokes their token at 2026-03-11T12:10:00Z
    Then validating S5 at 2026-03-11T12:10:00Z returns the account `ben`

  @AC-013 @FR-024 @US1-AS13
  Scenario: A password change revokes the token
    Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
    When `ana` changes their password from `walking42` to `running43` at 2026-03-11T12:00:00Z
    Then validating S1 at 2026-03-11T12:01:00Z returns no authenticated identity
    And `ana`'s token status at 2026-03-11T12:01:00Z is no valid token
    When `ana` generates a token at 2026-03-11T12:02:00Z, which returns S2
    Then validating S2 at 2026-03-11T12:02:00Z returns the account `ana`

  @AC-014 @FR-012 @US2-AS1
  Scenario: Current goals contain the goals that have not ended, with their schedule, target, progress and report figures
    Given the registered user `fay` has these goals:
      | goal                                                                                                                                                                                                  |
      | "Morning yoga", Build, yes/no, commitment-based on Monday, Wednesday and Friday, starting 2026-03-02, recorded done on 2026-03-02 and 2026-03-06, with no record on 2026-03-04, 2026-03-09 or 2026-03-11 |
      | "Weekly yoga", Build, count 1 session, period-based 3 times per week (Monday-to-Sunday weeks), starting 2026-03-02, with a count of 1 session recorded on each of 2026-03-03, 2026-03-05, 2026-03-07 and 2026-03-10 |
      | "Flossing", Build, yes/no, commitment-based every day, starting 2026-03-02, ended on 2026-03-09 with the outcome No longer relevant                                                                    |
    When `fay` reads their current goals
    Then exactly the goals "Morning yoga" and "Weekly yoga" are returned
    And "Morning yoga" has the schedule Monday, Wednesday and Friday, the target done, its current commitment on 2026-03-11 in the state Due with no progress, consistency 66% (2 of 3), a current streak of 1 commitment and a longest streak of 1 commitment
    And "Weekly yoga" has the target count 1 session, 3 times per week, its current evaluation period 2026-03-09 to 2026-03-15 in the state Due with a progress of 1 against 3, consistency 100% (1 of 1), a current streak of 1 week and a longest streak of 1 week
    And "Flossing" is not returned

  @AC-015 @FR-012 @US2-AS10
  Scenario: A future start date or an active pause does not end a goal
    Given the registered user `fay` created the goal "Swimming", Build, yes/no, commitment-based on Tuesday, starting 2026-03-17, at 2026-03-10T08:00:00Z
    And `fay` has the goal "Cycling", Build, yes/no, commitment-based on Saturday, starting 2026-03-02, paused from 2026-03-09 to 2026-03-15
    When `fay` reads their current goals
    Then the goals "Swimming" and "Cycling" are returned

  @AC-016 @FR-014 @US2-AS2
  Scenario: A goal's results in a range carry their states at the supplied time
    Given `fay`'s goal "Morning yoga" as in AC-014
    When `fay` reads the goal's commitments from 2026-03-02 to 2026-03-13
    Then exactly six results are returned, all of attempt 1, in date order: 2026-03-02 Met (done), 2026-03-04 Missed (no record), 2026-03-06 Met (done), 2026-03-09 Pending (no record), 2026-03-11 Due (no record), 2026-03-13 Upcoming (no record)

  @AC-017 @FR-015 @US2-AS3
  Scenario Outline: A state filter returns only results in that state
    Given `fay`'s goal "Morning yoga" as in AC-014
    When `fay` reads the goal's commitments from 2026-03-02 to 2026-03-13 with the state filter <state>
    Then exactly the results dated <dates> are returned, each with the state <state>

    Examples:
      | state    | dates                            |
      | Met      | 2026-03-02, 2026-03-06           |
      | Missed   | 2026-03-04                       |
      | Pending  | 2026-03-09                       |
      | Due      | 2026-03-11                       |
      | Upcoming | 2026-03-13                       |
      | Failed   | none (a successful empty result) |

  @AC-018 @FR-019 @US2-AS4
  Scenario Outline: A Pending result becomes Missed when its grace period ends
    Given `fay`'s goal "Morning yoga" as in AC-014, with no record on 2026-03-09
    When `fay` reads the goal's commitments from 2026-03-09 to 2026-03-09 at <instant>
    Then the commitment on 2026-03-09 has the state <state>

    Examples:
      | instant              | state   |
      | 2026-03-11T23:59:59Z | Pending |
      | 2026-03-12T00:00:00Z | Missed  |

  @AC-019 @FR-020 @US2-AS5
  Scenario Outline: A user without goals, or a range without results, gets successful empty results
    Given the registered user `lea` has no goals
    And `fay`'s goal "Morning yoga" as in AC-014
    When <user> reads <read>
    Then the result is <result>

    Examples:
      | user  | read                                                                                    | result                  |
      | `lea` | their current goals                                                                     | a successful empty list |
      | `lea` | the commitments and evaluation periods of their own goals from 2026-03-02 to 2026-03-13 | a successful empty list |
      | `fay` | the commitments of "Morning yoga" from 2026-02-02 to 2026-02-08, before the goal starts | a successful empty list |
      | `fay` | the range consistency of "Morning yoga" from 2026-02-02 to 2026-02-08                   | N/A                     |

  @AC-020 @FR-014 @US2-AS8
  Scenario: A weekly period overlapping the range is returned and evaluated whole
    Given `fay`'s goal "Weekly yoga" as in AC-014
    When `fay` reads the goal's evaluation periods from 2026-03-05 to 2026-03-06
    Then exactly one result is returned: the period from 2026-03-02 to 2026-03-08, with a progress of 3 against a target of 3 and the state Met

  @AC-021 @FR-021 @US2-AS6
  Scenario Outline: Another user's goal and an unknown goal give the same not-found result
    Given `fay`'s goal "Morning yoga" as in AC-014
    And the registered user `ben` has no goals
    When `ben` reads the commitments of <goal> from 2026-03-02 to 2026-03-13
    Then the result is "This goal does not exist." and contains no goal name, date, state or amount

    Examples:
      | goal                                      |
      | `fay`'s goal "Morning yoga"               |
      | a goal identifier that belongs to no goal |

  @AC-022 @FR-016 @US2-AS9
  Scenario Outline: An invalid range or state filter in a results read is a validation failure
    Given `fay`'s goal "Morning yoga" as in AC-014
    And `hal`'s goal "Running" as in AC-025
    When <user> reads <scope> from <from> to <to> with the state filter <filter>
    Then the result is <result>

    Examples:
      | user  | scope                                     | from       | to         | filter  | result                                                    |
      | `fay` | the commitments of "Morning yoga"         | 2026-03-13 | 2026-03-02 | none    | the validation failure "Choose a range of 1 to 366 days." |
      | `fay` | the commitments of "Morning yoga"         | 2026-01-01 | 2027-01-02 | none    | the validation failure "Choose a range of 1 to 366 days." |
      | `fay` | the commitments of "Morning yoga"         | 2026-01-01 | 2027-01-01 | none    | a successful result                                       |
      | `fay` | the commitments of "Morning yoga"         | 2026-03-02 | 2026-03-02 | none    | a successful result                                       |
      | `fay` | the commitments of "Morning yoga"         | 2026-03-02 | 2026-03-13 | Overdue | the validation failure "Choose a valid evaluation state." |
      | `fay` | the commitments of their own goals        | 2026-03-13 | 2026-03-02 | none    | the validation failure "Choose a range of 1 to 366 days." |
      | `fay` | the commitments of their own goals        | 2026-01-01 | 2027-01-02 | none    | the validation failure "Choose a range of 1 to 366 days." |
      | `fay` | the commitments of their own goals        | 2026-03-02 | 2026-03-13 | Overdue | the validation failure "Choose a valid evaluation state." |
      | `hal` | the commitments of attempt 1 of "Running" | 2026-02-13 | 2026-02-02 | none    | the validation failure "Choose a range of 1 to 366 days." |
      | `hal` | the commitments of attempt 1 of "Running" | 2026-01-01 | 2027-01-02 | none    | the validation failure "Choose a range of 1 to 366 days." |
      | `hal` | the commitments of attempt 1 of "Running" | 2026-02-02 | 2026-02-13 | Overdue | the validation failure "Choose a valid evaluation state." |

  @AC-023 @FR-022 @US2-AS7
  Scenario Outline: Personal reads refuse anonymous visitors, administrators and deactivated users
    Given `fay`'s goal "Morning yoga" as in AC-014
    And `hal`'s goal "Running" as in AC-025
    And `carl` is a registered user who has the goal "Rowing", Build, yes/no, commitment-based on Monday, starting 2026-03-02, and who was deactivated at 2026-03-09T08:00:00Z
    And `admin` is an administrator
    When <actor> requests <read>
    Then the request is refused and returns no goal name, date, state, amount or figure

    Examples:
      | actor                | read                                                                           |
      | an anonymous visitor | the current goals                                                              |
      | an anonymous visitor | the commitments of "Morning yoga" from 2026-03-02 to 2026-03-13                |
      | an anonymous visitor | the commitments of attempt 1 of "Running" from 2026-02-02 to 2026-02-13        |
      | an anonymous visitor | the commitments of their own goals from 2026-03-02 to 2026-03-13               |
      | an anonymous visitor | the range consistency of "Morning yoga" from 2026-03-02 to 2026-03-13          |
      | an anonymous visitor | the range consistency of attempt 1 of "Running" from 2026-02-02 to 2026-02-13  |
      | an anonymous visitor | the attempts of "Running"                                                      |
      | an anonymous visitor | the goal history                                                               |
      | an anonymous visitor | the report of "Morning yoga"                                                   |
      | an anonymous visitor | the report of attempt 1 of "Running"                                           |
      | `admin`              | the current goals                                                              |
      | `admin`              | the commitments of "Morning yoga" from 2026-03-02 to 2026-03-13                |
      | `admin`              | the commitments of attempt 1 of "Running" from 2026-02-02 to 2026-02-13        |
      | `admin`              | the commitments of their own goals from 2026-03-02 to 2026-03-13               |
      | `admin`              | the range consistency of "Morning yoga" from 2026-03-02 to 2026-03-13          |
      | `admin`              | the range consistency of attempt 1 of "Running" from 2026-02-02 to 2026-02-13  |
      | `admin`              | the attempts of "Running"                                                      |
      | `admin`              | the goal history                                                               |
      | `admin`              | the report of "Morning yoga"                                                   |
      | `admin`              | the report of attempt 1 of "Running"                                           |
      | `carl`               | the current goals                                                              |
      | `carl`               | the commitments of "Rowing" from 2026-03-02 to 2026-03-13                      |
      | `carl`               | the commitments of attempt 1 of "Rowing" from 2026-03-02 to 2026-03-13         |
      | `carl`               | the commitments of their own goals from 2026-03-02 to 2026-03-13               |
      | `carl`               | the range consistency of "Rowing" from 2026-03-02 to 2026-03-13                |
      | `carl`               | the range consistency of attempt 1 of "Rowing" from 2026-03-02 to 2026-03-13   |
      | `carl`               | the attempts of "Rowing"                                                       |
      | `carl`               | the goal history                                                               |
      | `carl`               | the report of "Rowing"                                                         |
      | `carl`               | the report of attempt 1 of "Rowing"                                            |

  @AC-024 @FR-023 @US2-AS11
  Scenario: Personal reads return no notes or reasons
    Given the registered user `gus` has the goal "Push-ups", Build, count 20 push-ups, commitment-based on Monday, Wednesday and Friday, starting 2026-03-02
    And a count of 25 push-ups was recorded on 2026-03-02 with the note "Felt stiff"
    And the commitment on 2026-03-04 was excused with the reason "Doctor visit"
    And a count of 20 push-ups was recorded on 2026-03-06
    And at 2026-03-08T10:00:00Z the goal was paused from 2026-03-09 to 2026-03-13 with the reason "Travel"
    When `gus` reads the goal's commitments from 2026-03-02 to 2026-03-13
    Then the results are 2026-03-02 Met with 25, 2026-03-04 Excused, 2026-03-06 Met with 20, and 2026-03-09, 2026-03-11 and 2026-03-13 Paused
    And none of the following reads contains any of the texts "Felt stiff", "Doctor visit" or "Travel": the goal's commitments from 2026-03-02 to 2026-03-13; the commitments of attempt 1 of "Push-ups" from 2026-03-02 to 2026-03-13; the commitments of `gus`'s own goals from 2026-03-02 to 2026-03-13; the current goals; the report of "Push-ups"; the report of attempt 1 of "Push-ups"; the attempts of "Push-ups"
    When `gus` reads the existing web history of "Push-ups" from 2026-03-02 to 2026-03-13
    Then it still returns the note "Felt stiff" on 2026-03-02 and the excusal reason "Doctor visit" on 2026-03-04
    And the existing pause list of "Push-ups" still returns the reason "Travel"

  @AC-025 @FR-013 @FR-023 @US3-AS1
  Scenario: Goal attempts show each attempt's outcome, dates and own figures, without the ending note
    Given the registered user `hal` has the goal "Running", Build, yes/no, commitment-based on Monday, Wednesday and Friday
    And attempt 1 started on 2026-02-02, was recorded done on 2026-02-02, 2026-02-04, 2026-02-09, 2026-02-11 and 2026-02-13, had no record on 2026-02-06, and was ended on 2026-02-16 with the outcome Abandoned and the ending note "Knee pain"
    And attempt 2 started on 2026-03-02 and was recorded done on 2026-03-02, 2026-03-04 and 2026-03-06
    When `hal` reads the attempts of "Running"
    Then attempt 1 is returned with the start date 2026-02-02, the last date 2026-02-15, the ending date 2026-02-16, the outcome Abandoned and consistency 83% (5 of 6)
    And attempt 2 is returned as the current attempt with the start date 2026-03-02 and consistency 100% (3 of 3)
    And no part of the result contains the text "Knee pain"

  @AC-026 @FR-014 @FR-019 @US3-AS2
  Scenario: An attempt's results use the settings version in effect for each date
    Given the registered user `mia` has the goal "Squats", Build, count 20 squats, commitment-based on Monday, Wednesday and Friday, starting 2026-03-02
    And at 2026-03-08T10:00:00Z `mia` changed the goal's settings to count 30 squats on Tuesday and Thursday, so that the new version is in effect from 2026-03-09
    When `mia` reads the commitments of attempt 1 of "Squats" from 2026-03-02 to 2026-03-13
    Then exactly five commitments are returned, in date order: 2026-03-02 with the target 20, 2026-03-04 with the target 20, 2026-03-06 with the target 20, 2026-03-10 with the target 30, 2026-03-12 with the target 30

  @AC-027 @FR-017 @US3-AS3
  Scenario Outline: Range consistency counts Met results out of final results
    Given the registered user `ivy`, who is not a community participant, has the goal "Cold shower" (on the custom habit "Cold shower", as every goal here), Build, duration, commitment-based every day with a target of 5 minutes, starting 2026-03-02
    And it has these records: 5 minutes on 2026-03-02, 3 minutes on 2026-03-03, 6 minutes on 2026-03-08 and 5 minutes on 2026-03-09, and no record on 2026-03-04 or 2026-03-10
    And the commitment on 2026-03-05 is excused, and the goal is paused from 2026-03-06 to 2026-03-07
    When `ivy` requests the range consistency of "Cold shower" from <from> to <to>
    Then the result is <consistency>

    Examples:
      | from       | to         | consistency   |
      | 2026-03-02 | 2026-03-11 | 50% (2 of 4)  |
      | 2026-03-02 | 2026-03-03 | 50% (1 of 2)  |
      | 2026-03-02 | 2026-03-04 | 33% (1 of 3)  |
      | 2026-03-08 | 2026-03-08 | 100% (1 of 1) |

  @AC-028 @FR-017 @US3-AS4
  Scenario Outline: Range consistency without final results is N/A
    Given `ivy`'s goal "Cold shower" as in AC-027
    When `ivy` requests the range consistency of "Cold shower" from <from> to <to>
    Then the result is N/A, not 0%

    Examples:
      | from       | to         |
      | 2026-03-05 | 2026-03-07 |
      | 2026-03-09 | 2026-03-11 |

  @AC-029 @FR-019 @US3-AS5
  Scenario: A correction is reflected on the next read
    Given `ivy`'s goal "Cold shower" as in AC-027
    And the range consistency from 2026-03-02 to 2026-03-03, read at 2026-03-11T12:00:00Z before the correction below, is 50% (1 of 2)
    When `ivy` corrects the record of 2026-03-03 to 5 minutes at 2026-03-11T12:00:00Z
    And `ivy` reads the commitments and the range consistency of "Cold shower" from 2026-03-02 to 2026-03-03 at 2026-03-11T12:00:00Z
    Then the commitment on 2026-03-03 is Met
    And the range consistency is 100% (2 of 2)

  @AC-030 @FR-018 @US3-AS6
  Scenario: Attempt reports are not merged and streaks carry their unit
    Given `hal`'s goal "Running" as in AC-025
    When `hal` reads the report of attempt 1 of "Running"
    Then it has consistency 83% (5 of 6), a current streak of 3 commitments and a longest streak of 3 commitments
    When `hal` reads the report of "Running"
    Then it covers attempt 2 only, with consistency 100% (3 of 3), a current streak of 3 commitments and a longest streak of 3 commitments

  @AC-031 @FR-021 @US3-AS7
  Scenario Outline: Attempt reads of another user's goal or a wrong attempt are not found
    Given `hal`'s goal "Running" as in AC-025
    And `hal` has the goal "Rope skipping", Build, yes/no, commitment-based on Tuesday, starting 2026-03-03, with one attempt
    And `fay`'s goal "Morning yoga" as in AC-014
    When <actor> requests <read> of <attempt>
    Then the result is <result> and contains no goal name, date, state or figure

    Examples:
      | actor | read                                                | attempt                                                                              | result                         |
      | `fay` | the commitments from 2026-02-02 to 2026-02-13       | attempt 1 of `hal`'s goal "Running"                                                  | "This goal does not exist."    |
      | `fay` | the range consistency from 2026-02-02 to 2026-02-13 | attempt 1 of `hal`'s goal "Running"                                                  | "This goal does not exist."    |
      | `fay` | the report                                          | attempt 1 of `hal`'s goal "Running"                                                  | "This goal does not exist."    |
      | `hal` | the commitments from 2026-03-02 to 2026-03-13       | attempt 3 of "Running"                                                               | "This attempt does not exist." |
      | `hal` | the range consistency from 2026-03-02 to 2026-03-13 | attempt 3 of "Running"                                                               | "This attempt does not exist." |
      | `hal` | the report                                          | attempt 3 of "Running"                                                               | "This attempt does not exist." |
      | `hal` | the commitments from 2026-03-02 to 2026-03-13       | the attempt identifier of attempt 2 of "Running", given with the goal "Rope skipping" | "This attempt does not exist." |
      | `hal` | the report                                          | the attempt identifier of attempt 2 of "Running", given with the goal "Rope skipping" | "This attempt does not exist." |
      | `fay` | the report                                          | attempt 2 of "Morning yoga"                                                          | "This attempt does not exist." |

  @AC-032 @FR-014 @FR-015 @US3-AS8
  Scenario Outline: The own-goals read covers each goal's latest attempt plus ended attempts' Pending results
    Given the registered user `jon` has these goals, all Build, yes/no and starting 2026-03-02:
      | goal                                                                                                                                                                                                        |
      | "Sit-ups", commitment-based on Monday, Wednesday and Friday, not ended, recorded done on 2026-03-02, 2026-03-04 and 2026-03-06, with no record on 2026-03-09 or 2026-03-11                                  |
      | "Walking", commitment-based every day; attempt 1 recorded done on each date from 2026-03-02 to 2026-03-08, with no record on 2026-03-09, ended on 2026-03-10 with the outcome Achieved; attempt 2 starts on 2026-03-11 |
      | "Journaling", commitment-based every day, recorded done on each date from 2026-03-02 to 2026-03-07, with no record on 2026-03-08 or 2026-03-09, ended on 2026-03-10 with the outcome Achieved and the ending note "Habit formed", not restarted |
      | "Reading", commitment-based every day, recorded done on each date from 2026-03-02 to 2026-03-07, ended on 2026-03-08 with the outcome No longer relevant and the ending note "Finished the book", not restarted |
    When `jon` reads the commitments of their own goals from 2026-03-06 to 2026-03-11
    Then exactly these six results are returned, in any order: "Sit-ups" 2026-03-06 attempt 1 Met; "Sit-ups" 2026-03-09 attempt 1 Pending; "Sit-ups" 2026-03-11 attempt 1 Due; "Walking" 2026-03-09 attempt 1 Pending; "Walking" 2026-03-11 attempt 2 Due; "Journaling" 2026-03-09 attempt 1 Pending
    And no result is returned for "Reading", for "Walking" from 2026-03-06 to 2026-03-08, or for "Journaling" on 2026-03-08
    When `jon` reads the same range with the state filter <state>
    Then exactly the results <results> are returned

    Examples:
      | state   | results                                                                                          |
      | Pending | "Sit-ups" 2026-03-09 attempt 1; "Walking" 2026-03-09 attempt 1; "Journaling" 2026-03-09 attempt 1 |
      | Met     | "Sit-ups" 2026-03-06 attempt 1                                                                   |
      | Missed  | none (a successful empty result)                                                                 |

  @AC-033 @FR-014 @US3-AS9
  Scenario Outline: A gap between attempts contains no results
    Given the registered user `kim` has the goal "Stretching", Build, yes/no, commitment-based every day
    And attempt 1 started on 2026-03-02, was recorded done on 2026-03-02, 2026-03-03 and 2026-03-04, and was ended on 2026-03-05 with the outcome Abandoned
    And attempt 2 started on 2026-03-09 and was recorded done on 2026-03-09 and 2026-03-11
    And the supplied time of the reads is 2026-03-14T12:00:00Z
    When `kim` reads the commitments of attempt <attempt> of "Stretching" from 2026-03-02 to 2026-03-11
    Then exactly the results dated <dates> are returned, each identifying attempt <attempt>

    Examples:
      | attempt | dates                              |
      | 1       | 2026-03-02, 2026-03-03, 2026-03-04 |
      | 2       | 2026-03-09, 2026-03-10, 2026-03-11 |

  @AC-034 @FR-014 @FR-017 @US3-AS10
  Scenario: A goal-scoped read covers the latest attempt only
    Given `kim`'s goal "Stretching" as in AC-033, with reads at 2026-03-14T12:00:00Z
    When `kim` reads the commitments of "Stretching" from 2026-03-02 to 2026-03-11
    Then exactly these results are returned, all of attempt 2: 2026-03-09 Met, 2026-03-10 Missed, 2026-03-11 Met
    And the range consistency of "Stretching" from 2026-03-02 to 2026-03-11 is 66% (2 of 3)

  @AC-035 @FR-017 @US3-AS10
  Scenario: An earlier attempt's range figures are read by attempt
    Given `kim`'s goal "Stretching" as in AC-033, with reads at 2026-03-14T12:00:00Z
    When `kim` requests the range consistency of attempt 1 of "Stretching" from 2026-03-02 to 2026-03-11
    Then the result is 100% (3 of 3)

  @AC-036 @FR-016 @US3-AS11
  Scenario Outline: An invalid range in a range consistency request is a validation failure
    Given `ivy`'s goal "Cold shower" as in AC-027
    And `hal`'s goal "Running" as in AC-025
    When <user> requests the range consistency of <scope> from <from> to <to>
    Then the result is <result>

    Examples:
      | user  | scope                  | from       | to         | result                                                    |
      | `ivy` | "Cold shower"          | 2026-03-11 | 2026-03-02 | the validation failure "Choose a range of 1 to 366 days." |
      | `ivy` | "Cold shower"          | 2026-01-01 | 2027-01-02 | the validation failure "Choose a range of 1 to 366 days." |
      | `ivy` | "Cold shower"          | 2026-01-01 | 2027-01-01 | 50% (2 of 4)                                              |
      | `hal` | attempt 1 of "Running" | 2026-02-13 | 2026-02-02 | the validation failure "Choose a range of 1 to 366 days." |
      | `hal` | attempt 1 of "Running" | 2026-01-01 | 2027-01-02 | the validation failure "Choose a range of 1 to 366 days." |
      | `hal` | attempt 1 of "Running" | 2026-01-01 | 2027-01-01 | 83% (5 of 6)                                              |

  @AC-037 @FR-013 @FR-023 @US3-AS1
  Scenario: The goal history lists ended attempts with outcome, dates and figures, without ending notes
    Given `jon`'s goals as in AC-032
    When `jon` reads their goal history
    Then exactly three ended attempts are returned, in this order (the latest ending date first, then by name, then by attempt number, as in F009):
      | ended attempt                                                                                    |
      | "Journaling" attempt 1, ending date 2026-03-10, outcome Achieved, consistency 85% (6 of 7)        |
      | "Walking" attempt 1, ending date 2026-03-10, outcome Achieved, consistency 100% (7 of 7)          |
      | "Reading" attempt 1, ending date 2026-03-08, outcome No longer relevant, consistency 100% (6 of 6) |
    And "Sit-ups" and "Walking" attempt 2 are not returned
    And no part of the result contains the text "Habit formed" or "Finished the book"

  @AC-038 @FR-015 @US2-AS3
  Scenario Outline: The Excused and Paused state filters return results in those states
    Given `gus`'s goal "Push-ups" as in AC-024
    When `gus` reads the goal's commitments from 2026-03-02 to 2026-03-13 with the state filter <state>
    Then exactly the results dated <dates> are returned, each with the state <state>

    Examples:
      | state   | dates                              |
      | Excused | 2026-03-04                         |
      | Paused  | 2026-03-09, 2026-03-11, 2026-03-13 |
      | Met     | 2026-03-02, 2026-03-06             |

  @AC-039 @FR-017 @US2-AS8
  Scenario Outline: Range consistency treats an overlapping weekly period as a whole
    Given `fay`'s goal "Weekly yoga" as in AC-014
    When `fay` requests the range consistency of "Weekly yoga" from <from> to <to>
    Then the result is <consistency>

    Examples:
      | from       | to         | consistency   |
      | 2026-03-05 | 2026-03-06 | 100% (1 of 1) |
      | 2026-03-08 | 2026-03-09 | 100% (1 of 1) |
      | 2026-03-10 | 2026-03-11 | N/A           |

  @AC-040 @FR-004 @FR-006 @FR-007 @US1-AS11
  Scenario: After expiry, status is no valid token and revocation still succeeds
    Given `ana` generated a token with secret S1 at 2026-03-10T09:00:00Z
    When `ana` reads their token status at 2026-04-09T09:00:00Z
    Then the status is no valid token
    When `ana` revokes their token at 2026-04-09T09:05:00Z
    Then the revocation succeeds
    And validating S1 at 2026-04-09T09:05:00Z returns no authenticated identity
    And `ana`'s token status is no valid token

  @AC-041 @FR-021 @US2-AS6
  Scenario Outline: Goal-specific reads of another user's goal give the not-found result
    Given `fay`'s goal "Morning yoga" as in AC-014
    And the registered user `ben` has no goals
    When `ben` requests <read> of `fay`'s goal "Morning yoga"
    Then the result is "This goal does not exist." and contains no goal name, date, state, amount or figure

    Examples:
      | read                                                |
      | the range consistency from 2026-03-02 to 2026-03-13 |
      | the attempts                                        |
      | the report                                          |

  @AC-042 @FR-021
  Scenario Outline: Reads without a goal identifier return only the acting user's own data
    Given `fay`'s goals as in AC-014, including the ended goal "Flossing"
    And the registered user `ben` has no goals
    When `ben` reads <read>
    Then the result is a successful empty list and contains no goal name, date, state or amount of `fay`'s

    Examples:
      | read                                                             |
      | their current goals                                              |
      | their goal history                                               |
      | the commitments of their own goals from 2026-03-02 to 2026-03-13 |

  @AC-043 @FR-002 @FR-007
  Scenario Outline: Expiry counts 30 elapsed days, also across a clock change in the account's time zone
    Given the registered user `ana` in `Europe/Berlin`
    When `ana` generates a token at 2026-03-10T09:00:00Z, which returns S1
    Then `ana`'s token status at 2026-03-10T09:00:00Z shows the expiry 2026-04-09T09:00:00Z
    When S1 is validated at <instant>
    Then the result is <result>

    Examples:
      | instant              | result                    |
      | 2026-04-09T08:00:00Z | the account `ana`         |
      | 2026-04-09T08:59:59Z | the account `ana`         |
      | 2026-04-09T09:00:00Z | no authenticated identity |

  @AC-044 @FR-012 @FR-023
  Scenario: Personal reads return the goal's own name, its habit name and its unit, for catalog and custom habits
    Given at 2026-03-01T07:00:00Z the administrator `admin` created the catalog habit "F14 AC044 Yoga" with the intent Build, the category Other and the icon `book-open`, and published it
    And the registered user `ned` created a goal on the catalog habit "F14 AC044 Yoga" with the own name "Evening flow", Build, yes/no, commitment-based on Monday, Wednesday and Friday, starting 2026-03-02
    And `ned` has the goal "Laps", Build, count 10 laps, commitment-based on Tuesday and Thursday, starting 2026-03-03, with a count of 12 laps recorded on 2026-03-10
    And `ned` created the custom habit "Stretch" with the intent Build, the category Other and the icon `book-open`, and a goal on it with no own name, Build, yes/no, commitment-based on Saturday, starting 2026-03-07
    When `ned` reads their current goals
    Then exactly three goals are returned: the goal with the own name "Evening flow" and the habit name "F14 AC044 Yoga"; the goal with the own name "Laps", the habit name "Laps" and the count unit laps; and the goal on the habit "Stretch", which has no own name
    When `ned` reads the commitments of their own goals from 2026-03-09 to 2026-03-11
    Then the results are "Evening flow" 2026-03-09 Pending, "Laps" 2026-03-10 Pending with 12 laps, and "Evening flow" 2026-03-11 Due, each with its goal's own name and habit name

  @AC-045 @FR-014 @FR-015
  Scenario Outline: A recorded result below its target is returned as Failed, not as Missed
    Given `ivy`'s goal "Cold shower" as in AC-027
    When `ivy` reads the commitments of "Cold shower" from 2026-03-02 to 2026-03-04
    Then exactly three results are returned, all of attempt 1, in date order: 2026-03-02 Met with 5 minutes, 2026-03-03 Failed with 3 minutes, 2026-03-04 Missed (no record)
    When `ivy` reads the same range with the state filter <state>
    Then exactly the results dated <dates> are returned, each with the state <state>

    Examples:
      | state  | dates      |
      | Failed | 2026-03-03 |
      | Missed | 2026-03-04 |

  @AC-046 @FR-014 @FR-015
  Scenario Outline: The own-goals read returns commitments and evaluation periods together
    Given `fay`'s goals as in AC-014, including the ended goal "Flossing"
    When `fay` reads the commitments and evaluation periods of their own goals from 2026-03-09 to 2026-03-11
    Then exactly these three results are returned, in any order: "Morning yoga" the commitment on 2026-03-09 attempt 1 Pending; "Morning yoga" the commitment on 2026-03-11 attempt 1 Due; "Weekly yoga" the evaluation period 2026-03-09 to 2026-03-15 attempt 1 Due with a progress of 1 against 3
    And no result is returned for "Flossing"
    When `fay` reads the same range with the state filter <state>
    Then exactly the results <results> are returned

    Examples:
      | state   | results                                                                                                  |
      | Due     | "Morning yoga" the commitment on 2026-03-11; "Weekly yoga" the evaluation period 2026-03-09 to 2026-03-15 |
      | Pending | "Morning yoga" the commitment on 2026-03-09                                                              |
      | Met     | none (a successful empty result)                                                                         |
