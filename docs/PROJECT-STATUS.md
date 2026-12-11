# Project Status and Handoff

This is the single living status and handoff document. Keep it synchronized with the latest verified default-branch state; an open PR is proposed work, not merged implementation.

**Project:** TextGame  
**Status:** Initialized technical scaffold; gameplay prototype not yet established  
**Last reviewed:** 2026-12-11  
**Default branch:** main

## Implemented baseline
- Godot 4.7.2 .NET project using C# and .NET 10.
- Minimal main scene and C# entry script.
- GitHub Issue/PR templates, agent instructions and issue-to-PR workflow.
- Baseline GitHub Actions for Godot import, C# build, solution generation and main-scene smoke test.
- Engineering standards and repository validators are proposed in [Issue #1](https://github.com/TN13007/TextGame/issues/1); treat them as implemented only after the PR is merged and CI passes.

## Current milestone
- **Milestone:** Establish engineering baseline before gameplay expansion.
- **MUST:** Keep project import/build/startup reproducible; enforce naming, scene structure and documentation integrity; maintain issue/branch/PR workflow.
- **SHOULD:** Add gameplay unit/integration tests when deterministic rules and meaningful boundaries exist.
- **COULD:** Add asset-specific validators when content schemas and import conventions become concrete.
- **WON'T:** Add a generic gameplay framework, dialogue engine, combat framework, test framework or export presets before the project requires them.

## Verification baseline
| Check | Command / evidence | Current result |
|---|---|---|
| Godot import | `godot --headless --editor --path . --quit` | Existing main-branch CI passed before this standards change |
| C# build | `dotnet build Game.csproj --configuration Release` | Existing main-branch CI passed before this standards change |
| Godot solution build | `godot --headless --build-solutions --path . --quit` | Existing main-branch CI passed before this standards change |
| Main scene smoke | `godot --headless --path . --quit-after 3` | Existing main-branch CI passed before this standards change |
| New repository validators | `python tools/validate.py --base origin/main --head HEAD` | CI evidence tracked on PR #2; merge pending |
| Manual editor/playtest | Open main scene and run | Not recorded in this handoff |

## Known limitations
- No gameplay feature, dialogue/combat architecture or authored content schema is prescribed by the scaffold.
- No gameplay unit-test project is configured; add one when deterministic gameplay rules exist.
- The TSCN validator is a structural pre-check, not a Godot parser.
- CI headless checks do not verify focus behavior, animation quality, audio, readability or game feel.
- Export presets/templates are not included because target platforms have not been selected.

## Next handoff
- **Next action:** Review the engineering standards PR after its exact head SHA passes CI.
- **Reason:** Establish enforceable conventions before gameplay systems and content assets grow.
- **Acceptance:** Canonical standards are linked, tooling tests and validators pass, and Godot import/build/smoke checks remain green.
- **Owner decision required:** Product direction and experiential acceptance remain owner decisions.
