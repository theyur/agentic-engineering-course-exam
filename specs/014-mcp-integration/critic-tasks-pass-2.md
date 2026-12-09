# Tasks critic — Pass 2

**Date** — 2026-12-09  
**Artifact under review** — `specs/014-mcp-integration/tasks.md`  
**References reviewed** — F014 `spec.md`, `plan.md`, `research.md`, `data-model.md`, `quickstart.md`, `contracts/mcp.md` and `critic-tasks-pass-1.md`, repository guidance and constitution, F009 Application contracts, and relevant Application, Domain, Identity, host, deployment and test code.  
**Verdict** — **REVISE**  
**Verification scope** — Static artifact and source review. Runtime behavior remains unverified.

## Pass 1 dispositions

| Pass 1 finding | Status | Evidence |
|---|---|---|
| MAJOR-1 — Compose the new Application use cases and update the existing deactivation gate | Resolved | T011, T022 and T028 register the new services in `AddHtApplication`. T015, T022 and T028 add the time and typed samples and preserve the existing outcome and message. The shared-file order is explicit in `tasks.md:121`. |
| MAJOR-2 — Move real tool error verification after tool registration | Resolved | T030 partitions its cases. T034 runs transport-only cases and T035 runs the known-tool binding, dispatch fault and result-redaction cases after personal registration. `tasks.md:122` repeats the order. |
| MAJOR-3 — Exercise grace boundaries and corrections in the HTTP parity matrix | Resolved | T031 explicitly covers both sides of the Pending-to-Missed boundary and the nullable grace field, a historical correction at fixed time, and own-goals, latest-goal and selected-attempt scopes. |
| MINOR-1 — Give host fixtures a trusted origin and an isolated Development setup | Resolved | T006 supplies the trusted origin in both named Testing host fixtures. T030 specifies an isolated Development host, a trusted origin, a disposable SQL Server database and test-owned startup settings. T045 names both environments. |
| MINOR-2 — Name rejected Origins and separate-account quota in host tests | Resolved | T029 names both 403 with no dispatch and a second account dispatching while the first is throttled. The execution checkpoint for dispatch-specific assertions is covered separately below. |
| MINOR-3 — Verify the exact credential lifetime independently of the returned expiry | Partly | T007 fixes the validation expectation to issuance plus 30 elapsed days, T011 specifies the exact calculation, and T008 covers status and reissue after password change. T008 and T009 still lack exact timestamp assertions at the storage and Profile boundaries. See MINOR-1. |
| MINOR-4 — Record the planned own-goals timing in the local smoke run | Resolved | T046 explicitly requires elapsed-time evidence for representative `list_current_goals` reads. |

## MAJOR-1 — Calculate and verify figures for each ended-history item

- **Where** — `tasks.md:69–71,75,87` (T023, T025, T026, T031).
- **Against** — `spec.md:128,211` (US3-AS1, FR-013), `data-model.md:33–34`, `contracts/mcp.md:41–42`, and `src/HT.Application/Reports/AttemptService.cs:68–75,125–182` with `src/HT.Application/Reports/EndedAttemptView.cs:10–34`.
- **Reasoning** — F014 requires attempt-specific consistency and streak figures in both lists. The existing ended-history path T026 cites deliberately reads no records, and its returned view carries no figures. The existing goal-attempt list already has the per-attempt evaluation path. T023 checks list metadata and T031 checks transport against the new Application output. Those checks could pass if the new ended-history projection populated its required figures with defaults or values from the latest attempt. Have T026 reuse the supplied-time attempt evaluation for each ended item and have T023 or T025 assert distinct expected figures across an ended attempt and its restarted successor, including N/A for an attempt with no evaluation dates.
- **Continues** — new.

## MAJOR-2 — Apply and verify the input contract for all four public tools

- **Where** — `tasks.md:87,94,104–108,122` (T031, T035, T038–T042, US4 dependency).
- **Against** — `spec.md:244–246` (HP-005 and HP-006), `contracts/mcp.md:11,21–30,55`, `src/HT.Application/Habits/CatalogService.cs:72–75,136–140`, and `src/HT.Application/Community/CommunityService.cs:135–139,159–180`.
- **Reasoning** — T031 and T035 require exact schemas and strict inputs for the six personal tools. The public tasks direct output mapping, business parity and discovery allowlist checks. The contract also requires all four public tools to advertise their argument schemas and reject extra properties, including an account ID, as well as invalid typed arguments such as a null habit ID. The public Application overloads receive typed inputs and cannot enforce these rules on submitted JSON. A valid-call case carrying an undeclared property could pass the planned public checks even if the host silently ignored it. Make the same schema and binding rules explicit in T040–T042 and test public discovery plus representative invalid calls after registration.
- **Continues** — new.

## MINOR-1 — Verify the persisted and displayed credential timestamps

- **Where** — `tasks.md:33–35,40` (T007–T009, T011).
- **Against** — `spec.md:82–83,197,260` (US1-AS1 and AS2, FR-002, HP-015), `data-model.md:7–19`, and `contracts/mcp.md:59`.
- **Reasoning** — T007 now calculates the validation cut-off from the known issuance instant. T008 names verifier and slot invariants, and T009 names the page states. Add assertions for the persisted issuance and expiry and the Profile status at that same controlled time. This catches a status projection or UI formatting mistake even when the authentication cut-off is correct.
- **Continues** — pass 1 MINOR-3.

## MINOR-2 — Name the dispatch probe for the early authorization checkpoint

- **Where** — `tasks.md:85,93–94,122` (T029, T034–T035, US5 dependencies).
- **Against** — `plan.md:49`, `research.md:11`, and `contracts/mcp.md:6–7`.
- **Reasoning** — T034 runs T029 before the first production read tools are bound at T035. Status, challenge and quota-window checks can run against the earlier transport. The assertions for no dispatch on 403 and 429, and for the second account reaching dispatch, need an observable successful dispatch path. Name an instrumented test probe for T034 or schedule those assertions against a known tool at T035. That gives the negative dispatch checks a positive control.
- **Continues** — new.

## MINOR-3 — Include the existing Profile component fixtures in the dependency changes

- **Where** — `tasks.md:23,35,44,114` (T006, T009, T015, T045).
- **Against** — `src/HT.Ui/Components/Pages/Profile.razor:153–165`, `tests/HT.UiTests/Components/Pages/PageServices.cs:125–155`, `tests/HT.UiTests/Components/Pages/ProfilePageGoalHistoryTests.cs:37–46,143–159`, and `tests/HT.UiTests/Components/Pages/ProfilePageCommunityTests.cs:36–46,214–224`.
- **Reasoning** — T006 supplies endpoint options to the full Testing hosts. The existing Profile history and community component suites construct bUnit service providers separately and also render the registered user's Account state. Profile or its new child will need endpoint and lifecycle dependencies there too. Name the applicable bUnit setup or component stubs in T015 so those suites continue exercising their existing Profile behavior after the new section is composed.
- **Continues** — new.

**Counts** — 2 MAJOR, 3 MINOR. Earlier findings — 6 Resolved, 1 Partly, 0 Unresolved.
