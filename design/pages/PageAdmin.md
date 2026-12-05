# PageAdmin

The admin page: privacy Notice, Tabs for Catalog, Suggestions, Feedback and Accounts, each a DataTable.

- The neutral privacy Notice is always visible above the tabs.
- Catalog tab: "+ New catalog habit" primary; rows with Published / Draft tags and Edit, Publish / Unpublish.
- Accounts tab: Deactivate / Reactivate as `ht-btn--danger` / secondary with confirmation. No access to private data anywhere.

## Slice 2 state

The second part of the preview shows the page as slice 2 builds it (US3-AS20, HP-009, ADR 0008).

- Heading "Administration" with primary "+ New catalog habit" (→ the administrator's catalog habit form, `PageAdminCatalogHabit`), then the neutral privacy Notice.
- One section only, the catalog, so there are no Tabs: Suggestions (slice 10), Feedback and Accounts (slice 11) come later.
- SearchField "Search catalog" and "Showing N of M": N is the number of habits listed after the search, M the number of all catalog habits.
- The table: Habit, Category, Intent, Status, and the row actions. No "Updated" column until time zones are decided (slice 4).
- Status is a Tag with its word: "Draft" and "Unpublished" neutral, "Published" strong. Never colour alone.
- Row actions: ghost "Edit" (→ the form), then primary "Publish" for a Draft or Unpublished habit, or secondary "Unpublish" for a Published one. Each action's accessible name includes the habit's name ("Publish Cold shower"). Publish and Unpublish act at once and the row shows the new state; there is no confirmation in this slice.
- Rows are in name order, every state mixed.

## Slice 4 state

The last part of the preview shows the page as slice 4 builds it (HP-008, ADR 0008).

- The table is the slice 2 one; it still has no "Updated" column (slice 2 HP-009; no page of slice 4 needs it).
- "Unpublish" on a Published habit that at least one goal uses opens a Dialog first (`components/Dialog`): the title "Unpublish this habit?", the sub line "Reading · Published", then "2 goals use this habit." ("1 goal uses this habit." for one) and "The goals keep working for their owners. No new goal can be based on this habit until you publish it again.", then primary "Unpublish" and secondary "Cancel". The Dialog shows the number only: no owner, email, goal name or setting.
- "Unpublish" in the Dialog unpublishes the habit and the row shows "Unpublished". Cancel, × and Esc close the Dialog and nothing changes; focus returns to the row's "Unpublish".
- A habit that no goal uses is unpublished at once, as in slice 2.

## Slice 10 state

The last part of the preview shows the Catalog tab as slice 10 builds it (HP-004, plan "Spec discrepancies" 4, contracts/host.md "Admin Tabs", ADR 0008).

- The heading "Administration" alone: "+ New catalog habit" leaves the page head.
- Under the neutral privacy Notice, the link Tabs (`AdminTabs`: `nav.ht-tabs` with `aria-label="Administration sections"`, `components/Tabs.md`), on `/admin` and on `/admin/suggestions`:
  - "Catalog" (`/admin`) with `span.ht-count` the number of every catalog habit, any state (the M of "Showing N of M");
  - "Suggestions" (`/admin/suggestions`) with the number of waiting suggestions (`ListQueueAsync`'s `Count`), "0" when none waits.

  The current tab has `aria-current="page"`. "Feedback" and "Accounts" stay in the full preview and are present from slice 11 (see "Slice 11 state" below; ADR 0008).
- The Catalog tab: the search row of slice 2 ("Search catalog", then "Showing N of M") ends with primary "+ New catalog habit" (→ `PageAdminCatalogHabit`), so the action is on the Catalog tab only (settled here, T009). The table (`aria-label="Catalog habits"`), its Tags, its row actions and slice 4's Unpublish Dialog are unchanged.
- A registered user still gets the Not found page on `/admin`; a visitor is sent to sign in.

## Slice 11 state

The last part of the preview shows the Tabs as slice 11 builds them (HP-002, contracts/host.md "Admin Tabs", ADR 0008).

- Under the neutral privacy Notice, the link Tabs (`AdminTabs`: `nav.ht-tabs` with `aria-label="Administration sections"`), on `/admin`, `/admin/suggestions`, `/admin/feedback` and `/admin/accounts`, in this order:
  - "Catalog" (`/admin`) with the number of every catalog habit, as in slice 10;
  - "Suggestions" (`/admin/suggestions`) with the number of waiting suggestions, as in slice 10;
  - "Feedback" (`/admin/feedback`, `pages/PageAdminFeedback.md`) with `span.ht-count` the number of Open feedback items (`CountOpenAsync`), "0" when none is open;
  - "Accounts" (`/admin/accounts`, `pages/PageAdminAccounts.md`) with no count.

  The current tab has `aria-current="page"`. Each admin page reads the counts it shows and passes them; the component calls nothing.
- The footer has no "Send feedback" on any admin page: administrators do not get it (D-1, `components/Footer.md`).
- The Catalog tab and the Suggestions tab are otherwise unchanged.
