# Feature Specification: Community

**Feature Branch**: `claude/speckit-specify-slice-9-727a1a`

**Created**: 2026-11-28

**Status**: Draft

**Input**: User description: "slice 9"

Roadmap outcome (slice 9, `community`): People who opt in appear in Consistency Bands under a public display name,
and catalog habits show aggregate performance. Anyone, including anonymous visitors, sees these views; no private
data is exposed (SPEC §7). The roadmap adds: this slice uses consistency from slice 6, and slice 7 (excusals and
pauses) has shipped, so Excused and Paused results are already left out. Consent and the public display name live
on the Profile "Community" tab. Demo data needs enough consenting demo users to fill the bands, and catalog habits
both above and below the 5-contributor minimum (slice note 9). It settles SPEC §11.5 (aggregating Catalog Habit
Performance) and SPEC §11.6 (whether community contributions are limited to catalog-habit goals). It owns the
Community page, the TopNav "Community" link, the Profile "Community" tab, the visitor Home's Community section and
the catalog habit page's community card (roadmap "Pages across slices").

## Clarifications

### Session 2026-11-28 (specify)

Answered by the owner during `/speckit-specify` (the three open questions of the first draft). All three reject
real alternatives, and D-1 and D-2 settle SPEC §11.5 and §11.6, so they are recorded in
[ADR 0028](../../docs/adr/0028-community-figures.md) (constitution, Decision Discipline):

- Q: How is Catalog Habit Performance aggregated when contributors have different numbers of results or several
  goals on the same catalog habit, and who counts as a contributor (SPEC §11.5)? → A: Each contributor weighs the
  same. A contributor is a qualified participant (in a band, at least 10 counted results) with at least one counted
  result on goals based on the habit. Each contributor's consistency on the habit is taken over all their counted
  results on goals based on it together, and the habit's aggregate is the mean of those consistencies (D-1; FR-014,
  US3-AS4, AS7, AS8).
- Q: Are community contributions limited to goals based on catalog habits (SPEC §11.6)? → A: Yes, for the bands
  and for catalog habit performance alike. Goals on custom habits never count in any community figure; a
  participant with only custom-habit goals takes part but is in no band (D-2; FR-013, US2-AS8, US3-AS6, AS10).
- Q: Which final results make up the rolling 30-day window? → A: The results dated in the 30 days before the
  goal's current date (that date not included), each on its own goal's timeline, a per-week period by its Sunday.
  Results of every attempt in the window count, the attempts of ended goals included; results that belong to no
  attempt never do (D-3; FR-006, US2-AS6, AS9).

### Session 2026-11-28 (clarify)

- Q: When someone turns on community participation, should results from before they opted in count toward their
  band? → A: Yes. Every counted result of the rolling 30-day window counts, also those dated before the latest
  opt-in, so a participant who joins or joins again appears at once when qualified (D-6; FR-006, US2-AS11).
- Q: Must public display names be unique, and does a name stay reserved for its owner after they stop taking
  part? → A: Unique across all accounts, ignoring case, and kept reserved for its account after it stops taking
  part, so joining again always gets it back (D-5; FR-002 step 6, FR-003, US1-AS7, AS10, AS11).
- Q: Where should the demo community data come from, given that the demo data of `demo1` to `demo7` is fixed by
  the locked criteria F001 to F009? → A: A seventh startup task, *demo community loading*, run after demo
  goal-change loading, creates its own synthetic participants from `demo8@example.com` on, with goals on seed
  catalog habits and records relative to the run date; `demo1` to `demo7` stay out of the community. Recorded in
  [ADR 0029](../../docs/adr/0029-demo-community-loading.md), which amends ADR 0026's list of startup tasks (D-4;
  FR-030, FR-031, HP-009, US6).
- Q: Should the catalog habit performance table list every Published catalog habit, or only habits that have at
  least one contributor? → A: Only Published habits with at least one contributor, in name order: 5 or more show
  their band and contributor count, 1 to 4 show "Insufficient community data". A habit with none is left out of
  the list; its own catalog page still shows "Insufficient community data" (D-7; FR-012, US3-AS11, HP-002).
  **Replaced by the owner's later answer, see the next session.**

### Session 2026-11-28 (spec review)

Changes after `/speckit-ac-critic spec` passes 1 and 2:

- Q: Which catalog habits should the community performance table list, given that the clarify answer (only habits
  with at least one contributor) lets anyone work out, next to the public bands, which catalog habits a named
  participant tracks (fully so while one participant is in a band), against constitution III and SPEC §7.3? → A
  (owner, in conversation, 2026-11-28, after critic pass 2): every Published catalog habit, so a habit with no
  contributor and one with 1 to 4 give the same entry. This replaces the clarify answer above (D-7; FR-012,
  US3-AS11, HP-002, ADR 0028). Rejected: only habits with 5 or more contributors (shorter, and with no below-minimum value in any read, but the
  minimum disappears from the list); keeping the clarify answer with a constitution III exception.
- D-8 (author, after pass 1, a deferral rather than an answer): `design/pages/PageAdminAccounts` shows administrators each account's public display name and
  community state next to its email. This slice gives administrators no use case for another account's
  participation; whether the Admin Accounts page shows those columns is decided in slice 11 (administration),
  which builds that page (FR-005, US5-AS4).
- Name comparison and renames (author defaults after pass 1, listed under Assumptions, not owner decisions):
  public display names are compared for uniqueness ordinally, ignoring case, culture-invariant, after trimming, as
  catalog habit names are (slice 2 FR-004); D-5 reserves "the name" of an account, read as its current name, so a
  rename frees the old one (FR-002, FR-003, US1-AS8).

## Decisions this slice cites

These were recorded in earlier slices and are not decided again here:

- Use cases take the acting user as an explicit parameter and return named outcomes that carry the literal text
  this spec gives. Expected refusals are outcomes, not errors ([ADR 0005](../../docs/adr/0005-use-case-convention.md)).
- The administrator role grants no access to private data (slice 1 FR-015; SPEC §3, §8). Goals are for
  registered users only (slice 4 FR-021), so an administrator has no results to take part with.
- Partly built pages show only the sections and links whose slice has shipped
  ([ADR 0008](../../docs/adr/0008-partly-built-pages.md)). This slice adds the community parts; "Send feedback"
  (slice 11) stays absent.
- Time zones: each goal's dates are on its own timeline, in the time zone of the settings version in effect for
  them. A goal's *current date* is the date of the supplied time on that timeline
  ([ADR 0016](../../docs/adr/0016-time-zones.md)).
- Evaluation states, the 48-hour grace period and corrections (slice 5 FR-006, FR-010 to FR-016). Excusals and
  pauses and their effect on figures ([ADR 0024](../../docs/adr/0024-excusal-and-pause-rules.md)).
- Attempts: each result belongs to the attempt in which its date falls; the commitment or period in progress at an
  ending, and the dates between attempts, belong to no attempt; settings changes keep the schedule kind and each
  result is judged by the version of its date ([ADR 0025](../../docs/adr/0025-goal-change-rules.md), which names
  this slice as computing bands and catalog aggregates from the same evaluations).
- Evaluation and figures on read: every state and figure is computed when it is read, from stored facts and the
  supplied time. Nothing derived is cached or stored ([ADR 0018](../../docs/adr/0018-evaluation-on-read-and-demo-history.md),
  [ADR 0020](../../docs/adr/0020-derived-figures-on-read.md)). Band membership and catalog aggregates are derived
  figures (constitution II), so consent withdrawal and corrections show on the next read (constitution III).
