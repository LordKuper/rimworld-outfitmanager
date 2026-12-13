---
responsibility:
  owns: sprint scope and acceptance criteria
  excludes: design and plan
  delegates_to: research.md, plan.md
---

# Sprint 002-rimworld-17-update

## Goal
Update the mod for RimWorld 1.7 while preserving content and support for previous versions. Create 1.7 resources and localizations; update metadata and assembly version. Use the .NET 10 SDK and RimWorld 1.7 libraries and configure Debug and Release outputs. Check and update all dependencies and tools to current mutually compatible versions, including licenses and actual runtime dependencies. Fix API incompatibilities; adapt tests, scripts and docs. Verify both builds, tests, localization and preservation of old directories, and perform an isolated game launch with required and available optional dependencies.

## Acceptance
- AC-1: Add a RimWorld 1.7 version directory with the existing relevant resources and complete, validated localizations; update mod metadata and assembly version. Preserve all pre-existing version directories and their release contents, including 1.6, and verify them against the starting revision.
- AC-2: Build the 1.7 mod using the .NET 10 SDK and compatible RimWorld 1.7 and upstream Common assemblies. Both Debug and Release produce the intended mod assembly in 1.7/Assemblies; resolve 1.7 API and patch incompatibilities.
- AC-3: Inventory every used game library, mod dependency, NuGet package, test framework, analyzer, coverage tool and relevant build tool. Verify and select current mutually compatible versions, license terms and the actual runtime assembly identity; justify any retained older version. Avoid packaging external game and mod dependency assemblies.
- AC-4: Adapt and verify tests, build and validation scripts, and documentation for the 1.7 target. Run both configurations and the applicable test suite and localization checks; record actual results.
- AC-5: Launch RimWorld 1.7 in an isolated profile with required Harmony and Common dependencies and locally available compatible optional integrations, verify mod loading and apparel-scoring patch application, and record game, dependency identities and logs. Preserve the user's normal mod configuration and save data.

- AC-6 (retired by user decision 2026-12-13; superseded by AC-8): Investigate and fix any Outfit Manager cause of children not selecting permitted clothing, based on the issue evidence; verify the outcome or establish the responsible external cause with evidence (issue #2).

- AC-7: Resolve the three accepted-debt ignored characterization tests for null work settings, no active work types, and work types without matching rules; implement meaningful verification and remove resolved stub records.

- AC-8: Investigate issue #2, compare natural child apparel behavior in an isolated RimWorld 1.7 scenario with and without Outfit Manager, and document the result and limits; close the issue with the non-reproduction finding as directed by the user.

## Out of scope
- Rebuilding or changing prior-version release payloads from current source.
