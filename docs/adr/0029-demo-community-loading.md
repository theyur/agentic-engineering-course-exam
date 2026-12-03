# 0029 — Demo community loading: a seventh startup task for community demo data

**Status:** Accepted, 2026-11-28. Owner choice in slice 9, `specs/010-community` (`/speckit-clarify`, spec
D-4). Amends the list of startup tasks of [ADR 0026](0026-demo-goal-change-loading.md). Keeps
[ADR 0013](0013-private-demo-data.md) (private demo data only with the account),
[ADR 0018](0018-evaluation-on-read-and-demo-history.md)'s run date and daily refresh,
[ADR 0028](0028-community-figures.md)'s community rules and [ADR 0015](0015-demo-hosting.md) otherwise as they
are.

## Context

- Constitution VI and SPEC §10: the hosted demo must show Consistency Bands and catalog habit performance above
  their thresholds, without waiting for real time to pass. Slice note 9 adds catalog habits both above and below
  the 5-contributor minimum.
- A band needs a participant with at least 10 counted results in the rolling 30-day window, and a catalog habit
  needs 5 such participants with results on it (ADR 0028), so the demo needs several consenting accounts with
  about 30 days of history each.
- Every existing demo account is fixed by locked acceptance criteria: `demo1` to `demo3` by F001 and F004,
  `demo4` by F005, `demo5` by F007, `demo6` by F008 and `demo7` by F009. None of them takes part, and turning
  participation on would change what those criteria and the slice 9 privacy rules expect of them.
- ADR 0026's "Later slices" rule: extend a demo task, or add a further task by a new ADR when locked criteria
  would otherwise change.

## Options

1. **A seventh startup task, demo community loading, with its own accounts (chosen).** It runs after demo
   goal-change loading and creates synthetic participants from `demo8@example.com` on. No locked criteria change.
2. **The same task, also turning on participation for some of `demo1` to `demo7`.** Reuses existing history, but
   the locked criteria that say they do not take part would be unlocked and changed. Rejected.
3. **Extend demo goal-change loading with the community accounts.** One task fewer, but F009 would be unlocked,
   re-translated and re-locked for a shipped slice whose behaviour does not change. Rejected.

## Decision

- **Startup tasks.** At every start, before the host serves requests, the host runs (ADR 0026's list, extended):
  1. in Development only, the pending migrations;
  2. administrator creation;
  3. demo loading;
  4. demo history loading (ADR 0018);
  5. demo report loading (ADR 0021);
  6. demo pause loading (ADR 0023);
  7. demo goal-change loading (ADR 0026);
  8. demo community loading (this ADR).
- **Demo community loading.** An operator capability with the same contract as demo goal-change loading: it takes
  the demo password (the same results for a missing or weak one, creating nothing), takes no acting user, reads no
  private data, and leaves each account that already exists unchanged. With a valid password it creates its demo
  accounts from `demo8@example.com` on and, as one unit with each account (ADR 0013), its participation, public
  display name, goals on Published seed catalog habits, and records relative to the run date R of ADR 0018. Its
  results name the demo email and a result text only, never a goal, habit, record, band or display name. The exact
  accounts (`demo8@example.com` to `demo15@example.com`), names, goals, records and expected figures are the
  spec's (slice 9 FR-031), so that its acceptance criteria can be written before the plan: every band filled,
  "Yoga" and "Reading" with 5 and 6 contributors, "Walking" with 2, one participant in no band, and one account
  with goals that does not take part.
- **Names.** Public display names are visibly synthetic and belong to no real person. The accounts obey the same
  consent and privacy rules as real ones: the one that does not take part appears in no community view.
- **Results and checks.** The host logs its results as demo goal-change loading's are logged. A fault in it is
  logged without secrets and does not stop the start (ADR 0007). The deployment's success check (ADR 0015) also
  requires its result, and the smoke check reads the Community page as an anonymous visitor (slice 9 HP-012).
- **Later slices.** ADR 0026's rule stays: extend one of the demo tasks, or add a further task by a new ADR when
  locked criteria would otherwise change.

## Consequences

- The demo gains a set of accounts that exist only to fill the community views; reviewers can sign in as one of
  them with the demo password to see the Profile's Community tab as a participant.
- The daily demo refresh (ADR 0018) keeps the bands and catalog habit performance current until 2027-01-31,
  since the records are relative to the run date.
- Host startup and smoke-check tests that compare the startup task lines exactly change to expect demo community
  loading after demo goal-change loading.
