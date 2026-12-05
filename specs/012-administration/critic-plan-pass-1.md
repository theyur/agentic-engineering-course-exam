# Critic pass 1: plan for 012-administration

**Verdict**: APPROVE
**Date**: 2026-12-05
**Reviewed**: specs/012-administration/plan.md, research.md, data-model.md, quickstart.md, contracts/application-api.md,
contracts/host.md; docs/adr/0033-account-administration.md, 0034-deactivated-accounts.md,
0035-demo-administration-loading.md; uncommitted CONTEXT.md and docs/roadmap.md changes

Verified as correct, so not raised below: 58 use cases with an acting user in 15 services (contracts table, plan Scale);
the four services without `IAccountStore` and their current constructors; ninth startup task / ADR 0032 item numbering;
smoke check numbering (11 checks today, so 12 is next); `DemoDataService.DemoEmails` = demo1 to demo3; the
`CommunityStore.Participants` read being shared by bands, summary and performance; `NamedTimeZone.DateAt`/`TimeAt`;
lower-case email normal form; cookie validation interval zero and the 30-minute circuit revalidation; the ten AC features
(F001, F002, F004, F005, F007 to F012).

## Notes

### MINOR-1: "Send feedback" inside the mobile menu conflicts with the menu's own Esc, close and focus handling
- **Where**: research.md R-13 "Send feedback" (FeedbackLauncher holds the button and the dialog; "`SiteNav`'s mobile menu
  renders it"; "focus back to the button"); contracts/host.md "Send feedback (HP-001)".
- **Against**: spec HP-001 ("Dialog focus rules of constitution IV apply"); constitution IV (Esc and × close, focus
  returns to the opener); `src/HT.Ui/Components/Layout/SiteNav.razor`.
- **Reasoning**: The mobile menu exists only inside `@if (_open == Menu.Mobile)` (SiteNav.razor ~66-97). SiteNav handles
  `@onkeydown` on its wrapping div, and Esc calls `CloseAsync` (~188-194). Choosing an item also closes the menu
  (`ChooseItemAsync`, ~196), and `CloseAsync` moves focus to the mobile menu button (~198-209). A launcher and dialog
  rendered inside that block are unmounted whenever the menu closes. An Esc pressed in the dialog bubbles to SiteNav,
  closes the menu and so destroys the dialog, and focus goes to the menu button, not to the "Send feedback" opener,
  which no longer exists. The plan does not say where the mobile variant's dialog lives or how the menu closing and
  the dialog interact, so as written the mobile path cannot meet the focus rule that host.md promises.

### MINOR-2: `SaveNoteAsync`'s order (unknown identifier before the note length) is not backed by the store mechanism
- **Where**: contracts/application-api.md "FeedbackReviewService" (step 4 "unknown identifier → NotFound; then its own
  checks"; `SaveNoteAsync` row); research.md R-07 ("Saving the note is an `UPDATE` by identifier; zero rows is
  `NotFound`"); data-model.md Ports (`TrySaveNoteAsync(FeedbackId, InternalNote?, ct)` → bool).
- **Against**: spec FR-015; locked acceptance.md AC-026 row 05 (an unknown identifier with a 501-character note must
  give "This feedback does not exist.").
- **Reasoning**: The port takes an already validated `InternalNote?`, so the service must run `InternalNote.TryCreate`
  before the write. If the zero-row `UPDATE` is the only unknown-identifier signal, as R-07 says, a 501-character note
  on an unknown item gets "The note can have at most 500 characters." and AC-026 row 05 fails. Keeping the contract's
  order needs a `FindAsync` before the length check, and neither R-07 nor the contract says so. R-07 and data-model
  also name the member differently (`SaveNoteAsync(id, note)` against `TrySaveNoteAsync(…) → bool`).

### MINOR-3: The password-change race ends in an unhandled exception, and the claim that Identity never writes the deactivation columns has no mechanism behind it
- **Where**: research.md R-02 rationale (a new `ConcurrencyStamp` makes a racing `ChangePasswordAsync` "fail instead of
  writing `DeactivatedAt = null` back"); data-model.md `AspNetUsers` (`DeactivatedAt` "… never by Identity's full-row
  update"); plan Risks "Concurrency"; Work order step 4 ("the password-change race").
- **Against**: `src/HT.Persistence/HtDbContext.cs:82-108` (every column the stores own is protected with
  `SetAfterSaveBehavior(PropertySaveBehavior.Ignore)`); `src/HT.Persistence/Identity/AccountStore.cs`
  `ChangePasswordAsync` (any Identity error other than `PasswordMismatch` throws `InvalidOperationException`).
- **Reasoning**: Without the established `Ignore` setting on the two new columns, Identity's full-row update does
  write `DeactivatedAt`/`DeactivationReason`, so data-model's "never" is false as planned. With the plan's mechanism, the
  racing password change gets Identity's `ConcurrencyFailure`, which `AccountStore` turns into an exception. The use
  case then neither answers "This account is deactivated." (FR-031) nor returns a named outcome (ADR 0005). The plan
  schedules an integration test for this race but gives no expected outcome, and it does not mention the
  repository's existing pattern.

### MINOR-4: R-04's account of a deactivation that races sign-in does not match the sign-in loop
- **Where**: research.md R-04 ("the save … loses, the loop re-reads the account and sees it deactivated"); ADR 0034
  "Sign-in" (the correct password "resets the failure count").
- **Against**: `src/HT.Application/Accounts/AccountService.cs:98-122` (the loop reuses the `passwordVersion` read once
  before it); `AccountStore.TrySaveSignInBlockAsync` (`WHERE SecurityStamp = @stamp` when a version is given); spec D-4.
- **Reasoning**: Deactivation renews the security stamp, so every retry with the old password version matches zero
  rows. Either the loop runs out and returns `Failed`, which is not the deactivated notice, or a new "deactivated after
  re-read" exit returns `Deactivated` without resetting the count. That contradicts D-4's "the correct password resets
  the failure count". The race is narrow, but R-04 promises behaviour the described design does not give, and it does
  not say which of the two outcomes is intended.

### MINOR-5: The deployment's success check is placed in `tools/hosting/`, where it does not exist
- **Where**: plan.md Work order step 5 ("the deployment check in `tools/hosting/` (run its self-test)");
  contracts/host.md "Startup task" ("The deployment's success check (`tools/hosting/`) requires the step's result").
- **Against**: `tools/hosting/` holds only `HostingFunctions.ps1`, `provision.ps1`, `selftest.ps1` and `teardown.ps1`,
  and none of them refers to startup tasks; `.github/workflows/deploy-demo.yml` step 12 runs the smoke check, which
  "decides success"; specs/011-suggest-for-catalog/contracts/host.md:120 (the success check runs the smoke check and
  needs the task's result through the check, with no log read).
- **Reasoning**: The requirement (HP-008) is met by smoke check 12 (Work order step 7). The step 5 instruction sends
  the implementer to change provisioning scripts and run their self-test for a check that lives elsewhere. That is a
  factual error, and it could produce an unneeded edit to `tools/hosting/`.

### MINOR-6: The smoke-check coverage entries are listed by nested type, but the coverage rule is keyed by port parameter
- **Where**: contracts/host.md "Smoke check 12" ("an entry for every data parameter of `IDemoAdministrationStore`'s data
  (`DemoAdministrationAccount`, `DemoFeedback`, `DemoDeactivation`)"); data-model.md Ports
  (`CreateAccountAsync(DemoAdministrationAccount, string password, DateTimeOffset runAt, ct)`).
- **Against**: specs/003-demo-hosting/contracts/smoke-check.md "Coverage rule" (one entry per data parameter of each
  port method, keyed by port, method, parameter name and parameter type); `tests/HT.UiTests/SmokeChecks/CoverageTests.cs`
  (explicit port list, per-parameter entries).
- **Reasoning**: With the planned signature, the entries `CoverageTests` checks are the account parameter, `password`
  and `runAt`. `DemoFeedback` and `DemoDeactivation` are not port parameters. As written, the contract names entries
  the test will not accept and leaves out `password` and `runAt`, so the total that `CoverageTests` and the
  smoke-check.md table pin (31 today) cannot be derived from the contract.

### MINOR-7: Direct unit tests are planned for an internal Application helper, but HT.Application may not grant internals to tests
- **Where**: research.md R-15 Unit ("`ActingAccountCheck`"); quickstart.md §1 table (row "`ActingAccountCheck`" in
  `HT.UnitTests/…/Application/Accounts`); research.md R-03 (`ActingAccountCheck` is internal).
- **Against**: `tests/HT.ArchitectureTests/AcSurfaceTests.cs` (HT.Application must grant no `InternalsVisibleTo`; the AC
  reference export refuses it, ADR 0010).
- **Reasoning**: An internal type in HT.Application cannot be called from `HT.UnitTests`, and making it visible fails
  the architecture gate. The listed test can only exist as tests through the services, which the quickstart's
  "Proves FR-031" row does not reflect.

### MINOR-8: The new `NO ACTION` foreign key clashes with the test helpers that delete accounts, and the risk is not acknowledged
- **Where**: research.md R-07 and data-model.md `Feedback.SenderId` (FK `ON DELETE NO ACTION`; "accounts are never
  deleted").
- **Against**: `tests/HT.IntegrationTests/Sql.cs:40-48` and `tests/HT.UiTests/Host/HostClient.cs:140-148`
  (`DELETE FROM [AspNetUsers] WHERE [UserName] = …`); `tests/HT.IntegrationTests/Habits/HabitAccounts.cs:13-16` (deletes
  an earlier account before creating it, used across 43 test files); `tests/HT.IntegrationTests/Operator/DemoLoadingTests.cs:18-21`
  (clears the fixed demo emails first "so the test must not depend on other tests"); `HtDbContext.cs:146,162,266`
  (every other user-owned table cascades).
- **Reasoning**: The app never deletes accounts, but the test infrastructure does, within one fixture database per run.
  Any new test that follows these helpers can hit a foreign-key violation: for example, a demo-administration-loading
  test modelled on `DemoLoadingTests` that deletes `demo20` to `demo22` after another test loaded their feedback. The
  plan's Risks do not mention this or name how the new tests avoid it.

### MINOR-9: How existing pages show the new `Deactivated` outcome is not stated
- **Where**: plan.md Risks ("An open interactive page … every use case it calls is refused"); Work order step 6;
  contracts/application-api.md "Changed: every use case …".
- **Against**: spec HP-006 and D-6 (an open page "cannot keep working"); existing pages map outcomes themselves, for
  example `src/HT.Ui/Components/Pages/Goals.razor:50-58` sends any non-`Found` result to `Navigation.NotFound()`, and
  dialogs such as `EditGoalSettings.razor:89` and `NewAttempt.razor:108` switch on named outcomes.
- **Reasoning**: Every outcome enum gains `Deactivated`, but the plan does not say whether an open page shows the
  refusal text, the Not found page, or nothing, and no bUnit test is listed for it. Behaviour across roughly 20 pages
  and dialogs is therefore left to chance in a slice whose security point is exactly this state.

### MINOR-10: The Accounts "Joined" text differs from the design preview, and the deviation is not acknowledged
- **Where**: contracts/host.md "Accounts tab" (Joined = `RegisteredMonthText`); data-model.md `AccountListEntry`
  (`RegisteredMonthText` "November 2026").
- **Against**: `design/pages/PageAdminAccounts.html` (Joined cells "Jul 2026", "Aug 2026", "Sep 2026", "Oct 2026");
  constitution IV ("Pages MUST follow the structure and wording of their previews"); spec "Design changes before
  build" (no change to the Joined format).
- **Reasoning**: The design shows a short month and the plan binds the long "member since" form. Either the preview
  needs a design change first (constitution IV, Work order step 1) or the view needs the short form. The plan does
  neither and does not record the difference.

### MINOR-11: The kept constructors skip FR-031's check, which is not recorded as an exception
- **Where**: research.md R-03 (the four earlier constructors "documented as skipping the check"); plan.md Risks first
  bullet; ADR 0034 Consequences.
- **Against**: spec FR-031 ("Every use case that takes an acting user MUST refuse …"); constitution "Workflow and
  Quality Gates" (each exception goes in Complexity Tracking with the simpler alternative).
- **Reasoning**: Four public constructors leave use cases that never refuse a deactivated acting user. The enforcing
  reflection test (R-03) checks only the instances `AddHtApplication` composes, so this bypass is untested by design.
  The plan explains it as needed for compile safety, but the Constitution Check and Complexity Tracking list only the
  ADR 0033 exception, so this deviation from a MUST requirement is never weighed there.

### MINOR-12: Counts and verification labels disagree across the artifacts
- **Where**: plan.md Scale/Scope ("1 check constraint"); quickstart.md §2 ("F012's 71 scenarios") and §4 ("covered by
  the revalidation unit test").
- **Against**: data-model.md (two check constraints: `CK_AspNetUsers_Deactivation` and `Topic BETWEEN 0 AND 3` on
  `Feedback`); `tests/HT.AcceptanceTests/Features/F012/administration.feature` (71 `Scenario` headers, 27 of them
  Scenario Outlines with Examples tables, so the number of run scenarios is larger); plan.md Work order step 5 and
  contracts/host.md "Sessions" (a host test of the cookie path; no revalidation unit test is listed in R-15).
- **Reasoning**: These are small, but the counts are what `/speckit-tasks` and the done report will be checked against.
  The 30-minute circuit path in particular is labelled as covered by a test that the plan does not schedule.

## Summary

0 MAJOR, 12 MINOR. The plan covers every FR, HP, user story and success criterion of the spec and the locked AC. Its
decisions are recorded in ADR 0033 to 0035, and its central claims check out against the code and the AC. No note
blocks `/speckit-tasks`. Settle MINOR-1 (the mobile-menu dialog), MINOR-2 (the note check order against locked
AC-026 row 05) and MINOR-3 (the password-change race outcome) before tasks are written, because each would otherwise
surface as a failing test or an accessibility defect during implementation. The rest are factual corrections (MINOR-5,
MINOR-6, MINOR-12) and unacknowledged risks or deviations that should be written down.
