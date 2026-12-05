# FeedbackDialog

Lets a signed-in registered user send feedback to the admins; opened from "Send feedback" in the Footer and the mobile menu.

- Topic (select) and Message (required). After sending, show "Thank you, your feedback was sent." in a Notice.
- Tell people what admins will see (their account email) and warn not to paste private notes.

Changed 2026-12-05 for slice 11 (specs/012-administration, HP-001, D-1, contracts/host.md "Send feedback"): checked against HP-001. Every text of the full preview matched the spec, so none was replaced. The preview preselected the first topic; it now starts with no topic (an empty, disabled first option "Choose a topic", settled here, T008), and it now shows the field errors and the thank-you Notice. "Signed-in user" became "signed-in registered user" (D-1).

## Slice 11 state

The preview shows the dialog as slice 11 builds it (HP-001, contracts/host.md "Send feedback", research R-13). One Razor component, `FeedbackDialog` (`Components/Feedback/`), built on `HtDialog`.

- It opens from the Footer's "Send feedback" (`components/Footer.md`, in the island `FeedbackLauncher`) and from the mobile menu's "Send feedback" (`components/MobileNav.md`, "Slice 11"), for a signed-in registered user only.
- Title "Send feedback"; sub line (`ht-dialog__sub`) "Admins read every message".
- Body, in this order:
  1. "Topic": a `select.ht-input` whose first option is the empty, disabled "Choose a topic", selected on open, then the four topics in FR-001's order: "Something does not work", "Idea for the app", "Catalog content", "Other". No topic is preselected;
  2. "Message": `textarea.ht-input.ht-textarea` (`components/TextArea.md`) with the placeholder "What happened, or what would help you?" and the help "Do not paste private notes. Admins see your account email with the message." (`ht-field__help`, through `aria-describedby`), empty on open, no `maxlength` (the use case trims and refuses more than 1000 characters).
- Footer: primary "Send" and secondary "Cancel".
- Refusals, one at a time, with the result's message as it is:

  | Result | Message | Where |
  |---|---|---|
  | `TopicMissing` | "Choose a topic." | under Topic (`ht-field__error`); the select gets `aria-invalid="true"` and `aria-describedby` the error's id |
  | `MessageMissing` | "Enter a message." | under Message; the textarea gets `aria-invalid="true"`, the error's id added to `aria-describedby` after the help |
  | `MessageTooLong` | "The message can have at most 1000 characters." | as `MessageMissing` |
  | `NotSignedIn`, `NotRegisteredUser` | its message | a Notice (`ht-notice`, `role="alert"`) at the top of the body |
  | `Deactivated` | none | the session ends: the page's address is loaded again (`DeactivatedSession`, research R-17), as on every page and dialog; corrected 2026-12-05 in T057 |

  What was entered is kept. A refusal sends nothing.
- After `Sent`, the dialog stays open, shows the Notice (`role="status"`) "Thank you, your feedback was sent." at the top of the body and clears the form (no topic, empty message).
- Focus moves to Topic on open; Esc and × close the dialog, and focus returns to the Footer's "Send feedback", or to the mobile menu button when it was opened from the mobile menu. The dialog stops Esc's propagation.
- Every text comes from `FeedbackTexts` and the use case's results; the dialog builds none, and logs no message (HP-010).
- The preview: opened with nothing entered; "Send" with no topic; a message of more than 1000 characters; after "Send".
