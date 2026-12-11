# Tasks critic — Pass 4

**Date** — 2026-12-09  
**Artifact under review** — `specs/014-mcp-integration/tasks.md`  
**References reviewed** — F014 `spec.md`, `plan.md`, `research.md`, `data-model.md`, `quickstart.md`, `contracts/mcp.md`, `acceptance.md` and three prior tasks reports. Repository guidance, constitution, ADR 0037, earlier F001/F009/F010/F013 specifications, and relevant Application, Domain, Persistence, hosting, Profile and test code.  
**Verdict** — **APPROVE**  
**Verification scope** — Static review. Builds, tests and client checks remain pending.

## Pass 3 dispositions

| Pass 3 finding | Status | Evidence |
|---|---|---|
| MAJOR-1 — Schedule the issuance-response example check after Profile guidance is present | Resolved | T009 assigns setup-example checks to T036–T037. T036 requires the successful issuance response to contain the actual secret and all three copyable examples, and checks the displayed and copied values of each example. T037 and the parallel schedule run the check after the guidance renders (`tasks.md:35,44,95–96,132`). |
| MAJOR-2 — Validate unsupported state filters in the Application read | Resolved | T017 calls Application with an otherwise valid query and an undefined typed state. T021 rejects that value at the Application boundary. Both require the exact FR-016 outcome text (`tasks.md:53,60`). |
| MINOR-1 — Exercise expired token status at the Profile boundary | Resolved | T007, T008 and T009 check an issued credential at exact expiry. T008 requires a previously valid SQL-backed status and T009 requires the no-valid-token Profile state without either timestamp (`tasks.md:33–35`). |

## Pass 2 regression check

| Pass 2 finding | Status | Evidence |
|---|---|---|
| MAJOR-1 — Calculate and verify figures for each ended-history item | Resolved | T026 evaluates each selected attempt using its own records and the supplied instant. T023 and T025 assert independent expected figures for earlier and restarted attempts. T023 includes N/A for a never-begun attempt, and T031 checks both wire lists (`tasks.md:69–75,87`). |
| MAJOR-2 — Apply and verify the input contract for all four public tools | Resolved | T038–T042 preserve exact public schemas, strict typed binding, rejection of undeclared arguments and invalid supplied values, sanitized tool errors and the complete discovery allowlist (`tasks.md:104–108`). |
| MINOR-1 — Verify the persisted and displayed credential timestamps | Resolved | T007–T009 independently derive the expected expiry from the controlled issuance instant and compare the Application, SQL and Profile timestamps (`tasks.md:33–35`). |
| MINOR-2 — Name the dispatch probe for the early authorization checkpoint | Resolved | T029 and T034 preserve the test-only probe and positive controls for both dispatch restrictions and separate-account allowance (`tasks.md:85,93,122`). |
| MINOR-3 — Include the existing Profile component fixtures in the dependency changes | Resolved | T015 names `PageServices.cs` and both Profile bUnit suites, supplies the extra dependencies and preserves their assertions. T045 includes them in the full verification (`tasks.md:44,114`). |

## Pass 1 regression check

| Pass 1 finding | Status | Evidence |
|---|---|---|
| MAJOR-1 — Compose the new Application use cases and update the existing deactivation gate | Resolved | T011, T022 and T028 retain `AddHtApplication` registration. T015, T022, T028 and T045 retain the typed samples and deactivation verification. The shared edits are sequenced (`tasks.md:40,44,61,77,114,121`). |
| MAJOR-2 — Move real tool error verification after tool registration | Resolved | T030 partitions transport and registered-tool checks. T034 runs the transport cases, and T035 runs the tool cases after registration (`tasks.md:86,93–94,122`). |
| MAJOR-3 — Exercise grace boundaries and corrections in the HTTP parity matrix | Resolved | T031 retains the two sides of the grace cut-off and JSON null, a correction at fixed time, and own-goals, goal and attempt scopes (`tasks.md:87`). |
| MINOR-1 — Give host fixtures a trusted origin and an isolated Development setup | Resolved | T006 retains explicit origin settings for both Testing fixtures. T030 retains its isolated Development host with a trusted origin, disposable database and test-owned startup settings (`tasks.md:23,86,114`). |
| MINOR-2 — Name rejected Origins and separate-account quota in host tests | Resolved | T029 and T034 retain 403 and no dispatch for a rejected Origin, and a successful request from a second account while the first is throttled (`tasks.md:85,93`). |
| MINOR-3 — Verify the exact credential lifetime independently of the returned expiry | Resolved | T007–T009 retain independent issuance and expiry expectations, and T008 still checks status and authorized reissue after password change (`tasks.md:33–35,40`). |
| MINOR-4 — Record the planned own-goals timing in the local smoke run | Resolved | T046 still requires elapsed times for representative `list_current_goals` reads (`tasks.md:115`). |

## MINOR-1 — Check secret redaction during Profile issuance

- **Where** — `tasks.md:35,44,86,92,95–96` (T009, T015, T030, T033, T036–T037).
- **Against** — `spec.md:252,261` (HP-010 and HP-016), `contracts/mcp.md:7,59`, `src/HT.Ui/Program.cs:81–94`, and `tests/HT.UiTests/Host/HostFixture.cs:73–81`.
- **Reasoning** — T030 checks diagnostic redaction on the MCP route, whose exception handling T033 isolates from the browser pipeline. T009 and T036 check where a newly issued secret appears in the Profile response and browser state. They leave diagnostics from the browser issuance path unchecked, even though this path creates the secret and HP-010 also covers its logs, exception messages and telemetry. The host fixture already captures logs. Use the issued value as a sentinel for the Profile issuance and replacement checks.
- **Continues** — new.

## MINOR-2 — Verify range consistency at an unrepresentable evaluation boundary

- **Where** — `tasks.md:53,59,71,77` (T017, T020, T025, T028).
- **Against** — `spec.md:219–220` (FR-016 and FR-017), `plan.md:58–60`, and `data-model.md:43–47`.
- **Reasoning** — T017 explicitly tests boundary representability through the evaluation-results read. T028 reuses bounded evaluation in range consistency, where T025 names invalid ranges and no final results. A representable 1–366-date input can still include a period with an unrepresentable boundary. A range consistency adapter could turn that failure into zero counts and N/A while still rejecting reversed or oversized ranges. Specify a direct range consistency assertion for that case and a successful zero-count result when there is no applicable entry at the boundary.
- **Continues** — new.

**Counts** — 0 MAJOR, 2 MINOR. Pass 3 — 3 Resolved, 0 Partly, 0 Unresolved. Pass 2 regression check — 5 Resolved, 0 Partly, 0 Unresolved. Pass 1 regression check — 7 Resolved, 0 Partly, 0 Unresolved.
