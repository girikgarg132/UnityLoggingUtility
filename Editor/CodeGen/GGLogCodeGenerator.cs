using System.Collections.Generic;
using UnityEngine;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>
    /// Generates <c>GGLog.cs</c> and <c>GGLogCategory.cs</c> from <see cref="GGLogSettings"/>. Output is deterministic
    /// (no timestamps, LF line endings), so regenerating unchanged settings never rewrites a file or triggers a recompile.
    /// </summary>
    public static class GGLogCodeGenerator
    {
        /// <summary>Tool name written into file headers and the <c>GeneratedCode</c> attribute.</summary>
        public const string GeneratorName = "Logging Utility";

        /// <summary>Tool version written into the <c>GeneratedCode</c> attribute.</summary>
        public const string GeneratorVersion = "1.1.0";

        /// <summary>Namespace of the generated code.</summary>
        public const string GeneratedNamespace = "GirikGarg.LoggingUtility";

        /// <summary>Name of the generated static logging class.</summary>
        public const string LogClassName = "GGLog";

        /// <summary>Name of the generated category enum.</summary>
        public const string CategoryEnumName = "GGLogCategory";

        /// <summary>Symbol used on levels that are stripped everywhere. Never define it.</summary>
        public const string NeverDefinedSymbol = "GGLOG_LEVEL_STRIPPED";

        private const string EditorDefine = "UNITY_EDITOR";
        private const string NullMessageText = "Null";
        private const string AssertionFailedText = "Assertion failed";
        private const string NullExceptionText = "Null exception";
        private const string HexPrefix = "#";
        private const float OpaqueAlpha = 1f;

        private const string CategoryType = "global::" + GeneratedNamespace + "." + CategoryEnumName;
        private const string DebugType = "global::UnityEngine.Debug";
        private const string UnityLogger = DebugType + ".unityLogger";
        private const string DevelopmentBuildCheck = DebugType + ".isDebugBuild";
        private const string InitializeOnLoadAttribute = "global::UnityEditor.InitializeOnLoadMethod";
        private const string EditorApplicationType = "global::UnityEditor.EditorApplication";
        private const string EnteredEditModeState = "global::UnityEditor.PlayModeStateChange.EnteredEditMode";
        private const string ObjectType = "global::UnityEngine.Object";
        private const string ExceptionType = "global::System.Exception";
        private const string LogTypeAssert = "global::UnityEngine.LogType.Assert";
        private const string ConditionalAttribute = "global::System.Diagnostics.Conditional";
        private const string HideInCallstackAttribute = "global::UnityEngine.HideInCallstack";
        private const string GeneratedCodeAttribute = "global::System.CodeDom.Compiler.GeneratedCode";
        private const string RuntimeInitializeAttribute =
            "global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)";

        /// <summary>Generates <c>GGLogCategory.cs</c>. Settings must be valid.</summary>
        public static string GenerateCategoryEnum(GGLogSettings settings, string settingsPath)
        {
            GGLogCodeWriter writer = new GGLogCodeWriter();
            WriteHeader(writer, settingsPath);
            OpenNamespace(writer);

            writer.Line("/// <summary>");
            writer.Line($"/// Log categories of <see cref=\"{LogClassName}\"/>, generated from <c>{GGLogCSharpSyntax.XmlEscape(settingsPath)}</c>.");
            writer.Line("/// </summary>");
            writer.Line("/// <remarks>Edit categories in <b>Tools &gt; Logging Utility</b>. Values follow the category order.</remarks>");
            WriteGeneratedCodeAttribute(writer);
            writer.Line($"public enum {CategoryEnumName}");
            writer.Open();

            List<GGLogCategoryDefinition> categories = settings.Categories;
            for (int index = 0; index < categories.Count; index++)
            {
                GGLogCategoryDefinition category = categories[index];
                string name = category.Name.Trim();
                WriteSummary(writer, string.IsNullOrWhiteSpace(category.Description) ? $"The {name} category." : category.Description);
                writer.Line($"{name} = {index},");
                writer.Blank();
            }

            writer.Close();
            writer.Close();
            return writer.ToString();
        }

        /// <summary>Generates <c>GGLog.cs</c>. Settings must be valid.</summary>
        public static string GenerateLogClass(GGLogSettings settings, string settingsPath)
        {
            const string categoryType = CategoryType;

            GGLogCodeWriter writer = new GGLogCodeWriter();
            WriteHeader(writer, settingsPath);
            OpenNamespace(writer);

            writer.Line("/// <summary>");
            writer.Line($"/// Categorized, colored replacement for <see cref=\"{DebugType}\"/> logging, generated from");
            writer.Line($"/// <c>{GGLogCSharpSyntax.XmlEscape(settingsPath)}</c>.");
            writer.Line("/// </summary>");
            writer.Line("/// <remarks>");
            writer.Line("/// Calls to stripped levels are removed by the compiler together with their arguments (<c>[Conditional]</c>).");
            writer.Line("/// Development Build levels follow the Build Settings checkbox at runtime (<c>Debug.isDebugBuild</c>).");
            writer.Line("/// This class is <c>partial</c>: add your own members in a separate file.");
            writer.Line("/// </remarks>");
            WriteGeneratedCodeAttribute(writer);
            writer.Line($"public static partial class {LogClassName}");
            writer.Open();

            WriteColors(writer, settings);
            WriteState(writer, settings, categoryType);
            WriteStateApi(writer, categoryType);

            WriteLogLevel(writer, settings, categoryType);
            WriteWarningLevel(writer, settings, categoryType);
            WriteErrorLevel(writer, settings, categoryType);
            WriteExceptionLevel(writer, settings, categoryType);
            WriteAssertLevel(writer, settings, categoryType);

            WriteFormatter(writer, settings, categoryType);

            writer.Close();
            writer.Close();
            return writer.ToString();
        }

        /// <summary>Converts a color to a rich-text hex string (<c>#RRGGBB</c>, or <c>#RRGGBBAA</c> when translucent).</summary>
        public static string ToHex(Color color) =>
            HexPrefix + (color.a >= OpaqueAlpha ? ColorUtility.ToHtmlStringRGB(color) : ColorUtility.ToHtmlStringRGBA(color));

        /// <summary>Human-readable description of when <paramref name="level"/> is compiled in (global grid).</summary>
        public static string DescribeInclusion(GGLogSettings settings, GGLogLevel level) =>
            settings.Describe(new GGLogGridRow(level));

        private static void WriteHeader(GGLogCodeWriter writer, string settingsPath)
        {
            writer.Line("//------------------------------------------------------------------------------");
            writer.Line("// <auto-generated>");
            writer.Line($"//     This code was generated by {GeneratorName} (com.girikgarg.loggingutility).");
            writer.Line("//     Source settings: " + settingsPath);
            writer.Line("//");
            writer.Line("//     Do not edit this file manually. Changes will be lost when the code is");
            writer.Line("//     regenerated. Edit the settings in Tools > Logging Utility instead.");
            writer.Line("// </auto-generated>");
            writer.Line("//------------------------------------------------------------------------------");
            writer.Blank();
        }

        private static void OpenNamespace(GGLogCodeWriter writer)
        {
            writer.Line("namespace " + GeneratedNamespace);
            writer.Open();
        }

        private static void WriteGeneratedCodeAttribute(GGLogCodeWriter writer) =>
            writer.Line($"[{GeneratedCodeAttribute}({GGLogCSharpSyntax.StringLiteral(GeneratorName)}, {GGLogCSharpSyntax.StringLiteral(GeneratorVersion)})]");

        private static void WriteSummary(GGLogCodeWriter writer, string text)
        {
            writer.Line("/// <summary>");
            foreach (string line in text.Replace("\r\n", "\n").Split('\n'))
            {
                writer.Line("/// " + GGLogCSharpSyntax.XmlEscape(line.TrimEnd()));
            }

            writer.Line("/// </summary>");
        }

        private static void WriteColors(GGLogCodeWriter writer, GGLogSettings settings)
        {
            writer.Line("/// <summary>Rich-text colors used in log messages.</summary>");
            writer.Line("public static class Colors");
            writer.Open();
            writer.Line("/// <summary>Default category tag color.</summary>");
            writer.Line($"public const string Tag = {GGLogCSharpSyntax.StringLiteral(ToHex(settings.TagColor))};");
            foreach (GGLogLevel level in GGLogLevels.All)
            {
                writer.Line($"/// <summary>Message color of {level} calls.</summary>");
                writer.Line($"public const string {level} = {GGLogCSharpSyntax.StringLiteral(ToHex(settings.GetLevelColor(level)))};");
            }

            writer.Close();
            writer.Blank();
        }

        private static void WriteState(GGLogCodeWriter writer, GGLogSettings settings, string categoryType)
        {
            List<string> names = new List<string>();
            List<string> colors = new List<string>();
            List<string> enabled = new List<string>();
            List<string> members = new List<string>();
            foreach (GGLogCategoryDefinition category in settings.Categories)
            {
                string name = category.Name.Trim();
                names.Add(GGLogCSharpSyntax.StringLiteral(name));
                colors.Add(category.UseCustomColor ? GGLogCSharpSyntax.StringLiteral(ToHex(category.Color)) : "Colors.Tag");
                enabled.Add(category.EnabledByDefault ? "true" : "false");
                members.Add(categoryType + "." + name);
            }

            WriteSwitchDefault(writer, settings, GGLogSwitch.AllLogging, "AllLoggingEnabledByDefault");
            WriteSwitchDefault(writer, settings, GGLogSwitch.GGLogEnabled, "EnabledByDefault");
            writer.Line($"private static readonly string[] s_CategoryNames = {{ {string.Join(", ", names)} }};");
            writer.Line($"private static readonly string[] s_CategoryColors = {{ {string.Join(", ", colors)} }};");
            writer.Line($"private static readonly bool[] s_CategoryEnabledByDefault = {{ {string.Join(", ", enabled)} }};");
            writer.Line($"private static readonly {categoryType}[] s_AllCategories = {{ {string.Join(", ", members)} }};");
            writer.Line("private static readonly bool[] s_CategoryEnabled = (bool[])s_CategoryEnabledByDefault.Clone();");
            writer.Line("private static bool s_Enabled = EnabledByDefault;");
            writer.Blank();
        }

        // A switch is on by default when any checked condition of its row is met, like a log level.
        private static void WriteSwitchDefault(GGLogCodeWriter writer, IGGLogGrid grid, GGLogSwitch loggingSwitch, string name)
        {
            GGLogGridRow row = new GGLogGridRow(loggingSwitch);
            if (grid.IsAlways(row))
            {
                writer.Line($"private const bool {name} = true;");
                return;
            }

            List<string> symbols = grid.GetSymbols(row);
            if (symbols.Count > 0)
            {
                writer.Line($"#if {string.Join(" || ", symbols)}");
                writer.Line($"private const bool {name} = true;");
                writer.Line("#else");
            }

            writer.Line(grid.IsInDevelopmentBuilds(row)
                ? $"private static bool {name} => {DevelopmentBuildCheck};"
                : $"private const bool {name} = false;");

            if (symbols.Count > 0) writer.Line("#endif");
        }

        private static void WriteStateApi(GGLogCodeWriter writer, string categoryType)
        {
            writer.Line("/// <summary>");
            writer.Line($"/// Master switch of every Unity log (<see cref=\"{DebugType}.unityLogger\"/>), including logs that don't come from");
            writer.Line($"/// <see cref=\"{LogClassName}\"/>. When false, nothing is logged through <see cref=\"{DebugType}\"/>.");
            writer.Line("/// </summary>");
            writer.Line("public static bool AllLoggingEnabled");
            writer.Open();
            writer.Line($"get => {UnityLogger}.logEnabled;");
            writer.Line($"set => {UnityLogger}.logEnabled = value;");
            writer.Close();
            writer.Blank();

            writer.Line($"/// <summary>Switch of every <see cref=\"{LogClassName}\"/> call. When false, nothing is logged regardless of category.</summary>");
            writer.Line("public static bool Enabled");
            writer.Open();
            writer.Line("get => s_Enabled;");
            writer.Line("set => s_Enabled = value;");
            writer.Close();
            writer.Blank();

            writer.Line("/// <summary>Every category, in declaration order.</summary>");
            writer.Line($"public static global::System.Collections.Generic.IReadOnlyList<{categoryType}> AllCategories => s_AllCategories;");
            writer.Blank();

            writer.Line("/// <summary>Returns true if <paramref name=\"category\"/> currently logs (all logging, GGLog, and the category enabled).</summary>");
            writer.Line($"public static bool IsEnabled({categoryType} category) => s_Enabled && {UnityLogger}.logEnabled && IsCategoryEnabled(category);");
            writer.Blank();

            writer.Line("/// <summary>Returns true if <paramref name=\"category\"/> is enabled, ignoring the master switch.</summary>");
            writer.Line($"public static bool IsCategoryEnabled({categoryType} category)");
            writer.Open();
            writer.Line("int index = (int)category;");
            writer.Line("return index >= 0 && index < s_CategoryEnabled.Length && s_CategoryEnabled[index];");
            writer.Close();
            writer.Blank();

            writer.Line("/// <summary>Enables or disables <paramref name=\"category\"/> at runtime.</summary>");
            writer.Line($"public static void SetCategoryEnabled({categoryType} category, bool enabled)");
            writer.Open();
            writer.Line("int index = (int)category;");
            writer.Line("if (index >= 0 && index < s_CategoryEnabled.Length) s_CategoryEnabled[index] = enabled;");
            writer.Close();
            writer.Blank();

            writer.Line("/// <summary>Enables or disables every category at runtime.</summary>");
            writer.Line("public static void SetAllCategoriesEnabled(bool enabled)");
            writer.Open();
            writer.Line("for (int index = 0; index < s_CategoryEnabled.Length; index++) s_CategoryEnabled[index] = enabled;");
            writer.Close();
            writer.Blank();

            writer.Line("/// <summary>Display name of <paramref name=\"category\"/>, without allocating.</summary>");
            writer.Line($"public static string GetName({categoryType} category)");
            writer.Open();
            writer.Line("int index = (int)category;");
            writer.Line("return index >= 0 && index < s_CategoryNames.Length ? s_CategoryNames[index] : category.ToString();");
            writer.Close();
            writer.Blank();

            writer.Line("/// <summary>Rich-text tag color of <paramref name=\"category\"/>.</summary>");
            writer.Line($"public static string GetColor({categoryType} category)");
            writer.Open();
            writer.Line("int index = (int)category;");
            writer.Line("return index >= 0 && index < s_CategoryColors.Length ? s_CategoryColors[index] : Colors.Tag;");
            writer.Close();
            writer.Blank();

            writer.Line("/// <summary>Restores all logging, GGLog, and every category to their configured defaults.</summary>");
            writer.Line("/// <remarks>Runs automatically before each play session, so it also works with domain reload disabled.</remarks>");
            writer.Line($"[{RuntimeInitializeAttribute}]");
            writer.Line("public static void ResetToDefaults()");
            writer.Open();
            writer.Line("AllLoggingEnabled = AllLoggingEnabledByDefault;");
            writer.Line("s_Enabled = EnabledByDefault;");
            writer.Line("global::System.Array.Copy(s_CategoryEnabledByDefault, s_CategoryEnabled, s_CategoryEnabled.Length);");
            writer.Close();
            writer.Blank();

            writer.Line("#if " + EditorDefine);
            writer.Line("// Play Mode may disable all logging; Edit Mode always gets the Console back.");
            writer.Line($"[{InitializeOnLoadAttribute}]");
            writer.Line("private static void RestoreLoggingOnEditMode()");
            writer.Open();
            writer.Line($"{EditorApplicationType}.playModeStateChanged += state =>");
            writer.Open();
            writer.Line($"if (state == {EnteredEditModeState}) {UnityLogger}.logEnabled = true;");
            writer.Close("};");
            writer.Close();
            writer.Line("#endif");
            writer.Blank();
        }

        private static void WriteLogLevel(GGLogCodeWriter writer, GGLogSettings settings, string categoryType) =>
            WriteMessageLevel(writer, settings, categoryType, GGLogLevel.Log, "Log", "a message");

        private static void WriteWarningLevel(GGLogCodeWriter writer, GGLogSettings settings, string categoryType) =>
            WriteMessageLevel(writer, settings, categoryType, GGLogLevel.Warning, "LogWarning", "a warning");

        private static void WriteErrorLevel(GGLogCodeWriter writer, GGLogSettings settings, string categoryType) =>
            WriteMessageLevel(writer, settings, categoryType, GGLogLevel.Error, "LogError", "an error");

        // Generated method names match the UnityEngine.Debug method they forward to.
        private static void WriteMessageLevel(GGLogCodeWriter writer, GGLogSettings settings, string categoryType,
            GGLogLevel level, string methodName, string what)
        {
            string debugMethod = methodName;
            string color = "Colors." + level;
            string category = categoryType + " category";

            WriteMethod(writer, settings, level, $"Logs {what} to the Console.",
                $"public static void {methodName}({category}, object message)",
                $"{DebugType}.{debugMethod}(Format(category, {color}, message));");

            WriteMethod(writer, settings, level, $"Logs {what} to the Console, pinging <paramref name=\"context\"/> when selected.",
                $"public static void {methodName}({category}, object message, {ObjectType} context)",
                $"{DebugType}.{debugMethod}(Format(category, {color}, message), context);");

            WriteMethod(writer, settings, level, $"Logs {what} built with <see cref=\"string.Format(string, object[])\"/>.",
                $"public static void {methodName}Format({category}, string format, params object[] args)",
                $"{DebugType}.{debugMethod}(Format(category, {color}, string.Format(format, args)));");

            WriteMethod(writer, settings, level, $"Logs {what} built with <see cref=\"string.Format(string, object[])\"/>, pinging <paramref name=\"context\"/> when selected.",
                $"public static void {methodName}Format({category}, {ObjectType} context, string format, params object[] args)",
                $"{DebugType}.{debugMethod}(Format(category, {color}, string.Format(format, args)), context);");
        }

        private static void WriteExceptionLevel(GGLogCodeWriter writer, GGLogSettings settings, string categoryType)
        {
            string category = categoryType + " category";
            string[] body =
            {
                $"string header = exception == null ? {GGLogCSharpSyntax.StringLiteral(NullExceptionText)} : exception.Message;",
                $"{DebugType}.LogError(Format(category, Colors.Exception, header), context);",
                $"if (exception != null) {DebugType}.LogException(exception, context);"
            };

            WriteMethod(writer, settings, GGLogLevel.Exception,
                "Logs a categorized header followed by the exception with its full stack trace.",
                $"public static void LogException({category}, {ExceptionType} exception)",
                $"LogExceptionCore(category, exception, null);");

            WriteMethod(writer, settings, GGLogLevel.Exception,
                "Logs a categorized header followed by the exception, pinging <paramref name=\"context\"/> when selected.",
                $"public static void LogException({category}, {ExceptionType} exception, {ObjectType} context)",
                $"LogExceptionCore(category, exception, context);");

            writer.Line($"[{HideInCallstackAttribute}]");
            writer.Line($"private static void LogExceptionCore({category}, {ExceptionType} exception, {ObjectType} context)");
            writer.Open();
            foreach (string line in body) writer.Line(line);
            writer.Close();
            writer.Blank();
        }

        private static void WriteAssertLevel(GGLogCodeWriter writer, GGLogSettings settings, string categoryType)
        {
            string category = categoryType + " category";
            string failed = GGLogCSharpSyntax.StringLiteral(AssertionFailedText);

            WriteAssertMethod(writer, settings, "Logs an assertion failure if <paramref name=\"condition\"/> is false.",
                $"public static void Assert({category}, bool condition)",
                $"if (!condition) LogAssertCore(category, {failed}, null);");

            WriteAssertMethod(writer, settings, "Logs an assertion failure if <paramref name=\"condition\"/> is false.",
                $"public static void Assert({category}, bool condition, {ObjectType} context)",
                $"if (!condition) LogAssertCore(category, {failed}, context);");

            WriteAssertMethod(writer, settings, "Logs <paramref name=\"message\"/> as an assertion failure if <paramref name=\"condition\"/> is false.",
                $"public static void Assert({category}, bool condition, object message)",
                "if (!condition) LogAssertCore(category, message, null);");

            WriteAssertMethod(writer, settings, "Logs <paramref name=\"message\"/> as an assertion failure if <paramref name=\"condition\"/> is false.",
                $"public static void Assert({category}, bool condition, object message, {ObjectType} context)",
                "if (!condition) LogAssertCore(category, message, context);");

            WriteAssertMethod(writer, settings, "Logs a formatted assertion failure if <paramref name=\"condition\"/> is false.",
                $"public static void AssertFormat({category}, bool condition, string format, params object[] args)",
                "if (!condition) LogAssertCore(category, string.Format(format, args), null);");

            WriteAssertMethod(writer, settings, "Logs a formatted assertion failure if <paramref name=\"condition\"/> is false.",
                $"public static void AssertFormat({category}, bool condition, {ObjectType} context, string format, params object[] args)",
                "if (!condition) LogAssertCore(category, string.Format(format, args), context);");

            WriteAssertMethod(writer, settings, "Logs an assertion message unconditionally.",
                $"public static void LogAssertion({category}, object message)",
                "LogAssertCore(category, message, null);");

            WriteAssertMethod(writer, settings, "Logs an assertion message unconditionally.",
                $"public static void LogAssertion({category}, object message, {ObjectType} context)",
                "LogAssertCore(category, message, context);");

            WriteAssertMethod(writer, settings, "Logs a formatted assertion message unconditionally.",
                $"public static void LogAssertionFormat({category}, string format, params object[] args)",
                "LogAssertCore(category, string.Format(format, args), null);");

            WriteAssertMethod(writer, settings, "Logs a formatted assertion message unconditionally.",
                $"public static void LogAssertionFormat({category}, {ObjectType} context, string format, params object[] args)",
                "LogAssertCore(category, string.Format(format, args), context);");

            writer.Line("// Uses the logger directly: Debug.Assert/LogAssertion are themselves [Conditional(\"UNITY_ASSERTIONS\")].");
            writer.Line($"[{HideInCallstackAttribute}]");
            writer.Line($"private static void LogAssertCore({category}, object message, {ObjectType} context)");
            writer.Open();
            writer.Line($"{DebugType}.unityLogger.Log({LogTypeAssert}, (object)Format(category, Colors.Assert, message), context);");
            writer.Close();
            writer.Blank();
        }

        private static void WriteAssertMethod(GGLogCodeWriter writer, GGLogSettings settings, string summary, string signature,
            string statement) =>
            WriteMethod(writer, settings, GGLogLevel.Assert, summary, signature, statement);

        private static void WriteMethod(GGLogCodeWriter writer, GGLogSettings settings, GGLogLevel level, string summary,
            string signature, string statement)
        {
            writer.Line($"/// <summary>{summary}</summary>");
            writer.Line($"/// <remarks>{GGLogCSharpSyntax.XmlEscape(DescribeInclusion(settings, level))}</remarks>");
            writer.Line($"[{HideInCallstackAttribute}]");
            WriteConditionalAttributes(writer, settings, level);
            writer.Line(signature);
            writer.Open();
            WriteDevelopmentBuildGuard(writer, settings, level);
            writer.Line("if (!IsEnabled(category)) return;");
            writer.Line(statement);
            writer.Close();
            writer.Blank();
        }

        // Compile-time stripping via [Conditional]. Not used when the level follows the Development Build checkbox,
        // because that checkbox is a runtime fact of the build (Debug.isDebugBuild), not a define symbol.
        private static void WriteConditionalAttributes(GGLogCodeWriter writer, IGGLogGrid grid, GGLogLevel level)
        {
            GGLogGridRow row = new GGLogGridRow(level);
            if (grid.IsAlways(row) || grid.IsInDevelopmentBuilds(row)) return;

            List<string> symbols = grid.GetSymbols(row);
            if (symbols.Count == 0) symbols.Add(NeverDefinedSymbol);
            foreach (string symbol in symbols)
            {
                writer.Line($"[{ConditionalAttribute}({GGLogCSharpSyntax.StringLiteral(symbol)})]");
            }
        }

        // Development Build levels return early outside the Editor and development players. Checked symbols, if any,
        // bypass that check when they are defined.
        private static void WriteDevelopmentBuildGuard(GGLogCodeWriter writer, IGGLogGrid grid, GGLogLevel level)
        {
            GGLogGridRow row = new GGLogGridRow(level);
            if (!grid.IsInDevelopmentBuilds(row)) return;

            List<string> symbols = grid.GetSymbols(row);
            if (symbols.Count > 0) writer.Line($"#if !({string.Join(" || ", symbols)})");
            writer.Line($"if (!{DevelopmentBuildCheck}) return;");
            if (symbols.Count > 0) writer.Line("#endif");
        }

        private static void WriteFormatter(GGLogCodeWriter writer, GGLogSettings settings, string categoryType)
        {
            const string richReturn =
                "return \"<b><color=\" + GetColor(category) + \">[\" + GetName(category) + \"]</color></b> <color=\" + messageColor + \">\" + text + \"</color>\";";
            const string plainReturn = "return \"[\" + GetName(category) + \"] \" + text;";

            writer.Line($"private static string Format({categoryType} category, string messageColor, object message)");
            writer.Open();
            writer.Line($"string text = message == null ? {GGLogCSharpSyntax.StringLiteral(NullMessageText)} : message.ToString();");
            if (settings.RichTextInPlayer)
            {
                writer.Line(richReturn);
            }
            else
            {
                writer.Line("#if " + EditorDefine);
                writer.Line(richReturn);
                writer.Line("#else");
                writer.Line(plainReturn);
                writer.Line("#endif");
            }

            writer.Close();
        }

        /// <summary>Generates the assembly definition of the generated code.</summary>
        public static string GenerateAssemblyDefinition(string assemblyName) =>
            "{\n" +
            $"    \"name\": \"{assemblyName}\",\n" +
            "    \"rootNamespace\": \"\",\n" +
            "    \"references\": [],\n" +
            "    \"includePlatforms\": [],\n" +
            "    \"excludePlatforms\": [],\n" +
            "    \"allowUnsafeCode\": false,\n" +
            "    \"overrideReferences\": false,\n" +
            "    \"precompiledReferences\": [],\n" +
            "    \"autoReferenced\": true,\n" +
            "    \"defineConstraints\": [],\n" +
            "    \"versionDefines\": [],\n" +
            "    \"noEngineReferences\": false\n" +
            "}\n";
    }
}
