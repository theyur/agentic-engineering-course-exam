# Critic pass 2: spec for 010-community

**Verdict**: REVISE
**Date**: 2026-11-28
**Reviewed**: specs/010-community/spec.md, specs/010-community/checklists/requirements.md (with the CONTEXT.md, ADR 0028, ADR 0029 and docs/roadmap.md changes they rely on)

## Previous notes: resolution status
| Previous note | Status (Resolved / Partly / Unresolved) | Evidence |
|---|---|---|
| MAJOR-1 (names and habits cannot coexist in the shared database) | Resolved | spec.md "Test data" (lines 151-167): each scenario uses its own suffix on every name, creates and publishes its own catalog habits instead of the seed ones, checks only by inclusion and relative order, and US4-AS2 and US6 are marked *(reset database)*. This removes the US1/US2 name clashes and the shared "Yoga" contributor counts. New ambiguities in the suffix rule itself are in MINOR-3. |
| MAJOR-2 (FR-031 and US6 too vague) | Resolved | FR-031 (lines 580-617) now gives the accounts `demo8`-`demo15`, the display names, the goals and records, the result texts, the not-Published rule and the expected figures. US6-AS1 has the earlier demo tasks as its precondition, AS4 names `demo14` and `demo15`, AS5 gives "already exists", and AS6 covers the missing and the weak password. ADR 0029's Decision now points to the spec instead of the plan. I recomputed every figure (see Summary). |
| MAJOR-3 (D-7 list leaks which habits a named participant tracks) | Partly | Resolved in substance: FR-012, US3-AS11, HP-002, the Edge Cases and the PageCommunity design change now list every Published habit, so 0 and 1-4 contributors look the same. Two things remain. The revision is the author's and is not confirmed by the owner, yet it is encoded as the requirement and in an Accepted ADR (MAJOR-1). The rationale "reveals nothing below the minimum" is overstated (MINOR-2). |
| MAJOR-4 (FR-005 vs the Admin Accounts design) | Partly | D-8 defers the question to slice 11. FR-005, US5-AS4, "Design changes before build" (line 695) and a new roadmap decision row (docs/roadmap.md:206) record that. But the Assumptions still presume the columns will come (MINOR-5). |
| MINOR-1 ("consistency" for figures over several goals; terms missing from the glossary) | Partly | "Community consistency" and "Counted result" are now defined in spec "Terms used below" and in CONTEXT.md:42, 45, and "qualified" is in CONTEXT.md:40. But bare "consistency" is still used for figures over several goals, including the new user-facing rule text, and CONTEXT's Public display name entry lacks the new rename rule (MINOR-1). |
| MINOR-2 ("How bands work" rule contradicts D-2) | Resolved | HP-002 (lines 628-629) and "Design changes before build" (lines 686-687) change the first rule to "... across your goals on catalog habits." Its use of "consistency" goes into MINOR-1. |
| MINOR-3 (exact comparison of the habit mean) | Resolved | "Band limits" (lines 492-495), FR-014 ("compared exactly"), CONTEXT.md:36 and ADR 0028 Consequences all compare the mean exactly. |
| MINOR-4 (HP-009 smoke-check coverage and success check; SC-006) | Resolved | HP-009 now requires the success check and the log text. HP-012 adds the `SmokeCheckCoverage` entries and the port in `CoverageTests.Ports` (verified the hard-coded list at tests/HT.UiTests/SmokeChecks/CoverageTests.cs:21-22). SC-006 now claims only what HP-012 checks: one name per band (Ada, Cleo, Eva, Finn) and the three habits. A stale ADR cross-reference remains (MINOR-7). |
| MINOR-5 (name comparison and renaming) | Resolved | FR-002 step 6 now defines the comparison as ordinal, ignoring case, culture-invariant and after trimming (it matches slice 2 FR-004, specs/002-habit-catalog/spec.md:529-531). Characters are counted as in slice 4, and HP-010 requires the database to compare names the same way. FR-003 frees the old name on a rename, and US1-AS8 covers that case. The owner has not confirmed this yet (MAJOR-1). |
| MINOR-6 (US2-AS15 not checkable) | Resolved | US2-AS15 (lines 286-288) now gives "Anna K." in "70%+" with 9 of 12. Recomputed: window 2 Nov to 1 Dec; final up to 29 Nov at 2 Dec 12:00; 18-29 Nov give 12 counted results with Met on 18-26 Nov, so 75%. |
| MINOR-7 (stale checklist and spec text) | Resolved | The checklist has Iterations 3 and 4. Scenarios use the [D-n] notation throughout (the parenthesised forms remain only inside the Clarifications records). The new-terms list (lines 709-712) has Demo community loading and the updated Demo account and Demo refresh entries. |

