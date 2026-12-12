---
responsibility:
  owns: project reference for LordKuper.Common 1.7
  excludes: architecture decisions and build commands
  delegates_to: ../stack.html
---

# LordKuper.Common @ 1.7

## Canonical source
- Official source: https://github.com/LordKuper/rimworld-common
- Last verified: 2026-12-13

## API surface used in project
- Shared time, logging, apparel scoring helpers and UI; use installed upstream 1.7 assembly as external runtime dependency.

## Version-specific notes
- Use this version for the 1.7 build; verify runtime assemblies and actual package resolution before release.

## Deprecations and breaking changes from prior version
- The 1.7 target replaces the former 1.6 build environment; retained older binaries remain unchanged.

## Project conventions
- Preserve existing behavior and use only APIs required by the mod.

## Known issues and workarounds
- Validate against installed game and external dependencies; do not infer runtime behavior from compilation alone.
