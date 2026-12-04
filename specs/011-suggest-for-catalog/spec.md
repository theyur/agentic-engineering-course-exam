# Feature Specification: Suggest for catalog

**Feature Branch**: `claude/funny-leakey-ea0afc`

**Created**: 2026-12-04

**Status**: Draft

**Input**: User description: "slice 10"

Roadmap outcome (slice 10, `suggest-for-catalog`): A user can offer a custom habit to the catalog; an
administrator approves, edits or rejects it (SPEC §4, §8). The roadmap adds: this is the one place where a user's
private custom habit reaches an administrator. SPEC §4 rules that publishing does not expose the submitter's
identity or private data, and does not reconnect their goals; the second rule needs goals (slice 4), which have
shipped (slice note 10). It owns the "Suggest for catalog" action on custom-habit cards and on the custom habit
page (`design/pages/PageCatalogSignedIn`, `PageCustomHabit`, `components/HabitCard`, `components/SuggestDialog`),
the Admin page's Tabs with the "Suggestions" tab, and the Suggestions review page
(`design/pages/PageAdmin`, `PageAdminSuggestions`) (roadmap "Pages across slices").

## Clarifications

### Session 2026-12-04 (specify)

Answered by the owner during `/speckit-specify` (the three open questions of the first draft). D-1 rejects real
alternatives and sets what an administrator may see of an account, so it is recorded in
[ADR 0031](../../docs/adr/0031-habit-suggestion-sender.md) (constitution, Decision Discipline). D-4 to D-7 were settled in the
clarify session below.

- Q: What does the administrator learn about who sent a suggestion (D-1)? → A: The account's optional private
  name, or its email when it has no name, as `design/pages/PageAdminSuggestions` shows ("from Bohdan").
  Rejected: anonymous suggestions (misuse cannot be traced to an account); the email only (does not match the
  design). Accepted cost: an administrator sees the name that slice 4 otherwise keeps private, for the sender of a
  suggestion (waiting, and after the decision in the history, D-4).
- Q: How does a suggestion behave when its custom habit is edited or deleted (D-2)? → A: A suggestion is a copy
  taken when it is sent; editing the habit does not change it; deleting the habit withdraws a waiting suggestion;
  one waiting suggestion per habit, and a new one may be sent after a decision. Rejected: keeping a deleted
  habit's suggestion in the queue; an explicit "Withdraw" action.
- Q: What does the suggester see after a decision (D-3)? → A: "Published in catalog" after Approve and publish,
  a new Tag "Accepted" after Save as draft, and "Not accepted" after Reject, together with the reason when the
  administrator gave one. Rejected: keeping "Suggested" until the draft is published (would link the suggestion
  to the catalog habit); keeping the reason for administrators only.

### Session 2026-12-04 (clarify)

- Q: After an administrator decides a suggestion, should administrators still be able to see it anywhere (D-4)?
  → A: Yes, a full history: every decided suggestion stays readable by administrators, with its fields, the
  sender's name or email (D-1), the message, the decision, its date and the reason. Rejected: no history (the
  author's default); a history without the sender and the message. Accepted cost: the sender's private name and
  message stay visible to administrators after the decision, not only while the suggestion waits.
