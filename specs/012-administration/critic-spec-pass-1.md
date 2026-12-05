# Critic pass 1: spec for 012-administration

**Verdict**: REVISE
**Date**: 2026-12-05
**Reviewed**: specs/012-administration/spec.md, specs/012-administration/checklists/requirements.md

## Notes

### MAJOR-1: Use cases that take another account's identifier contradict slice 1 FR-010, ADR 0005 and an existing architecture rule, and the spec does not list the change
- **Where**: spec.md FR-023 to FR-025 (lines 386-396: deactivate and reactivate act on a target account; "an unknown account identifier gives 'This account does not exist.'", US3-AS10, line 254); FR-020/FR-021 (the list returns each account's identifier); "Earlier requirements and tests this slice changes" (lines 474-488).
- **Against**: slice 1 FR-010 (specs/001-accounts-and-access/spec.md lines 489-491: "Use cases for signed-in users MUST act only on the account of the acting user they are given (constitution III); none of them takes another account's identifier"); ADR 0005 Decision ("take no other account's identifier (FR-010); they act on the acting user's own account or, in later slices, on data scoped to that owner"); tests/HT.ArchitectureTests/UseCaseParameterTests.cs lines 19-20 and 291-303 ("use cases for signed-in users take the acting user first and never an account identifier"); constitution Governance (conflicts are resolved by amending the right document, never by silent divergence) and Decision Discipline (changing a recorded decision needs a new or superseding ADR).
- **Reasoning**: Deactivating and reactivating are use cases for signed-in users (they refuse the anonymous visitor, FR-025) that take a target account's identifier. That is exactly what slice 1 FR-010 and ADR 0005 forbid, and what the architecture test enforces for every signed-in service. The spec's list of changed earlier requirements names slice 1 FR-005, FR-007 and FR-011 and slice 9 FR-005, but not slice 1 FR-010 or ADR 0005's acting-user rule. The ADRs it says it will add cover D-2 (display names), D-6 (refusing a deactivated user) and D-8 (demo task), so none of them covers this either. Slices 9 and 10 each recorded their cross-owner exception by name in an ADR and in UseCaseParameterTests (ADR 0030, ADR 0031). Without a recorded exception, planning has to break a recorded decision silently or cannot build FR-023 to FR-025.

### MAJOR-2: Administrators seeing other accounts' emails settles a question slice 1 deferred to this slice, and the spec neither records the decision nor lists the requirements it changes
- **Where**: spec.md FR-010 and FR-021 (lines 353-356, 375-381: every feedback item gives its sender email; every listed account gives its email); US1-AS1, US3-AS11; D-2's accepted cost (lines 36-38, 539-543), which already assumes emails are visible; "Earlier requirements and tests this slice changes" (lines 474-488).
- **Against**: slice 1 Assumptions (specs/001-accounts-and-access/spec.md lines 671-672: "An account's email is not public. Whether administrators see emails is decided in slice 11, where `design/pages/PageAdminAccounts` shows them; in this slice nobody sees another account's email (FR-012)"); slice 1 FR-012 (line 494-495: "No use case for signed-in users may return another account's details, whatever the acting user's role", where details are email and role); slice 1 FR-015; constitution III second bullet (an administrator-negative test for every use case that reads private data) and Decision Discipline.
- **Reasoning**: Slice 1 explicitly hands this decision to slice 11. The spec never asks it as a decision (D-1 to D-9 cover who sends feedback, display names and community state, which accounts, and so on) and never states it as decided. Instead it takes the email for granted in FR-010, FR-021 and in D-2's "accepted cost". Slice 1 FR-012 and FR-015 are changed in substance (an administrator use case now returns another account's email and, implicitly, its role) but are missing from the list of changed requirements, and no planned ADR covers it. The account list and feedback-review use cases also read data that slice 1 treats as non-public across all accounts, with no administrator-negative test possible. Slice 10 recorded the same kind of deviation in ADR 0031 and its Complexity Tracking. Here it is unacknowledged.

