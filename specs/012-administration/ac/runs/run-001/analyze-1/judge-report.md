# Judge report — F012 / run-001 / analyze-1

## Summary

| Feature/AC | Scope (current / regression) | Verdict | Confidence | One-line reason |
|---|---|---|---|---|
| F012/AC-011 (row 01) | current | SPEC_AMBIGUITY | high | The reviewed item uses the same email `fb-X011@example.com` in both Examples rows, with no `R<n>` suffix. That breaks acceptance.md's own rule that rows never share data, so whichever row runs second cannot register its user in the shared database. |

## Details (for the user)

### F012/AC-011 The sender cannot list or read their own feedback (row 01, "lists feedback with the filter All")

- **Failing step:** `Given the registered user \`fb-X011@example.com\``. The step tries to register `fb-X011@example.com` and gets EmailTaken. Every later step was skipped.
- **What the test does:** `GivenSteps.GivenTheRegisteredUser` calls `F012Arrange.RegisteredUserAsync` with the literal email from the Gherkin. It registers the email with the conventional password, requires the outcome Registered, and then signs in. This is exactly how acceptance.md defines "the registered user `x`" (registration succeeds, then sign-in).
- **What the AC item / scenario / spec requires:**
  - The `.feature` scenario (administration.feature, lines 118-129) matches AC-011 in acceptance.md (lines 348-361) word for word, including the Examples table. Both rows name the user `fb-X011@example.com`.
  - acceptance.md's "Names of their own" convention says that in an item with an `Examples:` table the suffix is `X`, the item's number, `R` and the row's `n`, "so rows never share data". It also says the suffix "is already written into every email … that an item uses".
  - AC-011 breaks that rule: it should use `fb-X011R01@example.com` / `fb-X011R02@example.com`, and the message "My own feedback X011R0n".
  - AC-011 does not reset the database, so both rows run against the same shared database. Row 02 ran first and registered the account. Row 01 then correctly got "email already taken". Refusing a duplicate registration is the expected slice 1 behavior, not a defect.
- **Verdict and reasoning:** SPEC_AMBIGUITY.
  - The translation is faithful, so this is not a TRANSLATION_FAULT.
  - The step definition is faithful to the Gherkin and to the convention for "the registered user", so this is not a TEST_FAULT. The test writer may not swap in a suffixed email the Gherkin does not contain.
  - The system did what it should with a duplicate email, so this is not an IMPLEMENTATION_FAULT.
  - The fault is a contradiction inside the reviewed acceptance criteria: AC-011's literal data goes against the conventions' "rows never share data" guarantee. The result also depends on run order: whichever row runs second fails.
- **Suggested action:** Unlock the F012 acceptance sources and edit AC-011 so that each row has its own suffix:
  - the user `fb-X011R<n>@example.com`
  - the message "My own feedback X011R<n>"
  - row 02's action "reads the item from `fb-X011R02@example.com`"

  Then lock again, translate the item again and rerun the tests. Check the other Examples items for the same omission while the file is open. In this run every other outline passed, and their emails carry `R<n>`.

<!-- WRITER-FEEDBACK:BEGIN -->
## Feedback for the test writer
No feedback.
<!-- WRITER-FEEDBACK:END -->
