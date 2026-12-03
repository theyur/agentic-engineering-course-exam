@F010
Feature: Community

  @AC-001 @FR-001 @US1-AS1
  Scenario: A new account does not take part and has no public display name
    Given the registered user `new-X001@example.com`
    When `new-X001@example.com` reads the participation
    Then it gives "not taking part" and no public display name

  @AC-002 @FR-001 @FR-002 @US1-AS2
  Scenario: Taking part saves the name, and a participant without goals is in no band yet
    Given the registered user `anna-X002@example.com`
    When `anna-X002@example.com` takes part as "Anna K.X002"
    Then the result is "You take part in community comparison."
    And reading the participation of `anna-X002@example.com` gives "taking part", the public display name "Anna K.X002" and "Not in a band yet: you need at least 10 finalized results in the last 30 days."

  @AC-003 @FR-002 @US1-AS3
  Scenario: The public display name is saved trimmed
    Given the registered user `anna-X003@example.com`
    When `anna-X003@example.com` takes part as "  Anna K.X003  "
    Then the result is "You take part in community comparison."
    And reading the participation of `anna-X003@example.com` gives "taking part" and the public display name "Anna K.X003"

  @AC-004 @FR-002 @US1-AS4
  Scenario Outline: An empty or blank name is refused and nothing changes
    Given the registered user `blank-X004R<n>@example.com`
    When `blank-X004R<n>@example.com` takes part as <name>
    Then the result is "Enter a public display name."
    And reading the participation of `blank-X004R<n>@example.com` gives "not taking part" and no public display name

    Examples:
      | n  | name  |
      | 01 | ""    |
      | 02 | "   " |

  @AC-005 @FR-002 @US1-AS5
  Scenario Outline: A name of 30 characters after trimming is saved, one of 31 is refused
    Given the registered user `long-X005R<n>@example.com`
    When `long-X005R<n>@example.com` takes part as <name>
    Then the result is <result>
    And reading the participation of `long-X005R<n>@example.com` gives <participation>

    # The names are written out in full: row 01's name has 30 characters, row 02's 31, and row 03's 30 between two
    # spaces on each side.
    Examples:
      | n  | name                                 | result                                                     | participation                                                               |
      | 01 | "X005R01nnnnnnnnnnnnnnnnnnnnnnn"     | "You take part in community comparison."                   | "taking part" and the public display name "X005R01nnnnnnnnnnnnnnnnnnnnnnn" |
      | 02 | "X005R02nnnnnnnnnnnnnnnnnnnnnnnn"    | "The public display name can have at most 30 characters." | "not taking part" and no public display name                                |
      | 03 | "  X005R03nnnnnnnnnnnnnnnnnnnnnnn  " | "You take part in community comparison."                   | "taking part" and the public display name "X005R03nnnnnnnnnnnnnnnnnnnnnnn" |

  @AC-006 @FR-002 @US1-AS6
  Scenario Outline: A name with "@" is refused, after the length check
    Given the registered user `at-X006R<n>@example.com`
    When `at-X006R<n>@example.com` takes part as <name>
    Then the result is <result>
    And reading the participation of `at-X006R<n>@example.com` gives "not taking part" and no public display name

    # Row 03's name has 31 characters, the eighth of them "@".
    Examples:
      | n  | name                              | result                                                     |
      | 01 | "anna@example.com"                | "The public display name cannot contain @."                |
      | 02 | "Anna @ home"                     | "The public display name cannot contain @."                |
      | 03 | "X006R03@nnnnnnnnnnnnnnnnnnnnnnn" | "The public display name can have at most 30 characters." |

  @AC-007 @FR-002 @US1-AS7
  Scenario Outline: A name another account holds is taken, ignoring case and surrounding spaces
    Given the participant "Anna K.X007R<n>" (`anna-X007R<n>@example.com`)
    And the registered user `other-X007R<n>@example.com`
    When `other-X007R<n>@example.com` takes part as <name>
    Then the result is "This public display name is already taken."
    And reading the participation of `other-X007R<n>@example.com` gives "not taking part" and no public display name
    And reading the participation of `anna-X007R<n>@example.com` gives "taking part" and the public display name "Anna K.X007R<n>"

    Examples:
      | n  | name                   |
      | 01 | "anna k.X007R01"       |
      | 02 | "ANNA K.X007R02"       |
      | 03 | "  anna k.x007r03  "   |

  @AC-008 @FR-002 @US1-AS8
  Scenario Outline: A participant's own name is not taken by themselves
    Given the participant "Anna K.X008R<n>" (`anna-X008R<n>@example.com`)
    When `anna-X008R<n>@example.com` takes part as <name>
    Then the result is "You take part in community comparison."
    And reading the participation of `anna-X008R<n>@example.com` gives "taking part" and the public display name <name>

    Examples:
      | n  | name             |
      | 01 | "Anna K.X008R01" |
      | 02 | "anna k.X008R02" |

  @AC-009 @FR-002 @FR-003 @US1-AS8
  Scenario: A rename frees the old name
    Given the participant "Anna K.X009" (`anna-X009@example.com`), who at 2026-11-30T10:00:00Z took part as "Anna KovalenkoX009", which gave "You take part in community comparison."
    And the registered user `other-X009@example.com`
    When `other-X009@example.com` takes part as "Anna K.X009"
    Then the result is "You take part in community comparison."
    And reading the participation of `other-X009@example.com` gives "taking part" and the public display name "Anna K.X009"
    And reading the participation of `anna-X009@example.com` gives "taking part" and the public display name "Anna KovalenkoX009"

  @AC-010 @FR-002 @FR-003 @FR-018 @US1-AS9
  Scenario: Turning participation off keeps the name and the private history
    Given the participant "Anna K.X010" (`anna-X010@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    And at 2026-11-28T09:30:00Z `anna-X010@example.com` saved the note "Felt good." for 2026-11-19
    When `anna-X010@example.com` turns participation off
    Then the result is "You no longer take part. Your private history stays."
    And reading the participation of `anna-X010@example.com` gives "not taking part" and the public display name "Anna K.X010"
    And reading the history of the goal from 2026-11-18 to 2026-11-30 gives each date from 2026-11-18 to 2026-11-26 Met, record Yes; 2026-11-27 Missed, no record; 2026-11-28 Pending, no record; 2026-11-29 Pending, no record; 2026-11-30 Due, no record
    And reading the recent notes of the goal gives (2026-11-19, "Felt good.", Met)
    And reading the report of the goal gives the consistency "90% (9 of 10)"

  @AC-011 @FR-002
  Scenario Outline: Turning participation off skips the name checks and keeps the stored name
    Given the participant "Anna K.X011R<n>" (`anna-X011R<n>@example.com`)
    And the participant "TakenX011R<n>" (`taken-X011R<n>@example.com`)
    When `anna-X011R<n>@example.com` turns participation off with the name <name>
    Then the result is "You no longer take part. Your private history stays."
    And reading the participation of `anna-X011R<n>@example.com` gives "not taking part" and the public display name "Anna K.X011R<n>"

    # Row 03's name has 31 characters.
    Examples:
      | n  | name                              |
      | 01 | ""                                |
      | 02 | "anna@example.com"                |
      | 03 | "X011R03nnnnnnnnnnnnnnnnnnnnnnnn" |
      | 04 | "TakenX011R04"                    |
      | 05 | "Other NameX011R05"               |

  @AC-012 @FR-003 @US1-AS10
  Scenario: A former participant's name stays reserved
    Given the participant "Anna K.X012" (`anna-X012@example.com`), who at 2026-11-30T10:00:00Z turned participation off, which gave "You no longer take part. Your private history stays."
    And the registered user `other-X012@example.com`
    When `other-X012@example.com` takes part as "Anna K.X012"
    Then the result is "This public display name is already taken."
    And reading the participation of `other-X012@example.com` gives "not taking part" and no public display name

  @AC-013 @FR-001 @FR-002 @US1-AS11
  Scenario: A former participant takes part again with the kept name
    Given the participant "Anna K.X013" (`anna-X013@example.com`), who at 2026-11-30T10:00:00Z turned participation off, which gave "You no longer take part. Your private history stays."
    When `anna-X013@example.com` takes part as "Anna K.X013"
    Then the result is "You take part in community comparison."
    And reading the participation of `anna-X013@example.com` gives "taking part" and the public display name "Anna K.X013"

  @AC-014 @FR-002 @FR-005 @US1-AS12 @US5-AS4
  Scenario Outline: An administrator cannot read or change participation
    Given the administrator `admin-X014R<n>@example.com`
    When `admin-X014R<n>@example.com` <action>
    Then the result is "Community comparison is for registered users."

    # Rows 04 and 05 give names that checks 3 and 5 would refuse: the administrator check comes first (FR-002).
    Examples:
      | n  | action                              |
      | 01 | reads the participation             |
      | 02 | takes part as "Admin NameX014R02"   |
      | 03 | turns participation off             |
      | 04 | takes part as ""                    |
      | 05 | takes part as "admin@example.com"   |

  @AC-015 @FR-002 @FR-005 @US1-AS12
  Scenario: An administrator's refused attempt stores no name
    Given the administrator `admin-X015@example.com`, whose attempt at 2026-11-30T10:00:00Z to take part as "Admin NameX015" gave "Community comparison is for registered users."
    And the registered user `other-X015@example.com`
    When `other-X015@example.com` takes part as "Admin NameX015"
    Then the result is "You take part in community comparison."

  @AC-016 @FR-001 @FR-002 @US1-AS13
  Scenario Outline: The anonymous visitor cannot read or change participation
    When the anonymous visitor <action>
    Then the result is "You are not signed in."

    # Row 04 gives a name that check 3 would refuse: the sign-in check comes first (FR-002).
    Examples:
      | n  | action                            |
      | 01 | reads the participation           |
      | 02 | takes part as "Visitor X016R02"   |
      | 03 | turns participation off           |
      | 04 | takes part as ""                  |

  @AC-017 @FR-006 @FR-007 @FR-008 @US2-AS1
  Scenario: Ten counted results with nine Met give "90%+"; Pending results are not counted
    Given the participant "Anna K.X017" (`anna-X017@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    When the anonymous visitor reads the bands
    Then "Anna K.X017" is in "90%+"
    # The counted results are 2026-11-18 to 2026-11-27 (9 Met, 2026-11-27 Missed); 2026-11-28 and 2026-11-29 are Pending
    # and not counted (counted as Missed they would give 9 of 12, "70%+").

  @AC-018 @FR-001 @FR-008 @US2-AS2
  Scenario: Nine counted results are not enough for a band
    Given the participant "BohdanX018" (`bohdan-X018@example.com`) with a daily goal started 2026-11-19 and Yes on 2026-11-19 to 2026-11-27
    When the anonymous visitor reads the bands
    Then "BohdanX018" is in no band
    And reading the participation of `bohdan-X018@example.com` gives "taking part", the public display name "BohdanX018" and "Not in a band yet: you need at least 10 finalized results in the last 30 days."

  @AC-019 @FR-008 @US2-AS3
  Scenario Outline: The band limits are taken exactly
    Given the participant "MemberX019R<n>" (`member-X019R<n>@example.com`) with a daily goal started 2026-11-18 and <records>
    When the anonymous visitor reads the bands
    Then "MemberX019R<n>" is in <band>

    Examples:
      | n  | records                         | Met of 10 counted | band        |
      | 01 | Yes on 2026-11-18 to 2026-11-27 | 10                | "90%+"      |
      | 02 | Yes on 2026-11-18 to 2026-11-26 | 9                 | "90%+"      |
      | 03 | Yes on 2026-11-18 to 2026-11-25 | 8                 | "70%+"      |
      | 04 | Yes on 2026-11-18 to 2026-11-24 | 7                 | "70%+"      |
      | 05 | Yes on 2026-11-18 to 2026-11-23 | 6                 | "50%+"      |
      | 06 | Yes on 2026-11-18 to 2026-11-22 | 5                 | "50%+"      |
      | 07 | Yes on 2026-11-18 to 2026-11-21 | 4                 | "Below 50%" |
      | 08 | no record                       | 0                 | "Below 50%" |

  @AC-020 @FR-008 @US2-AS4
  Scenario Outline: No rounding before comparing with a band limit
    Given the participant "Chen W.X020R<n>" (`chen-X020R<n>@example.com`) with a daily goal started <start> and Yes on <first yes> to <last yes>
    When the anonymous visitor reads the bands
    Then "Chen W.X020R<n>" is in <band>

    # Rounded to a whole percentage, row 02 would give 70% and "70%+".
    Examples:
      | n  | start      | first yes  | last yes   | Met of counted    | band   |
      | 01 | 2026-11-09 | 2026-11-09 | 2026-11-25 | 17 of 19 (89.47%) | "70%+" |
      | 02 | 2026-11-05 | 2026-11-05 | 2026-11-20 | 16 of 23 (69.57%) | "50%+" |

  @AC-021 @FR-008 @US2-AS5
  Scenario: An Excused commitment is not counted
    Given the participant "DmytroX021" (`dmytro-X021@example.com`) with a fixed-days goal started 2026-11-18
    And at 2026-11-20T08:00:00Z `dmytro-X021@example.com` excuses 2026-11-20 without a reason
    And at 2026-11-28T09:00:00Z `dmytro-X021@example.com` records Yes for each of 2026-11-18, 2026-11-19, 2026-11-21, 2026-11-22, 2026-11-23, 2026-11-24, 2026-11-25, 2026-11-26 and 2026-11-27
    When the anonymous visitor reads the bands
    Then "DmytroX021" is in no band
    And reading the participation of `dmytro-X021@example.com` gives "taking part", the public display name "DmytroX021" and "Not in a band yet: you need at least 10 finalized results in the last 30 days."

  @AC-022 @FR-006 @US2-AS6
  Scenario: The window is the 30 dates before the current date, and paused days are not counted
    Given the participant "Lena M.X022" (`lena-X022@example.com`) with a daily goal started 2026-10-30
    And at 2026-10-31T08:00:00Z `lena-X022@example.com` records No for 2026-10-30
    And at 2026-10-31T09:00:00Z `lena-X022@example.com` pauses the goal from 2026-10-31 until 2026-11-17 without a reason
    And at 2026-11-28T09:00:00Z `lena-X022@example.com` records Yes for each date from 2026-11-18 to 2026-11-26
    When the anonymous visitor reads the bands
    Then "Lena M.X022" is in "90%+"
    # The window is 2026-10-31 to 2026-11-29: 2026-10-30 (Failed) is outside it, 2026-10-31 to 2026-11-17 are Paused, and
    # 2026-11-18 to 2026-11-27 give 9 of 10. Counting 2026-10-30 would give 9 of 11, "70%+".

  @AC-023 @FR-007 @US2-AS7
  Scenario: The counted results of all goals are taken together
    Given the participant "Marco R.X023" (`marco-X023@example.com`) with a daily goal on `ReadingX023` started 2026-11-09 and Yes on 2026-11-09 to 2026-11-27
    And `marco-X023@example.com` has a daily goal on `WalkingX023` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-20
    When the anonymous visitor reads the bands
    Then "Marco R.X023" is in "70%+"
    # 19 of 19 and 3 of 10 give 22 of 29 (75.86%); the mean of the two goals (65%) would give "50%+".

  @AC-024 @FR-007 @FR-008
  Scenario: Results of several goals are not rounded either
    Given the participant "NoraX024" (`nora-X024@example.com`) with a daily goal on `ReadingX024` started 2026-11-09 and Yes on 2026-11-09 to 2026-11-27
    And `nora-X024@example.com` has a daily goal on `WalkingX024` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-24
    When the anonymous visitor reads the bands
    Then "NoraX024" is in "70%+"
    # 19 of 19 and 7 of 10 give 26 of 29 (89.66%), which would round to 90%.

  @AC-025 @FR-013 @US2-AS8
  Scenario: Results of goals on custom habits are not counted
    Given the participant "OlgaX025" (`olga-X025@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    And `olga-X025@example.com` has a daily goal on the custom habit `Evening walkX025` started 2026-11-18 with no record
    When the anonymous visitor reads the bands
    Then "OlgaX025" is in "90%+"
    # Counting the custom habit's 10 Missed results would give 9 of 20, "Below 50%".

  @AC-026 @FR-006 @US2-AS9
  Scenario Outline: An ended attempt's results count; its ending date belongs to no attempt
    Given the participant "Priya S.X026R<n>" (`priya-X026R<n>@example.com`) with a daily goal started 2026-11-18
    And at 2026-11-27T09:00:00Z `priya-X026R<n>@example.com` records Yes for each date from 2026-11-18 to 2026-11-26
    And at <end time> `priya-X026R<n>@example.com` ends the goal with the outcome Abandoned and no note
    When the anonymous visitor reads the bands
    Then <placement>

    Examples:
      | n  | end time             | counted                           | placement                          |
      | 01 | 2026-11-28T10:00:00Z | 2026-11-18 to 2026-11-27, 9 of 10 | "Priya S.X026R01" is in "90%+"     |
      | 02 | 2026-11-27T10:00:00Z | 2026-11-18 to 2026-11-26, 9 of 9  | "Priya S.X026R02" is in no band    |

  @AC-027 @FR-004 @US2-AS10
  Scenario: A correction shows on the next read
    Given the participant "Anna K.X027" (`anna-X027@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    And the bands read at 2026-11-30T10:00:00Z gave "Anna K.X027" in "90%+"
    When at 2026-11-30T11:00:00Z `anna-X027@example.com` changes the record of 2026-11-19 to No
    Then the bands read at 2026-11-30T12:00:00Z give "Anna K.X027" in "70%+"

  @AC-028 @FR-004 @FR-008 @US2-AS11
  Scenario: A participant who turns participation off leaves the bands at once
    Given the participant "Anna K.X028" (`anna-X028@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    And the bands read at 2026-11-30T10:00:00Z gave "Anna K.X028" in "90%+"
    When at 2026-11-30T11:00:00Z `anna-X028@example.com` turns participation off
    Then the bands read at 2026-11-30T12:00:00Z give "Anna K.X028" in no band

  @AC-029 @FR-004 @FR-006 @US2-AS11
  Scenario: Taking part again brings the participant back with the kept history
    Given the participant "Anna K.X029" (`anna-X029@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    And at 2026-11-30T10:00:00Z `anna-X029@example.com` turned participation off
    When at 2026-11-30T11:00:00Z `anna-X029@example.com` takes part as "Anna K.X029"
    Then the bands read at 2026-11-30T12:00:00Z give "Anna K.X029" in "90%+"

  @AC-030 @FR-006
  Scenario: Results dated before the first opt-in count at once
    Given the registered user `late-X030@example.com` with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    When at 2026-11-30T11:00:00Z `late-X030@example.com` takes part as "Late JoinerX030"
    Then the result is "You take part in community comparison."
    And the bands read at 2026-11-30T12:00:00Z give "Late JoinerX030" in "90%+"

  @AC-031 @FR-008 @FR-017 @US2-AS12
  Scenario: A registered user who does not take part is in no band
    Given the registered user `nina-X031@example.com` with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    And the participant "IvanX031" (`ivan-X031@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    When the anonymous visitor reads the bands
    Then "IvanX031" is in "90%+"
    And no band lists `nina-X031@example.com` or an entry without a public display name
    And reading the participation of `nina-X031@example.com` gives "not taking part" and no public display name

  @AC-032 @FR-009 @US2-AS13
  Scenario: Names within a band are in alphabetical order, ignoring case
    Given the participant "Chen W.X032" (`chen-X032@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    And the participant "BohdanX032" (`bohdan-X032@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    And the participant "anna K.X032" (`anna-X032@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    When the anonymous visitor reads the bands
    Then "anna K.X032", "BohdanX032" and "Chen W.X032" are in "90%+"
    And in "90%+", "anna K.X032" comes before "BohdanX032", which comes before "Chen W.X032"

  @AC-033 @FR-001 @US2-AS14
  Scenario: A participant reads their own band
    Given the participant "Anna K.X033" (`anna-X033@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    When `anna-X033@example.com` reads the participation
    Then it gives "taking part", the public display name "Anna K.X033" and the band now "90%+"

  @AC-034 @FR-006 @US2-AS15
  Scenario: The window moves with the read time
    Given the participant "Anna K.X034" (`anna-X034@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    When at 2026-12-02T12:00:00Z the anonymous visitor reads the bands
    Then "Anna K.X034" is in "70%+"
    And reading the participation of `anna-X034@example.com` gives "taking part", the public display name "Anna K.X034" and the band now "70%+"
    # The window is 2026-11-02 to 2026-12-01; 2026-11-27 to 2026-11-29 are now Missed, so 2026-11-18 to 2026-11-29 give 9
    # of 12 (75%).

  @AC-035 @FR-006
  Scenario: A per-week period is placed in the window by its Sunday
    Given the participant "WendyX035" (`wendy-X035@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-23
    And `wendy-X035@example.com` has a weekly goal on `WalkingX035` started 2026-10-19 and Yes on 2026-10-27, 2026-11-03, 2026-11-10 and 2026-11-17
    When the anonymous visitor reads the bands
    Then "WendyX035" is in "70%+"
    # The weekly goal's weeks are 2026-10-19 - 2026-10-25 (Missed; its Sunday is before the window), 2026-10-26 -
    # 2026-11-01 (Met; its Sunday 2026-11-01 is in the window 2026-10-31 to 2026-11-29), the three weeks from 2026-11-02 to
    # 2026-11-22 (Met) and 2026-11-23 - 2026-11-29 (Pending). With the daily goal's 6 of 10 that gives 10 of 14 (71.43%).
    # Placing weeks by their Monday would leave out the week of 2026-10-26 and give 9 of 13, "50%+".

  @AC-036 @FR-006
  Scenario: Each goal's window is on its own timeline
    Given the registered user `kiri-X036@example.com` in `Pacific/Auckland`, who took part as "KiriX036", which gave "You take part in community comparison."
    And `kiri-X036@example.com` has a daily goal started 2026-10-31, created at 2026-10-30T12:00:00Z
    And at 2026-10-31T09:00:00Z `kiri-X036@example.com` records Yes for 2026-10-31
    And at 2026-10-31T09:30:00Z `kiri-X036@example.com` pauses the goal from 2026-11-01 until 2026-11-19 without a reason
    And at 2026-11-28T09:00:00Z `kiri-X036@example.com` records Yes for each date from 2026-11-20 to 2026-11-26
    When the anonymous visitor reads the bands
    Then "KiriX036" is in no band
    And reading the participation of `kiri-X036@example.com` gives "taking part", the public display name "KiriX036" and "Not in a band yet: you need at least 10 finalized results in the last 30 days."
    # At the read time the goal's current date is 2026-12-01 (13:00 ahead of UTC), so its window is 2026-11-01 to
    # 2026-11-30: 2026-10-31 is outside it, 2026-11-01 to 2026-11-19 are Paused, 2026-11-20 to 2026-11-28 are final (7 Met,
    # 2 Missed) and 2026-11-29 and 2026-11-30 are Pending, so 9 results are counted. A window on UTC dates (2026-10-31 to 2026-11-29)
    # would add 2026-10-31 and give 8 of 10, "70%+".

  @AC-037 @FR-006
  Scenario: The results of each attempt count; the dates between two attempts do not
    Given the participant "AttemptX037" (`attempt-X037@example.com`) with a daily goal started 2026-11-09
    And at 2026-11-16T09:00:00Z `attempt-X037@example.com` records Yes for each date from 2026-11-09 to 2026-11-15
    And at 2026-11-16T10:00:00Z `attempt-X037@example.com` ends the goal with the outcome Abandoned and no note
    And at 2026-11-18T08:00:00Z `attempt-X037@example.com` starts a new attempt with Build, yes/no, 1 time per day and the start date 2026-11-18
    And at 2026-11-28T09:00:00Z `attempt-X037@example.com` records Yes for each date from 2026-11-18 to 2026-11-22
    When the anonymous visitor reads the bands
    Then "AttemptX037" is in "70%+"
    # Attempt 1 gives 2026-11-09 to 2026-11-15 (7 of 7); 2026-11-16 (the ending date) and 2026-11-17 belong to no
    # attempt; attempt 2 gives 2026-11-18 to 2026-11-27 (5 of 10): 12 of 17 (70.59%). Counting 2026-11-16 and 2026-11-17
    # as Missed would give 12 of 19 (63.16%, "50%+"); the latest attempt alone would give 5 of 10 ("50%+").

  @AC-038 @FR-004
  Scenario: A rename shows in the bands on the next read
    Given the participant "Anna K.X038" (`anna-X038@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    When at 2026-11-30T11:00:00Z `anna-X038@example.com` takes part as "Anna KovalenkoX038"
    Then the bands read at 2026-11-30T12:00:00Z give "Anna KovalenkoX038" in "90%+"
    And "Anna K.X038" is in no band

  @AC-039 @FR-014 @FR-015 @US3-AS1
  Scenario: Five contributors give the habit's band and count
    Given the participant "AdaX039" (`ada-X039@example.com`) with a daily goal on `YogaX039` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "BenX039" (`ben-X039@example.com`) with a daily goal on `YogaX039` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "CleoX039" (`cleo-X039@example.com`) with a daily goal on `YogaX039` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    And the participant "DanX039" (`dan-X039@example.com`) with a daily goal on `YogaX039` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    And the participant "EvaX039" (`eva-X039@example.com`) with a daily goal on `YogaX039` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    When the anonymous visitor reads the performance of `YogaX039`
    Then it gives the band "90%+" and the contributor count 5
    And the catalog habit performance list contains `YogaX039` with the band "90%+" and the contributor count 5

  @AC-040 @FR-015 @US3-AS2 @US5-AS3
  Scenario: Four contributors give "Insufficient community data"
    Given the participant "AdaX040" (`ada-X040@example.com`) with a daily goal on `YogaX040` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "BenX040" (`ben-X040@example.com`) with a daily goal on `YogaX040` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "CleoX040" (`cleo-X040@example.com`) with a daily goal on `YogaX040` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    And the participant "DanX040" (`dan-X040@example.com`) with a daily goal on `YogaX040` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    When the anonymous visitor reads the performance of `YogaX040`
    Then it gives "Insufficient community data" with no band and no contributor count
    And the catalog habit performance list contains `YogaX040` with "Insufficient community data", no band and no contributor count

  @AC-041 @FR-015 @FR-017 @US5-AS3
  Scenario: One contributor gives "Insufficient community data"
    Given the participant "AdaX041" (`ada-X041@example.com`) with a daily goal on `YogaX041` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    When the anonymous visitor reads the performance of `YogaX041`
    Then it gives "Insufficient community data" with no band and no contributor count
    And the catalog habit performance list contains `YogaX041` with "Insufficient community data", no band and no contributor count

  @AC-042 @FR-017 @US3-AS3
  Scenario: A registered user who does not take part is no contributor
    Given the participant "AdaX042" (`ada-X042@example.com`) with a daily goal on `YogaX042` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "BenX042" (`ben-X042@example.com`) with a daily goal on `YogaX042` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "CleoX042" (`cleo-X042@example.com`) with a daily goal on `YogaX042` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "DanX042" (`dan-X042@example.com`) with a daily goal on `YogaX042` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the registered user `eva-X042@example.com` with a daily goal on `YogaX042` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    When the anonymous visitor reads the performance of `YogaX042`
    Then it gives "Insufficient community data" with no band and no contributor count

  @AC-043 @FR-014 @US3-AS4
  Scenario: A participant in no band is no contributor
    Given the participant "AdaX043" (`ada-X043@example.com`) with a daily goal on `YogaX043` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "BenX043" (`ben-X043@example.com`) with a daily goal on `YogaX043` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "CleoX043" (`cleo-X043@example.com`) with a daily goal on `YogaX043` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "DanX043" (`dan-X043@example.com`) with a daily goal on `YogaX043` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "EvaX043" (`eva-X043@example.com`) with a daily goal on `YogaX043` started 2026-11-19 and Yes on 2026-11-19 to 2026-11-27
    When the anonymous visitor reads the performance of `YogaX043`
    Then it gives "Insufficient community data" with no band and no contributor count
    And the bands give "EvaX043" in no band

  @AC-044 @FR-014 @US3-AS5
  Scenario: A contributor needs a counted result on the habit; a Pending one is not enough
    Given the participant "AdaX044" (`ada-X044@example.com`) with a daily goal on `YogaX044` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "BenX044" (`ben-X044@example.com`) with a daily goal on `YogaX044` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "CleoX044" (`cleo-X044@example.com`) with a daily goal on `YogaX044` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "DanX044" (`dan-X044@example.com`) with a daily goal on `YogaX044` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "EvaX044" (`eva-X044@example.com`) with a daily goal on `ReadingX044` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And `eva-X044@example.com` has a daily goal on `YogaX044` started 2026-11-28 and Yes on 2026-11-28
    When the anonymous visitor reads the performance of `YogaX044`
    Then it gives "Insufficient community data" with no band and no contributor count
    And the bands give "EvaX044" in "90%+"

  @AC-045 @FR-013 @US3-AS6
  Scenario: A goal on a custom habit of the same name does not contribute
    Given the participant "AdaX045" (`ada-X045@example.com`) with a daily goal on `YogaX045` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "BenX045" (`ben-X045@example.com`) with a daily goal on `YogaX045` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "CleoX045" (`cleo-X045@example.com`) with a daily goal on `YogaX045` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "DanX045" (`dan-X045@example.com`) with a daily goal on `YogaX045` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "EvaX045" (`eva-X045@example.com`) with a daily goal on `ReadingX045` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And `eva-X045@example.com` has a daily goal on the custom habit `YogaX045` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    When the anonymous visitor reads the performance of the catalog habit `YogaX045`
    Then it gives "Insufficient community data" with no band and no contributor count
    And the bands give "EvaX045" in "90%+"

  @AC-046 @FR-014 @US3-AS7
  Scenario Outline: The habit's aggregate is the mean of its contributors' community consistencies
    Given the participant "AdaX046R<n>" (`ada-X046R<n>@example.com`) with a daily goal on `YogaX046R<n>` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "BenX046R<n>" (`ben-X046R<n>@example.com`) with a daily goal on `YogaX046R<n>` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "CleoX046R<n>" (`cleo-X046R<n>@example.com`) with a daily goal on `YogaX046R<n>` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "DanX046R<n>" (`dan-X046R<n>@example.com`) with a daily goal on `YogaX046R<n>` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "EvaX046R<n>" (`eva-X046R<n>@example.com`) with a daily goal on `YogaX046R<n>` started 2026-11-08 and Yes on 2026-11-08 to <last yes>
    When the anonymous visitor reads the performance of `YogaX046R<n>`
    Then it gives the band <band> and the contributor count 5

    # Pooling every result (50 of 60, or 49 of 60) would give "70%+" in row 01 as well.
    Examples:
      | n  | last yes   | Eva's Met of 20 | mean                                  | band   |
      | 01 | 2026-11-17 | 10              | exactly 90% (100, 100, 100, 100, 50) | "90%+" |
      | 02 | 2026-11-16 | 9               | 89% (100, 100, 100, 100, 45)         | "70%+" |

  @AC-047 @FR-014 @US3-AS8
  Scenario Outline: A contributor's goals on the habit are taken together
    Given the participant "AdaX047R<n>" (`ada-X047R<n>@example.com`) with a daily goal on `YogaX047R<n>` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "BenX047R<n>" (`ben-X047R<n>@example.com`) with a daily goal on `YogaX047R<n>` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "CleoX047R<n>" (`cleo-X047R<n>@example.com`) with a daily goal on `YogaX047R<n>` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "DanX047R<n>" (`dan-X047R<n>@example.com`) with a daily goal on `YogaX047R<n>` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "EvaX047R<n>" (`eva-X047R<n>@example.com`) with a daily goal on `YogaX047R<n>` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And `eva-X047R<n>@example.com` has a second daily goal on `YogaX047R<n>` started <second start> with no record
    When the anonymous visitor reads the performance of `YogaX047R<n>`
    Then it gives the band <band> and the contributor count 5

    # The mean of Eva's two goals would give 50% and "90%+" in row 02; counting each goal as a contributor would give 6
    # contributors.
    Examples:
      | n  | second start | Eva on the habit            | band   |
      | 01 | 2026-11-18   | 10 of 20 (mean exactly 90%) | "90%+" |
      | 02 | 2026-11-08   | 10 of 30 (mean 86.67%)      | "70%+" |

  @AC-048 @FR-004 @US3-AS9
  Scenario: A contributor who turns participation off leaves the count at once
    Given the participant "AdaX048" (`ada-X048@example.com`) with a daily goal on `YogaX048` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "BenX048" (`ben-X048@example.com`) with a daily goal on `YogaX048` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "CleoX048" (`cleo-X048@example.com`) with a daily goal on `YogaX048` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "DanX048" (`dan-X048@example.com`) with a daily goal on `YogaX048` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "EvaX048" (`eva-X048@example.com`) with a daily goal on `YogaX048` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the performance of `YogaX048` read at 2026-11-30T10:00:00Z gave the band "90%+" and the contributor count 5
    When at 2026-11-30T11:00:00Z `eva-X048@example.com` turns participation off
    Then the performance of `YogaX048` read at 2026-11-30T12:00:00Z gives "Insufficient community data" with no band and no contributor count

  @AC-049 @FR-012 @FR-013 @US3-AS10
  Scenario: An Unpublished catalog habit has no performance, but its goals still count in the bands
    Given the participant "AdaX049" (`ada-X049@example.com`) with a daily goal on `YogaX049` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    And the item's administrator, who at 2026-11-29T10:00:00Z unpublished the catalog habit `YogaX049` with confirmation
    When the anonymous visitor reads the performance of `YogaX049`
    Then the result is "This catalog habit does not exist."
    And the catalog habit performance list does not contain `YogaX049`
    And the bands give "AdaX049" in "90%+"

  @AC-050 @FR-012 @US3-AS11
  Scenario: The list holds every Published catalog habit in name order, and below the minimum all entries are alike
    Given the participant "AdaX050" (`ada-X050@example.com`) with a daily goal on `YogaX050` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And `ada-X050@example.com` has a daily goal on `PilatesX050` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "BenX050" (`ben-X050@example.com`) with a daily goal on `YogaX050` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And `ben-X050@example.com` has a daily goal on `PilatesX050` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "CleoX050" (`cleo-X050@example.com`) with a daily goal on `YogaX050` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "DanX050" (`dan-X050@example.com`) with a daily goal on `YogaX050` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "EvaX050" (`eva-X050@example.com`) with a daily goal on `YogaX050` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the catalog habit `RowingX050`, on which no goal exists
    When the anonymous visitor reads the catalog habit performance list
    Then it contains `PilatesX050` with "Insufficient community data", no band and no contributor count
    And it contains `RowingX050` with "Insufficient community data", no band and no contributor count
    And it contains `YogaX050` with the band "90%+" and the contributor count 5
    And `PilatesX050` comes before `RowingX050`, which comes before `YogaX050`
    And it holds exactly one entry for each of `PilatesX050`, `RowingX050` and `YogaX050`
    And the entries of `PilatesX050` and `RowingX050` differ only in the catalog habit they name

  @AC-051 @FR-012
  Scenario Outline: A Draft catalog habit and an unknown identifier have no performance
    Given the Draft catalog habit `DraftX051R<n>`
    When the anonymous visitor reads the performance of <habit>
    Then the result is "This catalog habit does not exist."
    And the catalog habit performance list does not contain `DraftX051R<n>`

    Examples:
      | n  | habit                 |
      | 01 | `DraftX051R01`        |
      | 02 | an unknown identifier |

  @AC-052 @FR-011 @US4-AS1
  Scenario: Visitors, registered users and administrators read the same community views
    Given the participant "AdaX052" (`ada-X052@example.com`) with a daily goal on `YogaX052` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "BenX052" (`ben-X052@example.com`) with a daily goal on `YogaX052` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "CleoX052" (`cleo-X052@example.com`) with a daily goal on `YogaX052` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-25
    And the participant "DanX052" (`dan-X052@example.com`) with a daily goal on `YogaX052` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-23
    And the participant "EvaX052" (`eva-X052@example.com`) with a daily goal on `YogaX052` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-21
    And the registered user `reader-X052@example.com`
    When the anonymous visitor, `reader-X052@example.com` and the item's administrator each read the bands, the band summary, the catalog habit performance list and the performance of `YogaX052`
    Then the three reads of each of these views are equal
    And each read of the bands gives "AdaX052" and "BenX052" in "90%+", "CleoX052" in "70%+", "DanX052" in "50%+" and "EvaX052" in "Below 50%"
    And each read of the performance of `YogaX052` gives the band "70%+" and the contributor count 5
    # The mean of 100, 100, 80, 60 and 40 is 76%.

  @AC-053 @FR-010 @US4-AS2
  Scenario: The band summary counts only participants in a band
    Given the AC database is reset
    And the participant "AdaX053" (`ada-X053@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    And the participant "BenX053" (`ben-X053@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-25
    And the participant "CleoX053" (`cleo-X053@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-24
    And the participant "DanX053" (`dan-X053@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-23
    And the participant "EvaX053" (`eva-X053@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-22
    And the participant "FinnX053" (`finn-X053@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-21
    And the participant "GiaX053" (`gia-X053@example.com`) with a daily goal started 2026-11-18 with no record
    When the anonymous visitor reads the band summary
    Then it gives 90%+: 1, 70%+: 2, 50%+: 2, Below 50%: 2
    And the bands give "90%+" listing exactly "AdaX053"; "70%+" exactly "BenX053", "CleoX053"; "50%+" exactly "DanX053", "EvaX053"; "Below 50%" exactly "FinnX053", "GiaX053"

  @AC-054 @FR-008 @FR-010 @FR-015
  Scenario: With no participant in a band, every band is empty and every habit has insufficient data
    Given the AC database is reset
    And the participant "AdaX054" (`ada-X054@example.com`) with a daily goal started 2026-11-19 and Yes on 2026-11-19 to 2026-11-27
    And the registered user `ben-X054@example.com` with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    When the anonymous visitor reads the band summary
    Then it gives 90%+: 0, 70%+: 0, 50%+: 0, Below 50%: 0
    And the bands give four empty bands
    And the catalog habit performance list contains exactly one entry, `ReadingX054` with "Insufficient community data", no band and no contributor count

  @AC-055 @FR-016 @FR-017 @US5-AS1
  Scenario: No private value of a participant appears in any community view
    Given the registered user `privacy-check-X055@example.com` with the name "Hidden Name", who took part as "PaulaX055", which gave "You take part in community comparison."
    And at 2026-11-18T08:00:00Z `privacy-check-X055@example.com` created a goal on the catalog habit `YogaX055` with Build, count 5 `pages`, 1 time per day, the start date 2026-11-18 and the name "Secret goal"
    And at 2026-11-28T09:00:00Z `privacy-check-X055@example.com` records 777 for each date from 2026-11-18 to 2026-11-27 of the goal "Secret goal" and saves the note "secret note" for 2026-11-20 of it
    And `privacy-check-X055@example.com` has a fixed-days goal on `ReadingX055` started 2026-11-18
    And at 2026-11-20T08:00:00Z `privacy-check-X055@example.com` excuses 2026-11-20 of that goal with the reason "secret excuse"
    And at 2026-11-20T09:00:00Z `privacy-check-X055@example.com` pauses that goal from 2026-11-21 until 2026-11-22 with the reason "secret pause"
    And at 2026-11-28T09:00:00Z `privacy-check-X055@example.com` records Yes for each of 2026-11-18, 2026-11-19, 2026-11-23, 2026-11-24, 2026-11-25, 2026-11-26 and 2026-11-27 of that goal
    And at 2026-11-28T10:00:00Z `privacy-check-X055@example.com` ends that goal with the outcome Abandoned and the note "secret ending"
    And `privacy-check-X055@example.com` has a daily goal on the custom habit `Secret habitX055` started 2026-11-18 and Yes on 2026-11-20
    And the participant "AdaX055" (`ada-X055@example.com`) with a daily goal on `YogaX055` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "BenX055" (`ben-X055@example.com`) with a daily goal on `YogaX055` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "CleoX055" (`cleo-X055@example.com`) with a daily goal on `YogaX055` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "DanX055" (`dan-X055@example.com`) with a daily goal on `YogaX055` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    When the anonymous visitor reads the bands, the catalog habit performance list, the performance of `YogaX055` and the performance of `ReadingX055`
    Then the bands give "PaulaX055" in "90%+"
    And the performance of `YogaX055` gives the band "90%+" and the contributor count 5
    And the performance of `ReadingX055` gives "Insufficient community data" with no band and no contributor count
    And none of the entry of "PaulaX055" in the bands, the list entries of `YogaX055` and `ReadingX055`, and the performances of `YogaX055` and `ReadingX055` contains, apart from the identifier of the catalog habit an entry names, `privacy-check-X055@example.com`, "Hidden Name", "Secret goal", "Secret habitX055", "secret note", "secret excuse", "secret pause", "secret ending", "Abandoned", "777" or "pages"
    # The check covers only the entries that carry this item's own data (spec "What acceptance tests can reach",
    # Checks). The private values sit on goals that are counted: Paula's Yoga goal (10 of 10, target 5 `pages`, records
    # 777) and Reading goal (7 of 7: 2026-11-20 Excused, 2026-11-21 and 2026-11-22 Paused, 2026-11-28 the ending date),
    # 17 of 17 in all; the custom habit's goal is not counted (FR-013).

  @AC-056 @FR-009 @FR-016 @US5-AS2
  Scenario: The bands carry no percentage, result count or streak of a participant
    Given the participant "AdaX056" (`ada-X056@example.com`) with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    When the anonymous visitor reads the bands
    Then "AdaX056" is in "90%+"
    And the entry of "AdaX056" gives its public display name and nothing else: no percentage ("90%"), no count of results ("9", "10", "9 of 10"), no streak and no rank or position

  @AC-057 @FR-001 @FR-005 @US5-AS5
  Scenario: A registered user reads only their own participation
    Given the participant "AnnaX057" (`anna-X057@example.com`)
    And the registered user `other-X057@example.com`
    When `other-X057@example.com` reads the participation
    Then it gives "not taking part" and no public display name

  @AC-058 @FR-004 @FR-010 @FR-017 @US5-AS6
  Scenario: A participant who turns participation off is absent from bands, band counts and contributors
    Given the participant "AdaX058" (`ada-X058@example.com`) with a daily goal on `YogaX058` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "BenX058" (`ben-X058@example.com`) with a daily goal on `YogaX058` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "CleoX058" (`cleo-X058@example.com`) with a daily goal on `YogaX058` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "DanX058" (`dan-X058@example.com`) with a daily goal on `YogaX058` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "EvaX058" (`eva-X058@example.com`) with a daily goal on `YogaX058` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the band summary read at 2026-11-30T12:00:00Z gave a count C for "90%+"
    When at 2026-11-30T12:00:00Z `eva-X058@example.com` turns participation off
    Then the bands read at 2026-11-30T12:00:00Z give "EvaX058" in no band
    And the band summary read at 2026-11-30T12:00:00Z gives C − 1 for "90%+"
    And the performance of `YogaX058` read at 2026-11-30T12:00:00Z gives "Insufficient community data" with no band and no contributor count
    # All three reads and the change run at the same supplied time, so no other result of the database changes state
    # between them.

  @AC-059 @FR-018
  Scenario: Taking part does not change a goal's report
    Given the registered user `anna-X059@example.com` with a daily goal started 2026-11-18 and Yes on 2026-11-18 to 2026-11-26
    And the report of the goal read at 2026-11-30T11:00:00Z gave the consistency "90% (9 of 10)"
    When at 2026-11-30T11:30:00Z `anna-X059@example.com` takes part as "AnnaX059"
    Then the result is "You take part in community comparison."
    And the report of the goal read at 2026-11-30T12:00:00Z gives the consistency "90% (9 of 10)"

  @AC-060 @FR-031 @US6-AS1
  Scenario: Demo community loading creates `demo8@example.com` to `demo15@example.com` and names nothing else in its results
    Given the earlier demo tasks run at 2026-11-30T10:00:00Z
    When demo community loading runs at 2026-11-30T10:00:00Z with the demo password `example2026`
    Then for each of `demo8@example.com`, `demo9@example.com`, `demo10@example.com`, `demo11@example.com`, `demo12@example.com`, `demo13@example.com`, `demo14@example.com` and `demo15@example.com`, its results contain (email, created), (email, demo goals added) and (email, demo records added), in this order
    And its results contain no other result
    And no result contains "Demo Ada", "Demo Ben", "Demo Cleo", "Demo Dan", "Demo Eva", "Demo Finn", "Demo Gia", "Yoga", "Reading", "Walking", "Yes", "90%+", "70%+", "50%+" or "Below 50%"
    And sign-in with `example2026` succeeds for each of `demo8@example.com` to `demo15@example.com`

  @AC-061 @FR-031 @US6-AS2
  Scenario Outline: The demo bands hold on every day of the week
    Given the earlier demo tasks run at <time>
    And demo community loading ran at <time> with the demo password `example2026`
    When at <time> the anonymous visitor reads the bands and the band summary
    Then the bands give "90%+" listing exactly "Demo Ada", "Demo Ben"; "70%+" exactly "Demo Cleo", "Demo Dan"; "50%+" exactly "Demo Eva"; "Below 50%" exactly "Demo Finn"
    And the band summary gives 90%+: 2, 70%+: 2, 50%+: 1, Below 50%: 1

    # R - 30 to R - 3 are final (28 counted results per goal), R - 2 and R - 1 Pending: "Demo Ada" 56 of 56, "Demo Ben"
    # 52 of 56, "Demo Cleo" 44 of 56, "Demo Dan" 60 of 84, "Demo Eva" 34 of 56, "Demo Finn" 20 of 56; "Demo Gia" has 8
    # counted results; `demo15@example.com` does not take part.
    Examples:
      | n  | time                 |
      | 01 | 2026-11-30T10:00:00Z |
      | 02 | 2026-12-01T10:00:00Z |
      | 03 | 2026-12-02T10:00:00Z |
      | 04 | 2026-12-03T10:00:00Z |
      | 05 | 2026-12-04T10:00:00Z |
      | 06 | 2026-12-05T10:00:00Z |
      | 07 | 2026-12-06T10:00:00Z |

  @AC-062 @FR-012 @FR-031 @US6-AS3
  Scenario Outline: The demo catalog habit performance holds on every day of the week
    Given the earlier demo tasks run at <time>
    And demo community loading ran at <time> with the demo password `example2026`
    When at <time> the anonymous visitor reads the catalog habit performance list
    Then it contains `Yoga` with the band "90%+" and the contributor count 5
    And it contains `Reading` with the band "50%+" and the contributor count 6
    And it contains `Walking` with "Insufficient community data", no band and no contributor count
    And every other entry gives "Insufficient community data", no band and no contributor count
    And it holds exactly one entry for each of `Yoga`, `Reading` and `Walking`
    And reading the performance of `Yoga`, of `Reading` and of `Walking` gives the same as their entries

    # "Yoga": 28, 27, 25, 26 and 27 of 28, mean 95%. "Reading": 28, 25, 19, 20, 7 and 10 of 28, mean 64.88%; "Demo Gia"
    # is in no band and so no contributor. "Walking": "Demo Dan" and "Demo Finn".
    Examples:
      | n  | time                 |
      | 01 | 2026-11-30T10:00:00Z |
      | 02 | 2026-12-01T10:00:00Z |
      | 03 | 2026-12-02T10:00:00Z |
      | 04 | 2026-12-03T10:00:00Z |
      | 05 | 2026-12-04T10:00:00Z |
      | 06 | 2026-12-05T10:00:00Z |
      | 07 | 2026-12-06T10:00:00Z |

  @AC-063 @FR-031 @US6-AS4
  Scenario: The demo participations
    Given the earlier demo tasks run at 2026-11-30T10:00:00Z
    And demo community loading ran at 2026-11-30T10:00:00Z with the demo password `example2026`
    When at 2026-11-30T10:00:00Z `demo14@example.com` reads the participation
    Then it gives "taking part", the public display name "Demo Gia" and "Not in a band yet: you need at least 10 finalized results in the last 30 days."
    And reading the participation of `demo15@example.com` gives "not taking part" and no public display name
    And reading the participation of `demo8@example.com` gives "taking part", the public display name "Demo Ada" and the band now "90%+"

  @AC-064 @FR-031 @US6-AS5
  Scenario: Running demo community loading again changes nothing
    Given the earlier demo tasks run at 2026-11-30T10:00:00Z
    And demo community loading ran at 2026-11-30T10:00:00Z with the demo password `example2026`
    When demo community loading runs at 2026-11-30T11:00:00Z with the demo password `example2026`
    Then its results are (email, already exists) for each of `demo8@example.com`, `demo9@example.com`, `demo10@example.com`, `demo11@example.com`, `demo12@example.com`, `demo13@example.com`, `demo14@example.com` and `demo15@example.com`, and no other result
    And the bands read at 2026-11-30T11:00:00Z give "90%+" listing exactly "Demo Ada", "Demo Ben"; "70%+" exactly "Demo Cleo", "Demo Dan"; "50%+" exactly "Demo Eva"; "Below 50%" exactly "Demo Finn"

  @AC-065 @FR-031 @US6-AS6
  Scenario Outline: Without a valid demo password demo community loading creates nothing
    Given the earlier demo tasks run at 2026-11-30T10:00:00Z
    When demo community loading runs at 2026-11-30T10:00:00Z <password>
    Then its results are exactly (<result>)
    And the band summary read at 2026-11-30T10:00:00Z gives 90%+: 0, 70%+: 0, 50%+: 0, Below 50%: 0
    And the anonymous visitor's registration of `demo8@example.com` with the password `walking42` at 2026-11-30T10:00:00Z succeeds

    Examples:
      | n  | password                     | result                                        |
      | 01 | with no demo password        | no demo password configured                   |
      | 02 | with the demo password `abc` | demo password does not meet the password rule |

  @AC-066 @FR-030 @US6-AS7
  Scenario: `demo1@example.com` to `demo7@example.com` do not take part
    Given the earlier demo tasks run at 2026-11-30T10:00:00Z
    And demo community loading ran at 2026-11-30T10:00:00Z with the demo password `example2026`
    When at 2026-11-30T10:00:00Z each of `demo1@example.com`, `demo2@example.com`, `demo3@example.com`, `demo4@example.com`, `demo5@example.com`, `demo6@example.com` and `demo7@example.com` reads the participation
    Then each gives "not taking part" and no public display name

  @AC-067 @FR-031 @US6-AS8
  Scenario: A demo account whose public display name is taken is not created
    Given the earlier demo tasks run at 2026-11-30T10:00:00Z
    And the registered user `rival-X067@example.com`, who at 2026-11-30T10:00:00Z took part as "demo ada", which gave "You take part in community comparison."
    When demo community loading runs at 2026-11-30T10:00:00Z with the demo password `example2026`
    Then its results contain (demo8@example.com, public display name already taken) and no other result for `demo8@example.com`
    And for each of `demo9@example.com`, `demo10@example.com`, `demo11@example.com`, `demo12@example.com`, `demo13@example.com`, `demo14@example.com` and `demo15@example.com`, its results contain (email, created), (email, demo goals added) and (email, demo records added), in this order
    And the anonymous visitor's registration of `demo8@example.com` with the password `walking42` at 2026-11-30T10:00:00Z succeeds

  @AC-068 @FR-031
  Scenario: A goal on a catalog habit that is not Published is left out
    Given the earlier demo tasks run at 2026-11-30T10:00:00Z
    And the administrator `admin-X068@example.com`, who at 2026-11-30T10:00:00Z unpublished the catalog habit `Yoga` with confirmation
    When demo community loading runs at 2026-11-30T10:00:00Z with the demo password `example2026`
    Then for each of `demo8@example.com` to `demo15@example.com`, its results contain (email, created), (email, demo goals added) and (email, demo records added), in this order
    And the bands read at 2026-11-30T10:00:00Z give "90%+" listing exactly "Demo Ada"; "70%+" exactly "Demo Ben"; "50%+" exactly "Demo Cleo", "Demo Dan"; "Below 50%" exactly "Demo Eva", "Demo Finn"
    And the band summary read at 2026-11-30T10:00:00Z gives 90%+: 1, 70%+: 1, 50%+: 2, Below 50%: 2
    And the catalog habit performance list read at 2026-11-30T10:00:00Z does not contain `Yoga` and contains `Reading` with the band "50%+" and the contributor count 6
    # Without the Yoga goals: "Demo Ada" 28 of 28, "Demo Ben" 25 of 28 (89.29%), "Demo Cleo" 19 of 28 (67.86%), "Demo
    # Dan" 34 of 56 (60.71%), "Demo Eva" 7 of 28, "Demo Finn" 20 of 56. Had the Yoga goals been created on the
    # Unpublished habit, they would still count in the bands (FR-013) and the bands would be those of AC-061.

  @AC-069 @FR-012
  Scenario: A catalog habit published again shows its performance again
    Given the participant "AdaX069" (`ada-X069@example.com`) with a daily goal on `YogaX069` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "BenX069" (`ben-X069@example.com`) with a daily goal on `YogaX069` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "CleoX069" (`cleo-X069@example.com`) with a daily goal on `YogaX069` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "DanX069" (`dan-X069@example.com`) with a daily goal on `YogaX069` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the participant "EvaX069" (`eva-X069@example.com`) with a daily goal on `YogaX069` started 2026-11-18 and Yes on 2026-11-18 to 2026-11-27
    And the item's administrator, who at 2026-11-29T10:00:00Z unpublished the catalog habit `YogaX069` with confirmation
    When at 2026-11-29T11:00:00Z the item's administrator publishes the catalog habit `YogaX069` again (slice 2)
    Then the performance of `YogaX069` read at 2026-11-30T12:00:00Z gives the band "90%+" and the contributor count 5
    And the catalog habit performance list read at 2026-11-30T12:00:00Z contains `YogaX069` with the band "90%+" and the contributor count 5

  @AC-070 @FR-002
  Scenario: A public display name may equal another account's account name
    Given the registered user `hidden-X070@example.com` with the name "Hidden PersonX070"
    And the registered user `other-X070@example.com`
    When `other-X070@example.com` takes part as "Hidden PersonX070"
    Then the result is "You take part in community comparison."
    And reading the participation of `other-X070@example.com` gives "taking part" and the public display name "Hidden PersonX070"

  @AC-071 @FR-008
  Scenario: Each result is judged by the settings of its date
    Given the participant "SamX071" (`sam-X071@example.com`), who at 2026-11-18T08:00:00Z created a goal on the catalog habit `ReadingX071` with Build, count 10 `pages`, 1 time per day, the start date 2026-11-18 and no name
    And at 2026-11-23T10:00:00Z `sam-X071@example.com` changes the settings of the goal to Build, count 20 `pages`, 1 time per day
    And at 2026-11-28T09:00:00Z `sam-X071@example.com` records 15 for each date from 2026-11-18 to 2026-11-27
    When the anonymous visitor reads the bands
    Then "SamX071" is in "50%+"
    # The new settings apply from 2026-11-24: 2026-11-18 to 2026-11-23 are Met (15 of at least 10), 2026-11-24 to
    # 2026-11-27 Failed (15 below 20), 6 of 10. Judging every date by the latest settings would give 0 of 10 ("Below
    # 50%"), by the first settings 10 of 10 ("90%+").

  @AC-072 @FR-031
  Scenario: An existing demo email is left unchanged and the other demo accounts are still created
    Given the earlier demo tasks run at 2026-11-30T10:00:00Z
    And the registered user `demo9@example.com`, registered and signed in at 2026-11-30T10:00:00Z after the earlier demo tasks
    When demo community loading runs at 2026-11-30T10:00:00Z with the demo password `example2026`
    Then its results contain (demo9@example.com, already exists) and no other result for `demo9@example.com`
    And for each of `demo8@example.com`, `demo10@example.com`, `demo11@example.com`, `demo12@example.com`, `demo13@example.com`, `demo14@example.com` and `demo15@example.com`, its results contain (email, created), (email, demo goals added) and (email, demo records added), in this order
    And sign-in with `demo9@example.com` and `walking42` at 2026-11-30T10:00:00Z still succeeds
    And reading the participation of `demo9@example.com` gives "not taking part" and no public display name
    And the goals overview of `demo9@example.com` (slice 6's overview use case) read at 2026-11-30T10:00:00Z holds no goal
    And the bands read at 2026-11-30T10:00:00Z give "90%+" listing exactly "Demo Ada"; "70%+" exactly "Demo Cleo", "Demo Dan"; "50%+" exactly "Demo Eva"; "Below 50%" exactly "Demo Finn"
    And the catalog habit performance list read at 2026-11-30T10:00:00Z contains `Yoga` with "Insufficient community data", no band and no contributor count, and `Reading` with the band "50%+" and the contributor count 5
    # Without "Demo Ben": "Yoga" has 4 contributors; "Reading" has 28, 19, 20, 7 and 10 of 28, mean 60%.
