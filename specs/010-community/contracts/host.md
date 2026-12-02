# Contract: Host, pages, operator log and smoke check of community

What `HT.Ui` and `tools/HT.SmokeCheck` add for this slice (HP-001 to HP-012). These are verified by bUnit, host and
smoke-check tests, not by acceptance tests. Texts come from `CommunityTexts` (HP-006). `design/` changes first, and
each page follows its preview's slice-9 state (constitution IV, ADR 0008; research R-09).

## Routes

| Route | Page | Access |
|---|---|---|
| `/community` | Community (new) | Anyone: anonymous visitors, registered users, administrators. |
| `/profile?tab=community` | Profile, Community tab | Registered users. An administrator's Profile has no Tabs and ignores `tab`. |
| `/` (visitor) | Home, Community section | Anonymous visitors. |
| `/catalog/{id}` | Catalog habit page, community card | Anyone, for a Published habit; anything else is Not found, as in slice 2. |

The pages call the use cases with the signed-in acting user where one is needed. Hiding a control is never the
protection (constitution III).

## Navigation (`SiteNav`; HP-001)

| Audience | Wide links | MobileNav |
|---|---|---|
| Visitor | Catalog, Community | Catalog, Community, Sign in, Register |
| Registered user | Today, Goals, Catalog, Community | Today, Goals, Catalog, Community, —, New goal, Profile, Sign out |
| Administrator | Today, Catalog, Community, Admin | Today, Catalog, Community, Admin, —, Profile, Sign out |

`aria-current="page"` on "Community" for `/community` and its sub-paths. The MobileNav icon is `users`.

## Community page (`design/pages/PageCommunity`, slice-9 state; HP-002)

In order:

1. `heading-1` "Community" with "Last 30 days · only people who opted in".
2. The Notice (`CommunityNotice`; US4-AS5):

   | Audience | Notice | Action |
   |---|---|---|
   | participant in a band | "You take part as {name} · your band now: {band}" | "Change in Profile" → `/profile?tab=community` |
   | participant in no band | "You take part as {name} · not in a band yet: you need at least 10 finalized results in the last 30 days." | "Change in Profile" |
   | registered user not taking part | "You do not take part." | "Take part" → `/profile?tab=community` |
   | anonymous visitor | "Register and opt in to appear here." | "Register" → `/register` |
   | administrator | none | — |

3. The card "Consistency Bands", "{n} participants · names in alphabetical order" (n = participants in a band), and the
   `BandList` island (given the four `BandView`s as parameters, research R-09): one `.ht-bandlist__row` per band with
   its label in words, its first 6 names and a "+ N more" button (`aria-expanded="false"`, then "true" with the rest
   shown), or "No one in this band yet.".

4. The card "How bands work", with the four rules. The first reads "Your band shows how many of your finalized results
   were met over the last 30 days, across your goals on catalog habits.".
5. The section "Catalog habit performance": the sentence "Combined results of participants with goals based on each
   catalog habit. Shown only with 5 or more contributors.", and a `DataTable` with the headers Catalog habit, Band,
   Contributors (`scope="col"`). There is a row per Published habit in name order: the band and "{n} contributors", or
   "Insufficient community data" and "fewer than 5". With no Published habit, "No catalog habits yet." replaces the
   table.

One `GetCommunityAsync` call per render, plus `GetParticipationAsync` for a registered user.

## Profile, Community tab (`design/pages/PageProfile`, slice-9 state; HP-003)

- Tabs: Account · Community · Goal history · Custom habits (links).
- Left card, `ParticipationForm` (static SSR `EditForm`, `FormName="community"`):
  - the Toggle "Take part in community comparison", a native checkbox with `role="switch"`, and the help "Off by
    default. When you stop, you are removed from bands and statistics; your private history stays.";
  - the `TextField` "Public display name" with the help "Shown in Consistency Bands. Your email is never shown." The
    field is pre-filled with the kept name;
  - "Save" (primary, submit) and "Cancel" (secondary link to `/profile?tab=community`, which restores the saved
    values);
  - after Save: the success text as a `Notice Role="status"` above the form. A name refusal goes under the field
    (`aria-invalid="true"`, `aria-describedby` → the error), and a not-signed-in refusal sends the user to sign in.
- Right card, "What others can see": "Your public name in one Consistency Band", "An anonymous share in catalog habit
  statistics", "Never: your goals, records, notes or custom habits". Then "Your band now" with the band, or "Not in a
  band yet", or "You do not take part." while off.
