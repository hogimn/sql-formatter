using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using SQL.Formatter.Core;

namespace SQL.Formatter.Test
{
    internal static class DialectFixtureAssertion
    {
        public static string Compare(string dialect, JsonElement assertion, bool upstream)
        {
            var input = assertion.GetProperty("sql");
            var expectation = assertion.GetProperty("expected");
            var matcher = assertion.GetProperty("matcher").GetString();
            var expectsError = matcher.StartsWith("toThrow", StringComparison.Ordinal);
            var expected = "";
            string actual;
            try
            {
                expected = ResolveSql(dialect, expectation, upstream);
                if (matcher == "toThrowErrorMatchingInlineSnapshot")
                {
                    expected = JsonSerializer.Deserialize<string>(expected);
                }

                actual = Format(dialect, assertion, upstream);
            }
            catch (UnsupportedOptionException error)
            {
                return error.Message;
            }
            catch (Exception error)
            {
                var matches = matcher == "toThrowErrorMatchingInlineSnapshot"
                    ? error.Message == expected
                    : error.Message.Contains(expected, StringComparison.Ordinal);
                return expectsError && matches
                    ? null
                    : $"Unexpected {error.GetType().Name}: {error.Message}\nInput: {input}";
            }

            if (expectsError)
            {
                return $"Expected error: {expected}\nInput: {input}\nActual output:\n{actual}";
            }

            var matchesOutput = matcher == "toContain"
                ? actual.Contains(expected, StringComparison.Ordinal)
                : upstream
                    ? actual.Replace("\r\n", "\n") == expected.Replace("\r\n", "\n")
                    : actual == expected;
            return matchesOutput
                ? null
                : $"Input: {input}\nExpected:\n{expected}\nActual:\n{actual}";
        }

        private static string ResolveSql(string dialect, JsonElement value, bool upstream) =>
            value.ValueKind == JsonValueKind.Object ? Format(dialect, value, upstream) : value.GetString();

        private static string Format(string dialect, JsonElement call, bool upstream)
        {
            var config = FormatConfig.Builder();
            var width = 2;
            var tabs = false;

            // C# counts newline characters, while JavaScript counts blank lines.
            if (upstream)
            {
                config.LinesBetweenQueries(2);
            }

            foreach (var option in call.GetProperty("options").EnumerateObject())
            {
                switch (option.Name)
                {
                    case "tabWidth":
                        width = option.Value.GetInt32();
                        break;
                    case "useTabs":
                        tabs = option.Value.GetBoolean();
                        break;
                    case "keywordCase":
                    case "case":
                        config.Case(Enum.Parse<CaseTypes>(option.Value.GetString(), true));
                        break;
                    case "expressionWidth":
                        config.MaxColumnLength(option.Value.GetInt32());
                        break;
                    case "linesBetweenQueries":
                        config.LinesBetweenQueries(option.Value.GetInt32() + 1);
                        break;
                    case "params":
                        ConfigureParameters(config, option.Value);
                        break;
                    case "indentStyle" when option.Value.GetString() == "standard":
                        break;
                    default:
                        throw new UnsupportedOptionException(option.Name);
                }
            }

            config.Indent(tabs ? "\t" : new string(' ', width));
            return SqlFormatter.Of(dialect).Format(ResolveSql(dialect, call.GetProperty("sql"), upstream), config.Build());
        }

        private static void ConfigureParameters(FormatConfig.FormatConfigBuilder config, JsonElement parameters)
        {
            if (parameters.ValueKind == JsonValueKind.Array)
            {
                config.Params(parameters.EnumerateArray().Select(ParameterText).ToList());
            }
            else
            {
                var named = new Dictionary<string, string>();
                foreach (var parameter in parameters.EnumerateObject())
                {
                    named.Add(parameter.Name, ParameterText(parameter.Value));
                }

                config.Params(named);
            }
        }

        private static string ParameterText(JsonElement value) =>
            value.ValueKind == JsonValueKind.String ? value.GetString() : value.GetRawText();

        private sealed class UnsupportedOptionException : Exception
        {
            public UnsupportedOptionException(string name) : base("Unsupported option: " + name)
            {
            }
        }
    }
}
