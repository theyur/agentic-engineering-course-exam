# Quickstart: verify the showcase demo account

## Prerequisites

- SQL Server `.\COLL1` with integrated security, or `HT_IT_CONNECTION` / `HT_UI_CONNECTION` (ADR 0006).
- The `HT.Ui` User Secrets `Operator:DemoPassword` (and the administrator values) set; never print them.

## Automated checks

```powershell
dotnet build HabitTracker.slnx
```

```powershell
dotnet test HabitTracker.slnx --nologo -v q --logger "console;verbosity=minimal"
```

Focused runs while working:

```powershell
dotnet test HabitTracker.slnx --nologo -v q --filter "FullyQualifiedName~DemoShowcase"
```

```powershell
dotnet test HabitTracker.slnx --nologo -v q --filter "FullyQualifiedName~StartupTasksDemoTests|FullyQualifiedName~StartupLogTests|FullyQualifiedName~SmokeCheck|FullyQualifiedName~CoverageTests|FullyQualifiedName~RunnerBehaviourTests"
```

Mutation testing (from `tests/HT.UnitTests`, whole project in a worktree):

```powershell
dotnet stryker --project HT.Application.csproj
```

Expected: everything passes; `DemoShowcaseTests` confirms the plan's figures and trend bar counts for R = 2026-12-14
and FR-010/FR-012 and SC-002 on each weekday; the integration tests cover the cases of the plan's "Test map"; no
surviving mutant in the new types without a stated reason.

## Manual check (local)

1. Use an empty database (demo data is only written for accounts created in the same run, ADR 0013).
2. `dotnet run --project src/HT.Ui --launch-profile https`; the log shows the three `demo23@example.com` lines after
   `demo22`'s.
3. Open `https://localhost:7194`, sign in as `demo23@example.com` with the demo password:
   - Goals lists the five goals of [data-model.md](data-model.md); each shows consistency with its count and streaks
     with their unit;
   - "Yoga, 3 days a week": Excused rows with "Work trip." / "Dentist appointment.", Paused rows in the vacation week;
   - "Alcohol, at most 3 drinks, once a week": the vacation week Failed with "Vacation.";
   - the dashboard shows Pending results for R − 1 and Due ones for R.
4. Sign out; on Community, "John Doe" is under "90%+", "Yoga" shows "6 contributors", and "Language practice",
   "Saving money", "Alcohol", "Watching TV" show "Insufficient community data".
5. Restart the app: the log shows `Demo account demo23@example.com: already exists` and nothing is duplicated.

## Hosted demo

After the change is deployed, the workflow's smoke check must print `PASS demo showcase demo23@example.com (6 of 6)`
and `PASS demo community demo8@example.com (8 of 8)` (check 10, now expecting "Yoga" with 6 contributors); the daily
refresh keeps the history relative to each day.
