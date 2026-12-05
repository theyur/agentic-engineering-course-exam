# Feature Specification: Administration

**Feature Branch**: `claude/brave-grothendieck-2e12fa`

**Created**: 2026-12-05

**Status**: Draft

**Input**: User description: "row 11"

Roadmap outcome (row 11, `administration`): Administrators review user feedback and deactivate or reactivate
accounts, still without access to private tracking data (SPEC §8; ARCHITECTURE §4). The roadmap adds (slice note
11): deactivation must end access (session revalidation, ARCHITECTURE §4) and suspend community participation; a
deactivated account sees a notice on sign-in (`design/pages/PageSignIn`); slice 9 has shipped, so this slice
covers the suspension. It owns "Send feedback" in the Footer and the mobile menu (`design/components/Footer`,
`MobileNav`, `FeedbackDialog`), the Admin Tabs "Feedback" and "Accounts" (`design/pages/PageAdmin`,
`PageAdminFeedback`, `PageAdminAccounts`, `components/DeactivateDialog`), and the deactivated notice on Sign in
(roadmap "Pages across slices"). It settles the two roadmap decision rows assigned to it: where and how a user
sends feedback, and whether administrators see each account's public display name and community state (slice 9
D-8).

## Clarifications

### Session 2026-12-05 (specify)

Answered by the owner during `/speckit-specify` (the three open questions of the first draft). D-2 sets what an
administrator may see of another account and rejects real alternatives, so it is to be recorded in a new ADR
during planning (constitution, Decision Discipline), as ADR 0031 did for suggestion senders. D-4 to D-8 were
settled in the clarify session below; D-9 stays a default; D-10 and D-11 come from the critic revision.

- Q: Who may send feedback (D-1)? → A: Registered users only, as `design/components/FeedbackDialog` shows.
  Rejected: also anonymous visitors with an optional contact email (spam with no account to deactivate, new
  design); also administrators (little value, they share the feedback list). SPEC §3's registered-user list gains
  "send feedback to the administrators" in the owner's PR.
- Q: Do administrators see each account's public display name and community state on the Accounts list (D-2,
  roadmap row from slice 9 D-8)? → A: Both, as `design/pages/PageAdminAccounts` shows. Rejected: the community
  state only; neither (community misuse could not be traced to an account). Accepted cost: administrators can
  link a public display name to an email, which SPEC §7.1 keeps from the public only.
- Q: Which accounts can be deactivated (D-3)? → A: Registered users only; the Accounts list holds registered
  users only, and administrators, created by the operator at startup, cannot be deactivated in the app.
  Rejected: any account except one's own (administrators could lock each other out); any account (an
  administrator could lock everyone out).

### Session 2026-12-05 (clarify)

- Q: Once an account is deactivated, should every action it tries be refused at once, even from a page that was
  already open (D-6)? → A: Yes: every use case for signed-in users refuses a deactivated acting user with "This
  account is deactivated.", and the session also ends at its next page load. Rejected: session revalidation alone
  (up to 30 minutes of access from an open page); refusing only use cases that change data. To be recorded in the
  plan as an amendment of ADR 0004 or 0005.
- Q: Should the deactivated notice on sign-in appear only after the correct password (D-4)? → A: Yes: only for the
  correct password and outside a sign-in block; a wrong password gives "Email or password is not correct." and
  counts towards the block; the correct password resets the failure count. Rejected: keeping the count unchanged
  on a correct password; the notice for any password (reveals that the email has an account).
- Q: When a participating account is reactivated, does it reappear in community views automatically (D-5)? → A:
  Yes: participation comes back as it was; the next read counts the account again if its participation is on and
  it qualifies. Rejected: reactivation turns participation off; reactivation clears the public display name.
- Q: Who sees the reason of a deactivation (D-7)? → A: Administrators only: the account list and the Reactivate
  dialog show the deactivation date and reason; the deactivated person sees only the fixed sign-in notice.
  Rejected: also the person, in the sign-in notice; nobody (stored only).
- Q: Should the demo data come from a new demo task with its own accounts `demo19` to `demo22` (D-8)? → A: Yes: a
  new demo task after demo suggestion loading, recorded in a new ADR; `demo19` deactivated and not taking part in
  the community, `demo20` to `demo22` with three Open and one Resolved feedback item. Rejected: `demo19` as a
  qualified participant to show the suspension; adding to existing demo accounts (changes locked criteria).

### Critic revision 2026-12-05

Choices made while revising after [critic pass 1](critic-spec-pass-1.md). They stay within the owner's answers
and the owner confirmed all of them on 2026-12-05, before `/speckit-ac-translate`:

- **Administrators see other accounts' emails (D-10).** Slice 1 left this to slice 11 (its Assumptions). It follows
  from the owner's answers: D-1 chose the FeedbackDialog as designed ("Admins see your account email with the
  message"), and D-2 chose the Accounts list as designed, which lists each account by its email. So administrators
  see the email of a feedback sender and of every listed registered user. This amends slice 1 FR-012 and FR-015
  for these use cases only and goes into the same new ADR as D-2.
