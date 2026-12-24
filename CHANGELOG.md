# Changelog

All notable changes to this package are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this package adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Fixed

- Renamed `LICENSE` to `LICENSE.md` and added its `LICENSE.md.meta` file. The license `.meta` file is no longer listed in `.gitignore`, so it is shipped with the package. This change was made to remove the frequent Unity errors about the license file having no `.meta` file in an immutable package folder.

## [1.1.0] - 2026-12-08

### Added

- Edit Mode tests for the switch rows and for category name validation.

### Changed

- **All Logging** and **GGLog Enabled** are now rows of the stripping grid instead of separate toggles in **General**, so their defaults can follow **Always**, **Development Build**, or define symbols. Existing settings are migrated automatically: the old values move to the **Always** column.
- `GGLogSettings.AllLoggingEnabledByDefault` and `GGLogSettings.EnabledByDefault` are obsolete. Use `AlwaysColumn.SetChecked(GGLogSwitch.AllLogging, value)` and `AlwaysColumn.SetChecked(GGLogSwitch.GGLogEnabled, value)`.
- The `LogException` header is now `[Category] message`; the exception type still appears in the full exception logged right after it.
- Define symbol discovery reads a fixed list of build targets instead of enumerating `BuildTargetGroup`, so the package no longer uses reflection anywhere.

### Fixed

- Typing an invalid category name, such as one with a space, could freeze the Editor. Invalid names are no longer saved: the field turns red, an error explains the problem and suggests a valid name, and the category keeps its last valid name until the edit is fixed or discarded.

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
