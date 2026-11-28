# Specification Quality Checklist: Community

**Purpose**: Validate specification completeness and quality before proceeding to planning
**Created**: 2026-11-28
**Feature**: [spec.md](../spec.md)

## Content Quality

- [x] No implementation details (languages, frameworks, APIs)
- [x] Focused on user value and business needs
- [x] Written for non-technical stakeholders
- [x] All mandatory sections completed

## Requirement Completeness

- [x] No [NEEDS CLARIFICATION] markers remain
- [x] Requirements are testable and unambiguous
- [x] Success criteria are measurable
- [x] Success criteria are technology-agnostic (no implementation details)
- [x] All acceptance scenarios are defined
- [x] Edge cases are identified
- [x] Scope is clearly bounded
- [x] Dependencies and assumptions identified

## Feature Readiness

- [x] All functional requirements have clear acceptance criteria
- [x] User scenarios cover primary flows
- [x] Feature meets measurable outcomes defined in Success Criteria
- [x] No implementation details leak into specification

## Notes

- Iteration 1 (2026-11-28): three markers remained, all deliberate (constitution, Decision Discipline): D-1 (SPEC
  §11.5, FR-014), D-2 (SPEC §11.6, FR-013) and D-3 (rolling window, FR-006), asked during `/speckit-specify`.
- Implementation details: the FR section and success criteria name no technology. As in specs 001 to 009, the
  "Host, page and integration requirements" (HP-NNN) section names routes, design components, accessibility
  attributes and the SQL Server integration tests; it is the repo's agreed place for what acceptance tests cannot
  reach (ADR 0003), not a leak into the behaviour requirements.
- Iteration 2 (2026-11-28): the owner answered D-1, D-2 and D-3 with the recommended options (spec
  Clarifications, Session 2026-11-28 (specify); [ADR 0028](../../../docs/adr/0028-community-figures.md)). The
  markers are replaced and every item passes.
- Iteration 3 (2026-11-28, `/speckit-clarify`): the owner confirmed D-4 (demo community loading,
  [ADR 0029](../../../docs/adr/0029-demo-community-loading.md)), D-5 (unique, reserved public display names) and
  D-6 (results before opting in count), and answered D-7 (catalog habit performance list).
- Iteration 4 (2026-11-28, after `/speckit-ac-critic spec` pass 1): scenario names and catalog habits are the
  scenario's own (test data rules); FR-031 and User Story 6 give the exact demo accounts, results and figures; D-7
  revised to every Published habit (constitution III); D-8 (administrators and participation) deferred to slice 11;
  name comparison, exact comparison of the habit mean, the smoke check (HP-012) and the "How bands work" rule text
  added; decision notation unified as [D-n].
- Iteration 5 (2026-11-28, after pass 2): the owner confirmed D-7 (every Published habit) in conversation; the
  name comparison and rename rule are listed as author defaults under Assumptions; the suffix rule covers emails
  and the boundary scenarios; FR-031 covers a taken demo display name and the user rules the task bypasses; the
  residual between-reads channel is an accepted cost of D-7; bare "consistency" for figures over several goals
  replaced, including the design sentences; Admin Accounts columns left to slice 11; "{n} participants" defined.
- Iteration 6 (2026-11-28, critic pass 3 APPROVE, minor notes applied on the owner's yes): stale "pending" sentence
  removed; User Story 6 exempt from the suffix and own-habit rules; US6-AS8 covers a taken demo display name;
  FR-015 keeps constitution III's "in any form" and the between-reads channel from SPEC §7.3's exact counts is
  raised with the owner in the D-7 record; remaining multi-goal "consistency" in ADR 0028, CONTEXT.md and the
  roadmap replaced with community consistency.
- `CONTEXT.md` gained Catalog habit performance, Community consistency, Community participant (with the qualified
  participant), Consistency Band, Contributor, Counted result, Demo community loading, Public display name and
  Rolling 30-day window, and updated Consistency, Demo account and Demo refresh (constitution I).
