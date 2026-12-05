# 0034 — Deactivated accounts: refused by every use case that takes an acting user, and signed out

**Status:** Accepted, 2026-12-05. Owner choices in slice 11, `specs/012-administration`: spec D-4 and D-6
(Clarifications, Session 2026-12-05 (clarify)); the reading of D-6 as every use case that takes an acting user, the
catalog ones for every audience included (Critic revision 2026-12-05), was confirmed by the owner on 2026-12-05.
Amends [ADR 0004](0004-account-model.md) (the account model and session revalidation) and
[ADR 0005](0005-use-case-convention.md) (the refusals every use case for signed-in users makes). Keeps slice 1 FR-007
and FR-008 (every failed sign-in gives one text; the sign-in block) as they are.

## Context

- SPEC §8: deactivated accounts cannot use the app. ARCHITECTURE §4: deactivation must prevent continuing account
  access; session invalidation and revalidation are to be covered in planning and tests.
- ADR 0004 already revalidates sessions: the security-stamp validator runs on every page load, and an open interactive
  page is revalidated at least every 30 minutes. A page that is already open can call use cases until then.
- The acting user is built from the session (ADR 0005): an account identifier and its role. It says nothing about the
  account's state at the time of a call.
- Slice 1 FR-007 promises that a failed sign-in never reveals whether an email has an account.

## Options

For the use cases (D-6):

1. **Every use case that takes an acting user reads the acting account's stored state and refuses a deactivated
   one with "This account is deactivated." (chosen).** No action of a deactivated account succeeds, also from a page
   that is still open.
2. **Session revalidation alone.** Up to 30 minutes of access from an open page. Rejected by the owner.
3. **Refuse only the use cases that change data.** A deactivated account could still read. Rejected by the owner.

For sign-in (D-4):

1. **The deactivated notice only after the correct password, outside a sign-in block; the correct password resets
   the failure count (chosen).** The notice never reveals an account to someone who does not know its password.
2. **The notice for any password.** Rejected: it reveals that the email has an account.
3. **The notice after the correct password, but the count kept.** Rejected by the owner.

## Decision

- **The refusal.** Every use case that takes an acting user checks, right after "You are not signed in." where it has
  that check (always, or in some cases as for browsing only tracked habits), and first otherwise: when the acting
  user's account is deactivated in the store at the time of the call, the result is the named outcome `Deactivated`
  with "This account is deactivated.", and nothing is read or changed beyond the acting account itself. The use cases
  for every audience that take an acting user (catalog browsing and catalog habit details with the acting user's goal
  information) refuse it too; the use cases that take no acting user (the public catalog, the community views) are
  unaffected.
- **One check, one place.** The check is one internal Application helper over the account store port, which every
  service with use cases for an acting user calls. A reflection-driven integration test calls every such use case of
  every registered service with a deactivated acting user, so a later use case that forgets the check fails a test.
- **Sign-in.** Sign-in checks, in order: unknown email, blocked account or wrong password give "Email or password is
  not correct." and count failures as before; the correct password of a deactivated account gives "This account is
  deactivated. Contact the administrators.", resets the failure count and makes no acting user and no session;
  otherwise the account is signed in.
- **Sessions.** Deactivating renews the account's security stamp in the same statement, so ADR 0004's revalidation
  signs out every session of the account at its next page load, and an open interactive page within 30 minutes; the
  circuit's revalidation also fails for a deactivated account. Until then, the refusal above stops every use case
  the page calls. Reactivating renews nothing: the sessions that deactivation ended stay ended.
- **Operator capabilities** take no acting user and are unaffected.

## Consequences

- Every use case for an acting user costs one more primary-key read of the acting account, where it did not read the
  account already. Accepted at demo scale, as ADR 0004 accepted one lookup per request.
- Every result type of these use cases gains the named outcome `Deactivated`, appended to its outcome enum (compile-safe
  for the locked AC code, slice 7 research R-01). Locked criteria of F001 to F011 use active accounts only, so none
  changes.
- Four services that had no account store port gain a constructor that takes it; their earlier constructors stay for
  compile safety and are documented as skipping the check. The host and the tests compose the services through
  `AddHtApplication`, which uses the new constructors.
- The deactivated person never sees the reason (D-7); the sign-in notice is a fixed text.
