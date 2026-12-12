# Project Status and Handoff

This is the single living status and handoff document. Keep it synchronized with the latest verified default-branch state; work on an open PR is proposed work, not merged implementation.

**Project:** TextGame  
**Status:** Citizen movement is merged; orthogonal world and data-driven structure placement are in progress  
**Last reviewed:** 2026-12-12  
**Default branch:** main

## Implemented baseline

- Godot 4.7.2 .NET project using C# and .NET 10.
- GitHub Issue/PR templates, agent instructions and issue-to-PR workflow.
- Engineering standards and repository validators merged through [PR #2](https://github.com/TN13007/TextGame/pull/2).
- Six reusable Citizen instances in the main scene, each with autonomous bounded wandering and basic directional sprite animation, merged through [PR #5](https://github.com/TN13007/TextGame/pull/5).
- GitHub Actions checks for repository validation, Godot import, C# build, solution generation and main-scene smoke test.

## Current milestone

- **Milestone:** Establish an Orthogonal world grid and a small, data-driven structure placement workflow.
- **Active work:** [Issue #6 — orthogonal grid and data-driven structure placement](https://github.com/TN13007/TextGame/issues/6), branch `feat/6-orthogonal-ground-grid`, proposed in [PR #7](https://github.com/TN13007/TextGame/pull/7).
- **MUST:** Show a 32-column × 18-row Orthogonal grid with 32×32 pixel cells; make Ground, PlacedStructures, Citizen and CellHighlight draw order explicit; highlight the cell under the pointer.
- **MUST:** Left-click a valid empty cell to place the configured structure; right-click any occupied cell to remove its structure.
- **MUST:** Reject placement when any cell in the structure footprint is outside the ground or already occupied.
- **MUST:** Store structure type data in a reusable Resource instead of hard-coded PackedScene paths and per-type constants in `Main.cs`.
- **MUST:** Keep `Main.cs` as the root-scene composition and input-routing point; keep structure creation, removal and occupancy lookup in the structure feature.
- **WON'T:** Add construction selection UI, saving/loading, health, production, influence effects, upgrades or combat behavior in this slice.
- **WON'T:** Add GridManager, BuildingManager or a universal construction framework.

## Draw order

| Layer | Z Index | Responsibility |
|---|---:|---|
| Ground | 0 | Orthogonal ground cells |
| StructurePlacementController | 10 | Runtime structure instances as controller children |
| Citizen | 10 | Citizen body and its visual child |
| CellHighlight | 20 | Hovered cell outline |

Placed structures and Citizens currently share Z Index 10. The StructurePlacementController node is earlier in the scene tree, so Citizens are drawn after its placed structures. This is temporary prototype ordering; a later 3/4 world may need Y-sorting or a more specific foreground/background arrangement. Do not infer final structure sorting from these values.

## Structure placement architecture

- `resources/structures/placeholder_structure.tres` is the authored `StructureDefinition`. It contains a stable ID, display name, PackedScene reference and grid footprint. The current placeholder footprint is 1×1.
- `scenes/structures/placeholder_structure.tscn` is the visual/runtime scene. Its root is a `PlacedStructure` Node with a gray 24×24 Polygon2D.
- `scripts/structures/StructureDefinition.cs` defines reusable type data. Shared definition Resources describe the type and must not hold mutable per-instance state.
- `scripts/structures/PlacedStructure.cs` represents one placed instance and stores its definition, origin cell and a footprint snapshot.
- `scripts/structures/StructurePlacementController.cs` is a `Node2D` that owns placement, removal and cell lookup. Its `Dictionary<Vector2I, PlacedStructure>` maps every occupied cell to the instance occupying it; placed instances are children of the controller.
- Public operations are `TryPlaceStructure()`, `TryRemoveStructure()` and `TryGetStructureAtCell()`. The placement controller can receive a different `StructureDefinition` later, so selecting additional structure types will not require hard-coded scene paths in `Main.cs`.
- `Main.cs` creates the ground grid, updates the hover highlight and forwards left/right clicks. It no longer loads or instantiates structure scenes and does not own the occupied-cell dictionary.
- `Main.tscn` composes the Ground node, controller and default definition. `Main.cs` passes the Ground reference to the controller through `Initialize()`; the controller does not search the scene tree.

During rapid development, a new player-facing behavior may be prototyped temporarily in `Main.cs`; after the behavior is understood and accepted, move it to the feature-owned script. See [Project Structure](PROJECT-STRUCTURE.md) and [Working Workflow](WORKFLOW.md).

## Verification

| Check | Evidence | Current result |
|---|---|---|
| Previous placement/occupancy CI | Godot C# CI run #26 on prior head `8d8b1c7` | Passed |
| Data-driven structure refactor CI | Godot C# CI run #30 on head `257c32a` | Passed: Godot import, C# Release build, solution generation, main-scene smoke and unified validators |
| Manual editor/playtest | Left-click place, left-click occupied cell, right-click remove, place again, click outside the grid | Required for this refactor; not yet recorded |
| Citizen movement regression | Main-scene playtest after the refactor | Required; not yet recorded |

## Known limitations

- Ground appearance and grid dimensions are still prototype configuration in `Main.cs`; this refactor moves structure type configuration into Resources, not every world setting.
- Occupancy is runtime-only and starts empty when the scene is initialized. Structures authored directly into the scene are not registered automatically.
- The default definition currently describes one placeholder structure type. There is no structure selection UI.
- Structure definitions contain only identity, scene and footprint data. Per-instance health, level, influence, production and upgrade state will be added with their gameplay behavior.
- CI headless checks do not verify visual quality, sorting, movement feel or animation.

## Next handoff

- **Next action:** Open the main scene in Godot 4.7.2 .NET. Left-click an empty cell, left-click the same cell again, right-click the placed structure, left-click the freed cell again, then click outside the grid.
- **Expected result:** The first left-click places one placeholder; the repeated left-click is rejected; right-click removes it and releases its occupied cell; the next left-click can place it again; an outside click does nothing.
- **Also verify:** Citizens still wander and remain visible with the current draw order.
- **Owner decision required:** Visual acceptance of structure size/color and draw order relative to Citizens remains a project-owner decision.