- Q: How does the demo data get its sample suggestions without changing F001 to F010's locked demo criteria
  (D-5)? → A: A new, separate demo task after the earlier ones, recorded in a new ADR, that adds suggestions
  only for demo accounts created in the same run (ADR 0013, ADR 0026). Rejected: extending slice 2's demo
  custom-habit task (would change F002's locked criteria); no demo suggestions (fails SC-006).
- Q: Does a suggestion also send the custom habit's icon (D-6)? → A: Yes; the SuggestDialog's privacy text names
  it with the name, description, category and intent, and the administrator can change it in the review form.
  Rejected: no icon, chosen by the administrator before approving (the current design).
- Q: How many suggested starting goals may the administrator add while reviewing (D-7)? → A: 0 to 5, with the
  slice 2 rules (one marked for the card), as in the catalog habit form. Rejected: at most one (the current
  design); none in the review form.

### Critic revision 2026-12-04

Choices made while revising after [critic pass 1](critic-spec-pass-1.md) and [critic pass 2](critic-spec-pass-2.md) and [critic pass 3](critic-spec-pass-3.md). They stay within the owner's answers.
The owner confirmed all of them on 2026-12-04, after [critic pass 4](critic-spec-pass-4.md) and before
`/speckit-ac-translate`:

- D-1 and D-4 are recorded in [ADR 0031](../../docs/adr/0031-habit-suggestion-sender.md), which amends slice 1
  FR-012 and FR-015, slice 2 FR-021 and FR-025 and slice 4 FR-028 (the account name is private, administrators
  included) with the one exception D-1 makes. D-5 is recorded
  in [ADR 0032](../../docs/adr/0032-demo-suggestion-loading.md). CONTEXT.md is updated in the same change
  ("Account name", "Custom habit", "Demo account", "Demo refresh", and the new "Habit suggestion" and "Demo
  suggestion loading").
- D-5 as answered ("only for demo accounts created in the same run") is met by a task that creates its own demo
  accounts, `demo16@example.com` to `demo18@example.com`, with their custom habits and suggestions as one unit,
  as ADR 0029 did for the community. Adding suggestions to `demo1` to `demo3`'s habits would break ADR 0013.
  The owner confirmed this reading, so ADR 0032 is Accepted.
- The new entity is a **habit suggestion**. In this spec "suggestion" alone always means a habit suggestion;
  the catalog's example targets are always "suggested starting goals", and "Catalog suggestion: …" stays the New
  goal page's text for a suggested starting goal.
- Deleting a custom habit deletes its waiting suggestion with its copy and message; it is not kept anywhere
  (FR-005). Decided suggestions stay in the history (ADR 0031).
- D-1's exception also amends slice 1 FR-012 and FR-015 and slice 2 FR-021 and FR-025, and is a deviation from
  constitution III's first two bullets (the queue and history read across senders and have no
  administrator-negative test for what they give by design); ADR 0031 records them, and the plan lists them in its
  Constitution Check and Complexity Tracking ([critic pass 2](critic-spec-pass-2.md),
  [critic pass 3](critic-spec-pass-3.md)).
- The dialog says that administrators see the sender's account name or email (HP-002), and the name help text
  changes to "Home uses it to greet you. Administrators see it only on habits you suggest for the catalog."
  (HP-011), so the user is told before sending.
- The Suggestions tab has its own address, `/admin/suggestions`; the history is a "Decided" section on that page,
  below the queue and the review form. The Profile "Custom habits" tab rows show the suggestion state Tag and the
  "Suggest for catalog" action, as the other custom-habit lists do (HP-001).

## Decisions this slice cites

These were recorded in earlier slices and are not decided again here:

- Use cases take the acting user as an explicit parameter and return named outcomes that carry the literal text
  this spec gives. Expected refusals are outcomes, not errors ([ADR 0005](../../docs/adr/0005-use-case-convention.md)).
- The administrator role grants no access to another account's private data (slice 1 FR-015; SPEC §3, §8), with
  the one exception this slice records in ADR 0031: the sender's account name (or email) and the copy the sender
  chose to send, on habit suggestions only. Administrators have no custom habits and no goals (slice 2 FR-025;
  slice 4 FR-021).
- Partly built pages show only the sections and links whose slice has shipped
  ([ADR 0008](../../docs/adr/0008-partly-built-pages.md)). This slice adds the Admin Tabs with "Catalog" and
  "Suggestions"; "Feedback" and "Accounts" (slice 11) and "Send feedback" stay absent.
- Catalog habit fields, field checks, states and suggested starting goals (slice 2 FR-001 to FR-017;
  [ADR 0011](../../docs/adr/0011-suggested-starting-goals.md)).
- Goals keep working when their catalog habit changes; unpublishing a used habit asks to confirm with the goal
  count only ([ADR 0012](../../docs/adr/0012-goals-on-changed-catalog-habit.md)).
- Community figures count only goals on catalog habits; goals on custom habits never count
  ([ADR 0028](../../docs/adr/0028-community-figures.md), D-2).
- Private demo data is created only together with its account, as one unit, and demo tasks read no private data
  ([ADR 0013](../../docs/adr/0013-private-demo-data.md)); later slices extend a demo task, or add one by a new ADR
  when locked criteria would otherwise change ([ADR 0026](../../docs/adr/0026-demo-goal-change-loading.md));
  demo community loading is the seventh startup task ([ADR 0029](../../docs/adr/0029-demo-community-loading.md)).
- Recorded in this slice: the sender administrators see and the decision history
  ([ADR 0031](../../docs/adr/0031-habit-suggestion-sender.md)); demo suggestion loading
  ([ADR 0032](../../docs/adr/0032-demo-suggestion-loading.md)).
- Integration and UI tests: [ADR 0006](../../docs/adr/0006-integration-tests.md). Acceptance tests:
  [ADR 0003](../../docs/adr/0003-acceptance-tests.md).

## Earlier behaviour these tests use

Restated here, unchanged, so that this spec alone gives the rules and texts its acceptance tests depend on:

- **Habit fields** (slice 2 FR-001 to FR-004): a catalog habit and a custom habit each have a name (1 to 60
  characters after trimming), an optional description (at most 500 characters), one category of Body, Mind,
  Health, Money, Home, Other, an intent (Build or Reduce) and one of the 24 habit icons. Catalog-habit names are
  unique among all catalog habits in any state, compared ordinally ignoring case.
- **Catalog habit field checks** (slice 2 FR-005): one result, in the order "Enter a name.", "The name can have
  at most 60 characters.", "The description can have at most 500 characters.", "Choose a category.", "Choose
  Build or Reduce.", "Choose an icon." (also for a name not among the 24), then the suggested starting goal checks
  below, then "A catalog habit with this name already exists.". An empty description after trimming means none.
- **Suggested starting goals** (slice 2 FR-006, FR-007): a catalog habit has an ordered list of 0 to 5, each an
  example to adjust, not a prescribed target; when the list is not empty exactly one is marked for the card. The
  list is checked first: more than 5 gives "A habit can have at most 5 suggested starting goals."; a non-empty
  list with no mark or several marks gives "Mark one suggested starting goal for the card.". Each suggested
  starting goal has: Build or Reduce; the measurement yes/no, count or duration (yes/no has no amount and no
  unit); for count and duration an amount, a whole number from 1 to 999 for Build or 0 to 999 for Reduce; for
  count a unit of 1 to 20 characters after trimming, for duration minutes or hours; and the schedule, either fixed
  days (one or more days of the week) or N times (1 to 20) per day or per week. Each is checked in list order and
  gives one result, in this order: "Choose Build or Reduce."; "Choose how it is measured."; "A yes/no suggested
  starting goal has no amount or unit."; "Enter a whole number from 1 to 999." (Build) or "Enter a whole number
  from 0 to 999." (Reduce); "Enter a unit, for example pages."; "The unit can have at most 20 characters.";
  "Choose minutes or hours."; "Choose fixed days or how many times."; "Choose at least one day."; "Enter a number
  of times from 1 to 20."; "Choose per day or per week.". A refusal carries its text and, separately, the
  position of the suggested starting goal it is about, counted from 1.
- **Suggested starting goal text** (slice 2 FR-017): the amount part is "N unit" for count, "N min" or "N h" for
  duration, none for yes/no; the schedule part is, for fixed days on all seven days "daily", on one day "once a
  week", otherwise "N days a week", and for times "a day" for 1 per day ("once a day" for yes/no), "N times a day",
  "once a week" for 1 per week, "N times a week". The text joins the two parts with a space when the schedule part
  is "daily" or "a day" and with ", " otherwise; yes/no is the schedule part alone; a Reduce text starts with "at
  most ". So a Build yes/no suggested starting goal of 1 time per day reads "once a day".
- **Catalog habit states** (slice 2 FR-011): Draft, Published or Unpublished; creating gives Draft; only Published
  habits are in the public catalog.
- **Custom habits** (slice 2 FR-020 to FR-025; slice 4): owner only; another user's, an unknown or a catalog
  habit's identifier gives "This custom habit does not exist."; an administrator gets "Custom habits are for
  registered users."; a custom habit that goals use cannot be deleted ("Goals use this custom habit, so it cannot
  be deleted.").
- **Account name** (slice 4 FR-028): an account may have an optional name of at most 60 characters after
  trimming. It is private: no use case gives it to another account, except the sender that administrators see on
  habit suggestions (FR-010, ADR 0031).
- **Privacy texts** (slices 1 and 2): an anonymous visitor gets "You are not signed in." from a use case that
  needs an account; a registered user gets "Only administrators can manage the catalog." from a catalog
  administration use case.

## What acceptance tests can reach

ADR 0003 limits acceptance tests to the Application use cases, the two `HT.Persistence` entry points and the
Domain types they use. As in slices 1 to 9:

- **FR-NNN** are application behaviours, reachable through Application use cases. Demo suggestion loading
  (FR-030) is an operator capability that acceptance tests call directly.
- **HP-NNN** are host, page and integration requirements, verified by unit, integration and selective UI tests,
  not by acceptance tests.
- Scenarios marked *(page)* describe page or browser behaviour and are expected to be listed as "Not testable
  through the API" in `acceptance.md`.
- FR numbers are grouped by topic: suggesting FR-001 to FR-007, the queue FR-010 and FR-011, deciding FR-012 to
  FR-016, the history FR-017, privacy FR-020 to FR-022, demo data FR-030. FR-008, FR-009, FR-018, FR-019 and
  FR-023 to FR-029 are not used.
- "Suggestion" means a habit suggestion throughout (Key Entities); a "suggested starting goal" is the catalog's
  example target.
- The current time is supplied to every use case (constitution II); a suggestion's date is the supplied time of
  sending.

Test data: all acceptance scenarios of every feature share one database in one run (ADR 0003), and the
administrator's queue covers every waiting suggestion of that database. So, as in slices 2 and 9:

- **Names of their own.** The custom-habit names, catalog-habit names and account emails in a scenario stand for
  names that only that scenario uses, with one short suffix of its own (letters and digits) appended after the
  last character of a habit name, and at the end of the part before "@" of an email. The scenarios that check a
  name's exact length or trimming use a name unique to the scenario of exactly that shape instead.
- **Checks.** The queue and the history are checked by inclusion, exclusion and relative order of the scenario's
  own suggestions, never by totals over the whole database; the number of waiting suggestions (FR-010) is checked
  only in the reset-database scenarios.
- **Reset database.** The scenarios marked *(reset database)* (User Story 5) start from a reset database and run
  the earlier demo tasks first; they check exact totals and use the demo emails, account names, custom-habit
  names and texts exactly as FR-030 gives them: the suffix rule does not apply to them.

Scenarios whose behaviour depends on a decision of this slice name it, as [D-1] to [D-7] (see "Decisions due
before acceptance criteria").

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Suggest a custom habit (Priority: P1)

A registered user who has made a custom habit that others might find useful offers it to the catalog, with an
optional message to the administrators. The text says plainly what is sent (the habit's name, description,
category, intent and icon, the message, and who sent it: the account name, or the email when there is none) and
what never is (goals, records, notes). The custom habit then shows that it was
suggested, and later what came of it.

**Why this priority**: Without a way to send a suggestion there is nothing to review; it is the user half of the
SPEC §4 flow.

**Independent Test**: A registered user suggests one of their custom habits and reads it back with its
suggestion state "Suggested"; the custom habit itself is unchanged.

**Acceptance Scenarios**:

1. **Given** a registered user with the custom habit "Cold shower" (Body, Build, `droplet`, description "At least
   1 minute of cold water at the end of a shower."), **When** they suggest it for the catalog with the message
   "Many of my friends try this.", **Then** the result is a success, the custom habit's suggestion state is
   "Suggested", and its name, description, category, intent and icon are unchanged.
2. **Given** that user, **When** they suggest "Cold shower" with no message, or with a message of only spaces,
   **Then** the suggestion is sent with no message.
3. **Given** a message of 500 characters after trimming, **When** the user suggests with it, **Then** it is sent;
   with 501 characters the result is "The message can have at most 500 characters." and nothing is sent.
4. **Given** a custom habit with a waiting suggestion, **When** the user suggests it again, **Then** the result is
   "This custom habit is already waiting for review." and nothing changes [D-2].
5. **Given** a custom habit that has never been suggested, **When** the user lists their custom habits, **Then** it
   has no suggestion state.
6. **Given** a custom habit whose suggestion was decided, **When** the user suggests it again, **Then** a new
   waiting suggestion is sent with the habit's current fields, and its state is "Suggested" again [D-2].
7. **Given** another user's custom habit, a catalog habit's identifier or an unknown identifier, **When** the user
   suggests it, **Then** the result is "This custom habit does not exist." and nothing is sent.
8. **Given** an administrator, **When** they suggest any identifier, **Then** the result is "Custom habits are for
   registered users."; **given** an anonymous visitor, the result is "You are not signed in.".
9. *(page)* **Given** a registered user on "My custom habits" or editing a custom habit, **When** they choose
   "Suggest for catalog", **Then** the SuggestDialog opens with the habit's name, the privacy text and the optional
   message, and "Send suggestion" sends it; the card then shows the Tag "Suggested" and no "Suggest for catalog"
   action while it waits.

---

### User Story 2 - Review the suggestion queue (Priority: P1)

An administrator opens the Suggestions tab and sees the waiting suggestions oldest first. For the current one they
see when it was sent, the person's optional message and the habit's fields, but nothing of the person's private
tracking: no goals, records, notes, and not whether any goal uses the habit.

**Why this priority**: The administrator half of SPEC §4 and §8; without the queue no suggestion can be decided.

**Independent Test**: Two users suggest custom habits at different times; the administrator's queue lists both,
oldest first, each with its fields, message and date, and with no private data.

**Acceptance Scenarios**:

1. **Given** suggestions sent at 09:00 and at 10:00 on 1 December, **When** the administrator lists the queue,
   **Then** both are listed, the 09:00 one first, each with its name, category, intent, icon, description,
   message (or none) and date.
2. **Given** a waiting suggestion, **When** the administrator reads it, **Then** the result carries only those
   fields, the message, the date and the sender: the account's name when it has one, otherwise its email
   [D-1]; never the custom habit's identifier, its
   goals, records, notes, consistency, or whether goals use it [D-1].
3. **Given** a suggestion that was decided, **When** the administrator lists the queue, **Then** it is not listed
   there; it is listed in the history instead (US2-AS9).
4. **Given** a user who edits their custom habit after suggesting it, **When** the administrator reads the
   suggestion, **Then** it shows the fields as they were when it was sent [D-2].
5. **Given** a user who deletes their custom habit while its suggestion waits, **When** the administrator lists
   the queue, **Then** the suggestion is no longer listed [D-2].
6. **Given** a registered user, **When** they list or read the queue, **Then** the result is "Only administrators
   can manage the catalog."; **given** an anonymous visitor, "You are not signed in.".
7. **Given** an identifier that belongs to no waiting suggestion, **When** the administrator reads it, **Then** the
   result is "This suggestion is not waiting for review.".
8. *(page)* **Given** an administrator on `/admin`, **Then** Tabs "Catalog" and "Suggestions" are shown, the
   Suggestions tab with the count of waiting suggestions; an empty queue shows the EmptyState "No suggestions
   waiting".
9. **Given** suggestions published on 2 December, saved as draft on 3 December and rejected with the reason "Too
   close to Swimming." on 4 December, **When** the administrator lists the history, **Then** all three are listed,
   the 4 December one first, each with its fields as sent, the sender (D-1), the message, the date sent, the
   decision ("Published in catalog", "Accepted" or "Not accepted"), the date decided and, for the rejection, the
   reason [D-4].
10. **Given** a decided suggestion whose custom habit the user later deletes, **When** the administrator lists the
    history, **Then** it is still listed, unchanged [D-4]; a suggestion deleted with its custom habit while waiting (FR-005) is in
    neither the queue nor the history.
11. **Given** a registered user or an anonymous visitor, **When** they list the history, **Then** the result is
    "Only administrators can manage the catalog." or "You are not signed in.".

---

### User Story 3 - Approve, save as draft or reject (Priority: P1)

The administrator may edit the suggested name, category, description, intent and icon, and add suggested starting
goals, then either publishes a new catalog habit, saves it as a Draft catalog habit to finish later, or rejects
the suggestion with an optional reason. Publishing creates an independent catalog habit: the person's custom
habit, goals and community figures are not changed or linked.

**Why this priority**: The decision is the outcome SPEC §4 requires; without it suggestions only pile up.

**Independent Test**: The administrator approves a suggestion with an edited name; a new Published catalog habit
with that name appears in the catalog with no goals, the suggester's custom habit and goal are unchanged, and the
suggestion leaves the queue.

**Acceptance Scenarios**:

1. **Given** a waiting suggestion "Cold shower", **When** the administrator approves and publishes it with the
   name changed to "Cold showers" and one suggested starting goal (Build, yes/no, 1 time per day, marked for
   the card; its text is "once a day"), **Then** a Published catalog habit
   "Cold showers" with those fields exists, the suggestion leaves the queue, and the suggester's custom habit
   shows the state "Published in catalog" [D-3].
2. **Given** that approval, **When** the suggester reads their custom habit and their goal on it, **Then** both are
   unchanged: the goal is still based on the custom habit, not the new catalog habit, and the custom habit is
   still private.
3. **Given** that approval, **When** anyone reads the new catalog habit, **Then** it shows nothing about who
   suggested it, and it has no goals ("N goals" counts only goals based on it).
4. **Given** that approval, **When** the community figures are read, **Then** the suggester's goal on the custom
   habit still does not count for the new catalog habit or for their band (ADR 0028).
5. **Given** a waiting suggestion, **When** the administrator saves it as a draft, **Then** a Draft catalog habit
   with the given fields exists, not in the public catalog, the suggestion leaves the queue, and the suggester's
   custom habit shows the state "Accepted" [D-3].
6. **Given** a waiting suggestion, **When** the administrator rejects it with the reason "Too close to Swimming.",
   **Then** no catalog habit is created, the suggestion leaves the queue, and the suggester's custom habit shows
   "Not accepted" with the reason "Too close to Swimming." [D-3]; a rejection with no reason shows "Not
   accepted" alone.
7. **Given** a rejection with no reason, or a reason of only spaces, **Then** it is rejected with no reason; a
   reason of 501 characters after trimming gives "The reason can have at most 500 characters." and nothing
   changes.
8. **Given** approval or save as draft with a name that a catalog habit in any state already has (ignoring
   case), **Then** the result is "A catalog habit with this name already exists.", nothing is created and the
   suggestion stays waiting.
9. **Given** approval or save as draft with a field that fails the catalog checks (for example an empty name, or
   two suggested starting goals and none marked), **Then** the result is that check's text (slice 2 FR-005 to
   FR-007), nothing is created and the suggestion stays waiting.
10. **Given** a suggestion that was decided, or whose custom habit was deleted, **When** the administrator
    approves, saves or rejects it, **Then** the result is "This suggestion is not waiting for review." and nothing
    changes.
11. **Given** a registered user or an anonymous visitor, **When** they approve, save or reject, **Then** the
    result is "Only administrators can manage the catalog." or "You are not signed in." and nothing changes.
12. *(page)* **Given** the review form, **Then** it always states "Publishing creates a new, independent catalog
    habit. The person's custom habit and goals are not changed or linked.", and Reject asks for an optional reason
    in a Dialog before it acts.

---

### User Story 4 - Privacy of suggestions (Priority: P1)

A suggestion is the only path from a private custom habit to an administrator. Only what the dialog lists
reaches the administrator (the five habit fields, the message, and the sender's account name or email);
nothing reaches the public before an administrator publishes; and no other registered user or visitor ever sees
a suggestion, its state, message or reason (FR-021).

**Why this priority**: Constitution III; this slice opens the one crossing of the private boundary.

**Independent Test**: The negative tests of SC-003 pass (for the queue, deciding and history use cases: a
registered user, an anonymous visitor, and no private data outside ADR 0031's exception), and no catalog result
ever contains a waiting or rejected suggestion.

**Acceptance Scenarios**:

1. **Given** a waiting suggestion, **When** anyone browses or searches the catalog, or reads catalog details,
   **Then** the suggestion does not appear, and the administrator's catalog list does not contain it either.
2. **Given** user A's suggestion, **When** user B lists their custom habits, **Then** B sees nothing of it; no use
   case gives B A's suggestion state or message.
3. **Given** a decided suggestion, **When** the administrator lists the history, **Then** it carries the
   suggestion's copied fields, the sender's name or email, the message and the decision, but no custom habit
   identifier, goal, record, note or figure of the sender [D-4].
4. **Given** an administrator, **When** they use any custom-habit use case with the suggested habit's identifier,
   **Then** the result is still "Custom habits are for registered users." (slice 2 FR-025).

---

### User Story 5 - Demo suggestions (Priority: P3)

A reviewer signed in as the administrator finds waiting suggestions in the queue, and a demo user finds custom
habits in each suggestion state, without anyone having to send one first (SPEC §10).

**Why this priority**: Demonstrability (constitution VI); the flow works without it.

**Independent Test**: After demo suggestion loading on a reset database, the queue and the history hold exactly
FR-030's demo suggestions, the catalog includes its catalog habits next to the seed catalog, and `demo16` to `demo18`'s custom habits show all four
suggestion states.

**Acceptance Scenarios**:

1. *(reset database)* **Given** a reset database after the earlier demo tasks and a valid demo password, **When**
   demo suggestion loading runs at the run time T, **Then** its results are "created", "demo custom habits added"
   and "demo suggestions added" for each of `demo16@example.com`, `demo17@example.com` and `demo18@example.com`
   [D-5].
2. *(reset database)* **Given** that run, **When** the administrator lists the queue, **Then** it holds exactly
   "No phone in bed" (T − 3 days, no message), "Gratitude notes" (T − 2 days, no message) and "Cold shower"
   (T − 1 day, the message "Many of my friends try this; it would be good to have it ready."), in that order,
   with the fields of FR-030; **when** they read each one, the sender is "Demo Ivo", `demo17@example.com` and
   "Demo Hana".
3. *(reset database)* **Given** that run, **When** the administrator lists the history, **Then** it holds exactly
   "Night jogging" ("Not accepted", decided T − 5 days, reason "Too close to Walking."), "Plant care"
   ("Accepted", decided T − 7 days) and "Stretch breaks" ("Published in catalog", decided T − 9 days), in that
   order.
4. *(reset database)* **Given** that run, **When** anyone browses the catalog, **Then** it includes the Published
   catalog habit "Stretch breaks" (Body, Build, `person-standing`) with no suggested starting goal; the
   administrator's catalog list also has the Draft "Plant care" (Home, Build, `sprout`); no catalog habit "Night
   jogging", "Cold shower", "Gratitude notes" or "No phone in bed" exists.
5. *(reset database)* **Given** that run, **When** `demo16@example.com`, `demo17@example.com` and
   `demo18@example.com` list their custom habits, **Then** "Cold shower" shows "Suggested" and "Stretch breaks"
   "Published in catalog"; "Gratitude notes" "Suggested" and "Plant care" "Accepted"; "No phone in bed"
   "Suggested" and "Night jogging" "Not accepted" with the reason "Too close to Walking.".
6. *(reset database)* **Given** that run, **When** it runs again, **Then** each of the three emails gets "already
   exists", and nothing is added or changed.
7. *(reset database)* **Given** an account `demo17@example.com` that already existed before the run, **Then** it
   gets "already exists", none of its data is read or changed, no suggestion or catalog habit of it is created,
   and the other two accounts are still created with theirs (ADR 0013).
8. *(reset database)* **Given** a catalog habit "Plant care" that already exists before the run, **Then**
   `demo17@example.com` gets "catalog habit name already taken" and nothing of it is stored, and the other two
   accounts are still created with theirs.
9. *(reset database)* **Given** no demo password, or one that does not meet the password rule, **Then** the
   result is "no demo password configured" or "demo password does not meet the password rule" and nothing is
   created.
10. *(reset database)* **Given** that run, **Then** `demo1@example.com` to `demo15@example.com` have no
    suggestion and their custom habits have no suggestion state.

### Edge Cases

- The user renames the custom habit after a suggestion was approved: the catalog habit keeps its own name; the
  two are independent.
- The administrator publishes a suggestion whose custom habit the user deletes a moment later: the catalog habit
  stays; the user's suggestion state goes with the deleted habit.
- A custom habit whose name equals a catalog habit's name can be suggested; the administrator gets the name
  refusal on approval and can rename it or reject.
- The same habit idea suggested by two users: two independent waiting suggestions; approving one makes the other
  meet the name refusal unless renamed.
- A suggestion's date is the supplied time; two with the same time are ordered by when they were stored.
- A user whose custom habit is in use by goals suggests it: allowed, and the goals stay on the custom habit.
- An administrator approves from a stale page after another administrator decided it: "This suggestion is not
  waiting for review.".
- A message or reason with line breaks: kept as entered after trimming at the ends.

## Requirements *(mandatory)*

### Functional Requirements (application behaviour, on the AC surface)

**Suggesting (registered users, own custom habits only)**

- **FR-001**: A registered user MUST be able to suggest one of their own custom habits for the catalog, with an
  optional message. The suggestion MUST carry a copy of the habit's name, description, category, intent and icon
  as they are at the supplied time, the trimmed message (empty means none), and the supplied time as its date.
  Nothing else of the account is copied: no goal, record, note, figure or the habit's identifier is visible to
  administrators.
- **FR-002**: The message MUST have at most 500 characters after trimming; a longer one gives "The message can
  have at most 500 characters.".
- **FR-003**: A custom habit MUST have at most one waiting suggestion at a time; suggesting it while one waits
  gives "This custom habit is already waiting for review.". After a decision it may be suggested again, which
  sends a new suggestion with its current fields [D-2].
- **FR-004**: Suggesting MUST NOT change the custom habit, its goals or their figures.
- **FR-005**: Editing a custom habit MUST NOT change a suggestion already sent. Deleting a custom habit MUST
  delete its waiting suggestion, with its copy and message, so that it leaves the queue and is kept nowhere
  [D-2]. Its decided suggestions stay in the administrators' history (FR-017, ADR 0031); the deleted habit has no
  suggestion state anywhere.
- **FR-006**: Listing and reading the user's custom habits MUST give each one's suggestion state: none,
  "Suggested" (a waiting suggestion), or the state of its latest decided suggestion: "Published in catalog"
  (Approve and publish), "Accepted" (Save as draft) or "Not accepted" (Reject), the last with the reason when one
  was given [D-3]. A later edit, publish or unpublish of the catalog habit does not change this state.
- **FR-007**: Suggesting MUST give one result, checking in this order: (1) an anonymous visitor "You are not
  signed in."; (2) an administrator "Custom habits are for registered users."; (3) an identifier that is not one
  of the acting user's custom habits "This custom habit does not exist."; (4) the message length (FR-002); (5) a
  waiting suggestion (FR-003).

**The queue (administrators only)**

- **FR-010**: An administrator MUST be able to list the waiting suggestions, oldest first (by date, then by the
  order stored), with each one's fields of FR-001, its message and date, and the number of waiting suggestions;
  and read one waiting suggestion with the same content, plus the sender: the account's name (slice 4) when it
  has one at the read, otherwise its email [D-1]. Nothing else of the account is returned.
- **FR-011**: Decided suggestions MUST NOT be in the queue, and a deleted one (FR-005) exists nowhere. Reading as
  waiting or deciding an identifier that belongs to no waiting suggestion gives "This suggestion is not waiting
  for review.".

**Deciding (administrators only)**

- **FR-012**: An administrator MUST be able to decide a waiting suggestion in one of three ways:
  - **Approve and publish**: with catalog habit fields (FR-001's five fields, which the review form starts from
    the suggestion's, and 0 to 5 suggested starting goals, which it starts with none) that the administrator may
    edit; creates a new Published catalog habit with them.
  - **Save as draft**: with the same fields; creates a new Draft catalog habit with them, which the administrator
    can finish and publish later through catalog administration (slice 2).
  - **Reject**: with only an optional reason of at most 500 characters after trimming ("The reason can have at
    most 500 characters."); takes no catalog habit fields and creates no catalog habit.
- **FR-013**: Approve and Save as draft MUST apply the catalog habit field checks and name uniqueness of slice 2
  FR-005 to FR-007 and FR-004, with their texts; on a refusal nothing is created and the suggestion stays
  waiting.
- **FR-014**: A catalog habit created from a suggestion MUST be independent (SPEC §4): it carries no link that
  any user, visitor or catalog result can see to the suggester, their account, their custom habit or their goals;
  no goal is moved to it; the custom habit stays private and unchanged; community figures are unchanged
  (ADR 0028). Later edits of either one do not change the other.
- **FR-015**: A decision MUST end the suggestion's waiting; it leaves the queue at once and the suggester's
  custom habit shows its decided state (FR-006) on the next read.
- **FR-016**: Every queue and deciding use case MUST give one result, checking in this order: (1) an anonymous
  visitor "You are not signed in."; (2) a registered user "Only administrators can manage the catalog."; (3) the
  identifier (FR-011); (4) for Reject the reason length, for Approve and Save as draft FR-013.

**History (administrators only)**

- **FR-017**: An administrator MUST be able to list the history of decided suggestions, latest decision first (by
  date decided, then by the order stored), each with its FR-001 fields as sent, the sender (as in FR-010), the
  message, the date sent, the decision ("Published in catalog", "Accepted" or "Not accepted"), the date decided
  and the reason when given [D-4]. A decided suggestion stays in the history, unchanged, when its custom habit is
  later edited or deleted. A suggestion deleted while waiting (FR-005) never enters the history. Listing the
  history gives one result, checking FR-016 (1) and (2).

**Privacy**

- **FR-020**: No catalog result (browsing, search, details, Home preview, the administrator's catalog list)
  MUST contain a suggestion that has not been turned into a catalog habit, and a catalog habit created from one
  appears only as that catalog habit.
- **FR-021**: A suggestion's state, message and reason MUST NOT be returned to another registered user or a
  visitor by any use case. The owner gets the state and reason through their own custom habits (FR-006);
  administrators get the message, decision and reason only through the queue and the history (FR-010, FR-017).
- **FR-022**: The administrator MUST get no custom habit, goal, record, note or figure of the suggester through
  any suggestion use case (slice 1 FR-015).

**Demonstration data (demo loading, an operator capability)**

- **FR-030**: *Demo suggestion loading* is a new operator capability that runs after demo community loading
  (ADR 0032) [D-5]. Demo loading and the five later demo tasks MUST stay exactly as slices 1 to 9 specify them, so
  that F001 to F010 stay locked and unchanged. It MUST take the demo password as demo loading does ("no demo
  password configured", "demo password does not meet the password rule", creating nothing in both cases). With a
  valid password it creates, one by one, the three accounts below, registered users with the demo password and
  the installation's default time zone (result "created" for each). An existing account of one of those emails is
  left unchanged (result "already exists", ignoring case; none of its data is read or changed, ADR 0013), and the
  others are still created. Each new account gets, as one unit with the account, its custom habits, its
  suggestions and the catalog habits its decided suggestions created; when a catalog habit (any state) already
  has one of the names that account's decisions would create (FR-004 comparison), that account is not created at
  all (result "catalog habit name already taken" for its email; nothing of it is stored), and the others are
  still created. Facts are stored directly: the users' limits do not apply to this task. "T − k days" is the
  instant exactly k days before the run time T. For each created account the results are "created", "demo custom
  habits added" and "demo suggestions added"; they name the demo email but never a habit, message or reason.

  | Account (account name) | Custom habit: category, intent, icon, description | Suggestion |
  |---|---|---|
  | `demo16@example.com` ("Demo Hana") | "Cold shower": Body, Build, `droplet`, "At least 1 minute of cold water at the end of a shower." | waiting, sent T − 1 day, message "Many of my friends try this; it would be good to have it ready." |
  | | "Stretch breaks": Body, Build, `person-standing`, "A few minutes of stretching after each hour at a desk." | sent T − 10 days, message "Useful for anyone who works at a desk.", approved and published T − 9 days with its fields unchanged and no suggested starting goal |
  | `demo17@example.com` (no account name) | "Gratitude notes": Mind, Build, `pen-line`, "Write down three things you are grateful for." | waiting, sent T − 2 days, no message |
  | | "Plant care": Home, Build, `sprout`, no description | sent T − 8 days, no message, saved as draft T − 7 days with its fields unchanged and no suggested starting goal |
  | `demo18@example.com` ("Demo Ivo") | "No phone in bed": Health, Reduce, `smartphone`, "Leave the phone outside the bedroom at night." | waiting, sent T − 3 days, no message |
  | | "Night jogging": Body, Build, `footprints`, "A short run after dark." | sent T − 6 days, no message, rejected T − 5 days with the reason "Too close to Walking." |

  The custom habits have no goals. Account names start with "Demo" so that they are visibly synthetic.

### Host, page and integration requirements (outside the AC surface)

- **HP-001**: The custom-habit card on "My custom habits" (`/custom-habits`), the custom-habit row on the Profile
  "Custom habits" tab (`/profile?tab=custom-habits`, `design/pages/PageProfile`), and the custom habit edit page
  (`/custom-habits/{id}`) MUST add the ghost action "Suggest for catalog" (accessible name with the habit's name)
  when the habit has no waiting suggestion, and show the suggestion state as a Tag with its word ("Suggested",
  "Published in catalog", "Accepted", "Not accepted"), with the reason under a "Not accepted" Tag when there is
  one; never colour alone (`components/HabitCard`, `PageCustomHabit`).
- **HP-002**: "Suggest for catalog" MUST open the SuggestDialog (`components/SuggestDialog`): title "Suggest for
  catalog", the line "Custom habit · {name}", the privacy text naming what is sent (the habit's name, description,
  category, intent and icon, the message, and that administrators see who sent it: the account name, or the email
  when there is none) and that goals, records and notes stay private and unchanged, the optional "Why is it useful for others?" TextArea, primary "Send
  suggestion" and secondary "Cancel"; refusals under the field; focus moves into the Dialog, Esc and × close
  it, focus returns to the action.
- **HP-003**: The custom habit page's privacy card MUST add the line about Suggest for catalog, saying that only
  what a suggestion sends reaches administrators, with the sender's account name or email.
- **HP-004**: The Admin page MUST become link Tabs "Catalog" (`/admin`, with its count) and "Suggestions"
  (`/admin/suggestions`, with the count of waiting suggestions), under the neutral privacy Notice
  (`design/pages/PageAdmin`).
- **HP-005**: The Suggestions tab MUST show the queue on the left, oldest first, with the current one
  highlighted, and the review form on the right: date, the sender's name or email (D-1), the message as a quote, editable name,
  category, description, intent, icon and suggested starting goals, the independence statement, primary
  "Approve & publish", secondary "Save as draft" and danger "Reject" with a Dialog for the optional reason
  (`design/pages/PageAdminSuggestions`). Empty queue: EmptyState "No suggestions waiting". Below the queue and
  the review form, a read-only "Decided" section (DataTable) shows the history of FR-017, with the decision as a
  Tag with its word and the reason in its row; empty: EmptyState "No decided suggestions".
- **HP-006**: Every route of this slice MUST be authorized as its use cases are: the Suggestions tab for
  administrators only, the Suggest action for registered users only; a visitor is sent to sign in, a registered
  user on the admin address gets the existing refusal page.
- **HP-007**: Integration tests MUST cover suggesting, the queue, the three decisions, the history, deletion on
  delete, and the privacy negatives of SC-003 (constitution III with ADR 0031's recorded deviation), against SQL
  Server; a migration adds the suggestion storage.
- **HP-008**: The host MUST run demo suggestion loading as the eighth startup task, after demo community loading,
  log its results as the earlier demo tasks' are, and the deployment's success check MUST also require its result
  (ADR 0032, ADR 0015). A fault is logged without secrets and does not stop the start. The daily scheduled
  refresh re-creates `demo16` to `demo18` with the rest of the demo data, so the dates stay relative.
- **HP-009**: The hosted demo's smoke check (`tools/HT.SmokeCheck`) MUST also check (check 11): (1) as an
  anonymous visitor, that the catalog lists "Stretch breaks" and not "Plant care" or "Night jogging"; (2) signed in
  as each of `demo16@example.com`, `demo17@example.com` and `demo18@example.com` with the demo password, as check
  10 signs in, that "My custom habits" shows each of their custom habits with the suggestion Tag FR-030 gives,
  and "Too close to Walking." under "Night jogging"'s "Not accepted". The texts come from the Application's demo
  data and suggestion texts, not typed in the tool. Every data parameter of demo suggestion loading's port gets its
  `SmokeCheckCoverage` entry naming the part of check 11 that verifies it, and the port is added to the coverage
  test's list (slice 3 "Coverage rule"); (3) signed in as the configured administrator, as check 4 signs in, that
  `/admin/suggestions` lists the three waiting suggestions oldest first with "Demo Hana" as the sender of "Cold
  shower" and its message, and that the "Decided" section lists "Night jogging", "Plant care" and "Stretch
  breaks" with their decisions. Part 3 is what verifies the account names, messages, dates and decisions.
- **HP-010**: Integration tests against SQL Server MUST show that two decisions on the same waiting suggestion at
  the same moment leave exactly one decision and at most one catalog habit from it, the other getting "This
  suggestion is not waiting for review."; and that two "Suggest" calls on the same custom habit at the same
  moment leave exactly one waiting suggestion, the other getting "This custom habit is already waiting for
  review.". The database settles both, not only a read before the write.
- **HP-011**: The account name's help text on Register and on the Profile Account tab (`NameForm`), "Only you can
  see it. Home uses it to greet you.", MUST become "Home uses it to greet you. Administrators see it only on habits
  you suggest for the catalog." (ADR 0031). The custom-habit empty state "Only you can see it." stays: a custom
  habit itself stays private.
- **HP-012**: The Privacy page (`/privacy`, `design/pages/PagePrivacy`) MUST say what administrators can see of
  a suggestion: its card "What administrators can see" adds that they see the habits you suggest for the
  catalog, with your message and your account name (or email), and the private-data card keeps "Only you can see
  them" for goals, records, notes and custom habits, adding "unless you suggest a custom habit for the catalog".
- **HP-013**: Logs, exception messages and error pages MUST NOT contain custom-habit names, suggestion messages or
  reject reasons (constitution III), also for suggestion use cases, their store-level refusals (HP-010) and demo
  suggestion loading.

### Earlier requirements and tests this slice changes

- Slice 4 FR-028 and US11-AS7 ("no use case gives [the account name] to another account, administrators
  included") gain one exception: the sender administrators see on habit suggestions (D-1, ADR 0031). Locked F004
  AC-090 checks only another registered user's profile read and stays true and unchanged. CONTEXT.md "Account
  name" and "Custom habit" carry the exception.
- Slice 1 FR-015 (no access to any other account's private data) and slice 2 FR-021 and FR-025 (no custom habit
  of another account; none for administrators) gain the same single exception (ADR 0031). The custom-habit use
  cases themselves still refuse administrators; locked F001 and F002 criteria stay unchanged.
- Constitution III (an administrator-negative test on every use case that reads private data): the queue and
  history use cases give administrators the exception by design, so they have no administrator-negative test for
  it; their negatives are another registered user and an anonymous visitor (FR-016, FR-017) and the absence of
  any other private data (FR-022). This deviation follows from the owner's D-1 answer, and the owner confirmed its recorded scope on
  2026-12-04 (ADR 0031); the plan lists it
  in its Constitution Check. Every other use case keeps its administrator-negative test (SC-003).
- Startup tasks and smoke check (slice 9 HP-009, HP-012): extended by HP-008 and HP-009. The host's startup and
  smoke-check tests that compare "Demo " lines, check names, coverage counts (`CoverageTests`) and the coverage
  test's port list exactly change to expect demo suggestion loading after demo community loading.
- The Profile "Custom habits" tab UI tests change for its Tag and action (HP-001), and `PrivacyTests` for the
  Privacy page's two cards (HP-012).
- The name help "Only you can see it. Home uses it to greet you." on Register and Profile (from
  `design/pages/PageRegister` and `PageProfile`, built in slice 4 as `NameForm.Help`) changes to HP-011's text; the UI tests that assert it (`RegisterFormTests`, `ProfilePageTests`) change.
  No locked acceptance criterion checks that text.
- Slice 1 FR-012 (account details, the email, returned only to the signed-in account) gains the same single
  exception (ADR 0031): the sender's email for an account without a name.
- Constitution III's first bullet (use cases on private data scope their queries to the owner): the queue and
  history use cases read across all senders by design, and look up a suggestion by its identifier for the acting
  administrator. Recorded with the second bullet as one deviation in ADR 0031; the plan lists both in its
  Constitution Check and Complexity Tracking, as slices 7 and 9 did for theirs.
- Slice 2's Admin page without Tabs (`PageAdmin` "Slice 2 state") becomes the tabbed page; slice 2's host and
  bUnit tests that assert "no Tabs" change accordingly.
- Slice 2 and 4's custom-habit card and page ("no Suggest for catalog") gain the action and Tag; their bUnit tests
  change accordingly. No locked acceptance criterion of F001 to F010 changes: demo suggestions come from a new
  demo task (D-5).

### Design changes before build

Constitution IV: `design/` changes first where this spec differs from it.

- `components/SuggestDialog.md` names name, description, category and intent, and its `.html` preview names no
  fields; both name the five fields this spec sends, the icon included (D-6), and that administrators see the
  sender's account name or email (D-1, HP-002).
- `pages/PageCustomHabit.html`'s slice 10 privacy line ("Later you can Suggest for catalog. An admin may publish
  an independent copy; your habit and goals stay private.") names no sender; it adds the account name or email
  (HP-003).
- `pages/PagePrivacy`'s cards "What administrators can see" and the private-data card change as HP-012 says.
- `pages/PageRegister` and `pages/PageProfile` give the name help "Only you can see it. Home uses it to greet
  you."; it becomes HP-011's text.
- `pages/PageAdminSuggestions.html` lists the queue newest first (29, 28, 25 Oct) under "oldest first"; the
  preview follows FR-010's oldest first.
- `components/HabitCard` and `pages/PageCustomHabit` (and `pages/PageProfile`'s Custom habits tab) gain a slice 10
  state: "Suggest for catalog" and the suggestion Tag after the "Private" Tag, with the reason under "Not
  accepted" (HP-001).
- `pages/PageAdminSuggestions` gains the Reject reason Dialog (title "Reject this suggestion?", the optional
  reason TextArea, danger "Reject" and secondary "Cancel") and the "Decided" section (HP-005), and `pages/PageAdmin`
  gains the Tabs with their addresses (HP-004).
- `pages/PageAdminSuggestions` shows the heading "Review suggestion" with the line "from Bohdan · 29 Oct"; D-1
  keeps the account name there, and shows the email for an account without a name.
- `pages/PageAdminSuggestions.md` says Save as draft "creates an unpublished catalog habit"; it creates a Draft
  catalog habit (FR-012), since Unpublished means taken out after being published (slice 2 FR-011).
- `components/SuggestDialog.md` says it sends the habit "as a catalog suggestion"; that phrase is the New goal
  page's text for a suggested starting goal, so it becomes "as a habit suggestion" (constitution I).
- `pages/PageAdminSuggestions` shows only the waiting queue; D-4 adds the read-only "Decided" history list.
- `pages/PageAdminSuggestions` shows one "Suggested starting goal (optional)" field; this spec allows 0 to 5, as
  the catalog habit form does (D-7), and adds the icon picker.
- `components/SuggestDialog` names the Tags "Suggested", "Published in catalog", "Not accepted"; D-3 adds "Accepted"
  for Save as draft and shows the reject reason with "Not accepted".

### Key Entities

- **Habit suggestion** (CONTEXT.md; "suggestion" in this spec): a copy of a custom habit's name, description,
  category, intent and icon, the optional message, the date sent, the owning account and custom habit
  (administrators see only the sender's name or email, D-1), its state (waiting, published, saved as draft,
  rejected), the date decided and, when rejected, the optional reason. A waiting one is deleted with its custom
  habit; decided ones are kept for the administrators' history (D-4). NOT a suggested starting goal, whose New
  goal page text reads "Catalog suggestion: …".
- **Catalog habit** (slice 2): created by Approve (Published) or Save as draft (Draft); independent of the
  suggestion's custom habit.
- **Custom habit** (slice 2): gains a derived suggestion state from its latest suggestion.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A registered user can suggest a custom habit in at most two actions from "My custom habits".
- **SC-002**: An administrator can decide a waiting suggestion, from opening the Suggestions tab, in at most three
  actions when no field needs editing.
- **SC-003**: 100% of suggestion use cases pass their negative tests: the suggesting use case for an
  administrator, another registered user's habit and an anonymous visitor; the queue, deciding and history use
  cases for a registered user and an anonymous visitor, and for the absence of every private datum outside
  ADR 0031's exception (the recorded constitution III deviation).
- **SC-004**: After any decision, the suggester's custom habit, goals and community figures are identical to
  before, in every test that checks them.
- **SC-005**: No catalog result, in any test, contains a suggestion that was not turned into a catalog habit.
- **SC-006**: A reviewer of the hosted demo finds three waiting suggestions, three decided ones in the history,
  and custom habits in each of the four suggestion states, without sending one first (FR-030).

## Decisions due before acceptance criteria

The roadmap names no product decision for this slice; SPEC §11 has none about suggestions. This spec raises D-1
to D-7. The owner answered D-1 to D-3 on 2026-12-04 (see `## Clarifications`); D-4 to D-7 were answered in `/speckit-clarify` on
2026-12-04. D-1 and D-4 are recorded in [ADR 0031](../../docs/adr/0031-habit-suggestion-sender.md), D-5 in
[ADR 0032](../../docs/adr/0032-demo-suggestion-loading.md).

- **D-1** (FR-010, US2-AS2, HP-005): what the administrator learns about who sent a suggestion. Decided: the
  account's optional private name, or its email when it has none. Rejected: anonymous; email only. Accepted
  cost: the private name reaches administrators, for senders of waiting and decided suggestions (D-4). Recorded
  in ADR 0031, which amends slice 1 FR-012 and FR-015, slice 2 FR-021 and FR-025 and slice 4 FR-028.
- **D-2** (FR-003, FR-005, US1-AS4, AS6, US2-AS4, AS5): the suggestion's lifecycle against the custom habit.
  Decided: a copy taken when sent; editing the habit does not change it; deleting the habit withdraws a waiting
  one; one waiting suggestion per habit, and a new one may be sent after a decision. Rejected: keeping a deleted
  habit's suggestion in the queue; an explicit "Withdraw".
- **D-3** (FR-006, HP-001, US3-AS1, AS5, AS6): what the suggester sees after a decision. Decided: "Published in
  catalog", "Accepted" (Save as draft), or "Not accepted" with the reason when one was given. Rejected:
  "Suggested" until the draft is published (links the suggestion to the catalog habit); the reason for
  administrators only.
- **D-4** (FR-011, FR-017, US2-AS9 to AS11, US4-AS3): whether administrators see decided suggestions. Decided
  (owner, 2026-12-04): a full history with the sender and the message. Rejected: no history; a history without
  the sender and message. Accepted cost: the sender's name and message stay visible to administrators after the
  decision. Goes into the same ADR as D-1.
- **D-5** (FR-030, US5, HP-008): where demo suggestions are loaded. Decided (owner, 2026-12-04): a new demo task
  after the earlier ones (ADR 0032), that only acts for demo accounts it creates in the same run (`demo16` to
  `demo18`, Critic revision), so F001 to
  F010's locked demo criteria do not change (ADR 0013, ADR 0026). Rejected: extending slice 2's demo task; no
  demo suggestions.
- **D-6** (FR-001, HP-002, design): whether the suggestion carries the icon, which a catalog habit needs.
  Decided (owner, 2026-12-04): yes, and the SuggestDialog text names it. Rejected: the administrator picks one.
- **D-7** (FR-012, HP-005, design): how many suggested starting goals the review form allows. Decided (owner,
  2026-12-04): 0 to 5 with the slice 2 rules, for one set of catalog rules. Rejected: at most one; none.

## Assumptions

- Suggesting needs no approval of its own and sends no outbound message (no email, ADR 0009); the user sees the
  outcome only in the app.
- The suggestion's message and the reject reason are plain text, at most 500 characters each, like a habit
  description.
- There is no limit on how many different custom habits a user may suggest; misuse is handled by deactivation
  (slice 11).
- Approve with every field unchanged needs an icon and passes the field checks, because a custom habit already
  passed the same field checks; only the name uniqueness can refuse it.
- A catalog habit created by Save as draft is an ordinary Draft: it appears in the administrator's catalog list
  and is published, edited or unpublished there (slice 2).
- Several administrators may exist; the first decision wins and later ones get "This suggestion is not waiting
  for review.", also when they decide at the same moment (HP-010).
