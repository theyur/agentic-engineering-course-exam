# Implementation Plan: Showcase demo account

**Branch**: `claude/zealous-gagarin-2dbe2d` | **Date**: 2026-12-07 | **Spec**: [spec.md](spec.md)

**Input**:

- the feature specification `specs/013-showcase-demo/spec.md` (critic: pass 3 APPROVE, minor notes applied);
- no acceptance criteria: the owner's AC-flow exception (spec Clarifications, OD-1), recorded in
  [ADR 0036](../../docs/adr/0036-demo-showcase-loading.md);
- ADR 0007, 0013, 0018 (run date R, daily refresh), 0024 (excusals and pauses), 0026 ("Later slices"), 0028
  (community window and aggregation), 0029 (demo community loading), 0035 (the last task today).

## Summary

A ninth demo loading task, the tenth startup task after the development-only migrations, *demo showcase
loading*, creates `demo23@example.com` with the public display name "John Doe", community participation on, and
five goals on seed catalog habits that start at R − 104, with about fifteen weeks of records, notes, two excusals and
one week-long pause on the Build goals. Nothing user-facing changes: every state it shows is already built.

The work is the established demo-task pattern, composed from parts that already exist:

- **`HT.Application/Operator`**: the pure data class `DemoShowcase` (`For(R)`, the goal names, the text constants and
  the community constants the smoke check needs), the service `DemoShowcaseService`, its result types and the port
  `IDemoShowcaseStore`, whose one method takes a public display name **and** goals with excusals and pauses
  (research R-01, R-02). The goal type is the existing `DemoPauseGoal`; the outcome is the existing
  `CreateDemoCommunityAccountOutcome` (Created, EmailTaken, DisplayNameTaken).
- **`HT.Persistence`**: an internal `DemoShowcaseStore` over a new `DemoAccountWriter.CreateParticipantWithExemptionsAsync`,
  a composition of the writer's private generic core, `WriteGoalAsync` and `WriteExemptionsAsync` (R-03). No migration.
- **`HT.Ui` host**: one more `RunStepAsync("Demo showcase loading", …)` after demo administration loading, logged with
  `LogHistoryAccountLines` and a new `[LoggerMessage]` "Demo showcase loading: {Result}" (R-05).
- **`tools/HT.SmokeCheck`**: check 10 expects the whole demo data's catalog habit performance, its bands unchanged
  (R-04); a new check 13, "demo showcase demo23@example.com" (R-06); `SmokeCheckCoverage` entries for the new port.
- **Docs**: ADR 0036, `CONTEXT.md`, `docs/roadmap.md`, `docs/operations/hosted-demo.md`,
  `specs/003-demo-hosting/contracts/smoke-check.md` (check 10's "Yoga" row, check 13, the port in the coverage rule,
  the Output lines; contracts/host.md).

## Technical Context

**Language/Version**: C# on .NET 10 (`net10.0`), nullable and implicit usings on, `TreatWarningsAsErrors`.

**Primary Dependencies**: ASP.NET Core Identity, EF Core (SQL Server), Blazor Interactive Server; nothing new.

**Storage**: SQL Server; no schema change (the writer's tables for goals, versions, attempts, records, notes,
exemptions and the participation columns on `AspNetUsers` already exist).

**Testing**: xUnit (unit, integration against real SQL Server, host tests in `HT.UiTests`), ArchUnitNET; Stryker on
`HT.Application` for the new types (ADR 0022). No AC tests (OD-1).

**Target Platform**: Azure-hosted demo (UTC), local SQL Server `.\COLL1`.

**Project Type**: web application (four-layer solution).

**Performance Goals**: one more account lookup and one transaction of about 300 rows at start; the start stays well
within the hosted demo's start budget (the other tasks write tens to hundreds of rows each).

**Constraints**: no reads of private data and no acting user (ADR 0013); results and logs carry the email and a
result text only (FR-003, HP-005); data deterministic in R (constitution II).

**Scale/Scope**: 1 account, 5 goals, 256 records when R is Monday to Saturday and 258 when R is a Sunday (for
R = 2026-12-14: Yoga 37, Language practice 93, Saving money 12, Alcohol 14, Watching TV 100), 11 notes, 2 excusals,
3 pause rows (one per Build goal).

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-checked after Phase 1 design: unchanged.*

