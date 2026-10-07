using System.Collections.Generic;
using System.IO;
using System.Text;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>
    /// Writes the generated code into the project's <c>Assets</c> folder, so it is committed and shared through version
    /// control like any other script. The files are rebuilt from the settings asset at any time.
    /// </summary>
    public static class GGLogGeneratedCode
    {
        /// <summary>Project-relative folder of the generated code.</summary>
        public const string RootPath = GGLogSettingsLocator.RootFolder + "/Generated";

        /// <summary>Name of the generated assembly. Reference it from your own assembly definitions.</summary>
        public const string AssemblyName = "GirikGarg.LoggingUtility.Generated";

        /// <summary>Project-relative path of the generated assembly definition.</summary>
        public const string AssemblyDefinitionPath = RootPath + "/" + AssemblyName + ".asmdef";

        /// <summary>Project-relative path of the generated <c>GGLog.cs</c>.</summary>
        public const string LogClassPath = RootPath + "/" + GGLogCodeGenerator.LogClassName + ".cs";

        /// <summary>Project-relative path of the generated <c>GGLogCategory.cs</c>.</summary>
        public const string CategoryEnumPath = RootPath + "/" + GGLogCodeGenerator.CategoryEnumName + ".cs";

        /// <summary>UTF-8 without BOM, used for every generated file.</summary>
        public static readonly Encoding FileEncoding = new UTF8Encoding(false);

        private const string MetaExtension = ".meta";

        // Fixed GUIDs keep references stable across machines even if the files are regenerated locally.
        private const string AssemblyDefinitionGuid = "a3f1c2d4e5b64a7f8c9d0e1f2a3b4c5d";
        private const string LogClassGuid = "b7e2d9c1f4a34e6b9d8c7f6e5a4b3c2d";
        private const string CategoryEnumGuid = "c5d4e3f2a1b04c9d8e7f6a5b4c3d2e1f";

        private const string AssemblyDefinitionMetaTemplate =
            "fileFormatVersion: 2\n" +
            "guid: {0}\n" +
            "AssemblyDefinitionImporter:\n" +
            "  externalObjects: {{}}\n" +
            "  userData: \n" +
            "  assetBundleName: \n" +
            "  assetBundleVariant: \n";

        private const string ScriptMetaTemplate =
            "fileFormatVersion: 2\n" +
            "guid: {0}\n" +
            "MonoImporter:\n" +
            "  externalObjects: {{}}\n" +
            "  serializedVersion: 2\n" +
            "  defaultReferences: []\n" +
            "  executionOrder: 0\n" +
            "  icon: {{instanceID: 0}}\n" +
            "  userData: \n" +
            "  assetBundleName: \n" +
            "  assetBundleVariant: \n";

        /// <summary>One generated file and the meta file that pins its GUID.</summary>
        public readonly struct GeneratedFile
        {
            /// <summary>Project-relative path.</summary>
            public readonly string Path;

            /// <summary>Full file content.</summary>
            public readonly string Content;

            /// <summary>Meta file content written when no meta exists yet, or null to let Unity create it.</summary>
            public readonly string MetaContent;

            /// <summary>Creates a generated file description.</summary>
            public GeneratedFile(string path, string content, string metaContent)
            {
                Path = path;
                Content = content;
                MetaContent = metaContent;
            }
        }

        /// <summary>Builds every generated file. Settings must be valid.</summary>
        public static List<GeneratedFile> BuildFiles(GGLogSettings settings, string settingsPath)
        {
            return new List<GeneratedFile>
            {
                new GeneratedFile(AssemblyDefinitionPath, GGLogCodeGenerator.GenerateAssemblyDefinition(AssemblyName),
                    string.Format(AssemblyDefinitionMetaTemplate, AssemblyDefinitionGuid)),
                new GeneratedFile(CategoryEnumPath, GGLogCodeGenerator.GenerateCategoryEnum(settings, settingsPath),
                    string.Format(ScriptMetaTemplate, CategoryEnumGuid)),
                new GeneratedFile(LogClassPath, GGLogCodeGenerator.GenerateLogClass(settings, settingsPath),
                    string.Format(ScriptMetaTemplate, LogClassGuid))
            };
        }

        /// <summary>Returns true if the generated <c>GGLog.cs</c> exists.</summary>
        public static bool Exists() => File.Exists(LogClassPath);

        /// <summary>Returns true if every file on disk matches what <paramref name="settings"/> would generate.</summary>
        public static bool IsUpToDate(GGLogSettings settings, string settingsPath)
        {
            foreach (GeneratedFile file in BuildFiles(settings, settingsPath))
            {
                if (!File.Exists(file.Path) || File.ReadAllText(file.Path, FileEncoding) != file.Content) return false;
            }

            return true;
        }

        /// <summary>
        /// Writes files whose content changed. Returns true if anything on disk changed.
        /// <paramref name="codeCreated"/> is true when the generated code did not exist before.
        /// </summary>
        public static bool Write(GGLogSettings settings, string settingsPath, out bool codeCreated)
        {
            codeCreated = !Exists();
            bool changed = false;

            foreach (GeneratedFile file in BuildFiles(settings, settingsPath))
            {
                changed |= WriteFile(file);
            }

            return changed;
        }

        private static bool WriteFile(GeneratedFile file)
        {
            string directory = Path.GetDirectoryName(file.Path);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

            bool changed = false;
            string metaPath = file.Path + MetaExtension;
            if (file.MetaContent != null && !File.Exists(metaPath))
            {
                // Written before the asset so Unity never assigns a random GUID.
                File.WriteAllText(metaPath, file.MetaContent, FileEncoding);
                changed = true;
            }

            if (File.Exists(file.Path) && File.ReadAllText(file.Path, FileEncoding) == file.Content) return changed;

            File.WriteAllText(file.Path, file.Content, FileEncoding);
            return true;
        }
    }
}
