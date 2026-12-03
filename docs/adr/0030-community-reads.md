# 0030 — Community reads: one read of consenting participants' catalog-habit facts

**Status:** Accepted, 2026-11-28. Planning decision in slice 9, `specs/010-community` (plan.md, Constitution Check
"Decision Discipline" and Complexity Tracking; research R-04), found by the plan's critic pass 1. Records a justified
exception to constitution III's first and second bullets for the community view use cases. Applies
[ADR 0028](0028-community-figures.md)'s community rules. Keeps [ADR 0018](0018-evaluation-on-read-and-demo-history.md)
and [ADR 0020](0020-derived-figures-on-read.md) (figures derived on read, nothing stored),
[ADR 0013](0013-private-demo-data.md) and [ADR 0029](0029-demo-community-loading.md) as they are.

## Context

- SPEC §7 asks for community views built from several people's results: the Consistency Bands with the names of
  qualified participants, the band summary, and catalog habit performance (a band of the mean of 5 or more
  contributors' community consistencies). Anonymous visitors can read them (SPEC §7.1, slice 9 FR-011), and every
  audience gets the same content (AC-052).
- These figures need private facts of every consenting participant: their goals on catalog habits with their
  attempts, endings and settings versions, their records, their excusals and their pauses (ADR 0028). Nothing derived
  may be stored (ADR 0018, ADR 0020), so the facts are read on every view.
- Constitution III, first bullet: "Every use case that reads or changes private data MUST take the acting user as
  input and scope its queries to that owner; lookups of private data by identifier alone MUST NOT exist." Second
  bullet: each such use case has negative tests in which another registered user, an administrator and an anonymous
  visitor are denied. Third bullet: community views are built from a projection that carries only public display
  names, band membership, aggregate values and contributor counts, with consent, the 10-result qualification and the
  5-contributor minimum applied in Domain or Application.
- A band list or a habit's mean cannot be scoped to one owner: its purpose is to combine several. The first two
  bullets therefore cannot hold for the view use cases as written, while the third expects such views to exist.
- Until slice 9 every read of private facts in the solution is owner-scoped. This is the first that returns private
  facts of several owners.

## Options

1. **One consent-scoped read of the participants' catalog-habit facts, fenced to the community service (chosen).**
2. **Per-owner reads.** A list of participating account ids, then the existing owner-scoped reads for each. Rejected:
   these are lookups of private data by identifier alone, which constitution III forbids outright; they cost N+1
   statements (two per goal per attempt); and they load notes and goal names the computation does not need.
3. **A stored projection** of each participant's band and each habit's aggregate, updated on every write, so the
   views read only public values. Rejected: the figures change with no write at all (a Pending result becomes Missed
   48 hours after its end, and the window moves every day), so it needs a background job (deferred, ARCHITECTURE §9),
   and it is a stored derivation against constitution II ("any stored derivation is invalidated by the correction")
   and ADR 0020. Every record, exemption, goal change, time-zone change and opt-out would have to update it.
4. **A SQL view or stored procedure that computes the bands.** Rejected: the evaluation rules (grace period, settings
   versions, time zones, exemptions, attempts) would be written twice, once in SQL.

## Decision

- **The read.** A new port `ICommunityStore` (`HT.Application.Community`), implemented by an internal
  `CommunityStore` in `HT.Persistence`. Its member `ReadParticipantsAsync(DateOnly recordsFrom)` returns the facts of
  every account that takes part, as `CommunityParticipantFacts(PublicDisplayName Name, IReadOnlyList<CommunityGoalFacts>
  Goals)` with `CommunityGoalFacts(Goal Goal, IReadOnlyList<GoalRecord> Records, GoalExemptions Exemptions)`. It takes
  no owner. Consent is applied in the read itself: a non-participant's facts are never loaded.
- **Three statements**, whatever the number of participants:
  1. the accounts with `TakesPartInCommunity = 1` and the registered-user role, their public display names, and their
     goals with a catalog habit, with all attempts, endings and settings versions (the goal store's existing
     projection, without the goal's own name, the ending note or any habit name);
  2. the records of those goals dated on or after `recordsFrom`, without notes;
  3. the excusals and pauses of those goals, without their reasons.
- **Carried.** Each participant's public display name; each catalog-habit goal as a Domain `Goal`, with its attempts,
  endings (outcome and date) and settings versions, so its targets too; the records' dates and values; the excusals'
  commitments and the pauses' intervals. The Domain `Goal` constructors require the goal's `GoalId` and its owner's
  `AccountId`, so both are carried inside the `Goal`. `CommunityParticipantFacts` itself has no account identifier.
- **Not carried.** No email, account name, role, goal own name, note, ending note, excusal or pause reason, habit name,
  or goal on a custom habit. The `Goal` is built with no own name, each `GoalEnding` with no note, and each `Excusal`
  and `Pause` with no reason. Custom-habit goals never leave the database for a community read (SPEC §11.6, ADR 0028).
- **Leaving the Application.** Only the projection: `CommunityFigures` and the view types built from it (public
  display names, bands, counts, catalog habit names and the catalog habit's `HabitId`). No account identifier, goal
  identifier, target, date or value of the facts reaches a view or result. The facts never leave `CommunityService`.
- **The fence.** Only `CommunityService` may depend on `ICommunityStore`, and no `HT.Ui` type may (architecture
  tests). `UseCaseParameterTests` allows `ReadParticipantsAsync` its missing owner as the named exception of this ADR,
  not by analogy with any other member; every other `ICommunityStore` member takes the owner first, and no member of
  `CommunityService` takes an `AccountId`.
- **The constitution III exception.** The five view use cases of `CommunityService`, `GetBandsAsync`,
  `GetBandSummaryAsync`, `GetCatalogHabitPerformanceListAsync`, `GetCatalogHabitPerformanceAsync` and
  `GetCommunityAsync`, read private facts of several owners through `ReadParticipantsAsync` without an acting user to
  scope them to. For these five, constitution III's first bullet (owner scope) and, following from it, its second
  (denial tests for another user, an administrator and an anonymous visitor) do not apply: FR-011 and AC-052 require
  the same content for all three audiences. Constitution III's other bullets hold for them, and every bullet holds for
  the participation use cases (`GetParticipationAsync`, `SaveParticipationAsync`), which take the acting user first,
  refuse the anonymous visitor and administrators before any store call, and act only on the acting user's account.
- **Mitigations.** Consent is applied in the read; only catalog-habit goals, records without notes and exemptions
  without reasons are loaded; the port is fenced as above; qualification and the 5-contributor minimum are applied in
  `CommunityFigures`, and `CatalogHabitPerformance` has no field for a value below the minimum; no view or result
  carries an identifier, value or text of the facts; `CommunityService` and `CommunityStore` log nothing, and a
  mapping fault names no value (HP-011).
- **Tests in place of the denial tests.**
  - AC-052, and unit tests over the same facts, show that an anonymous visitor, a registered user and an administrator
    get equal views, and that two reads of the same facts at the same time are equal.
  - The HP-010 integration test runs `CommunityService` over the real `CommunityStore` on SQL Server with recognisable
    private values (email, account name, goal name, note, reasons, ending note, custom habit name, recorded amounts)
    and shows that no view holds any of them, only the fields of FR-016.
  - A store-level integration test shows that the read loads no non-participant, no administrator, no custom-habit
    goal, no note and no reason, and counts its three statements.

## Consequences

- The community views cost one read of three statements per render, whatever the number of participants, and each
  read evaluates every participant's catalog-habit goals over about 37 days. That is within SC-007's 2 seconds at demo
  scale and in the plan's timing test (100 participants with 3 goals each). A deployment with thousands of
  participants would need another strategy and a superseding ADR.
- Consent withdrawal and corrections show on the next read, because nothing derived is stored (constitution III's
  fourth bullet, FR-004).
- A later slice that changes who takes part changes this read, not the views. Slice 11's account deactivation, which
  suspends a deactivated account's public community participation (SPEC §8, constitution III's fourth bullet), is a
  later user of the read: it adds its condition to the accounts the first statement loads.
- Any new use case that needs private facts of several owners must either use this read through `CommunityService` or
  record its own exception by a new ADR; the fence and `UseCaseParameterTests` make the difference visible.
