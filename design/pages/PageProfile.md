# PageProfile

The personal profile: header with avatar, name and email, then Tabs for Account, Community, Goal history and Custom habits.

- Shown with the Community tab: participation Toggle, public display name field, and a card that lists exactly what others can and cannot see.
- Goal history (ended attempts with outcome Achieved / Abandoned / No longer relevant) uses a `DataTable`.

## Slice 1 state (Account only)

The second part of the preview shows Profile as slice 1 builds it (HP-014, ADR 0008).

- Header: the large avatar with the first letter of the email in upper case ("Y"), the email as the heading, and "Profile" as the muted line. No name and no "member since": slice 1 has neither.
- One section only, so there are no Tabs: `design/components/Tabs` asks for 2 to 5 tabs. The section is one Card titled "Account". Tabs come back when a second section ships (Community, slice 9); Account is then the first tab.
- Account content: the email (KeyValue), then the form "Change password" with Current password, New password (the rule "At least 8 characters, with a number." as help text), Repeat new password and the primary button "Change password".
- Refusals sit under their field as `ht-field__error`, one at a time: "The current password is not correct." under Current password, the password rule under New password, "The passwords do not match." under Repeat new password.
- After a successful change: the Notice "Your password is changed." (`role="status"`) above the form, and all three fields are empty.

## Slice 2 state (Account and Custom habits)

The third part of the preview shows Profile as slice 2 builds it for registered users (HP-008, US4-AS14, ADR 0008). An administrator's Profile keeps the slice 1 state: Account only, without Tabs (administrators have no custom habits).

- The same header, then the link Tabs "Account" (`/profile`) and "Custom habits" (`/profile?tab=custom-habits`). They are links, so the page stays a normal page and the change-password form keeps working.
- Account: the slice 1 content unchanged (the email and the "Change password" form with its states).
- Custom habits: a Card "Custom habits" with secondary "+ Create custom habit" (→ the custom habit form), the line "Private habits for your own goals. Only you can see them.", then one row per custom habit in name order: glyph, name, category and intent, the strong "Private" Tag and "Edit" (→ the custom habit form). With none, an EmptyState "No custom habits yet" with "+ Create custom habit".

## Slice 4 state

The last part of the preview shows Profile as slice 4 builds it (HP-015, HP-017, ADR 0008). An administrator's Profile has the same header and Account content, without Tabs.

- Header: the large avatar with the first letter of the account name in upper case ("Y" for Yuri), or of the email without a name; then
  - with a name: the name as the `h1` and the muted line "yuri@example.com · member since November 2026";
  - without a name: the email as the `h1` and "member since November 2026";
  - an account created before slice 4 has no "member since": with a name the muted line is the email alone; without a name the header is the slice 1 one (the email and "Profile").
  "member since" gives the month and year of creation in the account's time zone.
- The Account tab, in one Card "Account": the email (KeyValue), then the "Name" form, the "Time zone" form and "Change password", each with its own button. The Name and Time zone forms use secondary "Save"; "Change password" stays the primary button.
  - "Name (optional)" with the help "Home uses it to greet you. Administrators see it only on habits you suggest for the catalog." (slice 10, HP-011; slice 4 had "Only you can see it. Home uses it to greet you."). After Save: the Notice "Your name is changed." (`role="status"`) above the field, and the avatar letter follows the new name. A name of more than 60 characters: "The name can have at most 60 characters." under the field. An empty name removes the name.
  - "Time zone": a select with "UTC" first, then the named time zones of the installation's time zone data in ordinal order ("America/New_York", "Asia/Tokyo", "Europe/Kyiv", …), plus the current value when it is not among them ("Europe/Kiev"), so the current value is always selected. The help: "Your goals' days and weeks start at midnight in this time zone.". After Save: the Notice "Your time zone is changed. Your goals use it from their next day or week; earlier days keep their time zone." (`role="status"`). A value that is not a named time zone: "Choose a time zone from the list." under the field.
- The full preview's avatar shows one letter ("Y"), not initials.

## Slice 8 state

