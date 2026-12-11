# Godot Development Guide

## Supported baseline
- Godot 4.7.2 .NET.
- .NET SDK 10.0.403 (later patches in the same feature band are accepted).
- C# targeting net10.0.
- VS Code with C# Dev Kit.
- Python 3.12+ for repository validators.

`global.json` pins the .NET SDK and Godot.NET.Sdk MSBuild SDK. The project enables nullable reference types and treats compiler warnings as errors.

## Canonical standards
- [Coding Standards](CODING-STANDARDS.md): C#, naming, authored data, ownership and lifecycle.
- [Project Structure](PROJECT-STRUCTURE.md): directory and feature ownership.
- [Scene Standards](SCENE-STANDARDS.md): scene, node, UI and animation conventions.
- [Repository Validation](VALIDATION.md): automated checks and local commands.

These documents are the source of truth; this guide focuses on engine workflow.

## Project structure
- `scenes/`: authored `.tscn` files grouped by screen or feature.
- `scripts/`: C# scripts grouped by feature/ownership.
- `resources/`: authored `.tres` and reusable resources.
- `assets/`: source/imported art, audio, fonts and other media.
- `tests/`: gameplay tests when deterministic rules or integration boundaries exist.
- `tools/`: project-specific validators and developer utilities.

Organize by feature when that improves ownership and discoverability. Do not create empty layers.

## Scene and resource workflow
- Treat `.tscn`, `.tres`, `project.godot`, `.uid` and `.import` files as structured Godot data.
- Preserve resource UIDs and `res://` references when moving or renaming files.
- Search scenes, resources, scripts, project settings and import configuration for references.
- Use the Godot editor for complex scene/resource edits where practical.
- After direct text edits, run `python tools/check_scenes.py` and headless import; open affected scenes in the editor.
- Do not commit `.godot/` cache or .NET build output. Do not delete `.uid` or `.import` files as generic cleanup.

## Input and scene ownership
Define Input Actions in Project Settings or `project.godot`; keep action names snake_case and trace references before renaming. Keep scene composition/wiring in scenes or composition scripts and place gameplay rules with the feature that owns them. Avoid global autoloads unless a true project-wide lifetime is required.

## Import and editor integration
Godot imports source assets and writes generated cache under `.godot/`. Keep original source assets in version control when licensing permits. Commit `.uid` and `.import` metadata when they are part of the authored project's resource-reference workflow. Open the repository root in Godot and VS Code; configure local executable paths in user-level settings, not repository files.
