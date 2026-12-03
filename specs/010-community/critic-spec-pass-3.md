# Critic pass 3: spec for 010-community

**Verdict**: APPROVE
**Date**: 2026-11-28
**Reviewed**: specs/010-community/spec.md, specs/010-community/checklists/requirements.md (with the CONTEXT.md, ADR 0028, ADR 0029 and docs/roadmap.md changes they rely on)

## Previous notes: resolution status
| Previous note | Status (Resolved / Partly / Unresolved) | Evidence |
|---|---|---|
| MAJOR-1 (unconfirmed revisions written as requirements and recorded as Accepted) | Partly | Resolved in substance. Clarifications "Session 2026-11-28 (spec review)" (spec.md:67-73) now records the owner's renewed D-7 answer (every Published habit, given in conversation after pass 2) and marks the clarify answer as replaced (line 61). ADR 0028's Status line names D-7 "as the owner answered it again in Session 2026-11-28 (spec review)". The name comparison and the rename rule are now author defaults (spec.md:78-81, Assumptions 827-829). Neither is a SPEC §11 or ARCHITECTURE §9 item, so the constitution's owner-answer rule (Decision Discipline, lines 136-140) does not require the owner to answer them. The D-7 record (795-804) and checklist Iteration 5 match. One stale sentence remains: the "Decisions due" intro still says D-7 is "pending the owner's confirmation" (MINOR-1). |
| MINOR-1 (bare "consistency" for figures over several goals; CONTEXT's Public display name entry) | Partly | Every spec location pass 2 cited now says "community consistency": the US2 intro (242), the US3 intro (300), US3-AS7 (328), AS8 (332) and D-1 (765). The HP-002 and design rule text is now "Your band shows how many of your finalized results were met ..." (641-642, 699-700). The design sentences say "Combined results" (701-705). CONTEXT.md:81 has the comparison and the rename rule. The bare term remains in ADR 0028's Decision, in CONTEXT's own Consistency entry and in the roadmap's SPEC §11.5 row (MINOR-5). |
| MINOR-2 (D-7 rationale overstated; residual channel) | Partly | FR-015 (563-567), the D-7 record (801-804) and ADR 0028's Consequences now state the between-reads channel as an accepted cost. The Clarifications record still calls the rejected 5-or-more option "leak-free". The accepted cost and the narrowed reading of constitution III are not part of the owner's recorded answer (MINOR-3). |
| MINOR-3 (suffix rule ambiguous for emails, 30/31 boundary, trimming) | Resolved | "Test data" (156-165): the suffix goes at the end of the local part of an email, and US1-AS3 to AS6 use a scenario-unique name of the given shape instead of a suffix, with the spaces kept outside. A separate gap with User Story 6 is in MINOR-2. |
| MINOR-4 (FR-031 silent on a taken display name and on bypassed user rules) | Resolved | FR-031 (599-604): facts are stored directly, the user limits do not apply, and a taken name gives "public display name already taken" with nothing of that account stored. The new result has no scenario (MINOR-4). |
| MINOR-5 (Assumptions and roadmap presume the Admin Accounts columns) | Resolved | The Assumptions (823-826) leave it to slice 11 and mention the design's "—" against D-5. docs/roadmap.md:140 now reads "— (whether it shows ... is decided in 11, raised by slice 9 D-8)". |
| MINOR-6 ("{n} participants" undefined) | Resolved | HP-002 (639) defines n as "the number of participants in a band (the sum of the band summary, FR-010)", and the PageCommunity design change (702) says the same. This matches the design's 24 = 4 + 11 + 5 + 4 (`design/pages/PageCommunity.html`:14, `PageHomeVisitor.html`:69-72). |
| MINOR-7 (ADR 0029 cites HP-009 for the smoke check) | Resolved | docs/adr/0029-demo-community-loading.md "Results and checks" now cites slice 9 HP-012. |

No pass-1 note has regressed. Pass-1 MAJOR-3 (D-7 leak) and MAJOR-4 (Admin Accounts) are now settled by the owner's answer and by the D-8 deferral.

## Notes

### MINOR-1: The "Decisions due" intro still says D-7 awaits the owner's confirmation
- **Where**: spec.md "Decisions due before acceptance criteria", intro paragraph (lines 759-761): "D-7 was revised and D-8 raised after critic pass 1, pending the owner's confirmation."
- **Against**: spec.md Clarifications, Session 2026-11-28 (spec review) (lines 67-73: "A (owner, in conversation, 2026-11-28, after critic pass 2): every Published catalog habit"); the D-7 record (795-798, "answered again by the owner"); ADR 0028 Status line; checklist Iteration 5 ("the owner confirmed D-7").
- **Continues**: MAJOR-1 (this is the paragraph pass 2 cited at lines 741-743).
- **Reasoning**: The intro paragraph contradicts the Clarifications record and the D-7 bullet below it. A reader of the decisions section, such as the AC translator or `/speckit-plan`'s Constitution Check, would conclude that D-7 is still open. Under the constitution, a plan cannot pass while an affecting decision is open (Decision Discipline, line 141). The sentence also lumps D-8, an author deferral, in with D-7 as "pending the owner's confirmation". That leaves unclear whether the deferral itself waits on the owner.

### MINOR-2: The test-data rules do not exempt User Story 6, whose emails, names and catalog habits must be the literal seed and demo ones
- **Where**: spec.md "Test data" (lines 152-173): "Names of their own" ("The public display names, account emails and custom-habit names in a scenario stand for names that only that scenario uses"); "Catalog habits of their own" ("The catalog habits a scenario names ("Reading", "Walking", "Yoga", ...) stand for catalog habits that the scenario creates and publishes ..., never the seed habits of the same name"); "Reset database" (172-173). Against User Story 6: AS1, AS2, AS4, AS5 and AS7 name `demo8@example.com` to `demo15@example.com`, "Demo Ada" to "Demo Gia" and `demo1` to `demo7`. AS3 names "Yoga", "Reading", "Walking" and "every other Published seed catalog habit".
- **Against**: FR-031 (lines 588-627: fixed emails and display names, goals on catalog habits "looked up by name", the seed habits of src/HT.Application/Operator/SeedCatalog.cs); checklist "Requirements are testable and unambiguous"; CLAUDE.md "Acceptance tests" (/speckit-ac-translate is the next step, and the translator reports inconsistencies rather than guessing).
- **Continues**: new (a gap in the fix for pass-1 MAJOR-1 and pass-2 MINOR-3).
- **Reasoning**: The "Reset database" bullet says these scenarios start from a reset database and check exact totals. It does not lift the two rules above it, which are worded for every scenario. Read literally:
  - US6-AS1 to AS7 would get suffixed demo emails and display names, and none of them would exist after demo community loading.
  - US6-AS3's "Yoga", "Reading" and "Walking" would be scenario-created habits, which is impossible, because FR-031 puts the goals on the seed habits. That contradicts the same scenario's "every other Published seed catalog habit".

  The other reset-database scenario, US4-AS2, needs no exemption: it uses only US2-AS3's unnamed participants. User Story 6 is exactly where the literal names are the point of the check.

### MINOR-3: The D-7 record calls the rejected 5-or-more option "leak-free", and the accepted residual channel is the author's addition to the owner's answer
- **Where**: spec.md Clarifications, Session 2026-11-28 (spec review), D-7 bullet (lines 72-73: "Rejected: only habits with 5 or more contributors (leak-free and shorter, but the minimum disappears from the list)"); the D-7 record (lines 801-804: "No list design removes that residual channel within SPEC §7.3"); FR-015 (lines 563-567: "in any form within a read (constitution III) ... this residual channel is accepted (D-7)"); ADR 0028 Consequences (D-7 bullet).
- **Against**: Constitution III ("below-threshold results MUST not leak the hidden value in any form"); constitution Governance ("A conflict between any of them MUST be raised with the project owner and resolved by amending the right document"); Workflow and Quality Gates (an exception to a principle is "a justified exception" in the plan's Complexity Tracking); SPEC §7.3 (contributor counts shown with published aggregates).
- **Continues**: MINOR-2.
- **Reasoning**:
  - **"Leak-free" is wrong.** A list of only habits with 5 or more contributors has the same channel the spec accepts. When a habit drops from "5 contributors" off the list and a name leaves the bands at the same read, the name is tied to the habit and the hidden count (4) is revealed. So the Clarifications record says the rejected option is leak-free, while the D-7 record two sections later says no list design is. The record of an owner's choice should not misstate the option the owner rejected.
  - **The owner's recorded answer does not cover the accepted cost.** The answer (lines 67-73) chooses the list contents. FR-015, the D-7 record and ADR 0028 go further: they narrow constitution III's "in any form" to "within a read" and declare the between-reads channel accepted, citing D-7. Constitution III is the document that says "in any form". The constitution's routes for a conflict with it are an owner-approved amendment (Governance) or a justified exception in the plan (Workflow). The spec takes neither route: FR-015 cites "(constitution III)" as though it were met in full. `/speckit-plan`'s Constitution Check and `/speckit-analyze` (Governance: violations are CRITICAL) will have to treat this as an exception that the spec does not name as one.

### MINOR-4: FR-031's new result "public display name already taken" has no acceptance scenario
- **Where**: spec.md FR-031 (lines 601-604); User Story 6 (AS1 to AS7, lines 427-449).
- **Against**: checklist "All functional requirements have clear acceptance criteria" (ticked); "What acceptance tests can reach" (line 143: FR-031 is an operator capability that acceptance tests call directly).
- **Continues**: new (follows from the fix for pass-2 MINOR-4).
- **Reasoning**: FR-031 now has four kinds of result for an account: "created" with its two follow-up results, "already exists", the two password refusals, and the new "public display name already taken", under which nothing of that account is stored while the other accounts are still created. User Story 6 has scenarios for every kind except the new one. The result is a literal text on the AC surface. Its rule also hinges on details a scenario would pin down:
  - the name is held by "another" account, so a re-run where `demo8` holds "Demo Ada" gives "already exists", not "taken";
  - the comparison follows FR-002 step 6, so "demo ada" also blocks.

  Without a scenario, those details stay unverified by acceptance tests.

### MINOR-5: Bare "consistency" for figures over several goals remains in ADR 0028's Decision, in CONTEXT's Consistency entry and in the roadmap
- **Where**:
  - docs/adr/0028-community-figures.md, "Options" item 1 (lines 44-46) and "Decision" (lines 58-62): "Their consistency is Met over all their counted results", "Their consistency on the habit", "the mean of its contributors' consistencies";
  - CONTEXT.md:41, Consistency, NOT clause: "a band groups community participants by consistency over a rolling 30 days";
  - docs/roadmap.md:203, SPEC §11.5 row: "the mean of contributors' consistencies on the habit".
- **Against**: CONTEXT.md:41 (the same entry: "a figure over several goals exists only as a community consistency"); CONTEXT.md, Community consistency entry; constitution I (glossary terms used verbatim; sharpening a term updates the related text in the same change).
- **Continues**: MINOR-1.
- **Reasoning**: The spec itself is now consistent: every multi-goal figure is a "community consistency". But the ADR's Decision section, which later slices cite as the binding rule, defines the participant's and the contributor's figure as "consistency". ADR 0028 only adds the community-consistency name in a closing Consequences bullet. CONTEXT's Consistency entry uses the bare term for a band's figure in the same sentence that says such a figure exists only as a community consistency. The roadmap's decision row does the same. These are the documents the plan and later slices read for the term's meaning.

## Summary
0 MAJOR, 5 MINOR. Previous notes: 5 Resolved, 3 Partly, 0 Unresolved.

**What I re-verified in this pass:**
- **FR-031.** Bands: Ada 56/56, Ben 52/56, Cleo 44/56, Dan 60/84, Eva 34/56, Finn 20/56. Gia has 8 counted results; `demo15` takes no part. The band summary is 2, 2, 1, 1. Habits: Yoga 133/140 = 95% with 5 contributors; Reading 109/168 = 64.88% with 6; Walking has 2.
- **Run-date finality.** R − 30 to R − 3 are final at the run time; R − 2 and R − 1 are Pending.
- **Scenarios.** US2-AS1, AS4, AS6, AS7, AS9 and AS15, US3-AS1 and AS7, and US4-AS2.
- **Seed catalog.** Demo loading loads it before the community task (slice 2 FR-030), so User Story 6 has its habits on a reset database.

**Readiness.** The owner has now answered D-7, the author defaults are labelled as such, and the figures, the window, the exact comparisons and the smoke-check coverage are complete and correct. Nothing blocks `/speckit-ac-translate`. Before locking, these are worth cleaning up:
- the stale "pending" sentence (MINOR-1);
- the missing User Story 6 exemption from the test-data rules (MINOR-2), which the translator would otherwise report;
- how the residual channel stands against constitution III (MINOR-3);
- the untested taken-name result (MINOR-4);
- the remaining terminology in ADR 0028, CONTEXT and the roadmap (MINOR-5).
