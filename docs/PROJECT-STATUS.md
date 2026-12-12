# Project Status and Handoff

This is the single living status and handoff document. Keep it synchronized with the latest verified default-branch state; work on an open PR is proposed work, not merged implementation.

**Project:** TextGame  
**Status:** Citizen movement merged; orthogonal ground, cell selection and first building-placement prototype in progress  
**Last reviewed:** 2026-12-12  
**Default branch:** main

## Implemented baseline

- Godot 4.7.2 .NET project using C# and .NET 10.
- GitHub Issue/PR templates, agent instructions and issue-to-PR workflow.
- Engineering standards and repository validators merged through [PR #2](https://github.com/TN13007/TextGame/pull/2).
- Six reusable Citizen instances in the main scene, each with autonomous bounded wandering and basic directional sprite animation, merged through [PR #5](https://github.com/TN13007/TextGame/pull/5).
- GitHub Actions checks for repository validation, Godot import, C# build, solution generation and main-scene smoke test.

## Current milestone

- **Milestone:** Establish an Orthogonal world surface and prove basic building placement on selected cells.
- **Active work:** [Issue #6 — orthogonal ground grid, cell selection and first building placement](https://github.com/TN13007/TextGame/issues/6), branch `feat/6-orthogonal-ground-grid`, proposed in [PR #7](https://github.com/TN13007/TextGame/pull/7).
- **MUST:** Show a 32-column × 18-row Orthogonal grid with 32×32 pixel cells; make the ground/building/citizen/highlight draw order explicit; highlight the cell under the pointer; place one gray placeholder building at the center of a clicked valid cell.
- **MUST:** Track occupied cells and reject a placement attempt when the target cell already contains a building.
- **WON'T:** Add resource costs, multiple building types, a construction selection UI, multi-cell footprints, Tile class per cell, GridManager, BuildingManager or a general construction framework in this slice.

## Draw order

| Layer | Z Index | Responsibility |
|---|---:|---|
| Ground | 0 | Orthogonal ground cells |
| Buildings | 10 | Placeholder building instances |
| Citizen | 10 | Citizen body and its visual child |
| CellHighlight | 20 | Hovered cell outline |

Buildings and Citizens currently share Z Index 10. The Buildings layer is earlier in the scene tree, so Citizens are drawn after it. This is only a temporary prototype ordering; a later 3/4 building scene may need Y-sorting or a more specific foreground/background arrangement. Do not infer final building sorting from these values.

## Building placement prototype

- `scenes/building.tscn` contains a simple gray 24×24 Polygon2D centered on its Node2D origin.
- `Main.cs` loads the scene once during `_Ready()`.
- A left click on a valid ground cell asks `PlaceBuilding(Vector2I cell)` to create the Building under the `Buildings` node and position its global origin at the ground cell center using `MapToLocal()`.
- `Main` stores occupied cell coordinates in a `HashSet<Vector2I>`. `PlaceBuilding()` checks `Contains(cell)` before instantiating; an occupied cell prints a rejection message and returns without creating another node.
- After a new instance has been added and positioned successfully, its cell is added to `_occupiedCells`, then the success message is printed.
- Occupancy is runtime-only and starts empty when the main scene is initialized. The current prototype tracks one cell per building; it does not account for authored/pre-placed buildings or multi-cell footprints.

## Verification baseline

| Check | Command / evidence | Current result |
|---|---|---|
| Citizen movement CI | Godot C# CI on merged PR #5 head `90f79f6` | Passed |
| Main branch after PR #5 | Merge commit `357a3b1` | CI passed |
| Ground, placement and occupancy CI | PR #7 latest head after occupancy tracking | Pending verification on the latest head |
| Manual editor/playtest | Build on an empty cell, click it again, build on another cell, then click outside the grid | Required; not yet recorded |

## Known limitations

- The ground grid is a flat runtime-generated placeholder, not final terrain art or an editor-authored map layout.
- Occupied-cell tracking is an in-memory `HashSet<Vector2I>`; it is not persisted and does not discover buildings placed directly in the scene editor.
- Buildings are single-cell visual placeholders; no footprint, collision, construction time or resource cost exists.
- Buildings are single-cell visual placeholders; no footprint, collision, construction time or resource cost exists.
- Citizen movement remains a prototype without navigation or obstacle avoidance.
- CI headless checks do not verify visual quality, sorting, movement feel or animation.

## Next handoff

- **Next action:** Open the main scene in Godot 4.7.2 .NET. Click an empty cell, click the same cell again, click a different empty cell, then click outside the grid.
- **Expected result:** The first click creates one gray placeholder and prints `Built at cell: (column, row)`; the repeated click prints `Cannot build at cell: (column, row). Cell is occupied.` and creates no additional instance; a different empty cell accepts a building; an outside click does nothing.
- **Owner decision required:** Visual acceptance of building size/color and its draw order relative to Citizens remains a project-owner decision.
