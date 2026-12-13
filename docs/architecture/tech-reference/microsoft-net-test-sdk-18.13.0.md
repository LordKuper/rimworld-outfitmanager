---
responsibility:
  owns: project reference for Microsoft.NET.Test.Sdk 18.13.0
  excludes: architecture decisions and build commands
  delegates_to: ../stack.html
---

# Microsoft.NET.Test.Sdk @ 18.13.0

## Canonical source
- Official source: https://www.nuget.org/packages/Microsoft.NET.Test.Sdk/18.13.0
- Last verified: 2026-12-13

## API surface used in project
- VSTest host supplies discovery and execution for dotnet test; outputs are written to test result locations.

## Version-specific notes
- Use this version for the 1.7 build; verify runtime assemblies and actual package resolution before release.

## Deprecations and breaking changes from prior version
- The 1.7 target replaces the former 1.6 build environment; retained older binaries remain unchanged.

## Project conventions
- Preserve existing behavior and use only APIs required by the mod.

## Known issues and workarounds
- Validate against installed game and external dependencies; do not infer runtime behavior from compilation alone.
