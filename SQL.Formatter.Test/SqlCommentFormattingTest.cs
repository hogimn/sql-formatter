using Xunit;

namespace SQL.Formatter.Test
{
    public class SqlCommentFormattingTest
    {
        [Theory]
        [InlineData("sqlite")]
        [InlineData("plsql")]
        [InlineData("db2")]
        [InlineData("sql")]
        [InlineData("mysql")]
        [InlineData("mariadb")]
        [InlineData("tidb")]
        [InlineData("clickhouse")]
        public void PreservesCarriageReturnInsideLineComment(string dialect)
        {
            var formatter = SqlFormatter.Of(dialect);

            Assert.Equal("SELECT\n  1 -- comment\r, 2", formatter.Format("SELECT 1 -- comment\r, 2"));
            Assert.Equal("SELECT\n  1 -- comment\n  ,\n  2", formatter.Format("SELECT 1 -- comment\r\n, 2"));
        }

        [Theory]
        [InlineData("postgresql")]
        [InlineData("duckdb")]
        [InlineData("db2i")]
        [InlineData("tsql")]
        [InlineData("trino")]
        [InlineData("spark")]
        [InlineData("hive")]
        [InlineData("bigquery")]
        [InlineData("n1ql")]
        public void EndsLineCommentAtStandaloneCarriageReturn(string dialect)
        {
            var formatter = SqlFormatter.Of(dialect);

            Assert.Equal("SELECT\n  1 -- comment\n  ,\n  2", formatter.Format("SELECT 1 -- comment\r, 2"));
        }

        [Fact]
        public void FormattingTwicePreservesMultilineBlockCommentIndentation()
        {
            var formatted = SqlFormatter.Format("SELECT /* a\n b */ 1");
            var formattedAgain = SqlFormatter.Format(formatted);

            Assert.Equal(formatted, formattedAgain);
        }

        [Theory]
        [InlineData(
            "SELECT id -- comment\n, name FROM users",
            "SELECT\n  id -- comment\n  ,\n  name\nFROM\n  users")]
        [InlineData(
            "SELECT SUM(amount -- comment\n) FROM orders",
            "SELECT\n  SUM(amount -- comment\n  )\nFROM\n  orders")]
        [InlineData(
            "SELECT id FROM users -- comment\n; SELECT 99",
            "SELECT\n  id\nFROM\n  users -- comment\n;\nSELECT\n  99")]
        [InlineData(
            "SELECT u -- comment\n.id FROM users u",
            "SELECT\n  u -- comment\n  .id\nFROM\n  users u")]
        public void PreservesNewlineBeforePunctuationFollowingLineComment(string sql, string expected)
        {
            var formatted = SqlFormatter.Of("sqlite").Format(sql);

            Assert.Equal(expected, formatted);
        }

        [Theory]
        [InlineData("\n")]
        [InlineData("\r\n")]
        public void PreservesLineCommentsInNestedQueriesAndMultipleStatements(string newline)
        {
            var sql = string.Join(newline,
                "WITH totals AS (",
                "  SELECT u -- table alias",
                "    -- qualified column follows",
                "    .id, SUM(o.amount -- aggregate argument",
                "    ) AS total",
                "  FROM users u JOIN orders o ON u.id = o.user_id",
                "  GROUP BY u.id",
                ")",
                "SELECT id -- first result column",
                "  -- next column follows",
                "  , CASE WHEN total > 10 THEN '-- high' ELSE 'low' END AS label",
                "  , (SELECT COUNT(*) FROM orders WHERE user_id = totals.id) AS order_count",
                "FROM totals",
                "ORDER BY id -- statement ends on the next line",
                ";",
                "SELECT '-- literal' AS marker; -- end of file");

            var expected = string.Join("\n",
                "WITH",
                "  totals AS (",
                "    SELECT",
                "      u -- table alias",
                "      -- qualified column follows",
                "      .id,",
                "      SUM(o.amount -- aggregate argument",
                "      ) AS total",
                "    FROM",
                "      users u",
                "      JOIN orders o ON u.id = o.user_id",
                "    GROUP BY",
                "      u.id",
                "  )",
                "SELECT",
                "  id -- first result column",
                "  -- next column follows",
                "  ,",
                "  CASE",
                "    WHEN total > 10 THEN '-- high'",
                "    ELSE 'low'",
                "  END AS label,",
                "  (",
                "    SELECT",
                "      COUNT(*)",
                "    FROM",
                "      orders",
                "    WHERE",
                "      user_id = totals.id",
                "  ) AS order_count",
                "FROM",
                "  totals",
                "ORDER BY",
                "  id -- statement ends on the next line",
                ";",
                "SELECT",
                "  '-- literal' AS marker;",
                "-- end of file");
            var formatter = SqlFormatter.Of("sqlite");

            var formatted = formatter.Format(sql);

            Assert.Equal(expected, formatted);
            Assert.Equal(expected, formatter.Format(formatted));
        }
    }
}
