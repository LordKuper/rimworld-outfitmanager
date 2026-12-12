---
responsibility:
  owns: test selection, regression evidence and suite results
  excludes: requirements and review verdicts
  delegates_to: plan.md
---

# Test plan — sprint 002-rimworld-17-update

## Entry log

| Entry | HEAD analysed | Scope |
|---|---|---|
| 1 | | full change surface |

## Risk → check decisions

| Change | Material risk | Chosen check | Decision | Reason |
|---|---|---|---|---|
| AC-7, work-type selection | Missing trackers or absent rules can interrupt scoring. Unusable work types can distort normalization. | component/contract | add | Exercise the production method using game types with controlled priorities and rules. |

## Removed tests

| Test | Reason | In change scope |
|---|---|---|

## Added tests

The mutation runs used a temporary source copy with the real RimWorld 1.7 references and `LordKuperCommonDir` set to the upstream checkout. Each guard was tested separately.

| Test | Gap proof | Regression proof |
|---|---|---|
| WorkTypeHelperTests:GetNormalizedWorkTypeWeights_WithNullWorkSettings_ReturnsEmpty | Baseline suite skipped the empty placeholder and no other passing test invoked this branch. | mutation remove null-tracker guard: `dotnet test Source/OutfitManager.Tests/OutfitManager.Tests.csproj --filter FullyQualifiedName~WithNullWorkSettings_ReturnsEmpty` → exit 1, GetNormalizedWorkTypeWeights_WithNullWorkSettings_ReturnsEmpty; runs: 1 |
| WorkTypeHelperTests:GetNormalizedWorkTypeWeights_WithNoActiveWorkTypes_ReturnsEmpty | Baseline suite skipped the empty placeholder. Pure normalization tests provide no work eligibility coverage. | mutation remove active-work filter: `dotnet test Source/OutfitManager.Tests/OutfitManager.Tests.csproj --filter FullyQualifiedName~WithNoActiveWorkTypes_ReturnsEmpty` → exit 1, GetNormalizedWorkTypeWeights_WithNoActiveWorkTypes_ReturnsEmpty; runs: 1 |
| WorkTypeHelperTests:GetNormalizedWorkTypeWeights_WithNoWeightedRule_ExcludesWorkType | Baseline suite skipped the empty placeholder. No passing test verified selection with one eligible and one unusable work type. | mutation allow missing rule: `dotnet test Source/OutfitManager.Tests/OutfitManager.Tests.csproj --filter FullyQualifiedName~WithNoWeightedRule_ExcludesWorkType` → exit 1, GetNormalizedWorkTypeWeights_WithNoWeightedRule_ExcludesWorkType(False). Mutation allow empty rule using the same filter → exit 1, GetNormalizedWorkTypeWeights_WithNoWeightedRule_ExcludesWorkType(True); runs: 2 |

## Suite run

- Command: `dotnet test Source/OutfitManager.slnx -p:OutDir=<scratch> --collect "XPlat Code Coverage" --results-directory <scratch>`
- Scope: full
- Scope evidence: Diagnostic run under user-directed sequencing. Formal phase gate remains open for pending child gameplay verification.
- Result: pass — 9 passed, 0 failed, 10 existing skips. Pre-authoring run: 5 passed, 0 failed, 13 skipped. Cobertura: 16.96% lines, 19.31% branches.
- Lint / build: pass (scoped dotnet format and Debug compilation by test command)
- HEAD:

## Defects

| ID | Entry | Location | Symptom | Failing test | Status | Fix commit |
|---|---|---|---|---|---|---|