| Principle | Status | Notes |
|---|---|---|
| I. Ubiquitous Domain Language | Met | Goal, record, note, excusal, pause, Excused, Paused, Missed, consistency, streak, Consistency Bands used verbatim; "skipped" removed from the data (spec critic pass 1). `CONTEXT.md` gets "Demo showcase loading" and the `demo23` "Demo account" entry with its "John Doe" exception in the same change (HP-006). |
| II. Deterministic, Reproducible Evaluation | Met | `DemoShowcase.For(R)` is pure; the service reads the time once from `TimeProvider` (as every demo service). The figures are computed by the real `Evaluator`, `CountedResults` and `CommunityFigures` in unit tests on each weekday, never stored. |
| III. Privacy Enforced Below the UI | Met | No acting user, no private read; the account's data is written only together with the new account (ADR 0013). Participation is opted in as a stored fact; the community projection is unchanged. Results, logs and smoke-check output carry no private content (FR-003, HP-004, HP-005), tested as for every demo task. |
| IV. Design-System Fidelity and Accessible UI | Met (n/a) | No UI change. |
| V. Verified, Not Asserted | Met | Build and the full test suite before any "done"; new architecture rules for the new port and service (R-07); Stryker on the new Application types. |
| VI. Demonstrable Vertical Slices | **Justified exception** (public name) | Data-only slice that makes existing behaviour demonstrable. The account's data is synthetic: an `example.com` email, round demo amounts and stock notes. Its public display name "John Doe" is the one part that is not visibly synthetic where it is shown (the Community page and catalog habit pages show no email). That is the owner exception OD-5 to slice 9's "Demo …" naming rule; see Complexity Tracking. |

| Gate | Status | Notes |
|---|---|---|
| Workflow and Quality Gates (constitution; CLAUDE.md "Acceptance tests"; ADR 0003) | **Justified exception** | Two steps of the sequence are skipped by owner decision. (1) `/speckit-clarify` is not run: the owner's answers were given before the spec was written and are recorded, dated, in the spec's `## Clarifications` (Decision Discipline). (2) The AC flow (OD-1, ADR 0036) is skipped although the task is on the AC surface. So the roadmap status goes from `specified` to `planned`, skipping `clarified` and the three AC states. Unit and integration tests take the AC flow's place (see "Test map"); see Complexity Tracking. The critic passes on the spec and this plan are run. |

Decision Discipline: no SPEC §11 or ARCHITECTURE §9 marker is open; the owner's answers are in the spec's
`## Clarifications`, and the cross-feature ones (task, AC exception) go into ADR 0036.

## Project Structure

### Documentation (this feature)

```text
specs/013-showcase-demo/
├── spec.md
├── plan.md                    # this file
├── research.md                # R-01 to R-09
├── data-model.md              # the demo data, the port's parameters, the figures
├── quickstart.md              # how to verify locally
├── contracts/
│   ├── application-api.md     # DemoShowcase, DemoShowcaseService, IDemoShowcaseStore, result types
│   └── host.md                # startup step, log lines, smoke check 10 and 13, coverage entries
├── checklists/requirements.md
├── critic-spec-pass-1..3.md
└── critic-plan-pass-*.md
```

### Source Code (repository root)

```text
src/HT.Application/Operator/
├── DemoShowcase.cs                    # new: pure data for R, GoalNames, constants, community constants
├── DemoShowcaseService.cs             # new: LoadAsync(demoPassword), DemoEmail = "demo23@example.com"
├── DemoShowcaseAccountResult.cs       # new: Created / AlreadyExists / DisplayNameTaken
├── DemoShowcaseLoadingResult.cs       # new: NoPassword / PasswordRuleNotMet / Loaded
├── IDemoShowcaseStore.cs              # new port
├── DemoCommunityExpectations.cs       # new: slice 9 expectations merged with the showcase (smoke check 10)
└── ApplicationServiceCollectionExtensions.cs (../)   # register DemoShowcaseService
src/HT.Persistence/Habits/
├── DemoAccountWriter.cs               # + CreateParticipantWithExemptionsAsync
├── DemoShowcaseStore.cs               # new, internal
└── PersistenceServiceCollectionExtensions.cs (../)   # register the store
src/HT.Ui/Operator/StartupTasks.cs     # + step, LoadDemoShowcaseAsync, LogDemoShowcaseLoading
tools/HT.SmokeCheck/
├── SmokeCheckRunner.cs                # check 10 expectation; new check 13
└── SmokeCheckCoverage.cs              # 5 entries for IDemoShowcaseStore
tests/HT.UnitTests/Application/Operator/
├── DemoShowcaseTests.cs               # new: data per weekday, figures, community on whole demo data
├── DemoShowcaseLoadingTests.cs        # new: service paths
└── ../../Fakes/FakeDemoShowcaseStore.cs
tests/HT.IntegrationTests/Operator/DemoShowcaseLoadingTests.cs   # new, real SQL Server
tests/HT.ArchitectureTests/            # Application/Ui/Persistence dependency rules, PublicSurfaceTests
tests/HT.UiTests/Operator/StartupTasksDemoTests.cs, Host/StartupLogTests.cs, Host/SmokeCheckHostTests.cs,
tests/HT.UiTests/SmokeChecks/RunnerBehaviourTests.cs, CoverageTests.cs
docs/adr/0036-demo-showcase-loading.md, CONTEXT.md, docs/roadmap.md, docs/operations/hosted-demo.md,
specs/003-demo-hosting/contracts/smoke-check.md
```

