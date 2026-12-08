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
            ValidateSymbols(settings, string.Empty, result);
            ValidateLevels(settings, string.Empty, result);
            return result;
        }

        /// <summary>
        /// Returns why <paramref name="name"/> can't be the name of the category at <paramref name="index"/>, or null if
        /// it can. Used by the editor before a typed name is stored, so invalid names never reach the settings asset.
        /// </summary>
        public static string GetCategoryNameError(GGLogSettings settings, int index, string name)
        {
            string trimmed = (name ?? string.Empty).Trim();
            if (trimmed.Length == 0) return "A category needs a name.";

            if (!GGLogCSharpSyntax.IsValidIdentifier(trimmed) || s_ReservedCategoryNames.Contains(trimmed))
            {
                string suggestion = GGLogCSharpSyntax.ToPascalIdentifier(trimmed);
                string hint = suggestion != trimmed && GGLogCSharpSyntax.IsValidIdentifier(suggestion) &&
                              !s_ReservedCategoryNames.Contains(suggestion)
                    ? $" Try '{suggestion}'."
                    : string.Empty;
                return $"'{trimmed}' is not a valid C# identifier: use only letters, digits, and underscores, don't start " +
                       $"with a digit, and don't use a C# keyword.{hint}";
            }

            for (int other = 0; other < settings.Categories.Count; other++)
            {
                if (other != index && settings.Categories[other]?.Name.Trim() == trimmed)
                {
                    return $"A category named '{trimmed}' already exists.";
                }
            }

            return null;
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

        private static void ValidateSymbols(IGGLogGrid grid, string scope, GGLogValidationResult result)
        {
            HashSet<string> symbols = new HashSet<string>();
            foreach (GGLogStrippingColumn column in grid.SymbolColumns)
            {
                string symbol = column?.Symbol.Trim() ?? string.Empty;
                if (!GGLogCSharpSyntax.IsValidDefineSymbol(symbol))
                {
                    result.Errors.Add($"{scope}'{symbol}' is not a valid scripting define symbol.");
                }
                else if (!symbols.Add(symbol))
                {
                    result.Errors.Add($"{scope}Define symbol '{symbol}' has more than one column.");
                }
            }
        }

        private static void ValidateLevels(IGGLogGrid grid, string scope, GGLogValidationResult result)
        {
            foreach (GGLogLevel level in GGLogLevels.All)
            {
                if (grid.IsNever(new GGLogGridRow(level)))
                {
                    result.Warnings.Add($"{scope}{level} calls are stripped everywhere, including the Editor ({GGLogLevels.GetMethodSummary(level)}).");
                }
            }
        }
    }
}
