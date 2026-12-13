---
responsibility:
  owns: project reference for RimWorld 1.7
  excludes: architecture decisions and build commands
  delegates_to: ../stack.html
---

# RimWorld @ 1.7

## Canonical source
- Official source: https://docs.google.com/document/d/e/2PACX-1vSykw5_DYaaw42nEznI9zmBZVT_Vgg2bxYq_v2XWvAsHC3QSKFuDK2OyiQ5WC9jvVRUcrjpFt7xLLF5/pub
- Last verified: 2026-12-13

## API surface used in project
- Game APIs in Assembly-CSharp, Waylith and UnityStubs; load assemblies from the 1.7 game, do not distribute them. The -mod argument specifies package IDs and ignores ModsConfig.xml; -Headless and -NoWindow are mutually exclusive.

## Version-specific notes
- Use this version for the 1.7 build; verify runtime assemblies and actual package resolution before release.

## Deprecations and breaking changes from prior version
- The 1.7 target replaces the former 1.6 build environment; retained older binaries remain unchanged.

## Project conventions
- Preserve existing behavior and use only APIs required by the mod.

## Known issues and workarounds
- Validate against installed game and external dependencies; do not infer runtime behavior from compilation alone.
