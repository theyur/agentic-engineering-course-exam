# PageCustomHabit

Create or edit a private custom habit.

- Form card: Name (required), Description, Category (select), usual intent (SegmentedControl), Icon (pick from the "Habit icons" group of `components/Icons`, all 24 in that group's order). Actions: primary "Save and create goal" (opens New goal with this habit), secondary "Save habit", ghost Cancel.
- Sticky side card explains privacy and the Suggest for catalog option.
- Editing an existing custom habit adds a ghost "Suggest for catalog" (SuggestDialog) and a danger "Delete" only when no goals use it.

## Slice 2 state

The second part of the preview shows the page as slice 2 builds it (US4-AS13, HP-007, ADR 0008).

- "← My custom habits" (→ `/custom-habits`), the heading "New custom habit" or "Edit custom habit" with "A private habit for your own goals.".
- The form: Name, Description (optional, TextArea), Category (a select that starts at "Choose a category" for a new habit), "Usually you want to" Build or Reduce (SegmentedControl, none chosen for a new habit), and the icon picker with the 24 "Habit icons". Each icon button has the icon's name as its label and `aria-pressed` for the chosen one.
- Actions: primary "Save habit" and ghost "Cancel". No "Save and create goal" (slice 4), no "Suggest for catalog" (slice 10).
- The privacy card: only the owner sees a custom habit; administrators cannot; custom habits never appear in the catalog or in community statistics. No line about Suggest for catalog.
- Editing adds a danger "Delete" at the right of the actions. It opens a Dialog first: "Delete this custom habit?", the effect in plain words ("The habit is deleted for good. This cannot be undone."), danger "Delete" and secondary "Cancel". Focus moves into the Dialog, Esc and × close it, and focus returns to "Delete".
- After "Save habit" or a confirmed "Delete" the page goes to My custom habits (`/custom-habits`), which shows the saved habit.
- Refusals sit under their field as `ht-field__error`, one at a time, in this order: "Enter a name.", "The name can have at most 60 characters.", "The description can have at most 500 characters.", "Choose a category.", "Choose Build or Reduce.", "Choose an icon.", then "You already have a custom habit with this name." under Name.
- "This custom habit does not exist." (the habit was deleted in another browser) belongs to no field: a Notice (`role="alert"`) above the form with a link to "My custom habits". The form can no longer be saved.
- The address of another user's, a deleted or an unknown custom habit, and any custom habit address for an administrator, shows the Not found page.

## Slice 4 state

The last part of the preview shows the page as slice 4 builds it (HP-007, ADR 0008).

- Actions, for a new and an edited habit: primary "Save and create goal", which saves the habit and opens the New goal page with it (`/goals/new?habit={id}&kind=custom`), secondary "Save habit" and ghost "Cancel".
- Editing a habit that at least one of the user's goals uses: no "Delete". Editing a habit that no goal uses keeps "Delete" and its Dialog, as in slice 2.
- The privacy card is the slice 2 one. No "Suggest for catalog" (slice 10).

## Slice 10 state

The last part of the preview shows the page as slice 10 builds it (HP-001, HP-003, contracts/host.md "Custom-habit surfaces", ADR 0008). The form, its actions, "Delete" and its Dialog are slice 4's.

- Editing (`/custom-habits/{id}`): in the page head (`ht-detail-head`), under "A private habit for your own goals.", the suggestion Tag in `ht-head-tags` as `components/HabitCard.md` gives it ("Suggested", "Published in catalog", "Accepted" or "Not accepted", neutral), and under it, for "Not accepted" with a reason, the reason in `p.ht-muted.ht-card__sub`. A habit that was never suggested has no Tag. The "Private" Tag of the card is not repeated here: the privacy card says it (settled here, T005).
- At the right of the head (`ht-spacer`, then the button, as the goal page places its head actions): ghost "Suggest for catalog" (`aria-haspopup="dialog"`, accessible name "Suggest {name} for catalog") in every state but "Suggested". It opens `components/SuggestDialog`; `?suggest=1` in the address opens the dialog when the page loads (the Profile's link), and does nothing while the habit is "Suggested" or for a new habit. After "Send suggestion" the page reads the habit again and focus goes to the new "Suggested" Tag.
- The privacy card gains a third line after slice 4's two: "If you suggest it for the catalog, administrators see only what the suggestion sends, with your account name or email. An administrator may publish an independent copy; your habit and goals stay private." (`SuggestionTexts.PrivacyLine`). It is on the edit page **and** on the New page's card (`/custom-habits/new`): the full preview's New page already has a "Suggest for catalog" line in that card, and the line tells the user before the habit exists (settled here, T005). The New page has no Tag and no "Suggest for catalog": a habit that is not saved cannot be suggested.
- The full preview's third line ("Later you can **Suggest for catalog**. …") stays as the full design; slice 10 builds the line above.
- The page stays Interactive Server and calls its use cases with the signed-in user; the state comes from the owner's own read (FR-021). Another user's, a deleted or an unknown habit, and an administrator on either address, still get the Not found page (slice 2), so `?suggest=1` never opens the dialog for them.
- The preview: editing "Cold shower" never suggested, "Not accepted" with "Too close to Swimming.", and "Suggested" (no action); the New page's privacy card; the dialog opened by `?suggest=1`.
