---
responsibility:
  owns: workflow friction for this sprint
  excludes: code and test defects
  delegates_to: retrospective.html
---

# Friction log — sprint 002-rimworld-17-update

## Summary

| ID | Phase | Problem | Refs |
|---|---|---|---|
| F-1 | audit | Scout role lacked a usable file-reading tool | — |

## F-1 — Scout role lacked a usable file-reading tool

- **Phase**: audit
- **Surface**: agent — asd-scout
- **What happened**: Both read-only scout dispatches returned ABORT because their tool policy disallowed commands and no file-reading tool was exposed.
- **Impact**: Audit scanning returned to the orchestrator and incurred dispatch overhead.
- **Refs**: —
