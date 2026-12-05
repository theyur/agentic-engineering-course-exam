# MobileNav

The top navigation under 860px: product name, avatar and a menu button that opens the links as a full-width list.

- `button.ht-nav__menu-btn` (Lucide `menu`, `x` when open) with `aria-expanded`; it is hidden on wide screens automatically.
- The open panel `nav.ht-mobile-menu` lists the main links with icons (current one marked `aria-current="page"`), a divider, then New goal, Profile, Send feedback (registered users only), Sign out. Visitors get Catalog, Community, Sign in, Register.
- "+ New goal" in the bar is hidden on phones (`ht-hide-sm`); it moves into the menu.
- Close the menu on link click, Esc, or tap outside. In Blazor this is the only piece of TopNav that needs state.

## Slice 1

- Signed in (registered user and administrator): the bar shows the avatar letter (first letter of the email, upper case) as the avatar-menu button of TopNav, and the menu lists Today, a divider, Profile and Sign out.
- Visitor: the menu lists Sign in and Register.
- The menu button has `aria-label` ("Menu", "Close menu" when open), `aria-expanded` and `aria-controls` naming the panel's `id`. When open, a transparent `div.ht-clickaway` lies under the bar and the panel; the button and the panel sit above it (`ht-layer-top`).
- Sign out is a button inside a form that posts to sign out, styled like the links.
- Closes on Esc, on a tap outside, and on choosing an item; focus goes back to the menu button. Opening one menu closes the other.
- The panel is never shown on wide screens, even if it was left open when the window grew.

## Slice 2

- Visitor: the menu lists Catalog, then Sign in and Register.
- Registered user: Today and Catalog, a divider, Profile and Sign out.
- Administrator: Today, Catalog and Admin, a divider, Profile and Sign out.
- Icons: `list-checks` for Today, `layout-grid` for Catalog, `shield` for Admin. No Goals, Community, New goal or Send feedback yet.

## Slice 4

- Registered user: Today, Goals and Catalog, a divider, then New goal, Profile and Sign out. "+ New goal" in the bar is hidden on phones; the menu's "New goal" takes its place.
- Administrator and visitor: unchanged from slice 2.
- Icons: `flag` for Goals, `plus` for New goal. No Community or Send feedback yet.
- The avatar letter follows TopNav: the first letter of the account name, or of the email.

## Slice 9

- "Community" (`/community`) after "Catalog" for every audience, with the Lucide icon `users` (`icons/users.svg`, listed in `components/Icons`):
  - visitor: Catalog, Community, then Sign in and Register;
  - registered user: Today, Goals, Catalog, Community, a divider, then New goal, Profile and Sign out;
  - administrator: Today, Catalog, Community, Admin, a divider, then Profile and Sign out.
- "Community" carries `aria-current="page"` on the Community page and its sub-paths, as in TopNav.
- No Send feedback in slice 9; slice 11 adds it for registered users only (see "Slice 11").

## Slice 11

- Registered user: Today, Goals, Catalog, Community, a divider, then New goal, Profile, Send feedback and Sign out (HP-001, D-1).
- "Send feedback" is a button with `aria-haspopup="dialog"` and the Lucide icon `message-square-text` (`icons/message-square-text.svg`), not a link. Choosing it closes the menu without moving focus and opens the FeedbackDialog (`components/FeedbackDialog.md`), which is rendered outside the menu's panel, so closing the menu does not close the dialog. The dialog stops Esc's propagation, so Esc closes only the dialog. When the dialog closes, focus returns to the menu button, the control that opened the menu, since the menu item is gone (research R-13).
- Visitor and administrator: unchanged from slice 9; neither gets "Send feedback".
