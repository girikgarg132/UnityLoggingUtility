using System;
using System.Text;

namespace GirikGarg.LoggingUtility.Editor
{
    /// <summary>Minimal indented writer with LF line endings, so generated files are identical on every platform.</summary>
    internal sealed class GGLogCodeWriter
    {
        private const string Indentation = "    ";
        private const char LineFeed = '\n';
        private const string DirectivePrefix = "#";
        private const string ClosingBrace = "}";

        private readonly StringBuilder m_Builder = new StringBuilder();
        private int m_Depth;

        /// <summary>Writes an indented line. Preprocessor directives are never indented.</summary>
        public void Line(string text)
        {
            if (!text.StartsWith(DirectivePrefix, StringComparison.Ordinal))
            {
                for (int depth = 0; depth < m_Depth; depth++) m_Builder.Append(Indentation);
            }

            m_Builder.Append(text).Append(LineFeed);
        }

        /// <summary>Writes an empty line.</summary>
        public void Blank() => m_Builder.Append(LineFeed);

        /// <summary>Writes an opening brace and increases the indentation.</summary>
        public void Open()
        {
            Line("{");
            m_Depth++;
        }

        /// <summary>Removes a trailing blank line, decreases the indentation, and writes a closing brace.</summary>
        public void Close() => Close(ClosingBrace);

        /// <summary>
        /// Removes a trailing blank line, decreases the indentation, and writes <paramref name="closingText"/>
        /// (for example <c>};</c> after a lambda body).
        /// </summary>
        public void Close(string closingText)
        {
            int length = m_Builder.Length;
            if (length >= 2 && m_Builder[length - 1] == LineFeed && m_Builder[length - 2] == LineFeed)
            {
                m_Builder.Length = length - 1;
            }

            m_Depth--;
            Line(closingText);
        }

        /// <inheritdoc />
        public override string ToString() => m_Builder.ToString();
    }
}
