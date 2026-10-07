using UnityEditor;
using UnityEngine;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>Outcome of a generation request.</summary>
    public enum GGLogGenerationStatus
    {
        /// <summary>The generated files already matched the settings.</summary>
        UpToDate,

        /// <summary>At least one generated file was written.</summary>
        Generated,

        /// <summary>The settings have validation errors; nothing was written.</summary>
        InvalidSettings,

        /// <summary>The settings asset doesn't exist yet (it is still being imported).</summary>
        MissingSettings
    }

    /// <summary>Entry points for generating <c>GGLog</c> and <c>GGLogCategory</c> from the settings asset.</summary>
    public static class GGLogGenerator
    {
        private const string MenuRoot = "Tools/Logging Utility/";
        private const int RegenerateMenuPriority = 20;

        private static bool s_IsScheduled;

        /// <summary>Saves the settings if needed, then generates code. Use from menus, buttons, and build scripts.</summary>
        public static GGLogGenerationStatus Generate()
        {
            GGLogSettings settings = GGLogSettingsLocator.GetOrCreate();
            if (settings == null) return GGLogGenerationStatus.MissingSettings;

            AssetDatabase.SaveAssetIfDirty(settings);
            return GenerateFrom(settings, true);
        }

        /// <summary>Command-line entry point: <c>-executeMethod GirikGarg.LoggingUtility.Editor.GGLogGenerator.GenerateFromCommandLine</c>.</summary>
        public static void GenerateFromCommandLine() => Generate();

        /// <summary>
        /// Generates code on the next editor update, once importing and compiling have finished and the Editor is not in
        /// Play Mode. Settings with unsaved changes are skipped so the generated code always matches the saved asset.
        /// </summary>
        public static void ScheduleGeneration()
        {
            if (s_IsScheduled) return;
            s_IsScheduled = true;
            EditorApplication.delayCall += RunScheduledGeneration;
        }

        [MenuItem(MenuRoot + "Regenerate Code", false, RegenerateMenuPriority)]
        private static void RegenerateFromMenu()
        {
            GGLogGenerationStatus status = Generate();
            if (status == GGLogGenerationStatus.UpToDate)
            {
                Debug.Log($"{GGLogSettingsLocator.LogPrefix}Generated code is already up to date.");
            }
        }

        private static void RunScheduledGeneration()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += RunScheduledGeneration;
                return;
            }

            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
                EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
                return;
            }

            s_IsScheduled = false;
            GGLogSettings settings = GGLogSettingsLocator.GetOrCreate();
            if (settings == null || EditorUtility.IsDirty(settings)) return;

            GenerateFrom(settings, false);
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.EnteredEditMode) return;

            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            EditorApplication.delayCall += RunScheduledGeneration;
        }

        private static GGLogGenerationStatus GenerateFrom(GGLogSettings settings, bool isExplicit)
        {
            string settingsPath = AssetDatabase.GetAssetPath(settings);
            GGLogValidationResult validation = GGLogValidator.Validate(settings);
            if (validation.HasErrors)
            {
                Debug.LogWarning($"{GGLogSettingsLocator.LogPrefix}Code was not generated. Fix these settings errors in Tools > Logging Utility:\n- " +
                                 string.Join("\n- ", validation.Errors), settings);
                return GGLogGenerationStatus.InvalidSettings;
            }

            bool changed = GGLogGeneratedCode.Write(settings, settingsPath, out bool codeCreated);
            if (!changed) return GGLogGenerationStatus.UpToDate;

            AssetDatabase.Refresh();

            if (isExplicit || codeCreated)
            {
                Debug.Log($"{GGLogSettingsLocator.LogPrefix}Generated {GGLogCodeGenerator.LogClassName} and {GGLogCodeGenerator.CategoryEnumName} in '{GGLogGeneratedCode.RootPath}'.");
            }

            return GGLogGenerationStatus.Generated;
        }
    }
}