- Catalog habit states: only Published catalog habits are visible to registered users and visitors; a Draft, an
  Unpublished or an unknown habit gives "This catalog habit does not exist." (slice 2).
- Demo data: each later slice extends a demo task, or adds a further task by a new ADR when locked criteria would
  otherwise change ([ADR 0026](../../docs/adr/0026-demo-goal-change-loading.md), "Later slices").
- Integration and UI tests: [ADR 0006](../../docs/adr/0006-integration-tests.md). Acceptance tests:
  [ADR 0003](../../docs/adr/0003-acceptance-tests.md).

## Earlier behaviour these tests use

Restated here, unchanged, so that this spec alone gives the rules and texts its acceptance tests depend on:

- **Goals and schedule kinds** (slice 4 FR-001 to FR-013): a goal is based on one catalog habit or one custom habit.
  A goal on fixed days of the week is *commitment-based*: each scheduled day on or after its start date is one
  commitment. A goal of N times per day or per week is *period-based*: each day is one evaluation period, or each
  Monday-to-Sunday week from the first one that starts on or after the start date. A goal's start date cannot be in
  the past, so scenarios that need past results create the goal at an earlier supplied time.
- **States** (slice 5 FR-010, FR-012, FR-016): at the supplied time each commitment or period is Upcoming (not
  begun), Due (begun, not ended), Pending (ended, its grace period of exactly 48 elapsed hours still open, with or
  without records), or, once the grace period has ended (that instant included), Met or Failed (decided by its
  records against the target of the settings version of its date) or Missed (no record). Met, Failed and Missed are
  *final*. A daily result of Friday 27 November ends at Saturday 28 November 00:00 and is final from Monday
  30 November 00:00.
- **Records** (slice 5 FR-001 to FR-005): records can be added, changed or deleted at any time, and the state is
  always computed from the records as they are now.
- **Excused and Paused** (slice 7 FR-001 to FR-014): an Excused commitment, and a commitment or period covered by a
  pause, has no evaluation state and is not counted.
- **Consistency** (slice 6 FR-001; slice 7 FR-013): the counted results are the final ones (Met, Failed, Missed)
  that are neither Excused nor Paused; Met is successful, Failed and Missed unsuccessful.
- **Privacy texts** (slices 1, 2 and 4): an anonymous visitor gets "You are not signed in." from a use case that
  needs an account.

## What acceptance tests can reach

ADR 0003 limits acceptance tests to the Application use cases, the two `HT.Persistence` entry points and the
Domain types they use. As in slices 1 to 8:

- **FR-NNN** are application behaviours, reachable through Application use cases. Demo community loading (FR-031)
  is an operator capability that acceptance tests call directly.
- **HP-NNN** are host, page and integration requirements, verified by unit, integration and selective UI tests,
  not by acceptance tests.
- Scenarios marked *(page)* describe page or browser behaviour and are expected to be listed as "Not testable
  through the API" in `acceptance.md`.
- FR numbers are grouped by topic. FR-022 to FR-029 are not used, and demo data starts at FR-030.
- The current time is supplied to every use case (constitution II).

Test data: all acceptance scenarios of every feature share one database in one run (ADR 0003), and the community
views cover every participant and every Published catalog habit of that database. Public display names are
unique and stay reserved [D-5], and catalog habit names are unique (slice 2 FR-004). So, as in slice 2:

- **Names of their own.** The public display names, account emails and custom-habit names in a scenario stand for
  names that only that scenario uses. Each scenario has one short suffix of its own (letters and digits, no "@"):
  - a public display name or custom-habit name gets it appended after its last character, the same suffix for all
    names of one scenario, so case and relative order are kept ("anna K.", "Bohdan" and "Chen W." stay in that
    order), and US1-AS7 still compares "Anna K." with "anna k." with the same suffix;
  - an email gets it at the end of the part before "@" ("privacy-check@example.com" stands for
    "privacy-check-{suffix}@example.com");
  - the scenarios that check a name's exact length, trimming or characters (US1-AS3 to AS6) use, instead of a
    suffix, a name unique to the scenario of exactly the shape they give: a 30-character and a 31-character name
    after trimming, the surrounding spaces of "  Anna K.  " kept outside the name, and an "@" where they show one.
- **Catalog habits of their own.** The catalog habits a scenario names ("Reading", "Walking", "Yoga", "Pilates",
  "Rowing") stand for catalog habits that the scenario creates and publishes through the administrator's use cases
  (slice 2), with its suffix, never the seed habits of the same name. Their contributor counts are therefore exact.
- **Checks.** The bands, the band summary and the catalog habit performance list are checked by inclusion,
  exclusion, band and relative order of the scenario's own names and habits, never by totals over the whole
  database.
- **Reset database.** The scenarios marked *(reset database)* (US4-AS2 and User Story 6) start from a reset
  database (ADR 0003) and run the earlier demo tasks first where they say so; they check exact totals. User
  Story 6 uses the demo emails, public display names and seed catalog habits ("Yoga", "Reading", "Walking") exactly
  as FR-031 gives them: the suffix rule and "Catalog habits of their own" do not apply to it, except to the
  registered user that US6-AS8 creates, whose email gets the suffix.

Dates in the scenarios are in 2026 and in the account's time zone, which is UTC unless a scenario says otherwise.
Unless a scenario says otherwise, the views are read at **Monday 30 November 2026, 12:00** ("the read time"): the
daily results of Friday 27 November and earlier are final, those of Saturday 28 and Sunday 29 November are Pending.
Every goal in the scenarios is a Build yes/no goal created at an earlier supplied time, with the start date the
scenario gives; "Yes on 18–26 Nov" means one "Yes" record on each of those dates and none on the others.

