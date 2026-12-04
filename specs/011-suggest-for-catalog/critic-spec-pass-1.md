# Critic pass 1: spec for 011-suggest-for-catalog

**Verdict**: REVISE
**Date**: 2026-12-04
**Reviewed**: specs/011-suggest-for-catalog/spec.md; specs/011-suggest-for-catalog/checklists/requirements.md

## Notes

### MAJOR-1: Demo suggestion loading as a separate task for demo1 to demo3 contradicts ADR 0013's "one unit with the account" rule
- **Where**: spec.md FR-030 (lines 417-422); Clarifications D-5 (lines 50-53); "Decisions due" D-5 (lines 523-526); US5-AS1 to AS3 (lines 316-320); "Decisions this slice cites", ADR 0013 bullet (lines 78-80).
- **Against**: ADR 0013 Decision ("Demo loading creates a demo account's private demo data only in the run in which it creates that account (account result "created"), together with the account, as one unit"; "It has no read of private data"); CONTEXT.md line 49 (Demo account: "its private demo data ... is created only together with the account"); ADR 0026 and ADR 0029 (every later demo task created its own new accounts; ADR 0029 rejected option 2, a later task adding data to earlier demo accounts); slice 2 FR-031 (demo1 to demo3 and their custom habits are created by demo loading, startup task 3).
- **Reasoning**: FR-030 has a new task, run after the earlier tasks, add suggestions to the demo custom habits of demo1 to demo3. Those accounts and custom habits are created by a different task (demo loading). So the suggestions cannot be written "together with the account, as one unit", as ADR 0013 requires. To copy a custom habit's fields and tie the suggestion to that habit (FR-005, FR-006), the task also has to find and read the demo account's custom habits, which ADR 0013 forbids for operator capabilities. FR-030 says it follows ADR 0013 anyway. The spec also never says how a separate task called on its own knows that an account was "created in the same run". This matters because the acceptance tests call the capability directly (spec line 113) and the host restarts it every time. D-5 is recorded as a new ADR that only adds a task. Nothing records that it amends ADR 0013's rule or the CONTEXT.md "Demo account" entry. As written, FR-030 cannot be implemented without breaking a recorded decision.

### MAJOR-2: FR-030 is too vague for US5's exact-total checks and does not deliver SC-006
- **Where**: spec.md FR-030 (lines 417-422); US5 intro and AS1/AS2 (lines 306-318); "Test data" reset-database rule (lines 131-133); SC-006 (lines 498-499).
- **Against**: ADR 0005 (outcomes carry the literal text the spec gives); the spec's own reset-database rule ("they check exact totals and use the demo emails and custom-habit names exactly"); slice 2 FR-031 and slice 4 FR-040, which list every demo item and its result text ("demo custom habits added").
- **Reasoning**: FR-030 sets only minimums ("at least three waiting suggestions", "at least one "Published in catalog" and one "Not accepted""). It does not say which demo account's custom habit gets which state, the dates sent and decided (needed for "oldest first"), the reject reason, the catalog habit that each publish creates (its name and suggested starting goals), or any result text. US5-AS1 ("the queue holds exactly the waiting demo suggestions of FR-030, oldest first") and AS2 ("the result says so") therefore have no exact values to check, so `/speckit-ac-translate` would have to invent them. SC-006 and the US5 intro also promise "each suggestion state". FR-030 does not require "Accepted" (Save as draft) at all, so a correct FR-030 can still fail SC-006. No US5 scenario checks the states of the demo custom habits either, although US5's Independent Test names them.

