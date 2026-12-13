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
| 1 | 5430d3d7 | full change surface |

## Risk → check decisions

| Change | Material risk | Chosen check | Decision | Reason |
|---|---|---|---|---|
| AC-1, metadata and localization | 1.7 can omit a translation key or overwrite the 1.6 payload. | static/arch | none | A static comparison checks the full source key set, localized values, package metadata and tracked old files. |
| AC-2–4, 1.7 build and tooling | The game and tooling migration may package external DLLs, bind mismatched assemblies or break one configuration. | component/contract | keep | Build to the normal versioned path in a scratch source copy and run the existing suite in each configuration. Inspect actual resolved packages and payloads. |
| AC-5, isolated startup | The scoring patch may fail to apply or the release may bind the wrong dependency. | e2e | none | The sandbox run exercised the actual 1.7 runtime and logged the patch outcome. No additional unit test repeats startup. |
| AC-8, child apparel | The scoring patch may prevent a child from choosing permitted clothing. | e2e | none | A controlled in-game comparison uses the same pawn, garment, policy, stockpile and starting tick for both launches. |
| AC-7, work-type selection | Missing trackers or absent rules can interrupt scoring. Unusable work types can distort normalization. | component/contract | add | Exercise the production method using game types with controlled priorities and rules. |

| F-1, static-state isolation | Two static flags with the same name can overwrite each other in the snapshot and leak across fixtures. | named regression probe | none | A scratch-only probe seeded opposite values, called snapshot and restore, and checked both original values. `dotnet test Source/OutfitManager.slnx --filter FullyQualifiedName~RestoresEachInitializationFlagToItsOwnBaseline -p:LordKuperCommonDir=D:/Projects/rimworld-common` failed before the fix (exit 1, `RestoresEachInitializationFlagToItsOwnBaseline`, expected `[True, False]`, actual `[False, True]`) and passed after it (exit 0, 1 passed). After removing the probe the three affected fixtures returned 9 passed, 10 existing skips, 0 failed. |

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

- Command: `dotnet test Source/OutfitManager.slnx`
- Scope: full
- Scope evidence: The project, framework, dependency pins, assembly resolver and shared state fixture affect the whole test suite. This terminal run used the configured unscoped full test command.
- Result: pass — 9 passed, 0 failed, 10 existing skips. Complete runner output and exit code: `%TEMP%/002-terminal-suite/test.runner.log`.
- Lint / build: pass — `dotnet format Source/OutfitManager.slnx --verify-no-changes` exited 0; `dotnet build Source/OutfitManager.slnx -c Release` exited 0 with 0 warnings and 0 errors. Logs: `%TEMP%/002-terminal-suite/lint.runner.log`, `%TEMP%/002-terminal-suite/build.runner.log`. Smoke: skipped — no `smoke` command is configured.
- HEAD: cc400656e1b27719c770e422c1a49525d4e723d5
- Line delta: tests +0/−0 (net 0); other +698/−465 (net 233)
## Migration verification