- **Account administration takes another account's identifier (D-11).** Deactivating and reactivating name the
  target account, which slice 1 FR-010 and ADR 0005 forbid for use cases for signed-in users. The new ADR records
  this as a named exception, like ADR 0030's and ADR 0031's, limited to deactivate and reactivate, which take the
  acting user first, change only registered-user accounts (an administrator's identifier gets a refusal) and return
  no private data. The account list takes no account identifier; it reads across accounts, as the review use cases
  of ADR 0031 do.
- The Feedback tab's Open count (FR-014) is a total over the whole database, so it is checked only in a
  reset-database scenario (US5-AS4), as slice 10 did for its waiting count.
- FR-050 now fixes every demo account, item, sender, date and text, so that this spec alone gives them.
- Ending sessions is a host behaviour: FR-027 moves into HP-006.
- The deactivated refusal (FR-031) applies to every use case that takes an acting user, the catalog use cases for
  every audience included (slice 4 FR-031, FR-032), reading the owner's D-6 answer "every action"; the use cases
  that take none (the public catalog and community views) are unaffected. It checks the account's stored state at
  the time of the call. Confirmed by the owner.
- Dates shown to administrators use the administrator's account time zone; the registration month uses the
  account's own time zone, as slice 4's "member since".
- Reactivating an administrator account gives "This account is already active." (an administrator is never
  deactivated, D-3), instead of the deactivation text.

## Decisions this slice cites

These were recorded in earlier slices and are not decided again here:

- Use cases take the acting user as an explicit parameter and return named outcomes that carry the literal text
  this spec gives. Expected refusals are outcomes, not errors ([ADR 0005](../../docs/adr/0005-use-case-convention.md)).
- The account is a domain account behind an Identity-backed store; slice 11 adds the deactivated state to the
  same account, and session revalidation checks the security stamp on every page load, an open interactive page
  at least every 30 minutes ([ADR 0004](../../docs/adr/0004-account-model.md)).
- The administrator role grants no access to another account's private data (slice 1 FR-015; SPEC §3, §8), with
  the one exception of habit-suggestion senders ([ADR 0031](../../docs/adr/0031-habit-suggestion-sender.md)),
  which this slice leaves unchanged. This slice adds, by a new ADR (D-2, D-10, D-11): the email of feedback senders
  and of listed registered users, their public display names and community state, and account administration by
  the target account's identifier.
  Administrators have no custom habits, no goals and no community participation (slice 2 FR-025; slice 4 FR-021;
  slice 9 FR-005).
- Partly built pages show only the sections and links whose slice has shipped
  ([ADR 0008](../../docs/adr/0008-partly-built-pages.md)). This slice completes the Admin Tabs and the Footer.
- Community views are read on demand from stored facts; a later slice that changes who takes part adds its
  condition to the read of participating accounts ([ADR 0030](../../docs/adr/0030-community-reads.md)); consent
  withdrawal and deactivation take effect on the next read (constitution III).
- No outbound email ([ADR 0009](../../docs/adr/0009-no-outbound-email.md)): feedback gets no reply by email
  (`design/pages/PageAdminFeedback`).
- Private demo data is created only together with its account, as one unit
  ([ADR 0013](../../docs/adr/0013-private-demo-data.md)); a slice whose demo data would change locked criteria adds
  a new demo task by a new ADR ([ADR 0026](../../docs/adr/0026-demo-goal-change-loading.md)); demo suggestion
  loading is the last startup task so far ([ADR 0032](../../docs/adr/0032-demo-suggestion-loading.md)).
- Integration and UI tests: [ADR 0006](../../docs/adr/0006-integration-tests.md). Acceptance tests:
  [ADR 0003](../../docs/adr/0003-acceptance-tests.md).

## Earlier behaviour these tests use

Restated here, unchanged unless this spec says so, so that this spec alone gives the rules and texts its
acceptance tests depend on:

- **Sign-in** (slice 1 FR-005 to FR-008): sign-in matches the email case-insensitively and without surrounding
  spaces; every failed sign-in gives "Email or password is not correct.", whether the email is unknown, the
  password is wrong or the account is blocked; 5 failed sign-ins in a row block sign-in for exactly 5 minutes,
  attempts during the block do not extend it, and a successful sign-in or the end of a block resets the count.
  This slice adds one result for a deactivated account (FR-030).
- **Audiences** (slice 1 FR-009 to FR-011): every account has exactly one role, registered user or administrator;
  a use case for signed-in users refuses an anonymous visitor with "You are not signed in."
- **Administrator creation** (slice 1 FR-014): the host runs it at every start; for an email that already belongs
  to an administrator nothing changes.
- **Community participation** (slice 9 FR-001 to FR-004, FR-013): a registered user takes part only after turning
  participation on with a public display name; turning it off keeps the name reserved; a change shows in every
  community view on the next read; only goals on catalog habits count.
- **Account name** (slice 4 FR-028) is private: no use case gives it to another account, except the sender of a
  habit suggestion (ADR 0031). This slice gives administrators no account name.
- **Registration date** (slice 4, "member since"): every account registered since slice 4 has the date it was
  registered.

## What acceptance tests can reach

ADR 0003 limits acceptance tests to the Application use cases, the two `HT.Persistence` entry points and the
Domain types they use. As in slices 1 to 10:

- **FR-NNN** are application behaviours, reachable through Application use cases. Demo administration loading
  (FR-050) is an operator capability that acceptance tests call directly.
- **HP-NNN** are host, page and integration requirements, verified by unit, integration and selective UI tests,
  not by acceptance tests. Ending an already open browser session (HP-006) is one of them.
- Scenarios marked *(page)* describe page or browser behaviour and are expected to be listed as "Not testable
  through the API" in `acceptance.md`.
- FR numbers are grouped by topic: sending feedback FR-001 to FR-004, reviewing feedback FR-010 to FR-015, the
  account list FR-020 to FR-022, deactivating and reactivating FR-023 to FR-026, the effects of deactivation
  FR-030 to FR-034, privacy FR-040 to FR-042, demo data FR-050. Numbers in between are not used.
- The current time is supplied to every use case (constitution II); a feedback item's date and a deactivation's
  date are the supplied time.

Test data: all acceptance scenarios share one database in one run (ADR 0003), and the administrator's lists cover
every feedback item and every account of that database. So, as in slices 9 and 10: emails and messages in a
scenario carry a short suffix of their own; lists are checked by inclusion, exclusion and relative order of the
scenario's own items, never by totals; the Open count of FR-014 is checked only in a reset-database scenario
(US5-AS4); the scenarios marked *(reset database)* (User Story 5) start from a reset database, run the earlier
demo tasks first, and check the exact demo values FR-050 gives.

Scenarios whose behaviour depends on a decision of this slice name it, as [D-1] to [D-11].

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Send feedback (Priority: P2)

A signed-in user who hits a problem, has an idea or wants a catalog habit added sends a short message to the
administrators from "Send feedback" in the Footer or the mobile menu. The dialog says plainly that administrators
see the account email with the message and warns not to paste private notes. After sending, the user sees "Thank
you, your feedback was sent." There is no reply by email and no list of sent feedback for the sender [D-9].

**Why this priority**: SPEC §8 asks administrators to review feedback, which needs a way to send it. It is
independent of deactivation and less critical than ending misuse.

**Independent Test**: Sign in as a registered user, send feedback with a topic and a message, then sign in as an
administrator and find it among open feedback with its date, topic, sender email and message.

**Acceptance Scenarios**:

1. **Given** a registered user `fb1@example.com`, **When** they send feedback with topic "Idea for the app" and
   message "Could the week start on Sunday?", **Then** the result is "Thank you, your feedback was sent." and an
   administrator's open feedback includes it with the supplied time as its time of sending (given in the
   administrator's account time zone, FR-010), the topic, the email
   `fb1@example.com` and the message.
2. **Given** a registered user, **When** they send feedback with an empty message or one of only spaces, **Then**
   the result is "Enter a message." and nothing is stored.
3. **Given** a registered user, **When** they send a message of 1001 characters after trimming, **Then** the result
   is "The message can have at most 1000 characters."; a message of exactly 1000 characters is sent.
4. **Given** a registered user, **When** they send feedback without a topic or with a topic not in the list,
   **Then** the result is "Choose a topic."
5. **Given** an anonymous visitor, **When** they send feedback, **Then** the result is "You are not signed in."
   [D-1]
6. **Given** an administrator, **When** they send feedback, **Then** the result is "Feedback is for registered
   users." [D-1]
7. **Given** a message with surrounding spaces, **When** it is sent, **Then** it is stored trimmed.
8. *(page)* **Given** a signed-in registered user on any page, **When** they choose "Send feedback" in the Footer,
   **Then** the FeedbackDialog opens with focus on Topic, and after sending shows the thank-you Notice; an
   anonymous visitor and an administrator see no "Send feedback" link [D-1].

---

### User Story 2 - Review feedback (Priority: P2)

An administrator opens the Admin "Feedback" tab, sees open feedback newest first, filters Open, Resolved or All,
searches, opens one item to read the full message, keeps an internal note for other administrators, and marks it
resolved or reopens it.

**Why this priority**: The other half of feedback; it has value only together with User Story 1.

**Independent Test**: With several feedback items sent at different times, list them as an administrator, check
order and filters, add a note, resolve one and reopen it.

**Acceptance Scenarios**:

1. **Given** feedback sent at 10:00 and at 11:00, **When** an administrator lists open feedback, **Then** the
   11:00 item comes before the 10:00 item.
2. **Given** an open item, **When** an administrator marks it resolved, **Then** it leaves the Open list, is in the
   Resolved list and in All, and its state reads "Resolved".
3. **Given** a resolved item, **When** an administrator reopens it, **Then** it is back in the Open list.
4. **Given** an item, **When** an administrator saves the note "Asked on the forum, Android only", **Then** reading
   the item gives that note; saving an empty note removes it; a note of 501 characters after trimming gives "The
   note can have at most 500 characters."
5. **Given** three open items of the scenario, one whose message contains "phone-k1", one whose sender email
   contains "phone-k1" and one with neither, **When** an administrator searches open feedback for "PHONE-K1",
   **Then** the list includes the first two and not the third (matched ignoring case); searching resolved feedback
   for "phone-k1" includes neither.
6. **Given** a registered user, **When** they list, read, resolve, reopen or note feedback, **Then** the result is
   "Only administrators can review feedback."; an anonymous visitor gets "You are not signed in."
7. **Given** an unknown feedback identifier, **When** an administrator reads, resolves, reopens or notes it,
   **Then** the result is "This feedback does not exist."
8. **Given** an already resolved item, **When** an administrator marks it resolved again, **Then** nothing changes
   and the result is "This feedback is already resolved."; reopening an open item gives "This feedback is already
   open."
9. *(page)* **Given** the Feedback tab, **When** an administrator selects a row, **Then** the row is highlighted and
    the detail card below shows the topic, sender email, date and time, full message, the "Internal note (admins
    only)" field, "Save note" and "Mark resolved" (or "Reopen").

