# TextGame

TextGame is a Godot 4.7.2 .NET project built with C# and .NET 10. The repository currently provides the initialized project scaffold and its development workflow; gameplay systems should be added as small, verifiable vertical slices.

The intended direction is text-driven interaction with animated presentation. This describes the project direction, not a claim that dialogue, combat or animation systems are already implemented.

## Requirements
- Godot 4.7.2 .NET (the .NET-enabled editor).
- .NET SDK 10.0.403 or a later patch in the same feature band.
- Visual Studio Code with C# Dev Kit.
- Python 3.12+ for repository validation.
- Git and GitHub.

The SDK and Godot.NET.Sdk versions are pinned by `global.json`.

## First run
1. Clone the repository.
2. Open the folder containing `project.godot` in Godot 4.7.2 .NET.
3. Allow Godot to import project resources and generate C# solution data.
4. Open the same folder in VS Code.
5. Build with `dotnet build Game.csproj --configuration Debug`.
6. Run from the Godot editor, or use `godot --path .`.

If `godot` is not on PATH, use the full path to the Godot 4.7.2 .NET console executable. Do not hard-code machine-specific paths in the repository.

## Validation
Run from the repository root. The unified command compares changed paths against a base ref:

```powershell
python tools/validate.py --base origin/main --head HEAD --branch docs/1-engineering-standards --check-branch
```

Replace the branch value with your current issue-scoped branch. See [Repository Validation](docs/VALIDATION.md) for individual checks.

Godot engine checks remain explicit:

```powershell
godot --headless --editor --path . --quit
dotnet build Game.csproj --configuration Release
godot --headless --build-solutions --path . --quit
godot --headless --path . --quit-after 3
```

GitHub Actions runs repository validation, Godot import, C# build, solution generation and main-scene smoke checks. Automated checks do not replace manual playtesting of focus, visuals, timing, animation, readability or game feel.

## Repository map
- `.github/`: Issue / PR templates and CI.
- `.vscode/`: Recommended editor extensions.
- `assets/`: Source art, audio, fonts and other game assets.
- `docs/`: Canonical workflow, design, engineering, testing, asset and release documentation.
- `resources/`: Authored reusable Godot resources.
- `scenes/`: Authored Godot scenes.
- `scripts/`: C# scripts grouped by feature/ownership.
- `tests/`: Gameplay tests when deterministic behavior exists.
- `tools/`: Repository validators and developer utilities; tooling tests live in `tools/tests/`.

Do not create empty architecture layers or directories merely to match this map.

## Canonical documents
- [Working Workflow](docs/WORKFLOW.md)
- [Project Management](docs/PROJECT-MANAGEMENT.md)
- [Coding Standards](docs/CODING-STANDARDS.md)
- [Project Structure](docs/PROJECT-STRUCTURE.md)
- [Scene and Node Standards](docs/SCENE-STANDARDS.md)
- [Godot Development](docs/GODOT-DEVELOPMENT.md)
- [Godot Testing](docs/GODOT-TESTING.md)
- [Repository Validation](docs/VALIDATION.md)
- [Quality Gates](docs/QUALITY-GATES.md)
- [Asset Pipeline](docs/ASSET-PIPELINE.md)
- [Release](docs/RELEASE.md)
- [Project Status](docs/PROJECT-STATUS.md)

## Security
Never commit credentials, access tokens, private keys, production data or personal data. See [SECURITY.md](SECURITY.md).
