using System;
using UnityEngine;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>
    /// One column of the stripping grid: a condition (a scripting define symbol, or a built-in condition), the levels it
    /// keeps, and the switches it turns on by default. A row is on when any of its checked conditions is met.
    /// </summary>
    [Serializable]
    public sealed class GGLogStrippingColumn
    {
        /// <summary>Serialized field name of <see cref="Symbol"/>, for <c>SerializedProperty</c> access.</summary>
        public const string SymbolField = nameof(m_Symbol);

        [SerializeField] private string m_Symbol;
        [SerializeField] private bool m_Log;
        [SerializeField] private bool m_Warning;
        [SerializeField] private bool m_Error;
        [SerializeField] private bool m_Exception;
        [SerializeField] private bool m_Assert;
        [SerializeField] private bool m_AllLogging;
        [SerializeField] private bool m_GGLogEnabled;

        /// <summary>Creates a column for <paramref name="symbol"/> with every level unchecked.</summary>
        public GGLogStrippingColumn(string symbol)
        {
            m_Symbol = symbol;
        }

        /// <summary>Creates a column for <paramref name="symbol"/> with the given levels checked.</summary>
        public GGLogStrippingColumn(string symbol, bool log, bool warning, bool error, bool exception, bool assert)
        {
            m_Symbol = symbol;
            m_Log = log;
            m_Warning = warning;
            m_Error = error;
            m_Exception = exception;
            m_Assert = assert;
        }

        /// <summary>Creates a column for <paramref name="symbol"/> with the given levels and switches checked.</summary>
        public GGLogStrippingColumn(string symbol, bool log, bool warning, bool error, bool exception, bool assert,
            bool allLogging, bool ggLogEnabled) : this(symbol, log, warning, error, exception, assert)
        {
            m_AllLogging = allLogging;
            m_GGLogEnabled = ggLogEnabled;
        }

        /// <summary>Returns a deep copy of this column.</summary>
        public GGLogStrippingColumn Clone() =>
            new GGLogStrippingColumn(m_Symbol, m_Log, m_Warning, m_Error, m_Exception, m_Assert, m_AllLogging, m_GGLogEnabled);

        /// <summary>The scripting define symbol. Unused for the built-in "Always" and "Development Build" columns.</summary>
        public string Symbol { get => m_Symbol ?? string.Empty; set => m_Symbol = value; }

        /// <summary>Returns true if this column keeps <paramref name="level"/>.</summary>
        public bool IsChecked(GGLogLevel level)
        {
            switch (level)
            {
                case GGLogLevel.Log: return m_Log;
                case GGLogLevel.Warning: return m_Warning;
                case GGLogLevel.Error: return m_Error;
                case GGLogLevel.Exception: return m_Exception;
                default: return m_Assert;
            }
        }

        /// <summary>Checks or unchecks <paramref name="level"/>.</summary>
        public void SetChecked(GGLogLevel level, bool isChecked)
        {
            switch (level)
            {
                case GGLogLevel.Log: m_Log = isChecked; break;
                case GGLogLevel.Warning: m_Warning = isChecked; break;
                case GGLogLevel.Error: m_Error = isChecked; break;
                case GGLogLevel.Exception: m_Exception = isChecked; break;
                default: m_Assert = isChecked; break;
            }
        }

        /// <summary>Returns true if this column turns <paramref name="loggingSwitch"/> on by default.</summary>
        public bool IsChecked(GGLogSwitch loggingSwitch) =>
            loggingSwitch == GGLogSwitch.AllLogging ? m_AllLogging : m_GGLogEnabled;

        /// <summary>Checks or unchecks <paramref name="loggingSwitch"/>.</summary>
        public void SetChecked(GGLogSwitch loggingSwitch, bool isChecked)
        {
            if (loggingSwitch == GGLogSwitch.AllLogging) m_AllLogging = isChecked;
            else m_GGLogEnabled = isChecked;
        }

        /// <summary>Returns true if this column checks <paramref name="row"/>.</summary>
        public bool IsChecked(GGLogGridRow row) => row.IsSwitch ? IsChecked(row.Switch) : IsChecked(row.Level);

        /// <summary>Checks or unchecks <paramref name="row"/>.</summary>
        public void SetChecked(GGLogGridRow row, bool isChecked)
        {
            if (row.IsSwitch) SetChecked(row.Switch, isChecked);
            else SetChecked(row.Level, isChecked);
        }

        /// <summary>Serialized field name of the flag for <paramref name="loggingSwitch"/>.</summary>
        public static string GetSwitchField(GGLogSwitch loggingSwitch) =>
            loggingSwitch == GGLogSwitch.AllLogging ? nameof(m_AllLogging) : nameof(m_GGLogEnabled);

        /// <summary>Serialized field name of the flag for <paramref name="row"/>.</summary>
        public static string GetRowField(GGLogGridRow row) => row.IsSwitch ? GetSwitchField(row.Switch) : GetLevelField(row.Level);

        /// <summary>Serialized field name of the flag for <paramref name="level"/>.</summary>
        public static string GetLevelField(GGLogLevel level)
        {
            switch (level)
            {
                case GGLogLevel.Log: return nameof(m_Log);
                case GGLogLevel.Warning: return nameof(m_Warning);
                case GGLogLevel.Error: return nameof(m_Error);
                case GGLogLevel.Exception: return nameof(m_Exception);
                default: return nameof(m_Assert);
            }
        }
    }
}
