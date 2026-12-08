using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>
    /// IMGUI drawer for <see cref="GGLogSettings"/>, shared by <see cref="GGLogWindow"/> and the Project Settings page.
    /// All edits go through <see cref="SerializedObject"/>, so Undo/Redo works everywhere.
    /// </summary>
    internal sealed class GGLogSettingsGUI
    {
        private const float SectionSpacing = 8f;
        private const float GeneralLabelWidth = 230f;
        private const float LevelColumnWidth = 90f;
        private const float MatrixColumnWidth = 118f;
        private const float ResultColumnWidth = 340f;
        private const float RemoveButtonWidth = 18f;
        private const float ToggleSize = 16f;
        private const float AddButtonWidth = 90f;
        private const float GetSymbolsButtonWidth = 200f;
        private const float CategoryColorWidth = 70f;
        private const float CategoryToggleWidth = 18f;
        private const float CategoryColumnGap = 6f;
        private const float CategoryRowPadding = 2f;
        private const float PreviewPadding = 6f;
        private const float StatusRefreshInterval = 1f;
        private const int CategoryLineCount = 2;
        private const int PreviewCategoryLimit = 3;
        private const string NewCategoryBaseName = "NewCategory";
        private const string SampleMessage = "Sample message";
        private const string FoldoutKeyPrefix = "GirikGarg.LoggingUtility.Foldout.";
        private const string StrippingTitle = "Stripping";
        private const string ErrorIconName = "console.erroricon.sml";
        private const string WarningIconName = "console.warnicon.sml";
        private const string InfoIconName = "console.infoicon.sml";
        private const string CheckIconName = "TestPassed";
        private const float DiscardButtonWidth = 170f;
        private const float InvalidOutlineWidth = 1f;

        private static readonly Color s_PreviewBackground = new Color(0.16f, 0.16f, 0.16f, 1f);
        private static readonly Color s_MatrixHeaderBackground = new Color(0f, 0f, 0f, 0.12f);
        private static readonly Color s_MatrixSeparator = new Color(0f, 0f, 0f, 0.25f);
        private static readonly Color s_InvalidOutline = new Color(1f, 0.25f, 0.25f, 1f);

        private static readonly GUIContent s_RichTextLabel = new GUIContent("Rich Text In Player Builds",
            "When off, player builds log plain '[Category] message' text, which reads better in Logcat, Xcode, and log files.");
        private static readonly GUIContent s_TagColorLabel = new GUIContent("Category Tag",
            "Default color of the [Category] tag. Categories can override it.");
        private static readonly GUIContent s_GetSymbolsLabel = new GUIContent("Get Project Define Symbols",
            "Lists symbols from Player Settings (all build targets), Build Profiles, and Assets/csc.rsp, plus common Unity symbols.");
        private static readonly GUIContent s_AddSymbolLabel = new GUIContent("Add Symbol");
        private static readonly GUIContent s_RemoveSymbolLabel = new GUIContent("×", "Remove this symbol column.");
        private static readonly GUIContent s_AlwaysHeader = new GUIContent("Always",
            "Never stripped: the method has no [Conditional] attribute, so calls remain in every build.");
        private static readonly GUIContent s_DevelopmentHeader = new GUIContent("Development Build",
            "The 'Development Build' checkbox of Build Settings / Build Profiles (Debug.isDebugBuild). " +
            "Always on in the Editor. Calls stay compiled into release builds but return immediately.");
        private static readonly GUIContent s_ResultHeader = new GUIContent("Result");
        private static readonly string[] s_UnitySymbolSuggestions = { "UNITY_EDITOR" };

        private readonly GGLogSettings m_Settings;
        private readonly SerializedObject m_SerializedObject;
        private readonly ReorderableList m_CategoryList;
        private readonly Action m_Repaint;

        private readonly Dictionary<int, string> m_PendingCategoryNames = new Dictionary<int, string>();

        private string m_NewSymbol = string.Empty;
        private GGLogValidationResult m_Validation;
        private bool m_IsUpToDate;
        private double m_NextStatusRefreshTime;
        private GUIStyle m_PreviewStyle;
        private GUIStyle m_MatrixHeaderStyle;

        /// <summary>Creates a drawer for <paramref name="settings"/>. <paramref name="repaint"/> is called after deferred edits.</summary>
        public GGLogSettingsGUI(GGLogSettings settings, Action repaint)
        {
            m_Settings = settings;
            m_Repaint = repaint;
            m_SerializedObject = new SerializedObject(settings);
            m_CategoryList = CreateCategoryList();
            RefreshStatus();
        }


        /// <summary>The edited settings asset.</summary>
        public GGLogSettings Settings => m_Settings;

        /// <summary>True if the settings have edits that are not saved to disk.</summary>
        public bool HasUnsavedChanges => m_Settings != null && EditorUtility.IsDirty(m_Settings);

        /// <summary>Saves the settings and regenerates the code.</summary>
        public void SaveAndGenerate()
        {
            m_SerializedObject.ApplyModifiedProperties();
            GGLogGenerator.Generate();
            RefreshStatus();
        }

        /// <summary>Re-validates the settings and compares the generated files with disk.</summary>
        public void RefreshStatus()
        {
            m_Validation = GGLogValidator.Validate(m_Settings);
            m_IsUpToDate = !m_Validation.HasErrors &&
                           GGLogGeneratedCode.IsUpToDate(m_Settings, AssetDatabase.GetAssetPath(m_Settings));
            m_NextStatusRefreshTime = EditorApplication.timeSinceStartup + StatusRefreshInterval;
        }

        /// <summary>Draws the status bar with the Save &amp; Generate button.</summary>
        public void DrawToolbar()
        {
            if (Event.current.type == EventType.Layout && EditorApplication.timeSinceStartup >= m_NextStatusRefreshTime)
            {
                RefreshStatus();
            }

            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                GUILayout.Label(GetStatusContent(), EditorStyles.label);
                GUILayout.FlexibleSpace();

                if (GUILayout.Button("Select Settings", EditorStyles.toolbarButton))
                {
                    Selection.activeObject = m_Settings;
                    EditorGUIUtility.PingObject(m_Settings);
                }

                using (new EditorGUI.DisabledScope(!GGLogGeneratedCode.Exists()))
                {
                    if (GUILayout.Button("Show Generated Code", EditorStyles.toolbarButton))
                    {
                        UnityEngine.Object script = AssetDatabase.LoadMainAssetAtPath(GGLogGeneratedCode.LogClassPath);
                        if (script != null) EditorGUIUtility.PingObject(script);
                    }
                }

                if (GUILayout.Button("Save & Generate", EditorStyles.toolbarButton))
                {
                    SaveAndGenerate();
                }
            }
        }

        /// <summary>Draws every settings section.</summary>
        public void DrawBody()
        {
            m_SerializedObject.UpdateIfRequiredOrScript();

            EditorGUILayout.Space(SectionSpacing);
            DrawValidation();

            bool expanded = BeginSection("General", true);
            if (expanded) DrawGeneral();
            EndSection(expanded);

            expanded = BeginSection("Colors", true);
            if (expanded) DrawColors();
            EndSection(expanded);

            expanded = BeginSection("Categories", true);
            if (expanded)
            {
                m_CategoryList.DoLayoutList();
                DrawPendingCategoryNameErrors();
            }

            EndSection(expanded);

            expanded = BeginSection(StrippingTitle, true);
            if (expanded) DrawStripping();
            EndSection(expanded);

            if (m_SerializedObject.ApplyModifiedProperties()) RefreshStatus();

            expanded = BeginSection("Preview", true);
            if (expanded) DrawPreview();
            EndSection(expanded);
        }

        private GUIContent GetStatusContent()
        {
            if (m_Validation.HasErrors)
            {
                return new GUIContent($" {m_Validation.Errors.Count} error(s): code is not generated",
                    EditorGUIUtility.IconContent(ErrorIconName).image);
            }

            if (HasUnsavedChanges)
            {
                return new GUIContent(" Unsaved changes", EditorGUIUtility.IconContent(InfoIconName).image);
            }

            if (!m_IsUpToDate)
            {
                return new GUIContent(" Generated code is out of date", EditorGUIUtility.IconContent(WarningIconName).image);
            }

            return new GUIContent(" Generated code is up to date", EditorGUIUtility.IconContent(CheckIconName).image);
        }

        private void DrawValidation()
        {
            foreach (string error in m_Validation.Errors) EditorGUILayout.HelpBox(error, MessageType.Error);
            foreach (string warning in m_Validation.Warnings) EditorGUILayout.HelpBox(warning, MessageType.Warning);
        }

        private static bool BeginSection(string title, bool expandedByDefault)
        {
            string key = FoldoutKeyPrefix + title;
            bool expanded = EditorGUILayout.BeginFoldoutHeaderGroup(SessionState.GetBool(key, expandedByDefault), title);
            SessionState.SetBool(key, expanded);
            if (expanded) EditorGUI.indentLevel++;
            return expanded;
        }

        private static void EndSection(bool expanded)
        {
            if (expanded) EditorGUI.indentLevel--;
            EditorGUILayout.EndFoldoutHeaderGroup();
            EditorGUILayout.Space(SectionSpacing);
        }

        private void DrawGeneral()
        {
            // The labels are longer than Unity's default label width; widen it so the toggles don't cover them.
            float previousLabelWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = Mathf.Max(previousLabelWidth, GeneralLabelWidth);

            EditorGUILayout.PropertyField(m_SerializedObject.FindProperty(GGLogSettings.RichTextInPlayerField), s_RichTextLabel);
            EditorGUILayout.LabelField("Generated Code", GGLogGeneratedCode.RootPath, EditorStyles.miniLabel);

            EditorGUIUtility.labelWidth = previousLabelWidth;
        }

        private void DrawColors()
        {
            EditorGUILayout.PropertyField(m_SerializedObject.FindProperty(GGLogSettings.TagColorField), s_TagColorLabel);
            foreach (GGLogLevel level in GGLogLevels.All)
            {
                EditorGUILayout.PropertyField(m_SerializedObject.FindProperty(GGLogSettings.GetLevelColorField(level)),
                    new GUIContent(level.ToString(), $"Message color of {GGLogLevels.GetMethodSummary(level)}."));
            }
        }

        private ReorderableList CreateCategoryList()
        {
            SerializedProperty categories = m_SerializedObject.FindProperty(GGLogSettings.CategoriesField);
            float lineHeight = EditorGUIUtility.singleLineHeight;
            float spacing = EditorGUIUtility.standardVerticalSpacing;

            ReorderableList list = new ReorderableList(m_SerializedObject, categories, true, true, true, true);
            list.elementHeight = CategoryLineCount * (lineHeight + spacing) + CategoryRowPadding * 2f;
            list.drawHeaderCallback = rect =>
                EditorGUI.LabelField(rect, "Enabled · Name · Custom Tag Color   (order defines the enum values)");
            list.onCanRemoveCallback = reorderable => reorderable.count > 1;
            list.onReorderCallback = reorderable => m_PendingCategoryNames.Clear();
            list.onRemoveCallback = reorderable =>
            {
                m_PendingCategoryNames.Clear();
                ReorderableList.defaultBehaviours.DoRemoveButton(reorderable);
            };
            list.onAddCallback = AddCategory;
            list.drawElementCallback = (rect, index, isActive, isFocused) =>
            {
                SerializedProperty element = categories.GetArrayElementAtIndex(index);
                SerializedProperty enabled = element.FindPropertyRelative(GGLogCategoryDefinition.EnabledByDefaultField);
                SerializedProperty name = element.FindPropertyRelative(GGLogCategoryDefinition.NameField);
                SerializedProperty useColor = element.FindPropertyRelative(GGLogCategoryDefinition.UseCustomColorField);
                SerializedProperty color = element.FindPropertyRelative(GGLogCategoryDefinition.ColorField);
                SerializedProperty description = element.FindPropertyRelative(GGLogCategoryDefinition.DescriptionField);

                int previousIndent = EditorGUI.indentLevel;
                EditorGUI.indentLevel = 0;

                Rect line = new Rect(rect.x, rect.y + CategoryRowPadding, rect.width, lineHeight);
                Rect enabledRect = new Rect(line.x, line.y, CategoryToggleWidth, lineHeight);
                Rect colorRect = new Rect(line.xMax - CategoryColorWidth, line.y, CategoryColorWidth, lineHeight);
                Rect useColorRect = new Rect(colorRect.x - CategoryToggleWidth - CategoryColumnGap, line.y, CategoryToggleWidth, lineHeight);
                Rect nameRect = new Rect(enabledRect.xMax + CategoryColumnGap, line.y,
                    useColorRect.x - enabledRect.xMax - CategoryColumnGap * 2f, lineHeight);

                enabled.boolValue = EditorGUI.Toggle(enabledRect,
                    new GUIContent(string.Empty, "Enabled by default. Change at runtime with GGLog.SetCategoryEnabled."), enabled.boolValue);
                DrawCategoryNameField(nameRect, index, name);
                useColor.boolValue = EditorGUI.Toggle(useColorRect,
                    new GUIContent(string.Empty, "Use a custom tag color for this category."), useColor.boolValue);
                using (new EditorGUI.DisabledScope(!useColor.boolValue))
                {
                    EditorGUI.PropertyField(colorRect, color, GUIContent.none);
                }

                Rect descriptionRect = new Rect(nameRect.x, line.y + lineHeight + spacing, line.xMax - nameRect.x, lineHeight);
                EditorGUI.PropertyField(descriptionRect, description, GUIContent.none);
                if (string.IsNullOrEmpty(description.stringValue) && Event.current.type == EventType.Repaint)
                {
                    using (new EditorGUI.DisabledScope(true))
                    {
                        EditorGUI.LabelField(descriptionRect, "  Description (optional, becomes XML documentation)", EditorStyles.miniLabel);
                    }
                }

                EditorGUI.indentLevel = previousIndent;
            };
            return list;
        }

        // The typed text is stored only when it is a valid, unique C# identifier. Anything else stays in the field as a
        // pending edit with an error, so an invalid name never reaches the settings asset or the generated enum.
        private void DrawCategoryNameField(Rect rect, int index, SerializedProperty name)
        {
            bool hasPending = m_PendingCategoryNames.TryGetValue(index, out string pending);
            string shown = hasPending ? pending : name.stringValue;

            EditorGUI.BeginChangeCheck();
            string typed = EditorGUI.TextField(rect, shown);
            if (EditorGUI.EndChangeCheck())
            {
                string error = GGLogValidator.GetCategoryNameError(m_Settings, index, typed);
                if (error == null)
                {
                    name.stringValue = typed.Trim();
                    m_PendingCategoryNames.Remove(index);
                }
                else
                {
                    m_PendingCategoryNames[index] = typed;
                }

                RefreshStatus();
            }

            if (m_PendingCategoryNames.ContainsKey(index) && Event.current.type == EventType.Repaint)
            {
                DrawOutline(rect, s_InvalidOutline);
            }
        }

        private void DrawPendingCategoryNameErrors()
        {
            if (m_PendingCategoryNames.Count == 0) return;

            foreach (KeyValuePair<int, string> pending in m_PendingCategoryNames)
            {
                string error = GGLogValidator.GetCategoryNameError(m_Settings, pending.Key, pending.Value);
                if (error == null) continue;

                string saved = pending.Key < m_Settings.Categories.Count ? m_Settings.Categories[pending.Key].Name : string.Empty;
                EditorGUILayout.HelpBox($"Not saved: {error} The category keeps its name '{saved}' until the new name is valid.",
                    MessageType.Error);
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Discard Invalid Names", GUILayout.Width(DiscardButtonWidth)))
                {
                    m_PendingCategoryNames.Clear();
                    GUI.FocusControl(null);
                }
            }
        }

        private static void DrawOutline(Rect rect, Color color)
        {
            EditorGUI.DrawRect(new Rect(rect.x, rect.y, rect.width, InvalidOutlineWidth), color);
            EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - InvalidOutlineWidth, rect.width, InvalidOutlineWidth), color);
            EditorGUI.DrawRect(new Rect(rect.x, rect.y, InvalidOutlineWidth, rect.height), color);
            EditorGUI.DrawRect(new Rect(rect.xMax - InvalidOutlineWidth, rect.y, InvalidOutlineWidth, rect.height), color);
        }

        private void AddCategory(ReorderableList list)
        {
            SerializedProperty categories = list.serializedProperty;
            int index = categories.arraySize;
            categories.InsertArrayElementAtIndex(index);

            SerializedProperty element = categories.GetArrayElementAtIndex(index);
            element.FindPropertyRelative(GGLogCategoryDefinition.NameField).stringValue = CreateUniqueCategoryName();
            element.FindPropertyRelative(GGLogCategoryDefinition.EnabledByDefaultField).boolValue = true;
            element.FindPropertyRelative(GGLogCategoryDefinition.UseCustomColorField).boolValue = false;
            element.FindPropertyRelative(GGLogCategoryDefinition.ColorField).colorValue = Color.white;
            element.FindPropertyRelative(GGLogCategoryDefinition.DescriptionField).stringValue = string.Empty;
            list.index = index;
        }

        private string CreateUniqueCategoryName()
        {
            HashSet<string> names = new HashSet<string>();
            foreach (GGLogCategoryDefinition category in m_Settings.Categories) names.Add(category.Name.Trim());

            string candidate = NewCategoryBaseName;
            for (int suffix = 1; names.Contains(candidate); suffix++) candidate = NewCategoryBaseName + suffix;
            return candidate;
        }

        private void DrawStripping()
        {
            EditorGUILayout.HelpBox(
                "A row is on when ANY checked condition is met. 'Always' keeps it in every build. " +
                "'Development Build' follows the Build Settings checkbox and is always on in the Editor. " +
                "Symbol columns strip calls (and their arguments) at compile time. A level with nothing checked is always removed; " +
                "a switch with nothing checked starts off.",
                MessageType.None);

            DrawSymbolToolbar();
            EditorGUILayout.Space(SectionSpacing);
            DrawMatrix();
        }

        private void DrawSymbolToolbar()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                Rect getRect = GUILayoutUtility.GetRect(s_GetSymbolsLabel, EditorStyles.popup, GUILayout.Width(GetSymbolsButtonWidth));
                if (EditorGUI.DropdownButton(getRect, s_GetSymbolsLabel, FocusType.Passive))
                {
                    ShowProjectSymbolsMenu(getRect);
                }

                m_NewSymbol = EditorGUILayout.TextField(m_NewSymbol);
                string trimmed = m_NewSymbol.Trim();
                bool canAdd = GGLogCSharpSyntax.IsValidDefineSymbol(trimmed) && !m_Settings.HasSymbolColumn(trimmed);
                using (new EditorGUI.DisabledScope(!canAdd))
                {
                    if (GUILayout.Button(s_AddSymbolLabel, GUILayout.Width(AddButtonWidth)))
                    {
                        AddSymbolColumn(trimmed);
                        m_NewSymbol = string.Empty;
                        GUI.FocusControl(null);
                    }
                }
            }
        }

        private void ShowProjectSymbolsMenu(Rect buttonRect)
        {
            List<string> symbols = GGLogDefineSymbolCollector.Collect();
            List<string> addable = symbols.FindAll(symbol => !m_Settings.HasSymbolColumn(symbol));

            GenericMenu menu = new GenericMenu();
            if (symbols.Count == 0)
            {
                menu.AddDisabledItem(new GUIContent("No scripting define symbols found"));
            }

            foreach (string symbol in symbols) AddSymbolMenuItem(menu, symbol, symbol, addable.Contains(symbol));

            menu.AddSeparator(string.Empty);
            foreach (string symbol in s_UnitySymbolSuggestions)
            {
                AddSymbolMenuItem(menu, "Unity/" + symbol, symbol, !m_Settings.HasSymbolColumn(symbol));
            }

            if (addable.Count > 1)
            {
                menu.AddSeparator(string.Empty);
                menu.AddItem(new GUIContent("Add All Project Symbols"), false, () => AddSymbolColumns(addable));
            }

            menu.DropDown(buttonRect);
        }

        private void AddSymbolMenuItem(GenericMenu menu, string menuPath, string symbol, bool canAdd)
        {
            if (canAdd)
            {
                menu.AddItem(new GUIContent(menuPath), false, () => AddSymbolColumns(new List<string> { symbol }));
            }
            else
            {
                menu.AddDisabledItem(new GUIContent(menuPath + "  (added)"));
            }
        }

        private void AddSymbolColumns(List<string> symbols)
        {
            m_SerializedObject.Update();
            foreach (string symbol in symbols) AddSymbolColumn(symbol);
            m_SerializedObject.ApplyModifiedProperties();
            RefreshStatus();
            m_Repaint?.Invoke();
        }

        private void AddSymbolColumn(string symbol)
        {
            SerializedProperty columns = m_SerializedObject.FindProperty(GGLogSettings.SymbolColumnsField);
            for (int index = 0; index < columns.arraySize; index++)
            {
                if (columns.GetArrayElementAtIndex(index).FindPropertyRelative(GGLogStrippingColumn.SymbolField).stringValue.Trim() == symbol) return;
            }

            int newIndex = columns.arraySize;
            columns.InsertArrayElementAtIndex(newIndex);
            SerializedProperty column = columns.GetArrayElementAtIndex(newIndex);
            column.FindPropertyRelative(GGLogStrippingColumn.SymbolField).stringValue = symbol;
            foreach (GGLogGridRow row in GGLogGridRow.All)
            {
                column.FindPropertyRelative(GGLogStrippingColumn.GetRowField(row)).boolValue = false;
            }
        }

        // Fixed-width cells give the matrix its natural width; the hosting window scrolls the whole page horizontally.
        private void DrawMatrix()
        {
            EnsureStyles();
            SerializedProperty always = m_SerializedObject.FindProperty(GGLogSettings.AlwaysColumnField);
            SerializedProperty development = m_SerializedObject.FindProperty(GGLogSettings.DevelopmentBuildColumnField);
            SerializedProperty symbolColumns = m_SerializedObject.FindProperty(GGLogSettings.SymbolColumnsField);
            int removeIndex = -1;

            int previousIndent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;

            Rect headerRect = EditorGUILayout.BeginHorizontal();
            if (Event.current.type == EventType.Repaint) EditorGUI.DrawRect(headerRect, s_MatrixHeaderBackground);
            GUILayout.Label(GUIContent.none, GUILayout.Width(LevelColumnWidth));
            GUILayout.Label(s_AlwaysHeader, m_MatrixHeaderStyle, GUILayout.Width(MatrixColumnWidth));
            GUILayout.Label(s_DevelopmentHeader, m_MatrixHeaderStyle, GUILayout.Width(MatrixColumnWidth));
            for (int index = 0; index < symbolColumns.arraySize; index++)
            {
                string symbol = symbolColumns.GetArrayElementAtIndex(index).FindPropertyRelative(GGLogStrippingColumn.SymbolField).stringValue;
                using (new EditorGUILayout.HorizontalScope(GUILayout.Width(MatrixColumnWidth)))
                {
                    GUILayout.Label(new GUIContent(symbol, symbol), m_MatrixHeaderStyle, GUILayout.Width(MatrixColumnWidth - RemoveButtonWidth));
                    if (GUILayout.Button(s_RemoveSymbolLabel, EditorStyles.miniButton, GUILayout.Width(RemoveButtonWidth))) removeIndex = index;
                }
            }

            GUILayout.Label(s_ResultHeader, m_MatrixHeaderStyle, GUILayout.Width(ResultColumnWidth));
            EditorGUILayout.EndHorizontal();

            foreach (GGLogGridRow row in GGLogGridRow.All)
            {
                string field = GGLogStrippingColumn.GetRowField(row);
                SerializedProperty alwaysFlag = always.FindPropertyRelative(field);

                if (!row.IsSwitch && row.Level == GGLogLevels.All[0]) DrawMatrixSeparator();

                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Label(new GUIContent(row.DisplayName, row.Tooltip), EditorStyles.boldLabel, GUILayout.Width(LevelColumnWidth));
                    DrawMatrixToggle(alwaysFlag);
                    using (new EditorGUI.DisabledScope(alwaysFlag.boolValue))
                    {
                        DrawMatrixToggle(development.FindPropertyRelative(field));
                        for (int index = 0; index < symbolColumns.arraySize; index++)
                        {
                            DrawMatrixToggle(symbolColumns.GetArrayElementAtIndex(index).FindPropertyRelative(field));
                        }
                    }

                    GUILayout.Label(m_Settings.Describe(row), EditorStyles.miniLabel, GUILayout.Width(ResultColumnWidth));
                }
            }

            EditorGUI.indentLevel = previousIndent;

            if (removeIndex >= 0) symbolColumns.DeleteArrayElementAtIndex(removeIndex);
        }

        private static void DrawMatrixSeparator()
        {
            Rect rect = GUILayoutUtility.GetRect(0f, 1f, GUILayout.ExpandWidth(true));
            if (Event.current.type == EventType.Repaint) EditorGUI.DrawRect(rect, s_MatrixSeparator);
        }

        private static void DrawMatrixToggle(SerializedProperty flag)
        {
            Rect cell = GUILayoutUtility.GetRect(MatrixColumnWidth, EditorGUIUtility.singleLineHeight,
                GUILayout.Width(MatrixColumnWidth));
            Rect toggleRect = new Rect(cell.x + (cell.width - ToggleSize) * 0.5f, cell.y, ToggleSize, cell.height);
            EditorGUI.BeginProperty(toggleRect, GUIContent.none, flag);
            flag.boolValue = EditorGUI.Toggle(toggleRect, flag.boolValue);
            EditorGUI.EndProperty();
        }

        private void DrawPreview()
        {
            EnsureStyles();
            List<string> lines = new List<string>();
            List<GGLogCategoryDefinition> categories = m_Settings.Categories;
            int categoryCount = Mathf.Min(categories.Count, PreviewCategoryLimit);
            for (int index = 0; index < categoryCount; index++)
            {
                lines.Add(FormatPreview(categories[index], GGLogLevel.Log));
            }

            if (categories.Count > 0)
            {
                GGLogCategoryDefinition first = categories[0];
                lines.Add(FormatPreview(first, GGLogLevel.Warning));
                lines.Add(FormatPreview(first, GGLogLevel.Error));
                lines.Add(FormatPreview(first, GGLogLevel.Exception));
                lines.Add(FormatPreview(first, GGLogLevel.Assert));
            }

            string text = string.Join("\n", lines);
            GUIContent content = new GUIContent(text);
            float height = m_PreviewStyle.CalcHeight(content, EditorGUIUtility.currentViewWidth) + PreviewPadding * 2f;
            Rect rect = EditorGUI.IndentedRect(GUILayoutUtility.GetRect(0f, height, GUILayout.ExpandWidth(true)));
            if (Event.current.type == EventType.Repaint) EditorGUI.DrawRect(rect, s_PreviewBackground);
            GUI.Label(new Rect(rect.x + PreviewPadding, rect.y + PreviewPadding, rect.width - PreviewPadding * 2f,
                rect.height - PreviewPadding * 2f), content, m_PreviewStyle);

            if (!m_Settings.RichTextInPlayer && categories.Count > 0)
            {
                EditorGUILayout.LabelField("Player builds", $"[{categories[0].Name.Trim()}] {SampleMessage}", EditorStyles.miniLabel);
            }
        }

        private string FormatPreview(GGLogCategoryDefinition category, GGLogLevel level)
        {
            string tagColor = GGLogCodeGenerator.ToHex(category.UseCustomColor ? category.Color : m_Settings.TagColor);
            string messageColor = GGLogCodeGenerator.ToHex(m_Settings.GetLevelColor(level));
            return $"<b><color={tagColor}>[{category.Name.Trim()}]</color></b> <color={messageColor}>{SampleMessage} ({level})</color>";
        }

        private void EnsureStyles()
        {
            m_PreviewStyle ??= new GUIStyle(EditorStyles.label) { richText = true, wordWrap = false };
            m_MatrixHeaderStyle ??= new GUIStyle(EditorStyles.miniBoldLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                clipping = TextClipping.Clip
            };
        }
    }
}