The last part of the preview shows Profile as slice 8 builds it (HP-006, US4-AS3, US4-AS7, contracts/host.md "Profile", ADR 0008). Today is Mon 16 Nov 2026, 12:00 in the preview (spec US4): "Meditation, 10 min daily" ended at 10:00 with "Abandoned"; "Sugar, at most 1 sweet a day" ended on Sat 14 Nov with "Achieved" and a note, and was restarted today.

- Header: slice 4's, unchanged.
- Registered users: slice 2's link Tabs (`nav.ht-tabs`, `aria-label="Profile sections"`) with the tab "Goal history" after "Account": "Account" (`/profile`), "Goal history" (`/profile?tab=history`) and "Custom habits" (`/profile?tab=custom-habits`). No Community tab (slice 9) and no counts. The selected tab is kept in the address; `?tab=history` shows Goal history.
- Goal history: a DataTable (`components/DataTable.md`: `ht-table-wrap`, `table.ht-table` with `aria-label="Goal history"`, `th scope="col"`), with no card title (the tab names it; settled here, T010). The columns, in this order:
  1. Goal: the attempt's name (FR-004, as it was at its last date), in bold, as a link to the attempt view (`/goals/{id}/attempts/{n}`), or to the goal page (`/goals/{id}`) when the attempt is the goal's latest (`IsLatestAttempt`; Meditation in the preview);
  2. Attempt: its number ("1");
  3. Ended: the ending date, "Mon 16 Nov" (`DateTexts`);
  4. Outcome: the outcome Tag (`ht-chip`, "Achieved", "Abandoned" or "No longer relevant", always with its word);
  5. Note: the ending note as plain text in `td.ht-muted`, or "—" without one.

  The rows are in `GetGoalHistoryAsync`'s order (FR-015): the latest ending date first, then by the attempt's name and number. No row actions.