---

### User Story 3 - Deactivate and reactivate accounts (Priority: P1)

An administrator opens the Admin "Accounts" tab, finds an account by email, and deactivates it for misuse with a
required reason. The account can no longer use the app: sign-in shows "This account is deactivated. Contact the
administrators.", any open session ends, its data is kept, and it disappears from community views. Later the
administrator reactivates it and everything works as before.

**Why this priority**: SPEC §8 and ARCHITECTURE §4: the only lever against misuse, and the one with security
weight (access must end).

**Independent Test**: As an administrator, deactivate a registered user, check sign-in and a use case with that
account fail, check its private data still exists for the owner after reactivation.

**Acceptance Scenarios**:

1. **Given** an active registered user `bad1@example.com`, **When** an administrator deactivates it with the reason
   "Spam display name", **Then** the result is "Account deactivated." and the account list shows it as
   Deactivated.
2. **Given** a deactivated account, **When** someone signs in with its correct password, **Then** sign-in fails with
   "This account is deactivated. Contact the administrators." [D-4]
3. **Given** a deactivated account, **When** someone signs in with a wrong password, **Then** sign-in fails with
   "Email or password is not correct." and counts towards the sign-in block, as for any account [D-4].
4. **Given** a deactivated account that is blocked after 5 failures, **When** someone signs in with the correct
   password during the block, **Then** the result is "Email or password is not correct." [D-4]
