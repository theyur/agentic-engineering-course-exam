# PagePrivacy

Privacy: what stays private and who can see what. Anyone can open it, from the "Privacy" link in the Footer.

- Page head `heading-1` "Privacy", one lead sentence, then three Cards in one column (at most 720px wide):
  - "What stays private": goals, records, notes and custom habits are private;
  - "Community comparison is opt-in": off by default, can be turned off at any time, leaving removes the person from the community views and keeps their private history, custom habits never appear in community statistics;
  - "What administrators can see": administrators manage the catalog and accounts and cannot see goals, records, notes or personal reports.
- States only promises SPEC makes (§2, §3, §7.1, §8). No legal text, no cookie banner, no dates.
- Same TopNav and Footer as every page; the visitor or signed-in variant follows the session.

## Slice 10 state

Changed 2026-12-04 for slice 10 (specs/011-suggest-for-catalog, HP-012, ADR 0031). The preview is the page as slice 10 builds it; the two cards that a habit suggestion touches were changed in place, and `Privacy.razor` keeps these texts with its other lines:

- "What stays private" has one sentence for all four kinds of private data, so its second sentence carries the exception: "Your goals, records, notes and custom habits are private. Only you can see them, unless you suggest a custom habit for the catalog." The first sentence stays as it was (settled here, T008: HP-012 asks to keep "Only you can see them" for goals, records, notes and custom habits and to add "unless you suggest a custom habit for the catalog"; the card has no separate custom-habit line).
- "What administrators can see" keeps its sentence and adds, as a second paragraph (`p.ht-card__text`), "The habits you suggest for the catalog, with your message and your account name (or email)." (settled here, T008).
- "Community comparison is opt-in": unchanged.

## Slice 14 state

“What stays private” adds the MCP exception alongside the catalog-suggestion exception. The second paragraph reads “If you connect an external assistant, it can read your goal and habit names, including custom habit names, as well as units, results, amounts and figures. Notes and reasons stay private. The assistant has read-only access. Cloud-based assistants may send the data to their providers. Local inference does not rule out client logging or sending data elsewhere.”
