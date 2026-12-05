# Critic pass 1: ac for 012-administration

**Verdict**: REVISE
**Date**: 2026-12-05
**Reviewed**: specs/012-administration/acceptance.md (no golden samples named)

## Notes

### MAJOR-1: The item's administrator is missing or is created after the catalog habit it must create
- **Where**: acceptance.md AC-010 (lines 322-332); AC-034 (lines 623-626), AC-035 (644-647), AC-049 (846-853), AC-055 (913-916), AC-056 (923-924), AC-057 (933-934), AC-058 (941-942), AC-060 (962-963).
- **Against**: acceptance.md Conventions, "Steps run in the order they are written" (line 8), and "Every catalog habit an item names was created and published by the item's administrator" (lines 83-84); "the administrator `a`" means administrator creation ran and sign-in succeeded (lines 42-44).
- **Reasoning**: AC-010 has no "the item's administrator" Given at all. Its Given still needs a catalog habit `ReadingX010`, which only the item's administrator can create, and its Then steps list and read feedback as that administrator. So the scenario has an acting user that was never created or signed in. In the other eight items, a Given that creates "a daily goal on `H`" comes before "And the item's administrator". Steps run in written order, so the catalog habit `H` would have to be created by an administrator who does not exist yet. A translator that reports inconsistencies instead of guessing cannot turn these items into `.feature` scenarios as written, so translation of nine items is blocked. AC-037 orders the steps correctly (the administrator is in step 2), which shows the intended order.

### MINOR-1: The admin-creation edge case is excluded for a false reason
- **Where**: acceptance.md, "Edge cases of spec.md with an item", lines 203-204 ("administrator creation with a deactivated registered user's email (spec.md does not restate that result's text)").
- **Against**: spec.md Edge Cases, lines 381-382, which quote the result: still gives "email belongs to a registered user" and changes nothing. Administrator creation is an operator capability that the AC conventions already call directly (line 42).
- **Reasoning**: spec.md gives the literal, and the capability is on the AC surface, so the case is testable and the stated reason is wrong. It also has security weight. Suppose an implementation's uniqueness check skipped deactivated accounts. It could then create an administrator over a deactivated registered user's email. No item would catch that.

### MINOR-2: FR-050's coverage note claims a time-zone check that does not discriminate, and leaves other demo properties unacknowledged
- **Where**: acceptance.md Coverage, FR-050 row (line 155: "The demo accounts' time zone is checked only through the registration month"); AC-062 (lines 980-981).
- **Against**: spec.md FR-050 (lines 493-495): time zone "Europe/Kyiv", registered 10 days before the run, no account name, no goals and no custom habits. acceptance.md line 120: T − 10 days = 2026-11-25T10:00:00Z.
- **Reasoning**: 2026-11-25T10:00Z falls in November 2026 in every IANA time zone (UTC−12 to UTC+14), so the registration month `November 2026` would pass with any time zone. The time zone is not checked at all, and the note says otherwise. FR-050's "no account name" and "no goals and no custom habits" are not checked by any item, and the coverage note doesn't list them as unchecked either.

### MINOR-3: The AC asserts mixed-case emails as exact values, and the FR-020 coverage note misstates the emails it uses
- **Where**: acceptance.md Coverage, FR-020 row (line 140: "checked only for emails written in lower case"); every suffixed email, e.g. AC-001 (line 215, "the sender email `fb-X001@example.com`"), AC-046 (`acc-a-X046@example.com`), AC-049 (line 856, "the email `anna-X049@example.com`"); the Accounts convention "the entry whose email is `x`" (lines 74-75).
- **Against**: slice 1 FR-003 (specs/001-accounts-and-access/spec.md lines 462-465: the account keeps its email in trimmed, lower-case form). The note itself says "the case an email is stored in is slice 1's". spec.md's "Earlier behaviour these tests use" restates only case-insensitive sign-in matching, not lower-case storage.
- **Reasoning**: Every email in the items has an upper-case `X` suffix, so the note's claim that the emails are lower case is false. If emails are stored in lower case, the list returns `anna-x049@example.com`, and an exact comparison with `anna-X049@example.com` fails. No convention says how sender emails and account emails are compared. Slice 11's AC used the same pattern, so this may work in practice, but the artifact leaves it unstated.

