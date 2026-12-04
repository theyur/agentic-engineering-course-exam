# 0031 — Habit suggestions: what administrators see of the sender, and the decision history

**Status:** Accepted, 2026-12-04. Owner choices in slice 10, `specs/011-suggest-for-catalog`: spec D-1
(Clarifications, Session 2026-12-04 (specify)) and D-4 (Session 2026-12-04 (clarify)). Amends, each with the
one exception below: slice 1 FR-012 (account details, including the email, are given only to the signed-in
account) and FR-015 (`specs/001-accounts-and-access`: "The administrator role MUST NOT grant access to any other
account's private data"); slice 4 FR-028 (`specs/004-goals`: "no use case gives [the account
name] to another account, administrators included"); slice 2 FR-021 and FR-025 (`specs/002-habit-catalog`: no use
case returns a custom habit of another account; an administrator gets no custom habit of any account); and the
CONTEXT.md entries "Account name" and "Custom habit". Records a deviation from constitution III's first two
bullets that follows from the owner's D-1 answer (see Consequences); the owner confirmed its recorded scope with
the spec's Critic revision on 2026-12-04. Keeps SPEC §3 and §8 (administrators have no access to private goals, activity logs,
journals or personal reports), SPEC §4 (publishing a suggestion does not publish the submitter's identity) and
[ADR 0028](0028-community-figures.md) as they are.

## Context

- SPEC §4 and §8: a registered user can "Suggest for catalog" a custom habit; an administrator approves, edits
  before publishing, or rejects it. Publishing creates an independent catalog habit and does not publish the
  submitter's identity or private data. SPEC does not say what the reviewing administrator may see.
- `design/pages/PageAdminSuggestions` shows the sender by name ("Review suggestion from Bohdan") and only the
  waiting queue.
- Slice 1 FR-015 denies administrators any other account's private data; slice 4 FR-028 makes the account name
  private, administrators included; slice 2 FR-025 gives administrators no custom habit. Constitution III asks for
  an administrator-negative test on every use case that reads private data. Locked F004 AC-090 checks that another
  registered user's profile read does not give the name; it says nothing about suggestion use cases.
- A suggestion is the only place where a private custom habit reaches an administrator.

## Options

For the sender (D-1):

1. **The account name, or the email when the account has no name (chosen).** Matches the design and lets an
   administrator recognise repeated misuse (deactivation is slice 11).
2. **Nothing: suggestions are anonymous to administrators.** The least exposure, but misuse cannot be traced to
   an account. Rejected.
3. **The email only.** No private name is exposed, but it does not match the design. Rejected.

For decided suggestions (D-4):

1. **A full history with the sender and the message (chosen).** Administrators can review earlier decisions.
2. **No history.** Rejected.
3. **A history without the sender and the message.** Rejected.

## Decision

- While a suggestion waits and after it is decided, the administrator's suggestion use cases give its sender as
  the account's name at the read, or its email when the account has no name. Nothing else of the account is given:
  no goal, record, note, figure, community state, or the custom habit's identifier.
- Decided suggestions (published, saved as draft, rejected) stay in an administrator-only history, latest decision
  first, with their copied fields, the sender, the message, the decision, its date and the reason. A decided
  suggestion stays there unchanged when its custom habit is later edited or deleted.
- A suggestion withdrawn by deleting its custom habit while it waits is removed with its copy and message; it never
  enters the history.
- No other use case gives the account name to another account. Visitors and other registered users never see a
  suggestion, its sender, its message or its reason.

## Consequences

- Accepted cost: an administrator sees an account's private name and the habit's copied fields for every
  suggestion it has sent, also after the decision and after the custom habit is deleted.
- The exception: the sender's account name (or email), and the copy of the custom habit's five fields with the
  message that the sender chose to send. Everything else stays as slice 1 FR-015 and slice 2 FR-025 say: an
  administrator gets no goal, record, note, figure or personal report of any account, and no custom habit itself
  (no custom-habit use case serves an administrator).
- Constitution III asks every use case that reads private data to scope its queries to the owner, with no lookup
  by identifier alone, and to have a negative test for an administrator. The administrator's queue and history use
  cases read the exception above across all senders, and look up a suggestion by its identifier for the acting
  administrator, by design, so they have no administrator-negative test for it; their negative tests are a
  registered user and an anonymous visitor, plus tests that no other private data is returned. Every other use
  case keeps the owner scope and its administrator-negative test. This is a recorded deviation: the slice's plan
  lists it in its Constitution Check and Complexity Tracking, as slices 7 and 9 did for theirs. Making it a rule of
  the constitution itself is the owner's call, through `/speckit-constitution`.
- The user is told before sending: the Suggest dialog says administrators see the sender's account name or email,
  and the account name's help text says administrators see it only on suggested habits (slice 10 HP-002, HP-011).
- Slice 1 FR-012 and FR-015, slice 2 FR-021 and FR-025, slice 4 FR-028 and CONTEXT.md "Account name" and "Custom habit"
  carry this exception. Locked F001, F002 and F004 criteria stay true and unchanged: they check only the earlier
  use cases (for example F004 AC-090, another registered user's profile read).
- Slice 11 (account administration) decides separately whether administrators see names elsewhere (roadmap
  decision on public display names and community states).
