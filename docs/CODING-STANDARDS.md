# Coding Standards

This is the canonical source for C#, naming, authored data and ownership conventions. Objective rules are automated where practical; design quality remains a review responsibility.

## Principles
- Prefer readable, explicit code and clear ownership over cleverness or speculative reuse.
- Implement the smallest complete behavior that serves the current player-facing goal.
- Use descriptive names; avoid unexplained abbreviations and Hungarian notation.
- Use explicit access modifiers. Prefer properties over publicly mutable fields.
- Catch only exceptions that can be handled meaningfully; never silently swallow failures.
- Use async/await for genuinely asynchronous work, not ordinary synchronous gameplay logic.
- Do not add managers, interfaces, factories, repositories, service locators, event buses or layers for hypothetical future needs.

## C# naming
Follow Microsoft's C# identifier conventions and Godot's C# style guide.

| Element | Convention | Example |
|---|---|---|
| Namespace, class, struct, enum, delegate | PascalCase | `Game.Dialogue`, `DialogueController` |
| Interface | I + PascalCase | `IChoiceProvider` |
| Method, property, event, constant | PascalCase | `AdvanceDialogue()`, `CurrentLine` |
| Private field | _camelCase | `_currentLineIndex` |
| Local and parameter | camelCase | `choiceIndex` |
| Generic type parameter | T-prefixed PascalCase | `TResult` |
| C# file | PascalCase matching primary type | `DialogueController.cs` |
| C# project file | PascalCase | `Game.csproj` |

Private-field naming applies only to private fields. Constants remain PascalCase. Keep namespaces aligned with feature ownership. Do not rename Godot callbacks or overrides such as `_Ready`, `_Process` or `_ExitTree`. Two-letter acronyms remain uppercase in PascalCase; longer acronyms use normal PascalCase: `UIController`, `uiController`, `PlayerId`, `HttpClient`.

## Formatting and language
- UTF-8, LF, four spaces, final newline and Allman braces.
- Always use braces for control-flow bodies.
- Use one statement per line and separate members with a blank line.
- Use `var` when the assigned type is obvious; otherwise state the type.
- Keep nullable reference types enabled and treat compiler warnings as errors.
- Add XML documentation to public APIs when the contract is not self-evident or it improves IntelliSense.
- Use language features supported by Godot 4.7.2 .NET / .NET 10.
- Roslyn diagnostics and `dotnet format` enforce configured naming and formatting rules.

## Godot and authored-data naming

| Element | Convention | Example |
|---|---|---|
| Project-owned directories | snake_case | `scenes/dialogue/` |
| Non-C# resources | snake_case | `dialogue_screen.tscn`, `speaker_portrait.png` |
| C# scripts | PascalCase | `DialogueController.cs` |
| Godot node names | PascalCase | `DialoguePanel`, `SpeakerPortrait` |
| Input Actions | snake_case | `dialogue_advance`, `combat_attack` |
| JSON properties | camelCase | `displayName`, `dialogueId` |
| Stable content IDs/references | snake_case | `intro_scene`, `guard_captain` |
| Serialized enum-like values | PascalCase | `HeavyAttack` |
| Player-facing text | Natural language | `Continue` |

The project uses lowercase `docs/`, `tools/` and `tests/`. Keep established root files and repository metadata names. Third-party assets may preserve upstream names only below an isolated `assets/third_party/<vendor>/` directory. Preserve upstream filenames and licensing/provenance there.

Godot sidecars `.uid` and `.import` are engine-managed. Do not rename or edit them manually. Node paths, resource UIDs, signal names, Input Actions and stable content IDs are compatibility-sensitive; migrate deliberately and update all references.

## Authored data
- Keep stable IDs separate from display labels so copy/localization changes do not break references.
- JSON property names use camelCase; identifiers use snake_case.
- Do not assume every string is an enum. The naming validator checks only a small documented set of enum-like property names.
- Validate external/authored data at the loading boundary. Report malformed data; do not silently repair it.
- Prefer authored data/resources over large hard-coded content tables when content needs independent editing.

## Ownership and architecture
- A scene owns its composition, node hierarchy and scene-local wiring.
- A feature owns its rules and presentation behavior. Keep related code together until real shared use is demonstrated.
- UI presents state and forwards player intent; it is not the source of truth for game rules.
- Keep deterministic rules testable without rendering where practical.
- Use signals for meaningful events; do not turn them into a hidden global event bus.
- Use autoloads only for genuinely application-wide lifetimes with documented ownership.
- Dialogue, combat, character state and animated presentation should be separated only when responsibilities or lifetimes differ. Do not prebuild universal frameworks.

## Godot lifecycle
Use the lifecycle callback appropriate to the work; separate initialization from per-frame work. Cache references when repeated lookup is needed. Prefer signals or explicit calls over polling for infrequent events. Scope signal subscriptions to the owning node lifetime. Avoid expensive per-frame work for event-driven UI and keep physics operations in the physics lifecycle.

## Review checklist
- [ ] The feature owns its rules; the scene owns composition and wiring.
- [ ] No speculative manager, interface, factory, event bus or service layer was added.
- [ ] Lifecycle callbacks, node lookups and signal subscriptions have clear ownership.
- [ ] Changed node paths, resource UIDs, signals, Input Actions and stable IDs have all references updated.
- [ ] Authored data is validated at its boundary and failures remain observable.
- [ ] Tests assert behavior and cover relevant invalid, boundary and regression cases.
- [ ] Canonical documentation reflects durable changes.

Automated validators cannot determine whether an abstraction is justified, whether a script has too many responsibilities, or whether dialogue/combat/animation feels good. Those require review and manual playtesting. Godot's import/parser remains authoritative for scene and resource validity.