Scenarios whose figures depend on a decision of this slice name it, as [D-1] to [D-8] (see "Decisions due before
acceptance criteria").

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Take part in community comparison (Priority: P1)

A registered user opens the Community tab of their Profile, turns on "Take part in community comparison", chooses a
public display name and saves. From the next read on, they can appear in Consistency Bands under that name and
contribute to catalog habit performance. They can change the name, or turn participation off, at any time; turning
it off removes them from every community view and keeps their private history.

**Why this priority**: SPEC §7.1: participation is off by default and needs explicit, revocable opt-in. Without
consent nobody can appear in any community view, so every other story depends on this one.

**Independent Test**: Register an account, read its participation (off, no name), take part with a name, read it
again, turn it off, read it again. Each step's outcome and texts are checked without any community view.

**Acceptance Scenarios**:

1. **Given** a newly registered account, **When** it reads its own participation, **Then** it does not take part
   and has no public display name.
2. **Given** a registered user who does not take part, **When** they take part with the public display name
   "Anna K.", **Then** the outcome is saved with "You take part in community comparison." and their participation
   reads "taking part" with the name "Anna K.".
3. **Given** a registered user, **When** they take part with the name "  Anna K.  ", **Then** the name is saved as
   "Anna K." (trimmed).
4. **Given** a registered user, **When** they take part with an empty or blank name, **Then** the outcome is
   refused with "Enter a public display name." and nothing changes.
5. **Given** a registered user, **When** they take part with a name of 30 characters after trimming, **Then** it is
   saved; **When** the name has 31 characters, **Then** it is refused with "The public display name can have at
   most 30 characters." and nothing changes.
6. **Given** a registered user, **When** they take part with the name "anna@example.com" or "Anna @ home", **Then**
   it is refused with "The public display name cannot contain @." and nothing changes.
7. **Given** another account already has the public display name "Anna K.", **When** a registered user takes part
   with "anna k.", **Then** it is refused with "This public display name is already taken." and nothing changes.
8. **Given** a participant named "Anna K.", **When** they save their participation again with "Anna K." or change
   it to "Anna Kovalenko", **Then** it is saved (their own name is not "taken" by themselves); after the change to
   "Anna Kovalenko", another account can take part as "Anna K." (a rename frees the old name; see Assumptions).
9. **Given** a participant named "Anna K.", **When** they turn participation off, **Then** the outcome is saved
   with "You no longer take part. Your private history stays.", their participation reads "not taking part" and
   still holds the name "Anna K.", and no goal, record or note of theirs changes.
10. **Given** a former participant who turned participation off with the name "Anna K.", **When** another account
    takes part with "Anna K.", **Then** it is refused with "This public display name is already taken." [D-5].
11. **Given** a former participant, **When** they turn participation on again without changing the kept name,
    **Then** they take part again as "Anna K.".
12. **Given** an administrator, **When** they read or change participation, **Then** the outcome is refused with
    "Community comparison is for registered users." and nothing changes.
13. **Given** no one is signed in, **When** participation is read or changed, **Then** the outcome is refused with
    "You are not signed in.".
14. *(page)* **Given** a registered user on `/profile?tab=community`, **Then** they see the Toggle "Take part in
    community comparison" (off) with "Off by default. When you stop, you are removed from bands and statistics;
    your private history stays.", the field "Public display name" with "Shown in Consistency Bands. Your email is
    never shown.", "Save" and "Cancel", and the card "What others can see". After Save, the outcome text shows as a
    Notice above the form, and a refusal shows under the name field.

---

### User Story 2 - Consistency Bands (Priority: P1)

Anyone opens the Community page and sees four Consistency Bands, 90%+, 70%+, 50%+ and Below 50%. Each band lists the
public display names of the participants whose community consistency over the last 30 days falls in it, in alphabetical
order, with no ranks or percentages. A participant appears only with at least 10 counted results in that window. A
participant sees their own band in their Profile.

**Why this priority**: SPEC §7.2 is the main community view, and SPEC §10 requires the demo to show it.

**Independent Test**: Create participants whose results give known counts at a fixed read time, read the bands, and
check in which band each name is, or that it is absent.

**Acceptance Scenarios** (each participant takes part under the name given and has the goals given; the goals are
based on the catalog habit "Reading" unless a scenario says otherwise):

1. **Given** "Anna K." with a daily goal started Wednesday 18 November and Yes on 18–26 Nov, **When** the bands are
   read, **Then** "Anna K." is in "90%+" (18–27 Nov: 10 counted, 9 Met; 28 and 29 Nov are Pending and not counted).
2. **Given** "Bohdan" with a daily goal started Thursday 19 November and Yes on 19–27 Nov, **When** the bands are
   read, **Then** "Bohdan" is in no band (9 counted results, fewer than 10), and Bohdan's own participation reads
   "Not in a band yet: you need at least 10 finalized results in the last 30 days.".
3. **Given** participants each with a daily goal started 18 November and 10 counted results, Met in 9, 8, 7, 6, 5, 4
   and 0 of them, **When** the bands are read, **Then** they are in "90%+", "70%+", "70%+", "50%+", "50%+", "Below
   50%" and "Below 50%" (band limits taken exactly: 9 of 10 is 90%, 5 of 10 is 50%).
4. **Given** "Chen W." with a daily goal started Monday 9 November and Yes on 9–25 Nov, **When** the bands are read,
   **Then** "Chen W." is in "70%+" (17 of 19 is 89.47%, below 90%).
5. **Given** "Dmytro" with a commitment-based goal on every day of the week started 18 November, Yes on 18–27 Nov
   except Friday 20 November, which is Excused, **When** the bands are read, **Then** "Dmytro" is in no band (9
   counted results: the Excused commitment is not counted).
6. **Given** "Lena M." with a daily goal started Friday 30 October, "No" on 30 Oct, a pause from 31 October to
   17 November set on 31 October, and Yes on 18–26 Nov, **When** the bands are read, **Then** "Lena M." is in
   "90%+": 30 October is outside the 30 days and not counted, the paused days are not counted, and 18–27 Nov give
   9 of 10 [D-3].
7. **Given** "Marco R." with two daily goals, on "Reading" started 9 November with Yes on 9–27 Nov (19 of 19) and on
   "Walking" started 18 November with Yes on 18–20 Nov (3 of 10), **When** the bands are read, **Then** "Marco R."
   is in "70%+": the counted results of all the participant's goals are taken together, 22 of 29 (75.86%).
8. **Given** "Olga" with a daily goal on "Reading" started 18 November and Yes on 18–26 Nov (9 of 10), and a daily
   goal on the participant's custom habit "Evening walk" started 18 November with no record (0 of 10), **When** the bands are
   read, **Then** "Olga" is in "90%+": results of goals on custom habits are not counted [D-2].
9. **Given** "Priya S." with a daily goal started 18 November, Yes on 18–26 Nov, ended on Saturday 28 November,
   **When** the bands are read, **Then** "Priya S." is in "90%+" (the ended attempt's 18–27 Nov results count)
   [D-3]; **Given** the same goal ended on Friday 27 November instead, **Then** "Priya S." is in no band (27 Nov
   belongs to no attempt, 9 counted results).
10. **Given** "Anna K." in "90%+" (scenario 1), **When** the record of Thursday 19 November is changed to "No" and
    the bands are read again, **Then** "Anna K." is in "70%+" (8 of 10): a correction shows on the next read.
11. **Given** "Anna K." in "90%+", **When** that participant turns participation off and the bands are read again,
    **Then** "Anna K." is in no band; **When** participation is turned on again, **Then** "Anna K." is back in
    "90%+" (the history is kept) [D-6].
12. **Given** a registered user with the same goals as "Anna K." who does not take part, **When** the bands are read,
    **Then** nothing of theirs is in any band.
13. **Given** "anna K.", "Bohdan" and "Chen W." all in "90%+", **When** the bands are read, **Then** the band lists
    them as "anna K.", "Bohdan", "Chen W." (alphabetical, ignoring case).
14. **Given** a participant in "90%+", **When** they read their own participation, **Then** it gives their band now,
    "90%+".
15. **Given** "Anna K." of scenario 1 with no new record, **When** the bands are read at Wednesday 2 December
    12:00, **Then** "Anna K." is in "70%+": the window is now 2 November to 1 December, 27, 28 and 29 Nov are final
    and Missed, and 18–29 Nov give 9 of 12 (75%) (constitution II).

---

### User Story 3 - Catalog habit performance (Priority: P2)

Anyone sees, for each Published catalog habit, the Consistency Band of the mean community consistency of the
participants who have goals on it, with the number of contributors, or "Insufficient community data" when fewer
than five participants contribute. The same figure shows on the habit's own catalog page.

**Why this priority**: SPEC §7.3. It is a secondary view of the same consent and builds on the bands' window and
counting rules, so it comes after User Story 2.

**Independent Test**: Create participants with goals on one catalog habit at a fixed read time, read the habit's
performance with four and with five contributors, and check the band, the count and the insufficient form.

**Acceptance Scenarios** (catalog habit "Yoga"; each participant named below is in a band and has one daily goal
on "Yoga" started 18 November with 10 counted results, unless a scenario says otherwise):

1. **Given** five participants with Yoga results of 10, 10, 9, 9 and 9 Met of 10, **When** the performance of "Yoga"
   is read, **Then** it gives "90%+" and "5 contributors".
2. **Given** four such participants, **When** the performance of "Yoga" is read, **Then** it gives "Insufficient
   community data" with no band, no percentage and no exact count (shown as "fewer than 5").
3. **Given** four such participants and a fifth registered user with a Yoga goal who does not take part, **When**
   the performance is read, **Then** it still gives "Insufficient community data".
4. **Given** four such participants and a fifth participant whose results across all goals are 9 counted (in no
   band), **When** the performance is read, **Then** it gives "Insufficient community data" [D-1].
5. **Given** four such participants and a fifth one whose only Yoga results in the window are Pending, **When** the
   performance is read, **Then** it gives "Insufficient community data" (a contributor needs at least one counted
   result on the habit in the window).
6. **Given** four such participants and a fifth one whose goal is on their custom habit named "Yoga", **When** the
   performance of the catalog habit "Yoga" is read, **Then** it gives "Insufficient community data".
7. **Given** five contributors whose Yoga results are 10 of 10, 10 of 10, 10 of 10, 10 of 10 and 10 of 20 (the last
   one with a goal started 8 November), **When** the performance is read, **Then** it gives "90%+": each
   contributor counts once, with their own community consistency on the habit (100, 100, 100, 100 and 50, mean exactly 90%,
   compared without rounding) [D-1]; **Given** the last one with 9 of 20 instead (45%), **Then** the mean is 89%
   and it gives "70%+".
8. **Given** five contributors, one of them with two Yoga goals of 10 of 10 and 0 of 10, **When** the performance is
   read, **Then** that contributor's community consistency on "Yoga" is 10 of 20 (both goals taken together) [D-1].
9. **Given** "Yoga" with five contributors, **When** one of them turns participation off, **Then** the next read
   gives "Insufficient community data".
10. **Given** a catalog habit that an administrator has unpublished, **When** its performance is read, **Then** it
    gives "This catalog habit does not exist.", and the list of catalog habit performance leaves it out; the goals
    on it still count in their owners' bands [D-2].
11. **Given** "Yoga" with five contributors, "Pilates" with two and "Rowing" with none, all Published, **When** the
    list of catalog habit performance is read, **Then** it holds "Pilates" and "Rowing", each with "Insufficient
    community data" and nothing else, and "Yoga" with its band and "5 contributors", in that relative (name) order:
    the entries of "Pilates" and "Rowing" are the same, so the list does not tell 2 contributors from none [D-7].
12. *(page)* **Given** anyone on the catalog page of a Published habit (`/catalog/{id}`), **Then** the card
    "Community · last 30 days" shows "{band} band · {n} contributors" or "Insufficient community data", with the
    sentence "Combined results of people who opted in and have goals on this habit. Shown only with 5 or more
    contributors.".

---

### User Story 4 - Community views for everyone (Priority: P2)

Anonymous visitors, registered users and administrators all reach the Community page from the top navigation.
The visitor Home shows a summary of the bands with their participant counts and a link to the full page. The
Community page tells each audience where they stand: a participant sees their name and band, a registered user who
does not take part is invited to, and a visitor is invited to register.

**Why this priority**: SPEC §7.1 makes community views accessible to anonymous visitors, and the visitor Home is a
reviewer's first page. The figures themselves come from User Stories 2 and 3.

**Independent Test**: Read the band summary and the bands as an anonymous visitor, a registered user and an
administrator and compare; then open the pages in each audience.

**Acceptance Scenarios**:

1. **Given** participants in several bands, **When** the bands and the band summary are read by an anonymous
   visitor, a registered user and an administrator, **Then** all three get the same names, bands and counts.
2. **Given** the participants of User Story 2 scenario 3 and no one else in the database, **When** the band summary
   is read, **Then** it gives 90%+: 1 participant, 70%+: 2 participants, 50%+: 2 participants, Below 50%: 2
   participants (only participants in a band are counted). *(reset database, with no demo task run)*
3. *(page)* **Given** any audience, **Then** the TopNav and MobileNav show "Community" (`/community`), marked as the
   current page on the Community page.
4. *(page)* **Given** the Community page, **Then** it shows "Community" with "Last 30 days · only people who opted
   in", the Notice for the audience, the bands with their names ("+ N more" for long bands), "How bands work", and
   the catalog habit performance table.
5. *(page)* **Given** a participant in a band, **Then** the Notice reads "You take part as {name} · your band now:
   {band}" with "Change in Profile"; a participant in no band: "You take part as {name} · not in a band yet: you
   need at least 10 finalized results in the last 30 days." with "Change in Profile"; a registered user who does
   not take part: "You do not take part." with "Take part" (→ `/profile?tab=community`); an anonymous visitor:
   "Register and opt in to appear here." with "Register"; an administrator sees no Notice.
6. *(page)* **Given** the visitor Home, **Then** its last section "Community" shows the four bands with "{n}
   participants" each, "Open Consistency Bands →" (→ `/community`), and "Last 30 days · people who opted in · names
   listed alphabetically, never ranked.".

---

### User Story 5 - Privacy of community data (Priority: P1)

Whatever a community view shows comes only from people who opted in, and only as public display names, bands,
catalog habit bands and contributor counts. No use case of this slice gives anyone, administrators included,
another account's participation [D-8], and no view reveals an email, an account name, a goal, a record, a note, a custom habit or a
participant's percentage.

**Why this priority**: constitution III and SPEC §7.1. The views are public, so a leak reaches anyone.

**Independent Test**: Seed a participant with private data that has recognisable values, read every community view
in every audience, and check that none of the values appears; try every participation use case in the wrong role.

**Acceptance Scenarios**:

1. **Given** a participant with the email "privacy-check@example.com", the account name "Hidden Name", a goal
   named "Secret goal", a note "secret note", a custom habit "Secret habit" and a recorded amount of 777, **When**
   the bands, the band summary and the catalog habit performance are read, **Then** none of these values appears
   in any of them; the participant appears only by public display name and band.
2. **Given** any participant, **When** the community views are read, **Then** they carry no percentage, count of
   results or streak of any one participant.
3. **Given** a catalog habit with 1 to 4 contributors, **When** its performance is read, **Then** neither the
   aggregate, its band nor the exact number of contributors is given.
4. **Given** an administrator, **When** they read or change participation, **Then** they are refused with
   "Community comparison is for registered users."; no use case of this slice takes another account's identifier
   for participation, for any role. Whether the Admin Accounts page of slice 11 shows public display names and
   community states is decided in that slice [D-8].
5. **Given** a registered user, **When** they read participation, **Then** they get only their own.
6. **Given** a participant who turns participation off, **When** any community view is read next, **Then** they
   are absent from bands, band counts and catalog habit contributors.

---

### User Story 6 - Demo community (Priority: P2)

A reviewer opens the hosted demo and sees filled Consistency Bands, catalog habits with performance and catalog
habits with "Insufficient community data", without waiting for time to pass and without any real person's data.

**Why this priority**: constitution VI and SPEC §10. The slice cannot be demonstrated without it.

**Independent Test**: Run the demo task on a reset database at a fixed run time and read the community views at
that time.

**Acceptance Scenarios** [D-4] *(reset database)*:

1. **Given** a reset database with demo loading, demo history loading, demo report loading, demo pause loading and
   demo goal-change loading run, **When** demo community loading runs with a valid demo password on run date R,
   **Then** its results are "created", "demo goals added" and "demo records added" for each of
   `demo8@example.com` to `demo15@example.com`. They name no goal, habit, record, band or public display name.
2. **Given** that run, **When** the bands and the band summary are read at the run time, **Then** they are as
   FR-031 gives them: "90%+" lists "Demo Ada", "Demo Ben"; "70%+" lists "Demo Cleo", "Demo Dan"; "50%+" lists
   "Demo Eva"; "Below 50%" lists "Demo Finn"; the counts are 2, 2, 1 and 1. "Demo Gia" is in no band, and nothing of
   `demo15@example.com` or of `demo1@example.com` to `demo7@example.com` appears.
3. **Given** that run, **When** the catalog habit performance is read at the run time, **Then** "Yoga" gives
   "90%+" and "5 contributors", "Reading" gives "50%+" and "6 contributors", and "Walking" and every other
   Published seed catalog habit give "Insufficient community data".
4. **Given** that run, **When** `demo14@example.com` reads its participation, **Then** it takes part as "Demo
   Gia" and reads "Not in a band yet: you need at least 10 finalized results in the last 30 days."; **When**
   `demo15@example.com` reads its participation, **Then** it does not take part and has no public display name.
5. **Given** demo community loading has run, **When** it runs again, **Then** its result is "already exists" for
   each of `demo8@example.com` to `demo15@example.com`, and nothing of those accounts is read or changed.
6. **Given** no demo password, or one that fails the password rule, **When** demo community loading runs,
   **Then** its result is "no demo password configured" or "demo password does not meet the password rule", and
   it creates nothing.
7. **Given** the earlier demo tasks, **When** they run, **Then** their results and data are unchanged by this slice,
   and `demo1@example.com` to `demo7@example.com` do not take part (FR-030).
8. **Given** a reset database with the earlier demo tasks run, and a registered user who takes part as
   "demo ada", **When** demo community loading runs with a valid demo password, **Then** its result for
   `demo8@example.com` is "public display name already taken" and that account does not exist afterwards, while
   `demo9@example.com` to `demo15@example.com` are "created" (names compared as in FR-002 step 6).

---

### Edge Cases

- **No participant at all**: every band is empty ("No one in this band yet." on the page), the band summary gives
  "0 participants" for each band, and every Published catalog habit shows "Insufficient community data", in the
  list and on its own page.
- **Exactly 10 counted results** qualify; 9 do not. Exactly 90%, 70% and 50% belong to the higher band. No
  rounding is applied before comparing with a limit (17 of 19 is below 90%).
- **Pending results**, and results that are Upcoming or Due, are never counted, also when their records already
  reach the target; the last two days before the read are usually Pending.
- **Excused and Paused** results are never counted (slice 7); a participant whose only results in the window are
  Paused is in no band.
- **Results that belong to no attempt** (the ending date of an attempt and later, the dates between attempts) are
  never counted (ADR 0025).
- **Several attempts of one goal** within the window: the results of each attempt count in its own date [D-3].
- **A settings change within the window**: each result is judged by the settings version of its date, as in the
  goal's own report (ADR 0025).
- **Goals in different time zones**: each result is placed in the window by its date on its own goal's timeline;
  a per-week period counts by its Sunday [D-3].
- **A catalog habit unpublished later**: it leaves the performance list and its page gives "not found", but the
  goals on it are still goals on a catalog habit for the bands [D-2]. Published again, it shows again, computed on
  read.
- **A participant without any goal**: takes part, but is in no band and contributes nowhere.
- **Two accounts saving the same public display name at the same moment**: exactly one of them gets it, the other
  gets "This public display name is already taken." (HP-010).
- **Public display name equal to another account's private account name or email**: allowed unless it contains
  "@" or is taken as a public display name; nothing links the two.
- **Joining again** after turning participation off: the participant appears with the results of the last 30 days,
  including those dated while they did not take part [D-6].
- **Deactivated accounts** do not exist yet (slice 11, which lands second and covers suspending their
  participation, roadmap slice note 11).

## Requirements *(mandatory)*

### Functional Requirements (application behaviour, on the AC surface)

**Terms used below**

- *Participant*: a registered user who takes part in community comparison at the read time.
- *Counted result of a participant*: a result of one of the participant's goals that is final at the read time,
  neither Excused nor Paused, belongs to an attempt, lies in the window (FR-006) and is on a goal that counts for
  community figures (FR-013).
- *Qualified participant*: a participant with at least 10 counted results.
- *Community consistency*: Met counted results over all counted results, either of a participant (all their counted
  results) or of a contributor on one catalog habit (their counted results on goals based on it). It is a community
  figure only, never shown as a percentage, and not the personal consistency of one goal (SPEC §6, slice 6).
- *Band limits*: "90%+" from 90% to 100%; "70%+" from 70% to below 90%; "50%+" from 50% to below 70%; "Below 50%"
  below 50%. The value compared is a participant's community consistency, or for a catalog habit the mean of its
  contributors' community consistencies (FR-014). Both are compared exactly, as fractions, without rounding
  (17 of 19 is below 90%; a mean of exactly 90% is "90%+").
- *Band summary*: the number of qualified participants in each band (FR-010).

**Taking part**

- **FR-001**: A registered user MUST be able to read their own participation: whether they take part, their public
  display name if they have one, and, while they take part, either their band now or "Not in a band yet: you need
  at least 10 finalized results in the last 30 days.". A new account does not take part and has no name.
- **FR-002**: A registered user MUST be able to save their participation, with "taking part" on or off and a public
  display name. The checks, in order, stopping at the first that fails, with nothing changed on a refusal:
  1. no one signed in: "You are not signed in.";
  2. an administrator: "Community comparison is for registered users.";
  3. when "taking part" is on: the name, trimmed, is empty: "Enter a public display name.";
  4. the trimmed name has more than 30 characters: "The public display name can have at most 30 characters.";
  5. the trimmed name contains "@": "The public display name cannot contain @.";
  6. another account holds the same name: "This public display name is already taken.". Names are compared after
     trimming, ordinally and ignoring case, culture-invariant, as catalog habit names are (slice 2 FR-004);
     characters are counted as for the account name (slice 4).
  When "taking part" is off, checks 3 to 6 are skipped, any name given is ignored and the stored name is kept. On
  success the outcome is "You take part in community comparison." (on) or
  "You no longer take part. Your private history stays." (off).
- **FR-003**: Turning participation off MUST keep the account's public display name, still reserved for it [D-5],
  and MUST NOT change any goal, record, note, excusal, pause or attempt. Only an account's current name is
  reserved: changing the name frees the old one.
- **FR-004**: A change of participation or name MUST show in every community view on the next read
  (constitution III).
- **FR-005**: An administrator MUST NOT be able to read or change participation through the use cases of FR-001
  and FR-002, and no use case of this slice MUST take another account's identifier to read or change its
  participation. Whether administrators see public display names and community states on the Admin Accounts page
  is decided by slice 11, which builds that page [D-8].

**Consistency Bands**

- **FR-006**: The window MUST be the 30 dates before the goal's current date at the read time (the current date
  not included), each result placed by its own date on its goal's timeline; a per-week period by its Sunday.
  Results of every attempt in the window count, the attempts of ended goals included [D-3], also those dated
  before the participant's latest opt-in [D-6].
- **FR-007**: A participant's community consistency MUST be computed over all their counted results together (Met
  over all counted), not as an average of goals.
