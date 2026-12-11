# Project Status and Handoff

This is the single living status and handoff document. Keep it synchronized with the latest verified default-branch state; work on an open PR is proposed work, not merged implementation.

**Project:** TextGame  
**Status:** Citizen movement merged; orthogonal ground and cell selection in progress  
**Last reviewed:** 2026-12-11  
**Default branch:** main

## Implemented baseline

- Godot 4.7.2 .NET project using C# and .NET 10.
- GitHub Issue/PR templates, agent instructions and issue-to-PR workflow.
- Engineering standards and repository validators merged through [PR #2](https://github.com/TN13007/TextGame/pull/2).
- Six reusable Citizen instances in the main scene, each with autonomous bounded wandering and basic directional sprite animation, merged through [PR #5](https://github.com/TN13007/TextGame/pull/5).
- GitHub Actions checks for repository validation, Godot import, C# build, solution generation and main-scene smoke test.

## Current milestone

- **Milestone:** Establish a simple 2D world surface with cell hover and selection feedback.
- **Active work:** [Issue #6 — orthogonal ground grid and cell selection](https://github.com/TN13007/TextGame/issues/6), branch `feat/6-orthogonal-ground-grid`, proposed in [PR #7](https://github.com/TN13007/TextGame/pull/7).
- **MUST:** Show a 32-column × 18-row Orthogonal grid with 32×32 pixel cells; make the ground/citizen/highlight draw order explicit; highlight the cell under the pointer; print the selected cell coordinates on left click.
- **SHOULD:** After cell selection is visually accepted, add a simple building placement prototype.
- **WON'T:** Add a Tile class per cell, GridManager, building manager, terrain collision, navigation or a general construction framework before they are required.

## Draw order

| Layer | Z Index | Responsibility |
|---|---:|---|
| Ground | 0 | Orthogonal ground cells |
| Citizen | 10 | Citizen body and its visual child |
| CellHighlight | 20 | Hovered cell outline |

These values establish the current prototype's visual order. A later 3/4 building scene may need Y-sorting or a more specific foreground/background arrangement; do not infer final building sorting from these prototype values.

## Verification baseline

| Check | Command / evidence | Current result |
|---|---|---|
| Citizen movement CI | Godot C# CI on merged PR #5 head `90f79f6` | Passed |
| Main branch after PR #5 | Merge commit `357a3b1` | CI passed |
| Ground and cell selection CI | Tracked on PR #7 exact latest head | Not yet recorded |
| Manual editor/playtest | Hover cells and click several positions in the main scene | Required for Issue #6; not yet recorded |

## Known limitations

- The ground grid is a flat runtime-generated placeholder, not final terrain art or an editor-authored map layout.
- Cell selection only reports a single occupied TileMapLayer cell; building placement and occupied-cell tracking are not implemented.
- Citizen movement remains a prototype without navigation or obstacle avoidance.
- CI headless checks do not verify visual quality, sorting, movement feel or animation.

## Next handoff

- **Next action:** Open the main scene in Godot 4.7.2 .NET and verify the ground, Citizen and highlight draw order; move the pointer across cells and click several cells.
- **Expected result:** The bright outline follows the cell under the pointer and the Output prints `Selected cell: (column, row)` on left click.
- **After acceptance:** Add one gray placeholder building and place it at a selected cell.
- **Owner decision required:** Visual acceptance of highlight color, thickness and grid scale remains a project-owner decision.
