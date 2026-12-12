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
