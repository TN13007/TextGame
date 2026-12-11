# Godot Testing and Playtest Guide

A successful C# build is necessary but not sufficient. Choose checks based on the changed boundary.

## Automated repository checks
Run the unified command described in [Repository Validation](VALIDATION.md). It runs Python tooling tests, scene structure checks, Markdown links/anchors, changed-path and authored-data naming, Roslyn naming/style diagnostics and C# whitespace verification.

## Godot baseline
Run from the repository root:

```powershell
godot --headless --editor --path . --quit
dotnet build Game.csproj --configuration Release
godot --headless --build-solutions --path . --quit
godot --headless --path . --quit-after 3
```

These establish that the project imports, C# compiles, Godot solution generation/build completes and the configured main scene starts headlessly.

## Gameplay unit tests
Add a separate .NET test project when deterministic rules can be tested without rendering or a live scene tree. Prefer public behavior and domain rules. Do not create placeholder tests that assert nothing. Repository tooling tests are separate and live in `tools/tests/`.

## Integration tests
Use real Godot nodes/resources when correctness depends on scene composition, signals, resource loading, node paths, lifecycle or persistence integration.

## Manual playtest
Manual acceptance is required when a change affects input/focus, animation/timing/visual readability, UI/dialogue, audio, scene transitions, combat feedback or player journey. Record exact build/commit, platform, preconditions, steps, expected result, observed result and evidence. State what was not tested.

## Regression selection
Re-test the changed journey and nearby systems that share its input, scene, resource, state or lifecycle boundaries. Avoid unrelated content unless a broad integration boundary changed.

## Export validation
For release candidates, install matching export templates, export the configured target platform and launch the exported build. Editor startup and headless smoke tests do not prove exported builds work.
