# BandSummary

Four Consistency Bands with participant counts, used as the community preview on the visitor Home.

- Bands and limits are fixed: 90%+, 70%+, 50%+, Below 50% (rolling 30 days, at least 10 finalized evaluations).
- Always add the sentence: "people who opted in · names listed alphabetically, never ranked."
- Never show a rank number, a podium, "top", "best" or "leaderboard".

## Slice 9 state

The last part of the preview shows BandSummary as slice 9 builds it for the visitor Home's Community section (HP-004, HP-006, FR-010, US4-AS6, ADR 0008).

- `.ht-bands` with four `.ht-band`s in band order: 90%+, 70%+, 50%+, Below 50%. Each band is named in words (`.ht-band__name`), never by colour alone.
- Each count (`.ht-band__count`) is "1 participant" for one and "{n} participants" otherwise ("0 participants" too), from `CommunityTexts.Participants(n)`.
- The counts are of participants in a band only: a participant with fewer than 10 counted results is in no band and is not counted (FR-010). The four counts add up to the Community page's "{n} participants · names in alphabetical order".
- Then the sentence "Last 30 days · people who opted in · names listed alphabetically, never ranked." (`ht-muted`).
- With no participant the component still shows, with "0 participants" in each band (HP-004).
- No names and no figure of any one participant. Every text comes from `CommunityTexts` (HP-006); the component computes no band and no count (HP-008).

Settled in the build (T061): the preview's inline style of the sentence is not copied. The component is a `div.ht-card.ht-stack` holding the `.ht-bands` and the sentence as a `p.ht-card__sub` (13px, muted), so it uses only `design/` tokens and `ht-` classes.
