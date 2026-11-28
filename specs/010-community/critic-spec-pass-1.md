# Critic pass 1: spec for 010-community

**Verdict**: REVISE
**Date**: 2026-11-28
**Reviewed**: specs/010-community/spec.md, specs/010-community/checklists/requirements.md

## Notes

### MAJOR-1: The scenarios' literal names and habits cannot coexist in the one shared acceptance database
- **Where**: spec.md "What acceptance tests can reach", test data paragraph (lines 131-134); US1-AS2, AS7-AS11; US2-AS1, AS2, AS4, AS10, AS11, AS13; US3-AS1 to AS9 and AS11; US4-AS2.
- **Against**: ADR 0003 (all scenarios share one database per run; reset rebuilds the schema only); D-5 / FR-002 step 6 (public display names unique across all accounts ignoring case and reserved for good, FR-003); slice 2 edge case (specs/002-habit-catalog/spec.md:487, catalog habit names unique ignoring case); `src/HT.Application/Operator/SeedCatalog.cs:26,30,43` ("Yoga", "Walking" and "Reading" are seed habits); FR-031 (demo participants get goals on seed catalog habits).
- **Reasoning**: The test-data paragraph says scenarios "use public display names of their own" and never check totals over the whole database. The scenarios do the opposite in two ways:
  - **Names.** "Anna K." is taken in US1-AS2 and again in US1-AS7 to AS11, US2-AS1, AS10 and AS11. US2-AS13 then needs "anna K.", which is the same name ignoring case. "Bohdan" and "Chen W." appear in both US2-AS2/AS4 and AS13. Under D-5 a name is reserved for its account even after it stops taking part, so every reuse after the first is refused with "This public display name is already taken.".
  - **Catalog habits.** Catalog habit performance is a total over the whole database for each habit. US3-AS1 to AS9 each expect an exact contributor situation on the catalog habit "Yoga": "5 contributors", or "Insufficient community data" with exactly four. US3-AS11 adds "Pilates" and "Rowing".

  "Yoga" is a seed habit, and catalog names are unique. So the US3 scenarios either all pile their participants onto one "Yoga", or they cannot create their own. A demo scenario, which runs demo community loading on seed habits, adds more contributors either way. Only US4-AS2 is marked "(Only on a reset database.)". The US3 scenarios carry no such mark, and they have no per-scenario habit rule. As written, the figures these scenarios expect cannot all be true in one run, and translating them into locked criteria would carry the conflict forward.

### MAJOR-2: FR-031 and User Story 6 are too vague to write acceptance criteria before the plan
- **Where**: spec.md FR-031 (lines 520-528); US6-AS1 to AS5 (lines 382-395); Clarifications D-4 (lines 51-56).
- **Against**:
  - CLAUDE.md "Acceptance tests": the flow is specify → clarify → ac-translate → plan, and FR-031 is on the acceptance-test surface (spec line 122).
  - ADR 0029, Decision: "The exact accounts, names, goals and records are fixed in the slice 9 plan". Results "name the demo email and a result text only", and a missing or weak password gives the same results.
  - ADR 0003: reset drops and rebuilds the schema with the migrations. The seed catalog is loaded by demo loading (specs/002-habit-catalog/spec.md:60, 445), not by a migration; no migration under `src/HT.Persistence` contains a seed habit.
  - Precedent: slice 8 FR-031 and US-AS1 (specs/009-goal-changes/spec.md:470-483, 761-775).
- **Reasoning**: FR-031 states only aggregate properties. It gives no emails beyond "from `demo8@example.com` on", and none of the accounts' roles. It gives no result texts ("created", "already exists", "no demo password configured" are all absent; only the weak-password text is given). It also has no rule for a seed habit that is not Published, which slice 8 had: "left out when its catalog habit is not Published". This leaves the following open:
  - **US6-AS2 cannot be tested.** It needs "one demo participant is in no band" and "one demo account with goals does not take part". A test can check this only by signing in as those accounts, and their emails are left to the plan, which comes after the acceptance criteria are locked.
  - **US6-AS4 has no result to check.** "Changes nothing" names no result.
  - **US6-AS5 misses a case.** It leaves out the missing-password case that ADR 0029 requires.
  - **US6-AS1 has a broken precondition.** It runs demo community loading on a bare "reset database". That database holds no Published seed catalog habits, so the task could create no goals, and the expected bands and habit figures could not appear.

  Slice 8 fixed both the earlier tasks as a precondition and every account and result in the spec. That is why its demo criteria could be locked before the plan.

