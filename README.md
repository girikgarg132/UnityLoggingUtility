# Logging Utility

A categorized, colored, and strippable replacement for `Debug.Log`, configured from an Editor window.

Define your log categories, colors, and per-level stripping rules once. The package generates two scripts, `GGLog` and `GGLogCategory`, from a single settings asset. Both the settings asset and the generated scripts live in your `Assets` folder, so you commit them and share them through version control like any other file.

```csharp
using GirikGarg.LoggingUtility;

GGLog.Log(GGLogCategory.Audio, "Music started");
GGLog.LogWarning(GGLogCategory.Network, $"Ping is {ping} ms", this);
GGLog.LogErrorFormat(GGLogCategory.Save, "Slot {0} is corrupted", slot);
GGLog.LogException(GGLogCategory.Save, exception);
GGLog.Assert(GGLogCategory.Gameplay, health >= 0, "Health went negative");
```

In the Editor Console this appears as **<span style="color:#00FFFF">[Audio]</span>** <span style="color:#98FB98">Music started</span>.

| | |
| --- | --- |
| **Author** | Girik Garg |
| **Unity** | 6.0 LTS or newer (developed and verified in Unity 6000.6) |
| **Render pipeline** | Any |
| **Dependencies** | None |
| **Runtime footprint** | Only the generated `GGLog` and `GGLogCategory`. All tooling is Editor-only |
| **License** | MIT |

## Features

- **Every `Debug` logging method**: `Log`, `LogFormat`, `LogWarning`, `LogWarningFormat`, `LogError`, `LogErrorFormat`, `LogException`, `Assert`, `AssertFormat`, `LogAssertion`, and `LogAssertionFormat`, each with and without a `context` object.
- **Categories from the Editor**: add, rename, reorder, document, and color categories in a window. They become the `GGLogCategory` enum.
- **Colors as inputs**: the tag color, a color per level, and an optional color per category.
- **Stripping grid**: rows are the two runtime switches (**All Logging**, **GGLog Enabled**) and the log levels. Columns are **Always**, **Development Build** (the Build Settings checkbox), and any scripting define symbols you add. Calls stripped by symbols are removed by the compiler together with their arguments.
- **Define symbol discovery**: **Get Project Define Symbols** lists the symbols from Player Settings (all build targets), Build Profiles, and `Assets/csc.rsp`, plus common Unity symbols such as `UNITY_EDITOR`.
- **Runtime control**: a master switch for **all** Unity logging (`GGLog.AllLoggingEnabled`), a switch for `GGLog` calls (`GGLog.Enabled`), and per-category toggles (`GGLog.SetCategoryEnabled`).
- **Clean call stacks**: generated methods use `[HideInCallstack]`, so double-clicking a log can open your code instead of `GGLog.cs`.
- **One settings asset per project**: created automatically, never through a menu. Duplicates are removed.
- **Version-control friendly**: the settings asset and the generated scripts are regular files in `Assets`. Generation is deterministic, so regenerating unchanged settings never produces a diff.

## Installation

There are two ways to install the package.

### Option 1: Git URL

In **Window > Package Manager**, choose **+ > Install package from git URL** and enter:

```text
https://github.com/girikgarg132/UnityLoggingUtility.git
```

Append a tag to pin a version, for example `https://github.com/girikgarg132/UnityLoggingUtility.git#v1.0.0`. Git must be installed on your machine.

### Option 2: Tarball (.tgz)

