using System;
using System.Collections.Generic;
using UnityEngine;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>
    /// The single, version-controlled source of truth for the generated <c>GGLog</c> and <c>GGLogCategory</c> scripts.
    /// The asset is created automatically (see <see cref="GGLogSettingsLocator"/>); there is intentionally no Create menu.
    /// </summary>
    [ExcludeFromPreset]
    public sealed class GGLogSettings : ScriptableObject, IGGLogGrid, ISerializationCallbackReceiver
    {
        /// <summary>Category created for new settings, so the generated enum is never empty.</summary>
        public const string DefaultCategoryName = "General";

        /// <summary>Serialized field name of <see cref="RichTextInPlayer"/>, for <c>SerializedProperty</c> access.</summary>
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

        // Version 1.0.0 stored the two switches as booleans. They now live in the grid; -1 means "already migrated".
        private const int MigratedLegacySwitch = -1;

        private static readonly Color s_DefaultTagColor = new Color(0f, 1f, 1f, 1f);          // #00FFFF
        private static readonly Color s_DefaultLogColor = new Color(0.596f, 0.984f, 0.596f, 1f); // #98FB98
        private static readonly Color s_DefaultWarningColor = new Color(1f, 0.647f, 0f, 1f);    // #FFA500
        private static readonly Color s_DefaultErrorColor = new Color(1f, 0.251f, 0.251f, 1f);  // #FF4040
        private static readonly Color s_DefaultExceptionColor = new Color(1f, 0.251f, 0.251f, 1f);
        private static readonly Color s_DefaultAssertColor = new Color(1f, 0.412f, 0.706f, 1f); // #FF69B4

        [SerializeField, HideInInspector] private int m_AllLoggingEnabledByDefault = MigratedLegacySwitch;
        [SerializeField, HideInInspector] private int m_EnabledByDefault = MigratedLegacySwitch;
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
            new GGLogStrippingColumn(string.Empty, false, false, true, true, false, true, true);
        [SerializeField] private GGLogStrippingColumn m_DevelopmentBuildColumn =
            new GGLogStrippingColumn(string.Empty, true, true, true, true, true, false, false);
        [SerializeField] private List<GGLogStrippingColumn> m_SymbolColumns = new List<GGLogStrippingColumn>();

        /// <summary>
        /// The <b>Always</b> cell of the <see cref="GGLogSwitch.AllLogging"/> row: the default of
        /// <c>GGLog.AllLoggingEnabled</c> in every build.
        /// </summary>
        [Obsolete("The switch is now a row of the stripping grid. Use AlwaysColumn.SetChecked(GGLogSwitch.AllLogging, value).")]
        public bool AllLoggingEnabledByDefault
        {
            get => AlwaysColumn.IsChecked(GGLogSwitch.AllLogging);
            set => AlwaysColumn.SetChecked(GGLogSwitch.AllLogging, value);
        }

        /// <summary>The <b>Always</b> cell of the <see cref="GGLogSwitch.GGLogEnabled"/> row.</summary>
        [Obsolete("The switch is now a row of the stripping grid. Use AlwaysColumn.SetChecked(GGLogSwitch.GGLogEnabled, value).")]
        public bool EnabledByDefault
        {
            get => AlwaysColumn.IsChecked(GGLogSwitch.GGLogEnabled);
            set => AlwaysColumn.SetChecked(GGLogSwitch.GGLogEnabled, value);
        }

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

        /// <summary>Returns true if <paramref name="level"/> is never stripped by the global grid.</summary>
        public bool IsAlwaysIncluded(GGLogLevel level) => this.IsAlways(new GGLogGridRow(level));

        /// <summary>Returns true if <paramref name="level"/> logs in development builds and the Editor (global grid).</summary>
        public bool IsIncludedInDevelopmentBuilds(GGLogLevel level) => this.IsInDevelopmentBuilds(new GGLogGridRow(level));

        /// <summary>Symbols whose definition keeps <paramref name="level"/> in the global grid, in column order.</summary>
        public List<string> GetIncludingSymbols(GGLogLevel level) => this.GetSymbols(new GGLogGridRow(level));

        /// <summary>Returns true if nothing is checked for <paramref name="level"/> in the global grid.</summary>
        public bool IsAlwaysStripped(GGLogLevel level) => this.IsNever(new GGLogGridRow(level));

        /// <summary>Returns true if the global grid has a column for <paramref name="symbol"/>.</summary>
        public bool HasSymbolColumn(string symbol) => GGLogGrid.HasSymbolColumn(this, symbol);

        void ISerializationCallbackReceiver.OnBeforeSerialize()
        {
        }

        // Moves the 1.0.0 "By Default" booleans into the Always column. Plain field access only: no Unity API here.
        void ISerializationCallbackReceiver.OnAfterDeserialize()
        {
            if (m_AllLoggingEnabledByDefault != MigratedLegacySwitch)
            {
                AlwaysColumn.SetChecked(GGLogSwitch.AllLogging, m_AllLoggingEnabledByDefault != 0);
                m_AllLoggingEnabledByDefault = MigratedLegacySwitch;
            }

            if (m_EnabledByDefault != MigratedLegacySwitch)
            {
                AlwaysColumn.SetChecked(GGLogSwitch.GGLogEnabled, m_EnabledByDefault != 0);
                m_EnabledByDefault = MigratedLegacySwitch;
            }
        }
    }
}