### MAJOR-3: D-1 overturns a recorded privacy rule, but the spec does not list it as an earlier requirement it changes
- **Where**: spec.md Clarifications D-1 (lines 29-33); FR-010 (lines 369-372); US2-AS2 (lines 196-199); "Earlier requirements and tests this slice changes" (lines 454-460); Key Entities (lines 477-484).
- **Against**: slice 4 FR-028 ("The name is private account data: no use case gives it to another account, administrators included"); slice 4 US11-AS7 ("no use case gives it to user B or to an administrator") and the title of locked F004 AC-090 ("An account name is given only to its own account"); CONTEXT.md line 28 (Account name: "NOT visible to any other account, administrators included") and line 47 (Custom habit: "not visible to administrators"); constitution I (a change that sharpens a term's meaning MUST update its CONTEXT.md entry in the same change) and Decision Discipline (changing a recorded decision needs a new or superseding ADR).
- **Reasoning**: FR-010 and FR-017 give administrators the sender's account name. Through the copied fields they also see what a custom habit contains. Both contradict the slice 4 rule and the two CONTEXT.md entries above. The spec states the cost in Clarifications, but its "Earlier requirements and tests this slice changes" section lists only page and bUnit changes. It does not name slice 4 FR-028 or US11-AS7, and it does not say that the ADR will supersede that slice 4 decision. It never mentions CONTEXT.md. The AC translator reads only this spec, the constitution, SPEC.md and ADR 0003 (`.workflow/config.json` specInputs). So the contradiction with the recorded rule stays unflagged unless the spec names it.

### MAJOR-4: The term "catalog suggestion" already means a suggested starting goal (constitution I)
- **Where**: spec.md Key Entities "Catalog suggestion" (line 477); the use of "suggestion" for the new entity throughout, next to "suggested starting goals" in the same sentences (for example FR-012 lines 384-386, US3-AS1).
- **Against**: constitution I (vocabulary verbatim from SPEC §2 and CONTEXT.md; no synonyms or homonyms; a new term needs a CONTEXT.md entry in the same change); CONTEXT.md line 80 ("a suggestion is only an example to start from") and line 92 ("a suggestion keeps its catalog text"), both about suggested starting goals; slice 4 spec lines 273, 642 and 703 ("catalog suggestion text"); `design/pages/PageNewGoal.md` line 59 (the user-facing Notice "Catalog suggestion: 15 min, 5 days a week ...") and line 13 (the `suggestion` address parameter).
- **Reasoning**: The spec names its new entity "Catalog suggestion". The shipped UI, slice 4's spec and the glossary already use exactly that phrase for a suggested starting goal. The spec has no CONTEXT.md entry and no NOT-boundary for the new term, and it does not acknowledge the clash. The constitution's rationale says that in this product a wrong word is a wrong rule. Domain types, test names and AC wording drafted from this spec would mix the two concepts.

### MAJOR-5: The spec says it is self-contained, but it leaves out the suggested-starting-goal rules and texts its scenarios depend on
- **Where**: spec.md "Earlier behaviour these tests use" (lines 86-105, in particular the "Catalog habit field checks" bullet, lines 92-96); US3-AS1 (lines 241-244: the suggested starting goal "once a day"); US3-AS9 (lines 265-267: "two suggested starting goals and none marked ... the result is that check's text"); FR-012 and FR-013 (lines 384-394).
- **Against**: the spec's own claim (line 86: "so that this spec alone gives the rules and texts its acceptance tests depend on"); `.workflow/config.json` specInputs (only SPEC.md and ADR 0003); slice 2 FR-006 ("A habit can have at most 5 suggested starting goals.", "Mark one suggested starting goal for the card."), FR-007 (the structured fields, the per-goal refusal texts and the refusal's position value) and FR-017 (the text rules that produce "once a day").
- **Reasoning**: The restated block reduces the suggested-starting-goal checks to "the suggested starting goal checks" and gives none of their texts. It omits the fields a suggested starting goal consists of, the position a refusal carries, and the text rules. Yet US3-AS9 expects the text for "none marked", and US3-AS1 names a suggested starting goal only by its rendered text "once a day". Slice 2's spec is not among the AC inputs, so the translator would have to guess these texts and fields or leave the scenarios untestable.

### MINOR-1: FR-021 says "only to its owner", which contradicts FR-010 and FR-017
- **Where**: spec.md FR-021 (lines 410-411).
- **Against**: FR-010 and FR-017 (administrators get the message, the decision and the reason); US2-AS9.
- **Reasoning**: The first clause ("MUST be returned only to its owner") forbids what FR-010 and FR-017 require for administrators. Only the second clause narrows it to other users and visitors. A test written from the first clause would assert that administrators get no message or reason.

### MINOR-2: FR-012 gives Reject catalog habit fields and suggested starting goals
- **Where**: spec.md FR-012 (lines 384-391); FR-016 (4) (line 403).
- **Against**: FR-012's Reject bullet ("creates no catalog habit"); FR-016, which checks only the reason length for Reject.
- **Reasoning**: "each with catalog habit fields ... plus 0 to 5 suggested starting goals" applies to all three ways, Reject included. The spec does not say whether Reject takes or checks those fields. That leaves Reject's input and check order open.

### MINOR-3: The checklist notes are stale and contradict the spec
- **Where**: checklists/requirements.md lines 34-35 and line 39.
- **Against**: spec.md Clarifications "Session 2026-12-04 (clarify)" (lines 43-59) and "Decisions due" (lines 503-505: D-1 and D-4 in one ADR, D-5 in its own).
- **Reasoning**: The checklist still calls D-4 to D-7 "the author's defaults, to confirm in /speckit-clarify", while the spec records them as owner answers. It says only D-1 needs an ADR, while the spec plans two ADRs (D-1 with D-4, and D-5). Its ticked items "Requirements are testable and unambiguous" and "Feature meets measurable outcomes" also conflict with MAJOR-2.

