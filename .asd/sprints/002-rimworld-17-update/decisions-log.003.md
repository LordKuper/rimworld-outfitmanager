---
responsibility:
  owns: approved decisions for THIS sprint
  excludes: cross-sprint/durable decisions, sprint state, review notes
  delegates_to: docs/** + adr fold targets (durable design decisions), CHANGELOG.md (releases), .asd/project/stubs.md (standing open defects), .asd/project/retro-backlog.md (retro row dispositions), state.json (state), reviews/ (verdicts)
---

# Decisions Log

Per-sprint, append-only. Never edited or removed. Created at `scope`, rotated at phase entry (`.asd/rules/artifact-layout.md` "Decisions log"), archived with the sprint.

## Entry format

```markdown
## YYYY-MM-DD — <one-line summary>

- **Decision**: <what was decided> (≤3 sentences)
- **Rationale**: <why> (≤3 sentences)
- **Affected docs**: <links> (unrestricted)
```

A no-op skip, other zero-content decision, dispatch routing line or failed-dispatch reconstruction uses the one-line form instead:

```markdown
- YYYY-MM-DD — <phase> skipped: <reason>
- YYYY-MM-DD — route <taskIds>: <tier>, dispatch HEAD <sha>[; risk <declaration>]
- YYYY-MM-DD — reconstruction: landed <ids>; re-dispatched <ids>
- YYYY-MM-DD — stall: <agent> <dispatch ids>
- YYYY-MM-DD — cleanup checkpoint <sha>
- YYYY-MM-DD — cleanup: removed <paths/symbols>; reverted <ids or none>; verified <build, lint, tests @sha>
```

## Durability rule

A decision whose value must survive this sprint's archival is ALSO written into an existing persistent home — a `docs/` fold target, `CHANGELOG.md`, `.asd/project/stubs.md`, or `.asd/project/retro-backlog.md` (retro row dispositions). Never invent a new document type for this. This log records that the decision was made; the persistent home is what a later sprint can still read.

## Entries

<!-- entries appended below this line -->

- 2026-12-13 — route Task 1: standard, dispatch HEAD 7d2e9ee653efd6ad77e70a1b333a19b3b6553474

- 2026-12-13 — route Task 2: escalated, dispatch HEAD d982cfef3826291718ff233461cdf0162dbde945

- 2026-12-13 — route Task 3: escalated, dispatch HEAD 51a53301d796575ae8926d950f7ba004aeb580fc

## 2026-12-13 — Issue investigation and isolated startup

- **Decision**: Task 3 remains incomplete pending behavioral reproduction or evidence of the original cause. Advisor recommends an isolated Biotech A/B scenario; a clean synthetic case does not resolve the historical report.
- **Rationale**: The original save URL returns 404. The issue log contains no scoring exception; earlier null-workSettings and missing-rule defects are plausible but unproven and already fixed.
- **Affected docs**: sprint.md AC-6, plan.md Task 3.

- 2026-12-13 — isolated RimWorld 1.7.5028 rev893 launched from a temporary copy with a separate savedata folder and explicit mod list; Harmony 3.0.0-rc.11, Common 1.7.0.0 and Outfit Manager 1.7.0.0 initialized; log reports scoring patch APPLIED. Headless startup logged a UnityStubs DrawTexture warning; process was stopped after initialization. This does not verify child behavior.

## 2026-12-13 — Run child scenario after remaining work

- **Decision**: The user directed completion of the other sprint work and checks before checking child apparel in game. AC-6 remains in scope.
- **Rationale**: Explicit user sequencing instruction.
- **Affected docs**: plan.md

- 2026-12-13 — route Task 4: escalated, dispatch HEAD 754b2a8f26608ca3dde4a8c0fb67918c7364d0f7

- 2026-12-13 — route impl-test entry 1: standard, dispatch HEAD 754b2a8f26608ca3dde4a8c0fb67918c7364d0f7; user-directed early stub work before child gameplay

## 2026-12-13 — Dependency inventory

- **Decision**: Use .NET SDK 10.0.405, SDK analyzers, Harmony 3.0.0-rc.11, NUnit 5.0.0, NUnit3TestAdapter 6.4.0, Test SDK 18.13.0, AwesomeAssertions 9.6.0 and coverlet collector 10.1.1; inspect with ReSharper CLT 2026.3.1.
- **Rationale**: Current direct packages and compatible .NET 10 toolchain were checked against NuGet and upstream; all direct package licenses are MIT or Apache-2.0. Keep ApplicationInsights 2.23.0, DependencyModel 8.0.2 and AdapterUtilities 18.12.0 as requested by upstream adapter dependencies rather than forcing unverified newer transitive versions. NuGet vulnerability audit reported none.
- **Affected docs**: README.md, docs/architecture/tech-reference/, Source projects.

- 2026-12-13 — actual RimWorld runtime 10.0.15-waylithclr.dev; Harmony Workshop rc.11 hash 14F05294C3D35EA3E45B15E73DE5ADA2E5FFE61C6A867DCEFD07DADCEA517981 matches NuGet; local Common 1.7 SHA256 8FFF38F920B7CE2349C22DC080C13AEC7A57813500988D8082D70AD254D623C5. Workshop Common currently advertises only 1.5/1.6; README describes alternative. No optional Outfit Manager integrations were found.

## 2026-12-13 — Close issue as not reproduced

- **Decision**: The user directed closing issue #2 with the observed non-reproduction. AC-6 is retired and replaced by AC-8, completed in Task 3, wave 4.
- **Rationale**: The same child naturally equipped permitted apparel with and without Outfit Manager; the original save is unavailable, so the historical cause remains unknown. Review iterations naming AC-6: 0 (lower bound); fix rounds: 0.
- **Affected docs**: sprint.md, plan.md, test-plan.md; https://github.com/LordKuper/rimworld-outfitmanager/issues/2#issuecomment-7662669554

## 2026-12-13 — Approve implementation assessment

- **Decision**: Advance to formal impacted tests under adaptive policy.
- **Rationale**: All planned tasks are complete, Release build and lint passed, no sprint stubs remain, and the user directed issue closure after a controlled comparison.
- **Affected docs**: plan.md, test-plan.md

- 2026-12-13 — route impl-test entry 1 resume: standard, dispatch HEAD b0615eb26c12211f41ac295e885f3949b84965a1
- 2026-12-13 — impl-test: impacted set green (9 passed, 10 existing skips, 0 failed), 4/0 added/removed test cases

- 2026-12-13 — route F-1: standard, dispatch HEAD 95a6b5e893480252b41bf101e8c5612e605d1b80

- 2026-12-13 — impl-review wave-1/iter-01: F-1 resolved in-place by tester commit 3624fef; external review disabled in project config.

- 2026-12-13 — route impl-review wave-1/iter-01 suite: runner, dispatch HEAD f1c5c31faf9a0e51c187c2b863ae771f21120387

## 2026-12-13 — Complete implementation review

- **Decision**: Advance after the combined reviewer finding was fixed in place and the terminal suite passed.
- **Rationale**: Full suite 9 passed, 10 existing skips; build and lint passed; external review disabled in configuration.
- **Affected docs**: reviews/impl/wave-1/iter-01/combined.md, test-plan.md
