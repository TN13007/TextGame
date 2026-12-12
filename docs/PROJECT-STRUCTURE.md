# Project Structure

The layout is intentionally small. Folders provide homes for real work; they do not require every possible subsystem to exist.

| Directory | Responsibility |
|---|---|
| `assets/` | Source art, audio, fonts, animation source and licensed third-party assets. |
| `docs/` | Workflow, design, engineering, testing, asset and release documentation. |
| `resources/` | Reusable authored Godot resources, organized by feature. |
| `scenes/` | Authored `.tscn` composition grouped by screen or feature. |
| `scripts/` | C# behavior grouped by feature and ownership. |
| `tests/` | Gameplay tests when deterministic rules or integration boundaries exist. |
| `tools/` | Repository validators and developer utilities; tooling tests live in `tools/tests/`. |

Use feature-oriented folders when they improve discovery. For example, a structure feature can use `resources/structures/`, `scenes/structures/` and `scripts/structures/`. Do not create empty folders or generic layers merely to fill a diagram.

## Scene ownership

A scene owns its own player-facing composition and node wiring. Reusable components may be instanced as child scenes, but one distinct screen or encounter should not inherit another screen's layout merely to share a few nodes. Keep static composition authored and inspectable in Godot. Runtime scripts may update state, visibility, animation and content; they should not secretly replace authored layout.

## Main scene and feature extraction

- `Main.tscn` is the world composition root. It defines the top-level node tree, visual layers and feature-controller nodes.
- `Main.cs` initializes root-scene behavior, handles world-level input and forwards player intent to the feature that owns the requested behavior.
- During rapid prototyping, a new behavior may temporarily be implemented in `Main.cs` to prove the input-to-outcome loop. Once the behavior is understood and accepted, move it into a feature-owned script and leave only scene-level coordination in `Main.cs`.
- `Main` is not a permanent global gameplay manager. A feature controller owns runtime nodes beneath its own scene-tree node and is responsible for creating, registering, looking up and removing those nodes.
- Wire scene nodes and reusable Resources through exported properties in the owning `.tscn` or `.tres`. Avoid hard-coded resource paths and repeated string-based lookups inside gameplay methods when serialized references can express the dependency.
- Keep each feature's runtime node ownership explicit. For example, `StructurePlacementController` is a `Node2D` that manages placed instances as its own children. `Main` composes the controller and passes its `GroundLayer` dependency during initialization.

This permits fast experimentation without allowing the root script to accumulate permanent feature logic.

## Script ownership

Attach scripts to the node or feature that owns the behavior. A script should have a clear reason to change. Keep UI input/presentation separate from domain rules when those responsibilities differ, but do not split every method into a separate class. Prefer explicit scene references or composition injection over global lookups.

## Data-driven structure features

- A `StructureDefinition` Resource describes reusable type data such as a stable ID, display name, PackedScene and grid footprint.
- A `PlacedStructure` Node represents one instance in the world. Per-instance state belongs to this Node; shared definition Resources should not be mutated to store an individual instance's changing health, level or cooldown.
- A `StructurePlacementController` owns the mapping from every occupied grid cell to the corresponding `PlacedStructure`, and exposes focused operations for placement, removal and lookup.
- Store authored definitions as `.tres` files in `resources/structures/`; store visual node composition in `scenes/structures/`; keep the associated runtime scripts in `scripts/structures/`.
- Add fields to definitions only when a feature uses them. For example, health, production rate, influence radius and upgrade data should be introduced with the gameplay behavior that needs them, rather than as unused placeholders.

## Dialogue and presentation

Dialogue content stores stable IDs, speaker references, lines and choices. Dialogue progression determines which line or choice follows. Dialogue UI renders the current state and forwards player intent. Portraits, poses and transitions are presentation; they should not become the source of branching rules. This is a responsibility guide, not a mandate to create separate frameworks before a vertical slice needs them.

## Combat and animation

Combat rules determine valid actions, outcomes and state changes. Animation communicates those outcomes. Do not make an animation track the only owner of a gameplay result unless the design explicitly requires a synchronized timing window and the contract is tested. Extract reusable animation scenes/resources only when real reuse exists.

## Resource and asset ownership

Keep reusable authored resources in `resources/`; scene-local resources may remain embedded in their owning scene. Keep source assets in `assets/` and preserve provenance. Never edit generated `.godot/`, `bin/` or `obj/` output. Preserve `.uid` and `.import` metadata. When moving/renaming resources, search all references, then import and open affected scenes.