- With no ended attempt: a Card with the sentence "No ended goals yet." (`ht-card__sub`) in place of the table (settled here, T010, as the Goals page's empty tabs).
- Account and Custom habits: unchanged (slice 4 and slice 2).
- An administrator's Profile keeps its Account content without Tabs (slice 4), and has no Goal history; `?tab=history` is ignored there (FR-023).
- Every text comes from `ReportText`, `GoalChangeTexts` and `DateTexts` (HP-008); the page builds none.

## Slice 9 state

The last part of the preview shows Profile as slice 9 builds it (HP-003, US1-AS14, contracts/host.md "Profile, Community tab", ADR 0008).

- Header: slice 4's, unchanged.
- Registered users: the link Tabs (`nav.ht-tabs`, `aria-label="Profile sections"`) read Account · Community · Goal history · Custom habits: "Account" (`/profile`), "Community" (`/profile?tab=community`), "Goal history" (`/profile?tab=history`) and "Custom habits" (`/profile?tab=custom-habits`). No counts. `?tab=community` shows the Community tab.
- Community tab, in a two-column grid:
  - Left card: one static form (`FormName="community"`) with
    1. the Toggle "Take part in community comparison" in its form variant (`components/Toggle.md`, "Slice 9 state"): a native `input type="checkbox"` with `role="switch"` and `class="ht-toggle"`, its visible label, and the help "Off by default. When you stop, you are removed from bands and statistics; your private history stays." through `aria-describedby`. It is off for a new account. The full preview above shows a `button` Toggle beside "Save"; `components/Toggle.md` asks for a checkbox inside a form with "Save", so slice 9 uses the form variant (plan "Spec discrepancies" 2);
    2. the TextField "Public display name" with the help "Shown in Consistency Bands. Your email is never shown." through `aria-describedby`, pre-filled with the kept name (empty for a new account; still filled after turning participation off);
    3. primary "Save" (submit) and secondary "Cancel", a link to `/profile?tab=community` that restores the saved values.
  - After Save: the outcome as a Notice (`role="status"`) above the form, inside the card: "You take part in community comparison." or "You no longer take part. Your private history stays.".
  - Refusals, one at a time, under the name field as `ht-field__error`, with `aria-invalid="true"` on the input and the error's `id` added to its `aria-describedby` after the help: "Enter a public display name.", "The public display name can have at most 30 characters.", "The public display name cannot contain @.", "This public display name is already taken.". Nothing changes on a refusal. A not-signed-in refusal sends the user to sign in.
  - Right card "What others can see": "Your public name in one Consistency Band", "An anonymous share in catalog habit statistics", "Never: your goals, records, notes or custom habits", then one of three forms (settled here, T004):
    - taking part, in a band: "Your band now" (`ht-muted`) with the band in a `.ht-num` element ("90%+"), as in the full preview;
    - taking part, in no band: "Your band now" with "Not in a band yet: you need at least 10 finalized results in the last 30 days." (`ht-card__sub`), the participation view's band text; no `.ht-num` element;
    - not taking part: "You do not take part." (`ht-muted`) alone, with no "Your band now".
- Account, Goal history and Custom habits: unchanged (slices 4, 8 and 2).
- An administrator's Profile keeps its Account content without Tabs (slice 4) and has no Community tab; `?tab=community` is ignored there.
- Every text comes from `CommunityTexts` (HP-006); the page computes no band or qualification (HP-008). The figures come from one `GetParticipationAsync`.

## Slice 10 state

The last part of the preview shows Profile as slice 10 builds it (HP-001, HP-011, contracts/host.md "Routes", ADR 0008). Header, Tabs, Community and Goal history: slice 9's and slice 8's, unchanged.

- Custom habits tab (`/profile?tab=custom-habits`): slice 2's card, whose line now reads "Private habits for your own goals. Only you can see them, unless you suggest one for the catalog." (as the Privacy page, ADR 0031), with each row changed:
  1. glyph, name, "{category} · {intent}" (`ht-row__meta`), and for "Not accepted" with a reason the reason as a second `ht-row__meta ht-muted` line ("Too close to Walking."), under the category line, since a row has no room under the Tag (settled here, T006);
  2. the strong "Private" Tag, then the suggestion Tag with its word, neutral, as `components/HabitCard.md` gives it; none when the habit was never suggested;
  3. ghost "Edit" (slice 2), then, in every state but "Suggested", the ghost **link** "Suggest for catalog" to `/custom-habits/{id}?suggest=1` with the accessible name "Suggest {name} for catalog". Profile stays a static page (plan "Spec discrepancies" 3, research R-11): the link opens the custom habit page, which opens the SuggestDialog.
  The rows stay in name order. The state comes from the owner's own read; nothing else of the page changes.
- Account tab: the Name field's help is now "Home uses it to greet you. Administrators see it only on habits you suggest for the catalog." (`NameForm.Help`, HP-011, ADR 0031). It was replaced in the slice 4 states above too; everything else of the tab is slice 4's.
- An administrator's Profile: unchanged (no Tabs, no custom habits).

## Slice 14 state

The Account tab for an active registered user adds an “MCP access” card after Account. It uses ordinary page forms with antiforgery. Administrator, visitor and deactivated account views have no MCP access card.

- “No valid token” covers never issued, revoked and expired. Show “Generate token” and omit issuance and expiry timestamps.
- “Valid token” shows “Issued” and “Expires” in UTC, with “Replace token” and “Revoke token” actions.
- The successful generation or replacement response adds a status notice with a selectable “Access token” field and “Copy token”. The notice says “Copy this token now. It won’t be shown again.” Later page views show only the status. Revocation shows “Token revoked.” and the no-valid-token state.
- All three states share the “Connect an assistant” guidance. It shows the environment’s MCP endpoint with “Copy endpoint”. The private setup examples for LM Studio, Claude Code and Codex each have a labelled, selectable field and copy button. Their token values are placeholders, including on the one-time reveal response. Use the matching examples in the feature quickstart.
- Explain read-only access to goal and habit names, including custom habit names, units, results, amounts and figures. Notes and reasons stay private. Cloud providers may receive the data. Local inference does not rule out client logging or transmission.
- Explain that only one token is valid, it expires after 30 days, and it can be revoked. Keep it secret and replace the client’s token after rotating it. A hosted demo refresh removes the token. Others sharing the demo account can replace it.
- Show copy feedback in a polite status region. If clipboard access fails, the field remains selectable.
