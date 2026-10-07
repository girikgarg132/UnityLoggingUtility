using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Profile;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>
    /// Collects every scripting define symbol configured in the project: Player Settings of all build targets,
    /// Build Profile assets, and the <c>Assets/csc.rsp</c> compiler response file.
    /// </summary>
    public static class GGLogDefineSymbolCollector
    {
        private const string CompilerResponseFilePath = "Assets/csc.rsp";
        private const string BuildProfileFilter = "t:" + nameof(BuildProfile);

        private static readonly string[] s_DefinePrefixes = { "-define:", "/define:", "-d:", "/d:" };
        private static readonly char[] s_SymbolSeparators = { ';', ',', ' ' };

        /// <summary>Returns every symbol configured in the project, sorted.</summary>
        public static List<string> Collect()
        {
            SortedSet<string> symbols = new SortedSet<string>(StringComparer.Ordinal);
            AddPlayerSettingsSymbols(symbols);
            AddBuildProfileSymbols(symbols);
            AddResponseFileSymbols(symbols);
            return new List<string>(symbols);
        }

        private static void AddPlayerSettingsSymbols(SortedSet<string> symbols)
        {
            foreach (BuildTargetGroup group in Enum.GetValues(typeof(BuildTargetGroup)))
            {
                if (group == BuildTargetGroup.Unknown || IsObsolete(group)) continue;

                try
                {
                    AddSymbols(symbols, PlayerSettings.GetScriptingDefineSymbols(NamedBuildTarget.FromBuildTargetGroup(group)));
                }
                catch (ArgumentException)
                {
                    // Groups without a named build target (no module installed or not supported) have no symbols.
                }
            }

            AddSymbols(symbols, PlayerSettings.GetScriptingDefineSymbols(NamedBuildTarget.Server));
        }

        private static void AddBuildProfileSymbols(SortedSet<string> symbols)
        {
            foreach (string guid in AssetDatabase.FindAssets(BuildProfileFilter))
            {
                BuildProfile profile = AssetDatabase.LoadAssetAtPath<BuildProfile>(AssetDatabase.GUIDToAssetPath(guid));
                if (profile == null || profile.scriptingDefines == null) continue;

                foreach (string symbol in profile.scriptingDefines) AddSymbols(symbols, symbol);
            }
        }

        private static void AddResponseFileSymbols(SortedSet<string> symbols)
        {
            if (!File.Exists(CompilerResponseFilePath)) return;

            foreach (string rawLine in File.ReadAllLines(CompilerResponseFilePath))
            {
                string line = rawLine.Trim();
                foreach (string prefix in s_DefinePrefixes)
                {
                    if (!line.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;

                    AddSymbols(symbols, line.Substring(prefix.Length));
                    break;
                }
            }
        }

        private static void AddSymbols(SortedSet<string> symbols, string symbolList)
        {
            if (string.IsNullOrEmpty(symbolList)) return;

            foreach (string part in symbolList.Split(s_SymbolSeparators, StringSplitOptions.RemoveEmptyEntries))
            {
                string symbol = part.Trim();
                if (GGLogCSharpSyntax.IsValidDefineSymbol(symbol)) symbols.Add(symbol);
            }
        }

        private static bool IsObsolete(BuildTargetGroup group) =>
            typeof(BuildTargetGroup).GetField(group.ToString())?.IsDefined(typeof(ObsoleteAttribute), false) ?? true;
    }
}
