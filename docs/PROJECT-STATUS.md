# Project Status and Handoff

This is the single living status and handoff document. Keep it synchronized with the latest verified default-branch state; work on an open PR is proposed work, not merged implementation.

**Project:** TextGame  
**Status:** Engineering baseline established; first gameplay prototype in progress  
**Last reviewed:** 2026-12-11  
**Default branch:** main

## Implemented baseline

- Godot 4.7.2 .NET project using C# and .NET 10.
- Minimal main scene and C# entry script.
- GitHub Issue/PR templates, agent instructions and issue-to-PR workflow.
- Engineering standards and repository validators merged through [PR #2](https://github.com/TN13007/TextGame/pull/2).
- GitHub Actions checks for repository validation, Godot import, C# build, solution generation and main-scene smoke test.

## Current milestone

- **Milestone:** Establish the first observable gameplay prototype.
- **Active work:** [Issue #4 — autonomous citizen movement](https://github.com/TN13007/TextGame/issues/4), branch `feat/4-autonomous-citizen-movement`.
- **MUST:** Keep the project import/build/startup reproducible; preserve the issue/branch/PR workflow; demonstrate a small group of independently wandering citizens.
- **SHOULD:** Add gameplay tests when deterministic rules and meaningful boundaries exist.
- **COULD:** Add asset-specific validators when content schemas and import conventions become concrete.
- **WON'T:** Add a generic gameplay framework, dialogue engine, combat framework, test framework or export presets before the project requires them.

## Verification baseline

| Check | Command / evidence | Current result |
|---|---|---|
| Godot import | `godot --headless --editor --path . --quit` | Passed in CI for merged PR #2 |
| C# build | `dotnet build Game.csproj --configuration Release` | Passed in CI for merged PR #2 |
| Godot solution build | `godot --headless --build-solutions --path . --quit` | Passed in CI for merged PR #2 |
| Main scene smoke | `godot --headless --path . --quit-after 3` | Passed in CI for merged PR #2 |
| Repository validators | `python tools/validate.py --base origin/main --head HEAD` | Passed in CI for merged PR #2 |
| Manual editor/playtest | Open main scene and run | Required for Issue #4; not yet recorded |

## Known limitations

- Current citizen movement is a prototype, not a navigation or obstacle-avoidance system.
- No group selection, player-issued movement commands, combat, dialogue or authored world content is implemented.
- The TSCN validator is a structural pre-check, not a Godot parser.
- CI headless checks do not verify visual quality, movement feel, collision behavior or animation.
- Export presets/templates are not included because target platforms have not been selected.

## Next handoff

- **Next action:** Complete Issue #4, inspect the citizen scene in Godot, and verify independent wandering in the main scene.
- **Reason:** Establish observable movement before introducing group control or selection.
- **Acceptance:** Each citizen moves within its own configured wander radius, pauses at destinations, and runs without parser/import/build errors.
- **Owner decision required:** Visual and movement feel acceptance remain owner decisions.