- Settled in the build (T042 to T044):
  - `Toggle.razor` (`Components/Shared`) derives from `InputBase<bool>` and writes the native input itself, so it posts
    `name="Input.TakesPart"` with `value="true"` as the design markup has it (the framework's `InputCheckbox` writes
    `value="True"`). Unchecked, it posts nothing and the form reads "off".
  - `TextField` gains the parameter `KeepsHelp` (default false, so every earlier form is unchanged). With it, a refusal
    is shown after the help, not in place of it, and `aria-describedby` names the help's id, then the error's
    (`community-name-help community-name-error`), as the design's refusal states show.
  - `ParticipationForm` takes `ActingUser`, `Participation` (the page's `ParticipationView`) and `OnSaved`; after a save
    the page reads the participation again, so the form and the right card show the stored values. A not-signed-in
    refusal goes to `/sign-in?returnUrl=%2Fprofile%3Ftab%3Dcommunity`. `NotForAdministrators` (never reachable, since
    an administrator's Profile has no form) would show under the field.
  - The right card's three lines are written whole from `CommunityTexts.WhatOthersCanSeeLines`, without the bold first
    words of the design preview (`<b>Your public name</b> …`): the texts are one constant per line and the page builds
    no text (HP-006). In a band the last line is `div.ht-goal.ht-inline` with the `.ht-muted` label, a spacer and the
    `.ht-num` band; in no band the label and the sentence in a `p.ht-card__sub`; while off only the `.ht-muted` line.

## Visitor Home (`design/pages/PageHomeVisitor`, slice-9 state; HP-004)

The last section, "Community", after "Popular in the catalog": the section head with "Open Consistency Bands →"
(`/community`), and `BandSummary`, four `.ht-band`s with "{n} participants", then "Last 30 days · people who opted in ·
names listed alphabetically, never ranked.". It is also shown with no participant ("0 participants" each).

## Catalog habit page (`design/pages/PageHabitDetail`, slice-9 state; HP-005)

`HabitPerformanceCard` in the right column for every audience:

- the eyebrow "Community · last 30 days", the title "Catalog habit performance";
- "{band} band · {n} contributors", or "Insufficient community data";
- "Combined results of people who opted in and have goals on this habit. Shown only with 5 or more contributors.".

It is shown also when the habit has no suggestions and the user no goals on it.

## Shared texts (HP-006)

`CommunityTexts` gives every text above and in [application-api.md](application-api.md#texts-communitytexts): the
page head, the Notices (`YouTakePartAs`, `YouTakePartNotInABand`, `YouDoNotTakePart`, `RegisterAndOptIn`) and their
actions, "Your band now" (`YourBandNow`), "{n} participants · names in alphabetical order", `MoreNames(n)` "+ {n} more", `NoOneInThisBandYet`, the
four "How bands work" rules, the performance sentence, "No catalog habits yet.", the Home section texts, the habit
card's texts and `HabitBandLine`, the Profile tab's labels, helps and "What others can see" lines. Pages build none of
them.

The member names (settled by tasks T033), beside those of application-api.md:

| Member | Text |
|---|---|
| `CommunityHeading` | Community (the page's `heading-1` and the visitor Home's section head) |
| `CommunitySubline` | Last 30 days · only people who opted in |
| `YouTakePartAs(name, band)` | You take part as {name} · your band now: {band label} |
| `YouTakePartNotInABand(name)` | You take part as {name} · not in a band yet: you need at least 10 finalized results in the last 30 days. |
| `YouDoNotTakePart` | You do not take part. (the Notice, and the Profile's "What others can see" while off) |
| `RegisterAndOptIn` | Register and opt in to appear here. |
| `ChangeInProfile` · `TakePart` · `Register` | Change in Profile · Take part · Register (the Notices' actions) |
| `ConsistencyBandsTitle` | Consistency Bands |
| `ParticipantsInAlphabeticalOrder(n)` | `Participants(n)` + " · names in alphabetical order": "{n} participants · names in alphabetical order", and "1 participant · names in alphabetical order" for one (HP-002 gives only the plural) |
| `MoreNames(n)` | + {n} more |
| `NoOneInThisBandYet` | No one in this band yet. |
| `HowBandsWorkTitle` | How bands work |
| `RuleWhatABandShows`, `RuleMinimumResults`, `RuleOwnCommitments`, `RuleAlphabeticalAndPrivate`; `HowBandsWorkRules` (the four, in order) | the four rules of `design/pages/PageCommunity.md`, "Slice 9 state" |
| `CatalogHabitPerformanceTitle` | Catalog habit performance (the section's title, its table's `aria-label` and the habit card's title) |
| `PerformanceSentence` | Combined results of participants with goals based on each catalog habit. Shown only with 5 or more contributors. |
| `CatalogHabitColumn` · `BandColumn` · `ContributorsColumn` | Catalog habit · Band · Contributors |
| `NoCatalogHabitsYet` | No catalog habits yet. |
| `OpenConsistencyBands` | Open Consistency Bands → |
| `HomeSentence` | Last 30 days · people who opted in · names listed alphabetically, never ranked. |
| `HabitCardEyebrow` | Community · last 30 days |
| `HabitCardSentence` | Combined results of people who opted in and have goals on this habit. Shown only with 5 or more contributors. |
| `HabitBandLine(band, n)` | {band label} band · {n} contributors |
| `TakePartLabel` · `TakePartHelp` | Take part in community comparison · Off by default. When you stop, you are removed from bands and statistics; your private history stays. |
| `PublicDisplayNameLabel` · `PublicDisplayNameHelp` | Public display name · Shown in Consistency Bands. Your email is never shown. |
| `WhatOthersCanSeeTitle` | What others can see |
| `OthersSeeYourName`, `OthersSeeInCatalogHabitStatistics`, `OthersNeverSee`; `WhatOthersCanSeeLines` (the three, in order) | the three lines of HP-003 |

"Your band now" is `YourBandNow`, followed by `BandLabel(band)` in a band or by the view's `NotInABandYet` sentence in
no band (`design/pages/PageProfile.md`, "Slice 9 state").

## Accessibility (HP-007)

- Each band is named in words, never by color alone.
- The Toggle has a visible label and `role="switch"`. The name field has its label, its help through
  `aria-describedby`, and on a refusal `aria-invalid` with the error added to `aria-describedby`.
- Table headers have `scope="col"`. "+ N more" has `aria-expanded` and `aria-controls`.
- Every control shows the focus ring.

## Operator log (HP-009)

Startup step 8, after "Demo goal-change loading", logs:

- "Demo community loading: no demo password configured", or "Demo community loading: demo password does not meet the
  password rule";
- otherwise, for each of `demo8@example.com` to `demo15@example.com` in order:
  - "Demo account {email}: created", "Demo goals {email}: demo goals added", "Demo records {email}: demo records added";
  - or "Demo account {email}: already exists", or "Demo account {email}: public display name already taken", with no
    further line.

The step runs through `RunStepAsync("Demo community loading", …)`. A fault logs "Demo community loading failed; the
app starts without it", without secrets, and the start continues (ADR 0007). No line names a public display name,
goal, habit or record.

## Smoke check (`tools/HT.SmokeCheck`; HP-012)

Check 10, `demo community demo8@example.com`, after check 9, named in the `demo <task> <email>` form of checks 6 to 9
and written in check 9's form: "PASS demo community demo8@example.com (8 of 8)" when every part holds, otherwise "FAIL
demo community demo8@example.com: <reason>". Like checks 6 to 9, it does not measure the `TIMING` line's `later`,
which stays check 5's.

1. to 7. As an anonymous visitor, `GET /community`:
   - "Demo Ada" in "90%+";
   - "Demo Cleo" in "70%+";
   - "Demo Eva" in "50%+";
   - "Demo Finn" in "Below 50%";
   - "Yoga" with "90%+" and "5 contributors";
   - "Reading" with "50%+" and "6 contributors";
   - "Walking" with "Insufficient community data".
8. `demo8@example.com` signs in with the demo password, and on `/profile?tab=community` the band after "Your band now"
   is "90%+". A new `PageReader.ReadBandNow(html)` reads it: in the card whose title is "What others can see"
   (as `ReadCardText` finds a card), the text of the first `.ht-num` element after the element whose text is
   "Your band now" (`design/pages/PageProfile`'s markup), or null. The part holds when it equals
   `CommunityTexts.BandLabel(DemoCommunity.SignInBand)`, whole and ordinally.

No text is typed in the tool, as in checks 8 and 9:

- the names and their bands of parts 1 to 4 come from `DemoCommunity.ExpectedBands`;
- the habits and their figures of parts 5 to 7 from `DemoCommunity.ExpectedPerformance`;
- demo8's band of part 8 from `DemoCommunity.SignInBand`;
- every text from `CommunityTexts`: `BandLabel`, `Contributors`, `InsufficientCommunityData` and `YourBandNow`.

A band's names are read from its `.ht-bandlist__row` (label → names, `PageReader.ReadBands`). A habit's band and
contributors cells are read from the "Catalog habit performance" table's row whose first cell equals the habit name
(`PageReader.ReadPerformance`). Every expected text is matched whole and ordinally.

Every page that can be reached is still read. The reason is the first failing part's, in this order:

- `GET /community gave status <code>`;
- `<k> of 4 band names on the Community page shown` (parts 1 to 4);
- `<k> of 3 catalog habit rows on the Community page shown` (parts 5 to 7);
- `the sign-in was refused`;
- `GET /profile?tab=community gave status <code>`, or `0 of 1 band lines on the Profile shown`.

No public display name, habit name, band, count, page content or other figure is printed. That keeps the smoke-check
contract's rule that no habit name or account name is printed.

Each data parameter of `IDemoCommunityStore.CreateDemoCommunityAccountAsync` gets its `SmokeCheckCoverage` entry:

| Parameter | Check |
|---|---|
| `email`, `password`, `profile` | 10 community: the sign-in |
| `publicDisplayName` | 10 community: the names in their bands, and the Profile's band |
| `goals` | 10 community: the bands and the catalog habit performance of Yoga, Reading and Walking |

The coverage table and check 10 are added to `specs/003-demo-hosting/contracts/smoke-check.md`. The output never
contains a goal, record or account name of the demo accounts.

## Logs and errors (HP-011)

No log line, exception message or error page contains a note, a custom habit name or a recorded amount, also for the
community reads and the participation write. Log capture tests cover `CommunityService`, the pages of this slice and
the startup step.