### MAJOR-3: An acceptance scenario checks a database-wide total outside a reset-database scenario, against the spec's own test-data rule
- **Where**: spec.md US2-AS9 (lines 208-209: "Given three open items, When an administrator reads the Admin Tabs, Then 'Feedback' carries the number of open items, 3"); US2-AS5 (lines 199-200: "the list holds exactly those of the current filter"); test-data paragraph (lines 132-136).
- **Against**: the spec's own rule (lines 132-136: all scenarios share one database, "lists are checked by inclusion, exclusion and relative order of the scenario's own items, never by totals"; only the *(reset database)* scenarios of User Story 5 check exact values); ADR 0003 (one shared database per run); slice 10's precedent (specs/011-suggest-for-catalog/spec.md lines 194-196: "the number of waiting suggestions (FR-010) is checked only in the reset-database scenarios").
- **Reasoning**: The Open count from FR-014 counts every open feedback item in the database. That includes items from US1, from other US2 scenarios, and FR-050's three open demo items, which stay after any reset-database scenario that ran earlier. So "3" holds only by chance, and the scenario contradicts the spec's own test-data rule. US2-AS5's "exactly those" is a closed-set check too: it holds only if no other scenario's feedback anywhere in the database contains "phone" (the design's own sample message "does nothing on my phone" would match). As written, `/speckit-ac-translate` gets a criterion it cannot turn into a deterministic test without changing its meaning.

### MAJOR-4: FR-050 leaves the demo data underspecified, while a reset-database scenario checks its exact values
- **Where**: spec.md FR-050 (lines 427-434: "`demo20` to `demo22` each with feedback relative to the run: three Open items, one per topic … and one Resolved 'Other' item … The exact texts are fixed in `acceptance.md`"); US5-AS1 (lines 311-313); the Clarifications D-8 answer (lines 61-64: "`demo20` to `demo22` with three Open and one Resolved feedback item"); SC-007; the restating rule (lines 95-96: "so that this spec alone gives the rules and texts its acceptance tests depend on").
- **Against**: lines 132-136 (the reset-database scenarios "check the exact demo values FR-050 gives"); FR-010 (each listed item gives its sender email, so the sender of each demo item is observable); slice 10 FR-030 (specs/011-suggest-for-catalog/spec.md lines 523-544), which fixes every demo account, date, state and text in the spec; CLAUDE.md "Acceptance tests" (whatever the acceptance criteria depend on belongs in `spec.md`).
- **Reasoning**: "each with feedback" can be read as four items per account (12 in total) or as four items shared among three accounts. SC-007 and the clarification point to four in total, but then the spec never says which of `demo20` to `demo22` sends which item, or who sends the Resolved one. That is observable through FR-010's sender email, and US5-AS1 checks it as an exact value. The messages and the internal note are deferred to `acceptance.md`, which contradicts the spec's own claim that it alone gives the texts the tests depend on and breaks slice 10's house style. FR-050 also says nothing about `demo20` to `demo22`'s community participation (only US5-AS3 implies it is off), their account names, or `demo19`'s public display name. The AC translator would have to invent data that a reset-database scenario then checks exactly.

### MINOR-1: The scope of the deactivated refusal (FR-031) is unclear for use cases that serve every audience, and its time condition is unclear
- **Where**: spec.md FR-031 (lines 408-410: "Every use case for signed-in users MUST refuse an acting user whose account is deactivated at the supplied time … checked right after 'You are not signed in.'"); US3-AS5; D-6.
- **Against**: existing code: `CatalogService.BrowseAsync(ActingUser, CatalogFilter, bool onlyTracked, …)` and `CatalogService.GetDetailsAsync(ActingUser, HabitId, …)` (src/HT.Application/Habits/CatalogService.cs lines 60-94, 117-131) take an acting user but serve anonymous visitors and administrators without any "You are not signed in." check (except with `onlyTracked`); FR-024 (reactivation clears the stored date, so no deactivation history exists).
- **Reasoning**: For these mixed-audience overloads, "right after 'You are not signed in.'" has no anchor. The spec doesn't say whether a deactivated acting user is refused, treated as anonymous, or still gets their own goal counts. Separately, "deactivated at the supplied time" suggests the deactivation's stored time is compared with the call's time. But FR-024 clears that time on reactivation, and nothing defines what happens when a use case runs with a supplied time earlier than the stored deactivation time. Both points need an answer before tests can be written for "every use case".

### MINOR-2: Time zones, dates and the registration month are imprecise and partly untested
- **Where**: spec.md FR-010 and FR-021 ("date" of a feedback item and of a deactivation); Key Entities (lines 503-508: "the date and time of sending", "the date and time and the reason"); HP-003 and the design's detail line ("30 Oct, 18:42"); Assumptions (lines 572-573: the registration month uses the administrator's time zone); FR-021's registration month.
- **Against**: slice 4 FR-030 / "member since" (specs/004-goals/spec.md lines 858-860: the month in the *account's own* time zone); ADR 0016 (time zones are per account); constitution II (both sides of each boundary are tested).
- **Reasoning**: FR-021 says "date" while Key Entities say "date and time". The spec doesn't say which time zone the feedback date and time and the deactivation date are shown in. The registration month is computed in the administrator's time zone, so near a month boundary it can differ from the "member since" the owner sees. That is a new rule stated only as an assumption. No acceptance scenario covers the registration month, or "none" for accounts with no recorded creation time, though FR-021 requires both.

### MINOR-3: HP-001's wording differs from the FeedbackDialog preview, and the design changes don't list it
- **Where**: spec.md HP-001 (lines 438-443: primary "Send feedback"); "Design changes before build" (lines 490-499).
- **Against**: design/components/FeedbackDialog.html (primary button "Send"; sub line "Admins read every message" under the title); constitution IV (pages follow the structure and wording of their previews; a needed change is made in `design/` first).
- **Reasoning**: HP-001 renames the primary button and leaves out the dialog's sub line. FeedbackDialog isn't in the list of design changes, so either HP-001 or the design is wrong, and an implementer would face a conflict between them.

### MINOR-4: HP-005 differs from the DeactivateDialog preview beyond the Reactivate variant the spec lists
- **Where**: spec.md HP-005 (lines 457-461: "the email line"); "Design changes before build" (line 494: only the Reactivate variant).
- **Against**: design/components/DeactivateDialog.html (sub line "anna.k@example.com · Anna K.", that is the email with the public display name; Reason placeholder "Required. Shown in the account log for admins.").
- **Reasoning**: The preview's sub line shows the public display name, which FR-021 gives only while participation is on. The placeholder promises an "account log" that no requirement of this spec creates; FR-024 even clears the reason on reactivation. Neither difference appears in the design changes.

### MINOR-5: A cited "ADR 0008 list" doesn't exist, and the existing tests and design notes that assert absence aren't listed
- **Where**: spec.md line 485 ("ADR 0008's list of absent sections: 'Feedback', 'Accounts' and 'Send feedback' become present"); the heading "Earlier requirements and tests this slice changes".
- **Against**: docs/adr/0008-partly-built-pages.md (a general rule with no list of sections); design/pages/PageAdmin.md "Slice 10 state" ("'Feedback' and 'Accounts' … are absent until slice 11") and design/components/MobileNav.md "Slice 9" ("No Send feedback yet (slice 11)"); tests that assert absence: tests/HT.UiTests/Components/Layout/FooterTests.cs:18, SiteNavTests.cs:23, Components/Suggestions/AdminTabsTests.cs:39-45, Host/ShellTests.cs:56, Host/AdminSuggestionsHostTests.cs:101.
- **Reasoning**: The cited source is wrong. The places that actually record the absence (design slice-state notes and five existing UI tests) will need to change, but the section that promises to list changed "requirements and tests" names none of them.

### MINOR-6: FR-040's "administration use case" is undefined next to ADR 0031's exception for the account name
- **Where**: spec.md FR-040 (lines 419-420: no administration use case gives "account name of another account"); SC-005 (lines 523-524).
- **Against**: ADR 0031 (the administrator's suggestion review use cases give the sender's account name); spec.md lines 75-76 and 110-111, which cite that exception.
- **Reasoning**: If the suggestion review use cases count as "administration use cases", FR-040 and SC-005 contradict ADR 0031. If they don't, the term needs a boundary. The exception is cited elsewhere in the spec, but not in FR-040 or SC-005.

### MINOR-7: FR-027 sits on the acceptance-test surface but can only be checked through the host
- **Where**: spec.md FR-027 (line 400: "Deactivating MUST invalidate every existing session of the account (HP-006)"); "What acceptance tests can reach" (lines 120-123: ending an open browser session is HP-006, outside acceptance tests).
- **Against**: ADR 0003 (acceptance tests reach only Application use cases, the Persistence entry points and Domain types).
- **Reasoning**: Sessions are a host concept (ADR 0004). An FR that only HP-006 can verify contradicts the spec's own FR/HP split and will come out of translation as "not testable through the API".

### MINOR-8: HP-008 leaves out the smoke-check and deployment-check duties that earlier demo tasks carried
- **Where**: spec.md HP-008 (lines 467-468).
- **Against**: ADR 0032 Decision "Smoke check" and "Results and checks" (every demo task's port data gets a `SmokeCheckCoverage` entry under slice 3's Coverage rule; the deployment's success check requires the task's result); slice 10 HP-009.
- **Reasoning**: The new demo task falls under the same coverage rule (CoverageTests) and deployment success check, but the spec gives no host requirement for either. The smoke check's demo sign-ins must also take `demo19`'s deactivated state into account.

### MINOR-9: The list of CONTEXT.md updates misses entries whose meaning changes
- **Where**: spec.md lines 486-488; FR-021 (a deactivated account's public display name is shown to administrators while its participation is on).
- **Against**: CONTEXT.md "Public display name" (line 83: "kept for the account when it stops taking part, but shown only while it takes part") and "Account" (line 27); constitution I (a sharpened meaning updates `CONTEXT.md` in the same change).
- **Reasoning**: FR-021 shows the name of an account whose participation is suspended (it has no community state), and shows every name to administrators next to an email. That sharpens "Public display name" and "Account" (the deactivated state), but neither entry is in the list of updates.

### MINOR-10: The shared hosted administrator can now lock other reviewers out of the demo accounts
- **Where**: spec.md Edge Cases (lines 319-333); User Story 5.
- **Against**: slice 3 (specs/003-demo-hosting/spec.md lines 248-255), which records the shared-administrator and shared-demo risks of the hosted demo (changed passwords, sign-in blocks, catalog edits until the next refresh).
- **Reasoning**: Every reviewer shares the configured administrator sign-in. With this slice, any reviewer can deactivate `demo1` to `demo22` and lock the others out until the daily refresh. That is a new and stronger version of the risks slice 3 listed, and the edge cases don't mention it.

### MINOR-11: Reactivating an administrator account returns deactivation wording
- **Where**: spec.md FR-025 (lines 391-396: the administrator-account check, "Administrator accounts cannot be deactivated.", comes before the split into deactivating and reactivating).
- **Against**: design/brand-book.md (plain, accurate text); US3-AS9 covers only deactivation.
- **Reasoning**: Because of that order, reactivating an administrator's identifier also gives "Administrator accounts cannot be deactivated.". The spec doesn't say whether this is intended, and no scenario covers it.

## Summary

4 MAJOR, 11 MINOR. The spec covers SPEC §8, ARCHITECTURE §4, roadmap slice note 11 and both roadmap decision rows, and the owner's clarifications D-1 to D-8 are recorded consistently. It isn't ready for acceptance-criteria translation or planning yet, for four reasons:

- Two earlier, recorded rules are changed without being listed or recorded: slice 1 FR-010 and ADR 0005 on account identifiers (enforced by UseCaseParameterTests), and slice 1's deferral of whether administrators see emails (FR-012, FR-015).
- US2-AS9 checks a database-wide total in a shared database, against the spec's own test-data rule.
- The demo data that a reset-database scenario checks exactly is left ambiguous, with its texts deferred to `acceptance.md`.

The checklist marks "Requirements are testable and unambiguous" and "All acceptance scenarios are defined" as passed, which MAJOR-3 and MAJOR-4 contradict.
