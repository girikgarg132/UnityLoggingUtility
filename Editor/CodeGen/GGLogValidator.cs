using System.Collections.Generic;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>Errors block code generation; warnings are informational.</summary>
    public sealed class GGLogValidationResult
    {
        /// <summary>Problems that prevent code generation.</summary>
        public List<string> Errors { get; } = new List<string>();

        /// <summary>Problems that don't prevent code generation.</summary>
        public List<string> Warnings { get; } = new List<string>();

        /// <summary>True if <see cref="Errors"/> is not empty.</summary>
        public bool HasErrors => Errors.Count > 0;
    }

    /// <summary>Validates settings before code generation.</summary>
    public static class GGLogValidator
    {
        private static readonly HashSet<string> s_ReservedCategoryNames = new HashSet<string>
        {
            "value__", GGLogCodeGenerator.CategoryEnumName
        };

        /// <summary>Validates <paramref name="settings"/> and returns every error and warning found.</summary>
        public static GGLogValidationResult Validate(GGLogSettings settings)
        {
            GGLogValidationResult result = new GGLogValidationResult();
            ValidateCategories(settings, result);
            ValidateSymbols(settings, result);
            ValidateLevels(settings, result);
            return result;
        }

        private static void ValidateCategories(GGLogSettings settings, GGLogValidationResult result)
        {
            if (settings.Categories.Count == 0)
            {
                result.Errors.Add("Add at least one log category.");
                return;
            }

            HashSet<string> names = new HashSet<string>();
            for (int index = 0; index < settings.Categories.Count; index++)
            {
                GGLogCategoryDefinition category = settings.Categories[index];
                string name = category?.Name.Trim() ?? string.Empty;
                if (name.Length == 0)
                {
                    result.Errors.Add($"Category #{index + 1} has no name.");
                }
                else if (!GGLogCSharpSyntax.IsValidIdentifier(name) || s_ReservedCategoryNames.Contains(name))
                {
                    result.Errors.Add($"Category '{name}' is not a valid C# identifier.");
                }
                else if (!names.Add(name))
                {
                    result.Errors.Add($"Category '{name}' is defined more than once.");
                }
            }
        }

        private static void ValidateSymbols(GGLogSettings settings, GGLogValidationResult result)
        {
            HashSet<string> symbols = new HashSet<string>();
            foreach (GGLogStrippingColumn column in settings.SymbolColumns)
            {
                string symbol = column?.Symbol.Trim() ?? string.Empty;
                if (!GGLogCSharpSyntax.IsValidDefineSymbol(symbol))
                {
                    result.Errors.Add($"'{symbol}' is not a valid scripting define symbol.");
                }
                else if (!symbols.Add(symbol))
                {
                    result.Errors.Add($"Define symbol '{symbol}' has more than one column.");
                }
            }
        }

        private static void ValidateLevels(GGLogSettings settings, GGLogValidationResult result)
        {
            foreach (GGLogLevel level in GGLogLevels.All)
            {
                if (settings.IsAlwaysStripped(level))
                {
                    result.Warnings.Add($"{level} calls are stripped everywhere, including the Editor ({GGLogLevels.GetMethodSummary(level)}).");
                }
            }
        }
    }
}
