# Habit Tracker

Exam project for the Agentic Engineering course: a browser-based **personal consistency tracker**, built to practice agentic software development and the SDLC with Claude Code. Learning the workflow comes first; product value is secondary, but the app must be coherent and demonstrable.

## What it does

Users define habits to **build** (e.g. yoga three times a week) or **reduce** (e.g. at most 3 cigarettes a day), record what actually happened, and see how consistent they are over time.

- **Habit catalog** — public, reusable habits (Reading, Yoga, …) visible to anonymous visitors, plus private custom habits that users can suggest for the catalog.
- **Personal goals** — yes/no, count, or duration targets on fixed schedules or flexible periodic targets; excusals, pauses, prospective goal changes, ending and restarting goals.
- **Recording** — partial progress is kept; a 48-hour grace period for late entries; corrections to historical records with recalculated reports; notes/journaling.
- **Reports** — strict streaks, consistency percentage (e.g. `90% (18 of 20)`), trends, and an in-app dashboard of due and overdue commitments.
- **Community (opt-in)** — Consistency Bands (90%+, 70%+, 50%+, below 50%; names listed alphabetically, no ranking) and aggregate catalog-habit performance with minimum-contributor thresholds.
- **Administration** — catalog curation, suggestion and feedback review, account deactivation. Admins have **no access** to users' private tracking data.

Full product behavior, non-goals, and open questions: [SPEC.md](SPEC.md).

## Technology

- C# / .NET 10
- Blazor Interactive Server (no separate REST API in v1)
- Entity Framework Core + Microsoft SQL Server
- ASP.NET Core Identity (local email/password)
- xUnit, ArchUnitNET for architecture tests
- Azure hosting for a low-cost public demo

## Architecture

Clean / Onion Architecture with four production projects:

```text
HT.Domain  ←  HT.Application  ←  HT.Persistence
                     ↑                  ↑
                     └──── HT.Ui ───────┘   (composition root)
```

| Project | Responsibility |
| --- | --- |
| `HT.Domain` | Business terminology, invariants, domain rules. No dependencies. |
| `HT.Application` | Use cases, workflow coordination, inward-facing abstractions. |
| `HT.Persistence` | EF Core / SQL Server implementation of persistence contracts. |
| `HT.Ui` | Blazor UI, authentication/authorization, application startup. |

Layer rules are enforced by the ArchUnitNET tests in `tests/HT.ArchitectureTests/`, which also run before every commit (`.githooks/pre-commit`). Details and rationale: [ARCHITECTURE.md](ARCHITECTURE.md).

## Repository layout

```text
HabitTracker.slnx        solution
Directory.Build.props    shared build settings (net10.0, nullable, warnings as errors)
src/                     production projects
tests/                   test projects
tools/                   operational tools, outside the four layers
  HT.SmokeCheck/         smoke check of the hosted demo (.NET console tool, references HT.Application only)
  hosting/               provisioning and teardown scripts of the hosted demo, with selftest.ps1
  pr-gates/              PR review gate scripts (see PR review flow)
  mutation/              job summary of the mutation-testing workflow (ADR 0022)
  guard-oracle/          tests of the Claude Code commit guard hook
docs/adr/                architecture decision records (0001-initial-setup.md)
specs/                   Spec Kit feature folders: spec, plan, tasks (001-accounts-and-access/)
.specify/                Spec Kit templates, scripts and the project constitution
```

## Getting started

Prerequisites:

- [.NET 10 SDK](https://dotnet.microsoft.com/download), then `dotnet tool restore`.
- SQL Server reachable as `.\COLL1` with integrated security. On another server, set the environment
  variables `HT_IT_CONNECTION` (integration tests), `HT_UI_CONNECTION` (UI and host tests) and
  `HT_AC_CONNECTION` (acceptance tests); the app itself uses `ConnectionStrings:HabitTracker` from
  `appsettings.Development.json`.
- The operator values in the User Secrets store of `HT.Ui`, kept out of source control. Choose your own
  values; each password needs at least 8 characters, with a number:
  - `Operator:AdministratorEmail` and `Operator:AdministratorPassword`: the first administrator, created at
    start;
  - `Operator:DemoPassword`: the password of the demo accounts `demo1@example.com` to `demo3@example.com`,
    created at start.

  ```bash
  dotnet user-secrets set "Operator:DemoPassword" "<your value>" --project src/HT.Ui
  ```

```bash
dotnet build HabitTracker.slnx
```

```bash
dotnet test HabitTracker.slnx
```

```bash
dotnet run --project src/HT.Ui --launch-profile https
```

Open `https://localhost:7194`; the session cookie is `Secure`, so use HTTPS. In Development the app applies
pending schema migrations at start, then creates the administrator and the demo accounts; the console shows
the results, never a password. The full walk-through:
[specs/001-accounts-and-access/quickstart.md](specs/001-accounts-and-access/quickstart.md).

Warnings are treated as errors — the build must stay warning-free.

## Hosted demo

Reviewers use one Azure-hosted instance with demo data until 2027-01-31. The Operator provisions it with
`tools/hosting/provision.ps1`, then deploys, refreshes and checks it with the manual GitHub Actions workflow
**Deploy demo** (`.github/workflows/deploy-demo.yml`); a merge never deploys. How to do each, and what the exam
submission gives reviewers: [docs/operations/hosted-demo.md](docs/operations/hosted-demo.md). Decisions:
[ADR 0015](docs/adr/0015-demo-hosting.md).

## Development workflow

Developed primarily through an agentic SDLC workflow with Claude Code (agent guidance in [CLAUDE.md](CLAUDE.md)):

1. Describe the feature or fix with [Spec Kit](https://github.com/github/spec-kit) (`/speckit-specify`, then `/speckit-clarify`, `/speckit-plan`, `/speckit-tasks`); artifacts land in `specs/NNN-<name>/`, checked against the [constitution](.specify/memory/constitution.md).
2. Resolve any relevant open questions from SPEC.md / ARCHITECTURE.md; record significant architectural decisions as ADRs in `docs/adr/`.
3. Implement on a dedicated branch, with unit, integration, and architecture tests as part of the feature.
4. Open a pull request against `master` and run `/process-pr-feedback` — see [PR review flow](#pr-review-flow).

## PR review flow

Two static analyzers run in parallel on every PR revision and on pushes to `master`:

| Gate | Source | Green means |
| --- | --- | --- |
| SonarQube Cloud | `.github/workflows/sonar.yml` → check `SonarCloud Code Analysis` | quality gate passed on the PR head (a run without `SONAR_TOKEN` or `CI_SQL_SA_PASSWORD` is *skipped*, not green) |
| CodeQL | GitHub code scanning default setup (C#, JS/TS, Actions) → check `CodeQL` | analysis finished and the PR adds no alert at or above the failure threshold |

The Sonar job also runs the integration and host tests against a SQL Server container. It needs two
repository secrets: `SONAR_TOKEN` and `CI_SQL_SA_PASSWORD` (a throwaway SA password for that container).

Next to the gates, **Mutation testing** (`.github/workflows/mutation.yml`) runs Stryker.NET on what a PR changed
in `HT.Domain` and `HT.Application`, with the unit tests. It only reports: the job summary lists each mutant no
test detected, with file and line, and it never blocks a PR. See [ADR 0022](docs/adr/0022-mutation-testing.md).

Then a human-controlled AI review:

1. Push the branch and open the PR.
2. In Claude Code run `/process-pr-feedback [PR number]`. It waits (bounded) for both gates on the **current head SHA**, reports the findings, fixes the justified ones and pushes (max two rounds per stage before it asks you).
3. When both gates are green it reports **Ready for manual Copilot review** and stops. Request the review yourself: `gh pr edit <N> --add-reviewer @copilot`, or *Reviewers → Copilot* in the PR page.
4. When Copilot has reviewed, run `/process-pr-feedback <N>` again; it triages Copilot's threads the same way and replies in each one (`Fixed in <sha>: …`, `Not changed: …`).
5. After you re-request Copilot on the fixed head, `/process-pr-feedback <N>` resolves the earlier threads with `tools/pr-gates/pr-resolve.ps1 -AcceptApproval -Apply`. A thread is resolved when its last reply is `Fixed in <sha>` with that commit in the head, and Copilot's review of the head either lists the finding as resolved or recommends approval without raising it again. Rejected, partial or disputed threads, re-raised findings and "Changes recommended" reviews stay open with a reason. See [ADR 0002](docs/adr/0002-copilot-thread-resolution.md).
6. Merge manually.

Gate status alone: `pwsh tools/pr-gates/pr-gates.ps1 -Pr <N>` (add `-Wait` to block until both gates settle). Greptile and the global `/pr-review` command are not used in this repository — see [ADR 0001](docs/adr/0001-pr-quality-gates.md).

## Status

Slice 1, accounts and access ([specs/001-accounts-and-access](specs/001-accounts-and-access/spec.md)), is implemented: registration, sign-in with a temporary block after failed attempts, sign-out, Profile with password change, the visitor and signed-in Home, the first administrator and the demo accounts at start. Slice 2, the habit catalog ([specs/002-habit-catalog](specs/002-habit-catalog/spec.md)), is implemented: the public catalog with search, filters and habit details, administrator curation of catalog habits (Draft, Published, Unpublished) with up to five suggested starting goals, private custom habits for registered users, and the seed catalog and the demo custom habits at start. Slice 4, goals ([specs/004-goals](specs/004-goals/spec.md)), is implemented, and its acceptance tests pass: Build and Reduce goals on catalog or custom habits with yes/no, count or duration targets on fixed days or a number of times per day or week, the Goals list and goal page with the commitments and evaluation periods it implies, goal counts and "Only habits I track" in the catalog, a confirmation before unpublishing a habit that goals use, the account's time zone and name on Profile, the Home greeting, and the demo goals at start. Slice 5, recording and evaluation ([specs/005-recording-and-evaluation](specs/005-recording-and-evaluation/spec.md)), is implemented, and its acceptance tests pass: records of what happened for a commitment or for a day or week of a period-based goal, as "Yes" or "No" or as an amount below, at or above the target, the evaluation states Upcoming, Due, Pending, Met, Failed and Missed with the 48-hour grace period, corrections of finalized results under the original rules, private notes, the goal page's History and Recent notes, and the demo account `demo4@example.com` with a history of results and notes at start, which the hosted demo refreshes daily. Slice 6, personal reports ([specs/007-personal-reports](specs/007-personal-reports/spec.md)), is implemented, and its acceptance tests pass: on the goal page each goal's consistency with its count, as in "90% (18 of 20)", or "N/A" while no result is final, its current and longest strict streak in the goal's unit (commitments, days or weeks), a strip of its latest 30 results and its trend against the target; every goal's figures and latest 15 results on the Goals page; the signed-in Home as a dashboard of the Due, Pending, Missed-this-week and Upcoming results with each goal's figures and the latest notes, shown in the app only; an example goal on the visitor Home; and the demo account `demo5@example.com` with 12 weeks of results and notes at start, which the hosted demo refreshes daily. Slice 7, excusals and pauses ([specs/008-excusals-and-pauses](specs/008-excusals-and-pauses/spec.md)), is implemented: excusing a Due or Pending commitment, with an optional reason, on the goal page or from a Pending row on the Home, and taking an excusal back while its grace period is open; pausing a goal from a start date to an end date, cancelling an upcoming pause and resuming early, with the goal page's Pauses card; the states Excused and Paused, a week of a per-week goal being Paused when any of its dates is, left out of consistency and neither extending nor breaking a streak; the Goals page's Paused tab with "Paused until"; and the demo account `demo6@example.com` with Excused results, a past and a current pause at start, which the hosted demo refreshes daily. Slice 8, goal changes ([specs/009-goal-changes](specs/009-goal-changes/spec.md)), is implemented: changing a goal's settings, which apply from the next boundary and leave finalized results under the rules they had; ending a goal with an outcome (Achieved, Abandoned or No longer relevant) and an optional note, after which it moves to the Goals page's Ended tab; starting a new attempt of an ended goal, with its own history and a streak that begins at zero, and viewing an earlier attempt with its results; the Profile's Goal history tab of every ended attempt; and the demo account `demo7@example.com` with a changed target, an ended goal, a goal on its second attempt and a goal history at start, which the hosted demo refreshes daily. Slice 9, community ([specs/010-community](specs/010-community/spec.md)), is implemented: opting in to community comparison on the Profile's Community tab with a unique public display name, which is off by default and can be changed or turned off at any time without touching private history, with the account's band now and what others can see; the public Community page, open to visitors, with the Consistency Bands 90%+, 70%+, 50%+ and Below 50% over a rolling 30 days, each listing its participants with at least 10 counted results alphabetically, and the catalog habit performance of Published catalog habits with its contributor count, or "Insufficient community data" below 5 contributors; the same performance on each catalog habit page, a Community link in the navigation and a Community section on the visitor Home; goals on custom habits never counted; and the demo accounts `demo8@example.com` to `demo15@example.com`, which fill every band and both sides of the 5-contributor minimum at start, refreshed daily by the hosted demo. Slice 10, suggest for catalog ([specs/011-suggest-for-catalog](specs/011-suggest-for-catalog/spec.md)), is implemented: "Suggest for catalog" on a custom habit sends a copy of its name, description, category, intent and icon with an optional message to the administrators, at most one waiting suggestion per habit, while the custom habit and its goals stay private and unchanged; the habit then shows the Tag "Suggested", and after the decision "Published in catalog", "Accepted" or "Not accepted" with the reason; the administrator's Suggestions tab lists the waiting suggestions oldest first with the sender's account name (or email), and a review form that starts from the copied fields can approve and publish, save as a Draft catalog habit or reject with an optional reason, each creating an independent catalog habit or none, with the decided suggestions under "Decided"; the Privacy page says what administrators can see; and the demo accounts `demo16@example.com` to `demo18@example.com` with waiting and decided suggestions at start, refreshed daily by the hosted demo. Slice 11, administration ([specs/012-administration](specs/012-administration/spec.md)), is implemented: "Send feedback" in the footer for registered users, with a topic (Something does not work, Idea for the app, Catalog content or Other) and a message of at most 1000 characters; the administrator's Feedback tab with Open, Resolved or all feedback and the sender's email, an Open count on the admin tabs, resolving and reopening an item, and a private internal note; the administrator's Accounts tab, which lists the registered users by email with a search and the filters All, Active and Deactivated, and shows account-level facts only, never private goals, records or notes; deactivating an account with a reason and reactivating it, after which a deactivated account is refused at sign-in with its own notice, its open sessions end, every use case refuses it, its data is kept unchanged and its community participation is suspended until it is reactivated; and the demo accounts `demo19@example.com` (deactivated) to `demo22@example.com` with three Open and one Resolved feedback item at start, refreshed daily by the hosted demo. Slice 12, showcase demo ([specs/013-showcase-demo](specs/013-showcase-demo/spec.md)), is implemented, without acceptance criteria by owner decision (ADR 0036): one more startup task, demo showcase loading, creates the demo account `demo23@example.com`, an ordinary user taking part in the community as "John Doe", with five goals on the catalog habits Yoga, Language practice, Saving money, Alcohol and Watching TV, about 15 weeks of records and notes before the run date, two excusals and a one-week vacation pause, at start, refreshed daily by the hosted demo; the Community page then shows "John Doe" in "90%+" and "Yoga" with 6 contributors, which the smoke check checks along with `demo23`'s goals. The next slices follow [docs/roadmap.md](docs/roadmap.md); features are implemented task by task.