- **FR-008**: The bands MUST list each qualified participant once, in the band of their community consistency by
  the band limits, under their public display name. A participant who is not qualified, and a registered user who does not
  take part, MUST NOT appear.
- **FR-009**: Within a band, names MUST be in alphabetical order, ignoring case. The bands MUST carry no rank,
  position, percentage, result count or streak of any participant.
- **FR-010**: The band summary MUST give, for each of the four bands in the order 90%+, 70%+, 50%+, Below 50%, the
  number of qualified participants in it.
- **FR-011**: The bands, the band summary and the catalog habit performance MUST be readable by anonymous
  visitors, registered users and administrators alike, with the same content.

**Catalog habit performance**

- **FR-012**: The catalog habit performance list MUST hold every Published catalog habit once, in name order
  (slice 2 FR-004's comparison), whatever its number of contributors, so that a habit with none and a habit with 1
  to 4 give the same entry [D-7]. The performance of one catalog habit MUST be readable by its identifier; a Draft,
  an Unpublished or an unknown habit gives "This catalog habit does not exist.".
- **FR-013**: Only goals based on catalog habits MUST count for community figures, in the bands and in catalog
  habit performance alike; goals on custom habits never count. A goal counts for catalog habit performance under
  its own catalog habit [D-2].
- **FR-014**: A contributor to a catalog habit MUST be a qualified participant with at least one counted result on
  goals based on that habit. Each contributor's community consistency on the habit is taken over all their counted
  results on goals based on it together; the habit's aggregate is the mean of its contributors' community
  consistencies, so each contributor weighs the same, and its band follows the band limits, compared exactly [D-1].
- **FR-015**: A catalog habit with at least 5 contributors MUST show its band and its number of contributors. With
  fewer than 5, it MUST show "Insufficient community data" and MUST NOT give the aggregate, its band or the exact
  number of contributors in any form (constitution III). No read gives a below-minimum value. What remains is
  comparing two reads over time: the exact counts SPEC §7.3 requires above the minimum can be set against names
  joining or leaving the bands. That follows from SPEC §7.3 itself, which takes precedence over the constitution
  (Governance), so it is recorded as a SPEC-and-constitution tension in the D-7 record and raised with the owner
  there, not treated as a design choice of this slice.

**Privacy**

- **FR-016**: Every community view MUST be built only from public display names, band membership, catalog habit
  aggregates as bands, and contributor counts. No email, account name, goal name, target, record, amount, note,
  excusal or pause reason, ending note or custom habit name MUST appear in any of them.
- **FR-017**: Consent, qualification and the 5-contributor minimum MUST be applied by the application, below the
  pages, so that no use case returns a value of a non-participant, an unqualified participant or a habit below the
  minimum (constitution III).

**Earlier use cases**

- **FR-018**: Every earlier use case MUST behave as before. Goals, records, reports and the Profile's other tabs do
  not depend on participation.

**Demonstration data** [D-4] ([ADR 0029](../../docs/adr/0029-demo-community-loading.md))

- **FR-030**: Demo loading, demo history loading, demo report loading, demo pause loading and demo goal-change
  loading MUST stay exactly as slices 1 to 8 specify them, so that F001, F004, F005, F007, F008 and F009 stay locked
  and unchanged; `demo1@example.com` to `demo7@example.com` do not take part.
- **FR-031**: *Demo community loading* is a new operator capability that runs after demo goal-change loading. It
  MUST take the demo password as demo loading does ("no demo password configured", "demo password does not meet
  the password rule", creating nothing in both cases). With a valid password it creates, one by one,
  `demo8@example.com` to `demo15@example.com`, registered users with the demo password (result "created" for
  each). An existing account of one of those emails is left unchanged (result "already exists", ignoring case;
  none of its private data is read or changed, ADR 0013), and the others are still created. Each new account has no
  account name and no custom habits, and uses the installation's default time zone. It gets, as a whole with the
  account, its participation and the goals and records below. "R − k" is the date k days before the run date R.
  Every goal is a Build yes/no goal on all seven days with start date R − 30 (unless given otherwise), one attempt
  and no excusal or pause; "Yes on the first n dates" means a "Yes" record on each date from R − 30 to R − 31 + n
  and no record on the others. Each goal is left out when its catalog habit is not Published (looked up by name,
  ignoring case). Accounts, participation, goals and records are stored directly as facts: the limits on users
  (a start date in the past, FR-002's checks) apply to users, not to this task; the names below meet FR-002 anyway.
  When another account already holds one of the public display names (compared as in FR-002 step 6), that demo
  account is not created at all (result "public display name already taken" for its email; nothing of it is
  stored, ADR 0013), and the others are still created; the figures below then do not hold, which happens only on
  an installation that was not reset.

  | Account | Takes part as | Goals: catalog habit, Yes on the first n dates |
  |---|---|---|
  | `demo8@example.com` | "Demo Ada" | Yoga 28; Reading 28 |
  | `demo9@example.com` | "Demo Ben" | Yoga 27; Reading 25 |
  | `demo10@example.com` | "Demo Cleo" | Yoga 25; Reading 19 |
  | `demo11@example.com` | "Demo Dan" | Yoga 26; Reading 20; Walking 14 |
  | `demo12@example.com` | "Demo Eva" | Yoga 27; Reading 7 |
  | `demo13@example.com` | "Demo Finn" | Reading 10; Walking 10 |
  | `demo14@example.com` | "Demo Gia" | Reading, start date R − 10, "Yes" on each date from R − 10 to R − 3 |
  | `demo15@example.com` | does not take part, no public display name | Yoga 28; Walking 28 |

  Its results for a created account are "created", "demo goals added" and "demo records added", also when some or
  all goals are left out. They name the demo email but never a goal, habit, record, band or public display name.
  Read at the run time, on any day (R − 30 to R − 3 are final, 28 counted results per goal started on R − 30;
  R − 2 and R − 1 are Pending; by D-1 to D-3):
  - **Bands**: "90%+": "Demo Ada" (56 of 56), "Demo Ben" (52 of 56); "70%+": "Demo Cleo" (44 of 56), "Demo Dan"
    (60 of 84); "50%+": "Demo Eva" (34 of 56); "Below 50%": "Demo Finn" (20 of 56). "Demo Gia" has 8 counted
    results and is in no band. `demo15@example.com` appears nowhere. The band summary gives 2, 2, 1 and 1.
  - **Catalog habit performance**: "Yoga": 5 contributors (Ada, Ben, Cleo, Dan, Eva; 28, 27, 25, 26 and 27 of 28,
    mean 95%), "90%+"; "Reading": 6 contributors (Ada, Ben, Cleo, Dan, Eva, Finn; 28, 25, 19, 20, 7 and 10 of 28,
    mean 64.88%), "50%+"; "Walking": 2 contributors (Dan, Finn), "Insufficient community data"; every other
    Published catalog habit: "Insufficient community data".

  The figures hold in the default time zone UTC (the hosted demo uses UTC). Public display names start with "Demo"
  so that they are visibly synthetic.

### Host, page and integration requirements (outside the AC surface)

- **HP-001**: TopNav and MobileNav MUST add "Community" (`/community`) for visitors (after "Catalog"), registered
  users (after "Catalog") and administrators (after "Catalog", before "Admin"), with `aria-current="page"` on the
  Community page (`design/components/TopNav`).
- **HP-002**: The Community page (`/community`, `design/pages/PageCommunity`) MUST show the `heading-1`
  "Community" with "Last 30 days · only people who opted in"; the Notice for the audience (US4-AS5); the card
  "Consistency Bands" with "{n} participants · names in alphabetical order", where n is the number of participants in a band (the sum of the band summary, FR-010), and the BandList, each band showing its
  first 6 names and a "+ N more" button that shows the rest (`aria-expanded`), or "No one in this band yet."; the
  card "How bands work" with the four rules of the design, the first one reading "Your band shows how many of your finalized results were met
  over the last 30 days, across your goals on catalog habits." [D-2] (see "Design changes before build"); and the
  "Catalog habit performance" DataTable (Catalog habit, Band, Contributors) with its sentence, a row per Published
  catalog habit in name order (FR-012), and "Insufficient community data" with "fewer than 5" in place of band and
  count; with no Published catalog habit, the sentence "No catalog habits yet." in place of the table.
- **HP-003**: The Profile MUST add the link tab "Community" (`/profile?tab=community`) for registered users, after
  "Account", so the tabs read Account · Community · Goal history · Custom habits. The tab holds the participation
  form of US1-AS14 (Toggle, name, Save, Cancel) and the card "What others can see" with "Your public name in one
  Consistency Band", "An anonymous share in catalog habit statistics", "Never: your goals, records, notes or custom
  habits", and "Your band now {band}", "Not in a band yet" or, while off, "You do not take part.". Cancel restores
  the saved values. An administrator's Profile stays without Tabs; `?tab=community` is ignored there.
- **HP-004**: The visitor Home MUST add its last section "Community" with the BandSummary (US4-AS6), shown also with
  no participant ("0 participants").
- **HP-005**: The catalog habit page MUST add the card "Community · last 30 days" / "Catalog habit performance"
  (US3-AS12) for every audience.
- **HP-006**: Band labels, counts ("1 participant", "{n} participants", "{n} contributors"), "Insufficient community
  data" and every other text of this slice MUST come from one shared, unit-tested text source; pages build none
  (constitution IV).
- **HP-007**: Every page of this slice MUST meet constitution IV: no status by color alone (each band is named in
  words), the Toggle and the name field labelled, refusals with `aria-invalid` and `aria-describedby`, table
  headers with `scope="col"`, focus rings on every control.
- **HP-008**: Pages MUST call only the Application use cases of FR-001 to FR-017; no page computes a band, a
  qualification or the 5-contributor minimum.
- **HP-009**: The host MUST run demo community loading at every start, after demo goal-change loading, and log its
  results as demo goal-change loading's are logged (slice 8 HP-011), with "Demo community loading: {result}" when
  the password is missing or weak. A fault in it is logged without secrets and does not stop the start. The
  deployment's success check (ADR 0015) also requires its result, and the daily scheduled refresh re-creates
  `demo8` to `demo15` with the rest of the demo data [D-4] (ADR 0029).
- **HP-010**: Integration tests against SQL Server MUST show that two accounts saving the same public display name
  at the same moment leave exactly one with it, with the database comparing names as FR-002 step 6 does; that
  participation survives sign-out and sign-in; and that the community reads return only the fields of FR-016.
- **HP-011**: Logs, exception messages and error pages MUST NOT contain notes, custom habit names or recorded
  amounts (constitution III), also for community reads.
- **HP-012**: The hosted demo's smoke check (`tools/HT.SmokeCheck`) MUST also check, as an anonymous visitor, on
  the Community page: "Demo Ada" in "90%+", "Demo Cleo" in "70%+", "Demo Eva" in "50%+" and "Demo Finn" in
  "Below 50%"; "Yoga" with "90%+" and "5 contributors", "Reading" with "50%+" and "6 contributors", and "Walking"
  with "Insufficient community data". Every data parameter of demo community loading's port gets its
  `SmokeCheckCoverage` entry, and the port is added to the coverage test's list (slice 3 "Coverage rule").

### Earlier requirements and tests this slice changes

- ADR 0008 page states that say "no Community link / tab / section / card" in slices 1, 2, 4, 6, 7 and 8 (TopNav,
  MobileNav, Profile, visitor Home, catalog habit page): replaced by HP-001 to HP-005. The UI tests that assert
  those absences change.
- Profile tab order: slice 8's Account · Goal history · Custom habits becomes Account · Community · Goal history ·
  Custom habits (HP-003); the Profile UI tests that check the tab list change.
- Startup tasks and smoke check (slice 8 HP-011, HP-012): extended by HP-009 and HP-012. The host's startup and
  smoke-check tests that compare "Demo " lines, check names, coverage counts and the coverage test's port list
  exactly change to expect demo community loading after demo goal-change loading [D-4].
- No locked acceptance criteria of F001 to F009 change: earlier use cases behave as before (FR-018) and the earlier
  demo accounts are unchanged (FR-030).

### Design changes before build

Constitution IV and ADR 0008 require `design/` to change first:

- `design/pages/PageCommunity`: a slice-9 state with the five Notice variants (in a band, in no band, not taking
  part, visitor, administrator without Notice), an empty band, "+ N more" expanded, the performance table in name
  order with every Published habit [D-7], the first "How bands work" rule changed to "Your band shows how many of
  your finalized results were met over the last 30 days, across your goals on catalog habits." [D-2], the
  performance sentence changed to "Combined results of participants with goals based on each catalog habit. Shown
  only with 5 or more contributors.", and "{n} participants" counting participants in a band.
- `design/pages/PageHabitDetail` (also below): the card's sentence changed to "Combined results of people who
  opted in and have goals on this habit. Shown only with 5 or more contributors." (constitution I: "consistency"
  names one goal's figure).
- `design/pages/PageProfile`: the Community tab in its slice-9 state, with Account · Community · Goal history ·
  Custom habits, the saved Notices, the four refusals under the name field, and the three "Your band now" forms.
- `design/pages/PageHomeVisitor`: a slice-9 state with the Community section, also with no participant.
- `design/pages/PageHabitDetail`: a slice-9 state with the community card for visitors, registered users and
  administrators, in both forms.
- `design/components/TopNav`, `MobileNav`, `BandList` and `BandSummary`: slice-9 notes.
- `design/pages.md` and `design/README.md`: the slice-9 structure of these pages.
- `design/pages/PageAdminAccounts` is not changed in this slice: its public display name and community columns are
  slice 11's decision [D-8].

### Key Entities

- **Community participation**: one registered user's consent (taking part or not) and their public display name,
  which is kept when they stop. Entered by the user; private except the name while they take part.
- **Public display name**: the name a participant is shown under in Consistency Bands; unique across accounts,
  compared ordinally ignoring case after trimming; at most 30 characters; never contains "@"; only the current name
  is reserved. Not the private account name, not the email.
- **Consistency Band membership** (derived): a qualified participant's band for a read time.
- **Catalog habit performance** (derived): for one Published catalog habit at a read time, its contributors and,
  with at least 5 of them, its band.

New terms in `CONTEXT.md` (constitution I), in the same change as the decisions: Catalog habit performance,
Community consistency, Community participant (with the qualified participant), Consistency Band, Contributor,
Counted result, Demo community loading, Public display name and Rolling 30-day window; the entries Consistency
(its boundary now names community consistency), Demo account and Demo refresh are updated.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A registered user takes part from their Profile in three actions (the Toggle, the name, "Save") and
  stops in two (the Toggle, "Save"); each change shows on the next read of every community view.
- **SC-002**: In 100% of the band tests, a participant is in the band the band limits give for their counted
  results, and absent with fewer than 10; the tests cover 9 and 10 counted results and each band limit at, just
  below and just above it (constitution II).
- **SC-003**: In 100% of the catalog habit tests, a habit with 4 contributors shows no aggregate, no band and no
  exact count, and a habit with 5 shows both its band and "5 contributors".
- **SC-004**: In 100% of the privacy tests, no community view in any audience contains an email, account name,
  goal name, record, amount, note or custom habit name, and no non-participant appears (constitution III).
- **SC-005**: Every participation use case has negative tests for an administrator and an anonymous visitor, and
  none reads or changes another account's participation (constitution III).
- **SC-006**: On the hosted demo, on any day until 2027-01-31, an anonymous visitor sees at least one name in every
  band, at least two catalog habits with a band and contributor count, and at least one with "Insufficient community
  data", without signing in and without waiting for time to pass. The acceptance tests of FR-031 prove all the
  figures at a fixed run time, and the smoke check confirms one name per band and the three habits of HP-012.
- **SC-007**: The Community page, with the demo data, opens within 2 seconds on the hosted demo.
- **SC-008**: Every page of this slice passes the accessibility rules of constitution IV (HP-007).

## Decisions due before acceptance criteria

The roadmap places two product decisions in this slice (SPEC §11.5, §11.6). This spec adds D-3 to D-8. The owner
answered D-1 to D-3 on 2026-11-28 (see `## Clarifications`); they reject real alternatives, so they are recorded in
[ADR 0028](../../docs/adr/0028-community-figures.md). The owner
confirmed the author's defaults for D-4 to D-6 and answered D-7 in `/speckit-clarify` on 2026-11-28; D-4 is
recorded in [ADR 0029](../../docs/adr/0029-demo-community-loading.md), and D-6 and D-7 are added to ADR 0028. D-7
was answered again by the owner after critic pass 1 showed a leak, and D-8 was raised as a deferral to slice 11.

- **Product rows of the roadmap**:
  - **D-1** (FR-014, US3-AS4, AS7, AS8; SPEC §11.5): how Catalog Habit Performance is aggregated, and who counts as
    a contributor. Decided: each contributor weighs the same (the mean of the contributors' community consistencies on the
    habit, each over all their goals on it); a contributor is a qualified participant with at least one counted
    result on the habit. Rejected: pooling every result (a contributor with 20 results weighs twice one with 10);
    counting every participant with one counted result on the habit (figures from people with a single result).
    Accepted cost: a contributor with 10 results moves the band as much as one with 30.
  - **D-2** (FR-013, US2-AS8, US3-AS6, AS10; SPEC §11.6): whether community contributions are limited to goals
    based on catalog habits. Decided: yes, for the bands and for catalog habit performance. Rejected: bands from
    all goals, custom ones included (custom-habit activity would shape a public figure). Accepted cost: a
    participant who tracks only custom habits is never in a band.
- **Decisions of this spec**:
  - **D-3** (FR-006, US2-AS6, AS9): which final results make up the rolling 30-day window. Decided: the results
    dated in the 30 days before each goal's current date, a per-week period by its Sunday, ended attempts included.
    Rejected: leaving out ended goals at the read (ending a poor goal would lift the band at once); results that
    became final in the last 30 days (a window about two days behind the dates, harder to explain). Accepted cost:
    an ended goal's results stay in the band until they leave the window.
  - **D-4** (FR-030, FR-031, HP-009; constitution VI, ADR 0026): where the demo community lives. The figures of
    `demo1` to `demo7` are locked by F001, F004, F005, F007, F008 and F009, so turning their participation on would
    change locked criteria. Decided in `/speckit-clarify` on 2026-11-28: a seventh startup task, demo community
    loading, with its own synthetic accounts from `demo8@example.com` on, recorded in
    [ADR 0029](../../docs/adr/0029-demo-community-loading.md), which amends ADR 0026's list of startup tasks.
    Rejected: turning on participation for some of `demo1` to `demo7` (unlocks locked criteria); extending demo
    goal-change loading (unlocks F009).
  - **D-5** (FR-002 step 6, FR-003, US1-AS7, AS10): public display names are unique across accounts ignoring case,
    and a name stays reserved for its account after it stops taking part. Decided in `/speckit-clarify` on
    2026-11-28. Rejected: unique only among current participants (joining again can fail with "already taken");
    names not unique (two "Anna K." in one band look like one person).
  - **D-6** (FR-006, US2-AS11, Edge Cases): consent covers the results of the window from before opting in, so a
    participant who joins, or joins again, appears at once with their last 30 days. Decided in `/speckit-clarify`
    on 2026-11-28. Rejected: only results dated after the latest opt-in (a new participant waits at least 12 days
    for a band); the full window only on re-joining (two rules for one consent).
  - **D-7** (FR-012, US3-AS11, HP-002): which catalog habits the performance list holds. Answered in
    `/speckit-clarify` on 2026-11-28 with "the Published habits with at least one contributor", then, after critic
    pass 1 showed the leak, answered again by the owner on 2026-11-28 (Clarifications, Session 2026-11-28 (spec
    review)): every Published habit. Rejected: habits with at least one contributor (next to the public bands it
    shows which catalog habits a named participant tracks, fully so while one participant is in a band, against
    constitution III and SPEC §7.3); only habits with 5 or more contributors (the minimum disappears from the
    list; it has the same between-reads channel below). Accepted cost: most rows read "Insufficient community
    data". **Raised with the owner, not decided here:** whatever list is chosen, the exact contributor counts SPEC
    §7.3 requires above the minimum let someone comparing two reads tie a name that leaves the bands to a habit
    whose count drops (from 5 to "Insufficient community data", or from 6 to 5). No read gives a below-minimum
    value (FR-015), but this is a tension between SPEC §7.3 and constitution III's "in any form"; SPEC takes
    precedence (constitution, Governance). The owner either accepts it as SPEC's consequence or amends SPEC §7.3
    (for example, counts in ranges); either way it does not change this slice's acceptance criteria.
  - **D-8** (FR-005, US5-AS4): whether administrators see public display names and community states. Raised by
    critic pass 1: `design/pages/PageAdminAccounts` shows them next to each email. Deferred to slice 11
    (administration), which builds that page and decides it; this slice adds no administrator use case for
    another account's participation. Recorded as a decision row in `docs/roadmap.md`.

## Assumptions

- Administrators cannot take part: they have no goals (slice 4 FR-021). They see the community views as anyone
  does.
- The bands show names only; a participant's own percentage is not shown anywhere in this slice, their own band
  only in their Profile and on the Community page.
- Alphabetical order compares names ignoring case, character by character, the same on every installation (no
  culture-dependent sorting, constitution II).
- The public display name is asked only when opting in (Profile → Community), never at registration (slice 1,
  `design/pages/PageRegister`).
- The Privacy page's "Community comparison is opt-in" card already states this slice's promises and stays
  unchanged.
- Nothing is sent by email or any other channel when someone joins, stops or changes band (SPEC §9).
- Deactivation and the suspension of a deactivated account's participation come with slice 11 (roadmap slice
  note 11: whichever of slices 9 and 11 lands second covers it). Whether the Admin Accounts page shows public
  display names and community states is that slice's decision [D-8]; the design's "—" for a non-participant would
  also have to meet D-5's kept name.
- Public display names are compared for uniqueness ordinally, ignoring case, culture-invariant, after trimming, as
  catalog habit names are (slice 2 FR-004). D-5 reserves an account's current name only, so a rename frees the old
  one (FR-003, US1-AS8). Both are author defaults with no real alternative weighed, not owner decisions.