No older note has regressed.

## Notes

### MAJOR-1: The author's revisions, not yet confirmed by the owner, are written as requirements and recorded in an ADR marked Accepted
- **Where**: spec.md Clarifications "Session 2026-11-28 (spec review)" (lines 63-80); FR-012, US3-AS11, HP-002, Edge Cases (no participant), "Design changes before build" (PageCommunity bullet); FR-002 step 6, FR-003, US1-AS8 (the rename rule, cited as "[D-5]"); "Decisions due before acceptance criteria" (lines 741-743, D-7 at 777-784); docs/adr/0028-community-figures.md Status line and the D-7 bullet under Consequences; checklists/requirements.md (every item ticked, Iteration 4 "pending the owner's confirmation").
- **Against**: Constitution, Decision Discipline ("The answer comes from the project owner (via `/speckit-clarify` or conversation) and is recorded in the spec's `## Clarifications` section"; "Changing a recorded decision requires a new or superseding ADR"). The owner's recorded answer to D-7 (Clarifications, Session 2026-11-28 (clarify), lines 57-61: "Only Published habits with at least one contributor"). D-5's owner answer (lines 48-50), which says nothing about renames. CLAUDE.md "Acceptance tests": /speckit-ac-translate comes next and locks the criteria.
- **Continues**: MAJOR-3 (recording), and new for the name rule.
- **Reasoning**: The privacy rationale for revising D-7 holds (pass 1's channel is real, and the revised list closes it). The way it is recorded does not:
  - **The owner's answer is overridden.** The owner answered D-7 with option B. The spec's FRs, US3-AS11, HP-002, the design change and ADR 0028's Consequences now all encode option A. The spec states openly that option A is "pending the owner's confirmation", and it still offers a third option ("only habits with 5 or more contributors") as "Still open to the owner". So D-7 currently has no owner answer that matches the text, and two candidate answers are open.
  - **The ADR contradicts itself.** ADR 0028's Status line says "Accepted" and names "D-6 and D-7 from Session 2026-11-28 (clarify)" as owner choices. Its own Consequences bullet says the content is the author's revision, pending confirmation.
  - **The rename rule is also unconfirmed.** "Only an account's current name is reserved: changing the name frees the old one" (FR-003) is listed in the same session as an author revision to be confirmed. Yet US1-AS8 cites it as "[D-5]", and D-5's owner answer does not cover renames.
  - **The checklist is ticked.** It ticks "Requirements are testable and unambiguous" and "Feature meets measurable outcomes" while these points are pending.

  Translating and locking US3-AS11 and US1-AS8 now would lock criteria the owner has not chosen. If the owner keeps B or picks C, the locked criteria, the design change, HP-002 and ADR 0028 all change. The spec's own heading treats these as "Decisions due before acceptance criteria", so the next step is blocked until the owner answers.

### MINOR-1: Bare "consistency" is still used for figures over several goals, now also in new user-facing text; CONTEXT's Public display name entry is not sharpened
- **Where**: spec.md:
  - US2 intro (line 236), "participants whose consistency over the last 30 days";
  - US3 intro (line 294), "combined consistency of the participants";
  - US3-AS7 (line 322), "their own consistency on the habit";
  - US3-AS8 (line 326), "that contributor's consistency on 'Yoga'";
  - D-1 (line 747), "the mean of the contributors' consistencies";
  - HP-002 (lines 628-629) and "Design changes before build" (lines 686-687), the new rule text "Your band is your consistency over the last 30 days, across your goals on catalog habits.";
  - Key Entities, "Public display name" (lines 702-704).
- **Against**: CONTEXT.md:41 Consistency, "NOT a combined figure of several goals ... a figure over several goals exists only as a community consistency". Constitution I (UI labels and spec text use the glossary verbatim; sharpening a term updates its `CONTEXT.md` entry in the same change). CONTEXT.md:81, Public display name.
- **Continues**: MINOR-1 (and the wording part of MINOR-2).
- **Reasoning**: The spec introduced "community consistency" to resolve pass 1's MINOR-1, but the scenarios and the D-1 record still say "consistency" for the per-habit and per-participant figures. The rule text this spec itself writes into the design ("your consistency ... across your goals on catalog habits") is a user-facing label for exactly the multi-goal figure that CONTEXT says Consistency is not. The PageCommunity and PageHabitDetail sentences "Combined consistency of ..." are in the same position. The Public display name entry in CONTEXT.md:81 says the name is "kept for the account when it stops taking part". It does not carry the new rule that only the current name is reserved and that a rename frees the old one (FR-003, Key Entities), nor the comparison rule. So the sharpened meaning exists only in the spec.

### MINOR-2: D-7's rationale "reveals nothing below the minimum" is overstated: the same over-time channel survives at threshold crossings
- **Where**: spec.md Clarifications (spec review), D-7 bullet ("which reveals nothing below the minimum"); D-7 record (lines 777-784); FR-015 ("in any form"); ADR 0028 Consequences (D-7 bullet).
- **Against**: Constitution III ("below-threshold results MUST not leak the hidden value in any form"); SPEC §7.1 (individual personal goals remain private); SPEC §7.3 (contributor counts are shown with published aggregates).
- **Continues**: MAJOR-3.
- **Reasoning**: The author rejected option B partly because "over time, when a name and a habit appear together" the list ties a habit to a name. The chosen list keeps a narrower form of that channel, through the exact contributor counts that SPEC §7.3 requires:
  - **Crossing the threshold.** Say "Yoga" reads "5 contributors" at one read. At the next read "Anna K." has left the bands and "Yoga" reads "Insufficient community data". An observer learns that Anna was a Yoga contributor, and that Yoga now has exactly 4 contributors. That count is a below-threshold value.
  - **Above the threshold.** A change from 6 to 5 contributors together with a name leaving the bands ties that name to the habit.

  This follows from SPEC §7.3's exact counts and no list design can remove it. The decision record and FR-015 should not present the revised list as leak-free "in any form", though. This residual differencing channel is not stated as an accepted cost anywhere, even though it is the same kind of channel used to reject the owner's choice.

### MINOR-3: The new suffix rule is ambiguous for emails, the 30/31-character boundary and the trimming scenario
- **Where**: spec.md "Test data", "Names of their own" (lines 155-159); US1-AS3 (name "  Anna K.  "), US1-AS5 (30 and 31 characters), US5-AS1 (email "privacy-check@example.com").
- **Against**: Checklist "Requirements are testable and unambiguous"; FR-002 checks 3-6 (trimming, the length limit and "@" depend on the exact saved text).
- **Continues**: new (introduced by the fix for MAJOR-1).
- **Reasoning**: The rule says each scenario "adds one suffix of its own to every name it uses", account emails included. Taken literally:
  - **US5-AS1.** Appending a suffix to "privacy-check@example.com" gives a malformed email.
  - **US1-AS5.** It pushes a 30-character name past the limit, so a scenario that expects "saved" gets "The public display name can have at most 30 characters.".
  - **US1-AS3.** It leaves open whether the suffix goes before or after the surrounding spaces of "  Anna K.  ", which decides whether the expected saved text "Anna K." (plus suffix) holds.

  The rule gives no exceptions (for example for the boundary and refusal scenarios), and it does not say where the suffix goes in an email. The translator would have to guess, and the result is criteria that are then locked.

### MINOR-4: FR-031 is silent on a display-name collision and on which user rules the task bypasses
- **Where**: spec.md FR-031 (lines 580-591, the participation and the start date R − 30).
- **Against**:
  - FR-002 step 6 and FR-003 (names unique across accounts and kept reserved); HP-010 (the database enforces uniqueness).
  - The restated slice 4 rule "A goal's start date cannot be in the past" (spec line 120-121).
  - ADR 0013 (account and data created as one unit).
  - Precedent: slice 8 FR-031, specs/009-goal-changes/spec.md:766-769 ("stored directly as the facts ... The limits ... apply to users, not to this task").
- **Continues**: new.
- **Reasoning**: The task gives each account a reserved, unique public display name ("Demo Ada" ... "Demo Gia"). It does not say what happens when another account already holds one of those names, for example a participant who chose "demo ada" on an installation that was not reset. Under D-5 and a database constraint, the save is either refused or faults. The spec defines neither a result text nor whether that account (and its data, as one unit) is still created. The spec also does not say that the user rules (a start date in the past, the FR-002 checks) do not apply to this task, as slice 8 said explicitly for its task. The plan would have to invent both.

### MINOR-5: The Assumptions and the roadmap still presume the Admin Accounts columns that D-8 leaves open
- **Where**: spec.md Assumptions, last bullet ("The Admin Accounts page's public name and community columns come with that slice too."); docs/roadmap.md:140 (`PageAdminAccounts` row: "9 (public display name and community state, if 9 lands after 11)").
- **Against**: D-8 (spec lines 785-788), US5-AS4 and FR-005 ("Whether administrators see public display names and community states ... is decided by slice 11"); docs/roadmap.md:206 (decision row "open").
- **Continues**: MAJOR-4.
- **Reasoning**: D-8 makes it an open question whether the columns appear at all. The Assumptions bullet and the roadmap's Pages row both state that they will come, which pre-empts the decision the spec defers. Also, the design those columns come from shows "—" as the public name of a non-participant (`design/pages/PageAdminAccounts.html`, "chen.w@example.com — ... Not taking part"), which conflicts with D-5's kept name. That is one more reason the Assumptions should not say the columns simply "come".

### MINOR-6: HP-002's "{n} participants" is undefined
- **Where**: spec.md HP-002 (the card "Consistency Bands" with "{n} participants · names in alphabetical order").
- **Against**: `design/pages/PageCommunity.html` ("24 participants", which equals the band members 4 + 11 + 5 + 4); FR-010 (the band summary counts qualified participants only); US4-AS2 ("only participants in a band are counted").
- **Continues**: new.
- **Reasoning**: The spec defines "participant" (anyone taking part) and "qualified participant" separately. HP-002 does not say which one n counts. The design's figure equals the sum of the bands, that is, qualified participants. Read with the spec's own definition of "participant", n would also count participants in no band. A UI test and the shared text source (HP-006) need one meaning.

### MINOR-7: ADR 0029 cites the wrong requirement for the smoke check
- **Where**: docs/adr/0029-demo-community-loading.md, Decision, "Results and checks" ("the smoke check reads the Community page as an anonymous visitor (slice 9 HP-009)").
- **Against**: spec.md HP-009 (startup, log and success check) and HP-012 (the smoke check's Community page checks and coverage).
- **Continues**: new (follows from the MINOR-4 fix, which moved the smoke check into HP-012).
- **Reasoning**: The smoke-check requirement is now HP-012. ADR 0029 still points to HP-009, which no longer mentions the Community page check.

## Summary
1 MAJOR, 7 MINOR. Previous notes: 8 Resolved, 3 Partly, 0 Unresolved.

I recomputed every figure of the rewritten material, and all of them are correct:
- **FR-031 bands.** Ada 56/56, Ben 52/56 (92.9%), Cleo 44/56 (78.6%), Dan 60/84 (71.4%), Eva 34/56 (60.7%), Finn 20/56 (35.7%). Gia has 8 counted results and is in no band, and `demo15` does not take part. The band summary is 2, 2, 1, 1.
- **FR-031 habits.** Yoga's mean is 133/140 = 95%. Reading's is 109/168 = 64.88%. Walking has 2 contributors.
- **Run date.** R − 30 to R − 3 are final at any time on R, and R − 2 and R − 1 are Pending.
- **Seed catalog.** "Yoga", "Reading" and "Walking" are Published seed habits (src/HT.Application/Operator/SeedCatalog.cs). The result texts match slice 8 and `OperatorTexts`.
- **Hosted demo drift.** HP-012's chosen names and habits still hold one and two days after a run: Ben drops to "70%+" and Dan to "50%+" after one day, but those two are not checked.
- **Scenarios.** US2-AS1 to AS15, US3-AS1, AS7 and AS8 and US4-AS2 also check out.

The test-data rules, the demo figures, the exact comparisons and the smoke-check coverage now support writing acceptance criteria. Translation is blocked because D-7's list contents and the rename rule are encoded and recorded as Accepted while they await the owner's confirmation. The remaining notes are terminology, a narrower residual leak to acknowledge, ambiguities in the new suffix rule, two gaps in FR-031, and stale or presumptive cross-references.
