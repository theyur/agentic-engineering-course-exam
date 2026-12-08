# Contract: smoke check `tools/HT.SmokeCheck`

Research R-06. Decides whether a deployment or refresh succeeded (HP-017, SC-005) and is the check of SC-006
(workflow mode `check`).

> **Slice 5 (ADR 0018).** [ADR 0018](../../../docs/adr/0018-evaluation-on-read-and-demo-history.md) adds demo
> history loading (`demo4@example.com`) and the daily scheduled refresh. This contract gains check 6
> `demo history demo4@example.com`, the second demo data port `IDemoHistoryStore` in the coverage rule, and a
> `Port` member in `CoverageEntry` (slice 5 HP-008, SC-005, research R-10,
> `specs/005-recording-and-evaluation/contracts/host.md` "Smoke check"). Checks 1 to 5 are unchanged.

> **Slice 6 (ADR 0021).** [ADR 0021](../../../docs/adr/0021-demo-report-loading.md) adds demo report loading
> (`demo5@example.com`). This contract gains three texts in check 6 (two stat labels of "Reading"'s page and the
> Home's "Due now" tile label), a check 7 `demo report demo5@example.com`, the third demo data port
> `IDemoReportStore` in the coverage rule, and the `PageReader` readers `ReadStatLabels`, `ReadTileLabels` and
> `ReadStatusChips` (slice 6 HP-008, research R-11, `specs/007-personal-reports/contracts/host.md` "Smoke check").
> Checks 1 to 5 are unchanged.

> **Slice 7 (ADR 0023).** [ADR 0023](../../../docs/adr/0023-demo-pause-loading.md) adds demo pause loading
> (`demo6@example.com`). This contract gains a check 8 `demo pause demo6@example.com`, the fourth demo data port
> `IDemoPauseStore` in the coverage rule, and the `PageReader` reader `ReadGoalMetas` with its `GoalMeta` records
> (slice 7 HP-011, `specs/008-excusals-and-pauses/contracts/host.md` "Smoke check"). Checks 1 to 7 are unchanged.

> **Slice 8 (ADR 0026).** [ADR 0026](../../../docs/adr/0026-demo-goal-change-loading.md) adds demo goal-change loading
> (`demo7@example.com`). This contract gains a check 9 `demo goal changes demo7@example.com`, the fifth demo data port
> `IDemoGoalChangeStore` in the coverage rule, and the `PageReader` readers `ReadAttemptLines` and `ReadTableText`
> (slice 8 HP-012, `specs/009-goal-changes/contracts/host.md` "Smoke check"). Checks 1 to 8 are unchanged.

> **Slice 9 (ADR 0029).** [ADR 0029](../../../docs/adr/0029-demo-community-loading.md) adds demo community loading
> (`demo8@example.com` to `demo15@example.com`). This contract gains a check 10 `demo community demo8@example.com`, the
> sixth demo data port `IDemoCommunityStore` in the coverage rule, and the `PageReader` readers `ReadBands`,
> `ReadPerformance` (with its `PerformanceRow` records) and `ReadBandNow` (slice 9 HP-012,
> `specs/010-community/contracts/host.md` "Smoke check"). Checks 1 to 9 are unchanged.

## Invocation

```text
dotnet run --project tools/HT.SmokeCheck -- <base-url> [--skip-http-redirect] [--warm-up-seconds <n>]
```

- `<base-url>`: the published `https://` address. Required.
- `--skip-http-redirect`: skip check 2 (local run without an HTTP front end).
- `--warm-up-seconds`: how long check 1 retries; default 300.
- Environment variables, required and non-empty: `HT_SMOKE_DEMO_PASSWORD`, `HT_SMOKE_ADMIN_EMAIL`,
  `HT_SMOKE_ADMIN_PASSWORD`. Secret values are never accepted as arguments. The workflow fails at its step 3
  before it calls the tool when a value is missing, so exit code 2 means a broken invocation, not missing
  configuration.
- Build the tool from the commit that runs on the hosted app (`Deployment__Commit`): its expected values come
  from that commit's `HT.Application`. The workflow does this in every mode.

## Checks, in order

Each check that signs in uses a new client with an empty cookie container. The checks class `SmokeCheckRunner`
takes a client factory (`Func<HttpClient>`), not one client: the tool's factory creates an `HttpClient` with its
own `CookieContainer`; the in-process host test passes the factory's `CreateBrowser`, which returns a new client
with its own cookies on every call.

| # | Name | Passes when |
|---|---|---|
| 1 | `home` | `GET /` returns 200 and the visitor Home within the warm-up time |
| 2 | `https-redirect` | `GET http://<host>/` returns 301, 302, 307 or 308 to `https://<host>/` |
| 3 | `catalog` | `GET /catalog` shows the name of every Published habit of `SeedCatalog.Habits` |
| 4 | `administrator` | the configured administrator signs in and `GET /admin` returns 200 |
| 5 | `demo <email>`, one per `DemoDataService.DemoEmails` | the account signs in with the demo password, `GET /custom-habits` shows the name of every habit of `DemoCustomHabits.For(<email>)`, `GET /goals` shows every name of `DemoGoals.DisplayNames(<email>)` (slice 4 HP-018), and for an account with a name (`DemoAccounts.NameFor(<email>)`: demo1, "Demo One") `GET /profile` has that name as its first `h1` |
| 6 | `demo history demo4@example.com` (slice 5) | `DemoHistoryService.DemoEmail` signs in with the demo password, `GET /goals` shows the 3 names of `DemoHistory.GoalNames`, the History card of "Reading, 20 min daily" contains "Met", "Failed", "Pending", "Due today", "12 min" and "Fell asleep early.", and the History card of "Yoga, 3 times a week" contains "Failed" and "Missed": 11 expected texts. Slice 6 adds 3: the stat labels "Consistency" and "Streak, commitments" among the stat labels of "Reading, 20 min daily"'s page, and "Due now" among the tile labels of `GET /`: 14 expected texts |
| 7 | `demo report demo5@example.com` (slice 6) | `DemoReportService.DemoEmail` signs in with the demo password, `GET /goals` shows the 3 names of `DemoReport.GoalNames`, the page of "Strength training, 2 times a week" has the stat label "Streak, weeks", and `GET /` has "Missed this week" among its tile labels and "Missed" among its status chips: 6 expected texts |
| 8 | `demo pause demo6@example.com` (slice 7) | `DemoPauseService.DemoEmail` signs in with the demo password, the page of "Meditation, 10 min daily", reached through its link on `GET /goals`, has "Excused" among its status chips, and `GET /goals?tab=paused` shows the goal "Drinking water, 8 glasses a day" with a meta text that starts "Paused until" in the same goal item: 3 expected texts |
| 9 | `demo goal changes demo7@example.com` (slice 8) | `DemoGoalChangeService.DemoEmail` signs in with the demo password, `GET /goals?tab=ended` shows the goal "Sugar, at most 1 sweet a day", the page of "Meditation, 5 min daily", reached through its link on `GET /goals`, has an attempt line that starts "Attempt 2 · started", the page of "Reading, 20 min daily" has in its Settings card the row "From …" with "25 min daily", and `GET /profile?tab=history` has the table "Goal history" with "Abandoned" in it: 4 expected texts |
| 10 | `demo community demo8@example.com` (slice 9) | As an anonymous visitor, `GET /community` shows "Demo Ada" in "90%+", "Demo Cleo" in "70%+", "Demo Eva" in "50%+" and "Demo Finn" in "Below 50%" among the Consistency Bands, and in the table "Catalog habit performance" "Yoga" with "90%+" and "6 contributors" (slice 12: the whole demo data's figure on a host where every startup task ran, `demo23` included; "5 contributors" before slice 12), "Reading" with "50%+" and "6 contributors", and "Walking" with "Insufficient community data"; then `DemoCommunity.FirstEmail` signs in with the demo password and `GET /profile?tab=community` shows "90%+" after "Your band now": 8 expected texts |
| 11 | `demo suggestions demo16@example.com` (slice 10) | As an anonymous visitor, `GET /catalog` lists "Stretch breaks" and neither "Plant care" nor "Night jogging"; `demo16` to `demo18` sign in with the demo password and `GET /custom-habits` shows each custom habit with its suggestion Tag ("Suggested", "Published in catalog", "Accepted", "Not accepted") and "Too close to Walking." under "Night jogging"'s "Not accepted"; the configured administrator signs in and `GET /admin/suggestions` lists "No phone in bed", "Gratitude notes" and "Cold shower" in that order, one day apart, the review of "Cold shower", through its link, says "from Demo Hana" and quotes its message, and the Decided table lists "Night jogging" (Not accepted, "Too close to Walking."), "Plant care" (Accepted) and "Stretch breaks" (Published in catalog) in that order, each decided one day after it was sent and the rows two days apart: 3 parts |
| 12 | `demo administration demo19@example.com` (slice 11) | A sign-in post as `demo19@example.com` with the demo password answers 200 with the Notice "This account is deactivated. Contact the administrators." and sets no session cookie; the configured administrator signs in, `GET /admin/feedback?filter=all` holds the four demo items with their topics, senders and states (three "Open", one "Resolved"), the Open ones newest first (`demo20`, `demo21`, `demo22`) one day apart, and the Resolved item's detail card, through its row anchor, holds the note "No action needed."; `GET /admin/accounts` shows `demo19@example.com` "Deactivated" with "Demo: misuse of the community display name." under its Tag and `demo20` to `demo22` "Active" and "Not taking part", all four with the same Joined month: 3 parts |
| 13 | `demo showcase demo23@example.com` (slice 12) | `DemoShowcaseService.DemoEmail` signs in with the demo password, `GET /goals` shows the 5 names of `DemoShowcase.GoalNames`, and `GET /community` shows `DemoShowcase.PublicName` ("John Doe") in the band row of `DemoShowcase.SignInBand` ("90%+"): 6 expected texts |

- Sign-in: `GET /sign-in`, read the antiforgery token and the `sign-in` handler, `POST /sign-in` with
  `Input.Email` and `Input.Password`, and expect a redirect that is not back to `/sign-in`.
- "Shows every": the check passes when all expected names are on the page, whatever else is there. Data that
  reviewers add does not fail it (SC-005, SC-006); missing demo data does. Names are compared in memory after
  HTML decoding and never printed.
- Check 6 (slice 5 research R-10):
  - Its expected texts all come from `HT.Application`: the goal names from `DemoHistory.GoalNames`, the state
    words from `RecordingText.State`, "12 min" from `RecordingText.Amount(Measurement.Duration, null,
    DemoHistory.PartialMinutes)` and the note from `DemoHistory.ReadingNote`. None is typed in the tool.
  - The goal page links come from `PageReader.ReadGoalLinks` on the same `GET /goals`: the `a.ht-goalitem__name`
    anchors with their `href`. A goal page is reached through the first anchor with the goal's name, and only
    when its `href` is a path on the same site (`/goals/…`), never an absolute or protocol-relative address.
  - The texts are matched only in the History card: `PageReader.ReadCardText(html, "History")` takes the first
    `section.ht-card` whose `h2.ht-card__title` is "History", up to that section's `</section>`, with tags
    removed, entities decoded and white space runs made one space. Each expected text must be an ordinal
    substring of it, so the Settings card's words cannot satisfy them.
  - On any weekday the texts lie in the History card's first 10 rows, so the check needs no "Show all":
    "Reading" shows Due today (R), Pending (R − 1, R − 2), Met (R − 3) and Failed with 12 minutes and the note
    (R − 6); "Yoga" shows Failed (week 2) and Missed (week 3).
  - A goal page is named by its position n in `DemoHistory.GoalNames` ("Reading" is 1, "Yoga" is 3), never by its
    name or its path, which holds an identifier read from the page.
  - Slice 6 (HP-008, research R-11): "Reading"'s page also has the stat labels "Consistency" and "Streak,
    commitments" (`PageReader.ReadStatLabels`: the text of every `.ht-stat__label`), and the Home has "Due now"
    (`PageReader.ReadTileLabels`: the text of every `.ht-tile__label`). Each must equal a whole label
    (`PageReader.ContainsAll`, ordinal), so a part of a label, the History card or a trend's sub line cannot satisfy
    it. "Streak, commitments" comes from `ReportText.StreakLabel`; "Consistency" and "Due now" are the labels of the
    GoalStats card and the StatTile, which `HT.Application` does not hold, so the tool names them once.
- Check 7 (slice 6 HP-008, research R-11):
  - The goal names come from `DemoReport.GoalNames`, "Streak, weeks" from `ReportText.StreakLabel` and "Missed" from
    `ReportText.State`; "Missed this week" is the StatTile's label, named once in the tool.
  - The page of "Strength training, 2 times a week" (position 2 in `DemoReport.GoalNames`) is reached as check 6
    reaches its goal pages: the first `a.ht-goalitem__name` with the name, whose `href` is a path on the same site.
    "Streak, weeks" must equal one of its stat labels, so the trend's sub line "last 12 weeks" does not count.
  - On the Home, "Missed this week" must equal a tile label and "Missed" a status chip's word
    (`PageReader.ReadStatusChips`: the text of every element with the class `ht-status`). On the Home only the
    Today rows carry status chips; GoalSummary and Recent notes have none.
  - Every expected text is matched whole and ordinally, as in checks 1 to 6.
- Check 8 (slice 7 HP-011):
  - The goal names come from `DemoPauses.GoalNames`, "Excused" from `ReportText.State`, and "Paused until" from
    `ReportText.PausedUntil` without its date (`DateTexts.ShortDate`), so no text is typed in the tool and the check
    holds whatever the hosted run date is.
  - The page of "Meditation, 10 min daily" (position 1 in `DemoPauses.GoalNames`) is reached as checks 6 and 7 reach
    their goal pages, from `GET /goals` (the Active tab, where the goal is listed). "Excused" must equal one of its
    status chips' words (`PageReader.ReadStatusChips`); R − 2 is Excused on any weekday, so it lies in the History
    card's first rows.
  - On the Paused tab, `PageReader.ReadGoalMetas` pairs each `a.ht-goalitem__name` with the text of the first
    `div.ht-goalitem__meta` after it and before the next goal item, without its chips (the Build or Reduce Tag and a
    Pending StatusChip). "Drinking water, 8 glasses a day" must equal one of those names, and its own meta text must
    start with "Paused until" (ordinal), so "Paused until" on another item does not count.
- Check 9 (slice 8 HP-012):
  - The goal names come from `DemoGoalChanges.GoalNames`, "25 min daily" from `DemoGoalChanges.WaitingTargetText`,
    "Abandoned" from `ReportText.OutcomeText`, "Attempt 2 · started" from `ReportText.AttemptStarted` for the number of
    "Meditation"'s latest attempt in `DemoGoalChanges.For` without its date (`DateTexts.DayMonth`), and "From" from
    `ReportText.From` without its date (`DateTexts.ShortDate`), so no text is typed in the tool and the check holds
    whatever the hosted run date is. "Goal history" is the label of the Profile's DataTable, named once in the tool.
  - On the Ended tab `GET /goals?tab=ended`, "Sugar, at most 1 sweet a day" (position 3) must equal one of the
    `a.ht-goalitem__name` names (`PageReader.ReadGoalNames`).
  - The pages of "Meditation, 5 min daily" (position 2) and "Reading, 20 min daily" (position 1) are reached as checks 6
    to 8 reach their goal pages, from `GET /goals` (the Active tab, where both are listed).
  - On "Meditation"'s page an attempt line (`PageReader.ReadAttemptLines`: the text of every `<span>` with the class
    `ht-attempt`, the line under the title) must start with "Attempt 2 · started " (ordinal); the Earlier attempts card
    and the History card cannot satisfy it.
  - On "Reading"'s page the Settings card's text (`PageReader.ReadCardText(html, "Settings")`) must hold "From " with
    "25 min daily" after it (ordinal). The card shows the later target only in its "From …" row, after the Target row
    ("20 min daily"), so the History card, another card or a later target before "From" does not count.
  - On the Profile's Goal history tab `GET /profile?tab=history`, the text of the table "Goal history"
    (`PageReader.ReadTableText`: the first `table.ht-table` whose `aria-label` is the label, up to its `</table>`, each tag
    made one space, entities decoded and white space runs made one space) must hold "Abandoned" (ordinal), the outcome
    of "Meditation"'s ended attempt 1. Another table's words or a chip outside the table do not count.
- Check 10 (slice 9 HP-012):
  - The names and their bands come from `DemoCommunity.ExpectedBands`, the habits and their figures from
    `DemoCommunityExpectations.WholeDemoDataPerformance` (slice 12 HP-004: `DemoCommunity.ExpectedPerformance` with
    `DemoShowcase.CommunityContributions` merged in, so "Yoga" has one contributor more; valid on a host where every
    startup task ran), demo8's band from `DemoCommunity.SignInBand`, and every text from
    `CommunityTexts` (`BandLabel`, `Contributors`, `InsufficientCommunityData`, `YourBandNow`, and the titles
    `CatalogHabitPerformanceTitle` and `WhatOthersCanSeeTitle`), so no text is typed in the tool. Every expected text is
    matched whole and ordinally.
  - Parts 1 to 4, on `GET /community` with a client that has not signed in: each name must be one of the names of the
    row of its band (`PageReader.ReadBands`: for each `div.ht-bandlist__row`, up to its own `</div>`, the text of its
    first `<b>`, the band label, mapped to the rest of the row's text without the "+ N more" button and the "No one in
    this band yet." line, split at ", "). The names behind "+ N more" are in the markup from the first render and count;
    a name in another band does not.
  - Parts 5 to 7, on the same page: the row of the table "Catalog habit performance" whose first cell equals the habit
    name (`PageReader.ReadPerformance`: each body row with at least three cells, its first cell's text mapped to its
    second and third, each tag made one space, entities decoded and white space runs made one space) must have the band
    cell `CommunityTexts.BandLabel(band)` and the contributors cell `CommunityTexts.Contributors(n)`, or, for a habit with
    neither ("Walking"), the band cell `CommunityTexts.InsufficientCommunityData`.
  - Part 8: `DemoCommunity.FirstEmail` signs in with another client, and on `GET /profile?tab=community`
    `PageReader.ReadBandNow` (in the card titled "What others can see", found as `ReadCardText` finds a card, the text of
    the first element with the class `ht-num` after the element whose text is "Your band now", or null) must equal
    `CommunityTexts.BandLabel(DemoCommunity.SignInBand)`. A participant in no band, or one who does not take part, has
    no such element, and a `.ht-num` in another card does not count.
- Check 11 (slice 10 HP-009, research R-12, ADR 0032; slice 10 contracts/host.md "Smoke check 11"):
  - The habit names, Tag words, reasons, senders, messages and decisions come from `DemoSuggestions` (`Emails`,
    `ExpectedTags`, `ExpectedQueue`, `ExpectedDecided`) and `SuggestionTexts` (the state words, `DecidedTableLabel`,
    `ReviewHeading`, `NoReason`, and `SuggestedOn` and `From` without their date), so no text is typed in the tool. Every
    expected text is matched ordinally.
  - Part 1, on `GET /catalog` with a client that has not signed in: `ReadHabitNames` includes the decided habit whose
    decision is "Published in catalog" ("Stretch breaks") and neither other decided habit ("Plant care", "Night jogging").
  - Part 2: each of `demo16` to `demo18` signs in with its own client, and on `GET /custom-habits` each expected
    `(habit, Tag, reason)` of `ExpectedTags` for that account must equal one card of `PageReader.ReadSuggestionTags` (per
    `article.ht-habit` up to its `</article>`: the `h3.ht-habit__name`, the chip right after the strong "Private" chip
    in `div.ht-habit__tags` or null, and the first `p` with both `ht-muted` and `ht-card__sub` or null). Other cards do
    not matter. Every account is read.
  - Part 3: the configured administrator signs in as check 4 does, and on `GET /admin/suggestions`:
    - queue: for each entry of `ExpectedQueue` in order, the first row of `PageReader.ReadSuggestionQueue` with its name,
      after the previous entry's row (rows of other suggestions may lie between), with an `href` that is a path on the
      same site and a "suggested {d MMM}" date part; the dates of the three rows are one day apart in that order;
    - review: the row of the entry with a message ("Cold shower") is followed, and on that page the text of the card
      "Review suggestion" (`ReadCardText`) holds "from " + its sender + " · " ("from Demo Hana · ") and its message;
    - history: in `ReadTableText(html, SuggestionTexts.DecidedTableLabel)` ("Decided suggestions"), for each entry of
      `ExpectedDecided` in order, after the previous one: its name, a sender, a Sent date, its decision word, a Decided
      date, then its reason (or "—"); each Decided date is one day after its Sent date, and each row's Decided date is
      two days after the next row's (FR-030: T − 5, T − 7, T − 9).
  - Dates are read back from `DateTexts.DayMonth`'s form ("3 Dec") without a year: a later date that falls before the
    earlier one in the year is in the next year (a step across New Year counts one year forward), and the year is taken
    as a leap year or not, whichever fits ("28 Feb" to "1 Mar" is one day in a common year, two in a leap year).
- Check 12 (slice 11 HP-008, ADR 0035; slice 11 contracts/host.md "Smoke check 12"):
  - The emails, topics, messages, states, note and reason come from `DemoAdministration` (`DeactivatedEmail`, `Emails`,
    `Accounts`, `ResolvedNote`), `FeedbackTexts` (`TopicText`, `OpenState`, `ResolvedState`, `FeedbackTableLabel`),
    `AdministrationTexts` (`ActiveState`, `DeactivatedState`, `NotTakingPart`, `None`, `AccountsTableLabel`) and
    `AccountTexts.SignInDeactivated`, so no text is typed in the tool. Every expected text is matched ordinally.
  - Part 1, on its own client: the sign-in post of `demo19@example.com` with the demo password (the form as above) must
    answer 200, its decoded HTML must hold `AccountTexts.SignInDeactivated`, and no `Set-Cookie` of the answer may start
    with `.AspNetCore.Identity.Application`. This is the only use of `demo19`; every other sign-in of the tool is an
    active account's (ADR 0035).
  - Part 2: the configured administrator signs in as check 4 does, and on `GET /admin/feedback?filter=all`, for each demo
    item, a row of `PageReader.ReadFeedbackRows` (per `tr` of the table "Feedback" with at least five `td`: the Date,
    Topic, From, Message and Status cells' text and the `href` of the Topic cell's `a.ht-row-link`) has its message,
    topic text, sender email and state word; other rows do not matter. The Open items' rows come in the order of their
    days before the run (newest first), each date (`DateTexts.DayMonth`'s form, read back as for check 11) that many days
    after the next one's. The Resolved item's row anchor, a path on the same site, is followed, and the text of the card
    titled with its topic (`ReadCardText`) holds its note.
  - Part 3: on `GET /admin/accounts`, for each of `DemoAdministration.Emails`, a row of `PageReader.ReadAccountRows` (per
    `tr` of the table "Registered accounts" with at least five `td`: the Account, Public name, Joined and Community
    cells' text, the Status cell's first `ht-chip` and its `div.ht-muted` line or null) with that email: the deactivated
    account "Deactivated" with its reason at the end of the line under the Tag, the others "Active" and "Not taking
    part"; the four Joined cells are the same and not "—".
  - Failure reasons, in order: "deactivated demo account is not refused at sign-in", "feedback does not hold the demo
    items", "feedback dates do not match the demo items", "resolved demo item has no note", "accounts do not show the
    demo states"; besides them "the sign-in was refused" (the administrator) and "GET <path> gave status <n>". None names a
    message, note, reason or account name (slice 11 HP-010).
- Check 13 (slice 12 HP-004, ADR 0036; slice 12 contracts/host.md "Smoke check", research R-06):
  - The goal names come from `DemoShowcase.GoalNames`, the public display name and its band from `DemoShowcase.PublicName`
    and `DemoShowcase.SignInBand`, and the band label from `CommunityTexts.BandLabel`, so no text is typed in the tool.
    Every expected text is matched whole and ordinally.
  - `DemoShowcaseService.DemoEmail` signs in with the demo password on a new client, as check 8 does.
  - Part 1, 5 expected texts: on `GET /goals`, the goal names (`PageReader.ReadGoalNames`) must hold each of the five
    names, as check 6 counts its goal names.
  - Part 2, 1 expected text: on `GET /community`, with the same client, the band row of "90%+" (`PageReader.ReadBands`, as
    for check 10's parts 1 to 4) must hold "John Doe"; a name in another band does not count.
- Timings, reported for SC-001 and never failing a check (one sample is not SC-001's 9 of 10):
  - `first`: the duration of the first request of check 1, from sending to the full response, whether it
    succeeded or not; when it did not succeed and a retry was needed, the line says `first <ms> ms (retried)`
    and the sample does not count for SC-001. Meaningful in `check` runs after the app has had no requests;
    after a deployment's start it measures the cold start instead.
  - `later`: for the first demo account that signs in, after its sign-in, the duration of `GET /custom-habits` together with
    every stylesheet and script the page links (`<link rel="stylesheet" href>`, `<script src>`), fetched one
    after another with that account's cookie, as a signed-in browser without a cache does (slice 1 research
    R-09: no-store, one security-stamp lookup per request). It does not include opening the interactive
    circuit. Checks 6 to 13 do not measure it.

## Coverage rule

All demo data is written through the demo data ports `IDemoDataStore` (ADR 0013, slice 2 research R-09),
`IDemoHistoryStore` (slice 5, ADR 0018), `IDemoReportStore` (slice 6, ADR 0021), `IDemoPauseStore` (slice 7, ADR 0023), `IDemoGoalChangeStore` (slice 8, ADR 0026), `IDemoCommunityStore` (slice 9, ADR 0029), `IDemoSuggestionStore` (slice 10, ADR 0032), `IDemoAdministrationStore` (slice 11, ADR 0035) and `IDemoShowcaseStore` (slice 12, ADR 0036). Every data parameter of every method of each port (all parameters but
the `CancellationToken`) has an entry in the smoke check's public coverage map `SmokeCheckCoverage`, keyed by
port, method name, parameter name and parameter type, with the check that verifies it:

| Port | Method | Parameter | Type | Check |
|---|---|---|---|---|
| `IDemoDataStore` | `CreateDemoAccountAsync` | `email` | `Email` | 5, the sign-in |
| `IDemoDataStore` | `CreateDemoAccountAsync` | `password` | `string` | 5, the sign-in |
| `IDemoDataStore` | `CreateDemoAccountAsync` | `customHabits` | `IReadOnlyList<HabitDefinition>` | 5, the custom habit names |
| `IDemoDataStore` | `CreateDemoAccountAsync` | `profile` | `DemoAccountProfile` | 5, the account name on Profile (slice 4 HP-018) |
| `IDemoDataStore` | `CreateDemoAccountAsync` | `goals` | `IReadOnlyList<DemoGoal>` | 5, the goal names on Goals (slice 4 HP-018) |
| `IDemoDataStore` | `TryCreateSeedCatalogAsync` | `habits` | `IReadOnlyList<SeedCatalogHabit>` | 3 |
| `IDemoHistoryStore` | `CreateDemoHistoryAccountAsync` | `email` | `Email` | 6 demo history: the sign-in |
| `IDemoHistoryStore` | `CreateDemoHistoryAccountAsync` | `password` | `string` | 6 demo history: the sign-in |
| `IDemoHistoryStore` | `CreateDemoHistoryAccountAsync` | `profile` | `DemoAccountProfile` | 6 demo history: the sign-in |
| `IDemoHistoryStore` | `CreateDemoHistoryAccountAsync` | `goals` | `IReadOnlyList<DemoHistoryGoal>` | 6 demo history: the goal names, and the states, partial amount and note on the goal pages |
| `IDemoReportStore` | `CreateDemoReportAccountAsync` | `email` | `Email` | 7 demo report: the sign-in |
| `IDemoReportStore` | `CreateDemoReportAccountAsync` | `password` | `string` | 7 demo report: the sign-in |
| `IDemoReportStore` | `CreateDemoReportAccountAsync` | `profile` | `DemoAccountProfile` | 7 demo report: the sign-in |
| `IDemoReportStore` | `CreateDemoReportAccountAsync` | `goals` | `IReadOnlyList<DemoHistoryGoal>` | 7 demo report: the goal names on Goals, the weeks streak label on a goal page, and a Missed result this week on the Home |
| `IDemoPauseStore` | `CreateDemoPauseAccountAsync` | `email` | `Email` | 8 demo pause: the sign-in |
| `IDemoPauseStore` | `CreateDemoPauseAccountAsync` | `password` | `string` | 8 demo pause: the sign-in |
| `IDemoPauseStore` | `CreateDemoPauseAccountAsync` | `profile` | `DemoAccountProfile` | 8 demo pause: the sign-in |
| `IDemoPauseStore` | `CreateDemoPauseAccountAsync` | `goals` | `IReadOnlyList<DemoPauseGoal>` | 8 demo pause: an Excused result on a goal page, and the paused goal with its Paused until meta on the Paused tab |
| `IDemoGoalChangeStore` | `CreateDemoGoalChangeAccountAsync` | `email` | `Email` | 9 demo goal changes: the sign-in |
| `IDemoGoalChangeStore` | `CreateDemoGoalChangeAccountAsync` | `password` | `string` | 9 demo goal changes: the sign-in |
| `IDemoGoalChangeStore` | `CreateDemoGoalChangeAccountAsync` | `profile` | `DemoAccountProfile` | 9 demo goal changes: the sign-in |
| `IDemoGoalChangeStore` | `CreateDemoGoalChangeAccountAsync` | `goals` | `IReadOnlyList<DemoGoalChangeGoal>` | 9 demo goal changes: the ended goal on the Ended tab, the attempt line and the later settings row on goal pages, and an Abandoned outcome in the Goal history |
| `IDemoCommunityStore` | `CreateDemoCommunityAccountAsync` | `email` | `Email` | 10 demo community: the sign-in |
| `IDemoCommunityStore` | `CreateDemoCommunityAccountAsync` | `password` | `string` | 10 demo community: the sign-in |
| `IDemoCommunityStore` | `CreateDemoCommunityAccountAsync` | `profile` | `DemoAccountProfile` | 10 demo community: the sign-in |
| `IDemoCommunityStore` | `CreateDemoCommunityAccountAsync` | `publicDisplayName` | `PublicDisplayName?` | 10 demo community: the names in their bands, and the Profile's band |
| `IDemoCommunityStore` | `CreateDemoCommunityAccountAsync` | `goals` | `IReadOnlyList<DemoHistoryGoal>` | 10 demo community: the bands and the catalog habit performance of Yoga, Reading and Walking |
| `IDemoSuggestionStore` | `CreateDemoSuggesterAsync` | `email` | `Email` | 11 demo suggestions: part 2, the sign-in |
| `IDemoSuggestionStore` | `CreateDemoSuggesterAsync` | `password` | `string` | 11 demo suggestions: part 2, the sign-in |
| `IDemoSuggestionStore` | `CreateDemoSuggesterAsync` | `profile` | `DemoAccountProfile` | 11 demo suggestions: part 2, the sign-in, and part 3, the account name as the sender of the review |
| `IDemoSuggestionStore` | `CreateDemoSuggesterAsync` | `habits` | `IReadOnlyList<DemoSuggestedHabit>` | 11 demo suggestions: part 1, the published and unpublished habits in the catalog; part 2, the suggestion states; part 3, the queue, the review and the Decided history |
| `IDemoAdministrationStore` | `CreateDemoAdministrationAccountAsync` | `email` | `Email` | 12 demo administration: part 1, the refused sign-in; part 2, the feedback senders; part 3, the listed accounts |
| `IDemoAdministrationStore` | `CreateDemoAdministrationAccountAsync` | `password` | `string` | 12 demo administration: part 1, the deactivated result, which needs the correct password |
| `IDemoAdministrationStore` | `CreateDemoAdministrationAccountAsync` | `profile` | `DemoAccountProfile` | 12 demo administration: part 3, listed as registered users, Not taking part, with one Joined month |
| `IDemoAdministrationStore` | `CreateDemoAdministrationAccountAsync` | `deactivation` | `DemoDeactivation` | 12 demo administration: part 1, the deactivated Notice at sign-in, and part 3, Deactivated with its reason |
| `IDemoAdministrationStore` | `CreateDemoAdministrationAccountAsync` | `feedback` | `IReadOnlyList<DemoFeedback>` | 12 demo administration: part 2, the four items with their topics, senders, states and dates, and the Resolved item's note |
| `IDemoShowcaseStore` | `CreateDemoShowcaseAccountAsync` | `email` | `Email` | 13 demo showcase: the sign-in |
| `IDemoShowcaseStore` | `CreateDemoShowcaseAccountAsync` | `password` | `string` | 13 demo showcase: the sign-in |
| `IDemoShowcaseStore` | `CreateDemoShowcaseAccountAsync` | `profile` | `DemoAccountProfile` | 13 demo showcase: the sign-in |
| `IDemoShowcaseStore` | `CreateDemoShowcaseAccountAsync` | `publicDisplayName` | `PublicDisplayName` | 13 demo showcase: the name in its band on the Community page |
| `IDemoShowcaseStore` | `CreateDemoShowcaseAccountAsync` | `goals` | `IReadOnlyList<DemoPauseGoal>` | 13 demo showcase: the goal names on Goals, and the name's band on the Community page; 10 demo community: the contributors of Yoga in the catalog habit performance |

That is 41 entries (10 until slice 5, 14 until slice 6, 18 until slice 7, 22 until slice 8, 27 until slice 9, 31 until slice 10, 36 until slice 11). A test (research R-11) reflects over every port and fails when a method or a data parameter has no entry, or an
entry no longer matches a parameter of its port. A slice that adds demo data adds a method or a parameter to a
port, adds a port, or changes a parameter's type, so its build of this test fails until it extends the check (a
new port is also added to the test's list of ports). A slice that ships before this slice is implemented is
covered by the tasks gate instead (plan, Gates): the test does not exist yet then.

## Output

One line per check, in order. Every check runs, also after an earlier one failed (a failed `home` does not stop
checks 2–13):

- a check with a list of expected names (`catalog`, `demo <email>`): `PASS <name> (<found> of <expected>)` or
  `FAIL <name>: <reason>`, where `<found>` counts the expected names present on the page, not the cards shown;
- `demo <email>` (slice 4 HP-018) stays one line per account over its pages. `<expected>` counts every expected
  name of its pages together: the custom habits, the goal display names and, for demo1, the account name.
  `<found>` counts those present on their own page, so a healthy account's line has `<found>` equal to
  `<expected>` (demo1 `5 of 5`, demo2 `4 of 4`, demo3 `5 of 5` today). Every page is still read; a `FAIL` names
  the first part that misses, in this order: `<n> of <m> custom habits shown`, `<n> of <m> goals shown`, or
  `account name not shown` (a page that does not return 200 gives `GET <path> gave status <code>` for its part).
  No name is printed;
- `demo history demo4@example.com` (slice 5), in check 5's form: `PASS demo history demo4@example.com (14 of 14)`
  (`11 of 11` until slice 6) when every expected text is found, otherwise `FAIL demo history demo4@example.com:
  <reason>`. Every page that can be reached is still read; the reason is the first failing part's, in this order:
  - `the sign-in was refused`, as in check 5;
  - `GET /goals gave status <code>`;
  - `<found> of 3 goal names shown`;
  - then for goal page 1 ("Reading"), and after it goal page 3 ("Yoga"): `no link for goal page <n>`,
    `GET goal page <n> gave status <code>`, or `<found> of <expected> texts on goal page <n> shown`; for goal
    page 1 then `<found> of 2 stat labels on goal page 1 shown` (slice 6);
  - `GET / gave status <code>` or `0 of 1 tile labels on the Home shown` (slice 6).

  No goal name, note, amount, goal path or other page content is printed;
- `demo report demo5@example.com` (slice 6), in check 6's form: `PASS demo report demo5@example.com (6 of 6)` when
  every expected text is found, otherwise `FAIL demo report demo5@example.com: <reason>`. Every page that can be
  reached is still read; the reason is the first failing part's, in this order:
  - `the sign-in was refused`;
  - `GET /goals gave status <code>`, or `<found> of 3 goal names shown`;
  - for goal page 2 ("Strength training"): `no link for goal page 2`, `GET goal page 2 gave status <code>`, or
    `0 of 1 stat labels on goal page 2 shown`;
  - `GET / gave status <code>`, `0 of 1 tile labels on the Home shown`, or `0 of 1 status chips on the Home shown`.

  No goal name, note, figure, goal path, label read from a page or other page content is printed;
- `demo pause demo6@example.com` (slice 7), in check 7's form: `PASS demo pause demo6@example.com (3 of 3)` when every
  expected text is found, otherwise `FAIL demo pause demo6@example.com: <reason>`. Every page that can be reached is
  still read; the reason is the first failing part's, in this order:
  - `the sign-in was refused`;
  - `GET /goals gave status <code>`, `no link for goal page 1`, `GET goal page 1 gave status <code>`, or
    `0 of 1 status chips on goal page 1 shown`;
  - `GET /goals?tab=paused gave status <code>`, `0 of 1 goal names on the Paused tab shown`, or
    `0 of 1 paused goal metas on the Paused tab shown`.

  No goal name, reason, note, figure, date, goal path, chip or meta text read from a page or other page content is
  printed;
- `demo goal changes demo7@example.com` (slice 8), in check 8's form: `PASS demo goal changes demo7@example.com (4 of 4)`
  when every expected text is found, otherwise `FAIL demo goal changes demo7@example.com: <reason>`. Every page that can
  be reached is still read; the reason is the first failing part's, in this order:
  - `the sign-in was refused`;
  - `GET /goals?tab=ended gave status <code>`, or `0 of 1 goal names on the Ended tab shown`;
  - `GET /goals gave status <code>`, `no link for goal page 2`, `GET goal page 2 gave status <code>`, or
    `0 of 1 attempt lines on goal page 2 shown`;
  - `GET /goals gave status <code>`, `no link for goal page 1`, `GET goal page 1 gave status <code>`, or
    `0 of 1 later settings rows on goal page 1 shown`;
  - `GET /profile?tab=history gave status <code>`, or `0 of 1 outcomes in the Goal history shown`.

  No goal name, note, ending note, outcome, figure, date, goal path, attempt line, row or table text read from a page or
  other page content is printed;
- `demo community demo8@example.com` (slice 9), in check 9's form: `PASS demo community demo8@example.com (8 of 8)` when
  every part holds, otherwise `FAIL demo community demo8@example.com: <reason>`. Every page that can be reached is still
  read; the reason is the first failing part's, in this order:
  - `GET /community gave status <code>`;
  - `<k> of 4 band names on the Community page shown` (parts 1 to 4);
  - `<k> of 3 catalog habit rows on the Community page shown` (parts 5 to 7);
  - `the sign-in was refused`;
  - `GET /profile?tab=community gave status <code>`, or `0 of 1 band lines on the Profile shown`.

  No public display name, habit name, band, count, page content or other figure is printed;
- `demo suggestions demo16@example.com` (slice 10), in check 10's form: `PASS demo suggestions demo16@example.com (3 of 3)`
  when its three parts hold, otherwise `FAIL demo suggestions demo16@example.com: <reason>`. The count is the three parts of
  HP-009, each counted once when it holds, as check 10's `(8 of 8)` counts its parts. Every page that can be reached is
  still read; the reason is the first failing part's, in this order:
  - part 1: `GET /catalog gave status <code>`, `catalog does not list the published demo suggestion`, or `catalog lists an
    unpublished demo suggestion`;
  - part 2, the first problem over the three accounts: `the sign-in was refused`, `GET /custom-habits gave status <code>`,
    or `custom habits do not show the expected suggestion states`;
  - part 3: `the sign-in was refused`, `GET /admin/suggestions gave status <code>`, `queue does not hold the demo
    suggestions`, `queue dates do not match the demo suggestions`, `GET the review page gave status <code>` or `review does
    not show the demo sender`, `history does not hold the demo decisions`, or `history dates do not match the demo
    decisions`.

  No habit name, message, reason, account name, email other than the check's own, state word, date, link or other page
  content is printed;
- `demo showcase demo23@example.com` (slice 12), in check 8's form: `PASS demo showcase demo23@example.com (6 of 6)` when
  every expected text is found, otherwise `FAIL demo showcase demo23@example.com: <reason>`. Every page that can be
  reached is still read; the reason is the first failing part's, in this order:
  - `the sign-in was refused` (then no page is read);
  - `GET /goals gave status <code>`, or `<found> of 5 goal names shown`;
  - `GET /community gave status <code>`, or `0 of 1 band names on the Community page shown`.

  No goal name, habit name, note, reason, amount, band, public display name, figure or other page content is printed;
- a check without a list (`home`, `https-redirect`, `administrator`): `PASS <name>` or `FAIL <name>: <reason>`;
- check 2 with `--skip-http-redirect`: `SKIP https-redirect`;
- a check that signs in and gets no response fails with `no response (<error>)` or `no response in time`.

Then `TIMING first <ms> ms[ (retried)], later <ms> ms (<n> requests)`, or `TIMING first <ms> ms[ (retried)], later n/a`
when no demo account signed in, then `RESULT PASS` or `RESULT FAIL`. "Every check line" means the lines before
`TIMING`. `<name>` contains a demo email or the word `administrator`, never the administrator email. No
password, habit name, goal name, account name, note, recorded amount, goal path or page content is printed.

## Exit codes

`0` all checks passed · `1` at least one check failed · `2` usage error (missing argument or environment
variable).

## Public surface

`Program.cs` only calls `SmokeCheckCommand.RunAsync(args, environment, output)`, which parses the arguments,
reads the three variables from the environment dictionary it is given, runs the checks and returns the exit
code. Its optional fourth parameter `createHandler` (`Func<HttpMessageHandler>?`) gives each new client its
handler, so tests run without a network; by default each client gets a new `HttpClientHandler` with its own
cookies that does not follow redirects.

Public types, so `HT.UiTests` tests the invocation, the checks, the page reading and the coverage without
starting a process:

- `SmokeCheckCommand`: `RunAsync(string[] args, IDictionary environment, TextWriter output,
  Func<HttpMessageHandler>? createHandler = null)` and `Parse(string[] args, IDictionary environment)`, which
  returns a `SmokeCheckParseResult` (options or a usage error that names no value);
- `SmokeCheckOptions`: the base URL, the three values, `SkipHttpRedirect` and `WarmUp`; its text form leaves
  out the passwords and the administrator email;
- `SmokeCheckRunner(Func<HttpClient> createClient, SmokeCheckOptions options, TextWriter output)` with
  `RunAsync()`, which writes the output lines and returns a `SmokeCheckResult` (the check lines, the `TIMING`
  line, the timings and `Passed`);
- `PageReader`, with `ReadGoalLinks(html)`, which returns `GoalLink` records (name, `href` or null), and
  `ReadCardText(html, title)` (slice 5); `ReadStatLabels(html)`, `ReadTileLabels(html)` and `ReadStatusChips(html)`
  (slice 6), each the decoded texts of its leaf elements in document order; `ReadGoalMetas(html)` (slice 7), which
  returns `GoalMeta` records (the goal item's name, and its meta text without chips or null); `ReadAttemptLines(html)`,
  the decoded texts of the attempt lines in document order, and `ReadTableText(html, label)`, the text of the labelled
  table or null (slice 8); `ReadBands(html)`, the band labels mapped to their names, `ReadPerformance(html)`, which
  maps each catalog habit to a `PerformanceRow` record (band cell, contributors cell), and `ReadBandNow(html)`, the band
  on the Profile's Community tab or null (slice 9); `ReadSuggestionTags(html)`, which returns a `SuggestionTag` record per
  custom-habit card (name, suggestion Tag or null, reason line or null), and `ReadSuggestionQueue(html)`, which returns a
  `SuggestionQueueRow` record per queue row (name, its "suggested {d MMM}" date part or null, `href` or null) (slice 10);
- `SmokeCheckCoverage`, whose `Entries` are `CoverageEntry` records (port type, method, parameter, parameter
  type, check).

The tool's `Program` stays internal.
