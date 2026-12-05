# Critic pass 2: spec for 012-administration

**Verdict**: APPROVE
**Date**: 2026-12-05
**Reviewed**: specs/012-administration/spec.md, specs/012-administration/checklists/requirements.md

## Previous notes: resolution status

| Previous note | Status (Resolved / Partly / Unresolved) | Evidence |
|---|---|---|
| MAJOR-1 (target account identifier vs slice 1 FR-010, ADR 0005, UseCaseParameterTests) | Resolved | D-11 (Clarifications line 76-79, Decisions line 644-645); FR-025 lines 446-448 name the exception; "Earlier requirements" line 545-547 lists slice 1 FR-010, ADR 0005 and `UseCaseParameterTests`; "Decisions this slice cites" line 103-105 puts it in the new ADR. It still needs the owner's confirmation, which the spec says. One remaining imprecision about the exception's scope is MINOR-4. |
| MAJOR-2 (administrators see emails; slice 1 FR-012, FR-015 not listed) | Resolved | D-10 (lines 71-75, 641-643); FR-010 and FR-021 carry [D-10]; "Earlier requirements" line 545-547 lists slice 1 FR-012 and FR-015. Flagged for the owner to confirm. The derivation is sound: FeedbackDialog.html's help text says "Admins see your account email with the message", and PageAdminAccounts.html lists every row by its email. |
| MAJOR-3 (database-wide totals outside reset-database scenarios) | Resolved | US2-AS9 (count) is removed. The Open count is checked only in US5-AS4 *(reset database)* (lines 356-358), and the test-data paragraph says so (line 164-165). US2-AS5 now uses the scenario's own suffix "phone-k1" and checks inclusion and exclusion (lines 229-232). |
| MAJOR-4 (FR-050 demo data underspecified) | Resolved | FR-050 (lines 483-496) now fixes each account's role, password, name, time zone, registration time, participation, goals and habits, `demo19`'s deactivation time and reason, and each feedback item's sender, topic, message, time, state and note. US5-AS1 checks those values. |
| MINOR-1 (FR-031 scope for every-audience use cases; time condition) | Partly | FR-031 (lines 459-464) now answers both points, but the spec still states the narrower rule elsewhere, and one claim in it is wrong. Continued as MINOR-1. |
| MINOR-2 (time zones, dates, registration month untested) | Partly | FR-010, FR-021 and the Assumptions state the zones, and US3-AS15 and AS16 add boundary cases whose arithmetic checks out (NZDT UTC+13 on 2026-10-31; EET UTC+2 after 2026-10-25). But US3-AS15's "none" half cannot be reached, and the "supplied time" wording conflicts with the local date and time. Continued as MINOR-2. |
| MINOR-3 (HP-001 vs FeedbackDialog) | Resolved | HP-001 (lines 500-505) now matches design/components/FeedbackDialog.html: sub line "Admins read every message", placeholder, help text, "Send" and "Cancel". |
| MINOR-4 (HP-005 vs DeactivateDialog) | Resolved | HP-005 (lines 519-525) and "Design changes before build" (lines 570-572) now list the changed placeholder and the conditional public display name in the sub line. |
| MINOR-5 (wrong "ADR 0008 list"; tests asserting absence not listed) | Resolved | Lines 556-560 name PageAdmin.md "Slice 10 state", MobileNav.md "Slice 9" and the five UI tests. Checked: FooterTests.cs:18, SiteNavTests.cs:23, AdminTabsTests.cs:44-45, ShellTests.cs:56, AdminSuggestionsHostTests.cs:101. |
| MINOR-6 (FR-040 "administration use case" undefined vs ADR 0031) | Resolved | FR-040 (lines 473-476) is scoped to "No use case of this slice (…)" and says ADR 0031's exception is unchanged and outside these use cases. |
| MINOR-7 (FR-027 on the AC surface but only verifiable through the host) | Resolved | FR-027 is removed; HP-006 (line 526) carries it, "(formerly FR-027)"; the FR range text (line 156) says FR-023 to FR-026. |
| MINOR-8 (HP-008 lacks smoke-check and deployment-check duties) | Resolved | HP-008 (lines 532-536) adds smoke-check coverage, the deployment success check and the active-account sign-ins. A related gap in the list of changed earlier requirements is new MINOR-5. |
| MINOR-9 (CONTEXT.md updates incomplete) | Resolved | Lines 561-564 add "Account" (deactivated state) and "Public display name" (shown to administrators, also while suspended), among others. |
| MINOR-10 (shared administrator can lock reviewers out) | Resolved | New edge case, lines 378-380. |
| MINOR-11 (reactivating an administrator returns deactivation wording) | Resolved | FR-025 lines 445-446 ("This account is already active.", also for an administrator account); US3-AS9 line 281. |

