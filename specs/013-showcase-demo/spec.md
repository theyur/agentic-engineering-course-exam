# Feature Specification: Showcase demo account

**Feature Branch**: `claude/zealous-gagarin-2dbe2d`

**Created**: 2026-12-07

**Status**: Draft (critic: pass 3 APPROVE, minor notes applied)

**Input**: User description: "A demo user on the site with real-life-like data: three habits to build (yoga 3 times a
week, language practice 15 min a day, saving money $100 a week) and two to reduce (alcohol, watching TV), mocked from
1 September until 14 December (the demo day), with a few edge cases: missed records, incomplete execution, planned
gaps, excuses and one week-long vacation. A new startup task."

## Clarifications

### Session 2026-12-07

The owner answered these in conversation before the spec was written, so `/speckit-clarify` is not run separately
(constitution "Decision Discipline": the answers are recorded here with their date).

- Q: Which workflow does this slice follow? → A: **Critic review only, without the acceptance-test (AC) flow** (OD-1):
  no `acceptance.md`, no `.feature` files, no AC step definitions. This is a deliberate **owner exception** to the
  AC flow of [ADR 0003](../../docs/adr/0003-acceptance-tests.md) and CLAUDE.md, not an application of the roadmap
  rule for slices with nothing on the AC surface: demo showcase loading is an `HT.Application` operator capability
  and so is on the AC surface. Reason: the slice adds demo data only, with no new user-facing behaviour, and the
  demo day is 2026-12-14. Its behaviour (FR-001 to FR-012) is covered by unit and integration tests instead. ADR
  0036 records the exception, and the roadmap row notes it.
- Q: Where does the data go? → A: **A new startup task**, *demo showcase loading*, which creates
  `demo23@example.com` (OD-2). Every existing demo account is fixed by locked acceptance criteria (F001, F002,
  F004, F005, F007, F008, F009, F010, F011, F012), so extending one would unlock shipped criteria. This follows the
  "Later slices" rule of [ADR 0026](../../docs/adr/0026-demo-goal-change-loading.md); ADR 0036 records the task.
- Q: Fixed calendar dates (1 September to 14 December) or dates relative to the run? → A: **Relative to the run date
  R** ([ADR 0018](../../docs/adr/0018-evaluation-on-read-and-demo-history.md)) (OD-3), because the hosted demo is
  rebuilt every night and records cannot exist for days that have not begun. Goals start at **R − 104**, so on the
  demo day, Monday 2026-12-14, the goals start on Tuesday 2026-09-01 ("R − k" is the date k days before R); SC-001
  gives where each goal's history begins.
- Q: Does the vacation pause every goal? → A: **Only the three Build goals** (OD-4). The two Reduce goals stay
  active during it, so the vacation shows a cost (a failed alcohol week) and a benefit (no TV).
- Q: Does the account take part in the community? → A: **Yes, with the public display name "John Doe"** (OD-5).
  Accepted consequences: "Yoga"'s catalog habit performance gets 6 contributors instead of 5; John's other four
  habits show "Insufficient community data" (1 contributor, fewer than 5), which the owner presents as the privacy
  threshold at work. "John Doe" is an **owner exception** to slice 9 FR-031's rule that demo public display names
  start with "Demo": it is the conventional placeholder for an anonymous person, not a real person's name; it is a
  justified exception to constitution VI ([ADR 0036](../../docs/adr/0036-demo-showcase-loading.md)).
- Q: What are "planned gaps"? → A: The **excused Yoga days** with their reasons (FR-006): absences known in advance,
  as opposed to the unrecorded days that become Missed.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - A reviewer explores a believable personal history (Priority: P1)

A reviewer signs in to the hosted demo as `demo23@example.com` and finds five goals with about fifteen weeks of
history that look like a real person's: mostly kept, with a few misses, partial results, excused days, a vacation and
notes that explain them. Dashboard, goal pages, consistency, streaks and trends all have data to show.

**Why this priority**: SPEC §10 asks for representative demo data. The other demo accounts each show one slice's
states over a few weeks; none shows how the whole app looks for one ordinary user over a season.

**Independent Test**: run demo showcase loading on an empty database with a run date R, sign in as
`demo23@example.com` and read the dashboard and each goal page.

**Acceptance Scenarios**:

