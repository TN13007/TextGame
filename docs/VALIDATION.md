# Repository Validation

Use the same validation entry point locally and in GitHub Actions.

## Prerequisites
- Python 3.12+ (CI uses 3.12).
- .NET SDK pinned by `global.json`.
- Git history containing the base and head refs.
- Godot 4.7.2 .NET for engine import/build/smoke checks.

## Run locally
```powershell
python tools/validate.py --base origin/main --head HEAD --branch docs/1-engineering-standards --check-branch
```
Replace the branch value with your current issue-scoped branch. Run from the repository root. If you use uv, `uv run --no-project python tools/validate.py ...` is also supported.

The unified command runs Python regression tests under `tools/tests/`, TSCN structural validation, tracked Markdown link/heading-anchor validation, changed-path/JSON/Input Action naming validation, Roslyn naming/style diagnostics and C# whitespace verification. Godot import, solution build and main-scene smoke checks remain explicit engine steps in CI.

## Individual checks
```powershell
python -m unittest discover -s tools/tests -p "test_*.py" -v
python tools/check_scenes.py
python tools/check_scenes.py scenes/main.tscn
python tools/check_markdown.py
python tools/check_project_naming.py --base origin/main --head HEAD
```

## What is checked
- Naming: changed project-owned paths, JSON property names/IDs/known enum fields and Input Action names when `project.godot` changes.
- Scenes: descriptor and section order, one root, PascalCase node names, parent paths, duplicate resource IDs and resolvable `res://` references.
- Markdown: tracked relative links and heading fragments, excluding fenced code blocks.
- C#: configured Roslyn naming/style diagnostics and whitespace formatting.

## Limits
These are focused pre-checks, not complete parsers for Godot, C#, JSON schemas or Markdown. Godot import/parser is authoritative for project resources; C# compilation is authoritative for type correctness. Manual editor inspection and playtesting remain necessary for scene wiring, focus, animation, timing, readability and game feel. The changed-path validator compares `base...head`, so both refs must exist locally; CI fetches full history.
