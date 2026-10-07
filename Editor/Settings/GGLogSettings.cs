using System.Collections.Generic;
using UnityEngine;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>
    /// The single, version-controlled source of truth for the generated <c>GGLog</c> and <c>GGLogCategory</c> scripts.
    /// The asset is created automatically (see <see cref="GGLogSettingsLocator"/>); there is intentionally no Create menu.
    /// </summary>
    [ExcludeFromPreset]
    public sealed class GGLogSettings : ScriptableObject
    {
        /// <summary>Category created for new settings, so the generated enum is never empty.</summary>
        public const string DefaultCategoryName = "General";

        /// <summary>Serialized field name of <see cref="AllLoggingEnabledByDefault"/>, for <c>SerializedProperty</c> access.</summary>
        public const string AllLoggingEnabledByDefaultField = nameof(m_AllLoggingEnabledByDefault);
        /// <summary>Serialized field name of <see cref="EnabledByDefault"/>.</summary>
        public const string EnabledByDefaultField = nameof(m_EnabledByDefault);
        /// <summary>Serialized field name of <see cref="RichTextInPlayer"/>.</summary>
        public const string RichTextInPlayerField = nameof(m_RichTextInPlayer);
        /// <summary>Serialized field name of <see cref="TagColor"/>.</summary>
        public const string TagColorField = nameof(m_TagColor);
        /// <summary>Serialized field name of <see cref="Categories"/>.</summary>
        public const string CategoriesField = nameof(m_Categories);
        /// <summary>Serialized field name of <see cref="AlwaysColumn"/>.</summary>
        public const string AlwaysColumnField = nameof(m_AlwaysColumn);
        /// <summary>Serialized field name of <see cref="DevelopmentBuildColumn"/>.</summary>
        public const string DevelopmentBuildColumnField = nameof(m_DevelopmentBuildColumn);
        /// <summary>Serialized field name of <see cref="SymbolColumns"/>.</summary>
        public const string SymbolColumnsField = nameof(m_SymbolColumns);

        private static readonly Color s_DefaultTagColor = new Color(0f, 1f, 1f, 1f);          // #00FFFF
        private static readonly Color s_DefaultLogColor = new Color(0.596f, 0.984f, 0.596f, 1f); // #98FB98
        private static readonly Color s_DefaultWarningColor = new Color(1f, 0.647f, 0f, 1f);    // #FFA500
        private static readonly Color s_DefaultErrorColor = new Color(1f, 0.251f, 0.251f, 1f);  // #FF4040
        private static readonly Color s_DefaultExceptionColor = new Color(1f, 0.251f, 0.251f, 1f);
        private static readonly Color s_DefaultAssertColor = new Color(1f, 0.412f, 0.706f, 1f); // #FF69B4

        [SerializeField] private bool m_AllLoggingEnabledByDefault = true;
        [SerializeField] private bool m_EnabledByDefault = true;
        [SerializeField] private bool m_RichTextInPlayer;

        [SerializeField] private Color m_TagColor = s_DefaultTagColor;
        [SerializeField] private Color m_LogColor = s_DefaultLogColor;
        [SerializeField] private Color m_WarningColor = s_DefaultWarningColor;
        [SerializeField] private Color m_ErrorColor = s_DefaultErrorColor;
        [SerializeField] private Color m_ExceptionColor = s_DefaultExceptionColor;
        [SerializeField] private Color m_AssertColor = s_DefaultAssertColor;

        [SerializeField] private List<GGLogCategoryDefinition> m_Categories = new List<GGLogCategoryDefinition>
        {
            new GGLogCategoryDefinition(DefaultCategoryName)
        };

        [SerializeField] private GGLogStrippingColumn m_AlwaysColumn =
            new GGLogStrippingColumn(string.Empty, false, false, true, true, false);
        [SerializeField] private GGLogStrippingColumn m_DevelopmentBuildColumn =
            new GGLogStrippingColumn(string.Empty, true, true, true, true, true);
        [SerializeField] private List<GGLogStrippingColumn> m_SymbolColumns = new List<GGLogStrippingColumn>();

        /// <summary>
        /// Initial value of <c>GGLog.AllLoggingEnabled</c>, the master switch of every Unity log
        /// (<c>Debug.unityLogger.logEnabled</c>), not only the ones written through <c>GGLog</c>.
        /// </summary>
        public bool AllLoggingEnabledByDefault { get => m_AllLoggingEnabledByDefault; set => m_AllLoggingEnabledByDefault = value; }

        /// <summary>Initial value of <c>GGLog.Enabled</c>, the switch of every <c>GGLog</c> call.</summary>
        public bool EnabledByDefault { get => m_EnabledByDefault; set => m_EnabledByDefault = value; }

        /// <summary>Whether player builds also log rich text. When false, players log plain <c>[Category] message</c>.</summary>
        public bool RichTextInPlayer { get => m_RichTextInPlayer; set => m_RichTextInPlayer = value; }

        /// <summary>Shared category tag color.</summary>
        public Color TagColor { get => m_TagColor; set => m_TagColor = value; }

        /// <summary>Ordered category definitions. The order defines the generated enum values.</summary>
        public List<GGLogCategoryDefinition> Categories => m_Categories ??= new List<GGLogCategoryDefinition>();

        /// <summary>Column that keeps a level in every build.</summary>
        public GGLogStrippingColumn AlwaysColumn => m_AlwaysColumn ??= new GGLogStrippingColumn(string.Empty);

        /// <summary>
        /// Column that follows the "Development Build" checkbox of Build Settings / Build Profiles
        /// (<c>Debug.isDebugBuild</c>, which is always true in the Editor). Its symbol is unused.
        /// </summary>
        public GGLogStrippingColumn DevelopmentBuildColumn =>
            m_DevelopmentBuildColumn ??= new GGLogStrippingColumn(string.Empty);

        /// <summary>User-added scripting define symbol columns.</summary>
        public List<GGLogStrippingColumn> SymbolColumns => m_SymbolColumns ??= new List<GGLogStrippingColumn>();

        /// <summary>Message color of <paramref name="level"/>.</summary>
        public Color GetLevelColor(GGLogLevel level)
        {
            switch (level)
            {
                case GGLogLevel.Log: return m_LogColor;
                case GGLogLevel.Warning: return m_WarningColor;
                case GGLogLevel.Error: return m_ErrorColor;
                case GGLogLevel.Exception: return m_ExceptionColor;
                default: return m_AssertColor;
            }
        }

        /// <summary>Sets the message color of <paramref name="level"/>.</summary>
        public void SetLevelColor(GGLogLevel level, Color color)
        {
            switch (level)
            {
                case GGLogLevel.Log: m_LogColor = color; break;
                case GGLogLevel.Warning: m_WarningColor = color; break;
                case GGLogLevel.Error: m_ErrorColor = color; break;
                case GGLogLevel.Exception: m_ExceptionColor = color; break;
                default: m_AssertColor = color; break;
            }
        }

        /// <summary>Serialized field name of the message color of <paramref name="level"/>.</summary>
        public static string GetLevelColorField(GGLogLevel level)
        {
            switch (level)
            {
                case GGLogLevel.Log: return nameof(m_LogColor);
                case GGLogLevel.Warning: return nameof(m_WarningColor);
                case GGLogLevel.Error: return nameof(m_ErrorColor);
                case GGLogLevel.Exception: return nameof(m_ExceptionColor);
                default: return nameof(m_AssertColor);
            }
        }

        /// <summary>Returns true if <paramref name="level"/> is never stripped.</summary>
        public bool IsAlwaysIncluded(GGLogLevel level) => AlwaysColumn.IsChecked(level);

        /// <summary>
        /// Returns true if <paramref name="level"/> logs in development builds and the Editor. False when the level is
        /// always included (<see cref="IsAlwaysIncluded"/>).
        /// </summary>
        public bool IsIncludedInDevelopmentBuilds(GGLogLevel level) =>
            !IsAlwaysIncluded(level) && DevelopmentBuildColumn.IsChecked(level);

        /// <summary>
        /// Symbols whose definition keeps <paramref name="level"/>, in column order. Empty when the level is always
        /// included (<see cref="IsAlwaysIncluded"/>) or has no checked symbol.
        /// </summary>
        public List<string> GetIncludingSymbols(GGLogLevel level)
        {
            List<string> symbols = new List<string>();
            if (IsAlwaysIncluded(level)) return symbols;

            foreach (GGLogStrippingColumn column in SymbolColumns)
            {
                string symbol = column.Symbol.Trim();
                if (column.IsChecked(level) && symbol.Length > 0 && !symbols.Contains(symbol)) symbols.Add(symbol);
            }

            return symbols;
        }

        /// <summary>Returns true if nothing is checked for <paramref name="level"/>, so its calls are always removed.</summary>
        public bool IsAlwaysStripped(GGLogLevel level) =>
            !IsAlwaysIncluded(level) && !IsIncludedInDevelopmentBuilds(level) && GetIncludingSymbols(level).Count == 0;

        /// <summary>Returns true if a column for <paramref name="symbol"/> exists.</summary>
        public bool HasSymbolColumn(string symbol)
        {
            foreach (GGLogStrippingColumn column in SymbolColumns)
            {
                if (column.Symbol.Trim() == symbol) return true;
            }

            return false;
        }
    }
}