1. **Given** an empty database and a valid demo password, **When** demo showcase loading runs on run date R,
   **Then** `demo23@example.com` exists with the five goals of FR-004 and the records, notes, excusals and pause of
   FR-005 to FR-009.
2. **Given** that run, **When** `demo23@example.com` reads the goals at the run time, **Then** every goal shows a
   consistency with its count, a current and a longest streak with their unit and a trend with its full number of
   bars, and the goals' histories contain, together, the states FR-010 lists.
3. **Given** that run, **When** the goal "Yoga, 3 days a week" is read, **Then** its history shows the two excused
   days with their reasons and the vacation week's days as Paused; **and** "Alcohol, at most 3 drinks, once a week"
   shows the vacation week as Failed with its note, and "Watching TV, at most 60 min a day" shows the vacation days as
   Met.

### User Story 2 - The presenter explains community figures with John Doe (Priority: P2)

On the public community pages, John Doe appears in a Consistency Band. "Yoga" shows aggregate performance with 6
contributors, John included. John's other habits show "Insufficient community data".

**Why this priority**: the owner uses John to explain how personal results feed community figures without exposing
private data.

**Independent Test**: after all startup tasks have run on an empty database, read the bands and catalog habit
performance as an anonymous visitor.

**Acceptance Scenarios**:

1. **Given** all startup tasks run on an empty database on run date R, **When** an anonymous visitor reads the
   Consistency Bands at the run time, **Then** "John Doe" is listed in "90%+", and nothing private of
   `demo23@example.com` (goal names, records, notes, reasons, email) appears.
2. **Given** that run, **When** the catalog habit performance is read, **Then** "Yoga" shows "90%+" with 6
   contributors, and "Language practice", "Saving money", "Alcohol" and "Watching TV" show "Insufficient community
   data".

### User Story 3 - The operator runs and checks the task (Priority: P3)

The task behaves like every other demo task: safe to re-run, silent about private content in its results and logs,
and checked by the deployment and the smoke check.

**Independent Test**: start the host twice on the same database and read the startup log; run the smoke check
against a freshly seeded host.

**Acceptance Scenarios**:

1. **Given** no or a weak demo password, **When** demo showcase loading runs, **Then** it creates nothing and its
   result says why, as the other demo tasks' do.
2. **Given** `demo23@example.com` already exists (any owner, any role), **When** demo showcase loading runs,
   **Then** its result is "already exists" and none of that account's data is read or changed.
3. **Given** another account already holds the public display name "John Doe" (ignoring case), **When** demo
   showcase loading runs, **Then** `demo23@example.com` is not created at all and the result is "public display name
   already taken".
4. **Given** a freshly seeded host, **When** the smoke check runs, **Then** every check passes, including the
   changed community check and the new showcase check of HP-004.

### Edge Cases

- **The run date's weekday varies** (daily refresh): every rule of FR-005 to FR-009 names dates by offset, as "the
  first Yoga day on or after R − k", or relative to the vacation Monday V, so the data is well formed on every
  weekday. The vacation is always one whole Monday-to-Sunday week, so it pauses exactly one week of each per-week
  goal. Figures differ slightly by weekday; FR-010 and FR-012 hold on every weekday.
- **Weekly goals start mid-week**: per slice 4, a per-week goal's first evaluation period is the first full Monday-to-
  Sunday week on or after its start date; for R = 2026-12-14 the per-week goals' history begins on Monday
  2026-09-07.
- **A paused week**: per [ADR 0024](../../docs/adr/0024-excusal-and-pause-rules.md) a per-week period is Paused as a
  whole while at least one of its dates is paused. Because the pause is exactly the week V to V + 6, "Saving money"
  has exactly one Paused week, and it has no record.
- **A saving recorded in parts would not count**: per slice 5, a per-week Build count goal is met by one record that
  reaches the amount, not by a sum, so the data records one weekly amount.
- **A note belongs to its entry**: per slice 5 FR-007, a commitment, day or week has at most one note. Notes on the
  per-week goals belong to the week, not to a day of it.
- **Recent days**: R − 1 and R have no records on any goal, so they show Pending or Due, as in the other demo
  accounts.
- **A local database** keeps `demo23`'s history relative to the day it was first loaded, as for `demo4` to `demo22`.

## Requirements *(mandatory)*

### Functional Requirements

**The task**