No older note has regressed.

## Notes

### MINOR-1: FR-031's wider scope isn't carried through the rest of the spec, and its reason for the check order is wrong
- **Where**: FR-031 (lines 459-464); Critic revision bullet (lines 84-86); Clarifications D-6 (lines 46-48); Decisions D-6 (lines 629-630); US3-AS5 (lines 270-272); "Earlier requirements and tests this slice changes" (lines 548-550); Key Entities "Account deactivation" (lines 584-586).
- **Against**: src/HT.Application/Habits/CatalogService.cs lines 60-84 (`BrowseAsync(ActingUser, CatalogFilter, bool onlyTracked, …)` refuses an anonymous visitor with "You are not signed in." when `onlyTracked` is set); the owner's D-6 answer ("every use case for signed-in users"); the Critic revision's own claim (line 68-69) that its choices "stay within the owner's answers".
- **Continues**: MINOR-1
- **Reasoning**:
  - **Scope.** FR-031 and SC-001 now cover every use case that takes an acting user. That includes slice 4's catalog browsing and catalog details for every audience, which are not "use cases for signed-in users". D-6 (both places), US3-AS5 and the changed-requirements bullet still state the narrower rule. That bullet also lists only "Slice 1 FR-011 and every later 'use case for signed-in users'", so the changed catalog use cases (slice 4 FR-031, FR-032, cited in CatalogService's comments) are missing. The widening goes beyond the owner's answer, so "stay within the owner's answers" doesn't hold for this bullet. It is, however, among the choices flagged for the owner to confirm.
  - **Wrong reason.** FR-031 says the deactivated check comes first in those use cases "as they have no 'You are not signed in.' check". That is wrong for browsing with `onlyTracked`, which has that check.
  - **Key Entities.** "Account deactivation" says the account "cannot … use any use case". FR-031 explicitly leaves the public catalog and the community views (which take no acting user) unaffected.

### MINOR-2: Two time-related scenario details can't be translated as written
- **Where**: US3-AS15, second half (lines 300-301: "an account with no registration date gives none"); US1-AS1 (lines 189-190: "with the supplied time as its date"); "What acceptance tests can reach" (lines 158-159: "a feedback item's date and a deactivation's date are the supplied time"); FR-010 (lines 401-402: "date and time of sending in the administrator's account time zone").
- **Against**:
  - Code: every account-creating path sets the creation time. That covers `AccountService.RegisterAsync` (src/HT.Application/Accounts/AccountService.cs:68), `OperatorService.CreateAdministratorAsync` (src/HT.Application/Operator/OperatorService.cs:55) and the demo writers (`DemoAccountProfile.CreatedAt`). `Account.CreatedAt` is null only for accounts created before slice 4 (src/HT.Domain/Accounts/Account.cs:15-16).
  - Precedent: slice 4 marked the same case untestable (specs/004-goals/spec.md lines 612-613: "The second half is not testable through the API").
  - ADR 0003 limits acceptance tests to the API surface.
