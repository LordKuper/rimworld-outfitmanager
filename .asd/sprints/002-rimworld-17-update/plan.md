---
responsibility:
  owns: task breakdown and sprint-specific completion conditions
  excludes: requirements and review results
  delegates_to: sprint.md, test-plan.md
---

# Plan

## Overview
Migrate the active implementation and tests to RimWorld 1.7 while retaining older release payloads. Scope and investigation requirements are in sprint.md; the baseline 1.6 build failed because its libraries are missing and the user explicitly authorized proceeding. Preserve the existing 1.6 DLL and data; all builds and tests target 1.7.

Candidate dependency versions match the public NuGet packages and upstream Common test project. The explicit current-dependencies requirement supersedes the legacy NUnit 4 / FluentAssertions 7 pins; AwesomeAssertions retains Apache-2.0 licensing. The 1.7 official primer describes `-Headless`, `-NoWindow` and `-mod=` isolation: https://docs.google.com/document/d/e/2PACX-1vSykw5_DYaaw42nEznI9zmBZVT_Vgg2bxYq_v2XWvAsHC3QSKFuDK2OyiQ5WC9jvVRUcrjpFt7xLLF5/pub. Use a fresh savedata folder, verify it is honored, inspect load and patch logs, and compare a reproducible child apparel scenario with and without Outfit Manager. Original issue save is unavailable, so distinguish a controlled reproduction from proof of the original report.

Stub Source/OutfitManager.Tests/WorkTypeHelperTests.cs:114 → impl-test
Stub Source/OutfitManager.Tests/WorkTypeHelperTests.cs:127 → impl-test
Stub Source/OutfitManager.Tests/WorkTypeHelperTests.cs:140 → impl-test

## Definition of Done
Standing DoD applies. Preserve the old directory against the starting commit and record a clean isolated game launch, actual loaded dependency identities, patch status, coverage and reproduction evidence.

### Task 1: Adapt the test project to the 1.7 runtime
Material risk: change: cross-domain
Test-only: Source/OutfitManager.Tests/**
- [x] Update the test project and resolver for .NET 10 and the actual 1.7 game layout; use verified NUnit 5.0.0, adapter 6.4.0, test SDK 18.13.0, Apache-licensed AwesomeAssertions 9.6.0 and coverlet collector 10.1.1, preserving test intent (AC-2, AC-3, AC-4).

### Task 2: Build and package the 1.7 mod
Material risk: change: cross-domain
- [x] Update production build target, game and Common references, Harmony 3.0.0-rc.11 compile/runtime compatibility and version, debug/release outputs, metadata, 1.7 content and localization (AC-1, AC-2, AC-3).
- [x] Resolve game API and patch incompatibilities while preserving fail-soft behavior and existing settings (AC-2, AC-4).

### Task 3: Investigate child apparel behavior
Material risk: change: broad-reasoning
- [x] Investigate issue #2 using available evidence; compare the same isolated child scenario with and without Outfit Manager, record the limitations, and close the issue with the non-reproduction finding as directed (AC-8; supersedes AC-6).

### Task 4: Validate release behavior and scripts
Material risk: change: cross-domain
- [x] Verify runtime dependencies and versions, isolated game startup, patch result, and available optional integrations; update applicable non-test scripts and user-facing project content (AC-1, AC-3, AC-4, AC-5, AC-8).

Orchestrator updates applicable architecture documentation and project command references as phase ownership permits. Tester resolves the three included stubs and verifies requirements during impl-test.

## Dependencies
| Wave | Tasks |
|---|---|
| 1 | Task 1 |
| 2 | Task 2 |
| 3 | Task 4 |
| 4 | Task 3 |

Task 1 adapts test callers before Task 2; Task 2 delivers the 1.7 assembly required for Task 4 and Task 3. By user direction, finish the other sprint work and checks before the child scenario in Task 3; return to Task 3 before declaring its criterion complete. Task 3 does not claim the historical cause was established; issue #2 was closed with that limitation explicitly stated.

## Decision coverage
| Decision | Covered by |
|---|---|
| Keep existing older-version builds | AC-1, Task 2 |
| Investigate and close issue #2 as not reproduced | AC-8, Task 3 |
| Resolve three ignored tests | AC-7, impl-test stub routes |
| Skip failed baseline build, retain 1.7 verification | AC-2, AC-4, Task 2 |