- **FR-001**: *Demo showcase loading*, a new operator capability that runs after demo administration loading, MUST
  take the demo password as demo loading does ("no demo password configured", "demo password does not meet the
  password rule", creating nothing in both cases). With a valid one it creates `demo23@example.com`, a registered
  user with the demo password (result "created"), or leaves an existing account of that email unchanged (result
  "already exists", ignoring case; none of its private data read or changed, ADR 0013). When another account already
  holds the public display name "John Doe" (compared as slice 9 compares names), the account is not created at all
  and the result is "public display name already taken", as in slice 9 FR-031. It takes no acting user and reads no
  private data.
- **FR-002**: The new account MUST have no account name and no custom habits, use the installation's default time
  zone, and take part in the community with the public display name "John Doe" (OD-5). Its goals, records, notes,
  excusals, pause and participation are created as one whole with the account (ADR 0013), stored directly as facts
  (the rules that limit when a user can record, excuse or pause apply to users, not to this task).
- **FR-003**: Its results for a created account MUST be "created", "demo goals added" and "demo records added" for
  `demo23@example.com`, also when some goals are left out (FR-004). Results and log lines name the demo email and a
  result text only, never a goal, habit, note, reason, unit, amount, band or public display name.

**The goals** (all start on R − 104, one attempt, no settings change, no name of their own)

- **FR-004**: The account MUST get these five goals, in this order, each on the seed catalog habit of that name
  (looked up by name, ignoring case) and left out when that habit is not Published. Each goal's name is derived as
  slice 4 FR-010 gives it ("{habit}, {target text}"):
  1. "Yoga, 3 days a week": Build, yes/no, fixed days Monday, Wednesday, Friday (commitment-based, so it can be
     excused).
  2. "Language practice, 15 min daily": Build, duration 15 minutes, fixed days, all seven days.
  3. "Saving money, 100 dollars, once a week": Build, count 100 "dollars", 1 time per week (per-week period).
  4. "Alcohol, at most 3 drinks, once a week": Reduce, count at most 3 "drinks", 1 time per week (per-week period;
     the week's total counts).
  5. "Watching TV, at most 60 min a day": Reduce, duration at most 60 minutes, 1 time per day (per-day period).

**The history** (no record on any goal on R − 1 or R; "Yoga day" = Monday, Wednesday or Friday; **V** = the Monday on
or before R − 56, so the vacation week V to V + 6 lies between R − 62 and R − 50)

- **FR-005 Vacation**: one pause from V to V + 6 with the reason "Vacation." on the three Build goals only (OD-4).
  None of those three goals has a record in it.
- **FR-006 "Yoga"**: "Yes" on every Yoga day from R − 104 to R − 2, except:
  - excused, no record (the planned gaps): the first Yoga day on or after R − 90 with the reason "Dentist
    appointment.", and the first on or after R − 20 with the reason "Work trip.";
  - no record (becomes Missed): the first Yoga day on or after R − 75, and the first on or after R − 12;
  - "No", with the note "Back pain.": the first Yoga day on or after R − 35;
  - nothing in the pause (FR-005).
- **FR-007 "Language practice"**: 20 minutes on Saturdays and Sundays and 15 minutes on other days, on every date
  from R − 104 to R − 2, except:
  - 10 minutes with the note "Tired after work.": R − 80; 10 minutes: R − 40; 12 minutes: R − 9;
  - no record: R − 70 and R − 69; no record, with the note "Forgot, long day at work.": R − 15;
  - nothing in the pause (FR-005).
- **FR-008 "Saving money"**: one record, on the week's Friday, for every evaluated week whose Friday is on or before
  R − 2, except the paused week V to V + 6 (no record): 100 dollars, except:
  - 150 dollars, with the week's note "Bonus month.": the week containing R − 98;
  - 60 dollars, with the week's note "Car repair this week.": the week containing R − 63 (always the week before
    the vacation);
  - 80 dollars: the week containing R − 21;
  - no record: the week containing R − 84.
- **FR-009 "Alcohol" and "Watching TV"** (not paused):
  - "Alcohol": 2 drinks on the Saturday of every evaluated week whose Saturday is on or before R − 2, except: the
    vacation week V to V + 6, 3 drinks on its Wednesday and 3 on its Saturday, with the week's note "Vacation.";
    the week containing R − 28, 4 drinks on its Saturday, with the week's note "Friend's birthday."; the week
    containing R − 14, 0 drinks on its Saturday, with the week's note "Dry week."; the week containing R − 77, no
    record.
  - "Watching TV": 40 minutes Monday to Friday and 60 minutes on Saturdays and Sundays, on every date from R − 104
    to R − 2, except: 0 minutes from V to V + 6, with the note "No TV on vacation." on V; 120 minutes with the note
    "Football final." on R − 95; 90 minutes on R − 66; 150 minutes with the note "Movie marathon." on R − 18; no
    record on R − 45, R − 44 and R − 6.

**What it shows**

- **FR-010**: Read by `demo23@example.com` at the run time, on every weekday of R, the goals' histories MUST together
  contain: Met; Failed from a partial Build amount, from a "No" and from a Reduce total over the limit; Missed;
  Missed with a note (FR-007, R − 15); Excused with a reason; Paused; Pending. Every goal has a consistency with its
  count and a current and a longest streak. The exact figures are those the evaluation computes from FR-004 to
  FR-009; the plan records them for R = 2026-12-14 in UTC, and a unit test pins them for that date and checks this
  requirement and FR-012 for each weekday.
- **FR-011**: Every earlier demo task MUST run unchanged and create exactly what its slice specifies; the locked AC
  scenarios, which call named tasks, never run demo showcase loading.

**Community** (OD-5; [ADR 0028](../../docs/adr/0028-community-figures.md): results dated in the 30 days before each
goal's current date)

- **FR-012**: After all startup tasks run on an empty database, on every weekday of R:
  - "John Doe" qualifies (at least 10 counted results in the window) and is listed in "90%+";
  - "Yoga" shows "90%+" with 6 contributors;
  - "Language practice", "Saving money", "Alcohol" and "Watching TV" show "Insufficient community data";
  - every other demo participant stays in the band slice 9 FR-031 gives it. The figures that include John change:
    the "90%+" band and the band summary gain John, and "Yoga"'s contributor count and aggregate include his results.

### Host and integration requirements

- **HP-001**: The host MUST run demo showcase loading at every start, after demo administration loading, and log its
  results as the other demo tasks' are logged, with "Demo showcase loading: {result}" when the password is missing
  or weak. A fault in it is logged without secrets and does not stop the start.
- **HP-002**: The deployment's success check (ADR 0015) MUST also require its result; the daily scheduled refresh
  re-creates `demo23` with the rest of the demo data.
- **HP-003**: The host's startup tests that compare the "Demo " lines exactly MUST expect `demo23`'s lines after
  `demo22`'s.
- **HP-004**: The hosted demo's smoke check MUST:
  - in its community check (slice 9 HP-012), expect the catalog habit performance of the whole demo data. The smoke
    check has no run date, so the expectation is built from constants that hold on every weekday: slice 9's
    `ExpectedPerformance` rows, unchanged, with each catalog habit's contributor count raised by one when the
    showcase account is a contributor to it that FR-012 guarantees (a contributor is a distinct qualified
    participant, not a goal: here only "Yoga") and the band this slice's definitions
    give for that habit on the whole demo data ("90%+" for "Yoga", FR-012). So "Yoga" is expected with "90%+" and 6
    contributors, "Reading" and "Walking" as before. The showcase constants live with this slice's demo data, and a
    unit test proves them from the data on every weekday, as slice 9's are proven;
  - gain a showcase check that signs in as `demo23@example.com` and finds the five goal names of FR-004 on the Goals
    page, and "John Doe" listed in "90%+" on the Community page. It does not look for Excused or Paused results: the
    showcase check stays a sign-in and presence check, like the other demo accounts' checks, and the unit and
    integration tests of FR-010 cover every state.

  Every data parameter of the new port gets its `SmokeCheckCoverage` entry (slice 3 "Coverage rule"). Like every
  earlier check, the smoke check's output MUST NOT contain a goal name, note, reason, amount, public display name,
  catalog habit name, band or figure of the demo data: a reason holds counts, a path or a status only.
- **HP-005**: Logs, exception messages and error pages MUST NOT contain `demo23`'s notes, reasons, recorded values,
  goal names or habit names (constitution III).
- **HP-006**: In the same change: `CONTEXT.md` gets an entry "Demo showcase loading" with its NOT-boundaries,
  `demo23@example.com` in "Demo account" (with the "John Doe" exception to its "no real name" boundary, OD-5), and
  the task in "Demo refresh"; ADR 0036 records the task, its order and the AC-flow exception (OD-1); the roadmap
  gets the slice row with that note; the operator guide `docs/operations/hosted-demo.md` lists the task and the
  changed community expectations.

### Earlier requirements and tests this slice changes

- **Slice 9 HP-012** (the smoke check's community check expects "Yoga" with "90%+" and "5 contributors", and
  `docs/operations/hosted-demo.md` says so): amended by HP-004. On a host where all startup tasks run, "Yoga" has 6
  contributors. Slice 9 FR-031 and its figures are **not** changed: they describe demo community loading run on its
  own, which is what the locked F010 scenarios and the existing `DemoCommunity` unit and integration tests check, and
  they stay as they are.
- **The smoke check's host test** (`A_freshly_seeded_host_passes_every_check`): its expected check names gain the
  showcase check, and its community expectations follow HP-004.
- **The smoke check's runner tests** (`RunnerBehaviourTests`): the scripted community page's "Yoga" row (5
  contributors), the expected output lines and the request counts change with HP-004's community expectation and
  the new showcase check.
- **The smoke check's coverage tests** (`CoverageTests`): the list of demo ports gains the new port, and the
  per-slice coverage counts gain this slice's entries (HP-004).
- **The host's startup tests**: `StartupTasksDemoTests` — the "Demo " lines for a valid password (HP-003), and the
  line lists for no and for a weak demo password, which gain "Demo showcase loading: {result}" (HP-001);
  `StartupLogTests` — the count of "Demo account" lines (22 → 23) and the exact list of "Demo " lines.
- **Slice 9 FR-031's naming rule** ("Public display names start with 'Demo'") does not apply to `demo23`: OD-5.

### Key Entities

- **Showcase demo account**: `demo23@example.com`, public display name "John Doe", default time zone, community
  participation on.
- **Showcase goals**: the five goals of FR-004 on seed catalog habits, each with one attempt starting R − 104.
- **Showcase history**: records with amounts and notes, two Yoga excusals with reasons, and one week-long pause on
  the Build goals, all dated relative to R.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: On the demo day (R = 2026-12-14), a reviewer signed in as `demo23@example.com` sees about 15 weeks of
  history on all five goals (from Tuesday 2026-09-01 for the daily goals, from Wednesday 2026-09-02, the first
  Monday, Wednesday or Friday, for "Yoga", and from Monday 2026-09-07 for the per-week goals), with every result state of FR-010 present, without waiting for time to pass.
- **SC-002**: Every goal's trend shows the full number of bars slice 6 FR-006 gives it: 12 weekly bars for "Yoga, 3
  days a week", "Saving money, 100 dollars, once a week" and "Alcohol, at most 3 drinks, once a week"; 14 daily bars
  for "Language practice, 15 min daily" and "Watching TV, at most 60 min a day". A bar of a week or day without a
  record has no value, as slice 6 specifies.
- **SC-003**: An anonymous visitor finds "John Doe" in "90%+" and "Yoga" with 6 contributors, and no private data of
  the account anywhere public.
- **SC-004**: Re-running the startup tasks on the same database creates no duplicate data. Every earlier demo
  account's own goals, records and figures, and every locked acceptance test, stay unchanged; the only shared figures
  that change are those FR-012 names.
- **SC-005**: The deployment and the smoke check, with the changes HP-004 and "Earlier requirements and tests this
  slice changes" list, pass with the new task included.

## Assumptions

- The hosted demo runs in UTC (no clock change); figures pinned for R = 2026-12-14 are in UTC.
- The unit "dollars" is used for "Saving money" so the target reads naturally ("100 dollars, once a week"); a count
  unit is free text of 1 to 20 characters (slice 4).
- The seed catalog habits "Yoga", "Language practice", "Saving money", "Alcohol" and "Watching TV" exist and are
  Published on a fresh database.
- The critics' simulations (R = 2026-12-14 to 2026-12-20, passes 1 and 2, the second with the vacation anchored to
  V) found John qualifying in "90%+" and the six-contributor "Yoga" in "90%+" on every weekday. The plan records the
  exact figures from the real evaluation. Should FR-012 not hold, the plan stops and asks the owner instead of
  changing FR-005 to FR-009.
