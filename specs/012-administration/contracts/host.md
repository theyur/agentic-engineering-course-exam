# Contract: Host, pages, operator log and smoke check of administration

What `HT.Ui` and `tools/HT.SmokeCheck` add for this slice (HP-001 to HP-010). These are verified by bUnit, host and
smoke-check tests, not by acceptance tests. Texts come from `FeedbackTexts`, `AdministrationTexts` and `AccountTexts`.
`design/` changes first (spec "Design changes before build"), and each page follows its preview (constitution IV,
ADR 0008; research R-13).

## Routes (HP-002, HP-009)

| Route | Page | Access |
|---|---|---|
| `/admin`, `/admin/suggestions` | existing; Admin Tabs gain "Feedback" and "Accounts" | as today |
| `/admin/feedback`, `?filter=open\|resolved\|all`, `?feedback={id}` | Admin, Feedback tab (new page `AdminFeedback`); `filter` picks the filter (default and any other value: Open); choosing a filter writes it to the address (always, Open included) and drops `feedback`; `feedback` picks the selected row when the filtered list holds it (otherwise no row is selected and no detail card shows). Each row's Topic link is the anchor `/admin/feedback?filter={current}&feedback={id}` (an absolute path, since a bare `?…` would resolve against the base address `/`), so a prerendered request (smoke check, T076) can read the All list and an item's detail card (T067) | `[Authorize]`; a visitor is sent to sign in; a registered user gets the Not found page (`ListAsync` gives `NotAdministrator` → `Navigation.NotFound()`); a deactivated session never gets here (signed out at the request, HP-006) |
| `/admin/accounts`, `?filter=all\|active\|deactivated` | Admin, Accounts tab (new page `AdminAccounts`); the parameter picks the filter (default and any other value: All); choosing a filter writes it to the address (All removes it), so a filter can be linked and reloaded and a prerendered request can ask for it (T043) | same as `/admin/feedback` |

Hiding a control is never the protection: every page calls its use case with the signed-in acting user
(constitution III).

## Send feedback (HP-001)

- Shown only for a signed-in registered user (role claim `RegisteredUser`); not for an anonymous visitor or an
  administrator.
- Footer: `FeedbackLauncher` (`Components/Feedback/`, `@rendermode InteractiveServer`) holds the "Send feedback"
  button and its `FeedbackDialog`; focus returns to the button.
- Mobile menu: "Send feedback" is a `SiteNav` menu item. Choosing it closes the menu without moving focus and opens a
  `FeedbackDialog` that `SiteNav` renders outside the mobile-menu block; the dialog stops Esc's propagation; on close,
  focus returns to the mobile menu button (research R-13).
- `FeedbackDialog` (`HtDialog`): title "Send feedback"; sub line "Admins read every message"; Topic select with the
  four topics (`FeedbackTexts.TopicText`), no topic preselected; Message `TextArea` with the placeholder "What
  happened, or what would help you?" and the help "Do not paste private notes. Admins see your account email with the
  message."; primary "Send", secondary "Cancel". Focus on Topic at open; Esc and × close; focus returns as above.
- `SendAsync` refusals: `TopicMissing` under Topic, `MessageMissing` and `MessageTooLong` under Message
  (`aria-invalid`, `aria-describedby`); `Deactivated` ends the session through `DeactivatedSession.EndAsync` ("Sessions"
  below, research R-17; corrected in T057, critic-tasks-pass-1 MINOR-8); `NotSignedIn` and `NotRegisteredUser` as a
  Notice in the dialog. `Sent`: the dialog shows the Notice "Thank you, your feedback was sent." and clears the form.

## Admin Tabs (HP-002)

`AdminTabs` items, in order: "Catalog" (`/admin`, every catalog habit), "Suggestions" (`/admin/suggestions`, waiting
count), "Feedback" (`/admin/feedback`, `CountOpenAsync`), "Accounts" (`/admin/accounts`, no count). Each admin page
reads the counts it shows and passes them; the component calls nothing. Under the neutral privacy Notice of
`design/pages/PageAdmin`.

## Feedback tab (HP-003, `design/pages/PageAdminFeedback`)

- `SegmentedControl` Open · Resolved · All (Open selected first) and `SearchField`; both call `ListAsync`.
- `DataTable` columns Date, Topic, From, Message (one line, cut with …), Status (`Tag` "Open" / "Resolved", never
  colour alone), action "Mark resolved" or "Reopen" with an accessible name that includes the topic and the date.
  `EmptyState` when the list is empty.
- Selecting a row highlights it and shows the detail card below: topic, sender email, date and time, full message,
  `TextArea` "Internal note (admins only)", "Save note", and "Mark resolved" or "Reopen". Each action shows its result
  text as a Notice; refusals of `SaveNoteAsync` under the note field.
