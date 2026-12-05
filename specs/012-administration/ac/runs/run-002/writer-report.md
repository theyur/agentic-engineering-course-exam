# Writer report — F012 / run-002

## Build
success, 1 attempt, no remaining errors.

The step definitions and support code already in `StepDefinitions/F012/` and `Support/F012/` were checked step by step
against the current `administration.feature` (71 scenarios, all Examples rows). Every step text matches exactly one
F012-scoped binding, and every binding does what its step says. No code change was needed in this run.

Files (G = `StepDefinitions/F012/GivenSteps.cs`, W = `WhenSteps.cs`, FT = `FeedbackThenSteps.cs`, AT = `AccountThenSteps.cs`,
OT = `OtherThenSteps.cs`; support: `Support/F012/F012Context.cs`, `F012Arrange.cs`, `F012Driver.cs`, `F012Text.cs`,
`F012Checks.cs`, `F012Database.cs`, `F012Hooks.cs`).

## Coverage
| AC tag | Scenario name | Step definition file(s) |
|---|---|---|
| AC-001 | Sent feedback is listed for an administrator with its time in the administrator's time zone | G, W, FT |
| AC-002 | Each of the four topics can be sent | G, W, FT |
| AC-003 | Feedback without a topic or with a topic not in the list is refused | G, W, FT |
| AC-004 | An empty message or one of only spaces is refused | G, W, FT |
| AC-005 | A message of 1000 characters after trimming is sent, one of 1001 is refused | G, W, FT |
| AC-006 | The message is stored trimmed | G, W, FT |
| AC-007 | The anonymous visitor cannot send feedback | G, W, FT |
| AC-008 | An administrator cannot send feedback | G, W, FT |
| AC-009 | The topic is checked before the message | G, W, FT |
| AC-010 | Feedback carries nothing of the sender's private data | G, W, FT |
| AC-011 | The sender cannot list or read their own feedback | G, W, FT |
| AC-012 | Open feedback is listed newest first | G, W, FT |
| AC-013 | A resolved item leaves the Open list and is in Resolved and All | G, W, FT |
| AC-014 | A reopened item is back in the Open list | G, W, FT |
| AC-015 | Resolving a resolved item or reopening an open one changes nothing | G, W, FT |
| AC-016 | A saved note is read with the full message, also by another administrator | G, W, FT |
| AC-017 | Saving an empty note removes it | G, W, FT |
| AC-018 | A note of 500 characters after trimming is saved, one of 501 is refused | G, W, FT |
| AC-019 | The search matches the message and the sender email, ignoring case | G, W, FT |
| AC-020 | The search matches the topic, and a search text is trimmed | G, W, FT |
| AC-021 | A search of only spaces is ignored | G, W, FT |
| AC-022 | The filter is Open when none is given | G, W, FT |
| AC-023 | A registered user cannot review feedback | G, W, FT |
| AC-024 | The anonymous visitor cannot review feedback | G, W, FT |
| AC-025 | A deactivated registered user is refused by every review and account use case before the administrator check | G, W, FT, AT |
| AC-026 | An unknown feedback identifier is refused | G, W, FT |
| AC-027 | The signed-in, deactivated and administrator checks come before the unknown identifier | G, W, FT |
| AC-028 | Deactivating an account stores the date and the trimmed reason | G, W, FT, AT |
| AC-029 | The correct password of a deactivated account gives the deactivated notice | G, W, FT, OT |
| AC-030 | A wrong password of a deactivated account gives the usual text | G, W, FT |
| AC-031 | During a sign-in block the correct password of a deactivated account gives the usual text | G, W, FT, OT |
| AC-032 | The correct password of a deactivated account resets the failure count | G, W, FT |
| AC-033 | After reactivation the account signs in with the same password | G, W, OT |
| AC-034 | A deactivated acting user is refused by the earlier reading use cases | G, W, FT |
| AC-035 | A deactivated acting user is refused by the earlier changing use cases, and nothing changes | G, W, FT, OT |
| AC-036 | The deactivated refusal comes right after the signed-in check | G, W, FT |
| AC-037 | Reactivating restores the account with all its data unchanged | G, W, FT, AT, OT |
| AC-038 | The reason must have 1 to 500 characters after trimming | G, W, FT, AT |
| AC-039 | Deactivating a deactivated account or reactivating an active one changes nothing | G, W, FT, AT |
| AC-040 | An administrator account cannot be deactivated | G, W, FT, OT |
| AC-041 | The administrator and state checks come before the reason checks | G, W, FT |
| AC-042 | A registered user cannot manage accounts | G, W, FT, AT |
| AC-043 | The anonymous visitor cannot manage accounts | G, W, FT, AT |
| AC-044 | An unknown account identifier is refused | G, W, FT |
| AC-045 | The signed-in, deactivated and administrator checks come before the unknown account | G, W, FT |
| AC-046 | Accounts are listed in email order and filtered by state, All by default; the search is trimmed and ignores case | G, W, AT |
| AC-047 | A search of only spaces is ignored and the filter alone applies | G, W, AT |
| AC-048 | Administrators are never listed | G, W, AT |
| AC-049 | A row gives the public display name and community state, and nothing private | G, W, AT |
| AC-050 | The search on the public display name matches only the names the list shows | G, W, AT |
| AC-051 | The registration month is taken in the account's own time zone | G, W, AT |
| AC-052 | The deactivation date is taken in the administrator's time zone | G, W, AT |
| AC-053 | Reactivating clears the deactivation date and reason | G, W, FT, AT |
| AC-054 | A deactivated account's waiting suggestion and feedback stay with the administrators | G, W, FT, OT |
| AC-055 | Active accounts work as before while another account is deactivated | G, W, FT, OT |
| AC-056 | A deactivated participant leaves the bands and the band summary on the next read | G, W, FT, OT |
| AC-057 | A deactivated contributor no longer counts towards a catalog habit's minimum | G, W, OT |
| AC-058 | A reactivated participant is back in its band, with participation still on | G, W, FT, OT |
| AC-059 | A deactivated account's public display name stays reserved | G, W, AT, OT |
| AC-060 | A deactivated participant is in no band even though its participation stays on | G, W, AT, OT |
| AC-061 | Demo administration loading creates the four demo accounts | G, W, OT |
| AC-062 | The demo accounts are listed with their state, month and community state | G, W, AT |
| AC-063 | The demo feedback is exactly the four items of FR-050 | G, W, FT |
| AC-064 | Running demo administration loading again changes nothing | G, W, FT, AT, OT |
| AC-065 | The Open count follows resolving and sending | G, W, FT |
| AC-066 | The deactivated demo account gets the deactivated notice | G, W, FT, OT |
| AC-067 | The demo administration accounts take no part in the community views | G, W, OT |
| AC-068 | A reactivated contributor counts towards a catalog habit's performance again | G, W, FT, OT |
| AC-069 | A deactivated sender's waiting suggestion can still be decided and stays in the history | G, W, OT |
| AC-070 | Administrator creation with a deactivated registered user's email changes nothing | G, W, FT, AT, OT |
| AC-071 | The active demo administration accounts have the demo time zone and no name, goals or custom habits | G, W, OT |

