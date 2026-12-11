using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using SQL.Formatter.Language;
using Xunit;

namespace SQL.Formatter.Test
{
    public class UpstreamDialectTest
    {
        private const string FixtureFolder = "Fixtures/UpstreamDialects";

        public static IEnumerable<object[]> Cases()
        {
            var compareAll = Environment.GetEnvironmentVariable("SQL_FORMATTER_JS_PARITY") == "1";
            var directory = Path.Combine(AppContext.BaseDirectory, FixtureFolder);

            foreach (var dialect in Dialect.Values)
            {
                var name = dialect.Name.ToLowerInvariant();
                var path = Path.Combine(directory, FixtureName(name) + ".json");
                using var fixture = JsonDocument.Parse(File.ReadAllText(path));

                foreach (var test in fixture.RootElement.EnumerateArray())
                {
                    var status = test.GetProperty("status").GetString();
                    if (status == "matches" || (compareAll && status != "upstream-skip"))
                    {
                        var title = test.GetProperty("name").GetString();
                        var source = test.GetProperty("source").GetString();
                        yield return new object[] { name, $"{title} [{source}]", test.GetProperty("assertions").GetRawText() };
                    }
                }
            }
        }

        [Theory]
        [MemberData(nameof(Cases), DisableDiscoveryEnumeration = true)]
        public void CompareWithUpstream(string dialect, string title, string assertions)
        {
            using var data = JsonDocument.Parse(assertions);
            var differences = data.RootElement.EnumerateArray()
                .Select(assertion => UpstreamDialectAssertion.Compare(dialect, assertion))
                .Where(difference => difference != null)
                .ToList();

            Assert.True(differences.Count == 0, $"{dialect}: {title}\n{string.Join("\n\n", differences)}");
        }

        private static string FixtureName(string dialect)
        {
            switch (dialect)
            {
                case "sparksql":
                    return "spark";
                case "standardsql":
                    return "sql";
                case "tsql":
                    return "transactsql";
                default:
                    return dialect;
            }
        }
    }
}
