using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>
    /// Finds, creates, and guards the single <see cref="GGLogSettings"/> asset of the project. The asset may be moved
    /// anywhere under <c>Assets</c>; duplicates are deleted automatically.
    /// </summary>
    public static class GGLogSettingsLocator
    {
        /// <summary>Project folder that holds everything the tool writes: the settings asset and the generated code.</summary>
        public const string RootFolder = AssetsFolder + "/Plugins/LoggingUtility";

        /// <summary>Folder the settings asset is created in.</summary>
        public const string DefaultFolder = RootFolder;

        /// <summary>Path the settings asset is created at.</summary>
        public const string DefaultAssetPath = DefaultFolder + "/" + nameof(GGLogSettings) + AssetExtension;

        /// <summary>Prefix of every Console message written by the tooling.</summary>
        public const string LogPrefix = "[Logging Utility] ";

        private const string AssetsFolder = "Assets";
        private const char FolderSeparator = '/';
        private const string AssetExtension = ".asset";
        private const string SearchFilter = "t:" + nameof(GGLogSettings);

        private static readonly string[] s_SearchFolders = { AssetsFolder };
        private static GGLogSettings s_Cached;

        /// <summary>Returns the settings asset, or null if it doesn't exist.</summary>
        public static GGLogSettings Find()
        {
            if (s_Cached != null) return s_Cached;

            List<string> paths = FindAllPaths();
            s_Cached = paths.Count == 0 ? null : AssetDatabase.LoadAssetAtPath<GGLogSettings>(paths[0]);
            return s_Cached;
        }

        /// <summary>
        /// Returns the settings asset, creating it at <see cref="DefaultAssetPath"/> if none exists.
        /// Returns null only while an existing file is still waiting to be imported.
        /// </summary>
        public static GGLogSettings GetOrCreate()
        {
            GGLogSettings settings = Find();
            if (settings != null) return settings;
            if (File.Exists(DefaultAssetPath)) return null;

            EnsureFolder(DefaultFolder);

            settings = ScriptableObject.CreateInstance<GGLogSettings>();
            AssetDatabase.CreateAsset(settings, DefaultAssetPath);
            AssetDatabase.SaveAssetIfDirty(settings);
            Debug.Log($"{LogPrefix}Created the project settings asset at '{DefaultAssetPath}'. Commit it to version control.", settings);

            s_Cached = settings;
            return settings;
        }

        /// <summary>Creates <paramref name="folderPath"/> and any missing parent folders through the AssetDatabase.</summary>
        public static void EnsureFolder(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath)) return;

            int separatorIndex = folderPath.LastIndexOf(FolderSeparator);
            string parent = folderPath.Substring(0, separatorIndex);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folderPath.Substring(separatorIndex + 1));
        }

        /// <summary>Paths of every settings asset under <c>Assets</c>, with the default path first.</summary>
        public static List<string> FindAllPaths()
        {
            List<string> paths = new List<string>();
            foreach (string guid in AssetDatabase.FindAssets(SearchFilter, s_SearchFolders))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!paths.Contains(path)) paths.Add(path);
            }

            paths.Sort((left, right) =>
            {
                bool leftIsDefault = left == DefaultAssetPath;
                bool rightIsDefault = right == DefaultAssetPath;
                if (leftIsDefault != rightIsDefault) return leftIsDefault ? -1 : 1;
                return string.CompareOrdinal(left, right);
            });
            return paths;
        }

        /// <summary>Returns true if <paramref name="assetPath"/> is a settings asset.</summary>
        public static bool IsSettingsPath(string assetPath) =>
            !string.IsNullOrEmpty(assetPath) &&
            assetPath.EndsWith(AssetExtension, StringComparison.OrdinalIgnoreCase) &&
            AssetDatabase.GetMainAssetTypeAtPath(assetPath) == typeof(GGLogSettings);

        /// <summary>
        /// Deletes extra settings assets. The asset that existed before <paramref name="recentlyImported"/> is kept,
        /// so duplicating or pasting the asset never replaces the original.
        /// </summary>
        public static void RemoveDuplicates(ICollection<string> recentlyImported)
        {
            List<string> paths = FindAllPaths();
            if (paths.Count <= 1) return;

            string keptPath = paths.Find(path => !recentlyImported.Contains(path)) ?? paths[0];
            foreach (string path in paths)
            {
                if (path == keptPath) continue;

                Debug.LogWarning($"{LogPrefix}Only one settings asset is allowed per project. Deleted duplicate '{path}'; '{keptPath}' is used.");
                AssetDatabase.DeleteAsset(path);
            }

            s_Cached = AssetDatabase.LoadAssetAtPath<GGLogSettings>(keptPath);
        }
    }
}
