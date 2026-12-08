using NUnit.Framework;
using UnityEngine;

namespace GirikGarg.LoggingUtility.Editor.Tests
{
    internal sealed class GGLogCodeGenerationTests
    {
        private const string SettingsPath = GGLogSettingsLocator.DefaultAssetPath;
        private const string CustomSymbol = "ENABLE_VERBOSE_LOGS";

        private GGLogSettings m_Settings;

        [SetUp]
        public void SetUp() => m_Settings = ScriptableObject.CreateInstance<GGLogSettings>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(m_Settings);

        [Test]
        public void DefaultSettings_AreValid()
        {
            Assert.That(GGLogValidator.Validate(m_Settings).HasErrors, Is.False);
        }

        [Test]
        public void CategoryEnum_ContainsCategoriesInOrder()
        {
            m_Settings.Categories.Add(new GGLogCategoryDefinition("Audio"));
            string code = GGLogCodeGenerator.GenerateCategoryEnum(m_Settings, SettingsPath);

            StringAssert.Contains("public enum GGLogCategory", code);
            StringAssert.Contains("General = 0,", code);
            StringAssert.Contains("Audio = 1,", code);
        }

        [Test]
        public void AlwaysLevel_HasNoConditionalAttribute()
        {
            m_Settings.AlwaysColumn.SetChecked(GGLogLevel.Error, true);
            string code = GGLogCodeGenerator.GenerateLogClass(m_Settings, SettingsPath);
            string errorMethod = GetMethodPreamble(code, "public static void LogError(");

            StringAssert.DoesNotContain("Conditional", errorMethod);
        }

        [Test]
        public void SymbolColumns_BecomeConditionalAttributes()
        {
            m_Settings.AlwaysColumn.SetChecked(GGLogLevel.Log, false);
            m_Settings.DevelopmentBuildColumn.SetChecked(GGLogLevel.Log, false);
            GGLogStrippingColumn column = new GGLogStrippingColumn(CustomSymbol);
            column.SetChecked(GGLogLevel.Log, true);
            m_Settings.SymbolColumns.Add(column);

            string logMethod = GetMethodPreamble(GGLogCodeGenerator.GenerateLogClass(m_Settings, SettingsPath), "public static void Log(");

            StringAssert.Contains($"Conditional(\"{CustomSymbol}\")", logMethod);
            StringAssert.DoesNotContain("UNITY_EDITOR", logMethod);
        }

        [Test]
        public void DevelopmentBuildLevel_ChecksTheBuildCheckboxAtRuntime()
        {
            m_Settings.AlwaysColumn.SetChecked(GGLogLevel.Log, false);
            m_Settings.DevelopmentBuildColumn.SetChecked(GGLogLevel.Log, true);
            string code = GGLogCodeGenerator.GenerateLogClass(m_Settings, SettingsPath);

            StringAssert.DoesNotContain("Conditional", GetMethodPreamble(code, "public static void Log("));
            StringAssert.Contains("if (!global::UnityEngine.Debug.isDebugBuild) return;", GetMethodBody(code, "public static void Log("));
            StringAssert.DoesNotContain("DEVELOPMENT_BUILD", code);
        }

        [Test]
        public void DevelopmentBuildLevel_WithSymbol_BypassesTheRuntimeCheckWhenDefined()
        {
            m_Settings.AlwaysColumn.SetChecked(GGLogLevel.Log, false);
            m_Settings.DevelopmentBuildColumn.SetChecked(GGLogLevel.Log, true);
            GGLogStrippingColumn column = new GGLogStrippingColumn(CustomSymbol);
            column.SetChecked(GGLogLevel.Log, true);
            m_Settings.SymbolColumns.Add(column);

            string body = GetMethodBody(GGLogCodeGenerator.GenerateLogClass(m_Settings, SettingsPath), "public static void Log(");

            StringAssert.Contains($"#if !({CustomSymbol})", body);
        }

        [Test]
        public void AllLoggingSwitch_DrivesUnityLogger()
        {
            m_Settings.AlwaysColumn.SetChecked(GGLogSwitch.AllLogging, false);
            string code = GGLogCodeGenerator.GenerateLogClass(m_Settings, SettingsPath);

            StringAssert.Contains("private const bool AllLoggingEnabledByDefault = false;", code);
            StringAssert.Contains("global::UnityEngine.Debug.unityLogger.logEnabled = value;", code);
            StringAssert.Contains("AllLoggingEnabled = AllLoggingEnabledByDefault;", code);
        }

