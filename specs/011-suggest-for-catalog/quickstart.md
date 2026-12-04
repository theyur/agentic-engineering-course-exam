# Quickstart: validate suggest for catalog

**Feature**: specs/011-suggest-for-catalog · **Plan**: [plan.md](plan.md)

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
| Message and reason lengths, the suggestion state rule | `HT.UnitTests/Domain/Suggestions` | FR-002, FR-006, FR-012 |
| Suggesting and review outcomes, check orders, field refusals, texts | `HT.UnitTests/Application/Suggestions` | FR-001 to FR-007, FR-010 to FR-017, FR-021; SC-003 |
| Demo suggestion data and loading outcomes | `HT.UnitTests/Application/Operator` | FR-030 |
| Migration, queue and history order, sender, edit and delete, the three decisions, FR-014, the two races, FR-022 fields, logs, demo loading | `HT.IntegrationTests/Suggestions`, `Operator` | FR-001 to FR-030; HP-007, HP-010, HP-013; SC-004, SC-005 |
| Custom-habit surfaces, SuggestDialog, Admin Tabs, Suggestions page, name help, Privacy page, startup lines, smoke check 11 | `HT.UiTests` | HP-001 to HP-006, HP-008, HP-009, HP-011, HP-012; SC-001, SC-002 |
| Layers, clock reads, port fences, parameter order, review result members | `HT.ArchitectureTests` | constitution II, III, V |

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
analysis runs all nine features with acceptance tests:

- F001, F002, F004, F005, F007, F008, F009 and F010 must still pass unchanged;
- F011's 60 scenarios must pass.

## 3. Run the app and look

```bash
dotnet run --project src/HT.Ui --launch-profile https
```

Open `https://localhost:7194`. The demo dates are relative to the day demo suggestion loading created the accounts;
use a fresh database to see them as below. Sign in with the demo password from User Secrets; never print it.

| Where | Who | Expected |
|---|---|---|
| `/catalog` | visitor | "Stretch breaks" listed; no "Plant care", "Night jogging", "Cold shower", "Gratitude notes" or "No phone in bed" |
| `/custom-habits` | `demo16@example.com` | "Cold shower" with the Tag "Suggested" and no "Suggest for catalog"; "Stretch breaks" with "Published in catalog" and "Suggest for catalog" |
| `/custom-habits` | `demo17@example.com` | "Gratitude notes" "Suggested"; "Plant care" "Accepted" |
| `/custom-habits` | `demo18@example.com` | "No phone in bed" "Suggested"; "Night jogging" "Not accepted" with "Too close to Walking." |
| `/admin` | administrator | Tabs "Catalog" and "Suggestions 3"; the Draft "Plant care" in the catalog list |
| `/admin/suggestions` | administrator | queue "No phone in bed", "Gratitude notes", "Cold shower"; the review of "No phone in bed" from "Demo Ivo"; "Decided": "Night jogging" (Not accepted), "Plant care" (Accepted), "Stretch breaks" (Published in catalog) |
| `/admin/suggestions` | `demo1@example.com` | the Not found page, as `/admin` shows a registered user |

Then, as a new registered user with the account name "Quick Check":

1. Create the custom habit "Quick habit" on `/custom-habits`; choose "Suggest for catalog" on its card and "Send
   suggestion" (two actions, SC-001). The card shows "Suggested" and no action.
2. Edit the habit's description. Sign in as the administrator: `/admin/suggestions` shows "Quick habit" last in the
   queue, "from Quick Check", with the description as it was sent.
3. Change the name to "Quick habits" and choose "Approve & publish". The Notice links to the new catalog habit; the
   queue no longer holds it; "Decided" lists it first. `/catalog` lists "Quick habits".
4. Back as the user: the card shows "Published in catalog" and "Suggest for catalog" again; the habit is still
   private and named "Quick habit".
5. Check the dialogs with the keyboard: focus moves into each dialog, Esc and × close it, focus returns to the
   action; every control shows the focus ring.

## 4. Unverified until the hosted demo runs

- After deployment, the smoke check's check 11 passes against the hosted app (ADR 0015).
- After the daily refresh, `demo16` to `demo18` are re-created relative to the new day. The startup log shows demo
  suggestion loading after demo community loading, with no habit, message, reason or account name in it.
