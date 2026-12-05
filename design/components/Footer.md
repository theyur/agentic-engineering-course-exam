# Footer

A thin footer on every page with the project line and links to Privacy and, for registered users, Send feedback.

- White `surface`, `line` top border, `small` text in `ink-muted`.
- Signed-in registered users reach the feedback form from "Send feedback" (reviewed by admins). Visitors and administrators do not get it.

Changed 2026-12-05 for slice 11 (specs/012-administration, HP-001, D-1, spec "Design changes before build"): the guide said "Signed-in users" and the preview showed "Send feedback" to everyone; only registered users get it (D-1), and it is a button that opens the FeedbackDialog, not a link.

## Slice 11 state

The preview shows the footer as slice 11 builds it (HP-001, contracts/host.md "Send feedback", research R-13).

- Registered user (role `RegisteredUser`): the project line, then "Privacy" and "Send feedback". "Send feedback" is `button.ht-footer__link` with `aria-haspopup="dialog"`, styled as the footer's links. It sits in the interactive island `FeedbackLauncher` (the rest of the footer stays static), which holds the button and its FeedbackDialog (`components/FeedbackDialog.md`). When the dialog closes, focus returns to the button.
- Visitor and administrator: the project line and "Privacy" only.
