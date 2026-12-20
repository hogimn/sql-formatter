using System.Collections.Generic;
using SQL.Formatter.Language;
using Xunit;

namespace SQL.Formatter.Test
{
    public class SqlFormatterTest
    {
        [Theory]
        [InlineData("SELECT 1. AS x, 3.", "SELECT\n  1. AS x,\n  3.")]
        [InlineData("SELECT '𝓪' AS 𝓪", "SELECT\n  '𝓪' AS 𝓪")]
        [InlineData("SELECT t.select𝓪x FROM t", "SELECT\n  t.select𝓪x\nFROM\n  t")]
        [InlineData("SELECT 1 AS select𝓪x", "SELECT\n  1 AS select𝓪x")]
        public void SqlitePreservesNumericLiteralsAndUnicodeIdentifiers(string sql, string expected)
        {
            Assert.Equal(expected, SqlFormatter.Of("sqlite").Format(sql));
        }

        [Fact]
        public void Simple()
        {
            var format = SqlFormatter.Format(
                "SELECT foo, bar, CASE baz WHEN 'one' THEN 1 WHEN 'two' THEN 2 ELSE 3 END FROM table");

            Assert.Equal(
                "SELECT\n"
                + "  foo,\n"
                + "  bar,\n"
                + "  CASE\n"
                + "    baz\n"
                + "    WHEN 'one' THEN 1\n"
                + "    WHEN 'two' THEN 2\n"
                + "    ELSE 3\n"
                + "  END\n"
                + "FROM\n"
                + "  table",
                format);
        }

        [Fact]
        public void WithIndent()
        {
            var format = SqlFormatter.Format(
                "SELECT foo, bar, CASE baz WHEN 'one' THEN 1 WHEN 'two' THEN 2 ELSE 3 END FROM table",
                "    ");
            Assert.Equal(
                "SELECT\n"
                + "    foo,\n"
                + "    bar,\n"
                + "    CASE\n"
                + "        baz\n"
                + "        WHEN 'one' THEN 1\n"
                + "        WHEN 'two' THEN 2\n"
                + "        ELSE 3\n"
                + "    END\n"
                + "FROM\n"
                + "    table",
                format);
        }

        [Fact]
        public void WithNamedParams()
        {
            var namedParams = new Dictionary<string, string>
            {
                { "foo", "'bar'" }
            };

            var format =
                SqlFormatter.Of(Dialect.TSql).Format("SELECT * FROM tbl WHERE foo = @foo", namedParams);
            Assert.Equal(
                "SELECT\n"
                + "  *\n"
                + "FROM\n"
                + "  tbl\n"
                + "WHERE\n"
                + "  foo = 'bar'",
                format);
        }

        [Fact]
        public void WithFatArrow()
        {
            var format =
                SqlFormatter.Extend(config => config.PlusOperators("=>"))
                    .Format("SELECT * FROM tbl WHERE foo => '123'");
            Assert.Equal(
                "SELECT\n"
                + "  *\n"
                + "FROM\n"
                + "  tbl\n"
                + "WHERE\n"
                + "  foo => '123'",
                format);
        }

        [Fact]
        public void WithIndexedParams()
        {
            var format = SqlFormatter.Format("SELECT * FROM tbl WHERE foo = ?", new List<string> { "'bar'" });
            Assert.Equal(
                "SELECT\n"
                + "  *\n"
                + "FROM\n"
                + "  tbl\n"
                + "WHERE\n"
                + "  foo = 'bar'",
                format);
        }

        [Fact]
        public void WithLambdasParams()
        {
            var format = SqlFormatter
                .Of(Dialect.SparkSql)
                .Format("SELECT aggregate(array(1, 2, 3), 0, (acc, x) -> acc + x, acc -> acc * 10);");
            Assert.Equal(
                "SELECT\n"
                + "  aggregate(array(1, 2, 3), 0, (acc, x) -> acc + x, acc -> acc * 10);",
                format);
        }

        [Theory]
        [InlineData("postgresql", "SELECT $2, $1, $2")]
        [InlineData("duckdb", "SELECT $2, $1, $2")]
        [InlineData("sqlite", "SELECT ?2, ?1, ?2")]
        public void BindsNumberedParametersByIndex(string dialect, string sql)
        {
            var formatted = SqlFormatter.Of(dialect).Format(sql, new List<int> { 10, 20 });

            Assert.Equal("SELECT\n  20,\n  10,\n  20", formatted);
        }

        [Fact]
        public void SqliteBindsMixedParametersAndPreservesMissingValues()
        {
            var formatted = SqlFormatter.Of("sqlite")
                .Format("SELECT ?2, ?, ?1, ?4", new List<int> { 10, 20, 30 });

            Assert.Equal("SELECT\n  20,\n  30,\n  10,\n  ?4", formatted);
        }
    }
}