5. **Given** an acting user whose account was deactivated after they signed in, **When** they call any use case
   that takes an acting user (for example reading their goals, sending feedback, or browsing the catalog with their
   goal information), **Then** the result is "This account is deactivated." and nothing changes [D-6].
6. **Given** a deactivated account with goals, records, notes, custom habits and a habit suggestion, **When** an
   administrator reactivates it, **Then** the result is "Account reactivated.", the owner can sign in with the same
   password, and every goal, record, note, custom habit and suggestion is unchanged.
7. **Given** a deactivation request with an empty reason, **Then** the result is "Enter a reason."; a reason of 501
   characters after trimming gives "The reason can have at most 500 characters."
8. **Given** a deactivated account, **When** an administrator deactivates it again, **Then** the result is "This
   account is already deactivated."; reactivating an active account gives "This account is already active."
9. **Given** an administrator account, **When** another administrator tries to deactivate it, **Then** the result is
   "Administrator accounts cannot be deactivated."; reactivating it gives "This account is already active." [D-3]
10. **Given** a registered user, **When** they list accounts, deactivate or reactivate, **Then** the result is "Only
    administrators can manage accounts."; an anonymous visitor gets "You are not signed in."; an unknown account
    identifier gives "This account does not exist."
11. **Given** accounts `acc-b1@example.com` (active) and `acc-a1@example.com` (deactivated), **When** an
    administrator lists accounts with the filter All, **Then** `acc-a1` comes before `acc-b1` (email order,
    ignoring case); with Active only `acc-b1`; with Deactivated only `acc-a1`; searching "a1" (any case) finds
    `acc-a1`.
12. **Given** a deactivated account, **When** an administrator reads it in the list, **Then** they see the date of
    the deactivation and its reason [D-7].
13. **Given** an administrator account `adm-x1@example.com`, **When** an administrator lists accounts with the
    filter All and the search "adm-x1", **Then** the list is empty: administrators are never listed [D-3].
14. **Given** an active account taking part as "Anna K1", an active account not taking part, and a deactivated
    account whose participation is on as "Spammy2", **When** an administrator lists accounts, **Then** the first
    shows "Anna K1" and "Taking part", the second no name and "Not taking part", the third "Spammy2" and no
    community state; searching "anna k1" finds the first; no row carries an account name, a band or a figure
    [D-2].
15. **Given** an account in "Pacific/Auckland" registered at 2026-10-31 12:30 UTC (1 November 01:30 in Auckland),
    **When** an administrator in "Europe/Kyiv" lists accounts, **Then** its registration month is November 2026,
    the month in the account's own time zone, as its "member since" (slice 4). (FR-021's "none" for an account
    without a registration date cannot be set up through the use cases, as in slice 4; it is covered by unit
    tests.)
16. **Given** an account deactivated at 2026-12-04 22:30 UTC, **When** an administrator in "Europe/Kyiv" lists
    accounts, **Then** the deactivation date is 5 December 2026, in the administrator's time zone.
17. *(page)* **Given** a signed-in session of an account, **When** an administrator deactivates it, **Then** that
    session's next page load goes to Sign in, and an open interactive page ends within the revalidation interval
    (HP-006).

---

### User Story 4 - Deactivation suspends community participation (Priority: P1)

A deactivated account that took part in the community disappears from the Consistency Bands, the band summary and
every catalog habit's contributors on the next read. Its consent and public display name are kept, so after
reactivation it is back as before [D-5].

**Why this priority**: SPEC §8 ("their public community participation is suspended") and constitution III (takes
effect on the next read).

**Independent Test**: With a qualified participant in a band, deactivate it, read the bands and a catalog habit's
performance, then reactivate and read again.

**Acceptance Scenarios**:

1. **Given** a qualified participant "Spammy1" in band 70%+, **When** an administrator deactivates its account,
   **Then** the next read of the bands does not list "Spammy1", and the band summary's count for 70%+ is one lower.
2. **Given** a catalog habit with exactly 5 contributors, one of them the deactivated account, **When** its
   performance is read, **Then** it shows "Insufficient community data" and no value.
3. **Given** the deactivated participant, **When** it is reactivated, **Then** the next read lists "Spammy1" again
   in the band of its community consistency, with participation still on [D-5].
4. **Given** a deactivated account's public display name "Spammy1", **When** another user saves participation with
   the name "spammy1", **Then** the name is refused as taken (slice 9 FR-002): the name stays reserved.

---

### User Story 5 - Demo administration data (Priority: P3)

A reviewer signs in to the hosted demo as administrator and finds open and resolved feedback and a deactivated
demo account, without creating them first; signing in as the deactivated demo account shows the notice.

**Why this priority**: Constitution VI and SPEC §10; needed for the demo but not for the behaviour itself.

**Independent Test**: Reset the database, run every demo task in order, list feedback and accounts as
administrator.

**Acceptance Scenarios**:

1. *(reset database)* **Given** the earlier demo tasks have run, **When** demo administration loading runs,
   **Then** each of `demo19@example.com` to `demo22@example.com` is "created", the feedback list with the filter
   All holds exactly FR-050's four items with their senders, topics, messages, states and dates, reading the
   Resolved item gives its internal note, and the
   account list shows `demo19@example.com` as Deactivated with FR-050's date and reason, and `demo20` to `demo22`
   as Active and "Not taking part".
