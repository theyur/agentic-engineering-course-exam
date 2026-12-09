# Tasks critic — Pass 1

**Date** — 2026-12-09  
**Artifact under review** — `specs/014-mcp-integration/tasks.md`  
**References reviewed** — F014 `spec.md`, `plan.md`, `research.md`, `data-model.md`, `quickstart.md` and `contracts/mcp.md`, the repository guidance and constitution, F009 Application contracts, and relevant Application, Identity, host, deployment and test code.  
**Verdict** — **REVISE**

## MAJOR-1 — Compose the new Application use cases and update the existing deactivation gate

- **Where** — `tasks.md:40–44` (T011–T015), `tasks.md:59–61` (T020–T022), `tasks.md:75–77` (T026–T028), `tasks.md:114` (T045).
- **Against** — `src/HT.Ui/Program.cs:29–30`; `src/HT.Application/ApplicationServiceCollectionExtensions.cs:25–65`; `tests/HT.IntegrationTests/Administration/DeactivatedActingUserTests.cs:50–63,76–112,133–153,161–176`; FR-022, HP-008, constitution III and V.
- **Reasoning** — T013 registers the credential store, and T015 and T035 describe host consumers, but no task names registration of the new Application services in the shared `AddHtApplication` composition used by the host and SQL-backed tests. Host-only registration would also skip the repository's reflective deactivated-account gate. With shared registration, the gate resolves each acting-user use case, invokes it with its sample table and checks its public `Outcome` and `Message`. The table has no `DateTimeOffset` for T011's supplied instant, or samples for new typed range/scope inputs. Registration and the corresponding sample/outcome updates belong with the new use cases so the usual entry points resolve them and the existing gate can exercise them.

## MAJOR-2 — Move real tool error verification after tool registration

- **Where** — `tasks.md:86,92–94` (T030, T033–T035), `tasks.md:122` (US5 dependencies).
- **Against** — `contracts/mcp.md:55`; `research.md:13`; `quickstart.md:25`; HP-005 and HP-014.
- **Reasoning** — T034 completes T030 before T035 binds and registers the actual personal tools. T030's unknown-tool and envelope cases can run at that point. The wrong-argument and malformed-date cases need a known tool with the intended binding to reach the required `isError: true` path. A tool-dispatch fault and a result sentinel also need an invokable tool. The task list neither supplies a registered substitute nor schedules these assertions again after T035. Split the early transport checks from checks that require the real tool binding so the verification checkpoint is executable.

## MAJOR-3 — Exercise grace boundaries and corrections in the HTTP parity matrix

- **Where** — `tasks.md:52–55` (T016–T018), `tasks.md:70–71` (T024–T025), `tasks.md:87` (T031), `tasks.md:104–105` (T038–T039).
- **Against** — `spec.md:172,219–222,323` (US5-AS5, FR-016–019 and SC-004); `plan.md:50–51`; `contracts/mcp.md:39,43`.
- **Reasoning** — T017 verifies grace boundaries in Application tests, and T025 verifies correctness after a record correction in SQL-backed Application tests. The public HTTP tasks name the community thresholds, but T031's generic same-time parity check does not require a personal transport comparison at the grace cut-off, after a correction, or across latest and selected attempts. A passing non-boundary parity fixture could leave those SC-004 cases unverified, including whether `graceEndsAt` goes from timestamp to JSON null and whether the corrected figures appear on the next request. Make the scenarios explicit in T031 and use the same supplied instant in each comparison.

## MINOR-1 — Give host fixtures a trusted origin and an isolated Development setup

- **Where** — `tasks.md:22–23` (T005–T006), `tasks.md:86` (T030), `tasks.md:114` (T045).
- **Against** — `tests/HT.UiTests/Host/HostFixture.cs:66–79`; `tests/HT.UiTests/Host/DerivedDatabaseHost.cs:78–85`; `src/HT.Ui/Operator/StartupTasks.cs:40`; `contracts/mcp.md:5–7`.
- **Reasoning** — The planned default lives in Development configuration. Existing shared host tests use Testing and provide settings explicitly. If Profile or startup needs validated endpoint options, its existing fixtures need an explicit test origin too. T030 also needs a real Development host with disposable settings and a database, since Development takes a different startup path. Naming those fixtures and settings removes ambiguity about the test configuration and keeps preexisting host behavior covered.

## MINOR-2 — Name rejected Origins and separate-account quota in host tests

- **Where** — `tasks.md:85,93` (T029, T034).
- **Against** — `plan.md:49`; `contracts/mcp.md:6–7`; `quickstart.md:25`.
- **Reasoning** — T029 names trusted or absent Origin and a per-account limit, but it does not say to assert 403 and no dispatch for an untrusted supplied Origin or that a second account can still dispatch after the first is throttled. These explicit cases distinguish origin validation from permissive handling, and an account partition from a global limiter.

## MINOR-3 — Verify the exact credential lifetime independently of the returned expiry

- **Where** — `tasks.md:33–34,40–42` (T007–T008, T011–T013).
- **Against** — `spec.md:82,94,197,230` (US1-AS1, US1-AS13, FR-002 and FR-024); `data-model.md:9–11,19–24`; `plan.md:49`.
- **Reasoning** — The task tests name just-before and exact-expiry checks, while the implementation rows describe validation against stored expiry. They do not say to assert that the stored and shown expiry is issuance plus 30 elapsed days. A test using the service's returned expiration as its expected boundary can pass for a wrong lifetime. The same tests can verify the post-password-change status and that an authorized reissue works, completing the sequence in US1-AS13.

## MINOR-4 — Record the planned own-goals timing in the local smoke run

- **Where** — `tasks.md:115` (T046).
- **Against** — `plan.md:18`; `quickstart.md:73–93`.
- **Reasoning** — The plan requires measuring representative own-goals reads during the smoke run. T046 requires the reads and sanitized interoperability evidence, and its referenced quickstart records discovery, results and cut-offs. Neither records a timing measurement. Without an explicit timing item the smoke task can pass without the planned performance evidence.

**Counts** — 3 MAJOR, 4 MINOR.

