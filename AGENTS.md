# Instructions for Coding Agents

These instructions apply to coding agents working in this repository. Read the canonical project documents before making changes. The latest default branch is the implemented baseline; open Issues, plans and PRs are proposals until merged.

## Required context check
Before editing:
1. Read README.md, CONTRIBUTING.md, docs/WORKFLOW.md and docs/PROJECT-STATUS.md.
2. Read the active Issue, related PRs and relevant product, engineering, testing and asset documents.
3. Inspect the actual branch, worktree, base commit, project configuration, affected scenes/resources, implementation and tests.
4. Trace player input or external events through scene/script ownership to state change and presentation.
5. Confirm whether behavior is implemented, partial or proposed.

Do not assume an Issue or design document proves implementation exists. If docs and implementation disagree, verify against code, serialized scene/resource data, tests, configuration or runtime.

## Canonical engineering standards
Before changing C#, naming, project structure, authored data or Godot scenes, read:
- docs/CODING-STANDARDS.md — C#, naming, data, ownership and lifecycle.
- docs/PROJECT-STRUCTURE.md — directory and feature ownership.
- docs/SCENE-STANDARDS.md — scene, node, UI and animation conventions.
- docs/GODOT-DEVELOPMENT.md — engine/toolchain and editor workflow.
- docs/GODOT-TESTING.md and docs/VALIDATION.md — verification strategy and commands.

These documents are the source of truth. Do not duplicate or invent conflicting conventions in Issues or implementation briefs.

## Godot-specific discovery
Before changing Godot content, locate the owning .tscn, .tres, script, input action, signal, resource UID and all relevant references. Inspect scene tree relationships, exported properties, node paths, signal connections, groups, collision layers/masks and input mappings when relevant. Treat .tscn, .tres, project.godot, .uid and .import files as structured data. Preserve stable references and serialized identifiers. Do not edit generated .godot/, bin/ or obj/ output; do not delete .uid or .import metadata as generic cleanup. Prefer Godot editor operations for complex scene/resource edits and validate direct text edits by reopening/importing the project.

## Implementation guardrails
- Deliver a small, complete vertical slice rather than disconnected systems.
- Keep responsibilities cohesive and close to the feature that owns behavior.
- Do not add managers, interfaces, factories, repositories, service locators, event buses or architecture layers without a concrete requirement.
- Do not prescribe a universal gameplay architecture or add global systems before a real requirement exists.
- Preserve public contracts, scene paths, resource references, input actions and serialized IDs unless a deliberate migration is part of the task.
- Avoid unrelated refactoring, dependency changes and generated-file churn.
- Add tests for deterministic rules and meaningful integration boundaries.
- Update canonical documentation when behavior, setup, architecture, data, contracts, assets or workflow changes.

## Agent-owned execution
The agent owns repository exploration, implementation, debugging, automated tests, diff review, documentation synchronization, branch/PR maintenance and CI repair. Ask the project owner only when product intent, unavailable information or experiential judgment is required.

Never silently work on the default branch. Do not overwrite, reset or discard unrelated user changes. Do not merge a PR unless the repository owner explicitly authorizes it.

## Verification and reporting
Use python tools/validate.py with base/head refs and branch name as described in docs/VALIDATION.md. Keep repository validators, .NET build, Godot import/build/headless checks and manual playtesting distinct. Verify CI on the exact latest PR head SHA. If a check cannot run, state the concrete blocker and what remains unverified. Never claim success based only on code inspection or a successful compile.

## Learning mode
Context Check → Objective → Predict & Plan → Concept Walk → Implement → Verify → Reflect → Integrate / Document.

Explain code through problem → responsibility → data flow → outcome.
