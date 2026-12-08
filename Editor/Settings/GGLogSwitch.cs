namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>Runtime switches whose default value is set by the stripping grid.</summary>
    public enum GGLogSwitch
    {
        /// <summary>
        /// Default of <c>GGLog.AllLoggingEnabled</c> (<c>Debug.unityLogger.logEnabled</c>): every Unity log, not only
        /// <c>GGLog</c> calls.
        /// </summary>
        AllLogging = 0,

        /// <summary>Default of <c>GGLog.Enabled</c>, the switch of every <c>GGLog</c> call.</summary>
        GGLogEnabled = 1
    }

    /// <summary>One row of the stripping grid: a runtime switch or a log level.</summary>
    public readonly struct GGLogGridRow
    {
        /// <summary>Every row, in display order: the switches first, then the levels.</summary>
        public static readonly GGLogGridRow[] All =
        {
            new GGLogGridRow(GGLogSwitch.AllLogging),
            new GGLogGridRow(GGLogSwitch.GGLogEnabled),
            new GGLogGridRow(GGLogLevel.Log),
            new GGLogGridRow(GGLogLevel.Warning),
            new GGLogGridRow(GGLogLevel.Error),
            new GGLogGridRow(GGLogLevel.Exception),
            new GGLogGridRow(GGLogLevel.Assert)
        };

        /// <summary>Creates a switch row.</summary>
        public GGLogGridRow(GGLogSwitch loggingSwitch)
        {
            IsSwitch = true;
            Switch = loggingSwitch;
            Level = default;
        }

        /// <summary>Creates a level row.</summary>
        public GGLogGridRow(GGLogLevel level)
        {
            IsSwitch = false;
            Switch = default;
            Level = level;
        }

        /// <summary>True for a switch row, false for a level row.</summary>
        public bool IsSwitch { get; }

        /// <summary>The switch of a switch row.</summary>
        public GGLogSwitch Switch { get; }

        /// <summary>The level of a level row.</summary>
        public GGLogLevel Level { get; }

        /// <summary>Label shown in the grid.</summary>
        public string DisplayName
        {
            get
            {
                if (!IsSwitch) return Level.ToString();
                return Switch == GGLogSwitch.AllLogging ? "All Logging" : "GGLog Enabled";
            }
        }

        /// <summary>Tooltip shown in the grid.</summary>
        public string Tooltip
        {
            get
            {
                if (!IsSwitch) return GGLogLevels.GetMethodSummary(Level);
                return Switch == GGLogSwitch.AllLogging
                    ? "Default of GGLog.AllLoggingEnabled (Debug.unityLogger.logEnabled). When off, every Unity log is disabled, " +
                      "not only GGLog calls. It can be changed at runtime, and Edit Mode always re-enables it."
                    : "Default of GGLog.Enabled, the switch of every GGLog call. It can be changed at runtime.";
            }
        }
    }
}