**Structure Decision**: the existing four-layer layout; every new type sits beside its precedent (demo pause loading
for the goals, demo community loading for the name and outcome).

## Expected figures for R = 2026-12-14 (UTC, read during R)

Computed by a stand-alone simulation of the evaluation rules (scratch, not committed) and confirmed by the critic's
independent simulation for the community figures. `DemoShowcaseTests` pins them through the real evaluation; if the
real evaluation differs, the test follows the evaluation (FR-010), these rows are corrected, and FR-012 is
re-checked (stop and ask the owner if it fails, spec Assumptions).

Percentages are rounded down, as `Consistency.Percentage` computes them (integer division, slice 6 FR-002).

| Goal | Consistency | Current streak | Longest streak | Trend bars (SC-002) |
|---|---|---|---|---|
| Yoga, 3 days a week | 92% (36 of 39) | 4 commitments | 13 commitments | 12 weekly |
| Language practice, 15 min daily | 93% (89 of 95) | 6 commitments | 24 commitments | 14 daily |
| Saving money, 100 dollars, once a week | 75% (9 of 12) | 1 week | 4 weeks | 12 weekly |
| Alcohol, at most 3 drinks, once a week | 76% (10 of 13) | 2 weeks | 3 weeks | 12 weekly |
| Watching TV, at most 60 min a day | 94% (96 of 102) | 3 days | 28 days | 14 daily |

The trend bars are built by the real `TrendBuilder.Of` (the overload with exemptions, as the goal page builds them).
`DemoShowcaseTests` asserts, on every weekday of R, each goal's bar count and that a bar has no value exactly when its
day or week has no record (for R = 2026-12-14, among others R − 1 and R on the daily goals and R − 6 on "Watching TV").

Community (ADR 0028 window, all startup tasks run): John 68 of 75 counted results (Yoga 10 of 11, Language practice
26 of 28, Watching TV 26 of 28, Saving money 3 of 4, Alcohol 3 of 4), band "90%+", on every weekday from
2026-12-14 to 2026-12-20. "Yoga": 6 contributors, mean about 94%, "90%+". "Reading" and "Walking" unchanged.
The vacation week V is Monday 2026-10-19 to Sunday 2026-10-25.

## Test map (in place of acceptance tests, OD-1)