2. *(reset database)* **Given** demo administration loading has run, **When** it runs again, **Then** every account
   is "already exists" and nothing is added or changed.
3. *(reset database)* **Given** the demo data, **When** the community views are read, **Then** they are the same as
   after demo suggestion loading: no demo administration account takes part in them.
4. *(reset database)* **Given** demo administration loading has run, **When** an administrator reads the Open
   count (FR-014), **Then** it is 3; after one of them is marked resolved it is 2, and after a registered user sends
   feedback it is 3 again.
5. *(reset database)* **Given** demo administration loading has run, **When** someone signs in as
   `demo19@example.com` with the demo password, **Then** the result is "This account is deactivated. Contact the
   administrators."

### Edge Cases

- An administrator deactivates an account while its owner has an open feedback dialog: sending gives "This account
  is deactivated." (FR-031).
- A deactivated account's waiting habit suggestion stays in the queue and can be decided; its decided ones stay in
  the history. The sender sees the outcome after reactivation.
- Feedback from an account that is later deactivated stays in the feedback list with its sender email.
- Two administrators resolve the same item at the same moment: the first wins; the second gets "This feedback is
  already resolved." Two administrators deactivate the same account at the same moment: the second gets "This
  account is already deactivated."
- A deactivated account's password cannot be changed by its owner (they cannot sign in) or by an administrator
  (no such capability).
- Administrator creation at startup with the email of a deactivated registered user still gives "email belongs to
  a registered user" and changes nothing.
- An administrator searches accounts with only spaces: the search is ignored and the filter alone applies.
- On the hosted demo every reviewer shares the administrator sign-in (slice 3), so a reviewer can deactivate demo
  accounts and lock other reviewers out of them, or resolve the demo feedback, until the next demo refresh
  restores them. This is the accepted shared-demo risk of slice 3's edge cases, now stronger.

## Requirements *(mandatory)*

### Functional Requirements (application behaviour, on the AC surface)

**Sending feedback**

- **FR-001**: A registered user MUST be able to send feedback: one topic of "Something does not work", "Idea for
  the app", "Catalog content", "Other", and a message of 1 to 1000 characters after trimming. The feedback stores
  the topic, the trimmed message, the sending account and the supplied time, and starts Open.
- **FR-002**: Sending MUST give one result, checking in this order: (1) an anonymous visitor "You are not signed
  in."; (2) a deactivated acting user "This account is deactivated." (FR-031); (3) an administrator "Feedback is for
  registered users." [D-1]; (4) "Choose a topic."; (5) "Enter a message."; (6) "The message
  can have at most 1000 characters."; (7) "Thank you, your feedback was sent."
- **FR-003**: Sending MUST NOT read or attach any goal, record, note, custom habit or figure of the sender.
- **FR-004**: No use case MUST give a sender the feedback they sent or its state [D-9].

**Reviewing feedback**

- **FR-010**: An administrator MUST be able to list feedback with a filter Open (the default), Resolved or All and
  an optional search text, newest first (by time of sending, then by identifier). Each item gives its identifier,
  date and time of sending in the administrator's account time zone, topic, sender email [D-10], message and
  state. The search matches the message, the topic or the sender email,
  containing the trimmed text, ignoring case; a search of only spaces is ignored.
- **FR-011**: An administrator MUST be able to read one feedback item with its full message and its internal note.
- **FR-012**: An administrator MUST be able to mark an Open item resolved ("Feedback resolved.") and reopen a
  Resolved one ("Feedback reopened."). Marking a Resolved item resolved gives "This feedback is already resolved."
  and reopening an Open one "This feedback is already open."; nothing changes.
- **FR-013**: An administrator MUST be able to save an internal note on an item, at most 500 characters after
  trimming ("The note can have at most 500 characters."); an empty note removes it; the result is "Note saved."
  The note is visible to administrators only.
- **FR-014**: An administrator MUST be able to read the number of Open feedback items (shown on the Admin Tabs,
  HP-002), with FR-015's refusals.
- **FR-015**: Every feedback review use case MUST give one result, checking first: an anonymous visitor "You are
  not signed in."; a deactivated acting user "This account is deactivated."; a registered user "Only
  administrators can review feedback."; an unknown identifier "This feedback does not exist."; then its own checks.

**Account list**

- **FR-020**: An administrator MUST be able to list the registered-user accounts (never administrators) [D-3, D-11]
  with a filter All (the default), Active or Deactivated and an optional search text matched against the email and
  the public display name, containing the trimmed text, ignoring case; a search of only spaces is ignored. The list
  is in email order, ignoring case.
- **FR-021**: Each listed account MUST give its identifier, email [D-10], registration month in the account's own
  time zone (as slice 4's "member since"; none for an account without a registration date), state (Active or
  Deactivated), and for a deactivated one the date of the deactivation in the administrator's account time zone
  and its reason [D-7].
  It MUST also give [D-2]: the public display name while the account's participation is on, and none ("—")
  otherwise; and the community state "Taking part" or "Not taking part" for an active account, none ("—") for a
  deactivated one, whose participation is suspended (FR-032). The search on the public display name matches only
  the names this list shows.
- **FR-022**: The account list MUST give nothing else of an account: no account name, no time zone, no goal,
  record, note, custom habit, figure or count of them, no band and no community consistency (FR-040).

**Deactivating and reactivating**

- **FR-023**: An administrator MUST be able to deactivate an active account with a reason of 1 to 500 characters
  after trimming. The account becomes Deactivated with the supplied time and the trimmed reason; result "Account
  deactivated."
