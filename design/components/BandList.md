# BandList

The full community view: public display names inside each band.

- Names in each band are alphabetical. Show the first names, then "+ N more" that expands the list.
- Use only public display names; never account emails or goal details.
- For catalog habit performance with fewer than five contributors show "Insufficient community data" instead of a band.

## Slice 9 state

The last part of the preview shows BandList as slice 9 builds it on the Community page (HP-002, HP-007, plan "Spec discrepancies" 3, research R-09, ADR 0008). It replaces the two previews that disagreed: "+ 6" as muted text (this preview) and "+ 5 more" as a link (`PageCommunity`). The full preview above now uses the same "+ N more" button.

- Inside the Community page's card "Consistency Bands": one `.ht-bandlist__row` per band, always four, in band order 90%+, 70%+, 50%+, Below 50%. Each band is named in words (its label in `b`), never by colour alone.
- Each band shows its first 6 names in alphabetical order (FR-009), separated by ", ".
- A band with more than 6 names: the rest are already in the markup from the first render, in an element (`span`) with an `id` and the `hidden` attribute, so the page's HTML always holds every name. After the names, the ghost small button "+ N more" (N = the hidden names; `MoreNames(n)` from `CommunityTexts`) with `aria-expanded="false"` and `aria-controls` naming that element. Pressing it shows the rest and sets `aria-expanded="true"`; the button stays after the names, so pressing it again hides them (the disclosure pattern).
- A band of 6 or fewer names has no button.
- An empty band: "No one in this band yet." (`NoOneInThisBandYet`) in `ht-muted`.
- Only public display names: never an email, an account name, a percentage, a result count, a streak or a goal (FR-016).
- In Blazor: `BandList.razor`, the one Interactive Server island of slice 9, given the four `BandView`s as parameters (research R-09); it reads nothing itself. Every text comes from `CommunityTexts` (HP-006).
