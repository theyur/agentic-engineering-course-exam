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
