# SuggestDialog

Sends a custom habit to the administrators as a habit suggestion.

- What is sent: the habit's name, description, category, intent and icon, the optional message, and who sent it (the account name, or the email when there is none). Never goals, records or notes. Say so in the text.
- After sending, the custom habit shows a Tag "Suggested"; after the administrator's decision "Published in catalog", "Accepted" (saved as a Draft catalog habit) or "Not accepted", with the reason under "Not accepted" when the administrator gave one.

Changed 2026-12-04 for slice 10 (specs/011-suggest-for-catalog, HP-002, D-1, D-3, D-6): the full preview's texts disagreed with the spec and were replaced. The guide named the sent habit with the New goal page's phrase for a suggested starting goal (now "as a habit suggestion", spec "Design changes"), that only the name, description, category and intent are sent (now also the icon, the message and the sender's account name or email), and named only the Tags "Suggested", "Published in catalog" and "Not accepted" (now also "Accepted", and the reason under "Not accepted"). The full preview's privacy sentence ("An admin may publish an independent catalog habit based on this one, possibly edited. …") did not say that administrators see the sender; it is now the spec's privacy text.

## Slice 10 state

The last part of the preview shows the dialog as slice 10 builds it (HP-002, contracts/host.md "Custom-habit surfaces", ADR 0008). One Razor component, `SuggestDialog`, built on `HtDialog`.

- It opens from the ghost "Suggest for catalog" (`aria-haspopup="dialog"`) on a custom-habit card on My custom habits (`components/HabitCard.md`, "Slice 10 state") and in the custom habit page's head (`pages/PageCustomHabit.md`); `/custom-habits/{id}?suggest=1` opens it on load (the Profile's link, `pages/PageProfile.md`).
- Title: "Suggest for catalog". Sub line (`ht-dialog__sub`): "Custom habit · {name}" ("Custom habit · Cold shower").
- Body, in this order:
  1. the privacy text as a paragraph: "Administrators will see this habit's name, description, category, intent and icon, your message, and your account name (or your email if you have no name). Your goals, records and notes stay private and unchanged.";
  2. "Why is it useful for others? (optional)": `textarea.ht-input.ht-textarea` (`components/TextArea.md`), "(optional)" in `ht-muted`, empty on open, with no placeholder and no `maxlength` (settled here, T003: the full preview's placeholder "One or two sentences for the admin" is not built; the use case trims the message and refuses more than 500 characters).
- Footer: primary "Send suggestion" and secondary "Cancel".
- Refusals, one at a time, with the result's message as it is:

  | Result | Message | Where |
  |---|---|---|
  | `MessageTooLong` | "The message can have at most 500 characters." | under the TextArea (`ht-field__error`); the textarea gets `aria-invalid="true"` and `aria-describedby` the error's id |
  | `AlreadyWaiting` | "This custom habit is already waiting for review." | a Notice (`ht-notice`, `role="alert"`) at the top of the body |
  | `NotFound` | "This custom habit does not exist." | a Notice (`ht-notice`, `role="alert"`) at the top of the body |

  The message keeps what was entered. A refusal changes nothing.
- After `Sent`, the dialog closes, the list or page reads the habit again, and focus goes to the habit's new "Suggested" Tag (the opener is gone: a "Suggested" habit has no "Suggest for catalog").
- Focus moves to the TextArea on open; Esc and × close the dialog with no change, and focus returns to the "Suggest for catalog" that opened it.
- Every text comes from `SuggestionTexts` (`DialogTitle`, `DialogSubtitle(name)`, `DialogPrivacy`, `MessageLabel`, `SendSuggestion`, `Cancel`) and the use case's results; the dialog builds none, and logs no habit name or message (HP-013).
- The preview: "Cold shower" opened, with nothing entered; a message of more than 500 characters; "already waiting" (sent in another browser); the habit deleted in another browser.
