using SQL.Formatter.Language;
using Xunit;

namespace SQL.Formatter.Test.Api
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
    }
}
