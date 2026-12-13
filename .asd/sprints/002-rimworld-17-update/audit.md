---
responsibility:
  owns: brownfield audit findings for this sprint
  excludes: requirements, decisions, plan, code
  delegates_to: sprint.md, plan.md
---

# Audit

## Scope reference
[sprint.md](./sprint.md)

## Touched areas
- `Source/OutfitManager/` and `Source/OutfitManager.Tests/`: game integration, build, scoring and tests.
- `Source/Directory.Build.props`, `Source/OutfitManager.slnx`, `.asd/project/commands.yaml`: library resolution and verification commands.
- `1.6/`, new `1.7/`, `About/About.xml`, `README.md`: content, metadata and release compatibility.
- `docs/product/`, `docs/architecture/`: current behavior, stack and technical references.

## Existing docs found
- `README.md`: describes mod and declares 1.6.
- `docs/product/concept.html`: work-type apparel scoring, hard dependencies, 1.6-only target.
- `docs/architecture/stack.html`: existing 1.6/net48 runtime, compile-only dependencies, analyzer and tooling pins, fail-soft patch contract.
- `docs/architecture/adr/adr-0001-harmony-transpiler-integration.html`: match-or-noop transpiler, scoring position and startup diagnostics.
- `docs/architecture/adr/adr-0002-legacy-to-modern-stack-migration.html`: historical SDK migration and preservation of settings.
- `docs/architecture/adr/adr-0003-production-nullable-migration.html`: nullable migration and settings state constraints.
- `docs/architecture/tech-reference/`: `csharp-net48.md`, `dotnet-sdk-10.0.300.md`, `fluentassertions-7.2.2.md`, `jetbrains-resharper-cli-2026.1.2.md`, `lib-harmony-2.4.2.md`, `lordkuper-common-1.6.md`, `microsoft-net-test-sdk-18.6.0.md`, `netanalyzers-9.0.0.md`, `nunit-4.6.1.md`, `nunit3testadapter-6.2.0.md`, `rimworld-1.6.md`, and `unityengine-modules.md` describe current or prior version-specific tools and APIs.

## Existing implementation found
- `About/About.xml` declares only 1.6 and requires Harmony and Common; `1.6/` contains the shipped DLL and English keyed localization.
- `Source/OutfitManager/OutfitManager.csproj` and `Source/OutfitManager.Tests/OutfitManager.Tests.csproj` target net48; props resolve old game layout and Common 1.6. Output currently targets 1.6.
- `Source/OutfitManager/Patches/JobGiverPatch.cs` locates a five-instruction anchor, inserts a work score, and emits APPLIED/FAILED diagnostics; failed matching returns original instructions.
- `Source/OutfitManager/WorkTypeHelper.cs` handles null work settings and filters work types by rules; `ApparelScoring.cs` adds weighted score. Searches for child/Child in these code and test trees found no child-specific branch or test; `ApparelScoringTests.cs` includes ignored integration placeholders.
- `Source/OutfitManager.Tests/WorkTypeHelperTests.cs` contains three ignored empty characterization tests for the specified branches (lines 114–147).
- `Source/OutfitManager/Resources.cs` and `1.6/Languages/English/Keyed/OutfitManager_Keyed.xml` define translated UI content.
- The installed game has root game/Waylith/UnityStubs assemblies, .NET 10 runtime configuration and RimWorld.exe; local Common 1.7 and Workshop Harmony 1.7 exist. Installed Harmony identifies rc.11.

## Gaps
- 1.7 metadata, payload, build target, game and Common references, localization checks and runtime verification are not yet present.
- Dependency versions, licenses, runtime artifacts, coverage and current tools need an explicit inventory and compatibility verification; old docs and `.asd/project/commands.yaml` contain stale 1.6/toolset assumptions.
- In issue #2 the supplied player log and mod list are accessible, but the original save link returns HTTP 404. The log shows Outfit Manager initialization, but does not itself establish causation; reproduction or alternative evidence is necessary.
- Existing tests do not establish child apparel selection or the three ignored work-settings cases. Search terms: child, Child, ApparelScore, NormalizedWorkTypeWeights, patch, localization, translation.

## Risks
- IL shape or runtime Harmony mismatch can silently disable core scoring; mitigate by matching actual runtime artifacts and checking APPLIED in isolated launch.
- The reported child-clothing issue may involve other mods and its original save is unavailable; reproduce with available evidence and record any inability to establish causation.
- Tests depending on initialized game data may require an in-game harness; do not treat ignored placeholders as passing verification.
- Building into the old version directory would change the preserved release; compare its tracked contents against the starting revision.
- Current persistent stack and reference descriptions are 1.6-specific; the accepted 1.7 scope deliberately supersedes their current-target claims.

## Related open stubs

| Sprint of origin | File:Line | Reason | Owner |
|---|---|---|---|
| 001-full-audit-alignment | Source/OutfitManager.Tests/WorkTypeHelperTests.cs:114 | Ignored null-workSettings case; user selected resolution in AC-7. | test-engineer |
| 001-full-audit-alignment | Source/OutfitManager.Tests/WorkTypeHelperTests.cs:127 | Ignored no-active-work-types case; user selected resolution in AC-7. | test-engineer |
| 001-full-audit-alignment | Source/OutfitManager.Tests/WorkTypeHelperTests.cs:140 | Ignored no-matching-rules case; user selected resolution in AC-7. | test-engineer |