- **Continues**: MINOR-2
- **Reasoning**:
  - **US3-AS15.** No use case or Persistence entry point can create an account without a registration date, so the "none" half has no reachable Given. Unlike slice 4, the spec doesn't mark it as untestable through the API.
  - **US1-AS1.** FR-010 gives the sending time converted to the administrator's time zone, while US1-AS1 and line 158-159 say the item's date "is the supplied time". These agree only while the administrator's zone is UTC, which is the installation default in tests (src/HT.Application/Accounts/InstallationTimeZone.cs). No scenario checks the feedback time in a non-UTC administrator zone, though US3-AS16 does this for the deactivation date.

### MINOR-3: Where the account list's deactivation date and reason appear on the page differs between D-7, the design changes and HP-004
- **Where**: Clarifications D-7 (lines 58-59: "the account list and the Reactivate dialog show the deactivation date and reason"); "Design changes before build" (lines 574-575: "a Deactivated row shows the deactivation date"); HP-004 (lines 513-518: columns Account, Public name, Joined, Community, Status, action).
- **Against**: constitution IV (pages follow the structure and wording of their previews; changes are made in `design/` first); design/pages/PageAdminAccounts.html (the deactivated row `spam.bot@example.com` shows "Oct 2026" under Joined, "—" and "Deactivated", with no date or reason).
- **Reasoning**: The three sources give three different answers about the page:
  - D-7 says the list shows the date and the reason.
  - The design changes say the row shows the date only, without saying in which column.
  - HP-004, the page requirement, shows neither: its column set has no place for either value.

  FR-021 (the use case) gives both, so the AC surface is consistent. The page requirement isn't, so the UI tests and the design update have no single source to follow.

### MINOR-4: The named exception D-11 says the account list takes a target account's identifier, but the list takes none
- **Where**: FR-025 (lines 446-448: "The account list, deactivating and reactivating take the acting user first and the target account's identifier"); Clarifications D-11 (lines 76-79: "limited to the account list, deactivate and reactivate, which … act only on registered-user accounts"); FR-020 (the list takes a filter and a search text).
- **Against**: tests/HT.ArchitectureTests/UseCaseParameterTests.cs lines 291-303 (the rule checks parameters for `AccountId`); ADR 0030 and ADR 0031, whose named exceptions are limited to the members that need them (UseCaseParameterTests.cs lines 143-197).
- **Reasoning**:
  - **The list takes no identifier.** By FR-020 the list only returns identifiers, so describing it as taking one widens the exception that the new ADR and `UseCaseParameterTests` will encode. Planning could then allow an `AccountId` parameter on the list method, where no exception is needed.
  - **"Act only on registered-user accounts" is inexact.** FR-025 has deactivating and reactivating look up an administrator's identifier and answer with an administrator-specific outcome. Recorded as written, the ADR text would contradict FR-025.

### MINOR-5: The smoke check's "every demo account signs in" rule from slice 3 changes but isn't listed
- **Where**: HP-008 (lines 532-536: "the smoke check signs in only with active demo accounts"); FR-050 (`demo19` is created deactivated); "Earlier requirements and tests this slice changes" (lines 542-564).
- **Against**: specs/003-demo-hosting/spec.md SC-005 (line 375: "the smoke check signs in to every demo account with the demo password") and US4-AS1 (line 231-232: "every demo account signs in with the original demo password"); docs/adr/0015-demo-hosting.md line 106 ("each demo account signs in with the demo password").
- **Reasoning**: `demo19` is a demo account that, by design, cannot sign in after a refresh. So slice 3 SC-005, US4-AS1 and ADR 0015's smoke-check rule no longer hold as written. HP-008 states the new behaviour, but the section that lists changed earlier requirements names none of them. Slice 1's and slice 9's changes are listed there in the same way.

### MINOR-6: The Open count (FR-014) is phrased as a UI requirement on the AC surface, with no use case or audience checks
- **Where**: FR-014 (line 412: "The Admin Tabs MUST give the number of Open feedback items."); US5-AS4 (lines 356-358: "an administrator reads the Open count (FR-014)"); FR-015 (lines 413-415: "Every feedback review use case …").
- **Against**: ADR 0003 (FR items are Application behaviour reachable through use cases); slice 10's precedent (specs/011-suggest-for-catalog/spec.md lines 470-471: the waiting count is part of the queue listing's result).
- **Reasoning**: "The Admin Tabs" is a page component. US5-AS4 reads the count as an application value, but the spec doesn't say which use case returns it. A separate read and the list result are both possible, and the count must ignore the list's filter and search, so it can't simply be the list's length. Nor does it say whether FR-015's refusals apply to it, and US2-AS6 doesn't cover it. The AC translator has to invent the entry point and its negative cases.