| Requirement / scenario | Test (project) | What it checks |
|---|---|---|
| FR-004 to FR-009, US1-AS1, edge cases "weekday varies", "mid-week start", "paused week", "note belongs to its entry", "recent days" | `DemoShowcaseTests` (unit) | `DemoShowcase.For(R)` for R on each of seven weekdays: the goals, targets and derived names; every record, note, excusal and pause date and value; one record per week; nothing on R − 1 or R; V is a whole Monday-to-Sunday week. |
| FR-010, US1-AS2, SC-002 | `DemoShowcaseTests` (unit) | Through the real `Evaluator`, `Consistency`, streaks and `TrendBuilder`: the figures and trend bars above for R = 2026-12-14; every FR-010 state present and the bar counts on each weekday. |
| FR-012, US2-AS2, HP-004 constants | `DemoShowcaseTests` (unit) | `CountedResults` / `CommunityFigures` over `DemoCommunity.For(R)` and `DemoShowcase.For(R)` together, each weekday: John in "90%+", "Yoga" "90%+" with 6, the four other habits insufficient, every slice 9 participant in its band; `DemoCommunityExpectations.WholeDemoDataPerformance` equals the computed performance. |
| FR-001, FR-003, US3-AS1 to AS3 (service paths) | `DemoShowcaseLoadingTests` (unit, `FakeDemoShowcaseStore`) | No / weak password writes nothing; email found → "already exists" with no store call; each store outcome → its result and messages; results carry no content. |
| FR-001 "not created at all" (US3-AS3) | `DemoShowcaseLoadingTests` (integration, real SQL Server) | With "JOHN DOE" held by another account: no `demo23` user, no goal and no other row written. |
| FR-002 one whole, rollback, HP-005 | `DemoShowcaseLoadingTests` (integration) | A fault injected during the write leaves no `demo23` user and no row; the exception message has no note, reason, value, goal or habit name. |
| FR-004 unpublished habit | `DemoShowcaseLoadingTests` (integration) | With "Yoga" unpublished: Yoga goal left out with its records, notes, excusals and pause; the other four written; results still "created", "demo goals added", "demo records added". |
| US1-AS3 | `DemoShowcaseTests` (unit) and `DemoShowcaseLoadingTests` (integration) | "Yoga": the two excused days with their reasons and week V's days Paused; "Alcohol": week V Failed (3 + 3 over the limit) with the note "Vacation."; "Watching TV": every day of V Met (0 min). The unit test through the real `Evaluator` on each weekday, the integration test read back through the existing use cases as `demo23`. |
| FR-002, US1-AS1, US2-AS1 read back | `DemoShowcaseLoadingTests` (integration) | After all startup tasks on an empty database: the account's settings (no account name, default zone, participation "John Doe"); the goals, excusals with reasons and Paused dates read back through the existing use cases as `demo23`; the community projection shows "John Doe" in "90%+" and no goal name, note, reason or email of `demo23`. |
| SC-004, re-run | `DemoShowcaseLoadingTests` (integration) | A second run gives "already exists" and the row counts of `demo23` are unchanged. |
| FR-011 | existing demo integration and AC tests (unchanged) | Every earlier task's tests pass unchanged; no locked scenario calls the new task. |
| HP-001, HP-003 | `StartupTasksDemoTests`, `StartupLogTests` (host) | Order, log lines per case, fault line, 23 "Demo account" lines. |
| HP-002, HP-004, US3-AS4 | `SmokeCheckHostTests`, `RunnerBehaviourTests`, `CoverageTests` | Check 10's "Yoga" row with 6 contributors, check 13 PASS and FAIL lines, no content in output, coverage entries. |
| Layer rules | `HT.ArchitectureTests` (R-07) | New port, service and store dependencies. |

The integration tests follow `DemoPauseLoadingTests` (unpublished habit, write failure with rollback, re-run) and
`DemoCommunityLoadingTests` (display name taken, community projection); names start with the requirement or scenario
id, as theirs do.

## Spec discrepancies

- **OD-5's reason for "John Doe" (spec Clarifications, line 44: the account "stays visibly synthetic through its
  `example.com` email")**: not accurate where the name is shown. The Community page and catalog habit pages show no
  email (US2-AS1 requires that), so an anonymous visitor sees only "John Doe". The plan's position: the owner's
  decision itself (the name) stands, but that reason does not hold. Constitution VI is recorded as a justified
  exception (Constitution Check, Complexity Tracking, ADR 0036). spec.md is not edited in a plan review. The sentence
  is to be corrected the next time the spec is revised, and the owner can confirm the exception then.
  **Resolved 2026-12-08 (T026)**: the owner confirmed the exception and had the sentence reworded; spec.md now gives
  the placeholder reason and names the constitution VI exception (ADR 0036).

## Complexity Tracking

| Violation | Why Needed | Simpler Alternative Rejected Because |
|---|---|---|
| No AC flow for an `HT.Application` capability, and no separate `/speckit-clarify` run (workflow gate; ADR 0003, CLAUDE.md "Acceptance tests"; roadmap status skips `clarified` and the three AC states) | Owner decision OD-1: data-only slice, demo day 2026-12-14; the clarifying answers already existed and are recorded in the spec | Full AC flow: the owner judged its cost (draft, review, lock, translate, write, analyze) too high for demo data whose behaviour copies two locked tasks; unit and integration tests cover FR-001 to FR-012 and every scenario (see "Test map"). A `/speckit-clarify` run: it would only re-ask questions the owner already answered. |
| Public display name "John Doe" breaks slice 9's "Demo …" rule and is not visibly synthetic where it is shown (constitution VI) | Owner decision OD-5: a recognisable placeholder to present community figures | A "Demo …" name: rejected by the owner. "John Doe" is a conventional placeholder name. The public pages show no email, so the `example.com` address does not mark it as synthetic there. That is accepted. |
| A port with its own type but a reused outcome enum (`CreateDemoCommunityAccountOutcome`) | Same three outcomes as demo community loading | A new identical enum: duplication with no difference in meaning (R-02). |
