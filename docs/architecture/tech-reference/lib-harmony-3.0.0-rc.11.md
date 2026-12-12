---
responsibility:
  owns: project reference for Lib.Harmony 3.0.0-rc.11
  excludes: architecture decisions and build commands
  delegates_to: ../stack.html
---

# Lib.Harmony @ 3.0.0-rc.11

## Canonical source
- Official source: https://github.com/pardeike/HarmonyRimWorld/blob/master/Harmony-provenance.json
- Last verified: 2026-12-13

## API surface used in project
- HarmonyPatch, HarmonyTranspiler, CodeInstruction and AccessTools apply the scoring integration; PatchAll mutates runtime method implementations. Compile against the matching 1.7 Workshop artifact and do not package it.

## Version-specific notes
- Use this version for the 1.7 build; verify runtime assemblies and actual package resolution before release.

## Deprecations and breaking changes from prior version
- The 1.7 target replaces the former 1.6 build environment; retained older binaries remain unchanged.

## Project conventions
- Preserve existing behavior and use only APIs required by the mod.

## Known issues and workarounds
- Validate against installed game and external dependencies; do not infer runtime behavior from compilation alone.
