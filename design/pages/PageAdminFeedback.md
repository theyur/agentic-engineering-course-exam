# PageAdminFeedback

Admin · Feedback tab: filter (Open · Resolved · All), search, a table of messages and the opened message below.

- Table: date, topic, sender email, message (one line, cut with …), Tag Open / Resolved, action Mark resolved / Reopen. The selected row is highlighted.
- Detail card: full message, an internal admin note, Mark resolved or Reopen, Save note. There is no reply-by-email in version 1.

Changed 2026-12-05 for slice 11 (specs/012-administration, HP-003, spec "Design changes before build"): the full preview had All pressed with no rule for the first filter (now Open first, FR-010), Tabs as buttons (now the link Tabs of `PageAdmin.md`), inline styles for the selected row and the one-line message (now `ht-row--selected` and `ht-cell--clip` in `css/ht-components.css`), row actions without accessible names that tell the rows apart, and no EmptyState. The footer drops "Send feedback", which administrators do not get (D-1). No text called the internal note a "comment", so none was replaced.

## Slice 11 state

The preview shows the page as slice 11 builds it (HP-003, contracts/host.md "Feedback tab", ADR 0008). `/admin/feedback`; administrators only (a visitor is sent to sign in, a registered user gets the Not found page, HP-009).

- Head: "Administration", the neutral privacy Notice, then the Tabs of `PageAdmin.md`'s "Slice 11 state" with "Feedback" current (`aria-current="page"`) and its Open count.
- The filter row: the `SegmentedControl` "Show" with Open · Resolved · All, Open pressed first, then at the right the `SearchField` "Search feedback". The filter is the query parameter `?filter=open|resolved|all` (default Open), so a filter can be linked and reloaded. The search matches the message, the topic or the sender email; spaces only are ignored. The use case filters and searches; the page passes both.
- The table (`aria-label="Feedback"`, `th scope="col"`), newest first (by time of sending, then by identifier), as the use case gives it:
  - **Date**: `DateTexts.DayMonth` of `SentOn` in bold ("30 Oct"), in the acting administrator's time zone;
  - **Topic**: the topic text, as a link (`a.ht-row-link`) to `?filter={current}&feedback={id}` that selects the row; the selected row's link has `aria-current="true"` and its row `tr.ht-row--selected` (highlighted);
  - **From**: the sender's email in `ht-muted`;
  - **Message**: the message on one line, cut with … (`td.ht-cell--clip`);
  - **Status**: a Tag with its word, "Open" (strong) or "Resolved" (neutral), never colour alone;
  - the action: secondary "Mark resolved" on an Open item, ghost "Reopen" on a Resolved one, each with an accessible name that includes the topic and the date ("Mark resolved: Something does not work, 30 Oct", "Reopen: Other, 21 Oct").
- Without the `feedback` parameter, or when it names no item of the list, no row is selected and no detail card shows.
- The detail card of the selected row (`section.ht-card`, `aria-label="Selected feedback"`):
  1. the head: the topic (`h2.ht-card__title`) and, at the right, "{email} · {d MMM}, {HH:mm}" (`ht-muted`; `DateTexts.DayMonth` of `SentOn` and the 24-hour `SentAtTime`, in the acting administrator's time zone);
  2. the full message as `blockquote.ht-quote`;
  3. the `TextArea` "Internal note (admins only)", "(admins only)" in `ht-muted`, placeholder "What was done", filled with the saved note, no `maxlength`;
  4. the actions (`ht-form-actions`): primary "Mark resolved" (or "Reopen" on a Resolved item) and secondary "Save note".
- Each action shows its result text as a Notice (`role="status"`) above the table: "Feedback resolved.", "Feedback reopened.", "Note saved.". A refusal of resolve or reopen ("This feedback is already resolved.", "This feedback is already open.", "This feedback does not exist.") is a Notice (`role="alert"`) above the table. `NoteTooLong` ("The note can have at most 500 characters.") sits under the note field (`ht-field__error`) with `aria-invalid="true"` and `aria-describedby`; the note keeps what was entered.
- After resolve, reopen or a note, the list, the selected item and the Tabs' Open count are read again.
- EmptyState (`components/EmptyState.md`, the `list-checks` icon, no action) in place of the table when the list is empty: "No feedback here" with "Feedback that registered users send appears here, newest first." (settled here, T005).
- The footer has no "Send feedback" (D-1).
- Every text comes from `FeedbackTexts` and the use cases' results; the page filters, searches, orders and counts nothing itself, and its dates come from `DateTexts`.
- The preview: four items under All, the first selected; the Notice after "Save note"; a note of more than 500 characters; Open with nothing open.
