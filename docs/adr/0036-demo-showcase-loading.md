# 0036 — Demo showcase loading: a tenth startup task for one realistic demo user, without the AC flow

**Status:** Accepted, 2026-12-07. Owner choices in `specs/013-showcase-demo` (spec Clarifications, session 2026-12-07:
OD-1 to OD-5). Amends the list of startup tasks of [ADR 0035](0035-demo-administration-loading.md) and slice 9's
smoke-check expectation for "Yoga" ([ADR 0029](0029-demo-community-loading.md), slice 9 HP-012). Makes a one-slice
exception to the acceptance-test flow of [ADR 0003](0003-acceptance-tests.md). Keeps
[ADR 0013](0013-private-demo-data.md), [ADR 0018](0018-evaluation-on-read-and-demo-history.md)'s run date and daily
refresh and [ADR 0026](0026-demo-goal-change-loading.md)'s "Later slices" rule as they are.

## Context

- SPEC §10 asks for representative demo data. Each existing demo account shows one slice's states over a few weeks;
  none shows how the app looks for one ordinary user over a season. The owner presents the app on 2026-12-14.
- `demo1` to `demo22` are fixed by locked acceptance criteria (F001, F002, F004, F005, F007 to F012). Extending any of
  them unlocks shipped criteria; a later task writing data into accounts it did not create breaks ADR 0013.
- The hosted demo is rebuilt every night (ADR 0018), and records cannot exist for days that have not begun, so fixed
  calendar dates (1 September to 14 December) cannot hold before the demo day.
- No existing demo port takes both a public display name and excusals or pauses.

## Options

1. **A tenth startup task, demo showcase loading, with its own account `demo23@example.com` (chosen).** Runs after
   demo administration loading; goals start at R − 104, so on 2026-12-14 the history begins on 2026-09-01. No locked
   criteria change.
2. **Extend demo pause loading or demo community loading.** Unlocks F008 or F010 and changes their figures. Rejected.
3. **Fixed calendar dates.** Breaks on every refresh before the demo day and drifts after it. Rejected.

On the workflow:

1. **Critic review only, no AC flow (chosen by the owner).** The task copies the contract of two AC-covered tasks
   (demo pause loading, demo community loading) and adds only data; unit and integration tests cover its results,
   data and figures.
2. **The full AC flow.** The task is an `HT.Application` capability and so on the AC surface (ADR 0003); the owner
   judged the flow's cost too high for demo data before the demo day. Rejected for this slice only.

## Decision

- **Startup tasks.** ADR 0035's list, extended: after item 10, demo administration loading, item 11, demo showcase
  loading (the tenth startup task, as item 1 runs only in Development).
- **Demo showcase loading.** An operator capability with the same contract as demo community loading: it takes the
  demo password (the same results for a missing or weak one, creating nothing), takes no acting user, reads no private
  data, leaves an existing account unchanged ("already exists") and creates nothing when another account holds its
  public display name ("public display name already taken"). With a valid password it creates `demo23@example.com`
  as one unit (ADR 0013): community participation as "John Doe", five goals on seed catalog habits, their records,
  notes, two excusals and one pause on the three Build goals, relative to R. Its results name the email and a result
  text only. The exact data is the spec's (FR-004 to FR-009).
- **A port of its own**, `IDemoShowcaseStore`, over the shared demo writer, as every demo task has one.
- **Public display name.** "John Doe" is an owner exception to slice 9's rule that demo public display names start
  with "Demo". Where the name is shown (the Community page and catalog habit pages) no email is shown, so it is not
  visibly synthetic there; the owner accepts that (constitution VI exception, plan Complexity Tracking).
- **Smoke check.** Check 10 expects the catalog habit performance of the whole demo data: slice 9's expected rows
  merged with the showcase's guaranteed contribution ("Yoga" "90%+" with 6 contributors); its bands are unchanged.
  Slice 9's own figures, which describe demo community loading run alone, do not change. A new check 13 signs in as
  `demo23@example.com` and finds its five goals and "John Doe" in "90%+".
- **Skipped workflow steps.** The owner's answers were given before the spec was written, so `/speckit-clarify` is
  not run; the roadmap status goes from `specified` to `planned`.
- **AC-flow exception.** This slice has no `acceptance.md`, `.feature` files or step definitions. The exception is for
  this slice only; it is not a precedent for slices that add behaviour. The roadmap row notes it.

## Consequences

- No locked criteria change. The hosted demo's Community page shows "John Doe" in "90%+" and "Yoga" with 6
  contributors; John's other four habits show "Insufficient community data".
- The startup, startup-log, smoke-check host, runner and coverage tests change to expect the new task and check.
- One more sign-in for reviewers, with the shared demo password; no new secret.
- A local database keeps `demo23`'s history relative to the day it was first loaded, as for the other demo accounts.
- A later slice that needs another demo account weighs extending demo showcase loading (which has no locked criteria
  of its own) against a further task.
