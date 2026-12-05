# Quickstart: validate administration

**Feature**: specs/012-administration · **Plan**: [plan.md](plan.md)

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

Expected: no warning, no error, and every test passes. This feature's tests are listed in research R-15:

| What | Where | Proves |
|---|---|---|
| Reason, message and note lengths | `HT.UnitTests/Domain/Accounts`, `Domain/Feedback` | FR-001, FR-013, FR-023 |
| The deactivated refusal through each service (`ActingAccountCheck` is internal) | `HT.UnitTests/Application/*` | FR-031 |
| Send, review and account-administration outcomes and check orders; sign-in order; months and dates across zones; search rules | `HT.UnitTests/Application/Feedback`, `Application/Administration`, `Application/Accounts` | FR-001 to FR-030; SC-005 |
| Demo administration data and loading outcomes | `HT.UnitTests/Application/Operator` | FR-050 |
| Migration, races, FR-026, the deactivated refusal on every use case, community suspension, result fields, logs, demo loading | `HT.IntegrationTests/Feedback`, `Administration`, `Operator` | FR-020 to FR-042, FR-050; HP-010; SC-001, SC-003, SC-004 |
| Send feedback, Admin Tabs, Feedback and Accounts tabs, DeactivateDialog, Sign-in notice, routes, deactivated session signed out, revalidation of a deactivated account, every page's `Deactivated` handling, startup lines, smoke check 12 | `HT.UiTests` | HP-001 to HP-009; SC-002, SC-006 |
| Layers, clock reads, port fences, parameter rule with ADR 0033's exception, result members | `HT.ArchitectureTests` | constitution II, III, V |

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
analysis runs all ten features with acceptance tests:

- F001, F002, F004, F005, F007, F008, F009, F010 and F011 must still pass unchanged;
- F012's 71 criteria must pass: 44 scenarios and 27 outlines with 94 example rows, 138 test cases in all.

## 3. Run the app and look

```bash
dotnet run --project src/HT.Ui --launch-profile https
```

Open `https://localhost:7194`. The demo dates are relative to the day demo administration loading created the
accounts; use a fresh database to see them as below. Sign in with the demo password from User Secrets; never print it.

| Where | Who | Expected |
|---|---|---|
| any page, Footer and mobile menu | visitor, administrator | no "Send feedback" |
| any page, Footer and mobile menu | `demo1@example.com` | "Send feedback" |
| `/sign-in` | `demo19@example.com`, demo password | Notice "This account is deactivated. Contact the administrators."; not signed in |
| `/sign-in` | `demo19@example.com`, wrong password | "Email or password is not correct." |
| `/admin` | administrator | Tabs "Catalog", "Suggestions", "Feedback 3", "Accounts" |
| `/admin/feedback` | administrator | Open: the three Open demo items, newest first ("The Record button on Today…" from `demo20`, then `demo21`, then `demo22`); Resolved: "Thanks, a calm and clear app." with the note "No action needed." |
| `/admin/accounts` | administrator | `demo19@example.com` "Deactivated" with yesterday's date and "Demo: misuse of the community display name."; `demo20` to `demo22` "Active", "Not taking part"; no administrator row |
| `/admin/feedback`, `/admin/accounts` | `demo1@example.com` | the Not found page |

Then:

1. As a new registered user, choose "Send feedback" in the Footer, pick a topic, write a message and send (SC-006:
   under one minute). The dialog shows "Thank you, your feedback was sent.".
2. As the administrator, `/admin/feedback` lists it first with your email; "Feedback 4" in the Tabs. Select it, save
   the note "Seen", choose "Mark resolved" (SC-006: under 30 seconds); it moves to Resolved and the count goes back.
3. Sign in as the new user in a second browser. As the administrator, deactivate the user on `/admin/accounts` with
   the reason "Check". In the second browser, the next page load goes to Sign in; signing in shows the deactivated
   Notice (HP-006, HP-007).
4. Reactivate the user; sign in again and find the earlier data unchanged.
5. Check the dialogs with the keyboard: focus moves into each dialog, Esc and × close it, focus returns to the
   opener; every control shows the focus ring.

## 4. Unverified until the hosted demo runs

- After deployment, the smoke check's check 12 passes against the hosted app (ADR 0015), and `demo19` gives the
  deactivated result.
- After the daily refresh, `demo19` to `demo22` are re-created relative to the new day. The startup log shows demo
  administration loading after demo suggestion loading, with no message, note or reason in it.
- An open interactive page of a deactivated account ends within 30 minutes (HP-006): covered by the unit test of
  `IsSecurityStampCurrentAsync`, the forced reload on `Deactivated` (R-17) and the use-case refusal, not by a 30-minute
  wait.
