# 0033 — Account administration: what administrators see of other accounts, and acting on a target account

**Status:** Accepted, 2026-12-05. Owner choices in slice 11, `specs/012-administration`: spec D-2 (Clarifications,
Session 2026-12-05 (specify)) and D-10 and D-11 (Critic revision 2026-12-05, confirmed by the owner on 2026-12-05).
Amends, each with the one exception below: slice 1 FR-010 and [ADR 0005](0005-use-case-convention.md) (use cases for
signed-in users take no other account's identifier), slice 1 FR-012 (account details, including the email, are given
only to the signed-in account) and FR-015 (`specs/001-accounts-and-access`: the administrator role grants no access to
any other account's private data), slice 9 FR-005 (`specs/010-community`: an administrator reads no participation),
and the CONTEXT.md entries "Account" and "Public display name". Keeps SPEC §3 and §8 (administrators have no access to
private goals, activity logs, journals or personal reports), SPEC §7.1 (the public never links a public display name to
an account), [ADR 0030](0030-community-reads.md) and [ADR 0031](0031-habit-suggestion-sender.md) as they are.

## Context

- SPEC §8: administrators review user feedback and deactivate or reactivate accounts for misuse; administrative
  capabilities do not permit browsing private tracking data. SPEC does not say what an administrator sees of an
  account to do this.
- `design/components/FeedbackDialog` tells the sender "Admins see your account email with the message", and
  `design/pages/PageAdminFeedback` lists each item with its sender's email.
- `design/pages/PageAdminAccounts` lists each account by its email, with its public display name, the month it
  joined, its community state and its status, and states that goals, records, notes and reports are never shown.
- Slice 1 left the question of other accounts' emails to slice 11 (its Assumptions). Slice 9 D-8 left the question
  of public display names and community states to slice 11 (roadmap decision row).
- Deactivating names the account to deactivate. Slice 1 FR-010 and ADR 0005 forbid use cases for signed-in users to
  take another account's identifier; ADR 0030 and ADR 0031 each recorded one named exception.

## Options

For what the Accounts list shows (D-2):

1. **The email, the public display name and the community state, as the design shows (chosen).** Community misuse
   (an offensive display name) can be traced to the account that chose it.
2. **The email and the community state only.** Rejected: an administrator could not tell which account a reported
   display name belongs to.
3. **The email only.** Rejected for the same reason.

For the emails (D-10): following from D-1 (the FeedbackDialog as designed) and D-2 (the Accounts list as designed),
administrators see the sender email of each feedback item and the email of each listed account. The alternative,
showing no email and acting on an opaque identifier, would contradict both designs the owner chose.

For acting on the target (D-11):

1. **Deactivate and reactivate take the acting user first and the target account's identifier (chosen).** The
   account list gives each row its identifier.
2. **Deactivate by email.** Rejected: an email is still another account's identifier, and a typed email adds a lookup
   by user input without making anything more private.

## Decision

- **Who is listed.** The account list holds registered-user accounts only. Administrators are never listed and cannot
  be deactivated in the app (D-3): they are created by the operator at startup.
- **What the account list gives** for each registered-user account: its identifier, its email, its registration month
  in its own time zone, its state (Active or Deactivated) and, for a deactivated account, the date of the deactivation
  and its reason; its public display name while its participation is on; its community state ("Taking part" or "Not
  taking part") while it is active. Nothing else: no account name, no time zone, no goal, record, note, pause,
  excusal, attempt, custom habit, figure or count of them, no band and no community consistency.
- **What a feedback item gives** to administrators: its sender's email, with the topic, message, date and state the
  sender chose to send. Nothing else of the sending account.
- **Acting on a target.** `AccountAdministrationService.DeactivateAsync` and `ReactivateAsync` take the acting user
  first and the target account's identifier: the third named exception to slice 1 FR-010 and ADR 0005, after ADR 0030
  and ADR 0031. They refuse every acting user but an active administrator before reading the target, change only a
  registered-user account (an administrator's identifier gets "Administrator accounts cannot be deactivated." or "This
  account is already active."), and return only a result text, no data of the target. The account list takes no
  account identifier; it reads across accounts, as ADR 0031's review use cases do.
- No other use case gives an administrator another account's email, public display name or community state.

## Consequences

- Accepted cost: an administrator can link a public display name to an email, which SPEC §7.1 keeps from the public
  only. Visitors and other registered users still never see it.
- Constitution III asks every use case that reads private data to scope its queries to the owner, with a negative
  test for an administrator. The account list and the feedback review use cases read across accounts for the acting
  administrator by design, so they have no administrator-negative test for what this ADR lets them give; their
  negative tests are a registered user, an anonymous visitor and a deactivated acting user, plus tests that no other
  datum is returned. This is a recorded deviation, listed in the slice's Constitution Check and Complexity Tracking as
  slices 7, 9 and 10 did for theirs.
- `UseCaseParameterTests` names `DeactivateAsync` and `ReactivateAsync` as the exception; a reflection test pins the
  members of the account-list and feedback result records, so a later member that would carry private data fails a
  test before review.
- Slice 1 FR-010, FR-012 and FR-015, slice 9 FR-005 and CONTEXT.md "Account" and "Public display name" carry this
  exception. Locked F001 and F010 criteria stay true and unchanged: they check only the earlier use cases.