### MINOR-4: The ADRs are scheduled "before /speckit-plan", but the roadmap needs them before /speckit-ac-translate
- **Where**: spec.md lines 24-26 and 504-505, D-1 (line 510).
- **Against**: docs/roadmap.md "Decisions each slice must settle" (each decision is settled before `/speckit-ac-translate`; for technical rows, "Before `/speckit-ac-translate`, add one dated line to the spec's `## Clarifications` that names the decision and links the ADR"); CLAUDE.md flow (ac-translate comes before plan).
- **Reasoning**: If the ADRs are written after ac-translate, the D-1, D-4 and D-5 links will show up as spec drift against locked criteria. That forces `confirm-spec` or an unlock, which is the situation the roadmap rule exists to avoid.

### MINOR-5: "Design changes before build" is incomplete and partly inaccurate
- **Where**: spec.md "Design changes before build" (lines 462-473); HP-001, HP-002 and HP-005 (lines 426-446).
- **Against**: constitution IV (`design/` changes first; pages follow their previews); `design/pages/PageAdminSuggestions.html` line 15 (under "Waiting for review · oldest first" the rows are dated 29 Oct, 28 Oct, 25 Oct, so newest first); `design/components/SuggestDialog.html` (the privacy text names no fields; only the `.md` lists them); `design/components/HabitCard.md` and `design/pages/PageCustomHabit.md` (no slice 10 state); no design for a reject-reason Dialog or the "Decided" history.
- **Reasoning**: The preview's queue order contradicts FR-010 and its own label, and the list does not mention it. The list also leaves out the HabitCard and PageCustomHabit slice-10 states (Tag placement, the reason under "Not accepted"), the Reject reason Dialog and the history table. The statement that SuggestDialog "names name, description, category and intent" is true of the `.md` only. HP-005 also leaves the history's place open ("Below the queue, or as its own address"), and HP-004 gives no address for the Suggestions tab.

### MINOR-6: The Profile "Custom habits" tab is not covered
- **Where**: spec.md HP-001 (lines 426-430), which names only `/custom-habits` and `/custom-habits/{id}`.
- **Against**: `design/pages/PageProfile.md` line 24 (the Profile Custom habits tab lists every custom habit with its Tags and "Edit"); `src/HT.Ui/Components/Pages/Profile.razor` (lists custom habits through `CustomHabitService`).
- **Reasoning**: A third page lists custom habits. The spec does not say whether it shows the suggestion state Tag or the action. ADR 0008 then gives no clear answer about what that page shows after slice 10.

### MINOR-7: The FR numbering note is incomplete, and FR-017 is out of order
- **Where**: spec.md line 118 ("FR-025 to FR-029 are not used"); FR-017 (lines 375-380), placed before FR-012 and citing FR-016.
- **Against**: the FR list itself (FR-008, FR-009, FR-018, FR-019, FR-023 and FR-024 are also unused).
- **Reasoning**: The note understates the gaps. FR-017 sits under "The queue" and refers forward to FR-016. Both are a small trap for coverage tables.

### MINOR-8: The withdrawn state is unclear: is it stored or not?
- **Where**: spec.md Key Entities (lines 477-481: the states include "withdrawn", and "a withdrawn one is kept for neither"); FR-005.
- **Against**: FR-011 and FR-017 (a withdrawn suggestion is in neither the queue nor the history).
- **Reasoning**: "withdrawn" is listed as a state, which implies a stored row. "Kept for neither" implies deletion. The spec does not say whether a withdrawn suggestion's copied private fields and message survive the deletion of the custom habit. That is a privacy-relevant retention question for data whose owner deleted it.

## Summary
5 MAJOR, 8 MINOR. The user flow (US1 to US4) is close to ready. Check orders, refusal texts and privacy negatives are mostly precise and consistent with slice 2. The demo-data requirement is the weakest part. It breaks ADR 0013's one-unit rule without saying so, is too vague for its own exact-total scenarios, and does not deliver SC-006's "each suggestion state". Two recorded vocabulary and privacy rules are overturned without being listed: the private account name, and "catalog suggestion" as an existing term. The spec also says it is self-contained but leaves out the suggested-starting-goal texts that US3 depends on. These need revising before `/speckit-ac-translate`.
