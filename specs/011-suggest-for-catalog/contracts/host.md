# Contract: Host, pages, operator log and smoke check of habit suggestions

What `HT.Ui` and `tools/HT.SmokeCheck` add for this slice (HP-001 to HP-013). These are verified by bUnit, host and
smoke-check tests, not by acceptance tests. Texts come from `SuggestionTexts`. `design/` changes first, and each page
follows its preview's slice-10 state (constitution IV, ADR 0008; research R-11).

## Routes (HP-006)

| Route | Page | Access |
|---|---|---|
| `/custom-habits` | My custom habits: action, Tag, SuggestDialog | Registered users (existing). |
| `/custom-habits/{id}` | Custom habit page: action, Tag, privacy line; `?suggest=1` opens the SuggestDialog | Registered users (existing). |
| `/profile?tab=custom-habits` | Profile, Custom habits tab: Tag, "Suggest for catalog" link to `/custom-habits/{id}?suggest=1` | Registered users (existing). |
| `/admin` | Admin, Catalog tab (Tabs added) | `[Authorize]`; a registered user gets the Not found page, as today (`Navigation.NotFound()` on the use case's `NotAdministrator`). |
| `/admin/suggestions`, `?suggestion={id}` | Admin, Suggestions tab (new); the parameter picks the current entry | `[Authorize]`; a visitor is sent to sign in; a registered user gets the existing refusal page, which is the Not found page that `/admin` shows (`ListQueueAsync` gives `NotAdministrator` → `Navigation.NotFound()`). The use case's text is not shown. |

Hiding a control is never the protection: every page calls its use case with the signed-in acting user
(constitution III).

## Custom-habit surfaces (HP-001, HP-002, HP-003)

- After the "Private" Tag: `SuggestionStateTag` with its word ("Suggested", "Published in catalog", "Accepted", "Not
  accepted"); under "Not accepted" the reason in `.ht-muted` when there is one. No Tag for no state.
- The ghost action "Suggest for catalog" (accessible name "Suggest {name} for catalog") only when the state is not
  "Suggested".
- `SuggestDialog` (`HtDialog`): title "Suggest for catalog"; subtitle "Custom habit · {name}"; the privacy text
  `SuggestionTexts.DialogPrivacy`: "Administrators will see this habit's name, description, category, intent and
  icon, your message, and your account name (or your email if you have no name). Your goals, records and notes stay
  private and unchanged."; the optional `TextArea` "Why is it useful for others?"; primary "Send suggestion",
  secondary "Cancel". A refusal shows under the field (`aria-invalid`, `aria-describedby`); `AlreadyWaiting` and
  `NotFound` show as a Notice in the dialog. On `Sent` the dialog closes, the list or page reloads, and focus returns
  to the habit's Tag. Focus moves to the TextArea on open; Esc and × close; focus returns to the action.
- The custom habit page's privacy card adds `SuggestionTexts.PrivacyLine`: "If you suggest it for the catalog,
  administrators see only what the suggestion sends, with your account name or email. An administrator may publish an
  independent copy; your habit and goals stay private." The line is on the New page's privacy card too (T005, T043;
  read in T082).
- Settled in T040 to T043 (the components' surface in `HT.Ui`, no Application change):
  - `SuggestionStateTag` (`Components/Suggestions/`) takes `Status` (`HabitSuggestionStatusView?`), `Part` (`Tag` or
    `Reason`) and `Place` (`Card` or `Row`), because the Tag and the reason sit in different places on each surface: the
    Tag is `span.ht-chip` with `tabindex="-1"` (it takes the focus after `Sent`; `FocusAsync`), the reason
    `p.ht-muted.ht-card__sub` (card, page head) or `div.ht-row__meta.ht-muted` (Profile row).
  - `SuggestDialog` takes `Open`, `OnClose`, `ReturnFocus`, `FocusOnClose`, `HabitId`, `HabitName`, `ActingUser` and
    `OnSent`, as `ExcuseDialog` does; the opener closes it after `OnSent`.
  - `HabitCard` gains `Suggestion` and `OnSuggest`, and `FocusSuggestActionAsync` / `FocusSuggestionTagAsync`; its
    other uses are unchanged (a custom-habit card shows "Suggest for catalog" in every state but "Suggested").
  - `TextArea` gains `OptionalText` (default "(optional)"), so the dialog's marker is `SuggestionTexts.Optional`.

## Admin Tabs (HP-004)

`AdminTabs` under the neutral privacy Notice on `/admin` and `/admin/suggestions`: link Tabs "Catalog" (`/admin`, the
catalog count) and "Suggestions" (`/admin/suggestions`, `ListQueueAsync`'s `Count`). No "Feedback" or "Accounts"
until slice 11 (ADR 0008). "+ New catalog habit" stays on the Catalog tab only.

## Suggestions page (`design/pages/PageAdminSuggestions`, slice-10 state; HP-005)

- Left: "Waiting for review · oldest first", one `ht-select-row` per entry ("{name}", "{category} · {intent} ·
  suggested {d MMM}"), each a link to `/admin/suggestions?suggestion={id}`, the current one highlighted
  (`aria-current="true"`). Without the parameter, or when it names no waiting suggestion, the oldest is current. Empty: `EmptyState` "No suggestions waiting".
- Right, for the current entry (`GetWaitingAsync`):
  - heading "Review suggestion", line "from {sender} · {d MMM}";
  - the message as `ht-quote` when there is one;
  - the editable fields: name, category, description, intent, icon (`HabitFieldsEditor` with the icon picker) and
    suggested starting goals 0 to 5 (`SuggestedStartingGoalEditor`, as `CatalogHabitForm`), starting from the
    suggestion's fields and none;
  - the statement "Publishing creates a new, independent catalog habit. The person's custom habit and goals are not
    changed or linked.";
  - primary "Approve & publish", secondary "Save as draft", danger "Reject".
  - A field refusal shows under its field (with the suggested starting goal's position); `NotWaiting` shows a Notice
    and reloads the queue.
  - On `Published` or `SavedAsDraft`: a `Notice Role="status"` "Published in catalog: {name}." or "Saved as a draft:
    {name}." with a link to `/admin/catalog/{id}`; the queue and history reload.
- `RejectDialog`: title "Reject this suggestion?", the optional `TextArea` "Reason (optional)" with the help "The
  person sees it with "Not accepted".", danger "Reject" and secondary "Cancel"; `ReasonTooLong` under the field.
  Settled in T058: the dialog calls `RejectAsync` itself and hands every result but `ReasonTooLong` to the page
  (`OnResult`), which closes it and reads everything again (`NotWaiting` as the page's Notice); `ReasonTooLong` keeps
  the help and adds the error after it (`TextArea.KeepHelp`). The review form's values start again only when another
  suggestion becomes current, so a refusal keeps what was entered; a queue link clears the Notices. The section
  "Suggested starting goals" is `SuggestedStartingGoalList`, shared with `CatalogHabitForm` (an `h3` in the review).
- Below: the section "Decided" with a `DataTable` (headers Habit, From, Sent, Decision, Decided, Reason; `scope="col"`)
  from `ListHistoryAsync`, the decision as a Tag with its word. Empty: `EmptyState` "No decided suggestions".
- Dates: the views carry `SentOn` and `DecidedOn`, the date of the instant in the acting administrator's own time
  zone (stored, else the installation's default), as every date of the app is (research R-11). The page shows them
  with the existing `DateTexts.DayMonth(DateOnly)` ("29 Oct"). No layer reads the machine's zone or culture
  (constitution II).

SC-002: opening the tab shows the oldest suggestion; "Approve & publish" decides it (2 actions); Reject takes 3
(Reject, Reject in the dialog, after opening the tab). A bUnit test counts them (T059): a host test cannot press a
button on the Blazor circuit (ADR 0006), so the host tests check the routes, authorization and prerendered content
(read in T082).

## Name help and Privacy page (HP-011, HP-012)

- `NameForm.Help` becomes "Home uses it to greet you. Administrators see it only on habits you suggest for the
  catalog." (Register and Profile Account tab).
- Privacy page: "What administrators can see" adds "The habits you suggest for the catalog, with your message and
  your account name (or email)."; the private-data card has one sentence for all four kinds of private data, whose
  second part becomes "Only you can see them, unless you suggest a custom habit for the catalog." (T008, T062; read in
  T082).

## Startup task (HP-008)

The eighth step of `StartupTasks`, "Demo suggestion loading", after "Demo community loading": a new scope,
`DemoSuggestionService.LoadAsync(configuration[DemoPasswordKey])`, logged with the existing templates of
`StartupTasks` (`Demo account {Email}: {Result}`, `Demo custom habits {Email}: {Result}`) and one new template,
`Demo suggestions {Email}: {Result}`, in the order of the work:

```text
Demo account demo16@example.com: created
Demo custom habits demo16@example.com: demo custom habits added
Demo suggestions demo16@example.com: demo suggestions added
… (demo17, demo18)
```

An account not created logs only its account line: `Demo account demo17@example.com: already exists` or
`… : catalog habit name already taken`. When the load is not `Loaded`, the one line is the new template
`Demo suggestion loading: {Result}` ("no demo password configured" or "demo password does not meet the password
rule"), as for the earlier demo tasks; a successful load writes no summary line. A fault is logged by the existing
`{Step} failed; the app starts without it` and does not stop the start.

The deployment's success check (ADR 0015) runs the smoke check; it requires demo suggestion loading's result through
check 11, which fails when the demo accounts or their suggestions are missing. No log is read, as in slice 9
(ADR 0032 "Results and checks").

## Smoke check 11 (HP-009)

`demo suggestions demo16@example.com`, after check 10:

1. Anonymous `GET /catalog`: `ReadHabitNames` includes "Stretch breaks" and not "Plant care" or "Night jogging".
2. For each of `demo16` to `demo18`, signing in with the demo password as check 10 does: `GET /custom-habits`,
   `PageReader.ReadSuggestionTags(html)` gives each habit's `(name, tag, reason)` equal to
   `DemoSuggestions.ExpectedTags` for that account, with "Too close to Walking." under "Night jogging".
3. Signed in as the configured administrator, as check 4 does: `GET /admin/suggestions`;
   `PageReader.ReadSuggestionQueue(html)` lists the three waiting names in `DemoSuggestions.ExpectedQueue` order with
   their links, and its "suggested" dates are one day apart in that order; following "Cold shower"'s link, the review
   line names "Demo Hana" and the quote is its message; `ReadTableText(html, "Decided")` lists "Night jogging",
   "Plant care" and "Stretch breaks" in that order with their decisions, each Decided date one day after its Sent
   date and the rows two days apart (FR-030's relative dates; the tool does not know T, research R-12).

Failure reasons, in order: "catalog does not list the published demo suggestion", "catalog lists an unpublished demo
suggestion", "custom habits do not show the expected suggestion states", "queue does not hold the demo
suggestions", "queue dates do not match the demo suggestions", "review does not show the demo sender", "history
does not hold the demo decisions", "history dates do not match the demo decisions". None names a habit, message,
reason or account name.

Coverage: `SmokeCheckCoverage.Entries` gains `IDemoSuggestionStore.CreateDemoSuggesterAsync`'s `email` (part 2),
`password` (part 2), `profile` (part 3, the account name as the sender "Demo Hana"; part 2, the account signs in) and
`habits` (parts 1 to 3); `CoverageTests.Ports` gains `IDemoSuggestionStore`.

## Shared texts

`SuggestionTexts` gives every text above besides those of application-api.md: `SuggestAction`, `SuggestActionName(name)`,
`DialogTitle`, `DialogSubtitle(name)`, `DialogPrivacy`, `MessageLabel`, `SendSuggestion`, `Cancel`, `PrivacyLine`,
`SuggestionsTab`, `QueueHeading`, `SuggestedOn(date)`, `ReviewHeading`, `From(sender, date)`, `Independence`,
`ApprovePublish`, `SaveAsDraft`, `Reject`, `RejectTitle`, `ReasonLabel`, `ReasonHelp`, `PublishedNotice(name)`,
`SavedAsDraftNotice(name)`, `NoSuggestionsWaiting`, `DecidedHeading`, `NoDecidedSuggestions`, the Decided column
headers. Dates use the existing `DateTexts.DayMonth`. Pages build none of them. Exact member names may be settled in tasks. Two texts stay
where they are today and only change: the name help is the existing `NameForm.Help` constant (HP-011), and the
Privacy page's two lines stay in `Privacy.razor` with its other lines (HP-012).

Settled in T028 (`src/HT.Application/Suggestions/SuggestionTexts.cs`, public static); every member, with its text:

| Member | Text |
|---|---|
| `MessageTooLong`, `AlreadyWaiting`, `NotWaiting`, `ReasonTooLong` | the refusals of application-api.md "Texts" |
| `Suggested`, `PublishedInCatalog`, `Accepted`, `NotAccepted` | the state words of application-api.md "Texts" |
| `StatusText(HabitSuggestionStatusKind)` | the state's word; throws `ArgumentOutOfRangeException` for an undefined value |
| `DecisionText(HabitSuggestionDecision)` | Published → "Published in catalog", SavedAsDraft → "Accepted", Rejected → "Not accepted"; throws for an undefined value |
| `SuggestAction` | Suggest for catalog |
| `SuggestActionName(name)` | Suggest {name} for catalog |
| `DialogTitle` | Suggest for catalog |
| `DialogSubtitle(name)` | Custom habit · {name} |
| `DialogPrivacy` | the privacy text of "Custom-habit surfaces" above |
| `MessageLabel` | Why is it useful for others? |
| `Optional` | (optional) — the `ht-muted` marker after `MessageLabel` and `ReasonLabel`, as the existing forms show it (`Reason <span class="ht-muted">(optional)</span>`); so "Reason (optional)" above is `ReasonLabel` + `Optional` |
| `SendSuggestion` | Send suggestion |
| `Cancel` | Cancel (both dialogs) |
| `PrivacyLine` | the custom habit page's line of "Custom-habit surfaces" above |
| `AdminTabsLabel` | Administration sections (the Tabs' `aria-label`, `PageAdmin.md` "Slice 10 state") |
| `CatalogTab` | Catalog |
| `SuggestionsTab` | Suggestions |
| `QueueHeading` | Waiting for review · oldest first |
| `SuggestedOn(DateOnly)` | suggested {d MMM} |
| `QueueMeta(Category, Intent, DateOnly)` | {category} · {intent} · suggested {d MMM}, the enum names (`Category.ToString()`, `Intent.ToString()`) |
| `ReviewHeading` | Review suggestion |
| `From(sender, DateOnly)` | from {sender} · {d MMM} |
| `Independence` | Publishing creates a new, independent catalog habit. The person's custom habit and goals are not changed or linked. |
| `ApprovePublish` | Approve & publish |
| `SaveAsDraft` | Save as draft |
| `Reject` | Reject (the review's action and the dialog's danger button) |
| `RejectTitle` | Reject this suggestion? |
| `RejectSubtitle(name, sender, DateOnly)` | {name} · from {sender} · {d MMM} (the Reject dialog's sub line, `PageAdminSuggestions.md` "Slice 10 state") |
| `ReasonLabel` | Reason |
| `ReasonHelp` | The person sees it with "Not accepted". |
| `PublishedNoticeLead`, `SavedAsDraftNoticeLead`, `NoticeEnd` | "Published in catalog:", "Saved as a draft:", "." — the parts around the linked name, so the page renders `{Lead} <a>{name}</a>{NoticeEnd}` without building text |
| `PublishedNotice(name)` | Published in catalog: {name}. |
| `SavedAsDraftNotice(name)` | Saved as a draft: {name}. |
| `NoSuggestionsWaiting`, `NoSuggestionsWaitingText` | No suggestions waiting / Habits that registered users suggest for the catalog appear here, oldest first. |
| `DecidedHeading` | Decided |
| `DecidedTableLabel` | Decided suggestions (the table's `aria-label`) |
| `NoDecidedSuggestions`, `NoDecidedSuggestionsText` | No decided suggestions / Suggestions you publish, save as draft or reject are listed here. |
| `HabitColumn`, `FromColumn`, `SentColumn`, `DecisionColumn`, `DecidedColumn`, `ReasonColumn` | Habit, From, Sent, Decision, Decided, Reason |
| `DecidedColumns` | the six headers in that order |
| `NoReason` | — (the Reason cell without a reason) |
