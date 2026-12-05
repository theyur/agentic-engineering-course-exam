# Writer report — F012 / run-001

## Build

success, 2 attempts (the first build already succeeded; the second came after I rewrote the bindings so that every
regex capture group always takes part in a match, the style the other features use), no remaining errors, 0 warnings.

## Coverage

| AC tag | Scenario name | Step definition file(s) |
|---|---|---|
| AC-001 | Sent feedback is listed for an administrator with its time in the administrator's time zone | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-002 | Each of the four topics can be sent | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-003 | Feedback without a topic or with a topic not in the list is refused | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-004 | An empty message or one of only spaces is refused | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-005 | A message of 1000 characters after trimming is sent, one of 1001 is refused | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-006 | The message is stored trimmed | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-007 | The anonymous visitor cannot send feedback | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-008 | An administrator cannot send feedback | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-009 | The topic is checked before the message | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-010 | Feedback carries nothing of the sender's private data | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-011 | The sender cannot list or read their own feedback | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-012 | Open feedback is listed newest first | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-013 | A resolved item leaves the Open list and is in Resolved and All | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-014 | A reopened item is back in the Open list | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-015 | Resolving a resolved item or reopening an open one changes nothing | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-016 | A saved note is read with the full message, also by another administrator | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-017 | Saving an empty note removes it | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-018 | A note of 500 characters after trimming is saved, one of 501 is refused | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-019 | The search matches the message and the sender email, ignoring case | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-020 | The search matches the topic, and a search text is trimmed | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-021 | A search of only spaces is ignored | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-022 | The filter is Open when none is given | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-023 | A registered user cannot review feedback | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-024 | The anonymous visitor cannot review feedback | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-025 | A deactivated registered user is refused by every review and account use case before the administrator check | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, AccountThenSteps.cs |
| AC-026 | An unknown feedback identifier is refused | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-027 | The signed-in, deactivated and administrator checks come before the unknown identifier | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-028 | Deactivating an account stores the date and the trimmed reason | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, AccountThenSteps.cs |
| AC-029 | The correct password of a deactivated account gives the deactivated notice | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, OtherThenSteps.cs |
| AC-030 | A wrong password of a deactivated account gives the usual text | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-031 | During a sign-in block the correct password of a deactivated account gives the usual text | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, OtherThenSteps.cs |
| AC-032 | The correct password of a deactivated account resets the failure count | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-033 | After reactivation the account signs in with the same password | GivenSteps.cs, WhenSteps.cs, OtherThenSteps.cs |
| AC-034 | A deactivated acting user is refused by the earlier reading use cases | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-035 | A deactivated acting user is refused by the earlier changing use cases, and nothing changes | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, OtherThenSteps.cs |
| AC-036 | The deactivated refusal comes right after the signed-in check | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-037 | Reactivating restores the account with all its data unchanged | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, AccountThenSteps.cs, OtherThenSteps.cs |
| AC-038 | The reason must have 1 to 500 characters after trimming | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, AccountThenSteps.cs |
| AC-039 | Deactivating a deactivated account or reactivating an active one changes nothing | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, AccountThenSteps.cs |
| AC-040 | An administrator account cannot be deactivated | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, OtherThenSteps.cs |
| AC-041 | The administrator and state checks come before the reason checks | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-042 | A registered user cannot manage accounts | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, AccountThenSteps.cs |
| AC-043 | The anonymous visitor cannot manage accounts | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, AccountThenSteps.cs |
| AC-044 | An unknown account identifier is refused | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-045 | The signed-in, deactivated and administrator checks come before the unknown account | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-046 | Accounts are listed in email order and filtered by state, All by default; the search is trimmed and ignores case | GivenSteps.cs, WhenSteps.cs, AccountThenSteps.cs |
| AC-047 | A search of only spaces is ignored and the filter alone applies | GivenSteps.cs, WhenSteps.cs, AccountThenSteps.cs |
| AC-048 | Administrators are never listed | GivenSteps.cs, WhenSteps.cs, AccountThenSteps.cs |
| AC-049 | A row gives the public display name and community state, and nothing private | GivenSteps.cs, WhenSteps.cs, AccountThenSteps.cs |
| AC-050 | The search on the public display name matches only the names the list shows | GivenSteps.cs, WhenSteps.cs, AccountThenSteps.cs |
| AC-051 | The registration month is taken in the account's own time zone | GivenSteps.cs, WhenSteps.cs, AccountThenSteps.cs |
| AC-052 | The deactivation date is taken in the administrator's time zone | GivenSteps.cs, WhenSteps.cs, AccountThenSteps.cs |
| AC-053 | Reactivating clears the deactivation date and reason | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, AccountThenSteps.cs |
| AC-054 | A deactivated account's waiting suggestion and feedback stay with the administrators | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, OtherThenSteps.cs |
| AC-055 | Active accounts work as before while another account is deactivated | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, OtherThenSteps.cs |
| AC-056 | A deactivated participant leaves the bands and the band summary on the next read | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, OtherThenSteps.cs |
| AC-057 | A deactivated contributor no longer counts towards a catalog habit's minimum | GivenSteps.cs, WhenSteps.cs, OtherThenSteps.cs |
| AC-058 | A reactivated participant is back in its band, with participation still on | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, OtherThenSteps.cs |
| AC-059 | A deactivated account's public display name stays reserved | GivenSteps.cs, WhenSteps.cs, AccountThenSteps.cs, OtherThenSteps.cs |
| AC-060 | A deactivated participant is in no band even though its participation stays on | GivenSteps.cs, WhenSteps.cs, AccountThenSteps.cs, OtherThenSteps.cs |
| AC-061 | Demo administration loading creates the four demo accounts | GivenSteps.cs, WhenSteps.cs, OtherThenSteps.cs |
| AC-062 | The demo accounts are listed with their state, month and community state | GivenSteps.cs, WhenSteps.cs, AccountThenSteps.cs |
| AC-063 | The demo feedback is exactly the four items of FR-050 | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-064 | Running demo administration loading again changes nothing | GivenSteps.cs, WhenSteps.cs, OtherThenSteps.cs, AccountThenSteps.cs, FeedbackThenSteps.cs |
| AC-065 | The Open count follows resolving and sending | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs |
| AC-066 | The deactivated demo account gets the deactivated notice | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, OtherThenSteps.cs |
| AC-067 | The demo administration accounts take no part in the community views | GivenSteps.cs, WhenSteps.cs, OtherThenSteps.cs |
| AC-068 | A reactivated contributor counts towards a catalog habit's performance again | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, OtherThenSteps.cs |
| AC-069 | A deactivated sender's waiting suggestion can still be decided and stays in the history | GivenSteps.cs, WhenSteps.cs, OtherThenSteps.cs |
| AC-070 | Administrator creation with a deactivated registered user's email changes nothing | GivenSteps.cs, WhenSteps.cs, FeedbackThenSteps.cs, AccountThenSteps.cs, OtherThenSteps.cs |
| AC-071 | The active demo administration accounts have the demo time zone and no name, goals or custom habits | GivenSteps.cs, WhenSteps.cs, OtherThenSteps.cs |