- AC-1: The 1.7 English XML is byte-identical to 1.6. It contains six unique, nonempty keys and exactly matches the source-derived key set. `About.xml` retains the 1.6 declaration, adds 1.7, and preserves the package ID, dependencies and ordering. The tracked 1.6 directory matches `origin/master`; its DLL SHA-256 is `930185F4763015C58336A8537E61A08B25EAEDC344E8D1C14DA8B6E3123A9569`. The ignored local PDB predates the sprint.
- AC-2/4: `dotnet build Source/OutfitManager.slnx -c Debug` and `-c Release` in a scratch copy both exited 0 with zero warnings and errors. The unmodified project configuration wrote the mod DLL and PDB to `1.7/Assemblies` in both configurations. No 1.6 folder was created. `dotnet test Source/OutfitManager.slnx -c Debug --no-build` and `-c Release --no-build --collect "XPlat Code Coverage"` each exited 0 with 9 passed and 10 previously skipped. Release coverage was 15.26% of lines and 20.73% of branches. Solution-wide `dotnet format Source/OutfitManager.slnx --verify-no-changes` exited 0. No new behavior test was warranted for the constructor type widening, equivalent dictionary default lookup or brace changes. See AC-7 above for the work-type tests.
- AC-3: `dotnet list Source/OutfitManager.slnx package --include-transitive --format json --no-restore` resolved the direct package pins documented in the stack. Transitives are ApplicationInsights 2.23.0, CodeCoverage 18.13.0, Extensions.DependencyModel 8.0.2, Testing.Extensions.Telemetry, TrxReport.Abstractions, and VSTestBridge 2.5.3, Testing.Platform and Testing.Platform.MSBuild 2.5.3, TestPlatform.AdapterUtilities 18.12.0, and TestPlatform.ObjectModel and TestHost 18.13.0, all under the `Microsoft.` prefix. NuGet license manifests mark all resolved packages MIT except Apache-2.0 AwesomeAssertions. Harmony's packaged LICENSE confirms MIT. `dotnet list Source/OutfitManager.slnx package --vulnerable --include-transitive --no-restore` reported no known vulnerabilities from the configured sources. The mod output contains no dependency DLLs.
- AC-3/5: The sandbox game DLLs were byte-identical to the installed compile references. The game assemblies identify as Assembly-CSharp 1.7.9833.26819, UnityStubs 1.0.0.0 and Waylith 1.0.0.0. Sandbox Common 1.7.0.0 matches the compile assembly (`8FFF38F920B7CE2349C22DC080C13AEC7A57813500988D8082D70AD254D623C5`). Workshop Harmony `3.0.0-rc.11` matches the NuGet compile DLL (`14F05294C3D35EA3E45B15E73DE5ADA2E5FFE61C6A867DCEFD07DADCEA517981`). The sandbox log for RimWorld 1.7.5028 rev893 confirms the explicit mod list, settings-folder override and Outfit Manager 1.7.0.0 patch `APPLIED`. The sole warning in the captured startup log is from the headless renderer's DrawTexture stub. The mod declares no optional integrations.

## Child apparel verification

A scratch Quicktest colony with Biotech used a spawned healthy eight-year-old colonist with no conditions and no apparel. The probe placed a normal, full-condition cloth kid romper on an adjacent stockpile cell, enabled it in the apparel policy, and verified reachability, age eligibility, storage and forbid state. It requested immediate reconsideration through the pawn's existing optimization schedule, then only observed the pawn's actual jobs and worn apparel. It never invoked or assigned a wear job. The initial save precedes gameplay and both runs loaded its byte-identical copies. SHA-256: `529110AF7743F5EABACAAFEE7787F55D3F822983784862559B48ACE5A4563DF2`.

Both launches used Runtime 1.7.5028 rev893 with Harmony, Common, the same DLCs and the scratch probe. Each used `-Headless -console -savedatafolder=<scratch-profile> -mod=<explicit-package-list>` and loaded `Saves/autostart.rws` with development mode enabled only in the scratch profile. The treatment added only Outfit Manager 1.7.0.0, verified candidate DLL SHA-256 `B3C2EF6F56FF4E144107DC393CF0B000917D67EBFBEB50CF4E920CF6B54C966B` and patch `APPLIED`. The installed game, normal profiles and 1.6 payload were outside the test environment.

| Launch | Loaded at | Native job | Worn result |
|---|---|---|---|
| Without Outfit Manager | Tick 2 | `Wear` at tick 5, `playerForced=False` | `Apparel_KidRomper19855` equipped at tick 127 |
| With Outfit Manager | Tick 2 | `Wear` at tick 5, `playerForced=False` | `Apparel_KidRomper19855` equipped at tick 127 |

Both logs confirmed uninjured `Human19853`, the same stockpile and permitted garment, and 126 in-game ticks from the saved starting state to wearing the item. The shared `DrawTexture` and missing hidden funeral precept warnings had no effect on the observed apparel sequence. The logs are in `%TEMP%/outfitmanager-sprint-002-child-control/autostart-stdout.txt` and `%TEMP%/outfitmanager-sprint-002-child-treatment/autostart-stdout.txt`.

The reported symptom did not reproduce in this scenario. The reporter's save returned HTTP 404, and their mod list was outside this controlled comparison. The historical cause remains unknown. AC-8 superseded AC-6 under the user's revised acceptance criteria. The user directed closing issue #2 as not reproduced, and the result and limitations were posted with the closure. [Issue #2 closure comment](https://github.com/LordKuper/rimworld-outfitmanager/issues/2#issuecomment-7662669554)

## Defects

| ID | Entry | Location | Symptom | Failing test | Status | Fix commit |
|---|---|---|---|---|---|---|
