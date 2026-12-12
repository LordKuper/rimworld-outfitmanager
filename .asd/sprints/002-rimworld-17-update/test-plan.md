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
| AC-1, metadata and localization | 1.7 can omit a translation key or overwrite the 1.6 payload. | static/arch | none | A static comparison checks the full source key set, localized values, package metadata and tracked old files. |
| AC-2–4, 1.7 build and tooling | The game and tooling migration may package external DLLs, bind mismatched assemblies or break one configuration. | component/contract | keep | Build to the normal versioned path in a scratch source copy and run the existing suite in each configuration. Inspect actual resolved packages and payloads. |
| AC-5, isolated startup | The scoring patch may fail to apply or the release may bind the wrong dependency. | e2e | none | The sandbox run exercised the actual 1.7 runtime and logged the patch outcome. No additional unit test repeats startup. |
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

## Migration verification

- AC-1: The 1.7 English XML is byte-identical to 1.6. It contains six unique, nonempty keys and exactly matches the source-derived key set. `About.xml` retains the 1.6 declaration, adds 1.7, and preserves the package ID, dependencies and ordering. The tracked 1.6 directory matches `origin/master`; its DLL SHA-256 is `930185F4763015C58336A8537E61A08B25EAEDC344E8D1C14DA8B6E3123A9569`. The ignored local PDB predates the sprint.
- AC-2/4: `dotnet build Source/OutfitManager.slnx -c Debug` and `-c Release` in a scratch copy both exited 0 with zero warnings and errors. The unmodified project configuration wrote the mod DLL and PDB to `1.7/Assemblies` in both configurations. No 1.6 folder was created. `dotnet test Source/OutfitManager.slnx -c Debug --no-build` and `-c Release --no-build --collect "XPlat Code Coverage"` each exited 0 with 9 passed and 10 previously skipped. Release coverage was 15.26% of lines and 20.73% of branches. Solution-wide `dotnet format Source/OutfitManager.slnx --verify-no-changes` exited 0. No new behavior test was warranted for the constructor type widening, equivalent dictionary default lookup or brace changes. See AC-7 above for the work-type tests.
- AC-3: `dotnet list Source/OutfitManager.slnx package --include-transitive --format json --no-restore` resolved the direct package pins documented in the stack. Transitives are ApplicationInsights 2.23.0, CodeCoverage 18.13.0, Extensions.DependencyModel 8.0.2, Testing.Extensions.Telemetry, TrxReport.Abstractions, and VSTestBridge 2.5.3, Testing.Platform and Testing.Platform.MSBuild 2.5.3, TestPlatform.AdapterUtilities 18.12.0, and TestPlatform.ObjectModel and TestHost 18.13.0, all under the `Microsoft.` prefix. NuGet license manifests mark all resolved packages MIT except Apache-2.0 AwesomeAssertions. Harmony's packaged LICENSE confirms MIT. `dotnet list Source/OutfitManager.slnx package --vulnerable --include-transitive --no-restore` reported no known vulnerabilities from the configured sources. The mod output contains no dependency DLLs.
- AC-3/5: The sandbox game DLLs were byte-identical to the installed compile references. The game assemblies identify as Assembly-CSharp 1.7.9833.26819, UnityStubs 1.0.0.0 and Waylith 1.0.0.0. Sandbox Common 1.7.0.0 matches the compile assembly (`8FFF38F920B7CE2349C22DC080C13AEC7A57813500988D8082D70AD254D623C5`). Workshop Harmony `3.0.0-rc.11` matches the NuGet compile DLL (`14F05294C3D35EA3E45B15E73DE5ADA2E5FFE61C6A867DCEFD07DADCEA517981`). The sandbox log for RimWorld 1.7.5028 rev893 confirms the explicit mod list, settings-folder override and Outfit Manager 1.7.0.0 patch `APPLIED`. The sole warning in the captured startup log is from the headless renderer's DrawTexture stub. The mod declares no optional integrations.

## Defects

| ID | Entry | Location | Symptom | Failing test | Status | Fix commit |
|---|---|---|---|---|---|---|
