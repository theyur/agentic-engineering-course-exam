# Critic pass 1: features for 010-community

**Verdict**: APPROVE
**Date**: 2026-11-28
**Reviewed**: tests/HT.AcceptanceTests/Features/F010/community.feature (against specs/010-community/acceptance.md and specs/010-community/spec.md)

## Notes

### MINOR-1: AC-019 row 08 expands to a Given phrasing that the conventions do not define
- **Where**: community.feature, AC-019, line 196 (`... with a daily goal started 2026-11-18 and <records>`) with row 08, line 209 (`records` = `no record`). After substitution the step reads "with a daily goal started 2026-11-18 and no record".
- **Against**: acceptance.md, conventions "Goals and records", lines 82-84, which define "and Yes on D1 to D2", "and Yes on D1, D2 and D3" and "with no record". AC-025 (line 262), AC-047 (line 483) and AC-053 (line 567) use the defined form "... started 2026-11-18 with no record".
- **Reasoning**: The text matches item AC-019 exactly, so this is not a fidelity change. But the feature now uses two phrasings for the same arrangement, "and no record" and "with no record", and only the second is defined in the conventions. The step writer has to bind both, or one pattern that takes both. If it binds only the defined form, AC-019 row 08 fails as an undefined step. The translation report records this (Interpretations, AC-019 row 08) but leaves it to the next step.

### MINOR-2: AC-058's step text has the only non-ASCII character in the file, a U+2212 minus sign
- **Where**: community.feature, AC-058, line 631 ("the band summary read at 2026-11-30T12:00:00Z gives C − 1 for "90%+""). A scan of the file finds exactly one non-ASCII code point, U+2212, and it is in this step. The comment of AC-061 (line 661) writes the same operator as ASCII "-" ("R - 30").
- **Against**: acceptance.md AC-058, line 903 (U+2212, copied verbatim, which is correct). The translator's rule is to copy every concrete value verbatim (.specify/extensions/ac/agents/ac-feature-translator.md, "Translation rules").
- **Reasoning**: The translation is correct. The risk is in binding: a step pattern written with an ASCII hyphen, as the AC-061 comment suggests, does not match this step. AC-058 then fails as an undefined step instead of testing FR-010. The file is UTF-8 without a BOM and LF-terminated, as `.gitattributes` requires, so the character survives. Still, it is the one place where a pattern has to match a character that cannot be typed as ASCII.

### MINOR-3: In AC-038, "is in no band" checks a read that its When step does not make
- **Where**: community.feature, AC-038, lines 383-385. The When step is a rename (`takes part as "Anna KovalenkoX038"` at 11:00). The Then step reads the bands at 12:00. The last And, `"Anna K.X038" is in no band`, names no read and no time.
- **Against**: acceptance.md conventions, lines 12-16: a Then, And or But step checks the outcome of the When step, may itself read the bands, and runs at the When step's time (11:00) unless it gives its own. In every other scenario that uses "N is in B" or "N is in no band" (AC-017 to AC-026, AC-031, AC-032, AC-034 to AC-037, AC-056, AC-071), the step checks the bands that the When step read.
- **Reasoning**: Here the same step text has to make its own read at 11:00, or reuse the 12:00 read of the step before it. Item AC-038 has the same wording, so this is not a fidelity change, and in this data both readings give the same result. But a binding that asserts only on "the bands the When step read" has nothing to assert on in AC-038. The step writer has to work out from the conventions that the step reads by itself.

## Summary
0 MAJOR, 3 MINOR. The feature translates acceptance.md faithfully. A script compared every item with its scenario. All 72 AC items have exactly one scenario, and there is no extra scenario and no skipped item. The tags match each item's traceability references. The scenario titles, every step's text, every Examples row and every explanatory note (kept as comments) match their items. The only differences are the dash and minus characters in the AC-035 and AC-061 comments, which the translation report records. All double-quoted strings appear the same number of times in both files. The 30- and 31-character names (AC-005, AC-006, AC-011) have the stated lengths. Every FR of the spec (FR-001 to FR-018, FR-030, FR-031) and all 55 testable acceptance scenarios appear as tags. Every outcome text the steps use appears in spec.md. The sources lock hashes match the current acceptance.md and spec.md. A spot check of the figures (AC-010, AC-026, AC-034, AC-035, AC-044, AC-046, AC-047, AC-052, AC-068, AC-072) agrees with FR-006 to FR-015 and FR-031. The three minor notes all come from the locked item wording, and each is a step-binding trap for the next step (/speckit-ac-tests-write). None of them blocks locking the feature.
