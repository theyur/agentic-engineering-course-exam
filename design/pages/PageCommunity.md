# PageCommunity

The full Community page: participation status, Consistency Bands with names, rules, and catalog habit performance.

- Notice at top: signed-in participant sees their public name and band + "Change in Profile"; non-participants see "Take part" (goes to Profile → Community); visitors see "Register and opt in to appear here".
- Left: BandList (alphabetical names, "+ N more"). Right: "How bands work" (30 days, 10 results minimum, own commitments, no ranks).
- Below: Catalog habit performance DataTable — band and contributor count, or "Insufficient community data" with fewer than 5 contributors (never the value).

## Slice 9 state

The last part of the preview shows the Community page as slice 9 builds it (HP-002, US4-AS4, US4-AS5, contracts/host.md "Community page", ADR 0008). The page is new in slice 9, at `/community`, for every audience: anonymous visitors, registered users and administrators. The read time in the preview is Mon 30 Nov 2026, 12:00.

Texts that disagreed with the spec were replaced in the full preview too: the first "How bands work" rule (it said "Your band is your consistency …", which names one goal's figure, D-2), the performance sentence ("Combined consistency …"), the "+ 5 more" link and the "+ 2 more" after three names (now the first 6 names and a "+ N more" button, `components/BandList.md`), and the performance table (now in name order, with "{n} contributors" and `th scope="col"`).

In order:

1. The page head: `heading-1` "Community" with "Last 30 days · only people who opted in" (`ht-muted`).
2. The Notice for the audience (`ht-notice`, US4-AS5), its text one whole text (no bold part), with its action on the right:
   - a participant in a band: "You take part as Anna K. · your band now: 90%+" with secondary "Change in Profile" (→ `/profile?tab=community`);
   - a participant in no band: "You take part as Bohdan · not in a band yet: you need at least 10 finalized results in the last 30 days." with secondary "Change in Profile";
   - a registered user who does not take part: "You do not take part." with primary "Take part" (→ `/profile?tab=community`);
   - an anonymous visitor: "Register and opt in to appear here." with primary "Register" (→ `/register`), as the visitor catalog's Notice;
   - an administrator: no Notice.
3. A two-column grid:
   - the card "Consistency Bands" with "{n} participants · names in alphabetical order" (`ht-card__sub`), n counting only participants in a band (the sum of the band summary; "1 participant · …" for one, "0 participants · …" for none), then the BandList (`components/BandList.md`, "Slice 9 state"): four rows in band order, each band's first 6 names and "+ N more" (`aria-expanded`, `aria-controls`), or "No one in this band yet.";
   - the card "How bands work" with four rules, each one whole text: "Your band shows how many of your finalized results were met over the last 30 days, across your goals on catalog habits." [D-2], "You need at least 10 finalized results in that time to appear.", "Bands show how well people keep their own commitments, not how hard those are.", "No ranks: names are listed alphabetically. Goals, records and notes are never shown.".
4. The section "Catalog habit performance": the sentence "Combined results of participants with goals based on each catalog habit. Shown only with 5 or more contributors." (`ht-muted`), then a DataTable (`table.ht-table`, `aria-label="Catalog habit performance"`) with the headers Catalog habit, Band, Contributors (`th scope="col"`). One row per Published catalog habit in name order [D-7]: the name in bold, the band in a `.ht-num` and "{n} contributors" from 5 contributors; "Insufficient community data" (`ht-muted`) and "fewer than 5" below. A habit with no contributor and one with 1 to 4 give the same row. With no Published catalog habit, a Card with "No catalog habits yet." (`ht-card__sub`) replaces the table.

Every text comes from `CommunityTexts` (HP-006). The page reads the community once per render (`GetCommunityAsync`), plus the acting user's participation for a registered user, and computes no band, qualification or minimum (HP-008). No percentage, result count, streak, email or goal of any participant appears.

Settled in the build (T061, T062):

- The Notice is `CommunityNotice` (`Components/Community`), given the role (none for an anonymous visitor) and the registered user's `ParticipationView`. A registered user whose participation read is refused (the account is gone after sign-in) has no view and gets no Notice, as an administrator.
- The preview's inline spacing is not copied: the Notice and the two-column grid sit in an `ht-stack`, and the performance section's sentence (`p.ht-muted`) and its table or "No catalog habits yet." card sit in another, so the page uses only `design/` tokens and `ht-` classes.
- A row's band cell is `.ht-num` when the view's `IsSufficient` is true and `.ht-muted` otherwise; the texts are the view's `BandText` and `ContributorsText`.