All step definition files are in `tests/HT.AcceptanceTests/StepDefinitions/F012/`. The support code is in
`tests/HT.AcceptanceTests/Support/F012/` (F012Context, F012Driver, F012Arrange, F012Text, F012Checks, F012Database,
F012Hooks).

## Unexpressible steps

None.

## Cross-feature changes

None.

## Missing packages

None.

## Interpretations and assumptions

- General (time): I applied acceptance.md's time rules. Setup runs at 2026-11-01T08:00:00Z. A Given step about feedback, deactivating or reactivating runs at 2026-11-30T11:00:00Z. A When step runs at 2026-11-30T12:00:00Z. A Then step, and each And step after it, runs at the When step's time unless it gives its own time. Once "the earlier demo tasks run at T" has run, every step that gives no time runs at T = 2026-12-05T10:00:00Z.
- General (the item's administrator): when a step needs the item's administrator before any Given step created it, the steps create it at the setup time. A catalog habit that an item names (for example `ReadingX034R01` in "has a daily goal on …") is created and published by the item's administrator at the setup time when the step first names it, as the conventions say.
- General (FR-031 composition): every earlier use case runs through the constructor that takes `IAccountStore`, where one exists (`CatalogService`, `CustomHabitService`, `CatalogAdministrationService`, `HabitSuggestionService`). Without the account store a use case could not check the acting user's stored state.
- AC-003 row 02: "with the topic "Bug report"". The send use case's topic parameter is the enum `FeedbackTopic?`, so a topic that is not in the list can only be passed as a value outside the four enum members. I pass `(FeedbackTopic)99`.
- AC-022 and AC-046: "with no filter". Both list use cases take a filter enum that cannot be null and has no optional parameter. So "no filter" passes the enum's default value (`default(FeedbackFilter)` and `default(AccountStateFilter)`), with no search (null). Plain "lists feedback" passes Open and plain "lists accounts" passes All, as the conventions say.
- "no public display name", "no community state", "no deactivation date", "no reason", "no note", "no account name": I read each as null in the result. The listing types are nullable strings or dates. `AdministrationTexts.None` ("-") is only a display text.
- Dates and times: "the date and time `2026-12-01 00:30`" is checked against `SentOn` and `SentAtTime`, and "the deactivation date `D`" against `DeactivatedOn`. "the registration month `November 2026`" is checked against the year and month of `RegisteredMonth`, not against the text form, because acceptance.md calls that form a notation.
- States, topics and community states are compared with the result's text properties (`StateText`, `TopicText`, `CommunityStateText`). Emails are compared ignoring case, as the conventions say.
- AC-010 and AC-049: "exactly … and nothing else". Every public property of the result must either give one of the named fields or be null. One named field may come from more than one property: the date and time from `SentOn`, `SentAtTime` and `SentAt`, the topic from `Topic` and `TopicText`, the state from `State` and `StateText`, and the registration month from `RegisteredMonth` and `RegisteredMonthText`. For an active account row this means `DeactivatedOn` and `DeactivationReason` must be null. For feedback, "its identifier" is checked as a non-empty identifier. For an account row, "its account identifier" must equal the identifier that the account's own sign-in gave.
- AC-010: "neither result contains …" checks the text of every property value of the list entry and of the read item.
- AC-049: "no row contains …" checks every row of the When step's account list, so every row of the shared database. The parenthetical after the texts is context and is not checked.
- AC-010: "the same fields" compares the read item with the list entry that the Then step before it checked.
- AC-018 row 02: "a note that is not "First note X018R02"" means a note exists and differs from that text. The note's exact stored form is not asserted (acceptance.md: FR-013 does not say the note is stored trimmed).
- AC-034 row 04: "reads the participation of `x`" is slice 9's read use case run by `x`. The step checks that the account named is the acting user, because the use case reads only the caller's own participation.
- AC-056 and AC-058: "C" is the band summary's count for the band label, read in the Given step. "C − 1" accepts the Gherkin's minus sign (U+2212) or a hyphen.
- AC-057: "Insufficient community data", no band and no contributor count. The check is `IsSufficient` false, `Band` null, `Contributors` null, and the text appearing in `BandText` or `ContributorsText`. This is how F010 checks the same phrase.
- AC-056, AC-057, AC-058 and AC-068: the band and performance labels ("70%+", "90%+") are compared with `BandView.Label`, `BandCount.Label` and `CatalogHabitPerformanceView.BandText`.
- AC-061 and AC-064: "the results are …" requires the loading outcome `Loaded`. The account results must be exactly those (email, text) pairs, in that order.
- AC-063: "exactly these entries, in this order" compares the When step's list (filter All) with the table row by row and requires the same number of entries.
- AC-067: B, S and P are the full results of the three community reads at T, compared by value equality.
- AC-059: "taking part does not succeed" means the participation save outcome is not `Saved`.
- AC-069: "rejecting succeeds" means the reject outcome is `Rejected`.
- Given steps that are written with their expected result ("…, which gave "X"") assert that result text. Given steps that are written as having succeeded assert the success outcome.
- "the result is X" compares X with the `Message` of the result of the item's When step. Sign-in and administrator creation results are compared the same way.

## Feedback addressed

No feedback file was given.
