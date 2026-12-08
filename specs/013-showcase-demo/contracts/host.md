# Contract: Host and smoke check

## Startup order (`src/HT.Ui/Operator/StartupTasks.cs`)

1. Development only: migrations · 2. administrator creation · 3. demo loading · 4. demo history loading ·
5. demo report loading · 6. demo pause loading · 7. demo goal-change loading · 8. demo community loading ·
9. demo suggestion loading · 10. demo administration loading · **11. demo showcase loading** (new).

## Log lines

| Case | Lines |
|---|---|
| No demo password | `Demo showcase loading: no demo password configured` |
| Weak demo password | `Demo showcase loading: demo password does not meet the password rule` |
| Created | `Demo account demo23@example.com: created` · `Demo goals demo23@example.com: demo goals added` · `Demo records demo23@example.com: demo records added` |
| Already exists | `Demo account demo23@example.com: already exists` |
| Name taken | `Demo account demo23@example.com: public display name already taken` |
| Fault | `Demo showcase loading failed; the app starts without it` (no secret, no content) |

The lines follow demo administration loading's lines.

## Smoke check (`tools/HT.SmokeCheck`)

- **Check 10, demo community** (amended slice 9 HP-012): performance from
  `DemoCommunityExpectations.WholeDemoDataPerformance` ("Yoga": "90%+", "6 contributors"); bands
  (`DemoCommunity.ExpectedBands`) and the demo8 sign-in part unchanged. Still 8 expected texts:
  `PASS demo community demo8@example.com (8 of 8)`.
- **Check 13, demo showcase** (new, after check 12): name `demo showcase demo23@example.com`; sign in; `/goals`
  lists the five `DemoShowcase.GoalNames` (5 expected names); `/community` lists "John Doe" under "90%+" (1 expected
  name). `PASS demo showcase demo23@example.com (6 of 6)`.
- Output never contains a goal name, note, reason, amount, public display name, catalog habit name, band or figure.
- `SmokeCheckCoverage.Entries`: `IDemoShowcaseStore.CreateDemoShowcaseAccountAsync` × {email, password, profile,
  publicDisplayName, goals} → "13 demo showcase: …" (goals also "10 demo community", the "Yoga" contributor count).
- `specs/003-demo-hosting/contracts/smoke-check.md` changes:
  - "Checks, in order": check 10's row says "Yoga" with "90%+" and "6 contributors" on a host where all startup
    tasks ran (still 8 expected texts); a new check 13 row;
  - per-check details: check 10's expectation comes from `DemoCommunityExpectations.WholeDemoDataPerformance`; check
    13's parts;
  - "Coverage rule": the port in the list and its five rows in the table;
  - "Output": the `PASS demo showcase demo23@example.com (6 of 6)` / FAIL lines.

## Deployment

No change in `tools/hosting` or the workflow: the smoke check decides success (ADR 0015). The daily refresh re-creates
`demo23` with the rest of the demo data.
