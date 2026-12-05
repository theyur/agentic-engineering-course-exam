# PR description draft: slice 11, administration

Title: `feat(administration): ✨ slice 11, feedback review and account deactivation`

## Summary

Slice 11 ([spec](spec.md), [plan](plan.md), [tasks](tasks.md); ADRs 0033 to 0035) adds SPEC §8's administration:

- **Send feedback** (US1): registered users send feedback from "Send feedback" in the Footer and the mobile menu
  (FeedbackDialog: one of four topics and a message of at most 1000 characters). Administrators see the sender's
  email.
- **Review feedback** (US2): the administrator's Feedback tab lists Open, Resolved or all feedback, with an Open
  count on the admin Tabs. An administrator resolves and reopens an item and keeps an internal note of at most
  500 characters on it.
- **Deactivate and reactivate accounts** (US3): the Accounts tab lists registered users by email, with a search and
  the filters All, Active and Deactivated, and shows account-level facts only (ADR 0033). Deactivation needs a reason
  of at most 500 characters. A deactivated account is refused at sign-in with its own notice. Its sessions end
  through the security stamp and the revalidation check, and every use case with an acting user refuses it with
  "This account is deactivated." (ADR 0034). Its data is kept unchanged, and reactivation restores access.
- **Community suspension** (US4): a deactivated participant leaves the Consistency Bands and the catalog habit
  performance until reactivated. Its participation setting is kept.
- **Demo administration data** (US5): the ninth startup task creates `demo19@example.com` (deactivated) to
  `demo22@example.com` with three Open and one Resolved feedback item (ADR 0035). Smoke check 12 checks them on
  the hosted demo.

Privacy boundary: no administrator use case or view reads a goal, record, note, custom habit or figure. The reflection
test `AdministrationViewMemberTests` and the R-11 field test in `AccountAdministrationWorkflowTests` enforce this.

## Public API comparison (T081, research R-16)

The `roslynator list-symbols --visibility public --depth member` output of `HT.Domain`, `HT.Application` and
`HT.Persistence` was regenerated and diffed against T002's baseline (commit `34bb401`).

- **Removed or changed lines: none** in the three projects. No existing constructor, method signature, positional
  record or port member changed. Every appended `Deactivated` enum member is last, because no existing member's value
  changed.
- **Members added to existing types: all allowed** ("Locked AC code" in tasks.md):
  - `Account.Deactivation` (init property);
  - `Deactivated` appended to `SignInOutcome` and to the 54 outcome enums of use cases with an acting user;
  - `AccountTexts.Deactivated` and `AccountTexts.SignInDeactivated`, and `DateTexts.ShortMonthYear`;
  - the new constructors that also take `IAccountStore` on `CatalogService`, `CatalogAdministrationService`,
    `CustomHabitService` and `HabitSuggestionService`, with the earlier constructors kept;
  - `HtUser.DeactivatedAt` and `HtUser.DeactivationReason`.

  The static `Deactivated` results are internal, so they are not in the listing.
- **New types: all listed in data-model.md or contracts/:**
  - `HT.Domain.Accounts`: `AccountDeactivation`, `DeactivationReason`, `DeactivationReasonProblem`;
  - `HT.Domain.Feedback`: `FeedbackId`, `FeedbackMessage`, `InternalNote`, `FeedbackState`, `FeedbackTextProblem`,
    `FeedbackTopic`;
  - `HT.Application.Administration`: 15 types (the service, its port `IAccountAdministrationStore`, the results,
    outcomes, filter, state, `AccountListEntry`, `AccountTarget`, `RegisteredAccountRecord`, `AdministrationTexts`);
  - `HT.Application.Feedback`: 21 types (the two services, the port `IFeedbackStore`, the results, outcomes, filter,
    views, `FeedbackRecord`, `FeedbackTexts`);
  - `HT.Application.Operator`: 11 demo administration types (`DemoAdministrationService`, `IDemoAdministrationStore`,
    `DemoAdministration`, `DemoAdministrationAccount`, `DemoDeactivation`, `DemoFeedback`, the results and outcomes);
  - `HT.Persistence`: the EF Core migration class `Administration` (`20261205130739_Administration`), public as
    every earlier migration is.
