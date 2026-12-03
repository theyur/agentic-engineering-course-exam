# Judge report — F010 / run-001 / analyze-1

Regression: 1418 scenarios, all passed. Current feature (F010): 116 scenarios, 49 passed, 34 failed, 33 pending. All 67
non-passed scenarios fail at **binding time**, before the system is ever called. The cause is regex patterns with
**optional capturing groups** in the F010 step definitions. When an optional group does not match, Reqnroll drops it
from the argument list, so the argument count no longer equals the method's parameter count. Depending on the step,
Reqnroll then raises "Parameter count mismatch" (failed) or reports the step as unbound (pending, "none of them have
matching scope ... WhenSteps.WhenTheActorReads()", which is another feature's binding). No failure tells us anything
about the implementation.

The two faulty binding sites:

- **Cause A**: `tests/HT.AcceptanceTests/StepDefinitions/F010/WhenSteps.cs` lines 27, 37, 45, 53, 74, 81, 88 and 96 all start
  with `^(?:at (T) )?`. Every When step written without a leading "at T" leaves that group unmatched: "reads the
  participation", "takes part as", "turns participation off", "turns participation off with the name", "the anonymous
  visitor reads the bands", "reads the band summary", "reads the bands and the band summary" and "reads the catalog
  habit performance list".
- **Cause B**: `tests/HT.AcceptanceTests/StepDefinitions/F010/GivenSteps.cs` line 290 (`GivenAtTimeExcuses`) has the
  optional capturing group `( of that goal)?`. "excuses 2026-11-20 without a reason" leaves it unmatched, so 4 arguments
  are passed to a method with 5 parameters.

I checked the failing step texts against `specs/010-community/acceptance.md`, for example line 353 ("turns participation
off with the name <name>") and line 478 ("excuses 2026-11-20 without a reason"). The Gherkin uses the reviewed
wording, so none of these is a translation fault.

## Summary
| Feature/AC | Scope (current / regression) | Verdict | Confidence | One-line reason |
|---|---|---|---|---|
| F010/AC-001 | current | TEST_FAULT | high | "reads the participation" (no "at T") does not bind: optional capturing time group (Cause A) |
| F010/AC-002 | current | TEST_FAULT | high | "takes part as" without "at T": parameter count mismatch (Cause A) |
| F010/AC-003 | current | TEST_FAULT | high | "takes part as" parameter count mismatch (Cause A) |
| F010/AC-004 (rows 01, 02) | current | TEST_FAULT | high | "takes part as" parameter count mismatch (Cause A) |
| F010/AC-005 (rows 01-03) | current | TEST_FAULT | high | "takes part as" parameter count mismatch (Cause A) |
| F010/AC-006 (rows 01-03) | current | TEST_FAULT | high | "takes part as" parameter count mismatch (Cause A) |
| F010/AC-007 (rows 01-03) | current | TEST_FAULT | high | "takes part as" parameter count mismatch (Cause A) |
| F010/AC-008 (rows 01, 02) | current | TEST_FAULT | high | "takes part as" parameter count mismatch (Cause A) |
| F010/AC-009 | current | TEST_FAULT | high | "takes part as" parameter count mismatch (Cause A) |
| F010/AC-010 | current | TEST_FAULT | high | "turns participation off" parameter count mismatch (Cause A) |
| F010/AC-011 (rows 01-05) | current | TEST_FAULT | high | "turns participation off with the name" parameter count mismatch (Cause A) |
| F010/AC-012 | current | TEST_FAULT | high | "takes part as" parameter count mismatch (Cause A) |
| F010/AC-013 | current | TEST_FAULT | high | "takes part as" parameter count mismatch (Cause A) |
| F010/AC-014 (rows 01-05) | current | TEST_FAULT | high | row 01 "reads the participation" unbound; rows 02-05 "takes part as" / "turns participation off" mismatch (Cause A) |
| F010/AC-015 | current | TEST_FAULT | high | "takes part as" parameter count mismatch (Cause A) |
| F010/AC-016 (rows 01-04) | current | TEST_FAULT | high | row 01 "reads the participation" unbound; rows 02-04 mismatch (Cause A) |
| F010/AC-017 | current | TEST_FAULT | high | "the anonymous visitor reads the bands" unbound (Cause A) |
| F010/AC-018 | current | TEST_FAULT | high | "reads the bands" unbound (Cause A) |
| F010/AC-019 (rows 01-08) | current | TEST_FAULT | high | "reads the bands" unbound (Cause A) |
| F010/AC-020 (rows 01, 02) | current | TEST_FAULT | high | "reads the bands" unbound (Cause A) |
| F010/AC-021 | current | TEST_FAULT | high | "excuses D without a reason" parameter count mismatch (Cause B), then "reads the bands" unbound (Cause A) |
| F010/AC-022 | current | TEST_FAULT | high | "reads the bands" unbound (Cause A) |
| F010/AC-023 | current | TEST_FAULT | high | "reads the bands" unbound (Cause A) |
| F010/AC-024 | current | TEST_FAULT | high | "reads the bands" unbound (Cause A) |
| F010/AC-025 | current | TEST_FAULT | high | "reads the bands" unbound (Cause A) |
| F010/AC-026 (rows 01, 02) | current | TEST_FAULT | high | "reads the bands" unbound (Cause A) |
| F010/AC-031 | current | TEST_FAULT | high | "reads the bands" unbound (Cause A) |
| F010/AC-032 | current | TEST_FAULT | high | "reads the bands" unbound (Cause A) |
| F010/AC-033 | current | TEST_FAULT | high | "reads the participation" unbound (Cause A) |
| F010/AC-035 | current | TEST_FAULT | high | "reads the bands" unbound (Cause A) |
| F010/AC-036 | current | TEST_FAULT | high | "reads the bands" unbound (Cause A) |
| F010/AC-037 | current | TEST_FAULT | high | "reads the bands" unbound (Cause A) |
| F010/AC-050 | current | TEST_FAULT | high | "reads the catalog habit performance list" unbound (Cause A) |
| F010/AC-053 | current | TEST_FAULT | high | "reads the band summary" unbound (Cause A) |
| F010/AC-054 | current | TEST_FAULT | high | "reads the band summary" unbound (Cause A) |
| F010/AC-056 | current | TEST_FAULT | high | "reads the bands" unbound (Cause A) |
| F010/AC-057 | current | TEST_FAULT | high | "reads the participation" unbound (Cause A) |
| F010/AC-070 | current | TEST_FAULT | high | "takes part as" parameter count mismatch (Cause A) |
| F010/AC-071 | current | TEST_FAULT | high | "reads the bands" unbound (Cause A) |

## Details (for the user)

### F010/AC-001, AC-033, AC-057, AC-014 row 01, AC-016 row 01: "reads the participation" scenarios
- Failing step: "When `x` reads the participation" or "When the anonymous visitor reads the participation" (no "at T").
  It is reported as having no step definition in scope (pending).
- What the test does: it binds `WhenSteps.WhenReadsTheParticipation(string? time, string actor)` to
  `^(?:at (T) )?(`...`|the anonymous visitor) reads the participation$`. Without "at T" the time group does not take
  part in the match, so Reqnroll passes 1 argument to a method with 2 parameters, and the binding is rejected.
- What the AC item / scenario / spec requires: it requires reading the participation at the item's read time. The
  Gherkin is faithful to acceptance.md.
- Verdict and reasoning: TEST_FAULT. The step definition cannot bind the step text the scenario uses.
- Suggested action: re-run the test writer with the feedback below.

### F010/AC-002 to AC-009, AC-012, AC-013, AC-015, AC-070, AC-005/006/007/008/004 rows, AC-014 rows 02/04/05, AC-016 rows 02/04: "takes part as" scenarios
- Failing step: "When `x` takes part as "N"" or "When the anonymous visitor takes part as "N"". It fails with
  "Parameter count mismatch ... WhenTakesPartAs(String, String, String) should have 2 parameters".
- What the test does: it uses the pattern at `WhenSteps.cs` line 37 with the optional capturing time group. Reqnroll
  drops the unmatched group, so the step passes 2 arguments to 3 parameters.
- What the AC item / scenario / spec requires: it requires saving participation with the given name (FR-002). The
  Gherkin is faithful.
- Verdict and reasoning: TEST_FAULT. This is a binding bug in the test code.
- Suggested action: re-run the test writer with the feedback below.

### F010/AC-010, AC-014 row 03, AC-016 row 03: "turns participation off"
- Failing step: "When `x` turns participation off", or the same step for the anonymous visitor. It fails with a
  parameter count mismatch (`WhenTurnsParticipationOff`, `WhenSteps.cs` line 45).
- What the test does: the same optional capturing time group as above.
- What the AC item / scenario / spec requires: it requires turning participation off without a name. The Gherkin is
  faithful.
- Verdict and reasoning: TEST_FAULT.
- Suggested action: re-run the test writer with the feedback below.

### F010/AC-011 rows 01-05: Turning participation off skips the name checks and keeps the stored name
- Failing step: "When `anna-X011R0n@example.com` turns participation off with the name "..."". It fails with a
  parameter count mismatch (`WhenTurnsParticipationOffWithTheName`, `WhenSteps.cs` line 53).
- What the test does: the same optional capturing time group.
- What the AC item / scenario / spec requires: acceptance.md line 353, which the Gherkin matches.
- Verdict and reasoning: TEST_FAULT.
- Suggested action: re-run the test writer with the feedback below.

### F010/AC-017 to AC-026, AC-031, AC-032, AC-035, AC-036, AC-037, AC-056, AC-071, AC-053, AC-054, AC-050: community view reads
- Failing step: "When the anonymous visitor reads the bands", "... reads the band summary" or "... reads the catalog
  habit performance list" (no "at T"). It is reported as having no step definition in scope (pending). AC-021 also
  fails earlier, see below.
- What the test does: the patterns at `WhenSteps.cs` lines 74, 81 and 96 (and line 88 for the combined read) have the
  form `^(?:at (T) )?the anonymous visitor reads ...$` and bind methods that take `string? time`. Without "at T",
  0 arguments are passed to a 1-parameter method, so the binding is rejected.
- What the AC item / scenario / spec requires: it requires reading the community view at the item's read time. The
  Gherkin is faithful.
- Verdict and reasoning: TEST_FAULT.
- Suggested action: re-run the test writer with the feedback below.

### F010/AC-021 An Excused commitment is not counted
- Failing step: "And at 2026-11-20T08:00:00Z `dmytro-X021@example.com` excuses 2026-11-20 without a reason". It fails
  with "Parameter count mismatch ... GivenAtTimeExcuses(String, String, String, String, String) should have 4
  parameters". The later "When the anonymous visitor reads the bands" is unbound as well (Cause A).
- What the test does: it uses `GivenSteps.cs` line 290, which has the optional capturing group `( of that goal)?`. The
  step text has no "of that goal", so that group is dropped from the arguments.
- What the AC item / scenario / spec requires: acceptance.md line 478, which the Gherkin matches.
- Verdict and reasoning: TEST_FAULT.
- Suggested action: re-run the test writer with the feedback below.

<!-- WRITER-FEEDBACK:BEGIN -->
## Feedback for the test writer

Reqnroll passes only the regex groups that took part in the match. An optional capturing group that does not match is
dropped from the argument list; it is not passed as null. So a step definition whose pattern has an optional capturing
group cannot bind any step text that leaves that group out.

1. `StepDefinitions/F010/WhenSteps.cs`: lines 27 (`WhenReadsTheParticipation`), 37 (`WhenTakesPartAs`), 45
   (`WhenTurnsParticipationOff`), 53 (`WhenTurnsParticipationOffWithTheName`), 74 (`WhenReadsTheBands`), 81
   (`WhenReadsTheBandSummary`), 88 (`WhenReadsTheBandsAndTheBandSummary`) and 96 (`WhenReadsThePerformanceList`) start
   with `^(?:at (T) )?` and take a `string? time` parameter. The scenarios use these steps without "at T" (AC-001 to
   AC-026, AC-031 to AC-037, AC-050, AC-053, AC-054, AC-056, AC-057, AC-070, AC-071), and those steps never bind. The
   steps must work both with and without the leading "at T". Possible fixes:
   - Split each step into two bindings: one with `^at (T) ...$` and the time parameter, and one without the time
     prefix and without the parameter.
   - Or make the time group always participate, for example `^((?:at T )?)...` with the value trimmed and an empty
     value treated as "no time".
2. `StepDefinitions/F010/GivenSteps.cs` line 290 (`GivenAtTimeExcuses`): `( of that goal)?` is an optional capturing
   group. "excuses D without a reason" (AC-021) leaves it out, so the method's 5 parameters get 4 arguments. Use one
   of the same fixes: a separate binding, or a group that always participates, such as `((?: of that goal)?)`.
3. Check every other F010 pattern the same way. The optional parts at `GivenSteps.cs` lines 78, 96 and 158 and
   `ParticipationThenSteps.cs` line 19 sit inside a group that always matches, so they are fine. No Then step has run
   yet in the failing scenarios, so check the Then bindings for the same issue as well.
<!-- WRITER-FEEDBACK:END -->