### MINOR-4: Two items assert values that are not concrete literals
- **Where**: acceptance.md AC-049 line 859 ("no row contains … a band or a consistency"); AC-059 line 956 ("Then taking part does not succeed").
- **Against**: Review rule 7 (every value a concrete literal); spec.md US4-AS4 (line 336: the name is refused as taken).
- **Reasoning**: In AC-049, "a band or a consistency" names no text to search for. Anna's goal (Yes on 2026-11-18 to 2026-11-25) would give a concrete band and figure under the AC's own rule (lines 109-112), but the item doesn't name them. AC-059 accepts any failure, so an implementation that refuses the name for some other reason would pass. spec.md doesn't restate slice 9's "name taken" text, so this item cannot discriminate the specified refusal.

### MINOR-5: AC-045's title claims a signed-in ordering check that no row exercises
- **Where**: acceptance.md AC-045 (lines 802-815), title "The signed-in, deactivated and administrator checks come before the unknown account".
- **Against**: spec.md FR-025 (lines 448-450), which puts "You are not signed in." first, before "This account does not exist."
- **Reasoning**: Both rows use a signed-in registered user. No item has the anonymous visitor act on an unknown account identifier. AC-043 uses existing targets, and AC-044 uses the administrator. So the anonymous-before-unknown order the title claims is not checked. FR-015's anonymous-before-unknown and deactivated-before-unknown orders for feedback are not checked either (AC-027 covers only the registered user).

### MINOR-6: AC-037 uses a step that the conventions do not define
- **Where**: acceptance.md AC-037 line 687 ("`olena-X037@example.com` reads the account name: "Olena X037"").
- **Against**: acceptance.md Conventions, "Catalog, goals and records" and "Accounts" (lines 36-99), which define no account-name read use case.
- **Reasoning**: Every other earlier-slice use case the items call is named in the conventions with its slice. This one isn't, so the translator and test writer have to guess which slice 4 use case is meant.

### MINOR-7: Reactivation's return is checked only on the bands
- **Where**: acceptance.md AC-058 (lines 939-947); Coverage rows FR-033 and US4-AS3.
- **Against**: spec.md SC-003 (lines 610-611: "the next read after reactivation includes it again", for every community view); FR-033 (line 474: "counts the account again").
- **Reasoning**: After a deactivation, AC-056 and AC-057 check the bands, the band summary and catalog habit performance. After a reactivation, only the bands are checked. An implementation could restore the bands but leave the account out of the band summary counts or a catalog habit's contributors, and it would pass.

### MINOR-8: The suggestion edge case is only partly covered
- **Where**: acceptance.md AC-054 (lines 899-909); "Edge cases of spec.md with an item" (lines 200-201).
- **Against**: spec.md Edge Cases, lines 373-374: a deactivated account's waiting suggestion "stays in the queue and can be decided; its decided ones stay in the history".
- **Reasoning**: AC-054 checks only that the waiting suggestion stays in the queue. No item decides a deactivated sender's suggestion or checks the history, but the edge-case list presents the case as covered.

## Summary
1 MAJOR, 8 MINOR. The criteria cover every FR, user-story scenario and success criterion at the AC level. The time-zone examples (Kyiv, Auckland, UTC) and the boundaries (1000/1001, 500/501, block timing, failure-count reset, the 5-contributor minimum) are correct and discriminate well. The blocking problem is the order of setup steps: AC-010 never creates its administrator, and eight items create a catalog-habit goal before the administrator who must publish that habit. Under the AC's own "steps run in the order they are written" rule, these items can't be translated as written. The MINOR notes are about coverage claims: a time-zone check that doesn't discriminate, an edge case excluded for a reason spec.md contradicts, and the unstated case of emails. The rest are two non-literal assertions, an undefined step and partial checks after reactivation.
