# Tasks critic — Pass 3

**Date** — 2026-12-09  
**Artifact under review** — `specs/014-mcp-integration/tasks.md`  
**References reviewed** — F014 `spec.md`, `plan.md`, `research.md`, `data-model.md`, `quickstart.md`, `contracts/mcp.md` and both earlier tasks reports, repository guidance and constitution, F009, F010 and F013 specs, and relevant Application, Domain, Persistence, Profile, hosting and test code.  
**Verdict** — **REVISE**  
**Verification scope** — Static artifact and source review. Runtime verification remains pending.

## Pass 2 dispositions

| Pass 2 finding | Status | Evidence |
|---|---|---|
| MAJOR-1 — Calculate and verify figures for each ended-history item | Resolved | T026 requires the existing supplied-time evaluation of each selected attempt with its owner-scoped records. T023 and T025 require independent expected consistency and streak figures for distinct ended and restarted attempts, including no-evaluation N/A in T023. T031 verifies the figures of each item through both HTTP lists (`tasks.md:69–75,87`). |
| MAJOR-2 — Apply and verify the input contract for all four public tools | Resolved | T038–T039 cover discovery schemas and sanitized invalid-input results, including extra arguments, account IDs and supplied-null IDs. T040–T041 bind strict inputs and T042 exercises all four registered tools and the ten-tool allowlist (`tasks.md:104–108`). |
| MINOR-1 — Verify the persisted and displayed credential timestamps | Resolved | T007 compares issuance and status to controlled expectations, T008 compares persisted timestamps to the same independently determined lifetime and T009 verifies the displayed times (`tasks.md:33–35`). |
| MINOR-2 — Name the dispatch probe for the early authorization checkpoint | Resolved | T029 and T034 name and use an instrumented test-only read tool to prove dispatch works, stops for 403/429, and continues for another account. The dependencies repeat that checkpoint (`tasks.md:85,93,122`). |
| MINOR-3 — Include the existing Profile component fixtures in the dependency changes | Resolved | T015 names `PageServices.cs` and both pre-existing Profile bUnit suites, requires the lifecycle and endpoint dependencies, and retains their assertions. T045 explicitly includes those suites in verification (`tasks.md:44,114`). |

## Pass 1 regression check

| Pass 1 finding | Status | Evidence |
|---|---|---|
| MAJOR-1 — Compose new Application use cases and update the deactivation gate | Resolved | T011, T022 and T028 preserve shared registration. T015, T022 and T028 preserve the deactivation gate updates and T045 names the gate (`tasks.md:40,44,61,77,114,121`). |
| MAJOR-2 — Move real tool error verification after tool registration | Resolved | T030 and T034–T035 preserve the transport-only and registered-tool verification checkpoints (`tasks.md:86,93–94,122`). |
| MAJOR-3 — Exercise grace boundaries and corrections in HTTP parity | Resolved | T031 still calls for parity on both sides of the grace boundary, a correction at fixed time, and all three scopes (`tasks.md:87`). |
| MINOR-1 — Give host fixtures a trusted origin and isolated Development setup | Resolved | T006 and T030 retain the explicit Testing fixture origins and isolated Development settings and database (`tasks.md:23,86,114`). |
| MINOR-2 — Name rejected Origins and separate-account quota in host tests | Resolved | T029 and T034 preserve both scenarios and now specify the test-only dispatch probe (`tasks.md:85,93`). |
| MINOR-3 — Verify the exact credential lifetime independently of the returned expiry | Resolved | T007–T009 now independently check the cut-off and timestamps at Application, SQL and Profile. T008 retains the password-change status and reissue check (`tasks.md:33–35,40`). |
| MINOR-4 — Record the planned own-goals timing in the local smoke run | Resolved | T046 retains elapsed-time evidence for representative `list_current_goals` reads (`tasks.md:115`). |

## MAJOR-1 — Schedule the issuance-response example check after Profile guidance is present

- **Where** — `tasks.md:35,44,95–96,132` (T009, T015, T036–T037 and the US5 parallel order).
- **Against** — `spec.md:261–262` (HP-016–017), `contracts/mcp.md:59–60`, and `plan.md:52`.
- **Reasoning** — T015 completes all of T009 at the US1 Profile checkpoint. T009 includes verifying the actual issuance secret is absent from the setup examples. T036–T037 add and verify those examples after the Profile baseline. The strict check needs all three examples to be present in the same issuance response that contains a real secret. An absence assertion at T015 can pass on a page with no examples, and a placeholder test on a status-only page cannot detect a secret substituted only during issuance. Keep the URL and browser-state assertions in US1 and schedule the three positive placeholder checks on the issuance response at T037.
- **Continues** — new.

## MAJOR-2 — Validate unsupported state filters in the Application read

- **Where** — `tasks.md:53,58–60,86–87,94` (T017, T019–T021, T030–T031, T035).
- **Against** — `spec.md:63–64,114,219,223` (US2-AS9, FR-016 and FR-020), `contracts/mcp.md:26,55`, `src/HT.Domain/Evaluation/EvaluationState.cs:10–20` and the existing typed-enum validation pattern in `src/HT.Application/Goals/GoalChangeService.cs:176–179`.
- **Reasoning** — T017 exercises the defined states and exact filtering. T021 directs filtering after scope and evaluation. An ordinary typed C# enum still admits undefined values and an equality filter would return an empty result for one. T030–T031 and T035 can reject such input at the wire boundary independently, leaving the direct Application behavior required by FR-016 unverified. Add explicit Application validation and a T017 case where an unsupported filter in an otherwise valid query yields the specified validation result and message, “Choose a valid evaluation state.”
- **Continues** — new.

## MINOR-1 — Exercise expired token status at the Profile boundary

- **Where** — `tasks.md:33–35` (T007–T009).
- **Against** — `spec.md:177,199,202,285,289` (FR-004, FR-007 and HP-028) and `contracts/mcp.md:59`.
- **Reasoning** — The revised tasks independently verify the issued and displayed timestamps and reject authentication at exact expiry. The no-valid-token Profile state can still be exercised using only never-issued, revoked or password-changed accounts. Drive a previously valid token to exact expiry using controlled time and verify the status and Profile omit issuance and expiry and show no valid token. That checks the status path for the same inclusive expiry rule.
- **Continues** — new.

**Counts** — 2 MAJOR, 1 MINOR. Pass 2 — 5 Resolved, 0 Partly, 0 Unresolved. Pass 1 regression check — 7 Resolved, 0 Partly, 0 Unresolved.
