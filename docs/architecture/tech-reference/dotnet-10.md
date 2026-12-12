---
responsibility:
  owns: project reference for .NET 10
  excludes: architecture decisions and build commands
  delegates_to: ../stack.html
---

# .NET @ 10

## Canonical source
- Official source: https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/overview
- Last verified: 2026-12-13

## API surface used in project
- net10.0 target; build, test and format operate on the specified solution; build writes its configured output. RimWorld hosts a customized .NET runtime.

## Version-specific notes
- Use this version for the 1.7 build; verify runtime assemblies and actual package resolution before release.

## Deprecations and breaking changes from prior version
- The 1.7 target replaces the former 1.6 build environment; retained older binaries remain unchanged.

## Project conventions
- Preserve existing behavior and use only APIs required by the mod.

## Known issues and workarounds
- Validate against installed game and external dependencies; do not infer runtime behavior from compilation alone.
