---
responsibility:
  owns: staged-design research for sprint scope
  excludes: acceptance criteria and implementation plan
  delegates_to: sprint.md, plan.md
---

# Research

## Requirements
- Raw scope: Update the mod for RimWorld 1.7 while preserving content and support for previous versions. Create 1.7 resources and localizations; update metadata and assembly version. Use the .NET 10 SDK and RimWorld 1.7 libraries and configure Debug and Release outputs. Check and update all dependencies and tools to current mutually compatible versions, including licenses and actual runtime dependencies. Fix API incompatibilities; adapt tests, scripts and docs. Verify both builds, tests, localization and preservation of old directories, and perform an isolated game launch with required and available optional dependencies.
- Problem: Existing mod must operate with RimWorld 1.7 without losing older-version support.
- Actors: players and mod maintainers.
- Functional requirements: preserve existing features, resources, translations and previous game support while adding 1.7 support.
- Constraints: update dependencies and tools only to versions compatible with each other and the actual game runtime; consider licenses.
- Success criteria: both configurations build, tests and translations pass, older directories remain intact, and isolated game startup succeeds with required and locally available compatible optional dependencies.
- Interview: no specific optional mods or combinations are mandated; check locally available compatible mods.

## Findings
- RimWorld 1.7 uses Waylith and .NET 10; the official guide recommends net10.0 and game, Waylith and UnityStubs references: https://docs.google.com/document/d/e/2PACX-1vSykw5_DYaaw42nEznI9zmBZVT_Vgg2bxYq_v2XWvAsHC3QSKFuDK2OyiQ5WC9jvVRUcrjpFt7xLLF5/pub
- Current project declares 1.6 only and targets net48. Preserve the existing 1.6 payload; do not assume further supported versions without evidence.
- Harmony 1.7 provenance identifies a .NET 10 release candidate; compare the actual runtime DLL and compile reference, including informational version or hash: https://github.com/pardeike/HarmonyRimWorld/blob/master/Harmony-provenance.json
- Common has a 1.7 build and declares Harmony as an external dependency: https://github.com/LordKuper/rimworld-common
- Evaluate current test tooling and licenses as a compatible set; newer FluentAssertions has different licensing, while AwesomeAssertions is an Apache-licensed candidate: https://www.nuget.org/packages/FluentAssertions and https://www.nuget.org/packages/AwesomeAssertions
- The official guide documents explicit mod lists and headless startup; verify actual loading and the apparel scoring patch, not merely process start.

## Approaches
- **Native 1.7 with retained 1.6 payload**: target net10.0 against installed game libraries, preserve prior release files; simplest existing local build model, but 1.6 is not rebuilt from current source.
- **Native 1.7 with reference package**: preserve prior release files and use portable game reference packages; supports CI without a local game, adds a dependency and version coordination.
- **Build both versions**: maintain net48 and net10.0 build targets; supports future changes on both versions, but requires both sets of dependencies and independent verification.
- Recommended: native 1.7 with retained 1.6 payload, matching existing local references and the stated preservation goal.
- Chosen: native 1.7 with retained older payloads — explicit user choice on 2026-12-13.
