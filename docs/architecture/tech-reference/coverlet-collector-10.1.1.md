---
responsibility:
  owns: project reference for Coverlet collector 10.1.1
  excludes: architecture decisions and build commands
  delegates_to: ../stack.html
---

# Coverlet collector @ 10.1.1

## Canonical source
- Official source: https://www.nuget.org/packages/coverlet.collector/10.1.1
- Last verified: 2026-12-13

## API surface used in project
- dotnet test --collect:"XPlat Code Coverage" collects coverage and writes reports to test results; coverage is diagnostic, not a threshold gate.

## Version-specific notes
- Use this version for the 1.7 build; verify runtime assemblies and actual package resolution before release.

## Deprecations and breaking changes from prior version
- The 1.7 target replaces the former 1.6 build environment; retained older binaries remain unchanged.

## Project conventions
- Preserve existing behavior and use only APIs required by the mod.

## Known issues and workarounds
- Validate against installed game and external dependencies; do not infer runtime behavior from compilation alone.
