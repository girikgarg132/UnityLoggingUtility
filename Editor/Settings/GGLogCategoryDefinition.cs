using System;
using UnityEngine;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>One entry of the generated <c>GGLogCategory</c> enum.</summary>
    [Serializable]
    public sealed class GGLogCategoryDefinition
    {
        /// <summary>Serialized field name of <see cref="Name"/>, for <c>SerializedProperty</c> access.</summary>
        public const string NameField = nameof(m_Name);

        /// <summary>Serialized field name of <see cref="EnabledByDefault"/>.</summary>
        public const string EnabledByDefaultField = nameof(m_EnabledByDefault);

        /// <summary>Serialized field name of <see cref="UseCustomColor"/>.</summary>
        public const string UseCustomColorField = nameof(m_UseCustomColor);

        /// <summary>Serialized field name of <see cref="Color"/>.</summary>
        public const string ColorField = nameof(m_Color);

        /// <summary>Serialized field name of <see cref="Description"/>.</summary>
        public const string DescriptionField = nameof(m_Description);

        [SerializeField] private string m_Name;
        [SerializeField] private bool m_EnabledByDefault = true;
        [SerializeField] private bool m_UseCustomColor;
        [SerializeField] private Color m_Color = Color.white;
        [SerializeField] private string m_Description = string.Empty;

        /// <summary>Creates a category with the given enum member name.</summary>
        public GGLogCategoryDefinition(string name, bool enabledByDefault = true)
        {
            m_Name = name;
            m_EnabledByDefault = enabledByDefault;
        }

        /// <summary>The enum member name. Must be a valid C# identifier.</summary>
        public string Name { get => m_Name ?? string.Empty; set => m_Name = value; }

        /// <summary>Whether the category logs until it is disabled at runtime.</summary>
        public bool EnabledByDefault { get => m_EnabledByDefault; set => m_EnabledByDefault = value; }

        /// <summary>Whether <see cref="Color"/> overrides the shared tag color.</summary>
        public bool UseCustomColor { get => m_UseCustomColor; set => m_UseCustomColor = value; }

        /// <summary>Tag color used when <see cref="UseCustomColor"/> is enabled.</summary>
        public Color Color { get => m_Color; set => m_Color = value; }

        /// <summary>Optional text written as the XML documentation of the enum member.</summary>
        public string Description { get => m_Description ?? string.Empty; set => m_Description = value; }
    }
}
