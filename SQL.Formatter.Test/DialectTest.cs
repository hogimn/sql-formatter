using SQL.Formatter.Core;
using SQL.Formatter.Language;
using Xunit;

namespace SQL.Formatter.Test
{
    public class DialectTest
    {
        [Fact]
        public void FindDialectByNameOrAlias()
        {
            Assert.Equal(Dialect.PlSql, Dialect.NameOf("pl/sql"));
            Assert.Equal(Dialect.PlSql, Dialect.NameOf("plsql"));
            Assert.Equal(Dialect.TSql, Dialect.NameOf("transactsql"));
        }

        [Theory]
        [InlineData("bigquery", "select r'''a,b''' qualify row_number() over () = 1", "r'''a,b'''", "QUALIFY")]
        [InlineData("clickhouse", "select {id:UInt64} from t prewhere x != 1", "{id:UInt64}", "PREWHERE")]
        [InlineData("db2i", "select gx'0041' from t optimize for 1 row", "gx'0041'", "OPTIMIZE FOR")]
        [InlineData("duckdb", "select e'a,b', $name from t qualify x = 1", "$name", "QUALIFY")]
        [InlineData("hive", "select `a,b` from t where x = 1", "`a,b`", "WHERE")]
        [InlineData("singlestoredb", "select x'01' from `t` where x = 1", "x'01'", "WHERE")]
        [InlineData("snowflake", "select $$a,b$$ qualify x = 1", "$$a,b$$", "QUALIFY")]
        [InlineData("sqlite", "insert into t values(x'01') returning [a,b]", "[a,b]", "RETURNING")]
        [InlineData("tidb", "select n'a,b' from `t` where x = 1", "n'a,b'", "WHERE")]
        [InlineData("trino", "select u&'a,b' from \"t\" fetch first 1 row only", "u&'a,b'", "FETCH FIRST")]
        public void FormatNewDialect(string name, string sql, string preservedToken, string keyword)
        {
            var formatter = SqlFormatter.Of(name);
            var options = FormatConfig.Builder().Case(CaseTypes.UPPER).Build();

            var formatted = formatter.Format(sql, options);

            Assert.Contains(preservedToken, formatted);
            Assert.Contains(keyword, formatted);
            Assert.Equal(formatted, formatter.Format(formatted, options));
        }
    }
}