## Unexpressible steps
None.

## Cross-feature changes
None.

## Missing packages
None.

## Interpretations and assumptions
- All items: times follow acceptance.md's "Time" convention. Setup runs at 2026-11-01T08:00:00Z, Given steps that send, resolve, reopen or note feedback, deactivate or reactivate run at 2026-11-30T11:00:00Z, When steps at 2026-11-30T12:00:00Z, and Then steps at the When step's time unless the step gives its own time. In User Story 5 every step that gives no time runs at T = 2026-12-05T10:00:00Z.
- All items: "the item from `x`" and "the account row of `x`" are found by comparing emails ignoring case (acceptance.md, "Emails are compared ignoring case"). Feedback identifiers come from a list with the filter All read by the item's administrator. Account identifiers come from the account list, or from the sign-in result for an administrator.
- AC-003 R02: "with the topic "Bug report"". The use case takes a `FeedbackTopic?` enum, so the only way to pass a topic that is not in the list is a value outside the four defined members (`(FeedbackTopic)99`).
- AC-022 and AC-046: "with no filter". The list use cases have no optional filter parameter, so "no filter" passes the enum's default value (`default(FeedbackFilter)`, `default(AccountStateFilter)`) and the search as null. The Then step still checks the expected Open or All behaviour.
- AC-010 and AC-049: "gives exactly …, and nothing else". Every public property of the result that is not one of the named fields (or that field's typed value or text twin) must be null. For example, `SentOn`/`SentAtTime`/`SentAt` all count as "the date and time", and `State`/`StateText` both count as "the state".
- AC-010: "neither result contains …". Checked as text against every public property value of the list entry and of the read item.
- AC-018 R02: "a note that is not "First note X018R02"". The read item has a note, and that note differs from the first note. FR-013 does not say whether the saved note is trimmed, so its exact text is not asserted.
- AC-034 R04: "reads the participation of `x`". This is slice 9's read use case for the acting user's own participation, so the step checks that `x` is the acting user and calls it for `x`.
- AC-057: "gives "Insufficient community data", no band and no contributor count". Checks that `IsSufficient` is false, that `Band` and `Contributors` are null, and that the text appears in `BandText` or `ContributorsText`.
- AC-056 and AC-058: C is the band summary count the Given step read. The Then step compares against C or C − 1.
- AC-067: B, S and P are the views read in the Given step. The Then steps compare them for equality with the later reads (the views have value equality, and the performance list is compared item by item).
- AC-032: the Gherkin comment is not a step and is not bound.
- AC-064: "the list gives exactly four entries". Checks the total count of the All list after a reset, as the item states.
- F012Hooks: a scoped `[BeforeFeature]` hook resets the AC database through `HtDatabase.ResetAsync`, as the other features' hooks do. User Story 5 items reset it again in "the earlier demo tasks run at T".

## Feedback addressed
- "No feedback." — nothing to change.