        [Test]
        public void SwitchRow_FollowsDevelopmentBuildAndSymbols()
        {
            m_Settings.AlwaysColumn.SetChecked(GGLogSwitch.GGLogEnabled, false);
            m_Settings.DevelopmentBuildColumn.SetChecked(GGLogSwitch.GGLogEnabled, true);
            GGLogStrippingColumn column = new GGLogStrippingColumn(CustomSymbol);
            column.SetChecked(GGLogSwitch.GGLogEnabled, true);
            m_Settings.SymbolColumns.Add(column);

            string code = GGLogCodeGenerator.GenerateLogClass(m_Settings, SettingsPath);

            StringAssert.Contains($"#if {CustomSymbol}\nprivate const bool EnabledByDefault = true;\n#else", code.Replace("        private", "private"));
            StringAssert.Contains("private static bool EnabledByDefault => global::UnityEngine.Debug.isDebugBuild;", code);
        }

        [TestCase("Has Space", "HasSpace")]
        [TestCase("my audio", "MyAudio")]
        public void CategoryNameError_SuggestsAnIdentifier(string name, string suggestion)
        {
            string error = GGLogValidator.GetCategoryNameError(m_Settings, 1, name);
            Assert.That(error, Is.Not.Null);
            StringAssert.Contains(suggestion, error);
        }

        [Test]
        public void CategoryNameError_AcceptsValidUniqueNames()
        {
            Assert.That(GGLogValidator.GetCategoryNameError(m_Settings, 1, "Audio"), Is.Null);
            Assert.That(GGLogValidator.GetCategoryNameError(m_Settings, 1, GGLogSettings.DefaultCategoryName), Is.Not.Null);
        }

        [Test]
        public void UncheckedLevel_IsAlwaysStripped()
        {
            m_Settings.AlwaysColumn.SetChecked(GGLogLevel.Warning, false);
            m_Settings.DevelopmentBuildColumn.SetChecked(GGLogLevel.Warning, false);

            string warningMethod = GetMethodPreamble(GGLogCodeGenerator.GenerateLogClass(m_Settings, SettingsPath), "public static void LogWarning(");

            StringAssert.Contains(GGLogCodeGenerator.NeverDefinedSymbol, warningMethod);
            Assert.That(GGLogValidator.Validate(m_Settings).Warnings, Is.Not.Empty);
        }

        [Test]
        public void Generation_IsDeterministic()
        {
            string first = GGLogCodeGenerator.GenerateLogClass(m_Settings, SettingsPath);
            string second = GGLogCodeGenerator.GenerateLogClass(m_Settings, SettingsPath);

            Assert.That(second, Is.EqualTo(first));
            StringAssert.DoesNotContain("\r", first);
        }

        [TestCase("1Invalid")]
        [TestCase("class")]
        [TestCase("Has Space")]
        [TestCase("GGLogCategory")]
        public void InvalidCategoryName_IsAnError(string name)
        {
            m_Settings.Categories.Add(new GGLogCategoryDefinition(name));
            Assert.That(GGLogValidator.Validate(m_Settings).HasErrors, Is.True);
        }

        [Test]
        public void DuplicateCategoryName_IsAnError()
        {
            m_Settings.Categories.Add(new GGLogCategoryDefinition(GGLogSettings.DefaultCategoryName));
            Assert.That(GGLogValidator.Validate(m_Settings).HasErrors, Is.True);
        }

        [Test]
        public void GeneratedCode_UsesFixedNamespace()
        {
            string code = GGLogCodeGenerator.GenerateLogClass(m_Settings, SettingsPath);

            StringAssert.Contains("namespace " + GGLogCodeGenerator.GeneratedNamespace, code);
            StringAssert.Contains($"global::{GGLogCodeGenerator.GeneratedNamespace}.GGLogCategory category", code);
        }

        [Test]
        public void ColorsAreWrittenAsHex()
        {
            m_Settings.TagColor = Color.red;
            StringAssert.Contains("Tag = \"#FF0000\"", GGLogCodeGenerator.GenerateLogClass(m_Settings, SettingsPath));
        }

        private static string GetMethodPreamble(string code, string signatureStart)
        {
            int signatureIndex = code.IndexOf(signatureStart, System.StringComparison.Ordinal);
            Assert.That(signatureIndex, Is.GreaterThanOrEqualTo(0), $"'{signatureStart}' was not generated.");

            int summaryIndex = code.LastIndexOf("/// <summary>", signatureIndex, System.StringComparison.Ordinal);
            return code.Substring(summaryIndex, signatureIndex - summaryIndex);
        }

        private static string GetMethodBody(string code, string signatureStart)
        {
            const string MethodEnd = "\n        }\n";

            int signatureIndex = code.IndexOf(signatureStart, System.StringComparison.Ordinal);
            Assert.That(signatureIndex, Is.GreaterThanOrEqualTo(0), $"'{signatureStart}' was not generated.");

            int endIndex = code.IndexOf(MethodEnd, signatureIndex, System.StringComparison.Ordinal);
            return code.Substring(signatureIndex, endIndex - signatureIndex);
        }
    }
}
