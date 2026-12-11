# Project Structure

The layout is intentionally small. Folders provide homes for real work; they do not require every possible subsystem to exist.

| Directory | Responsibility |
|---|---|
| `assets/` | Source art, audio, fonts, animation source and licensed third-party assets. |
| `docs/` | Workflow, design, engineering, testing, asset and release documentation. |
| `resources/` | Reusable authored Godot resources. |
| `scenes/` | Authored `.tscn` composition grouped by screen or feature. |
| `scripts/` | C# behavior grouped by feature and ownership. |
| `tests/` | Gameplay tests when deterministic rules or integration boundaries exist. |
| `tools/` | Repository validators and developer utilities; tooling tests live in `tools/tests/`. |

Use feature-oriented folders when they improve discovery, e.g. `scenes/dialogue/`, `scenes/combat/`, `scripts/dialogue/` and `scripts/combat/`. Do not create empty folders or generic layers merely to fill a diagram.

## Scene ownership
A scene owns its own player-facing composition and node wiring. Reusable components may be instanced as child scenes, but one distinct screen or encounter should not inherit another screen's layout merely to share a few nodes. Keep static composition authored and inspectable in Godot. Runtime scripts may update state, visibility, animation and content; they should not secretly replace authored layout.

## Script ownership
Attach scripts to the node or feature that owns the behavior. A script should have a clear reason to change. Keep UI input/presentation separate from domain rules when those responsibilities differ, but do not split every method into a separate class. Prefer explicit scene references or composition injection over global lookups.

## Dialogue and presentation
Dialogue content stores stable IDs, speaker references, lines and choices. Dialogue progression determines which line or choice follows. Dialogue UI renders the current state and forwards player intent. Portraits, poses and transitions are presentation; they should not become the source of branching rules. This is a responsibility guide, not a mandate to create separate frameworks before a vertical slice needs them.

## Combat and animation
Combat rules determine valid actions, outcomes and state changes. Animation communicates those outcomes. Do not make an animation track the only owner of a gameplay result unless the design explicitly requires a synchronized timing window and the contract is tested. Extract reusable animation scenes/resources only when real reuse exists.

## Resource and asset ownership
Keep reusable authored resources in `resources/`; scene-local resources may remain embedded in their owning scene. Keep source assets in `assets/` and preserve provenance. Never edit generated `.godot/`, `bin/` or `obj/` output. Preserve `.uid` and `.import` metadata. When moving/renaming resources, search all references, then import and open affected scenes.
