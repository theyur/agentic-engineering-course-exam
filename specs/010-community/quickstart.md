# Quickstart: validate community

**Feature**: specs/010-community · **Plan**: [plan.md](plan.md)

How to prove this feature works end to end. The rules are in [contracts/](contracts/) and the types are in
[data-model.md](data-model.md). This guide only runs them.

The prerequisites are slice 5's ([quickstart](../005-recording-and-evaluation/quickstart.md#prerequisites)):

- the .NET 10 SDK;
- SQL Server at `.\COLL1`, or `HT_IT_CONNECTION` and `HT_UI_CONNECTION` pointing elsewhere;
- the User Secrets of `HT.Ui` set (never print their values);
- `git config core.hooksPath .githooks`.

## 1. Build and the solution's tests

```bash
dotnet build HabitTracker.slnx
```

```bash
dotnet test HabitTracker.slnx --nologo -v q --logger "console;verbosity=minimal"
```

Expected: no warning, no error, and every test passes. This feature's tests are listed in research R-10:

| What | Where | Proves |
|---|---|---|
| Public display name, counted results, band limits, exact means, figures | `HT.UnitTests/Domain/Community` | FR-002 steps 3 to 5, FR-006 to FR-010, FR-013 to FR-015; D-1 to D-3, D-6; SC-002, SC-003 boundaries |
| Participation outcomes and check order, community views, texts | `HT.UnitTests/Application/Community` | FR-001 to FR-005, FR-011, FR-012, FR-016, FR-017; HP-006; SC-005 |
| Demo community data on every weekday, demo community loading outcomes | `HT.UnitTests/Application/Operator` | FR-030, FR-031 |
| Migration, name uniqueness under concurrency, kept and freed names, consent-scoped read, the community views against FR-016 over the real store, demo community loading, logs, SC-007 timing | `HT.IntegrationTests` | FR-003, FR-031; HP-010, HP-011; SC-007 |
| Navigation, Community page, Profile Community tab, visitor Home, habit card, startup lines, smoke check 10 | `HT.UiTests` | HP-001 to HP-009, HP-012; SC-001, SC-008 |
| Layers, clock reads, port fences, parameter order | `HT.ArchitectureTests` | constitution II, III, V |

Mutation testing over the new Domain and Application code (ADR 0022), from `tests/HT.UnitTests`:

```bash
dotnet stryker --project HT.Domain.csproj
```

```bash
dotnet stryker --project HT.Application.csproj
```

In this worktree, run the whole project: `--since` finds nothing in a git worktree.

## 2. Acceptance tests

The owner starts `/speckit-ac-tests-write` and then `/speckit-ac-tests-analyze` after `/speckit-implement`. The
analysis runs all eight features with acceptance tests:

- F001, F002, F004, F005, F007, F008 and F009 must still pass unchanged (FR-018, FR-030);
- F010's 72 scenarios must pass.

## 3. Run the app and look

```bash
dotnet run --project src/HT.Ui --launch-profile https
```

Open `https://localhost:7194`. On a database where demo community loading created its accounts on an earlier day, the
records are relative to that day (ADR 0029), and the figures below hold only on the day of creation. Use a fresh
database to see them exactly.

| Where | Who | Expected |
|---|---|---|
| `/` | visitor | the last section "Community": 90%+: 2 participants, 70%+: 2 participants, 50%+: 1 participant, Below 50%: 1 participant; "Open Consistency Bands →" |
| `/community` | visitor | the Notice "Register and opt in to appear here." with "Register"; "6 participants · names in alphabetical order"; 90%+: Demo Ada, Demo Ben; 70%+: Demo Cleo, Demo Dan; 50%+: Demo Eva; Below 50%: Demo Finn; no Demo Gia; the table: Yoga 90%+ / 5 contributors, Reading 50%+ / 6 contributors, Walking and every other Published habit "Insufficient community data" / "fewer than 5" |
| `/catalog/{Yoga}` | anyone | the card "Community · last 30 days": "90%+ band · 5 contributors" |
| `/catalog/{Walking}` | anyone | "Insufficient community data" |
| `/community` | `demo14@example.com` | "You take part as Demo Gia · not in a band yet: …" with "Change in Profile" |
| `/community` | `demo1@example.com` | "You do not take part." with "Take part" |
| `/community` | administrator | no Notice; the same bands and table |

Sign in with the demo password from User Secrets. Never print it.

Then, as a new registered user:

1. Open Profile → Community. The Toggle is off and the name field is empty. Turn the Toggle on, enter "  Demo Ada  "
   and choose Save. "This public display name is already taken." shows under the field.
2. Enter "Quick Check" and save: the Notice "You take part in community comparison." shows above the form, and the
   card reads "Not in a band yet". That is three actions (SC-001).
3. On `/community`, the Notice reads "You take part as Quick Check · not in a band yet: …". The name is in no band.
4. Back on Profile → Community, turn the Toggle off and save (two actions): "You no longer take part. Your private
   history stays.". The field still holds "Quick Check".
5. Check the Toggle, the field, Save, Cancel, the BandList's "+ N more" and the table with the keyboard: every control
   shows the focus ring, and "+ N more" toggles `aria-expanded`.

## 4. Unverified until the hosted demo runs

- After deployment, the smoke check's check 10 passes against the hosted app (ADR 0015), and the Community page opens
  within 2 seconds (SC-007).
- After the daily refresh, `demo8` to `demo15` are re-created relative to the new day, and every band holds a name
  (SC-006). The startup log shows demo community loading after demo goal-change loading, with no public display name,
  goal, habit or record in it.