1. Download `com.girikgarg.loggingutility-<version>.tgz` from the [Releases page](https://github.com/girikgarg132/UnityLoggingUtility/releases).
2. In **Window > Package Manager**, choose **+ > Install package from tarball** and select the downloaded file.

Unity stores the tarball's path in `Packages/manifest.json`. To share the installation through version control, keep the `.tgz` inside your project, for example in a `Packages` subfolder, so the path resolves on every machine.

### What happens on install

Once the package is imported, the following happens automatically:

1. `Assets/Plugins/LoggingUtility/GGLogSettings.asset` is created with one `General` category.
2. `Assets/Plugins/LoggingUtility/Generated` is created. It contains `GGLog.cs`, `GGLogCategory.cs`, and the `GirikGarg.LoggingUtility.Generated` assembly definition.

Everything the tool writes lives under `Assets/Plugins/LoggingUtility`.

`GGLog` is immediately usable from `Assembly-CSharp`. If your code lives in assembly definitions, add a reference to **GirikGarg.LoggingUtility.Generated**.

## Quick start

1. Open **Tools > Logging Utility > Settings** (also **Window > Logging Utility**, or **Edit > Project Settings > Logging Utility**).
2. Under **Categories**, press **+** and name the category, for example `Audio`.
3. Pick colors under **Colors**, and adjust the **Stripping** matrix if needed.
4. Press **Save & Generate**. Unity recompiles, and `GGLogCategory.Audio` is available.

Replace `Debug.Log("...")` with `GGLog.Log(GGLogCategory.X, "...")`. Every `GGLog` call requires a category.

## The settings window

The status bar shows whether the generated code is **up to date**, **out of date**, has **unsaved changes**, or can't be generated because of **errors**. Edits support Undo/Redo. Closing the window with unsaved changes shows Unity's standard *Save / Discard / Cancel* prompt. The whole page scrolls vertically and horizontally, so a wide stripping matrix never gets cut off.

### General

| Setting | Default | Notes |
| --- | --- | --- |
| Rich Text In Player Builds | Off | When off, players log plain `[Category] message`, which reads better in Logcat, Xcode, and log files. The Editor always uses rich text. |

The generated code always lives in the `GirikGarg.LoggingUtility` namespace. The defaults of `GGLog.AllLoggingEnabled` and `GGLog.Enabled` are rows of the [stripping grid](#stripping).

### Colors

**Category Tag** is the default color of the `[Category]` tag. **Log**, **Warning**, **Error**, **Exception**, and **Assert** set the message color of each level. Alpha is supported.

### Categories

| Column | Notes |
| --- | --- |
| Enabled | Whether the category logs until it is disabled at runtime. |
| Name | The enum member name. Must be a valid, unique C# identifier. A name that isn't (for example one with a space) is never saved: the field turns red, an error explains why and suggests a fix (`My Audio` → `MyAudio`), and the category keeps its last valid name until you fix or discard the edit. |
| Custom Tag Color | Overrides the shared tag color for this category. |
| Description | Optional. Becomes the XML documentation of the enum member. |

The order defines the enum values (`0, 1, 2, ...`). Don't store category values as integers in save data, because reordering changes them.

### Stripping

Each column is a condition. The first two rows are runtime switches, and the rest are log levels. A row is on when **any** checked condition is met:

| Row | What "on" means |
| --- | --- |
| All Logging | Default of `GGLog.AllLoggingEnabled`, the master switch of **every** Unity log (`Debug.unityLogger.logEnabled`). It covers your own `Debug.Log` calls and third-party code too, not only `GGLog`. |
| GGLog Enabled | Default of `GGLog.Enabled`, the switch of every `GGLog` call. |
| Log ... Assert | The level is compiled in and logs. |

The columns:

| Column | Condition | How it works |
| --- | --- | --- |
| Always | none | Never stripped. The method has no `[Conditional]` attribute. |
| Development Build | The **Development Build** checkbox in Build Settings / Build Profiles | Checked at runtime with `Debug.isDebugBuild`, which is always true in the Editor. Calls stay compiled into release builds but return immediately. |
| *Your symbols* | e.g. `UNITY_EDITOR`, `ENABLE_LOGS` | Added with **Get Project Define Symbols** or typed in manually. Remove one with **×**. Calls are stripped by the compiler with `[Conditional]`. |

A level with nothing checked is always removed, and the window warns about it. A switch with nothing checked starts off. The **Result** column shows the effective rule. Both switches can still be changed at runtime.

Default rules:

| Row | Always | Development Build |
| --- | --- | --- |
| All Logging | ✓ | |
| GGLog Enabled | ✓ | |
| Log | | ✓ |
| Warning | | ✓ |
| Error | ✓ | |
| Exception | ✓ | |
| Assert | | ✓ |

There is no built-in Editor column. The Editor already counts as a development build. To log a level **only** in the Editor, uncheck **Development Build** and add a `UNITY_EDITOR` symbol column.

**Compile-time vs. runtime**: symbol-only levels are stripped at compile time, so release builds don't even evaluate the arguments. Development Build levels are checked at runtime, so the call and its arguments stay in release builds. For zero cost in release, use a symbol column instead (for example `UNITY_EDITOR` plus a custom `ENABLE_LOGS` that you define in development Build Profiles).

`[Conditional]` is evaluated when the *calling* code compiles, so symbol stripping follows the defines of the assembly that calls `GGLog`. If a level checks both **Development Build** and symbols, the symbols are evaluated inside `GGLog` instead. For a custom symbol, define it for the whole project in Player Settings, a Build Profile, or `csc.rsp`.

## Runtime API

| Member | Purpose |
| --- | --- |
| `GGLog.AllLoggingEnabled` | Master switch of **all** Unity logging (`Debug.unityLogger.logEnabled`). When false, nothing is logged through `Debug`, from any code. |
| `GGLog.Enabled` | Switch of `GGLog` calls. When false, no `GGLog` call logs. |
| `GGLog.SetCategoryEnabled(category, bool)` | Enable or disable a category at runtime. |
| `GGLog.SetAllCategoriesEnabled(bool)` | Enable or disable every category. |
| `GGLog.IsEnabled(category)` | True if all logging, `GGLog`, and the category are enabled. |
| `GGLog.IsCategoryEnabled(category)` | The category state, ignoring both switches. |
| `GGLog.ResetToDefaults()` | Restores the configured defaults. Runs automatically before each play session, including with domain reload disabled. |
| `GGLog.GetName(category)` / `GGLog.GetColor(category)` | Category name and tag color, without allocating. |
| `GGLog.AllCategories` | Every category, in order. |
| `GGLog.Colors.*` | The configured colors as `const string` hex values. |

When `AllLoggingEnabled` is turned off in Play Mode (by default or at runtime), the Editor turns Unity logging back on when you return to Edit Mode, so the Console never stays silent.

`GGLog` is `partial`, so you can add helpers in your own file:

```csharp
namespace GirikGarg.LoggingUtility
{
    public static partial class GGLog
    {
        public static void LogFrame(GGLogCategory category, object message) =>
            Log(category, $"[{UnityEngine.Time.frameCount}] {message}");
    }
}
```

The partial file must belong to the same assembly. Place it in `Assets/Plugins/LoggingUtility/Generated` or in a folder with an Assembly Definition Reference to `GirikGarg.LoggingUtility.Generated`. Generation only overwrites `GGLog.cs`, `GGLogCategory.cs`, and the assembly definition.

`LogException` logs a categorized header (`[Category] message`) followed by the exception with its full stack trace. `Assert` and `LogAssertion` log through `Debug.unityLogger` directly. Unity's own `Debug.Assert` is stripped outside `UNITY_ASSERTIONS`, while these follow the matrix.

## Version control

| File | Commit? | Why |
| --- | --- | --- |
| `Assets/Plugins/LoggingUtility/GGLogSettings.asset` + `.meta` | **Yes** | The single source of truth. |
| `Assets/Plugins/LoggingUtility/Generated/` + `.meta` files | **Yes** | Regular project scripts. Committing them lets fresh clones and CI compile without generating first. |

After every import and domain reload, the package compares the generated files with the saved settings and rewrites only what changed. A pull that changes the settings regenerates the code automatically. The settings asset can be moved anywhere under `Assets`. The generated folder is fixed.

The generated `.cs` and `.asmdef` files use fixed GUIDs, so references stay stable across machines.

If the generated folder is missing (for example, deleted by hand), project code that calls `GGLog` doesn't compile until it is regenerated. Unity may offer **Safe Mode**: choose **Ignore**, and the Logging Utility Editor assembly regenerates the code. Without opening the Editor, run `-executeMethod GirikGarg.LoggingUtility.Editor.GGLogGenerator.GenerateFromCommandLine`.

## Settings rules

- There is exactly one settings asset per project, and there is no Create menu for it.
- If the asset is missing, it is re-created with defaults the next time the window opens or the domain reloads.
- Duplicating or pasting the asset deletes the copy automatically, with a Console warning. The original is kept.
- Generation runs only when the saved settings have no errors. Errors are listed in the window and logged once per attempt.
- Settings with unsaved changes are never auto-generated. Press **Save & Generate**, or save the project.

## Menus

| Menu | Action |
| --- | --- |
| **Tools > Logging Utility > Settings** | Opens the settings window. |
| **Tools > Logging Utility > Regenerate Code** | Saves the settings and regenerates the code. |
| **Window > Logging Utility** | Opens the settings window. |
| **Edit > Project Settings > Logging Utility** | The same settings, inside Project Settings. |

## Known limitations

- Generation and code changes trigger a script recompile, like any code change. During Play Mode, generation waits until you exit.
- Rich text breaks if a message itself contains unbalanced `<color>` or `<b>` tags.
- `AllLoggingEnabled` uses `Debug.unityLogger`, so it silences managed `Debug` logging only. Messages that Unity's native engine code writes directly to the player log are not affected.
- Uninstalling the package leaves `Assets/Plugins/LoggingUtility` behind. Delete it manually if you no longer need the settings and generated code.

## AI assistance

This tool was designed and built by Girik Garg. An AI coding assistant (Claude, by Anthropic) was used to assist during development, for example with drafting code, tests, and documentation. Every design decision and change was directed, reviewed, and tested by the author, who maintains the package and is responsible for it.

## License

MIT © Girik Garg. See [LICENSE](LICENSE.md).
