using System.Collections.Generic;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>A stripping grid: conditions (columns) and the switches and levels (rows) they turn on.</summary>
    public interface IGGLogGrid
    {
        /// <summary>Column that keeps a row on in every build.</summary>
        GGLogStrippingColumn AlwaysColumn { get; }

        /// <summary>Column that follows the "Development Build" checkbox (<c>Debug.isDebugBuild</c>, always true in the Editor).</summary>
        GGLogStrippingColumn DevelopmentBuildColumn { get; }

        /// <summary>User-added scripting define symbol columns.</summary>
        List<GGLogStrippingColumn> SymbolColumns { get; }
    }

    /// <summary>Queries shared by every <see cref="IGGLogGrid"/>.</summary>
    public static class GGLogGrid
    {
        /// <summary>Returns true if <paramref name="row"/> is on in every build.</summary>
        public static bool IsAlways(this IGGLogGrid grid, GGLogGridRow row) => grid.AlwaysColumn.IsChecked(row);

        /// <summary>
        /// Returns true if <paramref name="row"/> is on in development builds and the Editor. False when the row is
        /// always on (<see cref="IsAlways"/>).
        /// </summary>
        public static bool IsInDevelopmentBuilds(this IGGLogGrid grid, GGLogGridRow row) =>
            !grid.IsAlways(row) && grid.DevelopmentBuildColumn.IsChecked(row);

        /// <summary>
        /// Symbols whose definition turns <paramref name="row"/> on, in column order. Empty when the row is always on
        /// or has no checked symbol.
        /// </summary>
        public static List<string> GetSymbols(this IGGLogGrid grid, GGLogGridRow row)
        {
            List<string> symbols = new List<string>();
            if (grid.IsAlways(row)) return symbols;

            foreach (GGLogStrippingColumn column in grid.SymbolColumns)
            {
                string symbol = column.Symbol.Trim();
                if (column.IsChecked(row) && symbol.Length > 0 && !symbols.Contains(symbol)) symbols.Add(symbol);
            }

            return symbols;
        }

        /// <summary>Returns true if nothing is checked for <paramref name="row"/>.</summary>
        public static bool IsNever(this IGGLogGrid grid, GGLogGridRow row) =>
            !grid.IsAlways(row) && !grid.IsInDevelopmentBuilds(row) && grid.GetSymbols(row).Count == 0;

        /// <summary>Returns true if a column for <paramref name="symbol"/> exists.</summary>
        public static bool HasSymbolColumn(this IGGLogGrid grid, string symbol)
        {
            foreach (GGLogStrippingColumn column in grid.SymbolColumns)
            {
                if (column.Symbol.Trim() == symbol) return true;
            }

            return false;
        }

        /// <summary>Human-readable description of when <paramref name="row"/> is on.</summary>
        public static string Describe(this IGGLogGrid grid, GGLogGridRow row)
        {
            List<string> symbols = grid.GetSymbols(row);
            string symbolList = string.Join(" or ", symbols);

            if (row.IsSwitch)
            {
                if (grid.IsAlways(row)) return "On by default.";
                if (grid.IsInDevelopmentBuilds(row))
                {
                    return symbols.Count == 0
                        ? "On by default in the Editor and Development Builds."
                        : $"On by default in the Editor, Development Builds, or when {symbolList} is defined.";
                }

                return symbols.Count == 0 ? "Off by default." : $"On by default only when {symbolList} is defined.";
            }

            if (grid.IsAlways(row)) return "Always compiled in.";
            if (grid.IsInDevelopmentBuilds(row))
            {
                return symbols.Count == 0
                    ? "Logs in the Editor and Development Builds."
                    : $"Logs in the Editor, Development Builds, or when {symbolList} is defined.";
            }

            if (symbols.Count == 0) return "Always removed by the compiler.";
            return $"Compiled in only when {symbolList} is defined.";
        }
    }
}
