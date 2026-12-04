# Judge report — F011 / run-001 / analyze-1

## Summary

| Feature/AC | Scope (current / regression) | Verdict | Confidence | One-line reason |
|---|---|---|---|---|
| F011/AC-015 (row 02) | current | TEST_FAULT | medium | The sender check compares the email case-sensitively, but F001 FR-003 says an email is its trimmed lower-case form, so `bohdan-X015R02@example.com` and its lower-case form are the same email. |

Regression: 1534 scenarios, all passed. Current: 121 of 122 passed.

## Details (for the user)

### F011/AC-015 Reading a waiting suggestion gives the sender's account name or email and nothing else of the account (row 02, "with no name")

- Failing step: `Then it gives the name ... and the sender `bohdan-X015R02@example.com`` (assertion in
  `tests/HT.AcceptanceTests/Support/F011/F011Checks.cs`, `Waiting`, case `"sender"`, line 47).
- What the test does: it reads the waiting suggestion and checks `suggestion.Sender` with an ordinal,
  case-sensitive `Assert.Equal` against the literal `bohdan-X015R02@example.com`.
- What the AC item / scenario / spec requires: the `.feature` row matches acceptance.md AC-015 row 02 exactly, so
  the translation is faithful. F011 FR-010 says the sender is the account's name, or otherwise its email. F001
  FR-003 says the system treats an email as its trimmed, lower-case form, the account keeps the email in that form,
  and account details return it. The F001 Edge Cases say an email in mixed case is the same email as its lower-case
  form. The upper-case `X` in the literal comes only from acceptance.md's naming rule, which adds a suffix to every
  email. It does not mean the email is stored in mixed case.
- Verdict and reasoning: TEST_FAULT. The scenario says the sender is a particular email, and under F001 two
  spellings that differ only in case are the same email. A faithful check compares the sender with the literal
  the way F001 compares emails: trimmed and ignoring case. The writer already did this when finding accounts in
  AC-052. An exact-case comparison is stronger than the step. Confidence is medium, not high, because acceptance.md
  does not say how an expected email is compared. If the user wants the sender shown exactly as typed at
  registration, that would contradict F001 FR-003 and would be a spec change.
- Related issue in a passing scenario: AC-044's step "no text it gives contains ... `bohdan-X044@example.com`" uses
  `F011Checks.NoTextContains` with `StringComparison.Ordinal`. Under F001 FR-003 the account keeps its email in
  lower-case form, so a case-sensitive search for the mixed-case literal can pass even if the email is present.
  That check is weaker than the step and should search ignoring case too.
- Suggested action: run `/speckit-ac-tests-write` again for F011 with the feedback below.

<!-- WRITER-FEEDBACK:BEGIN -->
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
<!-- WRITER-FEEDBACK:END -->