### MAJOR-3: D-7's habit list reveals which catalog habits a named participant tracks
- **Where**: spec.md FR-012 (lines 487-490); D-7 (lines 673-677) and its accepted cost; US3-AS11; HP-002.
- **Against**:
  - Constitution III: "below-threshold results MUST not leak the hidden value in any form".
  - SPEC §7.1: "Individual personal goals, activity records, and journal notes remain private".
  - SPEC §7.3: "do not expose small-group performance values".
  - FR-015.
- **Reasoning**: The accepted cost is stated as "the list shows that a habit with 'Insufficient community data' has at least one contributor, though never how many". It leaves out what that bit reveals when it is combined with the public bands:
  - **With one qualified participant.** The bands show that one person's display name, and the list then names exactly the catalog habits on which that named person has counted results.
  - **Over time.** When a participant appears in or leaves the bands and a habit appears in or leaves the list at the same read, the habit is tied to that name.

  Which catalog habits a named person has goals on is part of their personal goals, and below the 5-contributor minimum it is exactly the small-group information SPEC §7.3 and constitution III protect. The rejected option ("every Published habit") does not have this channel. The spec's own compliance claims (FR-015 "in any form", FR-017) are therefore not met by FR-012. The owner decided D-7 knowing only the smaller cost, and the deviation is not raised as a constitution III exception.

### MAJOR-4: FR-005 and US5-AS4 contradict the Admin Accounts design and the spec's own assumption
- **Where**: spec.md FR-005 (lines 464-465), US5-AS4 (lines 363-365, "there is no lookup of another account's participation, for any role"), US1-AS12, Assumptions (last bullet, lines 692-694).
- **Against**:
  - `design/pages/PageAdminAccounts.md`, which has the columns "public display name (— when not taking part) … community state" for every account, next to its email. The preview shows "anna.k@example.com · Anna K. · Taking part".
  - docs/roadmap.md "Pages across slices" (`PageAdminAccounts` row: "9 (public display name and community state, if 9 lands after 11)").
  - Constitution IV (design is the source of truth) and Governance (conflicts are raised and resolved, never left to diverge).
- **Reasoning**: The spec makes participation unreadable for administrators "by any identifier, for any role", and the acceptance criteria will lock that. Yet its Assumptions say "The Admin Accounts page's public name and community columns come with that slice [11] too". The design those columns come from requires an administrator to read every account's participation and display name, and to link them to the email. Both cannot hold. Either slice 11 must unlock this slice's criteria, or the design must change. The spec raises neither as a decision, and it does not list `PageAdminAccounts` under "Design changes before build". Whether participation (and the link between email and display name) is visible to administrators is a privacy decision this slice is the first to touch.

### MINOR-1: "Consistency" is used for figures over several goals, against the CONTEXT.md boundary; new terms are missing from the glossary
- **Where**: spec.md FR-007 ("A participant's consistency"), FR-014 ("Each contributor's consistency on the habit … the mean of its contributors' consistencies"), US3-AS7/AS8, D-1; spec lines 608-609 (the list of new terms).
- **Against**: CONTEXT.md:41 Consistency, "NOT a combined figure of several goals"; constitution I (sharpening a term updates its `CONTEXT.md` entry in the same change); SPEC §6 ("Independent goals are not combined into one habit-level personal consistency score").
- **Reasoning**: The spec, ADR 0028 and the new CONTEXT.md entries (Contributor, Catalog habit performance) all call a figure over several goals "consistency". That includes a combined consistency for one habit per person, which is close to what SPEC §6 excludes, although here it is never shown. The glossary entry for Consistency still forbids that meaning. The terms "counted result", "qualified participant" and "band summary" are defined or used as domain terms in the FRs, but have no CONTEXT.md entry. The Contributor entry uses "counted result" without defining it.

### MINOR-2: HP-002 requires the design's "How bands work" rules, whose first rule contradicts D-2
- **Where**: spec.md HP-002 ("the card 'How bands work' with the four rules of the design"); "Design changes before build" (the PageCommunity bullet).
- **Against**: `design/pages/PageCommunity.html`, "Your band is your consistency over the last 30 days, across your goals."; FR-013 / D-2 (goals on custom habits never count).
- **Reasoning**: A participant with custom-habit goals would be told that their band covers "your goals", which is false under D-2. The rule text is not listed among the design changes to make before build, so implementing HP-002 as written ships a wrong rule statement.

