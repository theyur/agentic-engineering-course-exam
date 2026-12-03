# PageHabitDetail

The catalog habit page, opened from "See details" / "Details" on a HabitCard.

- Head: BackLink, large glyph, `heading-1` name, tags; signed-in users see "You track this · N goals" and primary "Use this habit".
- Lead paragraph: the description (neutral, no coaching or health claims).
- Left: Suggested starting goals (each "Start with this" opens New goal pre-filled) and Your goals on this habit (signed in only).
- Right: community performance with contributor count, or "Insufficient community data".
- Visitor: no "Your goals" card; the head button is "Register to use this habit".
- Each suggested starting goal shows its text and its kind, written by the spec's rules (slice 2, FR-017): "15 min, 5 days a week" with "Duration · fixed days Mon–Fri"; "20 pages, 3 times a week" with "Count · flexible". A schedule is fixed days, or a number of times per day or per week; there is no monthly period.

## Slice 2 state

The second part of the preview shows the page as slice 2 builds it (US2-AS6, US2-AS7, ADR 0008).

- "← Catalog", the large glyph, the name as `heading-1`, the category and intent Tags, and the description.
- "Suggested starting goals" with the line "Examples to adjust, not prescribed targets.", then each suggested starting goal in the administrator's order, with its text and its kind. No "Start with this" (slice 4).
- Visitors: the head button "Register to use this habit" (→ Register). Registered users and administrators: no head button.
- No "You track this · N goals", no "Your goals on this habit" (slice 4), no community card (slice 9).
- A habit without suggested starting goals has no "Suggested starting goals" card.
- A Draft, an Unpublished or an unknown habit's address shows the Not found page (`components/EmptyState`), for every audience.

## Slice 4 state

The last part of the preview shows the page for registered users as slice 4 builds it (HP-006, ADR 0008). Visitors and administrators keep the slice 2 state.

- Head: the primary button "Use this habit" (→ `/goals/new?habit={id}&kind=catalog`), and the strong Tag "You track this · N goals" after the category and intent Tags when the user has at least one goal on the habit ("You track this · 1 goal" for one).
- "Suggested starting goals": each row adds secondary "Start with this" (→ `/goals/new?habit={id}&kind=catalog&suggestion={n}`, counted from 1).
- "Your goals on this habit", only when the user has goals on it: each goal's name links to its goal page, in name order. No consistency or streak (slice 6).
- No community card (slice 9).

## Slice 9 state

The last part of the preview shows the page as slice 9 builds it (HP-005, US3-AS12, contracts/host.md "Catalog habit page", ADR 0008). The full preview's card sentence said "Combined consistency of people who opted in …"; it is replaced everywhere by the spec's sentence, because "consistency" names one goal's figure (constitution I).

- The card "Catalog habit performance" in the right column for every audience: visitors, registered users and administrators. Everything else is slice 4's for registered users and slice 2's for visitors and administrators.
  1. the eyebrow "Community · last 30 days" and the title "Catalog habit performance" (`h2.ht-card__title`);
  2. from 5 contributors, "{band} band · {n} contributors" ("90%+ band · 5 contributors", `HabitBandLine`) as one whole text in a `.ht-num`; below 5, "Insufficient community data" in `ht-muted`, with no band and no count (FR-015, FR-017);
  3. the sentence "Combined results of people who opted in and have goals on this habit. Shown only with 5 or more contributors." (`ht-card__sub`).
- The card is shown also when the habit has no suggested starting goals and the user has no goals on it: the two-column grid shows whenever the card does, with the left column empty then.
- A Draft, an Unpublished or an unknown habit still shows the Not found page (slice 2), refused before the card is read, so no page of this slice shows "This catalog habit does not exist." (plan "Spec discrepancies" 1). A habit unpublished between the details read and the card read also shows the Not found page, never the page without its card (T055).
- The preview's inline sizes on the card (`margin-top:2px` on the title, `margin:8px 0` on the line, `font-size:22px` on the `.ht-num`) are preview-only, as on the Profile's "Your band now": the built card uses `ht-eyebrow`, `ht-card__title`, `ht-inline`, `ht-num` / `ht-muted` and `ht-card__sub` only (T055).
- The card's figures come from `GetCatalogHabitPerformanceAsync`, every text from `CommunityTexts` (HP-006); the page computes no band, count or minimum (HP-008).
