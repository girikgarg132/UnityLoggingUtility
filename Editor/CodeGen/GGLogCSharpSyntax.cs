using System.Collections.Generic;
using System.Text;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>C# identifier, define-symbol, and literal helpers used by validation and code generation.</summary>
    public static class GGLogCSharpSyntax
    {
        private const char Underscore = '_';

        private static readonly HashSet<string> s_Keywords = new HashSet<string>
        {
            "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked", "class", "const",
            "continue", "decimal", "default", "delegate", "do", "double", "else", "enum", "event", "explicit",
            "extern", "false", "finally", "fixed", "float", "for", "foreach", "goto", "if", "implicit", "in", "int",
            "interface", "internal", "is", "lock", "long", "namespace", "new", "null", "object", "operator", "out",
            "override", "params", "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed",
            "short", "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true", "try",
            "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual", "void", "volatile", "while"
        };

        /// <summary>Returns true if <paramref name="value"/> is a reserved C# keyword.</summary>
        public static bool IsKeyword(string value) => value != null && s_Keywords.Contains(value);

        /// <summary>Returns true for a non-keyword identifier made of letters, digits, and underscores, not starting with a digit.</summary>
        public static bool IsValidIdentifier(string value) => IsIdentifierShape(value) && !IsKeyword(value);

        /// <summary>Returns true for a valid scripting define symbol (identifier characters, not starting with a digit).</summary>
        public static bool IsValidDefineSymbol(string value) => IsIdentifierShape(value);

        /// <summary>Escapes text for an XML documentation comment.</summary>
        public static string XmlEscape(string value) =>
            (value ?? string.Empty).Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");

        /// <summary>Returns a C# regular string literal, including quotes.</summary>
        public static string StringLiteral(string value)
        {
            StringBuilder builder = new StringBuilder("\"");
            foreach (char character in value ?? string.Empty)
            {
                switch (character)
                {
                    case '\\': builder.Append("\\\\"); break;
                    case '"': builder.Append("\\\""); break;
                    case '\n': builder.Append("\\n"); break;
                    case '\r': builder.Append("\\r"); break;
                    case '\t': builder.Append("\\t"); break;
                    default: builder.Append(character); break;
                }
            }

            return builder.Append('"').ToString();
        }

        /// <summary>Turns arbitrary text into an identifier candidate (invalid characters become underscores).</summary>
        public static string ToIdentifier(string value)
        {
            StringBuilder builder = new StringBuilder();
            foreach (char character in value ?? string.Empty)
            {
                builder.Append(char.IsLetterOrDigit(character) || character == Underscore ? character : Underscore);
            }

            if (builder.Length == 0 || char.IsDigit(builder[0])) builder.Insert(0, Underscore);
            return builder.ToString();
        }

        /// <summary>
        /// Turns text such as <c>"my audio"</c> into a PascalCase identifier candidate (<c>"MyAudio"</c>): separators are
        /// removed and the letter after each one is capitalized.
        /// </summary>
        public static string ToPascalIdentifier(string value)
        {
            StringBuilder builder = new StringBuilder();
            bool capitalizeNext = true;
            foreach (char character in value ?? string.Empty)
            {
                if (!(char.IsLetterOrDigit(character) || character == Underscore))
                {
                    capitalizeNext = true;
                    continue;
                }

                builder.Append(capitalizeNext ? char.ToUpperInvariant(character) : character);
                capitalizeNext = false;
            }

            if (builder.Length > 0 && char.IsDigit(builder[0])) builder.Insert(0, Underscore);
            if (IsKeyword(builder.ToString())) builder.Insert(0, Underscore);
            return builder.ToString();
        }

        private static bool IsIdentifierShape(string value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            if (!(char.IsLetter(value[0]) || value[0] == Underscore)) return false;
            for (int index = 1; index < value.Length; index++)
            {
                char character = value[index];
                if (!(char.IsLetterOrDigit(character) || character == Underscore)) return false;
            }

            return true;
        }
    }
}
