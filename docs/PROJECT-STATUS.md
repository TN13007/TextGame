# Project Status and Handoff

This is the single living status and handoff document. Keep it synchronized with the latest verified default-branch state; work on an open PR is proposed work, not merged implementation.

**Project:** TextGame  
**Status:** Citizen movement prototype merged; orthogonal ground grid in progress  
**Last reviewed:** 2026-12-11  
**Default branch:** main

## Implemented baseline

- Godot 4.7.2 .NET project using C# and .NET 10.
- GitHub Issue/PR templates, agent instructions and issue-to-PR workflow.
- Engineering standards and repository validators merged through [PR #2](https://github.com/TN13007/TextGame/pull/2).
- Six reusable Citizen instances in the main scene, each with autonomous bounded wandering and basic directional sprite animation, merged through [PR #5](https://github.com/TN13007/TextGame/pull/5).
- GitHub Actions checks for repository validation, Godot import, C# build, solution generation and main-scene smoke test.

## Current milestone

- **Milestone:** Establish a simple 2D world surface before adding cell selection and building placement.
- **Active work:** [Issue #6 — orthogonal ground grid](https://github.com/TN13007/TextGame/issues/6), branch `feat/6-orthogonal-ground-grid`, proposed in [PR #7](https://github.com/TN13007/TextGame/pull/7).
- **MUST:** Show a 32-column × 18-row Orthogonal grid with 32×32 pixel cells while preserving the existing Citizen scene composition.
- **SHOULD:** After the ground grid is visually accepted, add cell hover/highlight and then a simple building placement prototype as separate small steps.
- **WON'T:** Add a Tile class per cell, GridManager, building manager, terrain collision, navigation or a general construction framework before they are required.

## Verification baseline

| Check | Command / evidence | Current result |
|---|---|---|
| Citizen movement CI | Godot C# CI on merged PR #5 head `90f79f6` | Passed |
| Main branch after PR #5 | Merge commit `357a3b1` | CI passed |
| Orthogonal grid import/build/smoke | Tracked on PR #7; see checks on its exact latest head | Not yet recorded in this status |
| Manual editor/playtest | Open main scene and inspect the ground and Citizen rendering | Required for Issue #6; not yet recorded |

## Known limitations

- The ground grid is currently a flat runtime-generated placeholder, not final terrain art or an editor-authored map layout.
- Cell hover/selection, building placement, occupied-cell tracking and terrain collision are not implemented.
- Citizen movement remains a prototype without navigation or obstacle avoidance.
- CI headless checks do not verify visual quality, sorting, movement feel or animation.

## Next handoff

- **Next action:** Open the main scene in Godot 4.7.2 .NET and visually confirm the grid boundaries, positioning and Citizen draw order.
- **Reason:** Headless checks verify import/build/startup but cannot confirm how the grid reads visually in the running game.
- **After acceptance:** Add hover highlighting for one cell, then place one gray placeholder building on click.
- **Owner decision required:** Visual acceptance of grid scale, color and spacing remains a project-owner decision.
