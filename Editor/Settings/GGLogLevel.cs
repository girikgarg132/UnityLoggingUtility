namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>Log levels that can be stripped independently. Each level maps to a family of generated <c>GGLog</c> methods.</summary>
    public enum GGLogLevel
    {
        /// <summary><c>Log</c> and <c>LogFormat</c>.</summary>
        Log = 0,

        /// <summary><c>LogWarning</c> and <c>LogWarningFormat</c>.</summary>
        Warning = 1,

        /// <summary><c>LogError</c> and <c>LogErrorFormat</c>.</summary>
        Error = 2,

        /// <summary><c>LogException</c>.</summary>
        Exception = 3,

        /// <summary><c>Assert</c>, <c>AssertFormat</c>, <c>LogAssertion</c>, and <c>LogAssertionFormat</c>.</summary>
        Assert = 4
    }

    /// <summary>Helpers for iterating and naming <see cref="GGLogLevel"/> values.</summary>
    public static class GGLogLevels
    {
        /// <summary>Every level, in display order.</summary>
        public static readonly GGLogLevel[] All =
        {
            GGLogLevel.Log, GGLogLevel.Warning, GGLogLevel.Error, GGLogLevel.Exception, GGLogLevel.Assert
        };

        /// <summary>Generated methods of each level, used for tooltips and documentation.</summary>
        public static string GetMethodSummary(GGLogLevel level)
        {
            switch (level)
            {
                case GGLogLevel.Log: return "Log, LogFormat";
                case GGLogLevel.Warning: return "LogWarning, LogWarningFormat";
                case GGLogLevel.Error: return "LogError, LogErrorFormat";
                case GGLogLevel.Exception: return "LogException";
                default: return "Assert, AssertFormat, LogAssertion, LogAssertionFormat";
            }
        }
    }
}
