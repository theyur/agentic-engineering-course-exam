# HabitCard

A catalog habit: line icon, name, category and intent tags, the description, the marked suggested starting goal, and actions.

## Actions by audience
- Visitor: ghost "See details" only (the page Notice invites to register).
- Signed in, not tracked: primary "Use this habit" + ghost "Details" (slice 4).
- Signed in, already tracked: a strong tag "2 goals" next to the name and secondary "Add another goal" (slice 4).

## Rules
- The suggested starting goal is an example: write "Suggested starting goal: **15 min, 5 days a week**" with the text of the suggested starting goal marked for the card. On the detail page the list says "Examples to adjust, not prescribed targets."
- The text follows the spec's rules for suggested starting goals (slice 2, FR-017): "15 min, 5 days a week", "20 pages, 3 times a week", "at most 2 h a day", "once a day". A habit without a suggested starting goal has no such line at all.
- Category and intent are Tags with their words ("Mind", "Build"); never colour alone.
- Glyph: the habit's Lucide icon from the "Habit icons" group (`ht-icon--lg`, see Icons) on `accent-soft` in a 44px `radius-sm` tile. No photos, no emoji.

## Custom habit card
- The same card, with a strong "Private" Tag after the category and intent Tags: the word says the habit is private, not a colour.
- No suggested starting goal line (custom habits have none).
- One ghost action, "Edit", which opens the custom habit form. Its accessible name includes the habit's name ("Edit Cold shower").
- A second ghost action, "Suggest for catalog", opens the SuggestDialog; its accessible name includes the habit's name ("Suggest Cold shower for catalog"). It is not offered while the habit waits for review ("Suggested").
- After the "Private" Tag, the suggestion state as a Tag with its word: "Suggested", "Published in catalog", "Accepted" or "Not accepted"; the administrator's reason under "Not accepted" when there is one. Never colour alone.

## Slice 2 state

The second part of the preview shows the card as slice 2 builds it (ADR 0008):
- the visitor catalog card with "See details";
- the signed-in catalog card with "Details" only: no "Use this habit", no "Add another goal", no "N goals" (slice 4);
- a catalog habit without a suggested starting goal: no "Suggested starting goal" line;
- the custom-habit card with the "Private" Tag and "Edit", without "Suggest for catalog".

## Slice 4 state

The last part of the preview shows the registered user's catalog card as slice 4 builds it (HP-005, ADR 0008):
- tracked: the strong Tag "1 goal" or "N goals" after the name, secondary "Add another goal" and ghost "Details";
- not tracked: primary "Use this habit" and ghost "Details".

Visitor cards, administrator cards and custom-habit cards keep the slice 2 state.

## Slice 10 state

The last part of the preview shows the custom-habit card as slice 10 builds it (HP-001, D-3, contracts/host.md "Custom-habit surfaces", ADR 0008). Visitor, administrator and registered users' catalog cards keep their slice 2 and slice 4 states.

- Tags: the category, the intent, the strong "Private" Tag, then the suggestion Tag (`SuggestionStateTag`) with its word: "Suggested", "Published in catalog", "Accepted" or "Not accepted". All four are neutral Tags (`ht-chip`), so the component picks no style from the state (settled here, T004); "Private" stays the only strong Tag. A habit that was never suggested has no suggestion Tag.
- Under the Tags, for "Not accepted" with a reason: the reason as plain text in `p.ht-muted.ht-card__sub` ("Too close to Walking."), before the description. "Not accepted" without a reason has no such line.
- Actions: ghost "Edit" (a link, as in slice 2), then ghost "Suggest for catalog", a `button` with `aria-haspopup="dialog"` and the accessible name "Suggest {name} for catalog" that opens `components/SuggestDialog`. It is shown when the habit was never suggested, and after "Published in catalog", "Accepted" or "Not accepted" (a new suggestion may be sent after a decision, D-2); never while "Suggested".
- The state and the reason come from the owner's own read (`CustomHabitView.Suggestion`); every word from `SuggestionTexts` and the view (HP-001). The card decides nothing.
- The preview: "Cold shower" never suggested and "Suggested"; "Stretch breaks" "Published in catalog"; "Plant care" (no description) "Accepted"; "Night jogging" "Not accepted" with "Too close to Walking."; "No phone in bed" "Not accepted" without a reason.
