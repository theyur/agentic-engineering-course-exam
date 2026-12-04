# 0032 — Demo suggestion loading: an eighth startup task for habit suggestion demo data

**Status:** Accepted, 2026-12-04. Owner choice in slice 10, `specs/011-suggest-for-catalog` (`/speckit-clarify`,
spec D-5: a separate task, only for demo accounts created in the same run); the reading that the task creates its
own accounts `demo16` to `demo18` (the spec's Critic revision) was confirmed by the owner on 2026-12-04. Amends the list of startup tasks of [ADR 0029](0029-demo-community-loading.md). Keeps
[ADR 0013](0013-private-demo-data.md) (private demo data only with the account),
[ADR 0018](0018-evaluation-on-read-and-demo-history.md)'s daily refresh, [ADR 0031](0031-habit-suggestion-sender.md)
and [ADR 0015](0015-demo-hosting.md) otherwise as they are.

## Context

- Constitution VI and SPEC §10: a reviewer signed in as the administrator should find waiting suggestions and a
  decision history, and a demo user should see each suggestion state, without anyone sending one first.
- `demo1` to `demo15` are created by earlier demo tasks. A later task adding private data to accounts it did not
  create breaks ADR 0013's "together with the account, as one unit" rule, and it would have to read their custom
  habits, which ADR 0013 forbids. (F002's locked demo criteria check only names and fields, so they would not
  change; ADR 0013 is the reason.)
- ADR 0026's "Later slices" rule: extend a demo task, or add a further task by a new ADR when locked criteria
  would otherwise change.

## Options

1. **An eighth startup task, demo suggestion loading, with its own accounts (chosen).** It runs after demo
   community loading and creates `demo16@example.com` to `demo18@example.com`, each with its custom habits, its
   suggestions and the catalog habits its decided suggestions created, as one unit. No locked criteria change.
2. **Add suggestions to the demo custom habits of `demo1` to `demo3`.** Reuses existing habits, but breaks
   ADR 0013 (a later task writing and reading private data of accounts it did not create). Rejected.
3. **No demo suggestions.** The reviewer sends one first; SC-006 fails. Rejected.

## Decision

- **Startup tasks.** ADR 0029's list, extended: after item 8, demo community loading (the seventh startup task,
  as item 1 runs only in Development), item 9, demo suggestion loading (this ADR, the eighth startup task).
- **Smoke check.** The hosted demo's smoke check gains a check (slice 10 HP-009): as an anonymous visitor, the
  catalog lists "Stretch breaks" and not the Draft or rejected habits; signed in as each of the three demo
  accounts, its custom habits show their suggestion states; signed in as the configured administrator, the queue
  and the decision history show the demo suggestions with their senders. Every data parameter of the task's port
  gets its `SmokeCheckCoverage` entry (slice 3 "Coverage rule").
- **Demo suggestion loading.** An operator capability with the same contract as demo community loading: it takes
  the demo password (the same results for a missing or weak one, creating nothing), takes no acting user, reads no
  private data, and leaves each account that already exists unchanged. With a valid password it creates its demo
  accounts and, as one unit with each account (ADR 0013), their custom habits, suggestions (dated relative to the
  run time) and the catalog habits created by their decided suggestions. When a catalog habit name it would
  create is already taken, that account is not created at all. Its results name the demo email and a result text
  only. The exact accounts, habits, dates, decisions and texts are the spec's (slice 10 FR-030).
- **Results and checks.** Logged as demo community loading's are. A fault is logged without secrets and does not
  stop the start (ADR 0007). The deployment's success check (ADR 0015) also requires its result.
- **Later slices.** ADR 0026's rule stays.