### MINOR-3: Exact comparison is defined for a participant's share, not for the habit's mean
- **Where**: spec.md "Terms used below", Band limits ("where the percentage is Met counted results over all counted results, compared exactly"); FR-014 ("its band follows the band limits"); US3-AS7 (mean exactly 90% → "90%+").
- **Against**: Constitution II (deterministic figures; both sides of each boundary).
- **Reasoning**: The habit's aggregate is a mean of ratios, not "Met over all counted". So the definition that rules out rounding does not cover it. US3-AS7 sits exactly on the 90% limit, so the band of a habit depends on whether the mean is computed and compared exactly, which the spec does not state for this figure.

### MINOR-4: HP-009 leaves out the smoke check's coverage rule and the success check; SC-006 overstates the smoke check
- **Where**: spec.md HP-009; SC-006 ("the smoke check confirms their presence").
- **Against**:
  - specs/003-demo-hosting/contracts/smoke-check.md "Coverage rule" and `tests/HT.UiTests/SmokeChecks/CoverageTests.cs:21-22`, whose `Ports` list is hard-coded, so a new demo port is not caught unless it is added.
  - ADR 0029, "Results and checks": the deployment's success check requires its result.
  - Precedent: slice 8 HP-011 and HP-012 (specs/009-goal-changes/spec.md:874-888).
- **Reasoning**: HP-009 asks only for "at least one name in a band and at least one catalog habit with a band". It does not require `SmokeCheckCoverage` entries for demo community loading's port, or adding that port to the coverage test. It does not carry ADR 0029's success-check requirement or the log text for a missing or weak password. SC-006 promises names in every band, two habits with a band and one with "Insufficient community data", and says the smoke check confirms them. HP-009's check covers only part of that.

### MINOR-5: The name comparison is left open where the database enforces uniqueness
- **Where**: spec.md FR-002 steps 4 and 6, Key Entities "Public display name", Assumptions (alphabetical order), HP-010.
- **Against**: Constitution II (the same on every installation); HP-010 (concurrent saves leave exactly one holder, which in practice means a database constraint).
- **Reasoning**: "Ignoring case" and "30 characters" are not defined for uniqueness. The Assumptions define a culture-free comparison for ordering only. If the application's check and the database's unique constraint (its collation) fold case differently, two names can pass one and fail the other. The concurrency guarantee of HP-010 and the "already taken" refusal of US1-AS7 would then disagree. The spec also leaves open whether renaming releases the old name, which US1-AS8 touches.

### MINOR-6: US2-AS15 has no checkable expected result
- **Where**: spec.md US2-AS15.
- **Against**: Checklist "Requirements are testable and unambiguous"; the other US2 scenarios, which name a band.
- **Reasoning**: "Their band is computed from the 30 days before 2 December" names no participant, no band and no count. For example, "Anna K." of scenario 1 read at Wed 2 Dec 12:00 would have 12 counted results (18-29 Nov), 9 of them Met: 75%, so "70%+". Nothing like this is stated, so the scenario cannot be translated as written.

### MINOR-7: The checklist and some spec text are stale after clarify
- **Where**: checklists/requirements.md, Notes (lines 34-48); spec.md line 142 and lines 608-609.
- **Against**: Clarifications, Session 2026-11-28 (clarify); CONTEXT.md:47, 48, 52 (Demo account, Demo community loading, Demo refresh, changed by commit 4152860).
- **Reasoning**:
  - **Checklist.** Its notes end at "Iteration 2" and still call D-4 to D-6 author defaults "to confirm in `/speckit-clarify`". It never mentions D-7 or the clarify answers, yet every item is ticked.
  - **Line 142.** It says scenarios name their decision as "[D-1], [D-2], [D-3]", while scenarios also cite "(D-5)", "(D-6)" and "(D-7)" in a different notation.
  - **Lines 608-609.** The list of new CONTEXT.md terms omits "Demo community loading" and the changed Demo account and Demo refresh entries.

## Summary
4 MAJOR, 7 MINOR. The spec is thorough on the band and aggregate arithmetic, and all the scenario figures I checked are correct: the dates, final and Pending days, 17 of 19, 22 of 29, the means of US3-AS1 and AS7, and the ended-attempt cases. The citations of slices 2, 4, 5, 7 and 8 and of ADRs 0024, 0025 and 0028 also match their sources. It is not ready for `/speckit-ac-translate`, for four reasons:
- The acceptance scenarios reuse display names and the seed habit "Yoga" in a way that the uniqueness rules and the shared acceptance database make impossible.
- The demo community requirement leaves the accounts, result texts and preconditions to the plan, although its criteria must be written first.
- D-7's list of habits with contributors leaks which catalog habits a named participant tracks, which the decision record does not acknowledge.
- FR-005's "no role reads participation" collides with the Admin Accounts design and with the spec's own assumption about slice 11.
