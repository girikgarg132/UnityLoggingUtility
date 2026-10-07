using System.Collections.Generic;
using UnityEditor;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>Shows the same settings GUI under <b>Edit &gt; Project Settings &gt; Logging Utility</b>.</summary>
    internal static class GGLogSettingsProvider
    {
        /// <summary>Path of the Project Settings page.</summary>
        public const string SettingsPath = "Project/Logging Utility";

        private const string Label = "Logging Utility";

        private static GGLogSettingsGUI s_GUI;

        [SettingsProvider]
        private static SettingsProvider CreateProvider()
        {
            return new SettingsProvider(SettingsPath, SettingsScope.Project)
            {
                label = Label,
                guiHandler = Draw,
                activateHandler = (searchContext, rootElement) => s_GUI?.RefreshStatus(),
                keywords = new HashSet<string>
                {
                    "log", "logging", "debug", "category", "color", "define", "symbol", "strip", "GGLog", "Girik"
                }
            };
        }

        private static void Draw(string searchContext)
        {
            GGLogSettings settings = GGLogSettingsLocator.GetOrCreate();
            if (settings == null)
            {
                EditorGUILayout.HelpBox("The settings asset is still being imported.", MessageType.Info);
                return;
            }

            if (s_GUI == null || s_GUI.Settings != settings)
            {
                s_GUI = new GGLogSettingsGUI(settings, SettingsService.RepaintAllSettingsWindow);
            }

            s_GUI.DrawToolbar();
            s_GUI.DrawBody();
        }
    }
}
