using System.Collections.Generic;
using UnityEditor;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>
    /// Runs after every import and domain reload: creates the settings asset when missing, removes duplicates, and keeps
    /// the generated code in sync with the saved settings (for example after a version-control pull or a fresh clone).
    /// </summary>
    internal sealed class GGLogSettingsPostprocessor : AssetPostprocessor
    {
        private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets,
            string[] movedFromAssetPaths, bool didDomainReload)
        {
            HashSet<string> importedSettings = null;
            foreach (string path in importedAssets)
            {
                if (!GGLogSettingsLocator.IsSettingsPath(path)) continue;
                importedSettings ??= new HashSet<string>();
                importedSettings.Add(path);
            }

            bool settingsMoved = false;
            foreach (string path in movedAssets)
            {
                settingsMoved |= GGLogSettingsLocator.IsSettingsPath(path);
            }

            if (importedSettings != null)
            {
                EditorApplication.delayCall += () => GGLogSettingsLocator.RemoveDuplicates(importedSettings);
            }

            if (didDomainReload || importedSettings != null || settingsMoved)
            {
                GGLogGenerator.ScheduleGeneration();
            }
        }
    }
}