- **FR-024**: An administrator MUST be able to reactivate a deactivated account; it becomes Active, the stored
  reason and date are cleared; result "Account reactivated." No reason is asked.
- **FR-025**: Deactivating and reactivating MUST give one result, checking in this order: an anonymous visitor "You
  are not signed in."; a deactivated acting user "This account is deactivated."; a registered user "Only
  administrators can manage accounts."; an unknown account "This account does not exist."; then for deactivating
  an administrator account "Administrator accounts cannot be deactivated." [D-3], "This account is already
  deactivated.", "Enter a reason.", "The reason can have at most 500 characters."; for reactivating "This account
  is already active." (also for an administrator account, which is never deactivated). Deactivating and
  reactivating take the acting user first and the target account's identifier, the named exception to slice 1
  FR-010 [D-11]; the account list takes none.
- **FR-026**: Deactivating and reactivating MUST NOT change the account's email, password, role, account name, time
  zone, community participation or public display name, nor any goal, record, note, pause, excusal, attempt,
  custom habit, habit suggestion or feedback of it.

**Effects of deactivation**

- **FR-030**: Sign-in MUST give one result, checking in this order: unknown email, blocked account or wrong
  password "Email or password is not correct." (slice 1 FR-007, FR-008, unchanged, counting failures as before);
  correct password of a deactivated account "This account is deactivated. Contact the administrators.", which
  makes no acting user and resets the failure count like a correct password; otherwise success [D-4].
