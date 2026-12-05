# 0035 — Demo administration loading: a ninth startup task for feedback and a deactivated demo account

**Status:** Accepted, 2026-12-05. Owner choice in slice 11, `specs/012-administration` (`/speckit-clarify`, spec D-8:
a new demo task with its own accounts `demo19` to `demo22`). Amends the list of startup tasks of
[ADR 0032](0032-demo-suggestion-loading.md) and the smoke-check rule of [ADR 0015](0015-demo-hosting.md) ("every demo
account signs in with the demo password"). Keeps [ADR 0013](0013-private-demo-data.md) (private demo data only with
the account), [ADR 0018](0018-evaluation-on-read-and-demo-history.md)'s daily refresh and
[ADR 0026](0026-demo-goal-change-loading.md)'s "Later slices" rule as they are.

## Context

- Constitution VI and SPEC §10: a reviewer signed in as the administrator should find open and resolved feedback and
  a deactivated account, and signing in as that account should show the deactivated notice, without anyone creating
  them first (slice 11 SC-007).
- `demo1` to `demo18` are created by earlier demo tasks, and their locked criteria check exact demo values. Adding
  feedback or a deactivation to them would change those criteria, and a later task writing data of accounts it did not
  create breaks ADR 0013.

## Options

1. **A ninth startup task, demo administration loading, with its own accounts (chosen).** It runs after demo
   suggestion loading and creates `demo19@example.com` to `demo22@example.com`: `demo19` deactivated, `demo20` to
   `demo22` with three Open and one Resolved feedback item. No locked criteria change.
2. **`demo19` as a qualified community participant, to show the suspension.** Rejected by the owner: a reviewer would
   see no difference, and community figures of slice 9 would need new expected values.
3. **Add feedback and a deactivation to existing demo accounts.** Changes locked criteria and breaks ADR 0013.
   Rejected.

## Decision

- **Startup tasks.** ADR 0032's list, extended: after item 9, demo suggestion loading, item 10, demo administration
  loading (this ADR, the ninth startup task, as item 1 runs only in Development).
- **Demo administration loading.** An operator capability with the same contract as demo suggestion loading: it takes
  the demo password (the same results for a missing or weak one, creating nothing), takes no acting user, reads no
  private data, and leaves each account that already exists unchanged. With a valid password it creates each demo
  account as one unit with its data (ADR 0013): the account, its feedback (dated relative to the run time) and, for
  `demo19`, its deactivation. Its results name the demo email and a result text only. The exact accounts, items,
  dates and texts are the spec's (slice 11 FR-050). None of its accounts takes part in the community.
- **Smoke check.** The hosted demo's smoke check signs in only with active demo accounts; `demo19` gives the
  deactivated result, which the smoke check asserts. A new check: signed in as the configured administrator, the
  Feedback tab shows the demo feedback and the Accounts tab shows `demo19@example.com` as Deactivated. Every data
  parameter of the task's port gets its `SmokeCheckCoverage` entry (slice 3 "Coverage rule").
- **Results and checks.** Logged as demo suggestion loading's are, without feedback messages, notes or reasons
  (slice 11 HP-010). A fault is logged without secrets and does not stop the start (ADR 0007). The deployment's success
  check (ADR 0015) also requires its result.
- **Later slices.** ADR 0026's rule stays.

## Consequences

- The hosted demo gains 4 accounts and 4 feedback items. On the shared demo, a reviewer can resolve the demo
  feedback or deactivate demo accounts until the next refresh restores them (slice 11 edge cases; slice 3's accepted
  shared-demo risk).
- `demo19` is a demo account that never signs in successfully; CONTEXT.md "Demo account" says so.