- T078: every `FeedbackTexts`, `AdministrationTexts` and `DemoAdministration` member, and every new public type of
  `HT.Ui` (`DeactivatedSession`) and `tools/HT.SmokeCheck` (`FeedbackListRow`, `AccountListRow` and the
  `PageReader` readers), is named in data-model.md or contracts/. Nothing was missing.

Verdict: **compatible**. The locked F001 to F011 AC code compiles unchanged.

## Verification

- `dotnet build HabitTracker.slnx`: 0 warnings (`TreatWarningsAsErrors`).
- `dotnet test HabitTracker.slnx`: all pass. Unit 4,796, architecture 349, UI 1,555, integration 456; 7,156 in
  total.
- Mutation testing (ADR 0022, whole projects, from a worktree):
  - `HT.Domain` 97.34%, with no survivor in slice 11's types.
  - `HT.Application` 86.81% before the fixes and 87.91% after them. Slice 11's survivors were handled:
    - a test for the single password re-check after a deactivation race;
    - unit tests for `AdministrationTexts`' built texts;
    - the sign-in's password fallback is computed once;
    - `// Stryker disable once` on the proven equivalent mutants: the `IsDeactivated` branch of the catalog
      administration and custom habit services, and the "HH:mm" format of `FeedbackTexts.SentLine`.

    The remaining slice 11 survivors are `ConfigureAwait(false)` → `true`, which ADR 0022 counts but does not list.
    The other survivors in files this slice touched (`AccountService`, `CatalogAdministrationService`,
    `CustomHabitService`) are on lines from slices 1 and 2.
- Analyzers (T079): Roslynator 1,079 diagnostics, 84 of them not from the compiler (996 and 82 after slice 10);
  `jb inspectcode -e=WARNING` 279 (277 after slice 10, 307 before this slice's fixes). The `CLAUDE.md` baseline
  paragraph says what remains.
- Acceptance tests: all 1,794 pass (`run-002/analyze-2`): F012's 71 criteria in 138 cases, and 1,656 regression
  cases of F001 to F011, unchanged. The first analysis found one defect in the locked criteria: AC-011's two rows
  shared one email (judge verdict `SPEC_AMBIGUITY`). AC-011 now uses one email per row; sources and features were
  unlocked, fixed, translated again and locked. No criterion is skipped.
- quickstart.md section 3 (the manual walk against a fresh local database, T082) is not done yet: it needs the owner,
  because it signs in with the demo and administrator passwords from User Secrets and resets the local database. The
  routes, sign-in notice, session end and smoke check 12 are covered by host tests against a real host. Section 4
  waits for the hosted demo.

## Notes for the owner

- **SPEC §3 (D-1).** The registered-user line of SPEC §3 should gain "send feedback to the administrators". The
  spec's Clarifications leave this edit to you in this PR; the slice does not touch `SPEC.md`.
- **Two test changes that tasks.md does not list as on purpose.** Both are mechanical, but please review them:
  - `tests/HT.IntegrationTests/Community/CommunityMigrationTests.cs`: the accounts and the non-participant read-back
    now run at the latest schema, in their own scope after the migration steps. Since slice 11, `AccountStore` and
    `CommunityStore` read the deactivation columns, which the Community migration's schema does not have yet. The
    assertions are unchanged.
  - `tests/HT.UnitTests/Application/Suggestions/SuggestionQueueTests.cs`: the assertion that the queue reads no
    account (`Assert.Empty(_accounts.FoundIds)`) now expects the acting user's own account read three times for a
    registered caller. These are the FR-031 deactivated checks, before the role check. Still no other store call;
    the anonymous visitor still causes no read.
- **`HtDialog.StopKeyPropagation`.** A new parameter (default false) that adds
  `@onkeydown:stopPropagation` to the shared dialog. Only the FeedbackDialog sets it, so Esc in the dialog opened
  from the mobile menu closes only the dialog and not the menu as well (research R-13). The other dialogs keep their
  behaviour.
- **Shared hosted demo.** Every reviewer shares the administrator sign-in, so a reviewer can deactivate demo
  accounts, reactivate `demo19` or resolve demo feedback until the next refresh. Smoke check 12 fails in the meantime
  (`docs/operations/hosted-demo.md`).

🤖 Generated with [Claude Code](https://claude.com/claude-code)
