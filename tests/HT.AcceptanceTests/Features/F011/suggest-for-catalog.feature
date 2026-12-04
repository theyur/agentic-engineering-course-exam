@F011
Feature: Suggest for catalog

  @AC-001 @FR-001 @FR-004 @FR-006 @US1-AS1
  Scenario: Suggesting a custom habit succeeds and leaves the habit unchanged
    Given the registered user `bohdan-X001@example.com`
    And the custom habit `Cold showerX001` (Body, Build, `droplet`, "At least 1 minute of cold water at the end of a shower.") of `bohdan-X001@example.com`
    When at 2026-12-01T09:00:00Z `bohdan-X001@example.com` suggests `Cold showerX001` with the message "Many of my friends try this."
    Then suggesting succeeds
    And `bohdan-X001@example.com` lists the custom habits: `Cold showerX001` has the category Body, the intent Build, the icon `droplet`, the description "At least 1 minute of cold water at the end of a shower." and the suggestion state "Suggested"
    And `bohdan-X001@example.com` reads the custom habit `Cold showerX001`: the same fields and the suggestion state "Suggested"

  @AC-002 @FR-001 @FR-010 @US1-AS1
  Scenario: The queue entry carries the copy, the message and the date
    Given the registered user `bohdan-X002@example.com`
    And the custom habit `Cold showerX002` (Body, Build, `droplet`, "At least 1 minute of cold water at the end of a shower.") of `bohdan-X002@example.com`
    And the item's administrator
    When at 2026-12-01T09:00:00Z `bohdan-X002@example.com` suggests `Cold showerX002` with the message "Many of my friends try this."
    Then the item's administrator lists the queue: the queue entry `Cold showerX002` gives the category Body, the intent Build, the icon `droplet`, the description "At least 1 minute of cold water at the end of a shower.", the message "Many of my friends try this." and the date `2026-12-01T09:00:00Z`

  @AC-003 @FR-001 @US1-AS2
  Scenario Outline: A missing, empty or blank message sends the suggestion with no message
    Given the registered user `bohdan-X003R<n>@example.com`
    And the custom habit `Cold showerX003R<n>` of `bohdan-X003R<n>@example.com`
    And the item's administrator
    When at 2026-12-01T09:00:00Z `bohdan-X003R<n>@example.com` suggests `Cold showerX003R<n>` <message>
    Then suggesting succeeds
    And the item's administrator lists the queue: the queue entry `Cold showerX003R<n>` gives no message

    Examples:
      | n  | message                  |
      | 01 | with no message          |
      | 02 | with the message ""      |
      | 03 | with the message "   "   |

  @AC-004 @FR-001
  Scenario: The message is sent trimmed
    Given the registered user `bohdan-X004@example.com`
    And the custom habit `Cold showerX004` of `bohdan-X004@example.com`
    And the item's administrator
    When at 2026-12-01T09:00:00Z `bohdan-X004@example.com` suggests `Cold showerX004` with the message "  Useful for anyone.  "
    Then suggesting succeeds
    And the item's administrator lists the queue: the queue entry `Cold showerX004` gives the message "Useful for anyone."

  @AC-005 @FR-002 @US1-AS3
  Scenario Outline: A message of 500 characters after trimming is sent, one of 501 is refused
    Given the registered user `bohdan-X005R<n>@example.com`
    And the custom habit `Cold showerX005R<n>` of `bohdan-X005R<n>@example.com`
    And the item's administrator
    When at 2026-12-01T09:00:00Z `bohdan-X005R<n>@example.com` suggests `Cold showerX005R<n>` with the message <message>
    Then the result is <result>
    And `bohdan-X005R<n>@example.com` lists the custom habits: `Cold showerX005R<n>` has <state>
    And the item's administrator lists the queue: <queue>

    Examples:
      | n  | message                         | result                                          | state                            | queue                                                           |
      | 01 | `a`×500                         | suggesting succeeds                             | the suggestion state "Suggested" | the queue entry `Cold showerX005R01` gives the message `a`×500 |
      | 02 | two spaces, `a`×500, two spaces | suggesting succeeds                             | the suggestion state "Suggested" | the queue entry `Cold showerX005R02` gives the message `a`×500 |
      | 03 | `a`×501                         | "The message can have at most 500 characters." | no suggestion state              | the queue does not list `Cold showerX005R03`                    |

  @AC-006 @FR-003 @FR-007 @US1-AS4
  Scenario: A custom habit with a waiting suggestion cannot be suggested again
    Given the registered user `bohdan-X006@example.com`
    And the custom habit `Cold showerX006` of `bohdan-X006@example.com`
    And the item's administrator
    And `bohdan-X006@example.com` suggested `Cold showerX006` at 2026-12-01T09:00:00Z with the message "First."
    When at 2026-12-02T09:00:00Z `bohdan-X006@example.com` suggests `Cold showerX006` with the message "Second."
    Then the result is "This custom habit is already waiting for review."
    And the item's administrator lists the queue: it has exactly one entry with the name `Cold showerX006`, with the message "First." and the date `2026-12-01T09:00:00Z`
    And `bohdan-X006@example.com` lists the custom habits: `Cold showerX006` has the suggestion state "Suggested"

  @AC-007 @FR-006 @US1-AS5
  Scenario: A custom habit that was never suggested has no suggestion state
    Given the registered user `bohdan-X007@example.com`
    And the custom habit `Cold showerX007` of `bohdan-X007@example.com`
    When `bohdan-X007@example.com` lists the custom habits
    Then `Cold showerX007` has no suggestion state
    And `bohdan-X007@example.com` reads the custom habit `Cold showerX007`: it has no suggestion state

  @AC-008 @FR-003 @FR-006 @US1-AS6
  Scenario Outline: After a decision the habit can be suggested again with its current fields
    Given the registered user `bohdan-X008R<n>@example.com`
    And the custom habit `Cold showerX008R<n>` (Body, Build, `droplet`, "First text.") of `bohdan-X008R<n>@example.com`
    And the item's administrator
    And `bohdan-X008R<n>@example.com` suggested `Cold showerX008R<n>` at 2026-12-01T09:00:00Z
    And at 2026-12-02T09:00:00Z the item's administrator <first decision>
    And `bohdan-X008R<n>@example.com` edits the custom habit `Cold showerX008R<n>` to the description "Second text."
    When at 2026-12-03T09:00:00Z `bohdan-X008R<n>@example.com` suggests `Cold showerX008R<n>` with no message
    Then suggesting succeeds
    And `bohdan-X008R<n>@example.com` lists the custom habits: `Cold showerX008R<n>` has the suggestion state "Suggested"
    And the item's administrator lists the queue: the queue entry `Cold showerX008R<n>` gives the description "Second text." and the date `2026-12-03T09:00:00Z`
    And the item's administrator lists the history: it lists `Cold showerX008R<n>` with the description "First text." and the decision <first state>

    Examples:
      | n  | first decision                                                                      | first state            |
      | 01 | approves `Cold showerX008R01` with the name changed to `Cold showersX008R01`        | "Published in catalog" |
      | 02 | saves `Cold showerX008R02` as a draft with the name changed to `Cold showersX008R02` | "Accepted"             |
      | 03 | rejects `Cold showerX008R03` with no reason                                         | "Not accepted"         |

  @AC-009 @FR-007 @US1-AS7
  Scenario Outline: Another user's custom habit, a catalog habit or an unknown identifier cannot be suggested
    Given the registered user `bohdan-X009R<n>@example.com`
    And the registered user `other-X009R<n>@example.com`
    And the custom habit `Other habitX009R<n>` of `other-X009R<n>@example.com`
    And the item's administrator
    And the catalog habit `Catalog habitX009R<n>`
    When `bohdan-X009R<n>@example.com` suggests <identifier> with the message "Please add it."
    Then the result is "This custom habit does not exist."
    And the item's administrator lists the queue: it does not list `Other habitX009R<n>` or `Catalog habitX009R<n>`
    And `other-X009R<n>@example.com` lists the custom habits: `Other habitX009R<n>` has no suggestion state

    Examples:
      | n  | identifier                                                       |
      | 01 | the identifier of `Other habitX009R01`                           |
      | 02 | the identifier of the catalog habit `Catalog habitX009R02`       |
      | 03 | an identifier that the test creates and that belongs to no habit |

  @AC-010 @FR-007 @US1-AS8
  Scenario Outline: An administrator and an anonymous visitor cannot suggest
    Given the registered user `bohdan-X010R<n>@example.com`
    And the custom habit `Cold showerX010R<n>` of `bohdan-X010R<n>@example.com`
    And the item's administrator
    When <actor> suggests <identifier> with no message
    Then the result is <result>
    And the item's administrator lists the queue: it does not list `Cold showerX010R<n>`
    And `bohdan-X010R<n>@example.com` lists the custom habits: `Cold showerX010R<n>` has no suggestion state

    Examples:
      | n  | actor                    | identifier                                                       | result                                    |
      | 01 | the item's administrator | the identifier of `Cold showerX010R01`                           | "Custom habits are for registered users." |
      | 02 | the item's administrator | an identifier that the test creates and that belongs to no habit | "Custom habits are for registered users." |
      | 03 | the anonymous visitor    | the identifier of `Cold showerX010R03`                           | "You are not signed in."                  |

  @AC-011 @FR-002 @FR-007
  Scenario Outline: Suggesting checks in the order of FR-007
    Given the registered user `bohdan-X011R<n>@example.com`
    And the custom habit `Cold showerX011R<n>` of `bohdan-X011R<n>@example.com`
    And the registered user `other-X011R<n>@example.com`
    And the custom habit `Other habitX011R<n>` of `other-X011R<n>@example.com`
    And the item's administrator
    And `bohdan-X011R<n>@example.com` suggested `Cold showerX011R<n>` at 2026-12-01T09:00:00Z
    When <actor> suggests <identifier> with the message `a`×501
    Then the result is <result>

    Examples:
      | n  | actor                        | identifier                             | result                                          |
      | 01 | the anonymous visitor        | the identifier of `Cold showerX011R01` | "You are not signed in."                        |
      | 02 | the item's administrator     | the identifier of `Cold showerX011R02` | "Custom habits are for registered users."       |
      | 03 | `bohdan-X011R03@example.com` | the identifier of `Other habitX011R03` | "This custom habit does not exist."             |
      | 04 | `bohdan-X011R04@example.com` | the identifier of `Cold showerX011R04` | "The message can have at most 500 characters." |

  @AC-012 @FR-004
  Scenario: A custom habit used by a goal can be suggested, and its goal stays on it
    Given the registered user `bohdan-X012@example.com`
    And the custom habit `Cold showerX012` of `bohdan-X012@example.com`
    And a daily goal on the custom habit `Cold showerX012`, created at the setup time
    When at 2026-12-01T09:00:00Z `bohdan-X012@example.com` suggests `Cold showerX012` with no message
    Then suggesting succeeds
    And `bohdan-X012@example.com` reads the goal: it is based on the custom habit `Cold showerX012`

  @AC-013 @FR-001 @FR-010 @US2-AS1
  Scenario: The queue lists waiting suggestions oldest first, with their fields
    Given the registered user `bohdan-X013@example.com`
    And the custom habit `Cold showerX013` (Body, Build, `droplet`, "At least 1 minute of cold water at the end of a shower.") of `bohdan-X013@example.com`
    And the registered user `ivo-X013@example.com`
    And the custom habit `Late snacksX013` (Health, Reduce, `smartphone`) of `ivo-X013@example.com`
    And the item's administrator
    And `bohdan-X013@example.com` suggested `Cold showerX013` at 2026-12-01T10:00:00Z with the message "Many of my friends try this."
    And `ivo-X013@example.com` suggested `Late snacksX013` at 2026-12-01T09:00:00Z with no message
    When the item's administrator lists the queue
    Then `Late snacksX013` comes before `Cold showerX013`
    And the queue entry `Late snacksX013` gives the category Health, the intent Reduce, the icon `smartphone`, no description, no message and the date `2026-12-01T09:00:00Z`
    And the queue entry `Cold showerX013` gives the category Body, the intent Build, the icon `droplet`, the description "At least 1 minute of cold water at the end of a shower.", the message "Many of my friends try this." and the date `2026-12-01T10:00:00Z`

  @AC-014 @FR-010
  Scenario: Two suggestions with the same date are listed in the order they were sent
    Given the registered user `bohdan-X014@example.com`
    And the custom habits `FirstX014` and `SecondX014` of `bohdan-X014@example.com`
    And the item's administrator
    And `bohdan-X014@example.com` suggested `FirstX014` at 2026-12-01T09:00:00Z
    And `bohdan-X014@example.com` suggested `SecondX014` at 2026-12-01T09:00:00Z
    When the item's administrator lists the queue
    Then `FirstX014` comes before `SecondX014`

  @AC-015 @FR-010 @FR-022 @US2-AS2
  Scenario Outline: Reading a waiting suggestion gives the sender's account name or email and nothing else of the account
    Given the registered user <sender email> <name>
    And the custom habit `Cold showerX015R<n>` (Body, Build, `droplet`, "At least 1 minute of cold water at the end of a shower.") of <sender email>
    And a daily goal on the custom habit `Cold showerX015R<n>`, created at 2026-11-20T08:00:00Z
    And the goal's owner records Yes for 2026-11-20 with the note "Felt greatX015R<n>."
    And the item's administrator
    And <sender email> suggested `Cold showerX015R<n>` at 2026-12-01T09:00:00Z with the message "Many of my friends try this."
    When the item's administrator reads the waiting suggestion `Cold showerX015R<n>`
    Then it gives the name `Cold showerX015R<n>`, the category Body, the intent Build, the icon `droplet`, the description "At least 1 minute of cold water at the end of a shower.", the message "Many of my friends try this.", the date `2026-12-01T09:00:00Z` and the sender <sender>
    And it gives no identifier of the custom habit `Cold showerX015R<n>`, no goal, no record, no note, no consistency and nothing about whether goals use the custom habit
    And no text it gives contains "Felt greatX015R<n>."

    Examples:
      | n  | sender email                 | name                            | sender                       |
      | 01 | `bohdan-X015R01@example.com` | with the name "Bohdan X015R01" | "Bohdan X015R01"             |
      | 02 | `bohdan-X015R02@example.com` | with no name                    | `bohdan-X015R02@example.com` |

  @AC-016 @FR-010
  Scenario: The sender is the account name at the read
    Given the registered user `bohdan-X016@example.com` with the name "Bohdan X016"
    And the custom habit `Cold showerX016` of `bohdan-X016@example.com`
    And the item's administrator
    And `bohdan-X016@example.com` suggested `Cold showerX016` at 2026-12-01T09:00:00Z
    And at 2026-12-02T09:00:00Z `bohdan-X016@example.com` changes the account name to "Bo X016"
    When the item's administrator reads the waiting suggestion `Cold showerX016`
    Then it gives the sender "Bo X016"

  @AC-017 @FR-011 @FR-015 @FR-017 @US2-AS3
  Scenario Outline: A decided suggestion leaves the queue and is listed in the history
    Given the registered user `bohdan-X017R<n>@example.com`
    And the custom habit `Cold showerX017R<n>` of `bohdan-X017R<n>@example.com`
    And the item's administrator
    And `bohdan-X017R<n>@example.com` suggested `Cold showerX017R<n>` at 2026-12-01T09:00:00Z
    When at 2026-12-02T09:00:00Z the item's administrator <decision>
    Then it succeeds
    And the item's administrator lists the queue: it does not list `Cold showerX017R<n>`
    And the item's administrator lists the history: it lists `Cold showerX017R<n>` with the decision <state> and the date decided `2026-12-02T09:00:00Z`
    And `bohdan-X017R<n>@example.com` lists the custom habits: `Cold showerX017R<n>` has the suggestion state <state>

    Examples:
      | n  | decision                                    | state                  |
      | 01 | approves `Cold showerX017R01`               | "Published in catalog" |
      | 02 | saves `Cold showerX017R02` as a draft       | "Accepted"             |
      | 03 | rejects `Cold showerX017R03` with no reason | "Not accepted"         |

  @AC-018 @FR-005 @US2-AS4
  Scenario: Editing the custom habit does not change a suggestion already sent
    Given the registered user `bohdan-X018@example.com`
    And the custom habit `Cold showerX018` (Body, Build, `droplet`, "At least 1 minute of cold water at the end of a shower.") of `bohdan-X018@example.com`
    And the item's administrator
    And `bohdan-X018@example.com` suggested `Cold showerX018` at 2026-12-01T09:00:00Z
    When at 2026-12-02T09:00:00Z `bohdan-X018@example.com` edits the custom habit `Cold showerX018` to the name `Warm bathX018`, the category Health, the intent Reduce, the icon `smartphone` and the description "Changed."
    Then the item's administrator lists the queue: the queue entry `Cold showerX018` gives the category Body, the intent Build, the icon `droplet` and the description "At least 1 minute of cold water at the end of a shower."
    And the queue does not list `Warm bathX018`
    And `bohdan-X018@example.com` lists the custom habits: `Warm bathX018` has the suggestion state "Suggested"

  @AC-019 @FR-005 @FR-011 @US2-AS5 @US2-AS10
  Scenario: Deleting the custom habit while its suggestion waits deletes the suggestion
    Given the registered user `bohdan-X019@example.com`
    And the custom habit `Cold showerX019` of `bohdan-X019@example.com`
    And the item's administrator
    And `bohdan-X019@example.com` suggested `Cold showerX019` at 2026-12-01T09:00:00Z with the message "Many of my friends try this."
    And the item's administrator lists the queue and takes the identifier of the queue entry `Cold showerX019`
    When at 2026-12-02T09:00:00Z `bohdan-X019@example.com` deletes the custom habit `Cold showerX019`
    Then the item's administrator lists the queue: it does not list `Cold showerX019`
    And the item's administrator reads the waiting suggestion with that identifier, which gives "This suggestion is not waiting for review."
    And the item's administrator lists the history: it does not list `Cold showerX019`
    And `bohdan-X019@example.com` lists the custom habits: it does not list `Cold showerX019`

  @AC-020 @FR-016 @US2-AS6
  Scenario Outline: A registered user and an anonymous visitor cannot list or read the queue
    Given the registered user `bohdan-X020R<n>@example.com`
    When <actor> <action>
    Then the result is <result>

    Examples:
      | n  | actor                        | action                                                  | result                                        |
      | 01 | `bohdan-X020R01@example.com` | lists the queue                                         | "Only administrators can manage the catalog." |
      | 02 | `bohdan-X020R02@example.com` | reads the waiting suggestion with an unknown identifier | "Only administrators can manage the catalog." |
      | 03 | the anonymous visitor        | lists the queue                                         | "You are not signed in."                      |
      | 04 | the anonymous visitor        | reads the waiting suggestion with an unknown identifier | "You are not signed in."                      |

  @AC-021 @FR-011 @US2-AS7
  Scenario Outline: Reading an identifier that belongs to no waiting suggestion is refused
    Given the registered user `bohdan-X021R<n>@example.com`
    And the custom habit `Cold showerX021R<n>` of `bohdan-X021R<n>@example.com`
    And the item's administrator
    And `bohdan-X021R<n>@example.com` suggested `Cold showerX021R<n>` at 2026-12-01T09:00:00Z
    And the item's administrator lists the queue and takes the identifier of the queue entry `Cold showerX021R<n>`
    And <before>
    When the item's administrator reads the waiting suggestion with <identifier>
    Then the result is "This suggestion is not waiting for review."

    Examples:
      | n  | before                                                                                         | identifier            |
      | 01 | nothing else happened                                                                          | an unknown identifier |
      | 02 | at 2026-12-02T09:00:00Z the item's administrator rejected `Cold showerX021R02` with no reason | that identifier       |

  @AC-022 @FR-017 @US2-AS9
  Scenario: The history lists decided suggestions latest decision first, with their fields, sender, message, dates, decision and reason
    Given the registered user `hana-X022@example.com` with the name "Hana X022"
    And the custom habits `Morning stretchX022` (Body, Build, `person-standing`, "Stretch for five minutes."), `Plant waterX022` (Home, Build, `sprout`) and `Lake swimX022` (Body, Build, `droplet`) of `hana-X022@example.com`
    And the item's administrator
    And `hana-X022@example.com` suggested `Morning stretchX022` at 2026-12-01T09:00:00Z with the message "Good for desk workers."
    And `hana-X022@example.com` suggested `Plant waterX022` at 2026-12-01T10:00:00Z with no message
    And `hana-X022@example.com` suggested `Lake swimX022` at 2026-12-01T11:00:00Z with no message
    And at 2026-12-02T09:00:00Z the item's administrator approved `Morning stretchX022`
    And at 2026-12-03T09:00:00Z the item's administrator saved `Plant waterX022` as a draft
    And at 2026-12-04T09:00:00Z the item's administrator rejected `Lake swimX022` with the reason "Too close to Swimming."
    When the item's administrator lists the history
    Then `Lake swimX022` comes before `Plant waterX022`, and `Plant waterX022` comes before `Morning stretchX022`
    And the history entry `Lake swimX022` gives the category Body, the intent Build, the icon `droplet`, no description, the sender "Hana X022", no message, the date sent `2026-12-01T11:00:00Z`, the decision "Not accepted", the date decided `2026-12-04T09:00:00Z` and the reason "Too close to Swimming."
    And the history entry `Plant waterX022` gives the category Home, the intent Build, the icon `sprout`, no description, the sender "Hana X022", no message, the date sent `2026-12-01T10:00:00Z`, the decision "Accepted", the date decided `2026-12-03T09:00:00Z` and no reason
    And the history entry `Morning stretchX022` gives the category Body, the intent Build, the icon `person-standing`, the description "Stretch for five minutes.", the sender "Hana X022", the message "Good for desk workers.", the date sent `2026-12-01T09:00:00Z`, the decision "Published in catalog", the date decided `2026-12-02T09:00:00Z` and no reason

  @AC-023 @FR-005 @FR-017 @US2-AS10
  Scenario: A decided suggestion stays in the history, unchanged, when its custom habit is edited and deleted
    Given the registered user `bohdan-X023@example.com` with the name "Bohdan X023"
    And the custom habit `Cold showerX023` (Body, Build, `droplet`, "At least 1 minute of cold water at the end of a shower.") of `bohdan-X023@example.com`
    And the item's administrator
    And `bohdan-X023@example.com` suggested `Cold showerX023` at 2026-12-01T09:00:00Z with the message "Many of my friends try this."
    And at 2026-12-02T09:00:00Z the item's administrator rejected `Cold showerX023` with the reason "Not now."
    And at 2026-12-03T09:00:00Z `bohdan-X023@example.com` edits the custom habit `Cold showerX023` to the name `Warm bathX023` and the description "Changed."
    When at 2026-12-03T10:00:00Z `bohdan-X023@example.com` deletes the custom habit `Warm bathX023`
    Then the item's administrator lists the history: the history entry `Cold showerX023` gives the category Body, the intent Build, the icon `droplet`, the description "At least 1 minute of cold water at the end of a shower.", the sender "Bohdan X023", the message "Many of my friends try this.", the decision "Not accepted" and the reason "Not now."
    And the history does not list `Warm bathX023`
    And `bohdan-X023@example.com` lists the custom habits: it does not list `Warm bathX023`

  @AC-024 @FR-005 @FR-017
  Scenario: Deleting a habit with a decided and a waiting suggestion keeps only the decided one
    Given the registered user `bohdan-X024@example.com`
    And the custom habit `Cold showerX024` of `bohdan-X024@example.com`
    And the item's administrator
    And `bohdan-X024@example.com` suggested `Cold showerX024` at 2026-12-01T09:00:00Z with the message "First try."
    And at 2026-12-02T09:00:00Z the item's administrator rejected `Cold showerX024` with no reason
    And `bohdan-X024@example.com` suggested `Cold showerX024` at 2026-12-03T09:00:00Z with the message "Second try."
    When at 2026-12-03T10:00:00Z `bohdan-X024@example.com` deletes the custom habit `Cold showerX024`
    Then the item's administrator lists the queue: it does not list `Cold showerX024`
    And the item's administrator lists the history: it has exactly one entry with the name `Cold showerX024`, with the message "First try." and the decision "Not accepted"

  @AC-025 @FR-017 @US2-AS11
  Scenario Outline: A registered user and an anonymous visitor cannot list the history
    Given the registered user `bohdan-X025R<n>@example.com`
    When <actor> lists the history
    Then the result is <result>

    Examples:
      | n  | actor                        | result                                        |
      | 01 | `bohdan-X025R01@example.com` | "Only administrators can manage the catalog." |
      | 02 | the anonymous visitor        | "You are not signed in."                      |

  @AC-026 @FR-006 @FR-012 @FR-015 @US3-AS1
  Scenario: Approve and publish creates a Published catalog habit with the edited fields
    Given the registered user `bohdan-X026@example.com`
    And the custom habit `Cold showerX026` (Body, Build, `droplet`, "At least 1 minute of cold water at the end of a shower.") of `bohdan-X026@example.com`
    And the item's administrator
    And `bohdan-X026@example.com` suggested `Cold showerX026` at 2026-12-01T09:00:00Z
    When at 2026-12-02T09:00:00Z the item's administrator approves `Cold showerX026` with the name changed to `Cold showersX026` and the suggested starting goals ((Build, yes/no, 1 time per day, marked))
    Then it succeeds
    And the anonymous visitor browses the catalog: it contains `Cold showersX026`
    And the anonymous visitor reads the details of `Cold showersX026`: the category Body, the intent Build, the icon `droplet`, the description "At least 1 minute of cold water at the end of a shower." and one suggested starting goal, marked for the card, with the text "once a day"
    And the administrator's catalog list gives `Cold showersX026` the state Published
    And the item's administrator lists the queue: it does not list `Cold showerX026`
    And `bohdan-X026@example.com` lists the custom habits: `Cold showerX026` has the suggestion state "Published in catalog"

  @AC-027 @FR-014 @US3-AS2
  Scenario: Approval leaves the suggester's custom habit and goal unchanged and private
    Given the registered user `bohdan-X027@example.com`
    And the custom habit `Cold showerX027` (Body, Build, `droplet`, "At least 1 minute of cold water at the end of a shower.") of `bohdan-X027@example.com`
    And a daily goal on the custom habit `Cold showerX027`, created at the setup time
    And the registered user `other-X027@example.com`
    And the item's administrator
    And `bohdan-X027@example.com` suggested `Cold showerX027` at 2026-12-01T09:00:00Z
    When at 2026-12-02T09:00:00Z the item's administrator approves `Cold showerX027` with the name changed to `Cold showersX027`
    Then `bohdan-X027@example.com` lists the custom habits: `Cold showerX027` has the category Body, the intent Build, the icon `droplet` and the description "At least 1 minute of cold water at the end of a shower."
    And `bohdan-X027@example.com` reads the goal: it is based on the custom habit `Cold showerX027`, not on the catalog habit `Cold showersX027`
    And the anonymous visitor searches the catalog for "Cold showerX027": no catalog habit has the name `Cold showerX027`
    And `other-X027@example.com` reads the custom habit with the identifier of `Cold showerX027`, which gives "This custom habit does not exist."

  @AC-028 @FR-014 @US3-AS3
  Scenario: The new catalog habit shows nothing about who suggested it
    Given the registered user `bohdan-X028@example.com` with the name "Bohdan X028"
    And the custom habit `Cold showerX028` of `bohdan-X028@example.com`
    And a daily goal on the custom habit `Cold showerX028`, created at the setup time
    And the item's administrator
    And `bohdan-X028@example.com` suggested `Cold showerX028` at 2026-12-01T09:00:00Z with the message "Many of my friends tryX028."
    When at 2026-12-02T09:00:00Z the item's administrator approves `Cold showerX028` with the name changed to `Cold showersX028`
    Then the anonymous visitor reads the details of `Cold showersX028`: no text it gives contains "Bohdan X028", `bohdan-X028@example.com` or "Many of my friends tryX028."

  @AC-029 @FR-014 @US3-AS4
  Scenario: Approval does not make the suggester's custom-habit goal count in the community figures
    Given the registered user `hana-X029@example.com` in `UTC`
    And the custom habit `Cold showerX029` of `hana-X029@example.com`
    And `hana-X029@example.com` takes part as "Hana X029"
    And a daily goal on the custom habit `Cold showerX029`, created at 2026-11-20T08:00:00Z
    And the goal's owner records Yes for each date from 2026-11-20 to 2026-12-01 with no note
    And the item's administrator
    And `hana-X029@example.com` suggested `Cold showerX029` at 2026-12-02T09:00:00Z
    When at 2026-12-04T10:00:00Z the item's administrator approves `Cold showerX029` with the name changed to `Cold showersX029`
    Then the anonymous visitor reads the bands: "Hana X029" is in no band
    And the anonymous visitor reads the performance of `Cold showersX029`: "Insufficient community data", with no band and no contributor count
    And `hana-X029@example.com` reads the goal: it is based on the custom habit `Cold showerX029`
    # 12 daily results from 2026-11-20 to 2026-12-01 are final at the read time and all Yes; if the goal counted, "Hana
    # X029" would be in "90%+" (SPEC §7.2).

  @AC-030 @FR-006 @FR-012 @FR-015 @US3-AS5
  Scenario: Save as draft creates a Draft catalog habit outside the public catalog
    Given the registered user `bohdan-X030@example.com`
    And the custom habit `Cold showerX030` (Body, Build, `droplet`) of `bohdan-X030@example.com`
    And the item's administrator
    And `bohdan-X030@example.com` suggested `Cold showerX030` at 2026-12-01T09:00:00Z
    When at 2026-12-02T09:00:00Z the item's administrator saves `Cold showerX030` as a draft with the description changed to "Edited by the administrator."
    Then it succeeds
    And the administrator's catalog list gives `Cold showerX030` the state Draft, the category Body, the intent Build, the icon `droplet` and the description "Edited by the administrator."
    And the anonymous visitor browses the catalog: it does not contain `Cold showerX030`
    And the item's administrator lists the queue: it does not list `Cold showerX030`
    And `bohdan-X030@example.com` lists the custom habits: `Cold showerX030` has the suggestion state "Accepted" and no description

  @AC-031 @FR-006 @FR-012 @FR-015 @US3-AS6
  Scenario Outline: Reject creates no catalog habit and shows "Not accepted" with the reason
    Given the registered user `bohdan-X031R<n>@example.com`
    And the custom habit `Cold showerX031R<n>` of `bohdan-X031R<n>@example.com`
    And the item's administrator
    And `bohdan-X031R<n>@example.com` suggested `Cold showerX031R<n>` at 2026-12-01T09:00:00Z
    When at 2026-12-02T09:00:00Z the item's administrator rejects `Cold showerX031R<n>` <reason>
    Then it succeeds
    And the administrator's catalog list has no catalog habit `Cold showerX031R<n>`
    And the item's administrator lists the queue: it does not list `Cold showerX031R<n>`
    And `bohdan-X031R<n>@example.com` lists the custom habits: `Cold showerX031R<n>` has the suggestion state <state>

    Examples:
      | n  | reason                                   | state                                                  |
      | 01 | with the reason "Too close to Swimming." | "Not accepted" with the reason "Too close to Swimming." |
      | 02 | with no reason                           | "Not accepted" with no reason                          |

  @AC-032 @FR-006 @FR-012 @US3-AS7
  Scenario Outline: The reason is trimmed, a blank one means none, and one of 501 characters is refused
    Given the registered user `bohdan-X032R<n>@example.com`
    And the custom habit `Cold showerX032R<n>` of `bohdan-X032R<n>@example.com`
    And the item's administrator
    And `bohdan-X032R<n>@example.com` suggested `Cold showerX032R<n>` at 2026-12-01T09:00:00Z
    When at 2026-12-02T09:00:00Z the item's administrator rejects `Cold showerX032R<n>` <reason>
    Then the result is <result>
    And `bohdan-X032R<n>@example.com` lists the custom habits: `Cold showerX032R<n>` has the suggestion state <state>
    And the item's administrator lists the queue: <queue>

    Examples:
      | n  | reason                                         | result                                         | state                                                  | queue                                 |
      | 01 | with the reason "   "                          | succeeds                                       | "Not accepted" with no reason                          | it does not list `Cold showerX032R01` |
      | 02 | with the reason "  Too close to Swimming.  "   | succeeds                                       | "Not accepted" with the reason "Too close to Swimming." | it does not list `Cold showerX032R02` |
      | 03 | with the reason `a`×500                        | succeeds                                       | "Not accepted" with the reason `a`×500                 | it does not list `Cold showerX032R03` |
      | 04 | with the reason two spaces, `a`×500, two spaces | succeeds                                       | "Not accepted" with the reason `a`×500                 | it does not list `Cold showerX032R04` |
      | 05 | with the reason `a`×501                        | "The reason can have at most 500 characters." | "Suggested"                                            | it lists `Cold showerX032R05`         |

  @AC-033 @FR-013 @US3-AS8
  Scenario Outline: Approve and Save as draft refuse a name that a catalog habit in any state has, ignoring case
    Given the registered user `bohdan-X033R<n>@example.com`
    And the custom habit `Cold showerX033R<n>` of `bohdan-X033R<n>@example.com`
    And the item's administrator
    And <catalog habit>
    And `bohdan-X033R<n>@example.com` suggested `Cold showerX033R<n>` at 2026-12-01T09:00:00Z
    When at 2026-12-02T09:00:00Z the item's administrator <decision>
    Then the result is "A catalog habit with this name already exists."
    And the administrator's catalog list has exactly one catalog habit whose name is `Cold showerX033R<n>` ignoring case, the one created before the suggestion
    And the item's administrator lists the queue: it lists `Cold showerX033R<n>`
    And `bohdan-X033R<n>@example.com` lists the custom habits: `Cold showerX033R<n>` has the suggestion state "Suggested"

    Examples:
      | n  | catalog habit                                      | decision                              |
      | 01 | the catalog habit `COLD SHOWERX033R01`             | approves `Cold showerX033R01`         |
      | 02 | the catalog habit `COLD SHOWERX033R02`             | saves `Cold showerX033R02` as a draft |
      | 03 | the Draft catalog habit `cold showerX033R03`       | approves `Cold showerX033R03`         |
      | 04 | the Draft catalog habit `cold showerX033R04`       | saves `Cold showerX033R04` as a draft |
      | 05 | the Unpublished catalog habit `Cold showerX033R05` | approves `Cold showerX033R05`         |
      | 06 | the Unpublished catalog habit `Cold showerX033R06` | saves `Cold showerX033R06` as a draft |

  @AC-034 @FR-013 @US3-AS9
  Scenario Outline: Approve and Save as draft apply the catalog field checks, one result in their order
    Given the registered user `bohdan-X034R<n>@example.com`
    And the custom habit `CheckX034R<n>` of `bohdan-X034R<n>@example.com`
    And the item's administrator
    And the catalog habit `TakenX034R<n>`
    And `bohdan-X034R<n>@example.com` suggested `CheckX034R<n>` at 2026-12-01T09:00:00Z
    When at 2026-12-02T09:00:00Z the item's administrator <decision> with <change>
    Then the result is <result> with <position>
    And the administrator's catalog list has no catalog habit `CheckX034R<n>` and exactly one catalog habit `TakenX034R<n>`
    And the item's administrator lists the queue: it lists `CheckX034R<n>`
    And `bohdan-X034R<n>@example.com` lists the custom habits: `CheckX034R<n>` has the suggestion state "Suggested"

    Examples:
      | n  | decision                        | change                                                                                                                                                                                                                  | result                                                 | position    |
      | 01 | approves `CheckX034R01`         | the name changed to ""                                                                                                                                                                                                  | "Enter a name."                                        | no position |
      | 02 | saves `CheckX034R02` as a draft | the name changed to "   "                                                                                                                                                                                               | "Enter a name."                                        | no position |
      | 03 | approves `CheckX034R03`         | the name changed to `a`×61                                                                                                                                                                                              | "The name can have at most 60 characters."             | no position |
      | 04 | saves `CheckX034R04` as a draft | the description changed to `a`×501                                                                                                                                                                                      | "The description can have at most 500 characters."     | no position |
      | 05 | approves `CheckX034R05`         | the icon changed to `not-an-icon`                                                                                                                                                                                       | "Choose an icon."                                      | no position |
      | 06 | saves `CheckX034R06` as a draft | the suggested starting goals ((Build, yes/no, 1 time per day), (Build, yes/no, 1 time per week)), none marked                                                                                                           | "Mark one suggested starting goal for the card."       | no position |
      | 07 | approves `CheckX034R07`         | the suggested starting goals ((Build, yes/no, 1 time per day, marked), (Build, yes/no, 1 time per day), (Build, yes/no, 1 time per day), (Build, yes/no, 1 time per day), (Build, yes/no, 1 time per day), (Build, yes/no, 1 time per day)) | "A habit can have at most 5 suggested starting goals." | no position |
      | 08 | saves `CheckX034R08` as a draft | the suggested starting goals ((Build, yes/no, 1 time per day, marked), (Build, count, amount 10, no unit, 1 time per day))                                                                                               | "Enter a unit, for example pages."                     | position 2  |
      | 09 | approves `CheckX034R09`         | the name changed to "" and the description changed to `a`×501                                                                                                                                                           | "Enter a name."                                        | no position |
      | 10 | saves `CheckX034R10` as a draft | the name changed to `TakenX034R10` and the description changed to `a`×501                                                                                                                                               | "The description can have at most 500 characters."     | no position |

  @AC-035 @FR-012
  Scenario: Approve and publish keeps 5 suggested starting goals in order, with the marked one
    Given the registered user `bohdan-X035@example.com`
    And the custom habit `Tea timeX035` (Health, Build, `book-open`) of `bohdan-X035@example.com`
    And the item's administrator
    And `bohdan-X035@example.com` suggested `Tea timeX035` at 2026-12-01T09:00:00Z
    When at 2026-12-02T09:00:00Z the item's administrator approves `Tea timeX035` with the suggested starting goals ((Build, count, amount 10, unit "pages", 1 time per day), (Build, duration, amount 30, minutes, fixed days on all seven days), (Build, yes/no, fixed days Monday, Wednesday and Friday, marked), (Reduce, count, amount 2, unit "cups", 1 time per day), (Build, duration, amount 1, hours, 3 times per week))
    Then it succeeds
    And the anonymous visitor reads the details of `Tea timeX035`: five suggested starting goals in this order, with the texts "10 pages a day", "30 min daily", "3 days a week", "at most 2 cups a day" and "1 h, 3 times a week", the third marked for the card

  @AC-036 @FR-006 @FR-012
  Scenario: A Draft from Save as draft can be published later, and the suggestion state stays "Accepted"
    Given the registered user `bohdan-X036@example.com`
    And the custom habit `Cold showerX036` of `bohdan-X036@example.com`
    And the item's administrator
    And `bohdan-X036@example.com` suggested `Cold showerX036` at 2026-12-01T09:00:00Z
    And at 2026-12-02T09:00:00Z the item's administrator saved `Cold showerX036` as a draft
    When at 2026-12-03T09:00:00Z the item's administrator publishes `Cold showerX036`
    Then the anonymous visitor browses the catalog: it contains `Cold showerX036`
    And `bohdan-X036@example.com` lists the custom habits: `Cold showerX036` has the suggestion state "Accepted"

  @AC-037 @FR-006 @FR-014
  Scenario: Later edits of the catalog habit or the custom habit do not change the other
    Given the registered user `bohdan-X037@example.com`
    And the custom habit `Cold showerX037` (Body, Build, `droplet`, "Original.") of `bohdan-X037@example.com`
    And the item's administrator
    And `bohdan-X037@example.com` suggested `Cold showerX037` at 2026-12-01T09:00:00Z
    And at 2026-12-02T09:00:00Z the item's administrator approved `Cold showerX037`
    When at 2026-12-03T09:00:00Z the item's administrator edits the catalog habit `Cold showerX037` to the name `Cold showersX037` and unpublishes `Cold showersX037`
    And at 2026-12-03T10:00:00Z `bohdan-X037@example.com` edits the custom habit `Cold showerX037` to the description "Edited by the owner."
    Then `bohdan-X037@example.com` lists the custom habits: `Cold showerX037` has the description "Edited by the owner." and the suggestion state "Published in catalog"
    And the administrator's catalog list gives `Cold showersX037` the state Unpublished and the description "Original."

  @AC-038 @FR-011 @FR-016 @US3-AS10
  Scenario Outline: Deciding a suggestion that is no longer waiting is refused and changes nothing
    Given the registered user `bohdan-X038R<n>@example.com`
    And the custom habit `HabitX038R<n>` of `bohdan-X038R<n>@example.com`
    And the item's administrator
    And `bohdan-X038R<n>@example.com` suggested `HabitX038R<n>` at 2026-12-01T09:00:00Z
    And the item's administrator lists the queue and takes the identifier of the queue entry `HabitX038R<n>`
    And at 2026-12-02T09:00:00Z <before>
    When at 2026-12-03T09:00:00Z the item's administrator <decision> with that identifier
    Then the result is "This suggestion is not waiting for review."
    And the administrator's catalog list has no catalog habit `AgainX038R<n>`
    And <state>

    Examples:
      | n  | before                                                                | decision                                                  | state                                                                                                                  |
      | 01 | the item's administrator approved `HabitX038R01`                      | approves with the name changed to `AgainX038R01`          | `bohdan-X038R01@example.com` lists the custom habits: `HabitX038R01` has the suggestion state "Published in catalog"        |
      | 02 | the item's administrator saved `HabitX038R02` as a draft              | rejects with the reason "Changed my mind."                | `bohdan-X038R02@example.com` lists the custom habits: `HabitX038R02` has the suggestion state "Accepted"                    |
      | 03 | the item's administrator rejected `HabitX038R03` with no reason       | saves as a draft with the name changed to `AgainX038R03`  | `bohdan-X038R03@example.com` lists the custom habits: `HabitX038R03` has the suggestion state "Not accepted" with no reason |
      | 04 | `bohdan-X038R04@example.com` deleted the custom habit `HabitX038R04`  | approves with the name changed to `AgainX038R04`          | the item's administrator lists the history: it does not list `HabitX038R04`                                            |
      | 05 | `bohdan-X038R05@example.com` deleted the custom habit `HabitX038R05`  | saves as a draft with the name changed to `AgainX038R05`  | the item's administrator lists the history: it does not list `HabitX038R05`                                            |
      | 06 | `bohdan-X038R06@example.com` deleted the custom habit `HabitX038R06`  | rejects with no reason                                    | the item's administrator lists the history: it does not list `HabitX038R06`                                            |

  @AC-039 @FR-016 @US3-AS11
  Scenario Outline: A registered user and an anonymous visitor cannot decide, and nothing changes
    Given the registered user `bohdan-X039R<n>@example.com`
    And the custom habit `Cold showerX039R<n>` of `bohdan-X039R<n>@example.com`
    And the item's administrator
    And `bohdan-X039R<n>@example.com` suggested `Cold showerX039R<n>` at 2026-12-01T09:00:00Z
    And the item's administrator lists the queue and takes the identifier of the queue entry `Cold showerX039R<n>`
    When at 2026-12-02T09:00:00Z <actor> <decision> with that identifier
    Then the result is <result>
    And the item's administrator lists the queue: it lists `Cold showerX039R<n>`
    And the administrator's catalog list has no catalog habit `Cold showerX039R<n>`
    And `bohdan-X039R<n>@example.com` lists the custom habits: `Cold showerX039R<n>` has the suggestion state "Suggested"
    # The starting values are the suggestion's five fields (`Cold showerX039R<n>`, Other, Build, `book-open`, no
    # description) and no suggested starting goal.

    Examples:
      | n  | actor                        | decision                                  | result                                        |
      | 01 | `bohdan-X039R01@example.com` | approves with the starting values         | "Only administrators can manage the catalog." |
      | 02 | `bohdan-X039R02@example.com` | saves as a draft with the starting values | "Only administrators can manage the catalog." |
      | 03 | `bohdan-X039R03@example.com` | rejects with no reason                    | "Only administrators can manage the catalog." |
      | 04 | the anonymous visitor        | approves with the starting values         | "You are not signed in."                      |
      | 05 | the anonymous visitor        | saves as a draft with the starting values | "You are not signed in."                      |
      | 06 | the anonymous visitor        | rejects with no reason                    | "You are not signed in."                      |

  @AC-040 @FR-016
  Scenario Outline: Deciding checks in the order of FR-016
    Given the registered user `bohdan-X040R<n>@example.com`
    And the custom habit `Cold showerX040R<n>` of `bohdan-X040R<n>@example.com`
    And the item's administrator
    And `bohdan-X040R<n>@example.com` suggested `Cold showerX040R<n>` at 2026-12-01T09:00:00Z
    And the item's administrator lists the queue and takes the identifier of the queue entry `Cold showerX040R<n>`
    And at 2026-12-02T09:00:00Z the item's administrator rejected `Cold showerX040R<n>` with no reason
    When at 2026-12-03T09:00:00Z <actor> <decision>
    Then the result is <result>

    Examples:
      | n  | actor                        | decision                                              | result                                        |
      | 01 | the anonymous visitor        | rejects an unknown identifier with the reason `a`×501 | "You are not signed in."                      |
      | 02 | `bohdan-X040R02@example.com` | rejects an unknown identifier with the reason `a`×501 | "Only administrators can manage the catalog." |
      | 03 | the item's administrator     | rejects an unknown identifier with the reason `a`×501 | "This suggestion is not waiting for review."  |
      | 04 | the item's administrator     | rejects that identifier with the reason `a`×501       | "This suggestion is not waiting for review."  |
      | 05 | the item's administrator     | approves that identifier with the name ""             | "This suggestion is not waiting for review."  |

  @AC-041 @FR-013
  Scenario: The same idea from two users: approving one makes the other meet the name refusal
    Given the registered user `bohdan-X041@example.com` with the name "Bohdan X041"
    And the custom habit `Cold showerX041` of `bohdan-X041@example.com`
    And the registered user `ivo-X041@example.com` with the name "Ivo X041"
    And the custom habit `Cold showerX041` of `ivo-X041@example.com`
    And the item's administrator
    And `bohdan-X041@example.com` suggested `Cold showerX041` at 2026-12-01T09:00:00Z
    And `ivo-X041@example.com` suggested `Cold showerX041` at 2026-12-01T10:00:00Z
    And the item's administrator lists the queue: it has two entries with the name `Cold showerX041`; reading the first gives the sender "Bohdan X041" and reading the second gives the sender "Ivo X041"
    And at 2026-12-02T09:00:00Z the item's administrator approved the first queue entry `Cold showerX041`
    When at 2026-12-02T10:00:00Z the item's administrator approves the queue entry `Cold showerX041` that is still waiting
    Then the result is "A catalog habit with this name already exists."
    And `ivo-X041@example.com` lists the custom habits: `Cold showerX041` has the suggestion state "Suggested"

  @AC-042 @FR-020 @US4-AS1
  Scenario Outline: A waiting or rejected suggestion is in no catalog result
    Given the registered user `bohdan-X042R<n>@example.com`
    And the custom habit `Cold showerX042R<n>` of `bohdan-X042R<n>@example.com`
    And the item's administrator
    And `bohdan-X042R<n>@example.com` suggested `Cold showerX042R<n>` at 2026-12-01T09:00:00Z
    And <before>
    When the anonymous visitor browses the catalog and searches the catalog for "Cold showerX042R<n>"
    Then neither contains a catalog habit `Cold showerX042R<n>`
    And `bohdan-X042R<n>@example.com` browses the catalog: it does not contain `Cold showerX042R<n>`
    And the administrator's catalog list has no catalog habit `Cold showerX042R<n>`

    Examples:
      | n  | before                                                                                         |
      | 01 | nothing else happened                                                                          |
      | 02 | at 2026-12-02T09:00:00Z the item's administrator rejected `Cold showerX042R02` with no reason |

  @AC-043 @FR-021 @US4-AS2
  Scenario: Another registered user sees nothing of a suggestion
    Given the registered user `anna-X043@example.com`
    And the custom habit `Cold showerX043` of `anna-X043@example.com`
    And the registered user `ben-X043@example.com`
    And the custom habit `Own habitX043` of `ben-X043@example.com`
    And `anna-X043@example.com` suggested `Cold showerX043` at 2026-12-01T09:00:00Z with the message "Secret messageX043."
    When `ben-X043@example.com` lists the custom habits
    Then it lists exactly `Own habitX043`, with no suggestion state
    And `ben-X043@example.com` reads the custom habit with the identifier of `Cold showerX043`, which gives "This custom habit does not exist."
    And `ben-X043@example.com` lists the queue, which gives "Only administrators can manage the catalog."

  @AC-044 @FR-017 @FR-022 @US4-AS3
  Scenario: A history entry carries no private data of the sender beyond the exception
    Given the registered user `bohdan-X044@example.com` with the name "Bohdan X044"
    And the custom habit `Cold showerX044` of `bohdan-X044@example.com`
    And a daily goal on the custom habit `Cold showerX044`, created at 2026-11-20T08:00:00Z
    And the goal's owner records Yes for 2026-11-20 with the note "Felt greatX044."
    And the item's administrator
    And `bohdan-X044@example.com` suggested `Cold showerX044` at 2026-12-01T09:00:00Z with the message "Many of my friends try this."
    And at 2026-12-02T09:00:00Z the item's administrator approved `Cold showerX044`
    When the item's administrator lists the history
    Then the history entry `Cold showerX044` gives the sender "Bohdan X044", the message "Many of my friends try this." and the decision "Published in catalog"
    And it gives no identifier of the custom habit `Cold showerX044`, no goal, no record, no note and no community figure
    And no text it gives contains "Felt greatX044." or `bohdan-X044@example.com`

  @AC-045 @FR-022 @US4-AS4
  Scenario Outline: The custom-habit use cases still refuse an administrator for a suggested habit
    Given the registered user `bohdan-X045R<n>@example.com`
    And the custom habit `Cold showerX045R<n>` of `bohdan-X045R<n>@example.com`
    And the item's administrator
    And `bohdan-X045R<n>@example.com` suggested `Cold showerX045R<n>` at 2026-12-01T09:00:00Z
    When the item's administrator <action>
    Then the result is "Custom habits are for registered users."
    And `bohdan-X045R<n>@example.com` lists the custom habits: `Cold showerX045R<n>` is listed with the suggestion state "Suggested"

    Examples:
      | n  | action                                                                                        |
      | 01 | lists the custom habits                                                                       |
      | 02 | reads the custom habit with the identifier of `Cold showerX045R02`                            |
      | 03 | edits the custom habit with the identifier of `Cold showerX045R03` to the name `ChangedX045R03` |
      | 04 | deletes the custom habit with the identifier of `Cold showerX045R04`                          |

  @AC-046 @FR-030 @US5-AS1
  Scenario: Demo suggestion loading creates `demo16@example.com` to `demo18@example.com` and names nothing else in its results
    Given the earlier demo tasks run at 2026-12-04T10:00:00Z
    When demo suggestion loading runs at 2026-12-04T10:00:00Z with the demo password `example2026`
    Then for each of `demo16@example.com`, `demo17@example.com` and `demo18@example.com`, its results contain (email, created), (email, demo custom habits added) and (email, demo suggestions added), in this order
    And its results contain no other result
    And no result contains "Demo Hana", "Demo Ivo", "Cold shower", "Stretch breaks", "Gratitude notes", "Plant care", "No phone in bed", "Night jogging", "Many of my friends try this; it would be good to have it ready.", "Useful for anyone who works at a desk." or "Too close to Walking."
    And sign-in with `example2026` succeeds for each of `demo16@example.com`, `demo17@example.com` and `demo18@example.com`

  @AC-047 @FR-010 @FR-030 @US5-AS2
  Scenario: The demo queue holds exactly the three waiting demo suggestions, oldest first
    Given the earlier demo tasks run at 2026-12-04T10:00:00Z
    And demo suggestion loading ran at 2026-12-04T10:00:00Z with the demo password `example2026`
    And the administrator `admin-X047@example.com`
    When `admin-X047@example.com` lists the queue
    Then the number of waiting suggestions is 3, and the queue lists exactly `No phone in bed`, `Gratitude notes` and `Cold shower`, in this order
    And the queue entry `No phone in bed` gives the category Health, the intent Reduce, the icon `smartphone`, the description "Leave the phone outside the bedroom at night.", no message and the date `2026-12-01T10:00:00Z`
    And the queue entry `Gratitude notes` gives the category Mind, the intent Build, the icon `pen-line`, the description "Write down three things you are grateful for.", no message and the date `2026-12-02T10:00:00Z`
    And the queue entry `Cold shower` gives the category Body, the intent Build, the icon `droplet`, the description "At least 1 minute of cold water at the end of a shower.", the message "Many of my friends try this; it would be good to have it ready." and the date `2026-12-03T10:00:00Z`
    And reading the waiting suggestion `No phone in bed` gives the sender "Demo Ivo", `Gratitude notes` the sender `demo17@example.com`, and `Cold shower` the sender "Demo Hana"

  @AC-048 @FR-017 @FR-030 @US5-AS3
  Scenario: The demo history holds exactly the three decided demo suggestions, latest decision first
    Given the earlier demo tasks run at 2026-12-04T10:00:00Z
    And demo suggestion loading ran at 2026-12-04T10:00:00Z with the demo password `example2026`
    And the administrator `admin-X048@example.com`
    When `admin-X048@example.com` lists the history
    Then it lists exactly `Night jogging`, `Plant care` and `Stretch breaks`, in this order
    And the history entry `Night jogging` gives the category Body, the intent Build, the icon `footprints`, the description "A short run after dark.", the sender "Demo Ivo", no message, the date sent `2026-11-28T10:00:00Z`, the decision "Not accepted", the date decided `2026-11-29T10:00:00Z` and the reason "Too close to Walking."
    And the history entry `Plant care` gives the category Home, the intent Build, the icon `sprout`, no description, the sender `demo17@example.com`, no message, the date sent `2026-11-26T10:00:00Z`, the decision "Accepted", the date decided `2026-11-27T10:00:00Z` and no reason
    And the history entry `Stretch breaks` gives the category Body, the intent Build, the icon `person-standing`, the description "A few minutes of stretching after each hour at a desk.", the sender "Demo Hana", the message "Useful for anyone who works at a desk.", the date sent `2026-11-24T10:00:00Z`, the decision "Published in catalog", the date decided `2026-11-25T10:00:00Z` and no reason

  @AC-049 @FR-020 @FR-030 @US5-AS4
  Scenario: The demo catalog has "Stretch breaks" Published and "Plant care" as a Draft, and nothing of the other demo habits
    Given the earlier demo tasks run at 2026-12-04T10:00:00Z
    And demo suggestion loading ran at 2026-12-04T10:00:00Z with the demo password `example2026`
    And the administrator `admin-X049@example.com`
    When the anonymous visitor browses the catalog
    Then it contains `Stretch breaks` and does not contain `Plant care`
    And the anonymous visitor reads the details of `Stretch breaks`: the category Body, the intent Build, the icon `person-standing`, the description "A few minutes of stretching after each hour at a desk." and no suggested starting goal
    And the administrator's catalog list gives `Stretch breaks` the state Published and `Plant care` the state Draft, with the category Home, the intent Build, the icon `sprout` and no description
    And the administrator's catalog list has no catalog habit `Night jogging`, `Cold shower`, `Gratitude notes` or `No phone in bed`

  @AC-050 @FR-006 @FR-030 @US5-AS5
  Scenario: The demo accounts' custom habits show every suggestion state
    Given the earlier demo tasks run at 2026-12-04T10:00:00Z
    And demo suggestion loading ran at 2026-12-04T10:00:00Z with the demo password `example2026`
    When each of `demo16@example.com`, `demo17@example.com` and `demo18@example.com` lists the custom habits
    Then `demo16@example.com` lists exactly `Cold shower` with "Suggested" and `Stretch breaks` with "Published in catalog"
    And `demo17@example.com` lists exactly `Gratitude notes` with "Suggested" and `Plant care` with "Accepted"
    And `demo18@example.com` lists exactly `No phone in bed` with "Suggested" and `Night jogging` with "Not accepted" with the reason "Too close to Walking."
    And `Cold shower` has the category Body, the intent Build, the icon `droplet` and the description "At least 1 minute of cold water at the end of a shower."; `Night jogging` the category Body, the intent Build, the icon `footprints` and the description "A short run after dark."

  @AC-051 @FR-030 @US5-AS6
  Scenario: Running demo suggestion loading again adds and changes nothing
    Given the earlier demo tasks run at 2026-12-04T10:00:00Z
    And demo suggestion loading ran at 2026-12-04T10:00:00Z with the demo password `example2026`
    And the administrator `admin-X051@example.com`
    When demo suggestion loading runs at 2026-12-04T11:00:00Z with the demo password `example2026`
    Then its results are exactly (`demo16@example.com`, already exists), (`demo17@example.com`, already exists) and (`demo18@example.com`, already exists)
    And `admin-X051@example.com` lists the queue: the number of waiting suggestions is 3, and the queue lists exactly `No phone in bed`, `Gratitude notes` and `Cold shower`, with the dates `2026-12-01T10:00:00Z`, `2026-12-02T10:00:00Z` and `2026-12-03T10:00:00Z`
    And `admin-X051@example.com` lists the history: it lists exactly `Night jogging`, `Plant care` and `Stretch breaks`
    And the administrator's catalog list has exactly one catalog habit `Stretch breaks` and exactly one `Plant care`

  @AC-052 @FR-030 @US5-AS7
  Scenario Outline: An existing demo account is left unchanged and the other two are still created
    Given the earlier demo tasks run at 2026-12-04T10:00:00Z
    And the registered user <email>
    And the custom habit `Own habitX052R<n>` of <email>
    And the administrator `admin-X052R<n>@example.com`
    When demo suggestion loading runs at 2026-12-04T10:00:00Z with the demo password `example2026`
    Then its results contain (`demo17@example.com`, already exists) and no other result for `demo17@example.com`
    And its results contain (email, created), (email, demo custom habits added) and (email, demo suggestions added) for `demo16@example.com` and for `demo18@example.com`
    And sign-in with <email> and `walking42` succeeds, and that account lists exactly the custom habit `Own habitX052R<n>`, with no suggestion state
    And `admin-X052R<n>@example.com` lists the queue: exactly `No phone in bed` and `Cold shower`; it does not list `Gratitude notes` or `Own habitX052R<n>`
    And `admin-X052R<n>@example.com` lists the history: exactly `Night jogging` and `Stretch breaks`
    And the administrator's catalog list has no catalog habit `Plant care`

    Examples:
      | n  | email                |
      | 01 | `demo17@example.com` |
      | 02 | `DEMO17@example.com` |

  @AC-053 @FR-030 @US5-AS8
  Scenario Outline: A taken catalog habit name stops that demo account entirely
    Given the earlier demo tasks run at 2026-12-04T10:00:00Z
    And the administrator `admin-X053R<n>@example.com`
    And <catalog habit>, created by `admin-X053R<n>@example.com`
    When demo suggestion loading runs at 2026-12-04T10:00:00Z with the demo password `example2026`
    Then its results contain (<email>, catalog habit name already taken) and no other result for <email>
    And its results contain (email, created), (email, demo custom habits added) and (email, demo suggestions added) for each of <others>
    And sign-in with <email> and `example2026` does not succeed
    And `admin-X053R<n>@example.com` lists the queue: it does not list <waiting>
    And the administrator's catalog list has exactly one catalog habit whose name is <name> ignoring case, the one created before the run

    Examples:
      | n  | catalog habit                        | name             | email                | others                                        | waiting           |
      | 01 | the catalog habit `Plant care`       | `Plant care`     | `demo17@example.com` | `demo16@example.com` and `demo18@example.com` | `Gratitude notes` |
      | 02 | the Draft catalog habit `PLANT CARE` | `Plant care`     | `demo17@example.com` | `demo16@example.com` and `demo18@example.com` | `Gratitude notes` |
      | 03 | the catalog habit `Stretch breaks`   | `Stretch breaks` | `demo16@example.com` | `demo17@example.com` and `demo18@example.com` | `Cold shower`     |

  @AC-054 @FR-030 @US5-AS9
  Scenario Outline: A missing or weak demo password creates nothing
    Given the earlier demo tasks run at 2026-12-04T10:00:00Z
    And the administrator `admin-X054R<n>@example.com`
    When demo suggestion loading runs at 2026-12-04T10:00:00Z <password>
    Then its results are exactly (<result>)
    And sign-in with `example2026` does not succeed for `demo16@example.com`, `demo17@example.com` or `demo18@example.com`
    And `admin-X054R<n>@example.com` lists the queue: the number of waiting suggestions is 0
    And `admin-X054R<n>@example.com` lists the history: it lists nothing
    And the administrator's catalog list has no catalog habit `Stretch breaks` or `Plant care`

    Examples:
      | n  | password                    | result                                        |
      | 01 | with no demo password       | no demo password configured                   |
      | 02 | with the demo password `abc` | demo password does not meet the password rule |

  @AC-055 @FR-030 @US5-AS10
  Scenario: The earlier demo accounts have no suggestion
    Given the earlier demo tasks run at 2026-12-04T10:00:00Z
    And demo suggestion loading ran at 2026-12-04T10:00:00Z with the demo password `example2026`
    And the administrator `admin-X055@example.com`
    When each of `demo1@example.com` to `demo15@example.com` signs in and lists the custom habits
    Then no custom habit of any of them has a suggestion state
    And `admin-X055@example.com` reads each waiting suggestion of the queue and lists the history: no sender is other than "Demo Hana", "Demo Ivo" or `demo17@example.com`

  @AC-056 @FR-006
  Scenario: The latest decided suggestion gives the suggestion state
    Given the registered user `bohdan-X056@example.com`
    And the custom habit `Cold showerX056` of `bohdan-X056@example.com`
    And the item's administrator
    And `bohdan-X056@example.com` suggested `Cold showerX056` at 2026-12-01T09:00:00Z
    And at 2026-12-02T09:00:00Z the item's administrator approved `Cold showerX056` with the name changed to `Cold showersX056`
    And `bohdan-X056@example.com` suggested `Cold showerX056` at 2026-12-03T09:00:00Z
    When at 2026-12-04T09:00:00Z the item's administrator rejects `Cold showerX056` with the reason "Second try."
    Then it succeeds
    And `bohdan-X056@example.com` lists the custom habits: `Cold showerX056` has the suggestion state "Not accepted" with the reason "Second try."

  @AC-057 @FR-004
  Scenario: Suggesting does not free a custom habit that goals use for deletion
    Given the registered user `bohdan-X057@example.com`
    And the custom habit `Cold showerX057` of `bohdan-X057@example.com`
    And a daily goal on the custom habit `Cold showerX057`, created at the setup time
    And the item's administrator
    And `bohdan-X057@example.com` suggested `Cold showerX057` at 2026-12-01T09:00:00Z
    When at 2026-12-02T09:00:00Z `bohdan-X057@example.com` deletes the custom habit `Cold showerX057`
    Then the result is "Goals use this custom habit, so it cannot be deleted."
    And `bohdan-X057@example.com` lists the custom habits: `Cold showerX057` has the suggestion state "Suggested"
    And the item's administrator lists the queue: it lists `Cold showerX057`

  @AC-058 @FR-014 @US3-AS3
  Scenario: The new catalog habit has no goals: unpublishing it needs no confirmation
    Given the registered user `bohdan-X058@example.com`
    And the custom habit `Cold showerX058` of `bohdan-X058@example.com`
    And a daily goal on the custom habit `Cold showerX058`, created at the setup time
    And the item's administrator
    And `bohdan-X058@example.com` suggested `Cold showerX058` at 2026-12-01T09:00:00Z
    And at 2026-12-02T09:00:00Z the item's administrator approved `Cold showerX058` with the name changed to `Cold showersX058`
    When at 2026-12-03T09:00:00Z the item's administrator unpublishes `Cold showersX058` without confirming
    Then it is unpublished at once, without asking to confirm (no goal uses it)
    And the administrator's catalog list gives `Cold showersX058` the state Unpublished
    And `bohdan-X058@example.com` reads the goal: it is based on the custom habit `Cold showerX058`

  @AC-059 @FR-014
  Scenario: Deleting the custom habit after approval leaves the catalog habit
    Given the registered user `bohdan-X059@example.com`
    And the custom habit `Cold showerX059` of `bohdan-X059@example.com`
    And the item's administrator
    And `bohdan-X059@example.com` suggested `Cold showerX059` at 2026-12-01T09:00:00Z
    And at 2026-12-02T09:00:00Z the item's administrator approved `Cold showerX059` with the name changed to `Cold showersX059`
    When at 2026-12-02T09:01:00Z `bohdan-X059@example.com` deletes the custom habit `Cold showerX059`
    Then it succeeds
    And the administrator's catalog list gives `Cold showersX059` the state Published
    And the anonymous visitor browses the catalog: it contains `Cold showersX059`
    And `bohdan-X059@example.com` lists the custom habits: it does not list `Cold showerX059`

  @AC-060 @FR-013
  Scenario: The same idea from two users: the second can be approved under another name
    Given the registered user `bohdan-X060@example.com` with the name "Bohdan X060"
    And the custom habit `Cold showerX060` of `bohdan-X060@example.com`
    And the registered user `ivo-X060@example.com` with the name "Ivo X060"
    And the custom habit `Cold showerX060` of `ivo-X060@example.com`
    And the item's administrator
    And `bohdan-X060@example.com` suggested `Cold showerX060` at 2026-12-01T09:00:00Z
    And `ivo-X060@example.com` suggested `Cold showerX060` at 2026-12-01T10:00:00Z
    And at 2026-12-02T09:00:00Z the item's administrator approved the first queue entry `Cold showerX060`, whose sender is "Bohdan X060"
    When at 2026-12-02T10:00:00Z the item's administrator approves the queue entry `Cold showerX060` that is still waiting, with the name changed to `Cold showers twoX060`
    Then it succeeds
    And `ivo-X060@example.com` lists the custom habits: `Cold showerX060` has the suggestion state "Published in catalog"
    And the administrator's catalog list has `Cold showerX060` and `Cold showers twoX060`, both Published
