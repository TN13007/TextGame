# Godot Scene and Node Standards

## Scene files
- Scene/resource filenames use lowercase snake_case, e.g. `dialogue_screen.tscn`, `combat_encounter.tscn`.
- Keep each distinct screen, encounter or independently authored layout in its own scene.
- Reuse common components by instancing child scenes, not by inheriting unrelated layouts.
- Prefer a root type matching the primary role: `Control` for UI, `Node2D` for 2D world composition, `Node` for non-visual orchestration.
- Keep static composition authored in the scene so it is inspectable in the editor.
- Use inherited scenes only for a genuine is-a relationship with intentional shared behavior/layout.

## Node names and hierarchy
- Authored node names use PascalCase.
- Name nodes by purpose: `DialogueText`, `ChoiceList`, `CharacterPortrait`, `AttackTimeline`.
- Avoid meaningless names such as `Node2` or `Container3` when a meaningful name is available.
- Keep hierarchy shallow. Add a parent when it owns layout, transforms, lifecycle or a meaningful group—not just indentation.
- Keep node paths and unique-name references stable. Treat renames as migrations across scripts, signals, animations and serialized references.

## Composition and scripts
- A scene owns child composition and scene-local connections.
- Attach scripts to the node whose behavior they own. Avoid one controller owning unrelated dialogue, combat, animation and global state.
- Use exported Node references/NodePaths for deliberate scene wiring; validate required references during initialization and fail clearly when missing.
- Use signals for meaningful communication between loosely coupled scene components, not as a hidden global event bus.
- Cache stable local references rather than repeatedly searching the whole scene tree.
- Use `_Ready` for setup after children are available; release subscriptions/resources in the matching lifecycle.
- Keep frame/physics callbacks focused and avoid per-frame work for event-driven UI.

## UI and text presentation
- Layout containers own layout, not gameplay decisions.
- Dialogue labels display supplied content; they do not decide branching or mutate game state.
- Buttons and choice controls forward player intent to the feature that owns progression.
- Consider keyboard/controller focus order and text readability when authoring interactive controls.
- Use shared theme/style resources only when a genuine shared presentation rule exists.

## Animation
- AnimationPlayer/AnimationTree and animation resources own presentation timing and visual interpolation.
- Gameplay rules own whether an action is allowed and what state transition occurs.
- If gameplay depends on a precise animation moment (hit frame, parry window or recovery end), define an explicit contract and test its timing boundary.
- Do not rely on animation completion for unrelated state cleanup without a clear owner.
- Name animation clips descriptively using snake_case, e.g. `idle`, `attack_light`, `hit_react`, `victory`.
- Keep animation tracks scoped to the nodes/resources they animate.

## Resource references and validation
Treat `.tscn`, `.tres`, `.uid`, `.import` and `project.godot` as structured project data. Preserve resource UIDs and `res://` paths. Do not delete sidecar metadata as cleanup. After direct text edits, run `python tools/check_scenes.py` and Godot headless import. Open affected scenes in the editor for manual inspection. The scene validator is a structural pre-check only; Godot's parser/import is authoritative.

## Review checklist
- [ ] Scene filename and authored node names follow conventions.
- [ ] Scene owns its composition; reused content is instanced only where appropriate.
- [ ] Root type and node hierarchy express clear responsibilities.
- [ ] Script ownership, required references and lifecycle cleanup are clear.
- [ ] NodePaths, signals, animation tracks and resource references remain valid.
- [ ] UI forwards intent rather than owning game rules.
- [ ] Gameplay timing is not accidentally coupled to presentation animation.
- [ ] Affected scenes were imported, opened and manually exercised where needed.