- **FR-031**: Every use case that takes an acting user MUST refuse an acting user whose account is deactivated
  (its stored state at the time of the call) with "This account is deactivated." and change nothing [D-6]. This
  includes the use cases for every audience that take an acting user (catalog browsing and catalog habit details
  with the acting user's goal information, slice 4 FR-031, FR-032). It is checked right after "You are not signed
  in." where a use case has that check (always or, as browsing only tracked habits, in some cases), and first
  otherwise. The use cases that take no acting user (the public catalog, the community views) are unaffected.
- **FR-032**: A deactivated account MUST NOT take part in any community view on the next read: not in the bands,
  not in the band summary's counts, not a contributor to any catalog habit's performance (constitution III).
- **FR-033**: Reactivating MUST restore community participation as it was: the next read counts the account again
  if its participation is on and it qualifies [D-5].
- **FR-034**: A deactivated account's public display name MUST stay reserved for it (slice 9 FR-003).

**Privacy**

- **FR-040**: No use case of this slice (sending and reviewing feedback, the account list, deactivating and
  reactivating) MUST give an administrator any goal, record, note, pause, excusal, attempt, ending, custom habit,
  report figure or account name of another account (SPEC §3, §8; slice 1 FR-015). ADR 0031's exception for
  habit-suggestion senders is unchanged and outside these use cases.
- **FR-041**: Feedback MUST NOT be given to any registered user, its sender included (FR-004), nor to an anonymous
  visitor.
- **FR-042**: Every earlier use case MUST behave as before for active accounts.

**Demonstration data**

- **FR-050**: *Demo administration loading* is a new operator capability that runs after demo suggestion loading
  [D-8]. It takes the demo password with slice 1 FR-016's checks and results. For each of `demo19@example.com` to
  `demo22@example.com` the result is "created" or "already exists" (nothing of an existing account is changed).
  Each is created as one unit with its data: a registered-user account with the demo password, no account name,
  the time zone "Europe/Kyiv", registered 10 days before the run, participation off and no public display name,
  no goals and no custom habits. Times below are the time of the run minus whole days:
  - `demo19`: deactivated 1 day before the run with the reason "Demo: misuse of the community display name.";
  - `demo20`: Open feedback, topic "Something does not work", message "The Record button on Today does nothing on my
    phone.", sent 1 day before; and Resolved feedback, topic "Other", message "Thanks, a calm and clear app.", sent
    8 days before, with the internal note "No action needed.";
  - `demo21`: Open feedback, topic "Idea for the app", message "Could the week start on Sunday for me?", sent 2 days
    before;
  - `demo22`: Open feedback, topic "Catalog content", message "Please add Stretching to the catalog.", sent 3 days
    before.

### Host, page and integration requirements (outside the AC surface)

- **HP-001**: The Footer and the mobile menu MUST show "Send feedback" to signed-in registered users only [D-1],
  opening the FeedbackDialog (`components/FeedbackDialog`): title "Send feedback", the sub line "Admins read every
  message", Topic select with the four topics, Message TextArea with the placeholder "What happened, or what would
  help you?" and the help "Do not paste private notes. Admins see your account email with the message.", primary
  "Send" and secondary "Cancel". After sending, a Notice "Thank you, your feedback was sent."; field errors show under their field.
  Dialog focus rules of constitution IV apply.
- **HP-002**: The Admin page MUST show the Tabs "Catalog", "Suggestions", "Feedback" (with the Open count) and
  "Accounts" on `/admin`, `/admin/suggestions`, `/admin/feedback` and `/admin/accounts`, under the neutral privacy
  Notice (`design/pages/PageAdmin`).
- **HP-003**: The Feedback tab MUST follow `design/pages/PageAdminFeedback`: SegmentedControl Open · Resolved · All,
  SearchField, a DataTable (Date, Topic, From, Message cut to one line with …, Status Tag, action "Mark resolved" or
  "Reopen", accessible names including the topic and date) and the detail card of the selected row with the
  internal note, "Save note" and "Mark resolved" / "Reopen".
- **HP-004**: The Accounts tab MUST follow `design/pages/PageAdminAccounts` (D-2, D-3): SegmentedControl
  All · Active · Deactivated, SearchField, a DataTable (Account, Public name, Joined, Community, Status, action)
  of registered users only, with "—" for no name or no community state, a Status Tag (Active / Deactivated, never
  colour alone) with, under a Deactivated Tag, the deactivation date and reason [D-7], and the action "Deactivate" (danger) or "Reactivate" (secondary), accessible names including the email, and the
  closing line "Accounts show only sign-in and community data. Goals, records, notes and reports of a person are
  never shown here."
- **HP-005**: "Deactivate" MUST open the DeactivateDialog (`components/DeactivateDialog`): title "Deactivate
  account?", the sub line with the email and, when the list shows one, " · " and the public display name, the
  explanation "The person cannot sign in until you reactivate the account. Their data
  is kept, and they are removed from community views while deactivated.", a required Reason with the placeholder
  "Required. Shown to administrators only.", danger "Deactivate"
  and "Cancel". "Reactivate" opens the same Dialog with title "Reactivate account?", the deactivation date and
  reason [D-7], primary "Reactivate" and "Cancel".
- **HP-006**: Deactivating MUST invalidate every existing session of the account (formerly FR-027) through the
  session revalidation of ADR 0004:
  the next page load of any session of the account signs it out and goes to Sign in; an interactive page already
  open is revalidated at least every 30 minutes, and every use case it calls is refused meanwhile (FR-031).
- **HP-007**: Sign in MUST show the Notice "This account is deactivated. Contact the administrators." for FR-030's
  deactivated result, and keep "Email or password is not correct." for the others (`design/pages/PageSignIn`).
- **HP-008**: The host MUST run demo administration loading at startup after demo suggestion loading, and the
  demo refresh MUST include it (FR-050). As for earlier demo tasks (ADR 0032, slice 3): its data gets smoke-check
  coverage under slice 3's coverage rule, the deployment's success check requires its result, and the smoke
  check signs in only with active demo accounts (`demo19` gives the deactivated result, which the smoke check may
  assert).
- **HP-009**: A registered user MUST get the Not found page on `/admin/feedback` and `/admin/accounts`; an anonymous
  visitor is sent to sign in (as for `/admin`).
- **HP-010**: Logs and error pages MUST NOT contain feedback messages, internal notes or deactivation reasons
  (constitution III, by extension: these may quote private context).

### Earlier requirements and tests this slice changes

- Slice 1 FR-005 and FR-007: sign-in gains the deactivated result (FR-030). Every earlier case keeps its result.
- Slice 1 FR-010, FR-012 and FR-015 and ADR 0005 ("take no other account's identifier"): deactivating and
  reactivating take a target account's identifier, and administrators see emails of feedback
  senders and listed registered users (D-10, D-11, new ADR). `UseCaseParameterTests` gains the named exception.
- Slice 1 FR-011, every later use case for signed-in users, and slice 4 FR-031 and FR-032 (catalog browsing and
  details with the acting user): gain the deactivated refusal (FR-031). Locked acceptance criteria of F001 to F011
  use active accounts only, so none changes; the plan confirms this.
- Slice 3 SC-005 and US4-AS1 and ADR 0015's smoke-check rule ("every demo account signs in with the demo
  password"): `demo19` is a demo account that never signs in; the smoke check signs in only with active demo
  accounts (HP-008).
- Slice 9 FR-005 (an administrator reads no participation): the account list gives administrators each
  registered user's public display name and community state, read-only (FR-021, D-2, new ADR).
- SPEC §3 (owner's PR): the registered-user list gains sending feedback to the administrators (D-1).
- Slice 9 FR-004 and the community read of ADR 0030: the participating accounts exclude deactivated ones
  (FR-032).
- Sections recorded as absent until slice 11 become present: `design/pages/PageAdmin.md` "Slice 10 state"
  ("Feedback" and "Accounts"), `design/components/MobileNav.md` "Slice 9" ("No Send feedback yet"), and the UI
  tests that assert their absence: `tests/HT.UiTests/Components/Layout/FooterTests.cs` (US5_AS6),
  `SiteNavTests.cs`, `Components/Suggestions/AdminTabsTests.cs` (HP_004), `Host/ShellTests.cs` and
  `Host/AdminSuggestionsHostTests.cs` (ADR 0008 is the general rule, unchanged).
- `CONTEXT.md`: new terms "Feedback" (with its topic and Open / Resolved state), "Deactivated account" (or
  "Deactivation"), "Internal note" and "Demo administration loading"; "Account" (the deactivated state), "Public
  display name" (shown to administrators next to the email, also while participation is suspended), "Demo
  account", "Demo refresh", "Sign-in block" and "Community participant" updated.

### Design changes before build

Constitution IV: `design/` first.

- `components/DeactivateDialog`: the Reactivate variant shows the deactivation date and reason [D-7]; the Reason
  placeholder becomes "Required. Shown to administrators only." (there is no account log); the sub line's public
  display name only when the account list shows one.
- `pages/PageAdminAccounts`: the design's columns stay (D-2); state in its `.md` that only registered users are
  listed (D-3) and that a deactivated row keeps its public name while participation is on; a Deactivated row
  shows the deactivation date and reason under its Tag [D-7].
- `pages/PageAdmin`: Tabs on `/admin/feedback` and `/admin/accounts`; "Accounts" without a count.
- `pages/PageAdmin`, `PageAdminFeedback`, `PageAdminAccounts`: their footers drop "Send feedback", which
  administrators do not get [D-1].
- `components/Footer`, `MobileNav`: "Send feedback" only for registered users [D-1].

### Key Entities

- **Feedback**: one message from a registered user to the administrators: topic (one of four), message (1 to 1000
  characters), the sending account, the date and time of sending, state Open or Resolved, and an optional internal
  note (at most 500 characters) visible to administrators only. Not private tracking data; never public.
- **Account deactivation**: the state of an account that an administrator deactivated: the date and time and the
  reason (1 to 500 characters). While it holds, the account cannot sign in or use any use case that takes an
  acting user (FR-031; the public catalog and community views stay open to everyone), and takes no part
  in community views; its data is kept. Not the temporary sign-in block.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: After a deactivation, 100% of sign-in attempts with the account's correct password fail with the
  deactivated notice, and 100% of use cases called with that account as acting user are refused, in every test
  that checks them.
- **SC-002**: A session of a deactivated account loses access at its next page load, and an open interactive page
  within 30 minutes (HP-006).
- **SC-003**: The next read of every community view after a deactivation excludes the account, and the next read
  after reactivation includes it again, in every test.
- **SC-004**: After deactivation and reactivation, the account's goals, records, notes, custom habits, suggestions
  and participation are identical to before, in every test that checks them.
- **SC-005**: 100% of administration use cases pass their negative tests for a registered user and an anonymous
  visitor, and no result of this slice's use cases carries any private datum of FR-040.
- **SC-006**: A registered user sends feedback in under one minute from any page, and an administrator resolves an
  item in under 30 seconds from the Feedback tab.
- **SC-007**: A reviewer of the hosted demo finds three open and one resolved feedback items and one deactivated
  account without creating them (FR-050).

## Decisions due before acceptance criteria

The roadmap assigns two open decision rows to this slice (D-1, D-2). SPEC §11 has none about administration.
The owner answered D-1 to D-3 on 2026-12-05 (see `## Clarifications`) and D-4 to D-8 in `/speckit-clarify`; D-9
stays this draft's default (not asked within the five-question limit); D-10 and D-11 come from the critic revision and were confirmed by the owner on 2026-12-05.

- **D-1** (FR-002, HP-001, US1-AS5, AS6, AS8): who may send feedback. Decided: registered users only, as the
  design shows. Rejected: also anonymous visitors; also administrators. SPEC §3 lists no feedback capability for
  any audience, so its registered-user list gains "send feedback to the administrators" in the owner's PR.
- **D-2** (FR-020, FR-021, HP-004, US3-AS14): whether administrators see each account's public display name and
  community state (roadmap row, slice 9 D-8). Decided: both, as the design shows; a deactivated account shows its
  name (while its participation is on) and no community state. Rejected: the community state only; neither.
  Accepted cost: administrators can link a public display name to an email. To be recorded in a new ADR, which
  amends slice 9 FR-005 (administrators read no participation) with this one read-only exception.
- **D-3** (FR-020, FR-025, US3-AS9): which accounts can be deactivated. Decided: registered users only; the
  Accounts list holds registered users only. Rejected: any account except one's own; any account.
- **D-4** (FR-030, US3-AS2 to AS4): decided (owner, 2026-12-05): the deactivated notice only after the correct
  password and outside a block, so it never reveals that an email has an account (slice 1 FR-007's promise); the
  correct password resets the failure count. Rejected: keeping the count; the notice for any password.
- **D-5** (FR-033, US4-AS3): decided (owner, 2026-12-05): reactivation restores participation as it was.
  Rejected: reactivation turns participation off; reactivation clears the public display name.
- **D-6** (FR-031, US3-AS5, HP-006): decided (owner, 2026-12-05): every action refuses a deactivated acting user,
  so an open interactive page cannot keep working until it is revalidated. The Critic revision reads "every
  action" as every use case that takes an acting user, the catalog ones for every audience included (confirmed by
  the owner, 2026-12-05). Rejected:
  session revalidation alone (up to 30 minutes of access, ADR 0004); refusing only use cases that change data. To
  be recorded as an amendment of ADR 0004 or 0005 in the plan.
- **D-7** (FR-021, HP-005, US3-AS12): decided (owner, 2026-12-05): administrators see the date and reason of a
  deactivation in the account list and the Reactivate dialog; the deactivated person does not (the notice has no
  reason). Rejected: also the person; the reason stored only.
- **D-8** (FR-050, HP-008): decided (owner, 2026-12-05): demo data comes from a new demo task after demo
  suggestion loading, with its own accounts `demo19` to `demo22`, recorded in a new ADR, so F001 to F011's locked
  demo criteria do not change (ADR 0013, ADR 0026); `demo19` takes no part in the community. Rejected: `demo19` as
  a qualified participant; extending existing demo accounts.
- **D-9** (FR-004): the sender gets no list or state of their feedback. Alternative: a "My feedback" list.
- **D-10** (FR-010, FR-021; Critic revision): administrators see the email of feedback senders and of listed
  registered users, following from D-1 and D-2 as answered (the designs show the email). Slice 1 left the question
  to this slice. Amends slice 1 FR-012 and FR-015; same new ADR as D-2. Confirmed by the owner, 2026-12-05.
- **D-11** (FR-025; Critic revision): deactivating and reactivating take a target account's identifier, a named
  exception to slice 1 FR-010 and ADR 0005, recorded in the same new ADR; the account list takes none.

## Assumptions

- Feedback carries no attachment, no rating and no reply; administrators answer outside the app if at all (no
  outbound email).
- The four topics are the design's and fixed; they are not administered.
- There is no limit on how much feedback a user sends; misuse is handled by deactivation.
- Feedback and internal notes are kept indefinitely; there is no delete in version 1.
- Deactivation is for misuse only (SPEC §8); there is no self-deactivation and no account deletion.
- Feedback and deactivation dates are shown in the administrator's account time zone; the registration month in
  the account's own time zone (FR-021).
- Habit suggestions of a deactivated account stay in the queue and the history (ADR 0031's sender exception is
  unchanged).
