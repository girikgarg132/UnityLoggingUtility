# Changelog

All notable changes to this package are documented in this file.

## [1.0.0]

### Added

- Generated `GGLog` class covering every `Debug` logging method (`Log`, `LogWarning`, `LogError`, `LogException`, `Assert`, `LogAssertion`, and their `Format` and `context` overloads) with a mandatory category.
- Generated `GGLogCategory` enum built from categories defined in the Editor.
- Settings window (**Tools > Logging Utility > Settings**) and Project Settings page with colors, categories, a stripping matrix, a live preview, validation, Undo/Redo, an unsaved-changes prompt, and a fully scrollable layout.
- Stripping matrix of log levels against **Always**, the **Development Build** checkbox (checked at runtime with `Debug.isDebugBuild`), and custom scripting define symbols (emitted as `[Conditional]` attributes).
- Discovery of project define symbols from Player Settings, Build Profiles, and `Assets/csc.rsp`, plus common Unity symbols such as `UNITY_EDITOR`.
- Single, automatically created settings asset (`Assets/Plugins/LoggingUtility/GGLogSettings.asset`) with duplicate protection.
- Deterministic generation into `Assets/Plugins/LoggingUtility/Generated` (shareable through version control), with fixed GUIDs, in the `GirikGarg.LoggingUtility` namespace.
- Automatic regeneration after imports, domain reloads, and settings changes, deferred until Play Mode ends.
- Runtime master switch for all Unity logging (`GGLog.AllLoggingEnabled`), a `GGLog` switch, per-category toggles, and reset on play-mode entry.
- Edit Mode tests for validation and code generation.
