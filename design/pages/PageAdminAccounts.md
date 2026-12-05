# PageAdminAccounts

Admin · Accounts tab: search, filter (All · Active · Deactivated) and a table of registered accounts.

- Columns: email, public display name (— when not taking part), joined, community state, Tag Active / Deactivated, action Deactivate (danger, DeactivateDialog) or Reactivate.
- Only registered users are listed, never administrators (they cannot be deactivated).
- Never show goal counts, consistency or any private data.

Changed 2026-12-05 for slice 11 (specs/012-administration, HP-004, D-2, D-3, D-7, spec "Design changes before build"): the guide did not say which accounts are listed (now registered users only, D-3) or what a Deactivated row shows (now its public name while participation is on, no community state, and the deactivation date and reason under its Tag, D-7). The full preview's Tabs were buttons with an empty count on "Accounts"; they are now the link Tabs of `PageAdmin.md` with no count on "Accounts". The footer drops "Send feedback", which administrators do not get (D-1).

## Slice 11 state

The preview shows the page as slice 11 builds it (HP-004, HP-005, contracts/host.md "Accounts tab", ADR 0008). `/admin/accounts`; administrators only (a visitor is sent to sign in, a registered user gets the Not found page, HP-009).

- Head: "Administration", the neutral privacy Notice, then the Tabs of `PageAdmin.md`'s "Slice 11 state" with "Accounts" current (`aria-current="page"`).
- The filter row: `SearchField` "Search by email or public name" (`components/SearchField.md`), then at the right the `SegmentedControl` "Show" with All · Active · Deactivated, All pressed first. The filter is the query parameter `?filter=all|active|deactivated` (default All; any other value is All), so a filter can be linked and reloaded. The search matches the email, and the public display name only while participation is on; spaces only are ignored. The use case filters and searches; the page passes both.
- The table (`aria-label="Registered accounts"`, `th scope="col"`), in email order, registered users only (D-3):
  - **Account**: the email in bold;
  - **Public name**: the public display name while participation is on, also for a Deactivated account (its name stays reserved, FR-034); "—" when there is none;
  - **Joined**: the registration month in the design's short form "Nov 2026" (`DateTexts.ShortMonthYear` of `RegisteredMonth`, in the listed account's own time zone); "—" when there is none;
  - **Community**: "Taking part" or "Not taking part" in `ht-muted`; "—" for a Deactivated account (its participation is suspended);
  - **Status**: a Tag with its word, "Active" (neutral) or "Deactivated" (strong), never colour alone; under "Deactivated", in `ht-muted`, "{d MMM yyyy} · {reason}" (`DateTexts.DayMonthYear` of `DeactivatedOn`, in the acting administrator's time zone, D-7);
  - the action: danger "Deactivate" on an Active row, secondary "Reactivate" on a Deactivated row, each with `aria-haspopup="dialog"` and an accessible name that includes the email ("Deactivate anna.k@example.com", "Reactivate spam.bot@example.com"). Both open the DeactivateDialog (`components/DeactivateDialog.md`).
- The closing line under the table, in `ht-muted`: "Accounts show only sign-in and community data. Goals, records, notes and reports of a person are never shown here."
- After a successful Deactivate or Reactivate, the list is read again and the result text ("Account deactivated." or "Account reactivated.") shows as a Notice (`role="status"`) above the table.
- No goal count, consistency, band, time zone, account name or any private data, ever (FR-022).
- The footer has no "Send feedback" (D-1).
- Every text comes from `AdministrationTexts` and the use cases' results; the page filters, searches and orders nothing itself, and its dates come from `DateTexts`.
- The preview: five accounts, two of them Deactivated (one keeping its public name); the Notice after "Deactivate".
