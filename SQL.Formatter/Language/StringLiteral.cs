using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace SQL.Formatter.Language
{
    public class StringLiteral
    {
        public static readonly string BackQuote = "``";
        public static readonly string DoubleQuote = "\"\"";
        public static readonly string UDoubleQuote = "U&\"\"";
        public static readonly string USingleQuote = "U&''";
        public static readonly string ESingleQuote = "E''";
        public static readonly string NSingleQuote = "N''";
        public static readonly string QSingleQuote = "Q''";
        public static readonly string SingleQuote = "''";
        public static readonly string Brace = "{}";
        public static readonly string Dollar = "$$";
        public static readonly string Bracket = "[]";

        private static readonly Dictionary<string, string> s_literals;

        static StringLiteral()
        {
            s_literals = Preset.Presets.ToList()
                .ToDictionary(preset => preset.GetKey(), preset => preset.GetRegex());
            s_literals.Add("''-qq", Quoted("'"));
            s_literals.Add("\"\"-qq", Quoted("\""));
            s_literals.Add("U&:''-qq", @"(?i:U&)?" + Quoted("'"));
            s_literals.Add("G|N:''-qq", @"(?i:G|N)?" + Quoted("'"));
            s_literals.Add("X:''-raw!", @"(?i:X)'[^']*'");
            s_literals.Add("X|BX|GX|UX:''-raw!", @"(?i:X|BX|GX|UX)'[^']*'");
            s_literals.Add("B|X:''-raw!", @"(?i:B|X)'[^']*'");
            s_literals.Add("E:''-qq-bs!", @"(?i:E)" + s_literals[SingleQuote]);
            s_literals.Add("N:''-qq-bs", @"(?i:N)?" + s_literals[SingleQuote]);
            s_literals.Add("R|B|RB|BR:''-raw!", @"(?i:R|B|RB|BR)'[^']*'");
            s_literals.Add("R|B|RB|BR:\"\"-raw!", "(?i:R|B|RB|BR)\"[^\"]*\"");
            s_literals.Add("R|B|RB|BR:'''..'''", TripleQuoted("'''"));
            s_literals.Add("R|B|RB|BR:\"\"\"..\"\"\"", TripleQuoted("\"\"\""));
            s_literals.Add("ClickHouseParameter", @"\{[^:{}']+:[^}]+\}");
        }

        private static string Quoted(string quote)
        {
            var delimiter = Regex.Escape(quote);
            return delimiter + "(?:" + delimiter + delimiter + "|[^" + delimiter + "])*" + delimiter;
        }

        private static string TripleQuoted(string quote)
        {
            var delimiter = Regex.Escape(quote);
            return "(?i:R|B|RB|BR)?" + delimiter + @"(?:\\[\s\S]|" +
                "(?!" + delimiter + @")[^\\])*" + delimiter;
        }

        public static string Get(string key) => s_literals[key];

        private class Preset
        {
            public static readonly Preset BackQuote = new Preset(
                StringLiteral.BackQuote,
                "((`[^`]*($|`))+)"
                );

            public static readonly Preset DoubleQuote = new Preset(
                StringLiteral.DoubleQuote,
                "((\"[^\"\\\\]*(?:\\\\.[^\"\\\\]*)*(\"|$))+)"
                );

            public static readonly Preset Bracket = new Preset(
                StringLiteral.Bracket,
                "((\\[[^\\]]*($|\\]))(\\][^\\]]*($|\\]))*)"
                );

            public static readonly Preset Brace = new Preset(
                StringLiteral.Brace,
                "((\\{[^\\}]*($|\\}))+)"
                );

            public static readonly Preset SingleQuote = new Preset(
                StringLiteral.SingleQuote,
                "(('[^'\\\\]*(?:\\\\.[^'\\\\]*)*('|$))+)"
                );

            public static readonly Preset NSingleQuote = new Preset(
                StringLiteral.NSingleQuote,
                "((N'[^'\\\\]*(?:\\\\.[^'\\\\]*)*('|$))+)"
                );

            public static readonly Preset QSingleQuote = new Preset(
                StringLiteral.QSingleQuote,
                "(?i)" +
                string.Join(
                    "|",
                    "((n?q'\\{(?:(?!\\}'|\\\\).)*\\}')+)",
                    "((n?q'\\[(?:(?!\\]'|\\\\).)*\\]')+)",
                    "((n?q'<(?:(?!>'|\\\\).)*>')+)",
                    "((n?q'\\((?:(?!\\)'|\\\\).)*\\)')+)"));

            public static readonly Preset ESingleQuote = new Preset(
                StringLiteral.ESingleQuote,
                "((E'[^'\\\\]*(?:\\\\.[^'\\\\]*)*('|$))+)"
                );

            public static readonly Preset USingleQUote = new Preset(
                StringLiteral.USingleQuote,
                "((U&'[^'\\\\]*(?:\\\\.[^'\\\\]*)*('|$))+)"
                );

            public static readonly Preset UDoubleQuote = new Preset(
                StringLiteral.UDoubleQuote,
                "((U&\"[^\"\\\\]*(?:\\\\.[^\"\\\\]*)*(\"|$))+)"
                );

            public static readonly Preset Dollar = new Preset(
                StringLiteral.Dollar,
                "((?<tag>\\$\\w*\\$)[\\s\\S]*?(?:\\k<tag>|$))"
                );

            public static IEnumerable<Preset> Presets
            {
                get
                {
                    yield return BackQuote;
                    yield return DoubleQuote;
                    yield return Bracket;
                    yield return Brace;
                    yield return SingleQuote;
                    yield return NSingleQuote;
                    yield return QSingleQuote;
                    yield return ESingleQuote;
                    yield return USingleQUote;
                    yield return UDoubleQuote;
                    yield return Dollar;

                }
            }

            public readonly string Key;
            public readonly string Regex;

            public Preset(string key, string regex)
            {
                Key = key;
                Regex = regex;
            }

            public string GetKey() => Key;

            public string GetRegex() => Regex;
        }
    }
}
