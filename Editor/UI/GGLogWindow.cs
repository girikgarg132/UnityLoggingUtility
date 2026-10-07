using UnityEditor;
using UnityEngine;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>Editor window for the project's logging settings (categories, colors, stripping matrix).</summary>
    internal sealed class GGLogWindow : EditorWindow
    {
        private const string WindowTitle = "Logging Utility";
        private const string WindowIconName = "UnityEditor.ConsoleWindow";
        private const string ToolsMenuPath = "Tools/Logging Utility/Settings";
        private const string WindowMenuPath = "Window/Logging Utility";
        private const int MenuPriority = 0;
        private const float MinWidth = 520f;
        private const float MinHeight = 420f;
        private const string SaveMessage = "The Logging Utility settings have unsaved changes. Save them and regenerate the code?";

        [SerializeField] private Vector2 m_Scroll;

        private GGLogSettingsGUI m_GUI;

        /// <summary>Opens (or focuses) the window.</summary>
        [MenuItem(ToolsMenuPath, false, MenuPriority)]
        [MenuItem(WindowMenuPath, false, MenuPriority)]
        public static void Open()
        {
            GGLogWindow window = GetWindow<GGLogWindow>();
            window.titleContent = new GUIContent(WindowTitle, EditorGUIUtility.IconContent(WindowIconName).image);
            window.minSize = new Vector2(MinWidth, MinHeight);
            window.Show();
        }

        /// <inheritdoc />
        public override void SaveChanges()
        {
            m_GUI?.SaveAndGenerate();
            base.SaveChanges();
        }

        private void OnEnable()
        {
            saveChangesMessage = SaveMessage;
            Undo.undoRedoPerformed += OnUndoRedo;
        }

        private void OnDisable()
        {
            Undo.undoRedoPerformed -= OnUndoRedo;
        }

        private void OnFocus() => m_GUI?.RefreshStatus();

        private void OnUndoRedo()
        {
            m_GUI?.RefreshStatus();
            Repaint();
        }

        private void OnGUI()
        {
            if (!EnsureGUI())
            {
                EditorGUILayout.HelpBox("The settings asset is still being imported.", MessageType.Info);
                return;
            }

            m_GUI.DrawToolbar();
            m_Scroll = EditorGUILayout.BeginScrollView(m_Scroll);
            m_GUI.DrawBody();
            EditorGUILayout.EndScrollView();

            hasUnsavedChanges = m_GUI.HasUnsavedChanges;
        }

        private bool EnsureGUI()
        {
            GGLogSettings settings = GGLogSettingsLocator.GetOrCreate();
            if (settings == null) return false;

            if (m_GUI == null || m_GUI.Settings != settings) m_GUI = new GGLogSettingsGUI(settings, Repaint);
            return true;
        }
    }
}