### MINOR-7: US5-AS1 checks the internal note in the feedback list, which FR-010 doesn't give
- **Where**: US5-AS1 (lines 348-349: "the feedback list with the filter All holds exactly FR-050's four items with their senders, topics, messages, states, dates and the note").
- **Against**: FR-010 (lines 401-403: each listed item gives identifier, date and time, topic, sender email, message and state); FR-011 (line 405: the note comes from reading one item).
- **Reasoning**: The note isn't part of a listed item, so "the list … holds … the note" can't be checked as written. The translator has to decide whether to add a read of each item. That changes what the scenario's When does.

### MINOR-8: The admin page previews show "Send feedback" to an administrator, and the design changes don't list them
- **Where**: "Design changes before build" (line 577: only `components/Footer` and `MobileNav` gain "Send feedback only for registered users [D-1]"); HP-001, US1-AS8 (an administrator sees no "Send feedback" link).
- **Against**: design/pages/PageAdmin.html, PageAdminFeedback.html and PageAdminAccounts.html, whose admin-signed-in previews (TopNav with "Admin" current) end with the footer "Privacy · Send feedback"; constitution IV (pages follow the structure and wording of their previews; `design/` changes first).
- **Reasoning**: The three page previews that this slice builds show the link that D-1 removes for administrators. Fixing only the Footer and MobileNav components leaves these previews contradicting HP-001. The implementer and the UI tests would face the same conflict that pass 1 raised for FeedbackDialog.

### MINOR-9: The checklist doesn't reflect the critic revision or the decisions still awaiting the owner
- **Where**: checklists/requirements.md (Notes lines 34-45, last entry from `/speckit-clarify`; all items checked, including "No [NEEDS CLARIFICATION] markers remain" and "Requirements are testable and unambiguous").
- **Against**: spec.md lines 68-69 and 612 (the Critic revision's choices, D-10 and D-11 included, are "for the owner to confirm before `/speckit-ac-translate`"); constitution Decision Discipline ("The answer comes from the project owner … recorded in the spec's `## Clarifications` section with its date").
- **Reasoning**: The checklist has no iteration note for the revision after critic pass 1. It reports every item as passed while the spec itself says that two decisions (D-10, D-11) and several revision choices still wait for the owner before the next step. A reader of the checklist alone would conclude the spec is ready for `/speckit-ac-translate`, which the spec explicitly says it isn't.

## Summary

0 MAJOR and 9 MINOR. Pass 1's four MAJOR notes are resolved:

- The account-identifier exception and the administrators' view of emails are now recorded (D-10, D-11), listed as changes to slice 1 FR-010, FR-012, FR-015 and ADR 0005, and assigned to the new ADR.
- The database-wide Open count moved into a reset-database scenario.
- FR-050 now fixes all demo values.

Of the 11 MINOR notes, 9 are resolved and 2 partly (scope wording of FR-031; time-related scenario details). The remaining issues are about consistency and precision:

- the wider FR-031 isn't carried through D-6, US3-AS5 and the changed-requirements list;
- one scenario half can't be reached, and one is ambiguous about time zones;
- the page placement of the deactivation date isn't settled;
- the D-11 exception is worded more widely than needed;
- the change to slice 3's smoke-check rule isn't listed;
- the Open count has no use-case entry point;
- US5-AS1 checks a note the list doesn't give;
- the admin page previews still show "Send feedback";
- the checklist is stale.

None of these blocks planning. The spec does say that D-10, D-11 and the revision choices need the owner's confirmation before `/speckit-ac-translate`.
