## Feedback for the test writer

- **AC-015 (row 02), `F011Checks.Waiting`, case `"sender"` (and `F011Checks.Decided`, case `"sender"`, the same
  way):** when the expected sender is an email (a back-ticked email literal in the Gherkin), compare it as F001
  FR-003 and its Edge Cases define email identity: trimmed and ignoring case (for example `StringComparison.OrdinalIgnoreCase`).
  The upper-case `X` in emails comes only from acceptance.md's suffix rule. Under F001 FR-003, an account keeps its
  email in trimmed lower-case form, and that form is the same email. Keep the exact, case-sensitive comparison for
  account names in double quotes (for example "Bohdan X015R01"), because names are not emails.
- **AC-044, `F011Checks.NoTextContains` used for "no text it gives contains ... `bohdan-X044@example.com`":** for an
  email literal, the search must ignore case. The account keeps its email in lower-case form (F001 FR-003), so an
  ordinal search for the mixed-case literal does not prove the email is absent. Keep ordinal matching for the
  other forbidden texts (notes, GUIDs).
