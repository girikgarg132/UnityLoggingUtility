using UnityEditor;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>Inspector of the settings asset: points to the dedicated editors instead of raw fields.</summary>
    [CustomEditor(typeof(GGLogSettings))]
    internal sealed class GGLogSettingsInspector : UnityEditor.Editor
    {
        private const string HelpText =
            "This is the project's single Logging Utility settings asset. Commit it to version control: " +
            "GGLog and GGLogCategory are regenerated from it automatically on every machine.";

        /// <inheritdoc />
        public override void OnInspectorGUI()
        {
            EditorGUILayout.HelpBox(HelpText, MessageType.Info);
            EditorGUILayout.Space();

            if (UnityEngine.GUILayout.Button("Open Logging Utility")) GGLogWindow.Open();
            if (UnityEngine.GUILayout.Button("Open in Project Settings")) SettingsService.OpenProjectSettings(GGLogSettingsProvider.SettingsPath);
        }
    }
}