- As built (T067, T068): the Topic cell is the row's selection anchor `a.ht-row-link` to
  `/admin/feedback?filter={current}&feedback={id}` (`aria-current="true"` on the selected row's link, `tr.ht-row--selected`);
  on the circuit a click selects the row and writes the anchor to the address. The filter is the query parameter
  `?filter=open|resolved|all` (default Open). A success's text is a Notice `role="status"` above the table, a refusal of
  resolve, reopen or a note other than `NoteTooLong` (for example "This feedback does not exist.") a Notice `role="alert"`
  there; `NoteTooLong` sits under the note field, which keeps what was entered. The Open count is one `CountOpenAsync` call
  on every admin page (`/admin` and `/admin/accounts` at the first load, `/admin/suggestions` and `/admin/feedback` at
  every load).
- After resolve, reopen or a note, the list, the selected item and the Tabs' Open count are read again.

## Accounts tab (HP-004, HP-005, `design/pages/PageAdminAccounts`)

- `SegmentedControl` All · Active · Deactivated (All first) and `SearchField`; both call `ListAsync`.
- `DataTable` columns Account (email), Public name ("—" when none), Joined (the design's short form "Nov 2026" from
  `RegisteredMonth` through `DateTexts.ShortMonthYear`, "—" when none),
  Community (`CommunityStateText`, "—" when none), Status (`Tag` "Active" / "Deactivated"; under "Deactivated" the
  date and the reason in `.ht-muted`), action "Deactivate" (danger) or "Reactivate" (secondary) with an accessible
  name that includes the email. Closing line: "Accounts show only sign-in and community data. Goals, records, notes and
  reports of a person are never shown here."
- `DeactivateDialog` (`Components/Administration/`, `HtDialog`):
  - Deactivate: title "Deactivate account?"; sub line the email, and " · " and the public display name when the row
    shows one; the explanation "The person cannot sign in until you reactivate the account. Their data is kept, and
    they are removed from community views while deactivated."; required `TextArea` Reason, placeholder "Required.
    Shown to administrators only."; danger "Deactivate", secondary "Cancel". `ReasonMissing` and `ReasonTooLong`
    under the field; the other refusals as a Notice.
  - Reactivate: title "Reactivate account?"; the email, the deactivation date and reason; primary "Reactivate",
    secondary "Cancel".
  - Focus on the first field (or the primary button for Reactivate) at open; Esc and × close; focus returns to the
    row's action. After success the list is read again and the result text shows as a Notice.

## Sign in (HP-007, `design/pages/PageSignIn`)

`SignInForm` shows the Notice "This account is deactivated. Contact the administrators." for `SignInOutcome.Deactivated`
and keeps "Email or password is not correct." for `Failed`. No session is issued for `Deactivated`.

## Sessions (HP-006)

- Deactivating renews the security stamp (research R-02). The cookie's security-stamp validator (interval zero) signs
  the session out at its next request; the page's authorization then sends it to Sign in.
- `IdentityRevalidatingAuthenticationStateProvider.IsSecurityStampCurrentAsync` also returns false when the account's
  `DeactivatedAt` is set; the circuit is revalidated every 30 minutes (unchanged).
- Host test: two clients of one account; after `DeactivateAsync`, the other client's next request to `/goals` is
  redirected to Sign in. Unit test (`HT.UiTests`): `IsSecurityStampCurrentAsync` is false for a deactivated account
  whose stamp claim is current.
- An open page that gets `Deactivated` from any use case forces a reload of its address through the shared helper
  `DeactivatedSession.EndAsync`, which the cookie validator turns into a sign-out and the authorization into Sign in
  (research R-17). bUnit tests per page or dialog family, with a guard test over the `.razor` files that inject an
  Application service.

## Startup task (HP-008)

`StartupTasks.RunAsync` gains the step "Demo administration loading" after "Demo suggestion loading":
`DemoAdministrationService.LoadAsync(configuration[DemoPasswordKey])`. Log lines as the earlier demo tasks: a
non-`Loaded` result logs its message; each account logs its email and result text. No feedback message, note or reason
is logged (HP-010). A fault is logged without secrets and the start continues (ADR 0007). `StartupLogTests` and
`StartupTasksDemoTests` expect `demo19@example.com` to `demo22@example.com` after `demo18@example.com`, and the fault
test covers the new step. The deployment's success check is the smoke check that `.github/workflows/deploy-demo.yml`
runs after deploying; it needs the step's result through check 12 (below), with no log read, as in slice 10.
`tools/hosting/` does not change.

Settled in T075: the lines are `Demo administration loading: {result}` for a refusal ("no demo password configured",
"demo password does not meet the password rule") and `Demo account {email}: {created | already exists}` for each of
`demo19@example.com` to `demo22@example.com`, in order, with no further line per account; a fault is
`Demo administration loading failed; the app starts without it` (Error).

## Smoke check 12 (HP-008)

- Signs in only with active demo accounts (unchanged: `DemoDataService.DemoEmails`).
- New check 12, "Administration demo data": signs in as `demo19@example.com` with the demo password and expects the
  deactivated Notice; signs in as the configured administrator, reads `/admin/feedback` with the filter All and finds the four
  demo items (three "Open", one "Resolved") with their senders, and `/admin/accounts` with `demo19@example.com` as
  "Deactivated" with its reason. `PageReader` gains `ReadFeedbackRows` and `ReadAccountRows`.
- `SmokeCheckCoverage` gains one entry per parameter of `IDemoAdministrationStore.CreateDemoAdministrationAccountAsync`
  (the coverage rule of `specs/003-demo-hosting/contracts/smoke-check.md`, keyed by port, method, parameter name and
  type): `email`, `password`, `profile`, `deactivation`, `feedback`, so the total goes from 31 to 36; in the same change `RunnerBehaviourTests.GoodSite()`,
  `SmokeCheckHostTests`' exact lines and check list, `CoverageTests` (port list, total), and the coverage table and
  check 12 in `specs/003-demo-hosting/contracts/smoke-check.md`.

Settled in T076 (`tools/HT.SmokeCheck`):

- Line, after check 11: `demo administration demo19@example.com`; `PASS demo administration demo19@example.com (3 of 3)`,
  one count per part.
- Parts:
  1. On its own client, the sign-in post of `demo19@example.com` with the demo password answers 200 with
     `AccountTexts.SignInDeactivated` in its decoded HTML and no `Set-Cookie` starting with
     `.AspNetCore.Identity.Application`. It is the only use of `demo19`.
  2. Signed in as the configured administrator, as check 4 does: `GET /admin/feedback?filter=all`;
     `PageReader.ReadFeedbackRows(html)` (rows of the table "Feedback": Date, Topic, From, Message, Status and the Topic
     anchor's `href`) holds each item of `DemoAdministration.Accounts` by its message with its topic text, sender and
     state word; the Open ones come in the order of their day offsets (`demo20`, `demo21`, `demo22`), each date that many
     days after the next one's (the tool does not know T); the Resolved row's anchor (a path on the site) leads to a page
     whose card titled with the topic ("Other") holds `DemoAdministration.ResolvedNote`.
  3. `GET /admin/accounts`; `PageReader.ReadAccountRows(html)` (rows of the table "Registered accounts": Account, Public
     name, Joined, Community, the Status Tag and the line under it) has `demo19@example.com` "Deactivated" with the
     reason at the end of the line under the Tag and `demo20` to `demo22` "Active" and "Not taking part"; the four
     Joined cells are the same and not "—".
- Failure reasons, in order: "deactivated demo account is not refused at sign-in", "feedback does not hold the demo
  items", "feedback dates do not match the demo items", "resolved demo item has no note", "accounts do not show the demo
  states"; besides them "the sign-in was refused" (the administrator), "GET /admin/feedback?filter=all gave status n",
  "GET the resolved demo item gave status n" and "GET /admin/accounts gave status n". None names a message, note, reason
  or account name (HP-010).
- Coverage, 31 → 36: `email` (parts 1 to 3), `password` (part 1: the deactivated result needs the correct password),
  `profile` (part 3: listed as a registered user, "Not taking part", a Joined month), `deactivation` (parts 1 and 3),
  `feedback` (part 2); `CoverageTests.Ports` gains `IDemoAdministrationStore`.
- `PageReader` gains the public records `FeedbackListRow(Date, Topic, From, Message, Status, Href)` and
  `AccountListRow(Email, PublicName, Joined, Community, Status, StatusLine)` (the tool is outside the locked-API rule).
  The test fake `ScriptedHandler` gains `OnForm`, a response chosen from the posted form fields, so the good site
  refuses only `demo19`'s sign-in.

## Footer and design states this slice completes

- `Footer`: "Send feedback" for registered users (the slice 1 comment "comes with its slice" goes).
- Tests asserting absence that change (spec "Earlier requirements and tests this slice changes"): `FooterTests`
  (US5_AS6), `SiteNavTests`, `AdminTabsTests` (HP_004), `ShellTests`, `AdminSuggestionsHostTests`.

## Shared texts

`FeedbackTexts` (topics, dialog, results, tab labels), `AdministrationTexts` (results, dialog, column labels, closing
line, "Taking part" / "Not taking part", "Active" / "Deactivated"), `AccountTexts.Deactivated` and
`AccountTexts.SignInDeactivated`. Pages show a result's `Message` as given (ADR 0005).

`AdministrationTexts` members (T018, `HT.Application.Administration`):

- results: `NotAdministrator`, `NotFound`, `AdministratorAccount`, `AlreadyDeactivated`, `AlreadyActive`,
  `ReasonMissing`, `ReasonTooLong`, `AccountDeactivated` ("Account deactivated."), `AccountReactivated` ("Account
  reactivated.");
- state words: `ActiveState` ("Active"), `DeactivatedState` ("Deactivated"), `TakingPart`, `NotTakingPart`,
  `StateText(AccountState)`, `CommunityStateText(bool takesPart)`;
- Accounts tab: `AccountsTab` ("Accounts"), `SearchLabel` ("Search by email or public name"), `FilterLabel` ("Show"),
  `FilterAll`, `FilterActive`, `FilterDeactivated`, `AccountsTableLabel` ("Registered accounts"), `AccountColumn`,
  `PublicNameColumn`, `JoinedColumn`, `CommunityColumn`, `StatusColumn`, `AccountColumns` (the five titled headers in
  order; the action column has none), `None` ("—"), `DeactivationLine(DateOnly, reason)` ("2 Dec 2026 · {reason}"),
  `ClosingLine`, `Deactivate`, `Reactivate`, `DeactivateActionName(email)` ("Deactivate {email}"),
  `ReactivateActionName(email)` ("Reactivate {email}");
- settled here, as the design gives no wording: the EmptyState `NoAccounts` ("No accounts") and `NoAccountsText` ("No
  registered account matches this filter and search.");
- DeactivateDialog: `DeactivateTitle`, `ReactivateTitle`, `DeactivateSubtitle(email, publicDisplayName?)` (" · " and
  the name only when shown), `DeactivateExplanation`, `ReasonLabel` ("Reason"), `ReasonPlaceholder`,
  `DeactivatedOnText(DateOnly)` ("Deactivated 4 Dec 2026"), `Cancel`.

`FeedbackTexts` members (`HT.Application.Feedback`; T041 created the class with `FeedbackTab`, T050 adds the rest):

- topics: `SomethingDoesNotWork`, `IdeaForTheApp`, `CatalogContent`, `Other`, `TopicText(FeedbackTopic)` (throws for
  an undefined value);
- states: `OpenState` ("Open"), `ResolvedState` ("Resolved"), `StateText(FeedbackState)` (throws for an undefined
  value);
- send results: `NotRegisteredUser`, `TopicMissing`, `MessageMissing`, `MessageTooLong`, `Sent` ("Thank you, your
  feedback was sent.");
- review results: `NotAdministrator`, `NotFound`, `AlreadyResolved`, `AlreadyOpen`, `Resolved` ("Feedback
  resolved."), `Reopened` ("Feedback reopened."), `NoteTooLong`, `NoteSaved` ("Note saved.");
- "Send feedback" and FeedbackDialog: `SendFeedback` (the Footer button, the mobile menu item and the dialog title),
  `DialogSubtitle`, `TopicLabel` ("Topic"), `ChooseTopic` ("Choose a topic", the empty, disabled first option),
  `MessageLabel` ("Message"), `MessagePlaceholder`, `MessageHelp`, `Send`, `Cancel`;
- Feedback tab: `FeedbackTab` ("Feedback"), `SearchLabel` ("Search feedback"), `FilterLabel` ("Show"), `FilterOpen`,
  `FilterResolved`, `FilterAll`, `FeedbackTableLabel` ("Feedback"), `DateColumn`, `TopicColumn`, `FromColumn`,
  `MessageColumn`, `StatusColumn`, `FeedbackColumns` (the five titled headers in order; the action column has none),
  `MarkResolved`, `Reopen`, `ResolveActionName(FeedbackTopic, DateOnly)` ("Mark resolved: Something does not work, 30
  Oct"), `ReopenActionName(FeedbackTopic, DateOnly)` ("Reopen: Other, 21 Oct"), `SelectedFeedbackLabel` ("Selected
  feedback"), `SentLine(email, DateOnly, TimeOnly)` ("anna.k@example.com · 30 Oct, 18:42", 24-hour time),
  `InternalNoteLabel` ("Internal note (admins only)") with its two parts `InternalNoteName` ("Internal note") and
  `AdminsOnly` ("(admins only)", shown muted), `NotePlaceholder` ("What was done"), `SaveNote`, the EmptyState
  `NoFeedback` ("No feedback here") and `NoFeedbackText`.
