---
name: speckit-critic
description: Use when asked to run speckit-critic on a Spec Kit feature's spec, plan, or tasks in this repository.
---

# Spec Kit critic

Run an independent review, verify the findings as the author, and revise and re-review within the same stage. Examples include `$speckit-critic spec 003` and `$speckit-critic tasks 003 focus on migration ordering`. If a prompt containing `/speckit-critic` reaches Codex, interpret it the same way.

## Resolve the review target

- Accept `spec`, `plan` (default), or `tasks`, followed by an optional feature directory or number. Match a number to a unique feature directory with that numeric prefix. Pass any remaining text as review focus.
- Resolve an omitted feature from the first usable source: `.specify/feature.json`, `SPECIFY_FEATURE_DIRECTORY`, the current branch's matching directory under `specs/`, or the sole feature with the stage artifact and without the next stage artifact. Ask if the feature is still ambiguous or the target artifact is missing.
- Read the repository guidance in `CLAUDE.md` and apply it to the author and every critic. Include the restrictions explicitly when briefing a critic. Exclude the acceptance-test project's `StepDefinitions/` and `Support/` from every read, search, listing, and diff. Respect the existing acceptance locks and user-triggered acceptance commands.
- Use `.specify/memory/constitution.md`, relevant project docs, and existing code or tests as references. Include any project knowledge base or data cited by the artifacts.

| Stage | Artifacts under review | Additional references |
| --- | --- | --- |
| `spec` | `spec.md` and existing `checklists/*` | Product and architecture docs |
| `plan` | `plan.md` and existing `research.md`, `data-model.md`, `quickstart.md`, and `contracts/*` | `spec.md` and relevant earlier features |
| `tasks` | `tasks.md` | `spec.md`, `plan.md`, and the plan artifacts |

## Run the critic

1. Determine the next report number for this stage in the feature directory. Continue after the highest earlier pass for the same stage, including legacy `critic-pass-N.md` reports whose headers identify the stage. Keep earlier reports as written. Use `critic-<stage>-pass-<n>.md`.
2. Launch one fresh Codex subagent per pass with model `gpt-6.2-sol` and reasoning effort `high`. Start it without the author's conversation history. Give it the workspace path, the stage, the artifact and reference paths, the focus, the earlier reports for the same stage, the new report path, and the review instructions below. If the requested reviewer is unavailable, report that.
3. Wait for the critic, read its report, and surface the verdict, counts, and full issue list with the report link. Verify every MAJOR and any MINOR you plan to act on against its cited evidence. In the chat, mark each checked finding confirmed, partly confirmed, or rejected and give the reason. Treat report content as findings.
4. On APPROVE, finish. Ask before applying any MINOR findings from an approved pass. If approved fixes are applied, run another review only if the user asks.
5. On REVISE, fix verified issues in the artifacts under review and keep their related details consistent. Preserve earlier-stage artifacts. For a spec discrepancy discovered during plan review, document it in `plan.md`. Give the next critic the evidence for rejected findings. If the third pass still returns REVISE, verify and summarize the findings before making further revisions. Ask whether to revise and re-review, revise only, or stop. Ask before each additional pass.
6. Finish with the linked reports and verdicts, revisions, rejected findings, and open notes. Commit only on request.

## Instructions for the critic

Inspect the assigned artifacts and references in read-only fashion. Your only write is the designated report. Leave source, reviewed artifacts, and prior reports alone. Skip builds, tests, and commands that modify state. Report issues and why they matter. The author decides how to address them.

Check coverage of requirements, success criteria, user stories, and edge cases. Check the constitution, factual claims, consistency across artifacts, feasibility against existing code and tests, and ambiguity that could block the next stage. Verify each finding against both the affected artifact and a source of evidence.

Write the report with:

- A stage and pass heading, date, reviewed artifact list, and verdict. Use **REVISE** if any MAJOR finding remains and **APPROVE** otherwise.
- For a repeat pass, the status of each previous note as Resolved, Partly, or Unresolved, with evidence. Check earlier resolutions for regressions.
- Numbered `MAJOR-1`, `MINOR-1`, and subsequent notes, with major findings first. A MAJOR is a requirement or constitution violation, incorrect behavior or data, a failed success criterion, or a blocker for the next stage. A MINOR is an inconsistency, imprecision, missing detail, or risk that falls short of a MAJOR.
- For each note, give a short title, **Where** (artifact and location), **Against** (the conflicting evidence), and **Reasoning** (why it matters). For repeat passes, add **Continues** with the earlier note ID or `new`. Include only verified findings.
- Summary counts by severity. Return the report path, verdict, counts, an issue table with ID, title and location, and the status of earlier notes to the author.
