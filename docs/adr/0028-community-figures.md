# 0028 — Community figures: which goals count, the rolling window, catalog habit aggregation

**Status:** Accepted, 2026-11-28. Owner choices in slice 9, `specs/010-community`: spec D-1, D-2 and D-3
(Clarifications, Session 2026-11-28 (specify)), D-6 from Session 2026-11-28 (clarify), and D-7 as the owner answered it again in Session 2026-11-28 (spec review), both added under
Consequences. Decides SPEC §11.5 (aggregating Catalog Habit Performance) and
SPEC §11.6 (whether community contributions are limited to catalog-habit goals). Builds on
[ADR 0018](0018-evaluation-on-read-and-demo-history.md) and [ADR 0020](0020-derived-figures-on-read.md) (figures
are derived on read, nothing is stored), [ADR 0016](0016-time-zones.md) (each goal's dates are on its own
timeline), [ADR 0024](0024-excusal-and-pause-rules.md) (Excused and Paused are not counted) and
[ADR 0025](0025-goal-change-rules.md) (which results belong to an attempt). Keeps all of them as they are.

## Context

- SPEC §7.2: Consistency Bands use a rolling 30-day window; participants qualify with at least 10 eligible
  finalized evaluations in it "across applicable goals", and are grouped by absolute consistency.
- SPEC §7.3: catalog habits show aggregate consistency of eligible consenting contributors in the same window,
  only with at least five of them; custom habits never appear in it (SPEC §7.1).
- SPEC §11.5 leaves open how the aggregate is formed when contributors have different numbers of evaluations or
  several goals on the same catalog habit. SPEC §11.6 leaves open whether contributions are limited to goals based
  on catalog habits, warning that consent alone must not expose custom-goal activity.
- SPEC §7.2 does not say which dates the rolling window covers, nor whether ended attempts count; ADR 0025 left the
  latter to this slice.
- Constitution III: consent, the 10-result qualification and the 5-contributor minimum are applied in Domain or
  Application, and community views carry only public display names, bands, aggregates and contributor counts.

## Options

**Which goals count (SPEC §11.6)**

1. **Only goals on catalog habits, for bands and catalog habit performance (chosen).**
2. **Bands from all goals, catalog habit performance from catalog-habit goals only.** Custom-habit activity would
   shape a public figure, which SPEC §11.6 warns against. Rejected.

**The rolling window**

1. **Results dated in the 30 days before each goal's current date, ended attempts included (chosen).** The
   current date is not part of it; a per-week period counts by its Sunday.
2. **The same dates, ended goals left out at the read.** Ending a poor goal would lift a band at once. Rejected.
3. **Results that became final in the last 30 days.** The window would run about two days behind the dates, which
   is harder to explain. Rejected.

**Aggregating catalog habit performance (SPEC §11.5)**

1. **Each contributor weighs the same; contributors are qualified participants (chosen).** A contributor's
   community consistency on the habit is taken over all their counted results on goals based on it; the aggregate
   is the mean of those community consistencies.
2. **Pool every result of every contributor.** A contributor with 20 results weighs twice one with 10. Rejected.
3. **As option 1, but any participant with one counted result on the habit contributes.** The minimum is reached
   sooner, with figures from people with as little as one result. Rejected.

## Decision

- A *counted result* of a participant is a result of one of their goals that is final at the read time, neither
  Excused nor Paused, belongs to an attempt (ADR 0025), is dated inside the window, and is on a goal based on a
  catalog habit. A catalog habit that is later unpublished is still a catalog habit for this rule.
- The window is the 30 dates before the goal's current date at the read time, on the goal's own timeline; a
  per-week period is placed by its Sunday. Results of every attempt count, ended attempts included.
- A participant with at least 10 counted results is *qualified*. Their community consistency is Met over all their counted
  results taken together, and gives their band by the limits of SPEC §7.2, compared exactly, without rounding.
- A *contributor* to a catalog habit is a qualified participant with at least one counted result on goals based on
  it. Their community consistency on the habit is taken over all those results together. The habit's aggregate is
  the mean of its contributors' community consistencies, shown as a band by the same limits, with the contributor count, and only
  with at least 5 contributors; below that, neither the aggregate, its band nor the exact count is given.
- All of it is computed on read (ADR 0020), so consent withdrawal and corrections show on the next read.

## Consequences

- A participant who tracks only custom habits can take part but is never in a band and contributes nowhere.
- An ended goal's results stay in its owner's band until their dates leave the window.
- A contributor with 10 results moves a habit's band as much as one with 30; a heavy user cannot dominate it.
- Results dated before a participant opted in count once they take part, so joining or joining again shows a
  band at once when qualified (spec D-6, confirmed in `/speckit-clarify` on 2026-11-28).
- The catalog habit performance list holds every Published catalog habit, so a habit with no contributor and one
  with 1 to 4 give the same entry (spec D-7). The owner first chose "only habits with at least one contributor" in
  `/speckit-clarify`; after the spec's critic pass 1 showed that, next to the public bands, that list shows which
  catalog habits a named participant tracks (fully so while one participant is in a band), which constitution III
  forbids below the minimum, the owner answered again on 2026-11-28: every Published habit. Accepted residual
  cost: comparing two reads, the exact counts SPEC §7.3 requires above the minimum can tie a name that leaves the
  bands to a habit whose count drops; no list design removes that within SPEC §7.3.
- A participant's and a contributor's figure is a *community consistency* (Met over counted results), compared
  with the band limits exactly; the habit's mean is compared exactly too. It is never shown as a percentage.
- Changing any of these rules later needs a superseding ADR, and it changes current figures, because they are
  derived on read.
